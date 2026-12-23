using Vortex.Application.Features.BorderCrossing.DTOs;
using Vortex.Application.Features.BorderCrossing.Services;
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

public class BorderCrossingAndProfitabilityTests
{
    private readonly DefaultBorderCrossingPolicy _defaultPolicy = new();
    private readonly StrictProfileBorderCrossingPolicy _vortexPolicy = new();

    private static (VortexDbContext Context, IBorderCrossingService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultBorderCrossingPolicy>();
        services.AddTransient<StrictProfileBorderCrossingPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IBorderCrossingService, BorderCrossingService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IBorderCrossingService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void CalculateDryRunCharge_DefaultPolicy_Applies50PercentCharge()
    {

        var transfer = new BorderCrossingTransfer
        {
            CompanyId = 1,
            Folio = "TRF-TEST-01",
            CrossingCost = 350.0m,
            ExchangeRate = 20.0m,
            Currency = "USD"
        };

        var result = _defaultPolicy.CalculateDryRunCharge(transfer, "Carga no liberada por aduana");

        result.IsChargeable.Should().BeTrue();
        result.ChargePercentage.Should().Be(50.0);
        result.ChargeAmountMxn.Should().Be(3500.0m);
        result.Message.Should().Contain("50% de tarifa transfer");
    }

    [Fact]
    public void CalculateDryRunCharge_VortexPolicy_Applies100PercentCharge()
    {

        var transfer = new BorderCrossingTransfer
        {
            CompanyId = 2,
            Folio = "TRF-TEST-02",
            CrossingCost = 450.0m,
            ExchangeRate = 20.0m,
            Currency = "USD"
        };

        var result = _vortexPolicy.CalculateDryRunCharge(transfer, "Documentación fiscal incompleta");

        result.IsChargeable.Should().BeTrue();
        result.ChargePercentage.Should().Be(100.0);
        result.ChargeAmountMxn.Should().Be(9000.0m);
        result.Message.Should().Contain("100% tarifa Vortex Logistics");
    }

    [Fact]
    public void EvaluateTripProfitability_DefaultPolicy_MeetsStandard18PercentTarget()
    {

        decimal revenue = 100000.0m;
        decimal costs = 80000.0m; 
        double distance = 1000.0;

        var result = _defaultPolicy.EvaluateTripProfitability(revenue, costs, distance);

        result.GrossProfitMxn.Should().Be(20000.0m);
        result.ProfitMarginPercent.Should().Be(20.0);
        result.MarginPerKm.Should().Be(20.0m);
        result.MeetsCompanyTarget.Should().BeTrue();
        result.EvaluationCategory.Should().Be("RENTABLE");
    }

    [Fact]
    public void EvaluateTripProfitability_DefaultPolicy_FailsWhenUnder18PercentTarget()
    {

        decimal revenue = 100000.0m;
        decimal costs = 85000.0m; 
        double distance = 1000.0;

        var result = _defaultPolicy.EvaluateTripProfitability(revenue, costs, distance);

        result.GrossProfitMxn.Should().Be(15000.0m);
        result.ProfitMarginPercent.Should().Be(15.0);
        result.MeetsCompanyTarget.Should().BeFalse();
        result.EvaluationCategory.Should().Be("MARGEN_BAJO");
    }

    [Fact]
    public void EvaluateTripProfitability_VortexPolicy_Requires22PercentGreenFleetMargin()
    {

        decimal revenue = 100000.0m;
        decimal costs = 80000.0m;
        double distance = 1000.0;

        var result = _vortexPolicy.EvaluateTripProfitability(revenue, costs, distance);

        result.GrossProfitMxn.Should().Be(20000.0m);
        result.ProfitMarginPercent.Should().Be(20.0);
        result.MeetsCompanyTarget.Should().BeFalse();
        result.EvaluationCategory.Should().Be("MARGEN_BAJO");

        var result2 = _vortexPolicy.EvaluateTripProfitability(revenue, 75000.0m, distance);
        result2.MeetsCompanyTarget.Should().BeTrue();
        result2.EvaluationCategory.Should().Be("RENTABLE");
    }

    [Fact]
    public void ValidateCrossingReadiness_DefaultPolicy_ChecksBasicSictRequirements()
    {

        var transfer = new BorderCrossingTransfer
        {
            TractorEconomicNumber = "TR-101",
            TrailerEconomicNumber = "REM-501",
            OperatorName = "Juan Perez",
            EntryNumberOrPedimento = ""
        };

        var result = _defaultPolicy.ValidateCrossingReadiness(transfer);

        result.CanCross.Should().BeFalse();
        result.SecurityLevel.Should().Be("STANDARD_SICT");
        result.MissingRequirements.Should().Contain(r => r.Contains("pedimento"));
    }

    [Fact]
    public void ValidateCrossingReadiness_VortexPolicy_ChecksStrictCtpatFastAndBroker()
    {

        var transfer = new BorderCrossingTransfer
        {
            TractorEconomicNumber = "TR-201",
            TrailerEconomicNumber = "REM-801",
            OperatorName = "Carlos Mendez",
            EntryNumberOrPedimento = "24-47-3948-4001234",
            CustomsBrokerName = "" 
        };

        var result = _vortexPolicy.ValidateCrossingReadiness(transfer);

        result.CanCross.Should().BeFalse();
        result.SecurityLevel.Should().Be("STRICT_VTXSEC_OEA");
        result.MissingRequirements.Should().Contain(r => r.Contains("Agente aduanal binacional"));
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesCorrectPolicyPerCompany()
    {

        var (_, _, provider) = CreateTestEnvironment(1);

        var policyCompany1 = provider.GetPolicy<IBorderCrossingPolicy>(1);
        var policyCompany2 = provider.GetPolicy<IBorderCrossingPolicy>(2);

        policyCompany1.Should().BeOfType<DefaultBorderCrossingPolicy>();
        policyCompany2.Should().BeOfType<StrictProfileBorderCrossingPolicy>();
    }

    [Fact]
    public async Task BorderCrossingService_CreateTransfer_SuccessWithInitialSegments()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        var request = new CreateBorderCrossingRequest(
            AssignmentOrderId: 101,
            OrderFolio: "ORD-2026-00101",
            MovementType: "EXPORTACION",
            OriginLocation: "Patio Nuevo Laredo MX",
            DestinationLocation: "Bodega Laredo TX",
            BorderPortName: "Puente del Comercio Mundial (World Trade Bridge)",
            CustomsBrokerName: "Grupo Aduanal del Norte",
            EntryNumberOrPedimento: "24-47-3948-4009988",
            CrossingCost: 320.0m,
            Currency: "USD",
            ExchangeRate: 20.0m,
            TractorEconomicNumber: "TR-502",
            TrailerEconomicNumber: "REM-902",
            OperatorName: "Alberto Ramos",
            IsInHouseTractor: true,
            TransferVendorName: null);

        var result = await service.CreateTransferAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("TRF-");
        result.Value.CrossingCostMxn.Should().Be(6400.0m);
        result.Value.Segments.Should().HaveCount(3);
        result.Value.Segments[0].SegmentName.Should().Contain("Patio");
    }

    [Fact]
    public async Task BorderCrossingService_UpdateTransferStatus_SuccessAndUpdatesSegments()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        var createRequest = new CreateBorderCrossingRequest(
            AssignmentOrderId: null,
            OrderFolio: "ORD-NONE",
            MovementType: "MOVIMIENTO_PATIO",
            OriginLocation: "Patio MX",
            DestinationLocation: "Patio TX",
            BorderPortName: "Puente Colombia-Solidaridad",
            CustomsBrokerName: "Agencia Aduanal Colombia",
            EntryNumberOrPedimento: "24-47-1111-2222333",
            CrossingCost: 250.0m,
            Currency: "USD",
            ExchangeRate: 20.0m,
            TractorEconomicNumber: "TR-100",
            TrailerEconomicNumber: "REM-100",
            OperatorName: "Roberto Gomez",
            IsInHouseTractor: false,
            TransferVendorName: "Drayage Express SA");

        var created = await service.CreateTransferAsync(1, createRequest);
        created.IsSuccess.Should().BeTrue();

        var updateResult = await service.UpdateTransferStatusAsync(1, created.Value.Id, "COMPLETADO");

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.Status.Should().Be("COMPLETADO");
        updateResult.Value.CompletedAtUtc.Should().NotBeNull();
        updateResult.Value.Segments.Should().AllSatisfy(s => s.Status.Should().Be("COMPLETADO"));
    }

