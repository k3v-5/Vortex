using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class FirstMilePickupOrderAndScanningTests : FirstMilePickupTestBase
{
    [Fact]
    public async Task GetDashboardSummaryAsync_ReturnsAccurateMetrics()
    {
        var today = DateTime.UtcNow;

        var order1 = new FirstMilePickupOrder
        {
            Id = 1,
            CompanyId = 1,
            PickupFolio = "REC-DASH-001",
            CustomerId = 10,
            CustomerRfc = "TER920512AB1",
            CustomerBusinessName = "Ternium México",
            OriginAddress = "Av. Churubusco 1000",
            ContactPerson = "Ing. Roberto Peña",
            ContactPhone = "818-123-4567",
            ScheduledPickupDateUtc = today,
            Status = FirstMilePickupStatus.AtOriginLoading,
            TotalPackagesCount = 2,
            TotalGrossWeightKg = 300m,
            TotalVolumetricWeightKg = 250m,
            ServiceAgreedAmount = 2500m,
            Currency = "MXN",
            CreatedAtUtc = today,
            CreatedBy = "TEST"
        };

        var order2 = new FirstMilePickupOrder
        {
            Id = 2,
            CompanyId = 1,
            PickupFolio = "REC-DASH-002",
            CustomerId = 11,
            CustomerRfc = "CAR850101XYZ",
            CustomerBusinessName = "Carrier México",
            OriginAddress = "Parque Industrial Huinala",
            ContactPerson = "Lic. Andrea Garza",
            ContactPhone = "818-765-4321",
            ScheduledPickupDateUtc = today,
            ActualDepartureDateUtc = today,
            Status = FirstMilePickupStatus.Completed,
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 150m,
            TotalVolumetricWeightKg = 200m,
            ServiceAgreedAmount = 1800m,
            Currency = "MXN",
            CreatedAtUtc = today,
            CreatedBy = "TEST"
        };

        var order3Scheduled = new FirstMilePickupOrder
        {
            Id = 3,
            CompanyId = 1,
            PickupFolio = "REC-DASH-003",
            CustomerId = 12,
            CustomerRfc = "FEM800101AB1",
            CustomerBusinessName = "Femsa Logística",
            OriginAddress = "Av. Alfonso Reyes 2202",
            ContactPerson = "Lic. Garza",
            ContactPhone = "818-000-1111",
            ScheduledPickupDateUtc = today,
            Status = FirstMilePickupStatus.Scheduled,
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 100m,
            TotalVolumetricWeightKg = 80m,
            ServiceAgreedAmount = 1200m,
            Currency = "MXN",
            CreatedAtUtc = today,
            CreatedBy = "TEST"
        };

        var incident = new PickupDeliveryIncidentRecord
        {
            Id = 1,
            FirstMilePickupOrderId = 1,
            IncidentFolio = "INC-DASH-001",
            IncidentType = PickupIncidentType.CargoNotReady,
            ReportedAtUtc = today,
            ReportedByDriverName = "Juan Pérez",
            DetailedDescription = "Material en tarima sin flejar",
            ResolutionStatus = "PendingSupervisorReview",
            DelayTimeInMinutes = 60,
            CreatedAtUtc = today,
            CreatedBy = "TEST"
        };
        order1.Incidents.Add(incident);

        var manifest = new CrossDockHubConsolidation
        {
            Id = 1,
            CompanyId = 1,
            HubManifestFolio = "CD-DASH-001",
            SourceHubWarehouseId = 1,
            SourceHubWarehouseName = "Hub MTY",
            DestinationHubWarehouseId = 2,
            DestinationHubWarehouseName = "Hub NLD",
            SortingDockNumber = "D-01",
            OutboundLoadingDockNumber = "D-05",
            TotalConsolidatedPackages = 3,
            TotalConsolidatedWeightKg = 500m,
            Status = CrossDockStatus.SortingInProcess,
            SupervisorEmployeeName = "Ing. Garza",
            CreatedAtUtc = today,
            CreatedBy = "TEST"
        };

        _dbContext.FirstMilePickupOrders.AddRange(order1, order2, order3Scheduled);
        _dbContext.CrossDockHubConsolidations.Add(manifest);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetDashboardSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        var summary = result.Value;
        summary.Should().NotBeNull();
        summary!.TotalScheduledPickupsToday.Should().Be(1);
        summary.TotalActivePickupsInProgress.Should().Be(1);
        summary.TotalCompletedPickupsThisMonth.Should().Be(1);
        summary.TotalOpenIncidentsReported.Should().Be(1);
        summary.TotalConsolidatedHubManifests.Should().Be(1);
        summary.TotalBillableWeightHandledKg.Should().Be(150m);
        summary.TotalPickupRevenueAmount.Should().Be(1800m);
        summary.TotalDetentionFeeAssessedAmount.Should().Be(450m);
    }

    [Fact]
    public async Task CreatePickupOrderAsync_CalculatesVolumetricAndBillableWeightCorrectly()
    {
        var dto = new CreateFirstMilePickupOrderDto(
            CompanyId: 1,
            PickupFolio: "REC-TEST-CALC-001",
            OrderId: null,
            CustomerId: 55,
            CustomerRfc: "CEM010203XYZ",
            CustomerBusinessName: "Cemex México",
            OriginLocationCode: "PLANTA-MTY",
            OriginAddress: "Av. Constitución 444",
            ContactPerson: "Laura Salinas",
            ContactPhone: "818-999-8877",
            ScheduledPickupDateUtc: DateTime.UtcNow.AddHours(2),
            TimeWindowStart: new TimeSpan(8, 0, 0),
            TimeWindowEnd: new TimeSpan(12, 0, 0),
            AssignedDriverEmployeeId: 20,
            AssignedDriverName: "Carlos Valenzuela",
            AssignedTractorEconomicNumber: "T-55",
            ServiceAgreedAmount: 3200m,
            Currency: "MXN",
            GeneralNotes: "Acceso con EPP completo",
            Packages: new List<AddPackageToPickupDto>
            {
                new AddPackageToPickupDto(
                    WaybillTrackingCode: "WB-CEM-01",
                    ProductDescription: "Bolsas de Cemento Especial Muestras",
                    PackagingTypeCode: "4H",
                    QuantityPieces: 2,
                    GrossWeightKg: 50m,
                    LengthCm: 100m,
                    WidthCm: 80m,
                    HeightCm: 50m,
                    SatProductServiceCode: "24101600",
                    IsHazardousMaterial: false,
                    UnHazardousCode: null,
                    DeclaredCommercialValue: 5000m
                )
            }
        );

        var result = await _service.CreatePickupOrderAsync(dto);

        result.IsSuccess.Should().BeTrue();
        var created = result.Value;
        created.Should().NotBeNull();
        created!.TotalPackagesCount.Should().Be(1);
        created.TotalGrossWeightKg.Should().Be(50m);
        created.TotalVolumetricWeightKg.Should().Be(80m);
        created.Status.Should().Be(FirstMilePickupStatus.Scheduled);

        var package = created.Packages.First();
        package.VolumetricWeightKg.Should().Be(80m);
        package.BillableWeightKg.Should().Be(80m);
        package.IsScannedAtPickup.Should().BeFalse();
    }

    [Fact]
    public async Task ScanPackageAtPickupAsync_MarksPackageScannedAndUpdatesCounts()
    {
        var order = new FirstMilePickupOrder
        {
            CompanyId = 1,
            PickupFolio = "REC-SCAN-001",
            CustomerId = 22,
            CustomerRfc = "HEB891011AA1",
            CustomerBusinessName = "Supermercados Internacionales HEB",
            OriginAddress = "CEDIS Huinala",
            ContactPerson = "Margarita Soto",
            ContactPhone = "818-000-1122",
            ScheduledPickupDateUtc = DateTime.UtcNow,
            Status = FirstMilePickupStatus.Scheduled,
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 200m,
            TotalVolumetricWeightKg = 180m,
            ServiceAgreedAmount = 2200m,
            Currency = "MXN",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };

        var package1 = new PickupWaybillPackageItem
        {
            WaybillTrackingCode = "WB-SCAN-P1",
            ProductDescription = "Abarrotes secos",
            PackagingTypeCode = "PL",
            QuantityPieces = 1,
            GrossWeightKg = 100m,
            LengthCm = 120m,
            WidthCm = 100m,
            HeightCm = 150m,
            VolumetricWeightKg = 360m,
            BillableWeightKg = 360m,
            SatProductServiceCode = "50101500",
            DeclaredCommercialValue = 15000m,
            IsScannedAtPickup = false,
            BarcodeToken = "BAR-001",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };

        order.Packages.Add(package1);
        _dbContext.FirstMilePickupOrders.Add(order);
        await _dbContext.SaveChangesAsync();

        var packageId = package1.Id;

        var result = await _service.ScanPackageAtPickupAsync(packageId, 1, "OPERADOR_RAMIRO");

        result.IsSuccess.Should().BeTrue();
        var updatedOrder = result.Value;
        updatedOrder.Should().NotBeNull();
        updatedOrder!.Status.Should().Be(FirstMilePickupStatus.AtOriginLoading);

        var pkg = updatedOrder.Packages.First(p => p.Id == packageId);
        pkg.IsScannedAtPickup.Should().BeTrue();
        pkg.ScannedAtPickupDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CompletePickupOrderAsync_EnforcesSignatureAndGeneratesPod()
    {
        var order = new FirstMilePickupOrder
        {
            CompanyId = 1,
            PickupFolio = "REC-POD-001",
            CustomerId = 33,
            CustomerRfc = "NEM850201BB2",
            CustomerBusinessName = "Nemak SAB de CV",
            OriginAddress = "Libramiento Saltillo Km 11",
            ContactPerson = "Ing. Manuel H.",
            ContactPhone = "818-222-3344",
            ScheduledPickupDateUtc = DateTime.UtcNow,
            ActualArrivalDateUtc = DateTime.UtcNow.AddHours(-1),
            Status = FirstMilePickupStatus.AtOriginLoading,
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 100m,
            TotalVolumetricWeightKg = 80m,
            ServiceAgreedAmount = 2800m,
            Currency = "MXN",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };

        var package = new PickupWaybillPackageItem
        {
            WaybillTrackingCode = "WB-NEM-01",
            ProductDescription = "Monoblocks de aluminio",
            PackagingTypeCode = "PL",
            QuantityPieces = 1,
            GrossWeightKg = 100m,
            LengthCm = 100m,
            WidthCm = 100m,
            HeightCm = 80m,
            VolumetricWeightKg = 160m,
            BillableWeightKg = 160m,
            SatProductServiceCode = "25171700",
            DeclaredCommercialValue = 50000m,
            IsScannedAtPickup = true,
            BarcodeToken = "BAR-NEM-01",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        order.Packages.Add(package);
        _dbContext.FirstMilePickupOrders.Add(order);
        await _dbContext.SaveChangesAsync();

        var completeDto = new CompletePickupOrderDto(
            Id: order.Id,
            ActualDepartureDateUtc: DateTime.UtcNow,
            ReceiverSignatureName: "Lic. Sandra Morales - Almacén Nemak",
            DigitalProofOfDeliveryPodToken: "POD-NEMAK-998877",
            CompletedByUser: "OPERADOR_GONZALEZ"
        );

        var result = await _service.CompletePickupOrderAsync(completeDto, 1);

        result.IsSuccess.Should().BeTrue();
        var completedOrder = result.Value;
        completedOrder.Should().NotBeNull();
        completedOrder!.Status.Should().Be(FirstMilePickupStatus.Completed);
        completedOrder.ReceiverSignatureName.Should().Be("Lic. Sandra Morales - Almacén Nemak");
        completedOrder.DigitalProofOfDeliveryPodToken.Should().Be("POD-NEMAK-998877");
        completedOrder.ActualDepartureDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CancelPickupOrderAsync_ValidatesStatusTransitionAndRecordsCancellationReason()
    {
        var order = new FirstMilePickupOrder
        {
            CompanyId = 1,
            PickupFolio = "REC-CANCEL-001",
            CustomerId = 44,
            CustomerRfc = "ACR901010AB1",
            CustomerBusinessName = "Arca Continental",
            OriginAddress = "Planta Topo Chico",
            ContactPerson = "Sr. Héctor Lozano",
            ContactPhone = "818-444-5566",
            ScheduledPickupDateUtc = DateTime.UtcNow.AddDays(1),
            Status = FirstMilePickupStatus.Scheduled,
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 50m,
            TotalVolumetricWeightKg = 40m,
            ServiceAgreedAmount = 1500m,
            Currency = "MXN",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        _dbContext.FirstMilePickupOrders.Add(order);
        await _dbContext.SaveChangesAsync();

        var result = await _service.CancelPickupOrderAsync(order.Id, 1, "SUPERVISOR_TRAFICO", "Cliente cancela solicitud por reprogramación de embarque");

        result.IsSuccess.Should().BeTrue();
        var cancelled = result.Value;
        cancelled.Should().NotBeNull();
        cancelled!.Status.Should().Be(FirstMilePickupStatus.Cancelled);
        cancelled.GeneralNotes.Should().Contain("Cliente cancela solicitud");
    }
}
