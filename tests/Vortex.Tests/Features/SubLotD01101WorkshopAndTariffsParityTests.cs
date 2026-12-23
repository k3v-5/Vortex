using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01101WorkshopAndTariffsParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int cid = 1) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ITenantContext>(t => t.CurrentCompanyId == cid && t.CurrentUser == "tester"),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

    [Fact]
    public async Task L488_AbcTalleres_Should_EnforceBaseTenantScopeDuplicateAndSoftDelete()
    {
        using var db = CreateDb("D01101_Talleres");
        const int cid1 = 11;
        const int cid2 = 12;
        var base1 = new OperatingBase { CompanyId = cid1, Code = "MTY", Name = "Base Monterrey", Status = "ACTIVO" };
        var baseDeleted = new OperatingBase { CompanyId = cid1, Code = "DEL", Name = "Base Eliminada", Status = "ELIMINADO" };
        var baseOther = new OperatingBase { CompanyId = cid2, Code = "GDL", Name = "Base Guadalajara", Status = "ACTIVO" };
        db.OperatingBases.AddRange(base1, baseDeleted, baseOther);
        await db.SaveChangesAsync();

        var service = CreateWorkshopService(db, cid1);

        var basesRes = await service.ListOperatingBasesForWorkshopLegacyAsync(cid1);
        basesRes.IsSuccess.Should().BeTrue();
        basesRes.Value!.Should().ContainSingle(b => b.Id == base1.Id && b.Name == "Base Monterrey");

        var crossTenantSave = await service.SaveWorkshopFacilityLegacyAsync(
            cid1,
            new SaveWorkshopFacilityLegacyRequest(null, cid1, baseOther.Id, "TALLER AJENO", null, "usr"),
            "usr");
        crossTenantSave.IsSuccess.Should().BeFalse();
        crossTenantSave.ErrorCode.Should().Be("NOT_FOUND");

        var saved = await service.SaveWorkshopFacilityLegacyAsync(
            cid1,
            new SaveWorkshopFacilityLegacyRequest(null, cid1, base1.Id, "  Taller Norte ", "Mantenimiento general", "usr"),
            "usr");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Name.Should().Be("Taller Norte");
        saved.Value.OperatingBaseName.Should().Be("Base Monterrey");

        var duplicate = await service.SaveWorkshopFacilityLegacyAsync(
            cid1,
            new SaveWorkshopFacilityLegacyRequest(null, cid1, base1.Id, "taller norte", "Duplicado", "usr"),
            "usr");
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("CONFLICT");

        var updated = await service.SaveWorkshopFacilityLegacyAsync(
            cid1,
            new SaveWorkshopFacilityLegacyRequest(saved.Value.Id, cid1, base1.Id, "Taller Norte 2", "Actualizado", "usr2"),
            "usr2");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Name.Should().Be("Taller Norte 2");

        var del = await service.DeleteWorkshopFacilityLegacyAsync(cid1, saved.Value.Id, "admin");
        del.IsSuccess.Should().BeTrue();
        var listAfter = await service.ListWorkshopFacilitiesLegacyAsync(cid1);
        listAfter.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task L489_L490_AbcTareasAndTareasMaquinaria_Should_SupportOptionalClassificationReuseAndSoftDelete()
    {
        using var db = CreateDb("D01101_Tareas");
        const int cid = 21;
        var cls = new TaskClassification { CompanyId = cid, Code = "PREV", Name = "Preventivo", Description = "Prev", IsActive = true };
        var clsOther = new TaskClassification { CompanyId = cid + 1, Code = "OTR", Name = "Otro", Description = "Otro", IsActive = true };
        db.TaskClassifications.AddRange(cls, clsOther);
        await db.SaveChangesAsync();

        var service = CreateWorkshopService(db, cid);

        var clsDrop = await service.ListWorkshopTaskClassificationsDropdownLegacyAsync(cid);
        clsDrop.IsSuccess.Should().BeTrue();
        clsDrop.Value!.Should().ContainSingle(x => x.Id == cls.Id);

        var badCls = await service.SaveWorkshopSimpleTaskLegacyAsync(
            cid,
            new SaveWorkshopSimpleTaskLegacyRequest(null, cid, clsOther.Id, "Tarea", "Desc", "usr"),
            "usr");
        badCls.IsSuccess.Should().BeFalse();
        badCls.ErrorCode.Should().Be("NOT_FOUND");

        var savedOptional = await service.SaveWorkshopSimpleTaskLegacyAsync(
            cid,
            new SaveWorkshopSimpleTaskLegacyRequest(null, cid, 0, "Revision Frenos", "Inspeccion balatas", "usr"),
            "usr");
        savedOptional.IsSuccess.Should().BeTrue();
        savedOptional.Value!.ClassificationId.Should().Be(0);

        var entityInDb = await db.WorkshopMaintenanceTaskLegacyRecords.FindAsync(savedOptional.Value.Id);
        entityInDb!.IdMttoSistema.Should().Be(0);

        var updated = await service.SaveWorkshopSimpleTaskLegacyAsync(
            cid,
            new SaveWorkshopSimpleTaskLegacyRequest(savedOptional.Value.Id, cid, cls.Id, "Revision Frenos", "Ajuste", "usr"),
            "usr");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.ClassificationName.Should().Be("Preventivo");

        var dupTask = await service.SaveWorkshopSimpleTaskLegacyAsync(
            cid,
            new SaveWorkshopSimpleTaskLegacyRequest(null, cid, cls.Id, "REVISION FRENOS", "Otro", "usr"),
            "usr");
        dupTask.IsSuccess.Should().BeFalse();
        dupTask.ErrorCode.Should().Be("CONFLICT");

        (await service.DeleteWorkshopSimpleTaskLegacyAsync(cid, savedOptional.Value.Id, "usr")).IsSuccess.Should().BeTrue();
        (await service.ListWorkshopSimpleTasksLegacyAsync(cid)).Value!.Should().BeEmpty();

        var machSave = await service.SaveMachineryTaskLegacyAsync(
            cid,
            new SaveMachineryTaskLegacyRequest(null, cid, "Lubricacion Hidraulica", "Revision de bombas y mangueras", "usr"),
            "usr");
        machSave.IsSuccess.Should().BeTrue();
        var machDup = await service.SaveMachineryTaskLegacyAsync(
            cid,
            new SaveMachineryTaskLegacyRequest(null, cid, "lubricacion hidraulica", "Dup", "usr"),
            "usr");
        machDup.IsSuccess.Should().BeFalse();
        machDup.ErrorCode.Should().Be("CONFLICT");
        (await service.DeleteMachineryTaskLegacyAsync(cid, machSave.Value!.Id, "usr")).IsSuccess.Should().BeTrue();
        (await service.ListMachineryTasksLegacyAsync(cid)).Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task L491_L492_YieldTariffsAndHondaFuelCosting_Should_RejectOverlapsDuplicatesAndKeepDecimalPrecision()
    {
        using var db = CreateDb("D01101_FuelTariffs");
        const int cid = 31;
        var taxSvc = new FleetEquipmentTaxonomyService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<FleetEquipmentTaxonomyService>.Instance);

        var r1 = await taxSvc.SaveModelYearFuelYieldTariffLegacyAsync(
            cid,
            new SaveModelYearFuelYieldTariffLegacyRequest(null, cid, 2024, 2.00m, 2.50m, 14.355m, "usr"),
            "usr");
        r1.IsSuccess.Should().BeTrue();
        r1.Value!.TariffAmount.Should().Be(14.355m);

        var contiguous = await taxSvc.SaveModelYearFuelYieldTariffLegacyAsync(
            cid,
            new SaveModelYearFuelYieldTariffLegacyRequest(null, cid, 2024, 2.50m, 3.00m, 18.00m, "usr"),
            "usr");
        contiguous.IsSuccess.Should().BeTrue();

        var overlap = await taxSvc.SaveModelYearFuelYieldTariffLegacyAsync(
            cid,
            new SaveModelYearFuelYieldTariffLegacyRequest(null, cid, 2024, 2.25m, 2.75m, 15.00m, "usr"),
            "usr");
        overlap.IsSuccess.Should().BeFalse();
        overlap.ErrorCode.Should().Be("CONFLICT");

        var badYear = await taxSvc.SaveModelYearFuelYieldTariffLegacyAsync(
            cid,
            new SaveModelYearFuelYieldTariffLegacyRequest(null, cid, 1900, 1m, 2m, 5m, "usr"),
            "usr");
        badYear.IsSuccess.Should().BeFalse();

        (await taxSvc.DeleteModelYearFuelYieldTariffLegacyAsync(cid, r1.Value.Id, "usr")).IsSuccess.Should().BeTrue();
        (await taxSvc.ListModelYearFuelYieldTariffsLegacyAsync(cid, 2024)).Value!.Should().ContainSingle(x => x.Id == contiguous.Value!.Id);

        var fuelSvc = new FuelDieselService(
            db,
            Mock.Of<ITenantContext>(t => t.CurrentCompanyId == cid && t.CurrentUser == "tester"),
            Mock.Of<ITenantPolicyProvider>());

        var authDate = new DateTime(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);
        var h1 = await fuelSvc.SaveHondaFuelTariffCostingLegacyAsync(
            cid,
            new SaveHondaFuelTariffCostingLegacyRequest(null, cid, authDate, 24.875m, 3.125m, 7.96m, "usr"),
            "usr");
        h1.IsSuccess.Should().BeTrue();
        h1.Value!.NationalAverageDiesel.Should().Be(24.875m);
        h1.Value.AuthorizedDateUtc.Should().Be(new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc));

        var hDup = await fuelSvc.SaveHondaFuelTariffCostingLegacyAsync(
            cid,
            new SaveHondaFuelTariffCostingLegacyRequest(null, cid, authDate.Date, 25m, 3.2m, 8m, "usr"),
            "usr");
        hDup.IsSuccess.Should().BeFalse();
        hDup.ErrorCode.Should().Be("CONFLICT");

        (await fuelSvc.DeleteHondaFuelTariffCostingLegacyAsync(cid, h1.Value.Id, "usr")).IsSuccess.Should().BeTrue();
        (await fuelSvc.ListHondaFuelTariffCostingsLegacyAsync(cid)).Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task L493_AbcTarifarioManiobras_Should_ComputeAuthoritativeVatRetentionTotalAndValidateCatalogs()
    {
        using var db = CreateDb("D01101_Maniobras");
        const int cid = 41;
        var provider = new BeneficiaryMaster { CompanyId = cid, BeneficiaryCode = "PRV1", LegalName = "Maniobras del Norte", TaxId = "MNO010101AAA", Status = "ACTIVO" };
        var concept = new BillingConceptCatalogItem { CompanyId = cid, ConceptCode = "MAN01", ConceptName = "Estadia y Maniobra", IsActive = true };
        var vat16 = new TaxCatalogLegacyRecord { CompanyId = cid, TaxKey = "IVA16", LongName = "IVA 16%", TaxDirection = 1, Percentage = 16m, Status = "ACTIVO" };
        var ret4 = new TaxCatalogLegacyRecord { CompanyId = cid, TaxKey = "RET4", LongName = "Retencion 4%", TaxDirection = 2, Percentage = 4m, Status = "ACTIVO" };
        db.BeneficiaryMasters.Add(provider);
        db.BillingConceptCatalogItems.Add(concept);
        db.TaxCatalogLegacyRecords.AddRange(vat16, ret4);
        await db.SaveChangesAsync();

        var service = new CommercialAgreementsPricingService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<CommercialAgreementsPricingService>.Instance);

        var catalogs = await service.GetManeuverTariffCatalogsLegacyAsync(cid);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.Providers.Should().ContainSingle(p => p.Id == provider.Id);
        catalogs.Value.ServiceTypes.Should().ContainSingle(s => s.Id == concept.Id);
        catalogs.Value.VatRates.Should().ContainSingle(v => v.Percentage == 16m);
        catalogs.Value.VatRetentionRates.Should().ContainSingle(r => r.Percentage == 4m);

        var saved = await service.SaveManeuverTariffLegacyAsync(
            cid,
            new SaveManeuverTariffLegacyRequest(null, cid, provider.Id, concept.Id, 123.45m, 16, 4, "MXN", true, true, true, "usr"),
            "usr");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Currency.Should().Be("PESOS");
        saved.Value.VatAmount.Should().Be(19.75m);
        saved.Value.VatRetentionAmount.Should().Be(4.94m);
        saved.Value.TotalAmount.Should().Be(138.26m);
        saved.Value.OnCredit.Should().BeTrue();

        var dup = await service.SaveManeuverTariffLegacyAsync(
            cid,
            new SaveManeuverTariffLegacyRequest(null, cid, provider.Id, concept.Id, 200m, 16, 4, "PESOS", false, false, false, "usr"),
            "usr");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var validator = new SaveManeuverTariffLegacyRequestValidator();
        (await validator.ValidateAsync(new SaveManeuverTariffLegacyRequest(null, cid, provider.Id, concept.Id, 100m, 16, 4, "EUR", false, false, false, null))).IsValid.Should().BeFalse();

        (await service.DeleteManeuverTariffLegacyAsync(cid, saved.Value.Id, "usr")).IsSuccess.Should().BeTrue();
        (await service.ListManeuverTariffsLegacyAsync(cid)).Value!.Should().BeEmpty();
    }
}
