using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01107CatalogServicesTests
{
    private static (VortexDbContext db, ITenantContext tenant) CreateDb(string prefix, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return (new VortexDbContext(options, tenantMock.Object), tenantMock.Object);
    }

    [Fact]
    public async Task ReturnTypes_ShouldNormalizeUppercaseGenerateCodeIsolateTenantAndBlockDeleteInUse()
    {
        var (db, tenant) = CreateDb("SubLotD01107_Return");
        await using var _ = db;
        var svc = new CommercialChannelsExecutiveService(db, Mock.Of<ITenantPolicyProvider>(), tenant);

        var created = await svc.SaveReturnTypeCatalogLegacyAsync(
            1, new SaveReturnTypeCatalogLegacyRequest(0, 1, " devolucion por rechazo ", null, "cliente", true, true), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Nombre.Should().Be("DEVOLUCION POR RECHAZO");
        created.Value.Code.Should().Be("DEV-0001");
        created.Value.Category.Should().Be("CLIENTE");
        created.Value.GeneratesCreditNote.Should().BeTrue();
        created.Value.RequiresClaimInspection.Should().BeTrue();

        var dup = await svc.SaveReturnTypeCatalogLegacyAsync(
            1, new SaveReturnTypeCatalogLegacyRequest(0, 1, "Devolucion por Rechazo"), "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var updated = await svc.SaveReturnTypeCatalogLegacyAsync(
            1, new SaveReturnTypeCatalogLegacyRequest(created.Value.Id, 1, "Devolucion Parcial", "DEV-PARC", "OPERATIVA", false, true), "ADMIN");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Code.Should().Be("DEV-PARC");

        var crossTenant = await svc.GetReturnTypeCatalogLegacyByIdAsync(2, created.Value.Id);
        crossTenant.IsSuccess.Should().BeFalse();
        crossTenant.ErrorCode.Should().Be("NOT_FOUND");

        db.ReturnOrderLegacyExtensions.Add(new ReturnOrderLegacyExtension
        {
            CompanyId = 1,
            ReturnTripOrderId = 10,
            ReturnTypeId = created.Value.Id
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteReturnTypeCatalogLegacyAsync(1, created.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");

        var second = await svc.SaveReturnTypeCatalogLegacyAsync(
            1, new SaveReturnTypeCatalogLegacyRequest(0, 1, "Sin Uso"), "ADMIN");
        var deleted = await svc.DeleteReturnTypeCatalogLegacyAsync(1, second.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        (await svc.GetReturnTypeCatalogLegacyByIdAsync(1, second.Value.Id)).ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task CompanyGroupTypes_ShouldReactivateDeletedRecordAndBlockDeleteWhenAssigned()
    {
        var (db, tenant) = CreateDb("SubLotD01107_GroupType");
        await using var _ = db;
        var svc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenant, NullLogger<CorporateGovernanceService>.Instance);

        var created = await svc.SaveCompanyGroupTypeLegacyAsync(
            1, new SaveCompanyGroupTypeLegacyRequest(0, 1, "holding", "Grupo corporativo"), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Nombre.Should().Be("HOLDING");

        var dup = await svc.SaveCompanyGroupTypeLegacyAsync(
            1, new SaveCompanyGroupTypeLegacyRequest(0, 1, "HOLDING", "Otro"), "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var deleted = await svc.DeleteCompanyGroupTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();

        var reactivated = await svc.SaveCompanyGroupTypeLegacyAsync(
            1, new SaveCompanyGroupTypeLegacyRequest(0, 1, "HOLDING", "Reactivado corporativo"), "ADMIN");
        reactivated.IsSuccess.Should().BeTrue();
        reactivated.Value.Id.Should().Be(created.Value.Id);
        reactivated.Value.Descripcion.Should().Be("REACTIVADO CORPORATIVO");

        db.CorporateCompanyGroups.Add(new CorporateCompanyGroup
        {
            CompanyId = 1,
            GroupCode = "GRP-01",
            GroupName = "Grupo Norte",
            GroupType = "HOLDING"
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteCompanyGroupTypeLegacyAsync(1, reactivated.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task PayrollIncidentTypes_ShouldEnforceDynamicHaceDevolucionesRuleAndAguinaldoGuard()
    {
        var (db, _) = CreateDb("SubLotD01107_PayrollInc");
        await using var _ = db;
        var svc = new PayrollIncidentsService(db, Enumerable.Empty<IPayrollIncidentsPolicy>());

        var disabledRule = await svc.GetIncidentTypeReturnRuleStatusLegacyAsync(1);
        disabledRule.IsSuccess.Should().BeTrue();
        disabledRule.Value.AllowsReturnGeneration.Should().BeFalse();

        var createdNoRule = await svc.SaveIncidentTypeLegacyAsync(
            1, new SavePayrollIncidentTypeLegacyRequest(0, 1, "Falta Injustificada", true), "ADMIN");
        createdNoRule.IsSuccess.Should().BeTrue();
        createdNoRule.Value.CanConfigureGeneratesReturn.Should().BeFalse();
        createdNoRule.Value.GeneraRetorno.Should().BeFalse();

        db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule
        {
            CompanyId = 1,
            WorkflowArea = "NOMINA",
            ValidationRuleCode = "HACE_DEVOLUCIONES",
            ValidationRuleName = "Habilita devoluciones en incidencias",
            IsActiveForCompany = true
        });
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 2,
            ParameterKey = "HACE_DEVOLUCIONES",
            ParameterName = "Genera devoluciones",
            ParameterValue = "SI"
        });
        await db.SaveChangesAsync();

        var enabledC1 = await svc.GetIncidentTypeReturnRuleStatusLegacyAsync(1);
        enabledC1.Value.AllowsReturnGeneration.Should().BeTrue();
        var enabledC2 = await svc.GetIncidentTypeReturnRuleStatusLegacyAsync(2);
        enabledC2.Value.AllowsReturnGeneration.Should().BeTrue();

        var updatedWithRule = await svc.SaveIncidentTypeLegacyAsync(
            1, new SavePayrollIncidentTypeLegacyRequest(createdNoRule.Value.Id, 1, "Falta con Devolucion", true), "ADMIN");
        updatedWithRule.IsSuccess.Should().BeTrue();
        updatedWithRule.Value.CanConfigureGeneratesReturn.Should().BeTrue();
        updatedWithRule.Value.GeneraRetorno.Should().BeTrue();

        db.AguinaldoIncidentImpactConfigs.Add(new AguinaldoIncidentImpactConfig
        {
            CompanyId = 1,
            IncidentTypeId = createdNoRule.Value.Id,
            IncidentTypeCode = createdNoRule.Value.Code,
            IncidentTypeName = updatedWithRule.Value.Nombre
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteIncidentTypeLegacyAsync(1, createdNoRule.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task ClientIncidentTypes_ShouldCrudNormalizeAndBlockDeleteInUse()
    {
        var (db, tenant) = CreateDb("SubLotD01107_ClientInc");
        await using var _ = db;
        var svc = new TripOperationalIncidentService(
            db, tenant, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripOperationalIncidentService>.Instance);

        var created = await svc.SaveClientIncidentTypeLegacyCatalogAsync(
            1, new SaveClientIncidentTypeLegacyRequest(0, 1, " retraso en rampa ", null, "Patio", true), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Descripcion.Should().Be("RETRASO EN RAMPA");
        created.Value.Code.Should().Be("CLI-0001");
        created.Value.BillingImpact.Should().BeTrue();

        var dup = await svc.SaveClientIncidentTypeLegacyCatalogAsync(
            1, new SaveClientIncidentTypeLegacyRequest(0, 1, "RETRASO EN RAMPA"), "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var listed = await svc.ListClientIncidentTypesLegacyCatalogAsync(1, "RAMPA");
        listed.Value.Should().ContainSingle(x => x.Id == created.Value.Id);

        db.ClientIncidentReportRecords.Add(new ClientIncidentReportRecord
        {
            CompanyId = 1,
            ClientIncidentTypeId = created.Value.Id,
            ClientName = "Cliente Demo"
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteClientIncidentTypeLegacyCatalogAsync(1, created.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task TireTypes_ShouldAutoComposeNameValidateDepthAndBlockDeleteInUse()
    {
        var (db, tenant) = CreateDb("SubLotD01107_TireType");
        await using var _ = db;
        var svc = new TireLifecycleService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenant,
            NullLogger<TireLifecycleService>.Instance,
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.CreateTireMasterRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.MountTireRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.UnmountTireRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.RecordTireLifecycleInspectionRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.CreateRetreadOrderRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.ReceiveRetreadOrderRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.ScrapTireRequest>>());

        var badDepth = await svc.SaveTireTypeLegacyAsync(
            1, new SaveTireTypeCatalogLegacyRequest(0, 1, "Michelin", "XZA3", "295/75R22.5", 33, 180000m), "ADMIN");
        badDepth.IsSuccess.Should().BeFalse();

        var badKm = await svc.SaveTireTypeLegacyAsync(
            1, new SaveTireTypeCatalogLegacyRequest(0, 1, "Michelin", "XZA3", "295/75R22.5", 24, -1m), "ADMIN");
        badKm.IsSuccess.Should().BeFalse();

        var created = await svc.SaveTireTypeLegacyAsync(
            1, new SaveTireTypeCatalogLegacyRequest(0, 1, "Michelin", "XZA3", "295/75R22.5", 24, 185000.50m, null, "R", 3200, "L"), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Nombre.Should().Be("MICHELIN XZA3 295/75R22.5 3200 L");
        created.Value.VidaUtilEstimadaKm.Should().Be(185000.50m);

        var filtered = await svc.ListTireTypesLegacyAsync(1, marca: "MICHELIN", medida: "295/75R22.5");
        filtered.Value.Should().ContainSingle(t => t.Id == created.Value.Id);

        db.TireAssetCatalogRecords.Add(new TireAssetCatalogRecord
        {
            CompanyId = 1,
            TireCode = "LL-107",
            TireSeries = "SER-107",
            TireTypeId = created.Value.Id
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteTireTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task MovementTypes_ShouldValidateOperatorRateDecimalCrudAndIsolateTenant()
    {
        var (db, _) = CreateDb("SubLotD01107_MoveType");
        await using var _ = db;
        var svc = new TripInTransitAuditService(db, Mock.Of<ITenantPolicyProvider>());

        var badRate = await svc.SaveMovementTypeLegacyAsync(
            1, new SaveTripMovementTypeLegacyRequest(0, 1, "Vacio", -5m), "ADMIN");
        badRate.IsSuccess.Should().BeFalse();

        var created = await svc.SaveMovementTypeLegacyAsync(
            1, new SaveTripMovementTypeLegacyRequest(0, 1, " viaje cargado ", 1450.75m, null, true, true), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Nombre.Should().Be("VIAJE CARGADO");
        created.Value.MovementCode.Should().Be("MV-0001");
        created.Value.PagoOperador.Should().Be(1450.75m);

        var dup = await svc.SaveMovementTypeLegacyAsync(
            1, new SaveTripMovementTypeLegacyRequest(0, 1, "VIAJE CARGADO", 100m), "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var updated = await svc.SaveMovementTypeLegacyAsync(
            1, new SaveTripMovementTypeLegacyRequest(created.Value.Id, 1, "Viaje Local", 1600.25m, "MV-LOC", false, false), "ADMIN");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.PagoOperador.Should().Be(1600.25m);

        (await svc.GetMovementTypeLegacyByIdAsync(2, created.Value.Id)).ErrorCode.Should().Be("NOT_FOUND");

        var deleted = await svc.DeleteMovementTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        (await svc.ListMovementTypesLegacyAsync(1)).Value.Should().BeEmpty();
    }
}
