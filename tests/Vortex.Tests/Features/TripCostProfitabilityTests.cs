using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class TripCostProfitabilityTests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITripProfitabilityService _service;
    private readonly ITenantPolicyProvider _policyProvider;

    public TripCostProfitabilityTests()
    {
        var services = new ServiceCollection();

        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        services.AddTransient<DefaultTripProfitabilityPolicy>();
        services.AddTransient<StrictProfileTripProfitabilityPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<ITripProfitabilityService, TripProfitabilityService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        _dbContext = provider.GetRequiredService<VortexDbContext>();
        _service = provider.GetRequiredService<ITripProfitabilityService>();
        _policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();
    }

    [Fact]
    public async Task GetCostParameters_ShouldReturnDefaultParameters_WhenNoneExist()
    {

        var result = await _service.GetCostParametersAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.CostDieselBase.Should().BeGreaterThan(0);
        result.Value.CostMaintenancePerKm.Should().BeGreaterThan(0);
        result.Value.AdministrativeExpensesPercentage.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task SaveCostParameters_ShouldUpdateParameters_WhenValid()
    {

        var dto = new SaveTripCostParametersDto(
            CostDieselBase: 26.50m,
            CostMaintenancePerKm: 3.90m,
            CostInsurancePerKm: 1.50m,
            AdministrativeExpensesPercentage: 9.00m,
            SystemComments: "Actualización presupuestal 2026");

        var result = await _service.UpdateCostParametersAsync(companyId: 1, dto, "admin");

        result.IsSuccess.Should().BeTrue();
        result.Value.CostDieselBase.Should().Be(26.50m);
        result.Value.AdministrativeExpensesPercentage.Should().Be(9.00m);
        result.Value.SystemComments.Should().Be("Actualización presupuestal 2026");
    }

    [Fact]
    public void CalculateProfitability_DefaultPolicy_ShouldCalculateMarginsCorrectly()
    {

        var policy = new DefaultTripProfitabilityPolicy();
        decimal revenue = 40000m;
        decimal distanceKm = 800m;
        decimal diesel = 10000m;
        decimal toll = 3000m;
        decimal driver = 6000m;
        decimal adminPct = 8m; 
        decimal maintPerKm = 3m; 

        var (operatingCost, contributionMargin, marginPct, rating) = policy.CalculateProfitability(
            revenue, distanceKm, diesel, toll, driver, adminPct, maintPerKm);

        operatingCost.Should().Be(24600m);
        contributionMargin.Should().Be(18600m);
        marginPct.Should().Be(38.50m);
        rating.Should().Be(TripProfitabilityRating.ExcelenteMargen);
    }

    [Fact]
    public void CalculateProfitability_SpecializedPolicy_ShouldApplyStricterRatingThresholds()
    {

        var policy = new StrictProfileTripProfitabilityPolicy();
        decimal revenue = 30000m;
        decimal distanceKm = 700m;
        decimal diesel = 11000m;
        decimal toll = 3000m;
        decimal driver = 6000m;
        decimal adminPct = 6.5m; 
        decimal maintPerKm = 3.5m; 

        var (operatingCost, contributionMargin, marginPct, rating) = policy.CalculateProfitability(
            revenue, distanceKm, diesel, toll, driver, adminPct, maintPerKm);

        marginPct.Should().Be(18.67m);
        rating.Should().Be(TripProfitabilityRating.BajoMargen);
    }

    [Fact]
    public async Task CalculateAndRegisterTripProfitability_Company2_ShouldFail_WhenRevenueIsZero()
    {

        var request = new CalculateTripProfitabilityRequestDto(
            TripFolio: "VIAJE-E2-001",
            AssignmentOrderId: 1,
            FreightOrderId: null,
            CustomerName: "Petroquímica de México",
            Origin: "Cadereyta, N.L.",
            Destination: "Nuevo Laredo, Tamps.",
            TractorUnitCode: "TR-801",
            DriverFullName: "Roberto Esquivel",
            TotalDistanceKm: 650m,
            FreightRevenue: 0m,
            DieselFuelCost: 8000m,
            TollCost: 2000m,
            DriverPayrollCost: 4500m);

        var result = await _service.CalculateAndRegisterTripProfitabilityAsync(companyId: 2, request, "admin");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("prohíbe el registro operativo de viajes sin tarifa comercial");
    }

    [Fact]
    public async Task CalculateAndRegisterTripProfitability_Company1_ShouldAllowZeroTariff_AsPendingTariff()
    {

        var request = new CalculateTripProfitabilityRequestDto(
            TripFolio: "VIAJE-E1-002",
            AssignmentOrderId: 2,
            FreightOrderId: null,
            CustomerName: "Distribuidora del Norte",
            Origin: "Monterrey, N.L.",
            Destination: "Saltillo, Coah.",
            TractorUnitCode: "TR-502",
            DriverFullName: "Juan Mendoza",
            TotalDistanceKm: 120m,
            FreightRevenue: 0m,
            DieselFuelCost: 1500m,
            TollCost: 400m,
            DriverPayrollCost: 1000m);

        var result = await _service.CalculateAndRegisterTripProfitabilityAsync(companyId: 1, request, "admin");

        result.IsSuccess.Should().BeTrue();
        result.Value.ClosureStatus.Should().Be(TripOperationalClosureStatus.CompletadoPendienteTarifa);
        result.Value.ProfitabilityStatus.Should().Be(TripProfitabilityRating.EnPerdida);
    }

    [Fact]
    public async Task RegisterTripClosure_ShouldFail_WhenSupervisorApprovalMissingForSensitiveType()
    {

        var closureTypeResult = await _service.UpdateClosureTypeAsync(companyId: 1, new SaveTripClosureTypeDto(
            Code: "CIERRE-FALLA",
            Name: "Falla Mecánica en Ruta",
            Description: "Detención por falla grave",
            RequiresSupervisorApproval: true,
            DeductsOperatingBonus: false,
            IsActive: true), "admin");

        var tripResult = await _service.CalculateAndRegisterTripProfitabilityAsync(companyId: 1, new CalculateTripProfitabilityRequestDto(
            TripFolio: "VIAJE-E1-003",
            AssignmentOrderId: 3,
            FreightOrderId: 1,
            CustomerName: "Cervecería Modelo",
            Origin: "Zacatecas, Zac.",
            Destination: "Aguascalientes, Ags.",
            TractorUnitCode: "TR-503",
            DriverFullName: "Carlos Ramos",
            TotalDistanceKm: 180m,
            FreightRevenue: 18000m,
            DieselFuelCost: 3200m,
            TollCost: 650m,
            DriverPayrollCost: 2200m), "admin");

        var closeRequest = new RegisterTripClosureRequestDto(
            TripProfitabilityId: tripResult.Value.Id,
            ClosureTypeId: closureTypeResult.Value.Id,
            ClosureNotes: "Detenido en km 45 por fuga de aire",
            SupervisorAuthorized: false);

        var result = await _service.CreateTripClosureAsync(companyId: 1, closeRequest, "admin");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("requiere autorización de supervisor");
    }

    [Fact]
    public async Task RegisterTripClosure_Company2_ShouldFail_WhenTripInLossAndNoDualAuth()
    {

        var closureTypeResult = await _service.UpdateClosureTypeAsync(companyId: 2, new SaveTripClosureTypeDto(
            Code: "CIERRE-NORM",
            Name: "Cierre Normal",
            Description: "Entrega estándar",
            RequiresSupervisorApproval: false,
            DeductsOperatingBonus: false,
            IsActive: true), "admin");

        var tripResult = await _service.CalculateAndRegisterTripProfitabilityAsync(companyId: 2, new CalculateTripProfitabilityRequestDto(
            TripFolio: "VIAJE-E2-004",
            AssignmentOrderId: 4,
            FreightOrderId: 2,
            CustomerName: "Química Industrial",
            Origin: "Reynosa, Tamps.",
            Destination: "Monterrey, N.L.",
            TractorUnitCode: "TR-803",
            DriverFullName: "Héctor Valdés",
            TotalDistanceKm: 250m,
            FreightRevenue: 10000m,
            DieselFuelCost: 7500m,
            TollCost: 2500m,
            DriverPayrollCost: 3000m), "admin"); 

        var closeRequest = new RegisterTripClosureRequestDto(
            TripProfitabilityId: tripResult.Value.Id,
            ClosureTypeId: closureTypeResult.Value.Id,
            ClosureNotes: "Cierre con flete insuficiente",
            SupervisorAuthorized: false);

        var result = await _service.CreateTripClosureAsync(companyId: 2, closeRequest, "admin");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("exige autorización ejecutiva dual obligatoria");
    }

    [Fact]
    public async Task RegisterTripClosure_ShouldGenerateSha256SignatureAndAuditLog_WhenValid()
    {

        var closureTypeResult = await _service.UpdateClosureTypeAsync(companyId: 1, new SaveTripClosureTypeDto(
            Code: "CIERRE-NORM",
            Name: "Cierre Normal Conforme",
            Description: "Sin incidencias",
            RequiresSupervisorApproval: false,
            DeductsOperatingBonus: false,
            IsActive: true), "admin");

        var tripResult = await _service.CalculateAndRegisterTripProfitabilityAsync(companyId: 1, new CalculateTripProfitabilityRequestDto(
            TripFolio: "VIAJE-E1-005",
            AssignmentOrderId: 5,
            FreightOrderId: 3,
            CustomerName: "Acero de Monterrey",
            Origin: "Apodaca, N.L.",
            Destination: "Saltillo, Coah.",
            TractorUnitCode: "TR-505",
            DriverFullName: "Esteban Quiroga",
            TotalDistanceKm: 140m,
            FreightRevenue: 22000m,
            DieselFuelCost: 2800m,
            TollCost: 550m,
            DriverPayrollCost: 1900m), "admin");

        var closeRequest = new RegisterTripClosureRequestDto(
            TripProfitabilityId: tripResult.Value.Id,
            ClosureTypeId: closureTypeResult.Value.Id,
            ClosureNotes: "Entrega completa a satisfacción",
            SupervisorAuthorized: true);

        var result = await _service.CreateTripClosureAsync(companyId: 1, closeRequest, "admin");

        result.IsSuccess.Should().BeTrue();
        result.Value.ClosureStatus.Should().Be(TripOperationalClosureStatus.CerradoOperativamente);
        result.Value.ClosingDigitalSignatureSha256.Should().NotBeNullOrEmpty();
        result.Value.ClosingDigitalSignatureSha256!.Length.Should().Be(64); 

        var logsResult = await _service.GetTripHistoricalLogsAsync(companyId: 1, "VIAJE-E1-005");
        logsResult.IsSuccess.Should().BeTrue();
        logsResult.Value.Should().Contain(l => l.EventType == "CierreOperativo");
    }

    [Fact]
    public async Task AuditTripFinancials_ShouldUpdateStatusAndLog_WhenValid()
    {

        var closureTypeResult = await _service.UpdateClosureTypeAsync(companyId: 1, new SaveTripClosureTypeDto(
            Code: "CIERRE-NORM",
            Name: "Cierre Normal Conforme",
            Description: "Sin incidencias",
            RequiresSupervisorApproval: false,
            DeductsOperatingBonus: false,
            IsActive: true), "admin");

        var tripResult = await _service.CalculateAndRegisterTripProfitabilityAsync(companyId: 1, new CalculateTripProfitabilityRequestDto(
            TripFolio: "VIAJE-E1-006",
            AssignmentOrderId: 6,
            FreightOrderId: 4,
            CustomerName: "Grupo Bimbo",
            Origin: "Guadalajara, Jal.",
            Destination: "Colima, Col.",
            TractorUnitCode: "TR-506",
            DriverFullName: "Luis Morales",
            TotalDistanceKm: 200m,
            FreightRevenue: 25000m,
            DieselFuelCost: 3800m,
            TollCost: 1100m,
            DriverPayrollCost: 2600m), "admin");

        await _service.CreateTripClosureAsync(companyId: 1, new RegisterTripClosureRequestDto(
            TripProfitabilityId: tripResult.Value.Id,
            ClosureTypeId: closureTypeResult.Value.Id,
            ClosureNotes: "Cierre operativo realizado",
            SupervisorAuthorized: true), "admin");

        var auditRequest = new AuditTripFinancialsRequestDto(
            TripProfitabilityId: tripResult.Value.Id,
            AuditorNotes: "Conciliación de peajes y vales de diésel 100% conforme",
            Approved: true);

        var result = await _service.AuditTripFinancialsAsync(companyId: 1, auditRequest, "auditor_fiscal");

        result.IsSuccess.Should().BeTrue();
        result.Value.ClosureStatus.Should().Be(TripOperationalClosureStatus.AuditadoFinanciero);

        var summaryResult = await _service.GetTripCostsSummaryAsync(companyId: 1);
        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value.TotalTripsAnalyzed.Should().BeGreaterThan(0);
    }
}