    [Fact]
    public async Task BorderCrossingService_MarkDryRun_CalculatesCorrectPenaltyAndCancels()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        var createRequest = new CreateBorderCrossingRequest(
            AssignmentOrderId: null,
            OrderFolio: "ORD-DRY",
            MovementType: "EXPORTACION",
            OriginLocation: "Patio MX",
            DestinationLocation: "Bodega TX",
            BorderPortName: "Puente del Comercio Mundial",
            CustomsBrokerName: "Aduanal Norte",
            EntryNumberOrPedimento: "24-47-0000-1111222",
            CrossingCost: 400.0m,
            Currency: "USD",
            ExchangeRate: 20.0m,
            TractorEconomicNumber: "TR-999",
            TrailerEconomicNumber: "REM-999",
            OperatorName: "Mario Ruiz",
            IsInHouseTractor: true,
            TransferVendorName: null);

        var created = await service.CreateTransferAsync(1, createRequest);
        created.IsSuccess.Should().BeTrue();

        var dryRunResult = await service.MarkDryRunAsync(1, new MarkDryRunRequest(created.Value.Id, "Mercancía con pedimento desaduanizado vencido"));

        dryRunResult.IsSuccess.Should().BeTrue();
        dryRunResult.Value.IsDryRun.Should().BeTrue();
        dryRunResult.Value.Status.Should().Be("MOVIMIENTO_EN_FALSO");
        dryRunResult.Value.DryRunChargeAmount.Should().Be(4000.0m); 
        dryRunResult.Value.DryRunReason.Should().Contain("desaduanizado");
    }

    [Fact]
    public async Task BorderCrossingService_RecordTripProfitability_CalculatesMarginsAndCategorizes()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        var request = new CalculateTripProfitabilityRequest(
            AssignmentOrderId: 205,
            OrderFolio: "ORD-2026-00205",
            CustomerName: "Automotive Parts de Mexico SA de CV",
            RouteName: "Silao GTO - Nuevo Laredo TAMS",
            TotalDistanceKm: 850.0,
            FreightRevenueMxn: 58000.0m,
            AccessorialRevenueMxn: 2000.0m, 
            FuelCostMxn: 22000.0m,
            TollsCostMxn: 6500.0m,
            OperatorWagesMxn: 7500.0m,
            BorderTransferCostMxn: 4000.0m,
            OtherDirectCostsMxn: 2000.0m); 

        var result = await service.CreateTripProfitabilityAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalRevenueMxn.Should().Be(60000.0m);
        result.Value.TotalDirectCostsMxn.Should().Be(42000.0m);
        result.Value.GrossProfitMxn.Should().Be(18000.0m);
        result.Value.ProfitMarginPercent.Should().BeApproximately(30.0, 0.01);
        result.Value.RevenuePerKm.Should().BeApproximately(70.588m, 0.01m);
        result.Value.CostPerKm.Should().BeApproximately(49.411m, 0.01m);
        result.Value.ProfitabilityEvaluation.Should().Be("ALTAMENTE_RENTABLE");
    }

    [Fact]
    public async Task BorderCrossingService_GetProfitabilitySummary_AggregatesKpis()
    {

        var (context, service, _) = CreateTestEnvironment(1);

        await service.CreateTripProfitabilityAsync(1, new CalculateTripProfitabilityRequest(
            301, "ORD-301", "Cliente A", "Ruta A", 500.0, 40000.0m, 0m, 15000.0m, 5000.0m, 5000.0m, 0m, 0m)); 
        await service.CreateTripProfitabilityAsync(1, new CalculateTripProfitabilityRequest(
            302, "ORD-302", "Cliente B", "Ruta B", 500.0, 20000.0m, 0m, 12000.0m, 4000.0m, 3000.0m, 0m, 0m)); 

        var summary = await service.GetProfitabilitySummaryAsync(1);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.TotalTripsAnalyzed.Should().Be(2);
        summary.Value.TotalRevenueMxn.Should().Be(60000.0m);
        summary.Value.TotalDirectCostsMxn.Should().Be(44000.0m);
        summary.Value.TotalGrossProfitMxn.Should().Be(16000.0m);
        summary.Value.RecentTrips.Should().HaveCount(2);
    }
}
