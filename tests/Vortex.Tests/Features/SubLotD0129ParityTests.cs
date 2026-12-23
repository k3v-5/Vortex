using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Validators;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Features.CommercialAgreements.Validators;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Application.Features.EquipmentChecklist.Validators;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Application.Features.ImssAffiliation.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0129ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private (Mock<ITenantContext>, Mock<ITenantPolicyProvider>) CreateMocks(int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");

        var policyMock = new Mock<ITenantPolicyProvider>();
        return (tenantMock, policyMock);
    }

    [Fact]
    public async Task AbcClasificacionOperador_Should_EnforceInUseValidation_AndManageCatalog()
    {
        using var db = CreateDbContext("D0129_OperatorCategory");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new ImssAffiliationService(
            db,
            policyMock.Object,
            tenantMock.Object,
            new CreateImssAffiliationMovementRequestValidator(),
            new CreateMedicalDisabilityRequestValidator(),
            new CreateOperatorSalaryCategoryRequestValidator(),
            new CreatePayrollDeductionConceptRequestValidator(),
            new CreateGroupDeductionRuleRequestValidator(),
            new CreateMinimumWageRateRequestValidator(),
            new CreateAlimonyPensionOrderRequestValidator());

        var val = await new SaveLegacyOperatorClassificationRequestValidator()
            .ValidateAsync(new SaveLegacyOperatorClassificationRequest(0, "", "Desc", null));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "Nombre es requerido");

        // 1. Create category
        var createRes = await service.SaveLegacyOperatorClassificationAsync(
            new SaveLegacyOperatorClassificationRequest(0, "Categoria A - Foráneo", "Operadores de ruta larga", "ADMIN"));
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.Nombre.Should().Be("Categoria A - Foráneo");
        createRes.Value.Message.Should().Be("El registro se guardó correctamente");
        var catId = createRes.Value.Id;

        var existingCat = await db.OperatorSalaryCategories.FirstAsync(c => c.Id == catId);

        // 2. Simulate in-use via TripCostMatrix (ValidaCategoriaEnUso legacy rule)
        db.TripCostMatrices.Add(new TripCostMatrix
        {
            CompanyId = 1,
            OperatorCategory = existingCat.CategoryCode,
            VehicleConfiguration = "T3S2",
            Status = "ACTIVO"
        });
        await db.SaveChangesAsync();

        var blockedDelete = await service.DeleteLegacyOperatorClassificationAsync(catId, "ADMIN");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("Esta categoría no se puede eliminar porque ya se encuentra en uso");

        // 3. Deactivate trip cost record -> delete succeeds
        var matrix = await db.TripCostMatrices.FirstAsync();
        matrix.Status = "INACTIVO";
        await db.SaveChangesAsync();

        var okDelete = await service.DeleteLegacyOperatorClassificationAsync(catId, "ADMIN");
        okDelete.IsSuccess.Should().BeTrue();
        okDelete.Value.Should().Be("El registro se Eliminó correctamente");
    }

    [Fact]
    public async Task AbcClasificacionPedido_Should_EnforceUppercaseName_AndRequireIdOnDelete()
    {
        using var db = CreateDbContext("D0129_OrderClassification");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new FreightCommercialService(
            db,
            tenantMock.Object,
            policyMock.Object,
            NullLogger<FreightCommercialService>.Instance);

        var val = await new SaveOrderClassificationRequestValidator()
            .ValidateAsync(new SaveOrderClassificationRequest(0, "", false, null));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "Nombre es requerido");

        // 1. Create order classification with lowercase -> uppercase in entity
        var saveRes = await service.SaveOrderClassificationAsync(
            new SaveOrderClassificationRequest(0, "flete transfer local", true, "ADMIN"));
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Name.Should().Be("FLETE TRANSFER LOCAL");
        saveRes.Value.IsTransfer.Should().BeTrue();
        saveRes.Value.Message.Should().Be("Registro guardado con éxito");
        var id = saveRes.Value.Id;

        // 2. Delete with 0 id -> requires selection
        var zeroDel = await service.DeleteOrderClassificationAsync(0, "ADMIN");
        zeroDel.IsSuccess.Should().BeFalse();
        zeroDel.Error.Should().Be("Tiene que seleccionar un registro para eliminar");

        // 3. Delete valid record
        var okDel = await service.DeleteOrderClassificationAsync(id, "ADMIN");
        okDel.IsSuccess.Should().BeTrue();
        okDel.Value.Should().Be("Registro eliminado con éxito");
    }

    [Fact]
    public async Task AbcClasificacionPreventivo_Should_ManagePreventativeClassifications()
    {
        using var db = CreateDbContext("D0129_Preventative");
        var (_, policyMock) = CreateMocks(1);
        var service = new EquipmentChecklistService(db, policyMock.Object);

        var val = await new SaveLegacyPreventativeClassificationRequestValidator()
            .ValidateAsync(new SaveLegacyPreventativeClassificationRequest(0, "", "Desc", null));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "Nombre es requerido.");

        // 1. Create
        var saveRes = await service.SaveLegacyPreventativeClassificationAsync(1,
            new SaveLegacyPreventativeClassificationRequest(0, "Servicio Básico 15K", "Cambio de aceite y filtros", "MECH_USER"));
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Nombre.Should().Be("Servicio Básico 15K");
        saveRes.Value.Message.Should().Be("Se guardó correctamente.");
        var id = saveRes.Value.Id;

        // 2. Get by Id
        var getRes = await service.GetLegacyPreventativeClassificationByIdAsync(1, id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.Nombre.Should().Be("Servicio Básico 15K");

        // 3. Delete
        var delRes = await service.DeleteLegacyPreventativeClassificationAsync(1, id, "MECH_USER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se eliminó correctamente.");
    }

    [Fact]
    public async Task AbcClasificacionTareas_Should_ManageTaskClassifications_WithAccounts()
    {
        using var db = CreateDbContext("D0129_Tasks");
        var (_, policyMock) = CreateMocks(1);
        var service = new EquipmentChecklistService(db, policyMock.Object);

        var val = await new SaveLegacyTaskClassificationRequestValidator()
            .ValidateAsync(new SaveLegacyTaskClassificationRequest(0, "", 101, 202, "Ext", "Int", "Desc", null));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "Nombre es requerido.");

        // 1. Save with external and internal accounts
        var saveRes = await service.SaveLegacyTaskClassificationAsync(1,
            new SaveLegacyTaskClassificationRequest(0, "Frenos y Neumáticos", 501, 502, "MANT_EXT_FRENOS", "MANT_INT_FRENOS", "Servicio integral", "ING_MTTO"));
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Nombre.Should().Be("Frenos y Neumáticos");
        saveRes.Value.CtaMttoExt.Should().Be(501);
        saveRes.Value.CtaMttoInt.Should().Be(502);
        saveRes.Value.NomCtaMttoExt.Should().Be("MANT_EXT_FRENOS");
        saveRes.Value.NomCtaMttoInt.Should().Be("MANT_INT_FRENOS");
        saveRes.Value.Message.Should().Be("Guardado Correctamente");
        var id = saveRes.Value.Id;

        // 2. Delete
        var delRes = await service.DeleteLegacyTaskClassificationAsync(1, id, "ING_MTTO");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task AbcClientesComercial_Should_ManageCommercialClients_AndEnforceActiveRecordsLock()
    {
        using var db = CreateDbContext("D0129_CommercialClients");
        var (_, policyMock) = CreateMocks(1);
        var service = new BeneficiaryMasterService(db, policyMock.Object);

        var val = await new SaveCommercialClientLegacyRequestValidator()
            .ValidateAsync(new SaveCommercialClientLegacyRequest(
                0, true, false, false, false, false, false, "MORAL", "MEXICANA", "", "", "", null, null,
                null, null, null, null, null, null, null, null, null, null, null, null, null, 0m, 30, 0m,
                null, null, null, null, false, false, false, null, null, null, null));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "La razón social es obligatoria.");

        // 1. Create client
        var createReq = new SaveCommercialClientLegacyRequest(
            0, true, false, false, false, false, false, "MORAL", "MEXICANA",
            "Logística Monterrey SA de CV", "Logística Monterrey", "LMO010101ABC",
            null, null, "MEX", "Nuevo León", "Monterrey", "Centro", "Hidalgo", "100", null, "64000",
            "8180001122", "www.lmo.com", "contacto@lmo.com", "Juan Pérez", "Gerente",
            18.5m, 45, 500000m, "1105-001", null, null, "Cliente Premium", false, false, false,
            "CTE-001", "LMO", null, "ADMIN");

        var saveRes = await service.SaveCommercialClientLegacyAsync(createReq, 1, "ADMIN");
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.LegalName.Should().Be("Logística Monterrey SA de CV");
        saveRes.Value.CreditDays.Should().Be(45);
        saveRes.Value.CreditLimitAmount.Should().Be(500000m);
        saveRes.Value.Message.Should().Be("El beneficiario se guardó correctamente");
        var clientId = saveRes.Value.Id;

        // 2. Lock deletion with active CommercialFreightAgreement
        db.CommercialFreightAgreements.Add(new CommercialFreightAgreement
        {
            CompanyId = 1,
            CustomerId = clientId,
            AgreementFolio = "CONV-2026-001",
            AgreementName = "Convenio General",
            Status = "VIGENTE"
        });
        await db.SaveChangesAsync();

        var blockedDel = await service.DeleteCommercialClientLegacyAsync(clientId, 1, "ADMIN");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.Error.Should().Be("El beneficiario tiene registros por los cuales no se puede eliminar");

        // 3. Remove active agreement -> deletion succeeds
        var agr = await db.CommercialFreightAgreements.FirstAsync();
        agr.IsDeleted = true;
        await db.SaveChangesAsync();

        var okDel = await service.DeleteCommercialClientLegacyAsync(clientId, 1, "ADMIN");
        okDel.IsSuccess.Should().BeTrue();
        okDel.Value.Should().Be("El beneficiario ha sido eliminado");
    }
}
