using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.FixedAssets.Dtos;
using Vortex.Application.Features.FixedAssets.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class FixedAssetsWorkflowTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly FixedAssetsService _service;

    public FixedAssetsWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FixedAssetsWorkflowDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(1);
        _tenantContextMock.Setup(s => s.CurrentUser).Returns("TEST_USER");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IFixedAssetsPolicy>(1))
            .Returns(new DefaultFixedAssetsPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IFixedAssetsPolicy>(2))
            .Returns(new StrictProfileFixedAssetsPolicy());

        _service = new FixedAssetsService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            new CreateOrUpdateAssetValidator(),
            new CreateAssetCategoryValidator(),
            new IngestTelemetryPositionValidator(),
            new RegisterAssetInvoiceValidator(),
            new CalculateAssetDepreciationValidator(),
            NullLogger<FixedAssetsService>.Instance);
    }

    [Fact]
    public async Task RegisterInvoice_ValidPayload_CreatesAssetBillingInvoice()
    {
        var payload = new RegisterAssetInvoicePayload(
            AssetId: null,
            InvoiceFolio: "FACT-ACT-2026-001",
            FiscalUuid: "550E8400-E29B-41D4-A716-446655440000",
            BeneficiaryId: 10,
            BeneficiaryName: "Transportes y Logística Fronteriza S.A.",
            BeneficiaryTaxId: "TLF901010AB1",
            InvoiceDate: DateTime.UtcNow,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SubtotalAmount: 1500000m,
            TaxesAmount: 240000m,
            TotalAmount: 1740000m,
            ConceptDescription: "Venta de unidad semirremolque caja seca modelo 2020",
            IsExportUsa: false,
            AccountingEntryFolio: "POL-FAC-001"
        );

        var result = await _service.CreateInvoiceAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.InvoiceFolio.Should().Be("FACT-ACT-2026-001");
        result.Value.TotalAmount.Should().Be(1740000m);
    }

    [Fact]
    public async Task CalculateDepreciation_StandardPolicy_CalculatesCorrectMonthlyDepreciation()
    {
        var category = new FixedAssetCategory
        {
            CompanyId = 1,
            Code = "TRACTO",
            Name = "Tractocamiones",
            AnnualDepreciationRatePercent = 10.0m
        };
        _dbContext.FixedAssetCategories.Add(category);

        var asset = new CapitalizableAsset
        {
            CompanyId = 1,
            CategoryId = category.Id,
            AssetCode = "ACT-DEP-01",
            EconomicNumber = "TR-300",
            SerialVinNumber = "1M8GDM9A_DEP_0001",
            Brand = "Kenworth",
            Model = "T680",
            ModelYear = 2024,
            AcquisitionCost = 1200000m,
            Status = AssetOperationalStatus.ACTIVO
        };
        _dbContext.CapitalizableAssets.Add(asset);
        await _dbContext.SaveChangesAsync();

        var payload = new CalculateAssetDepreciationPayload(
            AssetId: asset.Id,
            FiscalYear: 2026,
            FiscalMonth: 1
        );

        var result = await _service.CalculateDepreciationAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.PeriodDepreciationAmount.Should().Be(10000m);
        result.Value.EndingBookValue.Should().Be(1190000m);
    }

    [Fact]
    public async Task CalculateDepreciation_SpecializedPolicy_AppliesAcceleratedRate()
    {
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(2);

        var category = new FixedAssetCategory
        {
            CompanyId = 2,
            Code = "TRACTO",
            Name = "Tractocamiones Transfronterizos",
            AnnualDepreciationRatePercent = 20.0m
        };
        _dbContext.FixedAssetCategories.Add(category);

        var asset = new CapitalizableAsset
        {
            CompanyId = 2,
            CategoryId = category.Id,
            AssetCode = "ACT-USA-01",
            EconomicNumber = "TR-USA-1",
            SerialVinNumber = "1M8GDM9A_USA_0001",
            Brand = "Peterbilt",
            Model = "579",
            ModelYear = 2024,
            AcquisitionCost = 2400000m,
            Status = AssetOperationalStatus.ACTIVO
        };
        _dbContext.CapitalizableAssets.Add(asset);
        await _dbContext.SaveChangesAsync();

        var payload = new CalculateAssetDepreciationPayload(
            AssetId: asset.Id,
            FiscalYear: 2026,
            FiscalMonth: 1
        );

        var result = await _service.CalculateDepreciationAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value!.PeriodDepreciationAmount.Should().Be(40000m);
        result.Value.EndingBookValue.Should().Be(2360000m);
    }

    [Fact]
    public async Task GetAssetDetail_ReturnsAssetWithTelemetryInvoicesAndDepreciation()
    {
        var asset = new CapitalizableAsset
        {
            CompanyId = 1,
            CategoryId = 1,
            AssetCode = "ACT-FULL-01",
            EconomicNumber = "TR-777",
            SerialVinNumber = "1M8GDM9A_FULL_001",
            Brand = "Kenworth",
            Model = "T680",
            ModelYear = 2023,
            AcquisitionCost = 3000000m,
            Status = AssetOperationalStatus.ACTIVO
        };
        _dbContext.CapitalizableAssets.Add(asset);

        var pos = new AssetTelemetryPosition
        {
            CompanyId = 1,
            AssetId = asset.Id,
            EconomicNumber = "TR-777",
            Latitude = 25.6866m,
            Longitude = -100.3161m,
            SpeedKmh = 60m,
            TelematicsProvider = "TTK",
            PositionTimestampUtc = DateTime.UtcNow
        };
        _dbContext.AssetTelemetryPositions.Add(pos);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetAssetDetailAsync(asset.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Asset.EconomicNumber.Should().Be("TR-777");
        result.Value.LastPosition.Should().NotBeNull();
        result.Value.LastPosition!.SpeedKmh.Should().Be(60m);
    }

    [Fact]
    public async Task GetSummary_ReturnsAggregatedMetricsCorrectly()
    {
        var asset1 = new CapitalizableAsset
        {
            CompanyId = 1,
            CategoryId = 1,
            AssetCode = "ACT-SUM-1",
            EconomicNumber = "TR-01",
            SerialVinNumber = "1M8GDM9A_SUM_0001",
            Brand = "Kenworth",
            Model = "T680",
            AcquisitionCost = 1000000m,
            ExchangeRate = 1.0m,
            IsMotorized = true,
            HasTelematicsGps = true,
            Status = AssetOperationalStatus.ACTIVO
        };

        var asset2 = new CapitalizableAsset
        {
            CompanyId = 1,
            CategoryId = 1,
            AssetCode = "ACT-SUM-2",
            EconomicNumber = "REM-01",
            SerialVinNumber = "1M8GDM9A_SUM_0002",
            Brand = "Utility",
            Model = "Caja Seca",
            AcquisitionCost = 500000m,
            ExchangeRate = 1.0m,
            IsMotorized = false,
            HasTelematicsGps = false,
            Status = AssetOperationalStatus.ACTIVO
        };

        _dbContext.CapitalizableAssets.AddRange(asset1, asset2);
        await _dbContext.SaveChangesAsync();

        var summary = await _service.GetSummaryAsync();

        summary.Should().NotBeNull();
        summary.TotalAssets.Should().BeGreaterThanOrEqualTo(2);
        summary.ActiveMotorizedUnits.Should().BeGreaterThanOrEqualTo(1);
        summary.ActiveTrailers.Should().BeGreaterThanOrEqualTo(1);
        summary.TotalCapitalizedValueMxn.Should().BeGreaterThanOrEqualTo(1500000m);
    }
}
