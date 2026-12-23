using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FuelDiesel.DTOs;
using Vortex.Application.Features.FuelDiesel.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class FuelDieselPhase160Tests
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly FuelDieselService _service;

    public FuelDieselPhase160Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FuelDieselDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 1);

        var services = new ServiceCollection();
        services.AddTransient<DefaultFuelDieselPolicy>();
        services.AddTransient<StrictProfileFuelDieselPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new FuelDieselService(_context, _tenantContext, _policyProvider);
    }

    [Fact]
    public void DefaultPolicy_ShouldValidateTankCapacity()
    {
        var policy = new DefaultFuelDieselPolicy();

        var valid = policy.ValidateMaxTankCapacity("TRACTOCAMION_KENWORTH", 1000m);
        valid.IsValid.Should().BeTrue();

        var exceeded = policy.ValidateMaxTankCapacity("TRACTOCAMION_KENWORTH", 1400m);
        exceeded.IsValid.Should().BeFalse();
        exceeded.Reason.Should().Contain("exceden la capacidad volumétrica");
    }

    [Fact]
    public void SpecializedPolicy_ShouldEnforceStrict1000LitersLimit()
    {
        var policy = new StrictProfileFuelDieselPolicy();

        var valid = policy.ValidateMaxTankCapacity("TRACTOCAMION_INTERNATIONAL", 950m);
        valid.IsValid.Should().BeTrue();

        var exceeded = policy.ValidateMaxTankCapacity("TRACTOCAMION_INTERNATIONAL", 1050m);
        exceeded.IsValid.Should().BeFalse();
        exceeded.Reason.Should().Contain("Tope Seguridad");
    }

    [Fact]
    public void Policy_ShouldRejectReverseOdometer()
    {
        var policy = new DefaultFuelDieselPolicy();

        var normal = policy.ValidateOdometerProgression(150000m, 150850m);
        normal.IsValid.Should().BeTrue();

        var reverse = policy.ValidateOdometerProgression(150000m, 149200m);
        reverse.IsValid.Should().BeFalse();
        reverse.Reason.Should().Contain("no puede ser menor al anterior");
    }

    [Fact]
    public void Policy_ShouldDetectPotentialFuelTheft_WhenEfficiencyDropsSeverely()
    {
        var policy = new DefaultFuelDieselPolicy();

        var result = policy.ValidateEfficiencyVariance(3.0m, 1.5m);
        result.IsValid.Should().BeFalse();
        result.Severity.Should().Be("ROBO_POTENCIAL");
        result.VariancePct.Should().Be(50.0m);

        var alert = policy.ValidateEfficiencyVariance(3.0m, 2.5m);
        alert.IsValid.Should().BeTrue();
        alert.Severity.Should().Be("ALERTA");

        var normal = policy.ValidateEfficiencyVariance(3.0m, 2.9m);
        normal.IsValid.Should().BeTrue();
        normal.Severity.Should().Be("NORMAL");
    }

    [Fact]
    public void Policy_ShouldValidateInvoiceTolerance()
    {
        var defaultPolicy = new DefaultFuelDieselPolicy();
        var specPolicy = new StrictProfileFuelDieselPolicy();

        var withinDefault = defaultPolicy.ValidateInvoiceTolerance(10000m, 10150m);
        withinDefault.IsValid.Should().BeTrue();

        var outsideDefault = defaultPolicy.ValidateInvoiceTolerance(10000m, 10300m);
        outsideDefault.IsValid.Should().BeFalse();
        outsideDefault.Reason.Should().Contain("excediendo el 2% de tolerancia");

        var specCheck = specPolicy.ValidateInvoiceTolerance(10000m, 10050m);
        specCheck.IsValid.Should().BeFalse();
        specCheck.Reason.Should().Contain("Tolerancia Cero");
    }

    [Fact]
    public async Task CreateVoucherAsync_ShouldComputeTaxesAndGenerateFolio()
    {
        var request = new CreateFuelDispatchVoucherRequest(
            VehicleCode: "TR-108",
            DriverId: 101,
            DriverFullName: "Jorge Alberto Vargas Morales",
            TripFolio: "VJ-2026-0891",
            GasStationId: 10,
            GasStationName: "Servicio San Juan Petro S.A.",
            FuelType: "DIESEL",
            RequestedLiters: 600m,
            UnitPrice: 24.50m,
            OdometerReading: 215400m,
            OdometerEcm: 215398m,
            IsExternalPermit: false,
            ExternalCarrierName: null,
            Notes: "Carga de ruta foránea México-Laredo"
        );

        var result = await _service.CreateVoucherAsync(request);

        result.IsSuccess.Should().BeTrue();
        var voucher = result.Value;
        voucher.Folio.Should().StartWith("VALE-DIESEL-");
        voucher.RequestedLiters.Should().Be(600m);
        voucher.SubtotalAmount.Should().Be(14700.00m);
        voucher.VatAmount.Should().Be(2352.00m);
        voucher.TotalAmount.Should().Be(17052.00m);
        voucher.Status.Should().Be("EMITIDO");
    }

    [Fact]
    public async Task AuthorizeVoucherAsync_ShouldUpdateConfirmedLitersAndStatus()
    {
        var createResult = await _service.CreateVoucherAsync(new CreateFuelDispatchVoucherRequest(
            VehicleCode: "TR-108", DriverId: 101, DriverFullName: "Jorge Vargas", TripFolio: "VJ-0891",
            GasStationId: 10, GasStationName: "Petro", FuelType: "DIESEL",
            RequestedLiters: 500m, UnitPrice: 24m, OdometerReading: 120000m, OdometerEcm: null,
            IsExternalPermit: false, ExternalCarrierName: null, Notes: null
        ));

        var authRequest = new AuthorizeFuelVoucherRequest(
            VoucherId: createResult.Value.Id,
            ApprovedLiters: 480m,
            AuthorizedBy: "Lic. Roberto Garza",
            Notes: "Ajustado conforme a ruta calculada"
        );

        var authResult = await _service.AuthorizeVoucherAsync(authRequest);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADO");
        authResult.Value.ConfirmedLiters.Should().Be(480m);
        authResult.Value.AuthorizedBy.Should().Be("Lic. Roberto Garza");
    }

    [Fact]
    public async Task CancelVoucherAsync_ShouldCancel_WhenNotDispatched()
    {
        var createResult = await _service.CreateVoucherAsync(new CreateFuelDispatchVoucherRequest(
            VehicleCode: "TR-109", DriverId: 102, DriverFullName: "Martín Hernández", TripFolio: "VJ-0892",
            GasStationId: 10, GasStationName: "Petro", FuelType: "DIESEL",
            RequestedLiters: 400m, UnitPrice: 24m, OdometerReading: 140000m, OdometerEcm: null,
            IsExternalPermit: false, ExternalCarrierName: null, Notes: null
        ));

        var cancelResult = await _service.CancelVoucherAsync(
            createResult.Value.Id,
            "Lic. Roberto Garza",
            "Viaje cancelado por cliente",
            default
        );

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task RegisterLoadingEventAsync_ShouldCalculateEfficiency_WhenPreviousOdometerProvided()
    {
        var request = new RegisterFuelLoadingEventRequest(
            VoucherId: null,
            VehicleCode: "TR-110",
            DriverId: 103,
            DriverFullName: "Raúl Santana Esparza",
            TripFolio: "VJ-2026-0902",
            FuelCardNumber: "7004-9912-3344-5566",
            TicketNumber: "TK-88910",
            AuthorizationCode: "AUT-7712",
            GasStationId: 12,
            GasStationName: "Gasolinera Querétaro 57",
            FuelDateUtc: DateTime.UtcNow,
            LitersLoaded: 400m,
            CostPerLiter: 24.20m,
            OdometerAtLoading: 251200m,
            PreviousOdometer: 250000m, 
            IsFullTank: true,
            Notes: "Carga completa en paradero"
        );

        var result = await _service.CreateLoadingEventAsync(request);

        result.IsSuccess.Should().BeTrue();
        var loading = result.Value;
        loading.LoadingFolio.Should().StartWith("CARGA-DSL-");
        loading.KilometersTraveled.Should().Be(1200m);
        loading.EfficiencyKmL.Should().Be(3.0m); 
        loading.TotalCost.Should().Be(9680.00m);
        loading.Status.Should().Be("PENDIENTE_CONCILIAR");
    }

    [Fact]
    public async Task ConciliateInvoiceAsync_And_PassToCxp_ShouldWorkSuccessfully()
    {
        var loadResult = await _service.CreateLoadingEventAsync(new RegisterFuelLoadingEventRequest(
            VoucherId: null, VehicleCode: "TR-111", DriverId: 104, DriverFullName: "Carlos Ramos",
            TripFolio: "VJ-0905", FuelCardNumber: "1234", TicketNumber: "TK-11", AuthorizationCode: "AUTH-1",
            GasStationId: 10, GasStationName: "Estación 1", FuelDateUtc: DateTime.UtcNow,
            LitersLoaded: 500m, CostPerLiter: 24.00m, OdometerAtLoading: 300000m, PreviousOdometer: 298500m,
            IsFullTank: true, Notes: null
        ));

        var conciliateRequest = new ConciliateFuelInvoiceRequest(
            FuelLoadingEventId: loadResult.Value.Id,
            SupplierInvoiceFolio: "FACT-GAS-9912",
            FiscalUuid: "5F11A8B2-C4D3-4E5F-8A9B-0C1D2E3F4A5B",
            SupplierRfc: "GAS980101AA1",
            InvoiceDateUtc: DateTime.UtcNow,
            InvoicedLiters: 500m,
            InvoicedAmount: 12000.00m,
            ConciliatedBy: "Lic. Claudia Mendoza",
            Observations: "Factura validada contra ticket y bomba"
        );

        var conciliateResult = await _service.ConciliateInvoiceAsync(conciliateRequest);

        conciliateResult.IsSuccess.Should().BeTrue();
        conciliateResult.Value.MatchStatus.Should().Be("CONCILIADO_EXACTO");
        conciliateResult.Value.VarianceAmount.Should().Be(0m);

        var cxpRequest = new PassToAccountsPayableRequest(
            ConciliationMatchId: conciliateResult.Value.Id,
            CxpFolio: "CXP-PROV-2026-00441",
            ApprovedBy: "Lic. Roberto Garza"
        );

        var cxpResult = await _service.PassToAccountsPayableAsync(cxpRequest);
        cxpResult.IsSuccess.Should().BeTrue();
        cxpResult.Value.PassedToAccountsPayable.Should().BeTrue();
        cxpResult.Value.CxpFolio.Should().Be("CXP-PROV-2026-00441");
    }

    [Fact]
    public async Task RegisterEcmComparisonAsync_ShouldClassifyAnomalies()
    {
        var request = new RegisterEcmTelemetryComparisonRequest(
            VehicleCode: "TR-108",
            TripFolio: "VJ-2026-0891",
            DriverId: 101,
            DriverFullName: "Jorge Alberto Vargas",
            EcmFuelConsumedLiters: 450m,
            ActualPumpLoadedLiters: 650m, 
            EcmEfficiencyKmL: 3.2m,
            DiagnosticNotes: "Discrepancia crítica entre lectura de ECU Cummins y ticket de estación"
        );

        var result = await _service.CreateEcmComparisonAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.DeviationSeverity.Should().Be("ROBO_POTENCIAL");
        result.Value.VarianceLiters.Should().Be(200m);
    }

    [Fact]
    public async Task GetSummaryKpisAsync_ShouldAggregateMetrics()
    {
        await _service.CreateVoucherAsync(new CreateFuelDispatchVoucherRequest(
            VehicleCode: "TR-101", DriverId: 1, DriverFullName: "Op 1", TripFolio: "VJ-1",
            GasStationId: 1, GasStationName: "Gas 1", FuelType: "DIESEL", RequestedLiters: 300m,
            UnitPrice: 24m, OdometerReading: 100000m, OdometerEcm: null, IsExternalPermit: false,
            ExternalCarrierName: null, Notes: null
        ));

        await _service.CreateLoadingEventAsync(new RegisterFuelLoadingEventRequest(
            VoucherId: null, VehicleCode: "TR-101", DriverId: 1, DriverFullName: "Op 1",
            TripFolio: "VJ-1", FuelCardNumber: "111", TicketNumber: "T1", AuthorizationCode: "A1",
            GasStationId: 1, GasStationName: "Gas 1", FuelDateUtc: DateTime.UtcNow, LitersLoaded: 300m,
            CostPerLiter: 24m, OdometerAtLoading: 100900m, PreviousOdometer: 100000m, IsFullTank: true, Notes: null
        ));

        var kpis = await _service.GetSummaryKpisAsync();

        kpis.ActiveVouchersCount.Should().BeGreaterThan(0);
        kpis.PendingConciliationLoadingsCount.Should().BeGreaterThan(0);
        kpis.TotalLitersLoadedMonth.Should().BeGreaterOrEqualTo(300m);
        kpis.TotalFuelExpenditureMonth.Should().BeGreaterOrEqualTo(7200m);
    }

    private class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
