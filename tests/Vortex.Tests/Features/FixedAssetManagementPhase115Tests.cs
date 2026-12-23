using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class FixedAssetManagementPhase115Tests
{
    private readonly VortexDbContext _db;
    private readonly Mock<ILogger<FixedAssetManagementService>> _loggerMock;
    private readonly FixedAssetManagementService _service;

    public FixedAssetManagementPhase115Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FixedAssets_TestDb_{Guid.NewGuid()}")
            .Options;

        _db = new VortexDbContext(options);
        TenantTestRuleHelper.SeedStrictProfile(_db, 2);
        FixedAssetCatalogSeeder.SeedAsync(_db, 1).GetAwaiter().GetResult();
        FixedAssetCatalogSeeder.SeedAsync(_db, 2).GetAwaiter().GetResult();
        _loggerMock = new Mock<ILogger<FixedAssetManagementService>>();
        _service = new FixedAssetManagementService(_db, _loggerMock.Object);
    }

    [Fact]
    public async Task GetFixedAssetTypes_ShouldSeedInitialTypes_AndReturnList()
    {
        var result = await _service.GetFixedAssetTypesAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().BeGreaterThanOrEqualTo(5);
        result.Value.Should().Contain(t => t.AssetTypeCode == "TRACTO");
        result.Value.Should().Contain(t => t.AssetTypeCode == "REMOLQUE");
    }

    [Fact]
    public async Task CreateFixedAssetType_WithValidData_ShouldSucceed()
    {
        var request = new CreateFixedAssetTypeRequest(
            AssetTypeCode: "CAV_UTIL",
            Name: "Camioneta Utilitaria de Patio",
            NameEnglish: "Yard Support Pickup",
            ShowOnMap: true,
            MaintenancePayableAccountId: 5104,
            AnnualDepreciationPercentage: 25.00m,
            UsefulLifeMonths: 48
        );

        var result = await _service.CreateFixedAssetTypeAsync(companyId: 1, request, "ADMIN_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.AssetTypeCode.Should().Be("CAV_UTIL");
        result.Value.Name.Should().Be("Camioneta Utilitaria de Patio");
    }

    [Fact]
    public async Task CreateFixedAssetType_WithDuplicateCode_ShouldFail()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 1); 

        var request = new CreateFixedAssetTypeRequest(
            AssetTypeCode: "TRACTO",
            Name: "Tractocamión Duplicado",
            NameEnglish: "Duplicate",
            ShowOnMap: true,
            MaintenancePayableAccountId: null,
            AnnualDepreciationPercentage: 25.00m,
            UsefulLifeMonths: 48
        );

        var result = await _service.CreateFixedAssetTypeAsync(companyId: 1, request, "ADMIN_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Ya existe un tipo de activo");
    }

    [Fact]
    public async Task GetInvoiceConcepts_ShouldSeedInitialConcepts()
    {
        var result = await _service.GetFixedAssetInvoiceConceptsAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().BeGreaterThanOrEqualTo(4);
        result.Value.Should().Contain(c => c.Code == "VENTA_TRACTO");
    }

    [Fact]
    public async Task CreateDisposalInvoice_ValidatesCalculation_AndCreatesDraft()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 1); 

        var request = new CreateFixedAssetDisposalInvoiceRequest(
            AssetId: 101,
            ConceptId: 1,
            BuyerRfc: "TTR920312MN8",
            BuyerName: "Transportes del Tepeyac, S.A. de C.V.",
            BuyerTaxRegime: "601",
            BuyerPostalCode: "64000",
            Currency: "MXN",
            ExchangeRate: 1.0000m,
            SalePrice: 1200000m,
            TaxRatePercentage: 16.00m,
            Notes: "Venta de unidad tracto usada",
            ApprovalToken: null
        );

        var result = await _service.CreateDisposalInvoiceAsync(companyId: 1, request, "SALES_AGENT");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be("BORRADOR");
        result.Value.Subtotal.Should().Be(1200000m);
        result.Value.TaxAmount.Should().Be(192000m);
        result.Value.Total.Should().Be(1392000m);
    }

    [Fact]
    public async Task CreateDisposalInvoice_Company2WithoutToken_ShouldFailByPolicy()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 2); 

        var request = new CreateFixedAssetDisposalInvoiceRequest(
            AssetId: 101,
            ConceptId: 1,
            BuyerRfc: "TTR920312MN8",
            BuyerName: "Transportes del Tepeyac, S.A. de C.V.",
            BuyerTaxRegime: "601",
            BuyerPostalCode: "64000",
            Currency: "MXN",
            ExchangeRate: 1.0000m,
            SalePrice: 1200000m,
            TaxRatePercentage: 16.00m,
            Notes: "Venta de activo sin token Control Interno",
            ApprovalToken: null
        );

        var result = await _service.CreateDisposalInvoiceAsync(companyId: 2, request, "CONTROLLER_USER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("política Control Interno de la empresa requiere token");
    }

    [Fact]
    public async Task CreateDisposalInvoice_Company2WithValidToken_ShouldSucceed()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 2); 
        var policy = new StrictProfileFixedAssetPolicy();
        var token = policy.GenerateApprovalToken(2, 101, 1200000m, "CONTROLLER_USER");

        var request = new CreateFixedAssetDisposalInvoiceRequest(
            AssetId: 101,
            ConceptId: 1,
            BuyerRfc: "TTR920312MN8",
            BuyerName: "Transportes del Tepeyac, S.A. de C.V.",
            BuyerTaxRegime: "601",
            BuyerPostalCode: "64000",
            Currency: "MXN",
            ExchangeRate: 1.0000m,
            SalePrice: 1200000m,
            TaxRatePercentage: 16.00m,
            Notes: "Venta de activo con token Control Interno válido",
            ApprovalToken: token
        );

        var result = await _service.CreateDisposalInvoiceAsync(companyId: 2, request, "CONTROLLER_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be("BORRADOR");
    }

    [Fact]
    public async Task StampDisposalInvoice_ShouldAssignUuidAndStatusStamped()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 1); 

        var request = new CreateFixedAssetDisposalInvoiceRequest(
            AssetId: 102,
            ConceptId: 1,
            BuyerRfc: "MTR010101AA1",
            BuyerName: "Movimientos Terrestres Regiomontanos, S.A.",
            BuyerTaxRegime: "601",
            BuyerPostalCode: "64000",
            Currency: "MXN",
            ExchangeRate: 1.0000m,
            SalePrice: 850000m,
            TaxRatePercentage: 16.00m,
            Notes: "Unidad lista para timbrar",
            ApprovalToken: null
        );

        var draftRes = await _service.CreateDisposalInvoiceAsync(companyId: 1, request, "BILLING_USER");
        draftRes.IsSuccess.Should().BeTrue();

        var stampRes = await _service.StampDisposalInvoiceAsync(companyId: 1, draftRes.Value!.Id, "PAC_USER");

        stampRes.IsSuccess.Should().BeTrue();
        stampRes.Value!.Status.Should().Be("TIMBRADA");
        stampRes.Value.FiscalUuid.Should().NotBeNullOrEmpty();
        stampRes.Value.StampedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CancelDisposalInvoice_ShouldCancelAndRecordAuditLog()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 1); 

        var cancelRequest = new CancelFixedAssetDisposalInvoiceRequest(
            InvoiceId: 1,
            CancellationReason: "Error en RFC del comprador",
            ApprovalToken: null
        );

        var cancelRes = await _service.CancelDisposalInvoiceAsync(companyId: 1, cancelRequest, "AUDIT_USER");

        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.Should().BeTrue();

        var getRes = await _service.GetDisposalInvoiceByIdAsync(companyId: 1, 1);
        getRes.Value!.Status.Should().Be("CANCELADA");
        getRes.Value.CancellationReason.Should().Be("Error en RFC del comprador");
    }

    [Fact]
    public async Task RegisterAcquisitionInvoice_WithValidData_ShouldSucceed()
    {
        var request = new RegisterFixedAssetAcquisitionInvoiceRequest(
            ProviderInvoiceFolio: "NAV-2026-8801",
            ProviderRfc: "TAM960115XX1",
            ProviderName: "Navistar México, S.A. de C.V.",
            InvoiceDateUtc: DateTime.UtcNow,
            TotalAmount: 3400000m,
            Currency: "MXN",
            AssignedAssetId: 101,
            AssignedOrderId: null,
            Notes: "Compra de tractocamión nuevo LT"
        );

        var result = await _service.CreateAcquisitionInvoiceAsync(companyId: 1, request, "PROCUREMENT_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ProviderInvoiceFolio.Should().Be("NAV-2026-8801");
        result.Value.Status.Should().Be("CONCILIADA_ACTIVO");
    }

    [Fact]
    public async Task GenerateMonthlyDepreciation_ShouldComputeMoiAndAccumulatedDepreciation()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 1); 

        var request = new GenerateMonthlyDepreciationRequest(
            FiscalYear: 2026,
            FiscalPeriodMonth: 11,
            AssetId: 101,
            ApprovalToken: null
        );

        var result = await _service.GenerateMonthlyDepreciationAsync(companyId: 1, request, "ACCOUNTING_BOT");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().BeGreaterThanOrEqualTo(1);

        var record = result.Value.First();
        record.FiscalYear.Should().Be(2026);
        record.FiscalPeriodMonth.Should().Be(11);
        record.AssetId.Should().Be(101);
        record.MonthlyDepreciationAmount.Should().BeGreaterThan(0m);
        record.NewAccumulatedDepreciation.Should().BeGreaterThan(record.PriorAccumulatedDepreciation);
    }

    [Fact]
    public async Task CancelDepreciationPolicy_WhenPeriodNotClosed_ShouldSucceed()
    {
        await _service.GetFixedAssetTypesAsync(companyId: 1); 

        var cancelRequest = new CancelMonthlyDepreciationPolicyRequest(
            PolicyId: 3, 
            CancellationReason: "Ajuste de vida útil por dictamen pericial",
            ApprovalToken: null
        );

        var result = await _service.CancelDepreciationPolicyAsync(companyId: 1, cancelRequest, "CHIEF_ACCOUNTANT");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();

        var list = await _service.GetDepreciationLedgerAsync(companyId: 1, year: 2026, month: 10, assetId: 101);
        list.Value.Should().Contain(d => d.Id == 3 && d.PolicyStatus == "CANCELADA");
    }

    [Fact]
    public async Task GetTelemetryPositions_ShouldReturnSeededTelemetry()
    {
        var result = await _service.GetTelemetryPositionsAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().BeGreaterThanOrEqualTo(4);
        result.Value.Should().Contain(t => t.EconomicNumber == "TR-1024");
    }

    [Fact]
    public async Task UpdateTelemetryPosition_ShouldUpdateSpeedAndLocation()
    {
        await _service.GetTelemetryPositionsAsync(companyId: 1); 

        var updateRequest = new UpdateAssetTelemetryRequest(
            AssetId: 101,
            Latitude: 25.7000,
            Longitude: -100.3500,
            LocationDescription: "Libramiento Noreste García Km 12",
            SpeedKmH: 78.0,
            IgnitionStatus: true,
            FuelLevelPercent: 72.0,
            BatteryVoltage: 13.7,
            InGeofence: false,
            GeofenceName: null
        );

        var result = await _service.UpdateTelemetryPositionAsync(companyId: 1, updateRequest, "GPS_RECEIVER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Latitude.Should().Be(25.7000);
        result.Value.SpeedKmH.Should().Be(78.0);
        result.Value.OperationalStatus.Should().Be("EN_TRANSITO");
    }

    [Fact]
    public async Task GetIdleUnitMonitoringList_ShouldIdentifyAlertsByPolicy()
    {
        var result = await _service.GetIdleUnitMonitoringListAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().BeGreaterThanOrEqualTo(2);

        var unit52 = result.Value.First(u => u.EconomicNumber == "TR-0915");
        unit52.IdleHours.Should().Be(52.5);
        unit52.RequiresSupervisorAuthorization.Should().BeTrue();
    }

    [Fact]
    public async Task AuthorizeIdleUnitDispatch_ShouldAuthorizeUnit()
    {
        await _service.GetIdleUnitMonitoringListAsync(companyId: 1); 

        var authRequest = new AuthorizeIdleUnitDispatchDto(
            RecordId: 1,
            AuthorizedBy: "TRAFFIC_DIRECTOR",
            Remarks: "Asignado a pedido urgente de exportación Laredo"
        );

        var result = await _service.AuthorizeIdleUnitDispatchAsync(companyId: 1, authRequest, "TRAFFIC_DIRECTOR");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();

        var list = await _service.GetIdleUnitMonitoringListAsync(companyId: 1);
        var unit = list.Value!.First(u => u.Id == 1);
        unit.IsAuthorizedToDispatch.Should().BeTrue();
        unit.AuthorizedBy.Should().Be("TRAFFIC_DIRECTOR");
    }

    [Fact]
    public async Task GetKpiSummary_ShouldCalculateSummaryCorrectly()
    {
        var result = await _service.GetKpiSummaryAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalAssetsTracked.Should().BeGreaterThanOrEqualTo(4);
        result.Value.TotalDisposalInvoicesYtd.Should().BeGreaterThanOrEqualTo(1);
        result.Value.TotalDisposalSalesAmount.Should().BeGreaterThan(0m);
    }
}
