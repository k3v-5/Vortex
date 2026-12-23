using System;
using System.Collections.Generic;
using System.Linq;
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

public class FixedAssetsPhase147Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly FixedAssetsService _service;

    public FixedAssetsPhase147Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FixedAssetsTestDb_{Guid.NewGuid()}")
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
    public async Task CreateAsset_ValidPayload_CreatesCapitalizableAsset_Successfully()
    {

        var category = new FixedAssetCategory
        {
            CompanyId = 1,
            Code = "TRACTO",
            Name = "Tractocamiones Quinta Rueda",
            AnnualDepreciationRatePercent = 10.0m,
            AccountingTemplateCode = "1201-01",
            IsActive = true
        };
        _dbContext.FixedAssetCategories.Add(category);
        await _dbContext.SaveChangesAsync();

        var payload = new CreateOrUpdateAssetPayload(
            CategoryId: category.Id,
            AssetCode: "ACT-TR-001",
            EconomicNumber: "ECO-1001",
            SerialVinNumber: "3AKJHHDR5LSL89214",
            LicensePlates: "78-AB-9C",
            Brand: "Kenworth",
            Model: "T680",
            ModelYear: 2024,
            Capacity: "53 Pies / 40 Ton",
            Description: "Tractocamión Quinta Rueda para Carretera",
            AcquisitionDate: new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            AcquisitionCost: 3200000m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SalvageValue: 320000m,
            Status: 0,
            CurrentLocationOrHub: "CEDIS Cuautitlán",
            IsMotorized: true,
            HasTelematicsGps: true
        );

        var result = await _service.CreateOrUpdateAssetAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.AssetCode.Should().Be("ACT-TR-001");
        result.Value.EconomicNumber.Should().Be("ECO-1001");
        result.Value.CategoryName.Should().Be("Tractocamiones Quinta Rueda");
    }

    [Fact]
    public async Task CreateAsset_InvalidVin_ReturnsValidationError()
    {

        var payload = new CreateOrUpdateAssetPayload(
            CategoryId: 1,
            AssetCode: "ACT-002",
            EconomicNumber: "ECO-1002",
            SerialVinNumber: "SHORT_VIN", 
            LicensePlates: "88-CD-1E",
            Brand: "Freightliner",
            Model: "Cascadia",
            ModelYear: 2023,
            Capacity: "40 Ton",
            Description: "Tracto con VIN inválido",
            AcquisitionDate: DateTime.UtcNow,
            AcquisitionCost: 2800000m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SalvageValue: 280000m,
            Status: 0,
            CurrentLocationOrHub: "Patio Monterrey",
            IsMotorized: true,
            HasTelematicsGps: true
        );

        var result = await _service.CreateOrUpdateAssetAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("VIN vehicular debe tener exactamente 17 caracteres");
    }

    [Fact]
    public async Task CreateCategory_ValidPayload_CreatesCategory_Successfully()
    {

        var payload = new CreateAssetCategoryPayload(
            Code: "REMOLQUE",
            Name: "Semirremolques y Cajas Secas",
            Description: "Flota de arrastre capitalizable",
            AnnualDepreciationRatePercent: 20.0m,
            AccountingTemplateCode: "1202-01",
            IsActive: true
        );

        var result = await _service.CreateCategoryAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Code.Should().Be("REMOLQUE");
        result.Value.AnnualDepreciationRatePercent.Should().Be(20.0m);
    }

    [Fact]
    public async Task IngestTelemetry_ValidPosition_StoresPositionAndUpdatesLocation()
    {

        var asset = new CapitalizableAsset
        {
            CompanyId = 1,
            CategoryId = 1,
            AssetCode = "ACT-GPS-01",
            EconomicNumber = "TR-500",
            SerialVinNumber = "1M8GDM9A_EXAMPLE1",
            LicensePlates = "66-XY-1Z",
            Brand = "Kenworth",
            Model = "T880",
            ModelYear = 2022,
            AcquisitionDate = DateTime.UtcNow,
            AcquisitionCost = 2500000m,
            Status = AssetOperationalStatus.ACTIVO
        };
        _dbContext.CapitalizableAssets.Add(asset);
        await _dbContext.SaveChangesAsync();

        var payload = new IngestTelemetryPositionPayload(
            AssetId: asset.Id,
            Latitude: 19.5020m,
            Longitude: -99.1234m,
            AltitudeMeters: 2240m,
            SpeedKmh: 85.5m,
            HeadingDegrees: 180.0m,
            BatteryLevelPercent: 98.0m,
            CumulativeOdometerKm: 154200.5m,
            TelematicsProvider: "TTK",
            LastStreetOrHighway: "Autopista México-Querétaro Km 42",
            MunicipalityOrZone: "Tepotzotlán",
            StateOrProvince: "Estado de México",
            PanicButtonPressed: false,
            IgnitionOn: true
        );

        var result = await _service.IngestTelemetryPositionAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.EconomicNumber.Should().Be("TR-500");
        result.Value.SpeedKmh.Should().Be(85.5m);

        var updatedAsset = await _dbContext.CapitalizableAssets.FindAsync(asset.Id);
        updatedAsset!.CurrentLocationOrHub.Should().Contain("Autopista México-Querétaro");
    }

    [Fact]
    public async Task IngestTelemetry_PanicButton_SetsStatusToEnRevision()
    {

        var asset = new CapitalizableAsset
        {
            CompanyId = 1,
            CategoryId = 1,
            AssetCode = "ACT-PANIC-01",
            EconomicNumber = "TR-999",
            SerialVinNumber = "1M8GDM9A_PANIC_01",
            LicensePlates = "99-ZZ-9Z",
            Brand = "International",
            Model = "ProStar",
            ModelYear = 2021,
            AcquisitionCost = 2000000m,
            Status = AssetOperationalStatus.ACTIVO
        };
        _dbContext.CapitalizableAssets.Add(asset);
        await _dbContext.SaveChangesAsync();

        var payload = new IngestTelemetryPositionPayload(
            AssetId: asset.Id,
            Latitude: 20.1234m,
            Longitude: -98.5432m,
            AltitudeMeters: 2100m,
            SpeedKmh: 0m,
            HeadingDegrees: 0m,
            BatteryLevelPercent: 80.0m,
            CumulativeOdometerKm: 230000m,
            TelematicsProvider: "TTK",
            LastStreetOrHighway: "Libramiento Norte Km 15",
            MunicipalityOrZone: "Pachuca",
            StateOrProvince: "Hidalgo",
            PanicButtonPressed: true, 
            IgnitionOn: false
        );

        var result = await _service.IngestTelemetryPositionAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value!.PanicButtonPressed.Should().BeTrue();

        var updatedAsset = await _dbContext.CapitalizableAssets.FindAsync(asset.Id);
        updatedAsset!.Status.Should().Be(AssetOperationalStatus.EN_REVISION);
    }
}

