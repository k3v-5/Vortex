using System;
using System.Threading.Tasks;
using Vortex.Application.Features.Security.DTOs;
using Vortex.Application.Features.Security.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class SecurityAndRiskManagementTests
{
    private readonly DefaultSecurityEscortPolicy _defaultPolicy = new();
    private readonly StrictProfileSecurityEscortPolicy _vortexPolicy = new();

    private static (VortexDbContext Context, ISecurityEscortService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultSecurityEscortPolicy>();
        services.AddTransient<StrictProfileSecurityEscortPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<ISecurityEscortService, SecurityEscortService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<ISecurityEscortService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void EvaluateEscortRequirement_DefaultPolicy_RequiresArmedPatrolAbove3Million()
    {

        var result = _defaultPolicy.EvaluateEscortRequirement(3_500_000.0m, false, "Monterrey - Laredo");

        result.RequiresEscort.Should().BeTrue();
        result.RecommendedEscortType.Should().Be("PATRULLA_ARMADA_FISICA");
        result.SecurityLevel.Should().Be("STANDARD_SICT");
    }

    [Fact]
    public void EvaluateEscortRequirement_DefaultPolicy_RequiresSatelliteEscortAbove1Point5Million()
    {

        var result = _defaultPolicy.EvaluateEscortRequirement(1_800_000.0m, false, "Monterrey - Saltillo");

        result.RequiresEscort.Should().BeTrue();
        result.RecommendedEscortType.Should().Be("CUSTODIA_SATELITAL_DEDICADA");
    }

    [Fact]
    public void EvaluateEscortRequirement_DefaultPolicy_NoEscortForStandardCargo()
    {

        var result = _defaultPolicy.EvaluateEscortRequirement(500_000.0m, false, "Monterrey - Saltillo");

        result.RequiresEscort.Should().BeFalse();
        result.RecommendedEscortType.Should().Be("NINGUNA");
    }

    [Fact]
    public void EvaluateEscortRequirement_VortexPolicy_RequiresDedicatedEscortInHighRiskCorridorRegardlessOfValue()
    {

        var result = _vortexPolicy.EvaluateEscortRequirement(200_000.0m, false, "Autopista Arco Norte");

        result.RequiresEscort.Should().BeTrue();
        result.RecommendedEscortType.Should().Be("CUSTODIA_SATELITAL_DEDICADA");
        result.SecurityLevel.Should().Be("STRICT_VTXSEC_BASC");
    }

    [Fact]
    public void EvaluateEscortRequirement_VortexPolicy_RequiresDualConvoyForHighValueInHighRiskCorridor()
    {

        var result = _vortexPolicy.EvaluateEscortRequirement(1_500_000.0m, false, "Puebla - Arco Norte");

        result.RequiresEscort.Should().BeTrue();
        result.RecommendedEscortType.Should().Be("CONVOY_DUAL_SATELITAL_ARMADA");
    }

    [Fact]
    public void EvaluateEscortRequirement_VortexPolicy_RequiresDedicatedEscortForNightTravel()
    {

        var result = _vortexPolicy.EvaluateEscortRequirement(400_000.0m, true, "Querétaro - SLP");

        result.RequiresEscort.Should().BeTrue();
        result.RecommendedEscortType.Should().Be("CUSTODIA_SATELITAL_DEDICADA");
        result.Reason.Should().Contain("Horario nocturno");
    }

    [Fact]
    public void EvaluateEngineCutSafety_DefaultPolicy_BlocksAtHighSpeed()
    {

        var result = _defaultPolicy.EvaluateEngineCutSafety(55.0, "DESVIO_RUTA_ALTO_RIESGO");

        result.IsAllowed.Should().BeFalse();
        result.SafetyProtocol.Should().Be("BLOQUEADO_POR_VELOCIDAD");
        result.Message.Should().Contain("Riesgo vial");
    }

    [Fact]
    public void EvaluateEngineCutSafety_DefaultPolicy_AllowsAtSafeSpeedOrC5Confirmation()
    {

        var result1 = _defaultPolicy.EvaluateEngineCutSafety(20.0, "DESVIO_RUTA");
        result1.IsAllowed.Should().BeTrue();
        result1.SafetyProtocol.Should().Be("DESACELERACION_CONTROLADA");

        var result2 = _defaultPolicy.EvaluateEngineCutSafety(80.0, "CONFIRMACION_ROBO_C5");
        result2.IsAllowed.Should().BeTrue();
        result2.SafetyProtocol.Should().Be("INMEDIATO_SIN_RESTRICCION");
    }

    [Fact]
    public void EvaluateEngineCutSafety_VortexPolicy_AllowsImmediateAtAnySpeedForHighEmergency()
    {

        var result = _vortexPolicy.EvaluateEngineCutSafety(85.0, "DETECCION_JAMMER_GPS");

        result.IsAllowed.Should().BeTrue();
        result.SafetyProtocol.Should().Be("INMEDIATO_SIN_RESTRICCION");
        result.Message.Should().Contain("alta emergencia");
    }

    [Fact]
    public void CalculateOperatorLiability_DefaultPolicy_Charges10PercentCappedAt8000()
    {

        var claim = new AccidentClaimRecord
        {
            IsCompanyAtFault = true,
            Severity = "MODERADO",
            InsuranceDeductibleCostMxn = 120_000.0m 
        };

        var result = _defaultPolicy.CalculateOperatorLiability(claim);

        result.ShouldChargeOperator.Should().BeTrue();
        result.ChargeAmountMxn.Should().Be(8_000.0m);
    }

    [Fact]
    public void CalculateOperatorLiability_DefaultPolicy_NoChargeWhenNotAtFault()
    {

        var claim = new AccidentClaimRecord
        {
            IsCompanyAtFault = false,
            Severity = "GRAVE",
            InsuranceDeductibleCostMxn = 50_000.0m
        };

        var result = _defaultPolicy.CalculateOperatorLiability(claim);

        result.ShouldChargeOperator.Should().BeFalse();
        result.ChargeAmountMxn.Should().Be(0.0m);
    }

    [Fact]
    public void CalculateOperatorLiability_VortexPolicy_Charges20PercentForGraveSeverity()
    {

        var claim = new AccidentClaimRecord
        {
            IsCompanyAtFault = true,
            Severity = "GRAVE",
            InsuranceDeductibleCostMxn = 50_000.0m 
        };

        var result = _vortexPolicy.CalculateOperatorLiability(claim);

        result.ShouldChargeOperator.Should().BeTrue();
        result.ChargeAmountMxn.Should().Be(10_000.0m);
        result.LegalBasisDescription.Should().Contain("Seguridad");
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesSecurityPolicyPerCompany()
    {

        var (_, _, provider) = CreateTestEnvironment(1);

        var policyCompany1 = provider.GetPolicy<ISecurityEscortAndRiskPolicy>(1);
        var policyCompany2 = provider.GetPolicy<ISecurityEscortAndRiskPolicy>(2);

        policyCompany1.Should().BeOfType<DefaultSecurityEscortPolicy>();
        policyCompany2.Should().BeOfType<StrictProfileSecurityEscortPolicy>();
    }

    [Fact]
    public async Task SecurityEscortService_CreateAccidentClaim_CalculatesLiabilityAndFolio()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        var request = new CreateAccidentClaimRequest(
            InsuranceClaimNumber: "QUA-12345",
            InsuranceCompany: "Quálitas",
            AssignmentOrderId: 101,
            OrderFolio: "ORD-101",
            UnitId: 5,
            TractorEconomicNumber: "TR-505",
            Trailer1EconomicNumber: "REM-202",
            OperatorId: 12,
            OperatorName: "Mateo Valdés",
            IncidentDateUtc: DateTime.UtcNow.AddDays(-1),
            LocationDescription: "Km 33 Carretera Monterrey - Saltillo",
            Latitude: 25.5,
            Longitude: -100.8,
            IncidentType: "COLISION_TRANSITO",
            Severity: "MODERADO",
            HasInjuries: false,
            HasFatalities: false,
            IsCompanyAtFault: true,
            TowingCostMxn: 5000.0m,
            TrafficFinesCostMxn: 2000.0m,
            MaintenanceRepairCostMxn: 25000.0m,
            InsuranceDeductibleCostMxn: 30000.0m,
            AdjusterName: "Ing. Perez",
            AdjusterPhone: "81-2233-4455",
            Notes: "Choque por alcance");

        var result = await service.CreateAccidentClaimAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("SIN-2026-");
        result.Value.WithOperatorCharge.Should().BeTrue();
        result.Value.OperatorChargeAmountMxn.Should().Be(3000.0m); 
        result.Value.TotalIncidentCostMxn.Should().Be(62000.0m);
    }

    [Fact]
    public async Task SecurityEscortService_CreateSecurityEscort_EvaluatesPolicyAndSaves()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        var request = new CreateSecurityEscortRequest(
            AssignmentOrderId: 202,
            OrderFolio: "ORD-202",
            CustomerName: "Sony Electronics México",
            CargoValueMxn: 3_500_000.0m,
            IsNightTravel: false,
            TractorEconomicNumber: "TR-888",
            TrailerEconomicNumber: "REM-888",
            OperatorName: "Luis Estrada",
            EscortType: "AUTO",
            SecurityVendorName: "Seguridad Privada Especializada",
            EscortVehiclePlates: "NL-7766-C",
            LeadOfficerName: "Oficial Ramos",
            LeadOfficerPhone: "81-9988-7766",
            RouteOrigin: "Guadalajara JAL",
            RouteDestination: "Nuevo Laredo TAMS",
            HighRiskCorridorName: "Corredor Central",
            ScheduledStartUtc: DateTime.UtcNow.AddHours(4));

        var result = await service.CreateSecurityEscortAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("CUST-2026-");
        result.Value.EscortType.Should().Be("PATRULLA_ARMADA_FISICA"); 
        result.Value.Status.Should().Be("PROGRAMADA");
    }

    [Fact]
    public async Task SecurityEscortService_RequestEngineCut_ValidatesSafetyAndUpdatesStatus()
    {

        var (context, service, _) = CreateTestEnvironment(1);

        var unsafeRequest = new RequestEngineCutRequest(
            UnitId: 10,
            TractorEconomicNumber: "TR-110",
            TriggerReason: "DESVIO_RUTA_ALTO_RIESGO",
            RequestedBy: "OPERADOR_C2",
            AuthorizedBy: "SUPERVISOR",
            ExecutionType: "SEGURO_DESACELERACION_GRADUAL",
            CurrentSpeedKmH: 70.0, 
            Latitude: 25.1,
            Longitude: -100.2,
            LocationDescription: "Autopista Nacional");

        var unsafeResult = await service.RequestEngineCutAsync(1, unsafeRequest);
        unsafeResult.IsSuccess.Should().BeFalse();
        unsafeResult.ErrorCode.Should().Be("UNSAFE_ENGINE_CUT");

        var safeRequest = new RequestEngineCutRequest(
            UnitId: 10,
            TractorEconomicNumber: "TR-110",
            TriggerReason: "DESVIO_RUTA_ALTO_RIESGO",
            RequestedBy: "OPERADOR_C2",
            AuthorizedBy: "SUPERVISOR",
            ExecutionType: "SEGURO_DESACELERACION_GRADUAL",
            CurrentSpeedKmH: 22.0,
            Latitude: 25.1,
            Longitude: -100.2,
            LocationDescription: "Autopista Nacional");

        var safeResult = await service.RequestEngineCutAsync(1, safeRequest);
        safeResult.IsSuccess.Should().BeTrue();
        safeResult.Value.Status.Should().Be("COMANDO_ENVIADO_AVL");
        safeResult.Value.Folio.Should().StartWith("PARO-2026-");
    }

    [Fact]
    public async Task SecurityEscortService_RestoreEngineCut_SetsRestoredState()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        var cutRequest = new RequestEngineCutRequest(
            UnitId: 15,
            TractorEconomicNumber: "TR-315",
            TriggerReason: "CONFIRMACION_ROBO_C5",
            RequestedBy: "OPERADOR_C2",
            AuthorizedBy: "COORDINADOR",
            ExecutionType: "INMEDIATO_VELOCIDAD_CERO",
            CurrentSpeedKmH: 0.0,
            Latitude: 25.1,
            Longitude: -100.2,
            LocationDescription: "Parador Seguro");

        var cut = await service.RequestEngineCutAsync(1, cutRequest);
        cut.IsSuccess.Should().BeTrue();

        var restoreResult = await service.RestoreEngineCutAsync(1, cut.Value.Id, new RestoreEngineCutRequest("ING_SOPORTE", "Inspección física aprobada y unidad asegurada"));

        restoreResult.IsSuccess.Should().BeTrue();
        restoreResult.Value.Status.Should().Be("MOTOR_RESTABLECIDO");
        restoreResult.Value.RestoredAtUtc.Should().NotBeNull();
        restoreResult.Value.RestoredBy.Should().Be("ING_SOPORTE");
    }

    [Fact]
    public async Task SecurityEscortService_GetDashboardSummary_AggregatesKpis()
    {

        var (context, service, _) = CreateTestEnvironment(1);

        await service.CreateAccidentClaimAsync(1, new CreateAccidentClaimRequest(
            "POL-01", "GNP", 1, "ORD-1", 1, "TR-101", "REM-1", 1, "Op 1",
            DateTime.UtcNow, "Lugar 1", 25.0, -100.0, "COLISION", "LEVE", false, false, false,
            2000m, 0m, 5000m, 0m, "Ajustador 1", "Tel 1", "Notas"));

        var summary = await service.GetSecurityDashboardSummaryAsync(1);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.ActiveAccidentClaimsCount.Should().Be(1);
        summary.Value.TotalClaimsCostMxnYearToDate.Should().Be(7000.0m);
        summary.Value.RecentClaims.Should().HaveCount(1);
    }
}
