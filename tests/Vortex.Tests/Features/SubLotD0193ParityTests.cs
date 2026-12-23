using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Distribution.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0193ParityTests
{
    private const int TenantA = 101;
    private const int TenantB = 202;

    private static VortexDbContext CreateDb(string name)
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);
        db.Companies.AddRange(
            new Company(TenantA, "Vortex Norte", "Vortex Norte", "VTXN010101AAA"),
            new Company(TenantB, "Vortex Sur", "Vortex Sur", "VTXS010101AAA"));
        db.SaveChanges();
        return db;
    }

    private static ITenantContext CreateTenant(int companyId)
    {
        var mock = new Mock<ITenantContext>();
        mock.SetupGet(t => t.CurrentCompanyId).Returns(companyId);
        mock.SetupGet(t => t.CurrentUser).Returns("AUDITOR");
        return mock.Object;
    }

    private static ThirdPartyCarrierService CreateCarrierService(VortexDbContext db, int companyId = TenantA) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId), NullLogger<ThirdPartyCarrierService>.Instance);

    private static ProcurementWorkflowService CreateProcurementService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<ProcurementWorkflowService>.Instance);

    private static DealerNetworkAndPricingService CreateDealerService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateAutomotiveDealerRequest>>(),
            Mock.Of<IValidator<CreateDealerClientRelationshipRequest>>(),
            Mock.Of<IValidator<RegisterDealerTransitUnitRequest>>(),
            Mock.Of<IValidator<CreateFreightOrderPricingRequest>>(),
            Mock.Of<IValidator<ModifyFreightOrderPricingRequest>>(),
            Mock.Of<IValidator<CreateCommercialAgreementPricingRequest>>(),
            Mock.Of<IValidator<CreateDirectPaymentAgreementRequest>>(),
            Mock.Of<IValidator<CreateLogisticsProjectRequest>>(),
            Mock.Of<IValidator<CreateDistributionPlacementOrderRequest>>());

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId = TenantA) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId), NullLogger<CorporateGovernanceService>.Instance);

    private static ExtraordinaryExpenseAuditService CreateAuditService(VortexDbContext db)
    {
        var policy = new Mock<IExtraordinaryExpenseAuditPolicy>();
        policy.Setup(p => p.GetMaxUnapprovedExpenseReceiptThreshold(It.IsAny<int>())).Returns(10000m);
        var provider = new Mock<ITenantPolicyProvider>();
        provider.Setup(p => p.GetPolicy<IExtraordinaryExpenseAuditPolicy>(It.IsAny<int>())).Returns(policy.Object);
        return new(db, provider.Object);
    }

    private static WarehousePartsRequisitionService CreateWarehouseService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<WarehousePartsRequisitionService>.Instance);

    [Fact]
    public async Task AbcPropietarios_Should_ValidateRfcBonusesCsdAndSubSectionsWithTenantIsolation()
    {
        await using var db = CreateDb(nameof(AbcPropietarios_Should_ValidateRfcBonusesCsdAndSubSectionsWithTenantIsolation));
        var svc = CreateCarrierService(db);

        var baseBonus = new FleetOwnerBonusConfigDto(false, false, 0, false, false, 0m, false, 0, 0m, false, 0m, false, false, 0, 0m);
        var baseConcepts = new FleetOwnerBonusConceptMappingDto(0, "", 0, "", 0, "", 0, "", 0, "", 0, "");

        var badRfcDate = await svc.SaveFleetOwnerLegacyAsync(new SaveFleetOwnerLegacyRequest(
            0, TenantA, "Permisionario Prueba", "ABCD991399AA1", 10m, true, false, 0m, 0, "",
            "", "", "", "", "", true, false, false, false, false, false, false, false, false, false,
            "MEXICO", 1, "NL", 1, "MTY", "", "", "", "", "64000", "PERM", "601", "64000", baseBonus, baseConcepts));
        badRfcDate.IsSuccess.Should().BeFalse();
        badRfcDate.Error.Should().Contain("no contiene una fecha válida");

        var missingBonus = await svc.SaveFleetOwnerLegacyAsync(new SaveFleetOwnerLegacyRequest(
            0, TenantA, "Permisionario Prueba", "XAXX010101000", 10m, true, true, 0m, 0, "",
            "", "", "", "", "", true, false, false, false, false, false, false, false, false, false,
            "MEXICO", 1, "NL", 1, "MTY", "", "", "", "", "64000", "PERM", "601", "64000",
            baseBonus with { BonoFinSemana = true, ViajeBonoFinSemana = 0, ImporteBonoFinSemana = 0m }, baseConcepts));
        missingBonus.IsSuccess.Should().BeFalse();
        missingBonus.Error.Should().Contain("Bono Fin Semana");

        var created = await svc.SaveFleetOwnerLegacyAsync(new SaveFleetOwnerLegacyRequest(
            0, TenantA, "Autotransportes Beta", "ABE900115AB1", 12.5m, true, true, 1500m, 42, "4200-FLETE",
            "Obs", "PAT-01", "POL", "USER1", "FISCAL", true, true, false, true, true, true, false, false, false, false,
            "MEXICO", 19, "NUEVO LEON", 1, "MONTERREY", "CENTRO", "JUAREZ", "100", "", "64000", "AUTOTRANSPORTES BETA", "624", "64000",
            baseBonus with { BonoFinSemana = true, ViajeBonoFinSemana = 2, ImporteBonoFinSemana = 500m }, baseConcepts, "USER1"));
        created.IsSuccess.Should().BeTrue();
        var ownerId = created.Value!.Id;

        var dupRfc = await svc.SaveFleetOwnerLegacyAsync(new SaveFleetOwnerLegacyRequest(
            0, TenantA, "Otro Nombre", "ABE900115AB1", 5m, true, false, 0m, 0, "",
            "", "", "", "", "", false, false, false, false, false, false, false, false, false, false,
            "MEXICO", 19, "NUEVO LEON", 1, "MONTERREY", "", "", "", "", "64000", "OTRO", "601", "64000", baseBonus, baseConcepts));
        dupRfc.IsSuccess.Should().BeFalse();
        dupRfc.Error.Should().Be("El RFC ya está registrado");

        using var rsa = RSA.Create(2048);
        var certReq = new CertificateRequest("CN=VortexTest", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var cert = certReq.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(90));
        var cerBytes = cert.Export(X509ContentType.Cert);

        var cerUpload = await svc.UploadOwnerCerAsync(TenantA, ownerId, new UploadFleetOwnerCsdFileRequest("CSD.cer", cerBytes, "USER1"));
        cerUpload.IsSuccess.Should().BeTrue();
        cerUpload.Value!.HasCerFile.Should().BeTrue();
        cerUpload.Value.CerExpirationDateUtc.Should().NotBeNull();

        var pwdRes = await svc.SaveOwnerCsdPasswordAsync(TenantA, ownerId, new SaveFleetOwnerCsdPasswordRequest("Secr3t#", "USER1"));
        pwdRes.IsSuccess.Should().BeTrue();
        pwdRes.Value!.HasCsdPassword.Should().BeTrue();

        var c1 = await svc.AddOwnerAdditionalConceptAsync(TenantA, new SaveFleetOwnerAdditionalConceptRequest(ownerId, "FORANEO", true, false, 350m, "USER1"));
        c1.IsSuccess.Should().BeTrue();
        var lt = await svc.AddOwnerLocalTripRateAsync(TenantA, new SaveFleetOwnerLocalTripRateRequest(ownerId, 1, 5, 420m, "USER1"));
        lt.IsSuccess.Should().BeTrue();
        var bk = await svc.AddOwnerBankAccountAsync(TenantA, new SaveFleetOwnerBankAccountRequest(ownerId, "BBVA", "12345", "012345678901234567", "MXN", "BETA", "USER1"));
        bk.IsSuccess.Should().BeTrue();

        var crossTenant = await svc.GetFleetOwnerLegacyByIdAsync(TenantB, ownerId);
        crossTenant.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcProveedoresGarantia_Should_UpsertListAndSoftDeletePerTenant()
    {
        await using var db = CreateDb(nameof(AbcProveedoresGarantia_Should_UpsertListAndSoftDeletePerTenant));
        var svc = CreateProcurementService(db);

        var saved = await svc.SaveWarrantyProviderLegacyAsync(new SaveWarrantyProviderLegacyRequest(
            0, TenantA, "Garantías Kenworth Norte", "Luis Garza", "8180001122", "Av Industrial 100", "garantias@norte.mx", "USER1"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.ContactName.Should().Be("Luis Garza");

        var updated = await svc.SaveWarrantyProviderLegacyAsync(new SaveWarrantyProviderLegacyRequest(
            saved.Value.Id, TenantA, "Garantías Kenworth Norte SA", "Luis Garza Jr", "8180009999", "Av Industrial 200", "garantias@norte.mx", "USER1"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Address.Should().Be("Av Industrial 200");

        var crossGet = await svc.GetWarrantyProviderLegacyByIdAsync(TenantB, saved.Value.Id);
        crossGet.IsSuccess.Should().BeFalse();

        var del = await svc.DeleteWarrantyProviderLegacyAsync(TenantA, saved.Value.Id, "USER1");
        del.IsSuccess.Should().BeTrue();
        (await svc.ListWarrantyProvidersLegacyAsync(TenantA)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcProyectos_Should_UpsertListAndSoftDeletePerTenant()
    {
        await using var db = CreateDb(nameof(AbcProyectos_Should_UpsertListAndSoftDeletePerTenant));
        var svc = CreateDealerService(db);

        var saved = await svc.SaveLogisticsProjectLegacyAsync(new SaveLogisticsProjectLegacyRequest(
            0, TenantA, 55, "ARMADORA NORTE", "Proyecto Dedicado Bajio", "USER1"));
        saved.IsSuccess.Should().BeTrue();

        var fetched = await svc.GetLogisticsProjectLegacyByIdAsync(TenantA, saved.Value!.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value!.ProjectName.Should().Be("Proyecto Dedicado Bajio");

        var cross = await svc.DeleteLogisticsProjectLegacyAsync(TenantB, saved.Value.Id, "USER2");
        cross.IsSuccess.Should().BeFalse();

        var del = await svc.DeleteLogisticsProjectLegacyAsync(TenantA, saved.Value.Id, "USER1");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Registro Eliminado.");
    }

    [Fact]
    public async Task AbcPuestos_Should_BlockDeleteWhenAssignedToEmployeeAndAllowWhenFree()
    {
        await using var db = CreateDb(nameof(AbcPuestos_Should_BlockDeleteWhenAssignedToEmployeeAndAllowWhenFree));
        var svc = CreateGovernanceService(db, TenantA);

        var pos = await svc.SaveJobPositionLegacyAsync(new SaveJobPositionLegacyRequest(
            0, TenantA, 0, "OPERADOR QUINTA RUEDA", 5, 1, "CLASE_IV", "Operación foránea", "Conducir", "Licencia E", "USER1"));
        pos.IsSuccess.Should().BeTrue();
        pos.Value!.MinimumRequiredCount.Should().Be(5);

        db.EmployeeMasters.Add(new EmployeeMaster
        {
            CompanyId = TenantA,
            EmployeeNumber = "EMP-01",
            FirstName = "Juan",
            LastName = "Perez",
            FullName = "Juan Perez",
            PositionId = pos.Value.Id,
            PositionTitle = pos.Value.Title
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteJobPositionLegacyAsync(TenantA, pos.Value.Id, "USER1");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("POSITION_IN_USE");
        blocked.Error.Should().Contain("Puesto Utilizado en Trabajadores");

        var freePos = await svc.SaveJobPositionLegacyAsync(new SaveJobPositionLegacyRequest(
            0, TenantA, 0, "AUXILIAR TEMPORAL", 1, 99, "CLASE_I", "Apoyo", "Archivo", "Office", "USER1"));
        var deleted = await svc.DeleteJobPositionLegacyAsync(TenantA, freePos.Value!.Id, "USER1");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro Eliminado");
    }

    [Fact]
    public async Task AbcReciboGastosExtraordinarios_Should_HandlePendingSaveLockAndCancelRelease()
    {
        await using var db = CreateDb(nameof(AbcReciboGastosExtraordinarios_Should_HandlePendingSaveLockAndCancelRelease));
        var svc = CreateAuditService(db);

        var e1 = new ExtraordinaryExpense { CompanyId = TenantA, Folio = "GE-1", ConceptId = 1, ConceptName = "TALACHA", DriverEmployeeId = 77, DriverFullName = "Pedro", Amount = 450m, ExpenseType = 1, ExpenseDateUtc = DateTime.UtcNow };
        var e2 = new ExtraordinaryExpense { CompanyId = TenantA, Folio = "GE-2", ConceptId = 2, ConceptName = "DESCUENTO", DriverEmployeeId = 77, DriverFullName = "Pedro", Amount = 100m, ExpenseType = -1, ExpenseDateUtc = DateTime.UtcNow };
        db.ExtraordinaryExpenses.AddRange(e1, e2);
        await db.SaveChangesAsync();

        var saved = await svc.SavePendingExpenseReceiptLegacyAsync(new SavePendingExtraordinaryReceiptLegacyRequest(
            0, TenantA, 77, "Pedro", DateTime.UtcNow.AddDays(-7), DateTime.UtcNow, 0, Array.Empty<int>(), "USER1"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.PaidDaysCount.Should().Be(7);
        saved.Value.TotalPerceptionsMxn.Should().Be(450m);
        saved.Value.TotalDeductionsMxn.Should().Be(100m);
        saved.Value.NetTotalMxn.Should().Be(350m);

        var unlink = await svc.UnlinkExpenseFromReceiptLegacyAsync(TenantA, saved.Value.Id, e2.Id, "USER1");
        unlink.IsSuccess.Should().BeTrue();

        var markPaid = await svc.MarkExpenseReceiptForPaymentSignatureAsync(TenantA, saved.Value.Id, "USER1", lockAsPaidOrDeposited: true);
        markPaid.IsSuccess.Should().BeTrue();
        markPaid.Value!.IsModifiable.Should().BeFalse();

        var updateLocked = await svc.SavePendingExpenseReceiptLegacyAsync(new SavePendingExtraordinaryReceiptLegacyRequest(
            saved.Value.Id, TenantA, 77, "Pedro", DateTime.UtcNow.AddDays(-5), DateTime.UtcNow, 5, Array.Empty<int>(), "USER1"));
        updateLocked.IsSuccess.Should().BeFalse();
        updateLocked.Error.Should().Contain("no es modificable");

        var cancelPaid = await svc.CancelExpenseReceiptLegacyAsync(TenantA, saved.Value.Id, "USER1");
        cancelPaid.IsSuccess.Should().BeFalse();
        cancelPaid.Error.Should().Contain("ya fue Pagado");

        var rec2 = await svc.SavePendingExpenseReceiptLegacyAsync(new SavePendingExtraordinaryReceiptLegacyRequest(
            0, TenantA, 77, "Pedro", DateTime.UtcNow.AddDays(-3), DateTime.UtcNow, 3, Array.Empty<int>(), "USER1"));
        var cancelled = await svc.CancelExpenseReceiptLegacyAsync(TenantA, rec2.Value!.Id, "USER1");
        cancelled.IsSuccess.Should().BeTrue();
        (await db.ExtraordinaryExpenses.FindAsync(e2.Id))!.ReceiptId.Should().BeNull();
    }

    [Fact]
    public async Task AbcRecuperaArticulo_Should_AuthorizeEnforceRemainingAndCancelRecovery()
    {
        await using var db = CreateDb(nameof(AbcRecuperaArticulo_Should_AuthorizeEnforceRemainingAndCancelRecovery));
        var svc = CreateWarehouseService(db);

        var req = await svc.CreateRecoveryRequisitionLegacyAsync(new CreateWorkshopPartRecoveryRequisitionRequest(
            TenantA, "OT-2026-01", 900, 3, "ALMACEN MTY", 501, "FILTRO DIESEL", "TALLER", "MECANICO", "Sobrante", 10m), "USER1");
        req.IsSuccess.Should().BeTrue();

        var auth = await svc.AuthorizeRecoveryRequisitionLegacyAsync(TenantA, req.Value!.Id, "SUPERVISOR");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.Status.Should().Be("AUTORIZADO");

        var over = await svc.SaveRecoveryEntryLegacyAsync(new SaveWorkshopPartRecoveryEntryRequest(
            TenantA, req.Value.Id, 900, 3, 501, "MEC1", "ALM1", 12m, "USER1"));
        over.IsSuccess.Should().BeFalse();
        over.Error.Should().Contain("excede la diferencia");

        var entry = await svc.SaveRecoveryEntryLegacyAsync(new SaveWorkshopPartRecoveryEntryRequest(
            TenantA, req.Value.Id, 900, 3, 501, "MEC1", "ALM1", 6m, "USER1"));
        entry.IsSuccess.Should().BeTrue();

        var detail = await svc.GetRecoveryRequisitionLegacyByIdAsync(TenantA, req.Value.Id);
        detail.Value!.RemainingDifference.Should().Be(4m);

        var del = await svc.DeleteRecoveryEntryLegacyAsync(TenantA, entry.Value!.Id, "USER1");
        del.IsSuccess.Should().BeTrue();
        var afterDel = await svc.GetRecoveryRequisitionLegacyByIdAsync(TenantA, req.Value.Id);
        afterDel.Value!.RemainingDifference.Should().Be(10m);

        var cross = await svc.GetRecoveryRequisitionLegacyByIdAsync(TenantB, req.Value.Id);
        cross.IsSuccess.Should().BeFalse();
    }
}
