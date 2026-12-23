using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Application.Features.FleetEquipmentTaxonomy.Validators;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Application.Features.ImssAffiliation.Validators;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Application.Features.PayrollRuns.Validators;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Application.Features.WorkforceAttendance.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0126ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task AbcCatalogosLayout_Should_ListActiveLayouts_ValidateEmptyOrMissing_And_ReportImportedCount()
    {
        using var db = CreateDbContext("D0126_CatalogLayouts");
        var tenantCompany = 3;
        db.GenericLayoutMasters.Add(new GenericLayoutMaster
        {
            CompanyId = tenantCompany,
            LayoutCode = "CAT_CLIENTES_V1",
            Name = "Catalogo Clientes",
            Category = "CATALOGOS",
            SampleDownloadPath = "/templates/clientes.xlsx",
            StoredProcedureKey = "stp_CatalogoClientes_Layout",
            IsActive = true,
            CreatedBy = "SEED"
        });
        await db.SaveChangesAsync();

        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IImssFiscalAuditPolicy>(It.IsAny<int>())).Returns(new DefaultImssFiscalAuditPolicy());
        var service = new ImssFiscalConfrontaService(db, pp.Object);

        var downloads = await service.GetCatalogLayoutDownloadsAsync(tenantCompany);
        downloads.IsSuccess.Should().BeTrue();
        downloads.Value.Should().Contain(d =>
            d.StoredProcedureKey == "stp_CatalogoClientes_Layout" &&
            d.SampleDownloadPath == "/templates/clientes.xlsx");

        var emptyUpload = await service.ExecuteCatalogLayoutUploadAsync(
            new ExecuteCatalogLayoutRequest(null, "stp_CatalogoClientes_Layout", null, new List<List<string?>>(), "tester"),
            tenantCompany);
        emptyUpload.IsFailure.Should().BeTrue();
        emptyUpload.Error.Should().Be("Ocurrio un error al subir el layout, por favor contacte a soporte.");

        var validUpload = await service.ExecuteCatalogLayoutUploadAsync(
            new ExecuteCatalogLayoutRequest(
                null,
                "stp_CatalogoClientes_Layout",
                null,
                new List<List<string?>> { new() { "CLI-01", "Cliente Demo" }, new() { "CLI-02", "Cliente Dos" } },
                "tester"),
            tenantCompany);
        validUpload.IsSuccess.Should().BeTrue();
        validUpload.Value.StatusCode.Should().Be(2);
        validUpload.Value.Message.Should().Be("Se guardaron 2");
    }

    [Fact]
    public async Task AbcCategoriasRendimiento_Should_ValidateRequiredName_SaveUpdateAndSoftDelete()
    {
        using var db = CreateDbContext("D0126_PerfCategories");
        var service = new FleetEquipmentTaxonomyService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<FleetEquipmentTaxonomyService>.Instance);

        var validator = new SaveFuelPerformanceCategoryRequestValidator();
        var invalidVal = await validator.ValidateAsync(new SaveFuelPerformanceCategoryRequest(0, 2, string.Empty, null, "op"));
        invalidVal.IsValid.Should().BeFalse();
        invalidVal.Errors.Should().Contain(e => e.ErrorMessage == "Favor de capturar el nombre de la categoría.");

        var saved = await service.SaveFuelPerformanceCategoryAsync(
            new SaveFuelPerformanceCategoryRequest(0, 2, " Tractocamiones Foráneos ", "Objetivo diesel largo alcance", "op1"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Name.Should().Be("Tractocamiones Foráneos");
        saved.Value.Message.Should().Be("Registro guardado.");

        var deleted = await service.DeleteFuelPerformanceCategoryAsync(saved.Value.Id, 2, "op2");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado.");

        var remaining = await service.GetFuelPerformanceCategoriesAsync(2);
        remaining.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCategoriasSueldoOperador_Should_RejectDuplicateNameWithSameAccount_And_SoftDelete()
    {
        using var db = CreateDbContext("D0126_SalaryAccounts");
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(4);
        tenant.Setup(t => t.CurrentUser).Returns("payroll_mgr");

        var service = new ImssAffiliationService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenant.Object,
            new CreateImssAffiliationMovementRequestValidator(),
            new CreateMedicalDisabilityRequestValidator(),
            new CreateOperatorSalaryCategoryRequestValidator(),
            new CreatePayrollDeductionConceptRequestValidator(),
            new CreateGroupDeductionRuleRequestValidator(),
            new CreateMinimumWageRateRequestValidator(),
            new CreateAlimonyPensionOrderRequestValidator());

        var val = await new SaveLegacyOperatorSalaryAccountCategoryRequestValidator()
            .ValidateAsync(new SaveLegacyOperatorSalaryAccountCategoryRequest(0, string.Empty, null, null, null, null, null));
        val.IsValid.Should().BeFalse();

        var first = await service.SaveLegacySalaryAccountCategoryAsync(
            new SaveLegacyOperatorSalaryAccountCategoryRequest(0, "Sencillo Nacional", 5102, "5102-SUELDOS", "SENCILLO", 450m, null));
        first.IsSuccess.Should().BeTrue();
        first.Value.Message.Should().Be("Se ha guardado el registro.");

        var duplicate = await service.SaveLegacySalaryAccountCategoryAsync(
            new SaveLegacyOperatorSalaryAccountCategoryRequest(0, "Sencillo Nacional", 5102, "5102-SUELDOS", null, null, null));
        duplicate.IsFailure.Should().BeTrue();
        duplicate.ErrorCode.Should().Be("-1");
        duplicate.Error.Should().Be("Ya existe el nombre con esta cuenta contable");

        var deleted = await service.DeleteLegacySalaryAccountCategoryAsync(first.Value.Id, null);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcCategoriaSueldoOperador_Should_ParseDateAndKmRates_RejectOverlappingRange_And_SoftDelete()
    {
        using var db = CreateDbContext("D0126_SalaryTiers");
        var service = new PayrollRunService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<PayrollRunService>.Instance);

        var val = await new CreateOperatorSalaryClassificationTierRequestValidator()
            .ValidateAsync(new CreateOperatorSalaryClassificationTierRequest(10, "TAB-A", "CAT-1", null, "01/11/2026", 500m, 200m, 2m, 1.5m, 1m, 0.8m, "usr"));
        val.IsValid.Should().BeFalse();

        var created = await service.CreateOperatorSalaryClassificationTierAsync(
            5,
            new CreateOperatorSalaryClassificationTierRequest(10, "Tabulador Norte", "Full Doble", null, "01/11/2026", 0m, 500m, 2.50m, 1.80m, 1.10m, 0.90m, "nomina_usr"));
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be("Registro Guardado Exitosamente");
        created.Value.EffectiveFromDate.Should().Be(new DateTime(2026, 11, 1));

        var overlap = await service.CreateOperatorSalaryClassificationTierAsync(
            5,
            new CreateOperatorSalaryClassificationTierRequest(10, "Tabulador Norte", "Full Doble", null, "01/11/2026", 300m, 800m, 2.80m, 2.00m, 1.20m, 1.00m, "nomina_usr"));
        overlap.IsFailure.Should().BeTrue();

        var deleted = await service.DeleteOperatorSalaryClassificationTierAsync(5, created.Value.Id, "nomina_usr");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro Eliminado Exitosamente");
    }

    [Fact]
    public async Task AbcCausasBajas_Should_UppercaseCode_DeleteSafely_And_ReactivateDeletedCode()
    {
        using var db = CreateDbContext("D0126_CausasBajas");
        var service = new WorkforceAttendanceService(db, new Mock<ITenantPolicyProvider>().Object);

        var val = await new SaveLegacySeparationReasonRequestValidator()
            .ValidateAsync(new SaveLegacySeparationReasonRequest(0, string.Empty, string.Empty, null, false, null));
        val.IsValid.Should().BeFalse();

        var saved = await service.SaveLegacySeparationReasonAsync(
            6,
            new SaveLegacySeparationReasonRequest(0, "ren_vol", "Renuncia Voluntaria", "VOLUNTARY_RESIGNATION", false, "hr_admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Code.Should().Be("REN_VOL");
        saved.Value.Message.Should().Be("Guardado Correctamente");

        var deleted = await service.DeleteLegacySeparationReasonAsync(6, saved.Value.Id, "hr_admin");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Eliminado Correctamente");

        var reactivated = await service.SaveLegacySeparationReasonAsync(
            6,
            new SaveLegacySeparationReasonRequest(0, "ren_vol", "Renuncia Voluntaria Reactivada", "VOLUNTARY_RESIGNATION", true, "hr_admin"));
        reactivated.IsSuccess.Should().BeTrue();
        reactivated.Value.Id.Should().Be(saved.Value.Id);
        reactivated.Value.Description.Should().Be("Renuncia Voluntaria Reactivada");
    }
}
