using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class FirstMilePickupPolicyAndHubTests : FirstMilePickupTestBase
{
    [Fact]
    public async Task MultiTenantPolicy_StrictProfilePolicy_UsesStrict4500DivisorAndCustomDetention()
    {
        var dto = new CreateFirstMilePickupOrderDto(
            CompanyId: 2,
            PickupFolio: "REC-VTXSEC-002",
            OrderId: null,
            CustomerId: 88,
            CustomerRfc: "GEN880101CT1",
            CustomerBusinessName: "General Electric Medical Seguridad",
            OriginLocationCode: "PL-GE-01",
            OriginAddress: "Parque Industrial Apodaca",
            ContactPerson: "Ing. Fernando Silva",
            ContactPhone: "818-555-9900",
            ScheduledPickupDateUtc: DateTime.UtcNow,
            TimeWindowStart: new TimeSpan(9, 0, 0),
            TimeWindowEnd: new TimeSpan(11, 0, 0),
            AssignedDriverEmployeeId: 40,
            AssignedDriverName: "Esteban Rentería",
            AssignedTractorEconomicNumber: "T-99",
            ServiceAgreedAmount: 4500m,
            Currency: "MXN",
            GeneralNotes: "Sello de alta seguridad ISO 17712",
            Packages: new List<AddPackageToPickupDto>
            {
                new AddPackageToPickupDto(
                    WaybillTrackingCode: "WB-VTXSEC-99",
                    ProductDescription: "Sensores médicos de alta precisión",
                    PackagingTypeCode: "4H",
                    QuantityPieces: 1,
                    GrossWeightKg: 30m,
                    LengthCm: 90m,
                    WidthCm: 50m,
                    HeightCm: 50m,
                    SatProductServiceCode: "42181500",
                    IsHazardousMaterial: false,
                    UnHazardousCode: null,
                    DeclaredCommercialValue: 120000m
                )
            }
        );

        var result = await _service.CreatePickupOrderAsync(dto);

        result.IsSuccess.Should().BeTrue();
        var order = result.Value;
        order.Should().NotBeNull();
        order!.TotalVolumetricWeightKg.Should().Be(50m);

        var policy = _policyProviderMock.Object.GetPolicy<IFirstMilePickupPolicy>(2);
        policy.VolumetricDivisor.Should().Be(4500m);
        policy.FreeWaitMinutesDefault.Should().Be(30);
        policy.DetentionFeePerHourDefault.Should().Be(750m);
        policy.CalculateDetentionFee(60, 30, 750m).Should().Be(375m);
    }

    [Fact]
    public async Task MultiTenantPolicy_StrictProfilePolicy_RejectsFinalizeWithoutScanningAllPackages()
    {
        var order = new FirstMilePickupOrder
        {
            CompanyId = 2,
            PickupFolio = "REC-VTXSEC-UNSCANNED",
            CustomerId = 88,
            CustomerRfc = "GEN880101CT1",
            CustomerBusinessName = "General Electric Seguridad",
            OriginAddress = "Parque Industrial Apodaca",
            ContactPerson = "Ing. Silva",
            ContactPhone = "818-555-9900",
            ScheduledPickupDateUtc = DateTime.UtcNow,
            Status = FirstMilePickupStatus.AtOriginLoading,
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 30m,
            TotalVolumetricWeightKg = 50m,
            ServiceAgreedAmount = 4500m,
            Currency = "MXN",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };

        var package = new PickupWaybillPackageItem
        {
            WaybillTrackingCode = "WB-VTXSEC-UNSCAN-01",
            ProductDescription = "Equipo médico",
            PackagingTypeCode = "4H",
            QuantityPieces = 1,
            GrossWeightKg = 30m,
            LengthCm = 50m,
            WidthCm = 50m,
            HeightCm = 50m,
            VolumetricWeightKg = 27.78m,
            BillableWeightKg = 30m,
            SatProductServiceCode = "42181500",
            DeclaredCommercialValue = 50000m,
            IsScannedAtPickup = false,
            BarcodeToken = "BAR-UNSCAN",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        order.Packages.Add(package);
        _dbContext.FirstMilePickupOrders.Add(order);
        await _dbContext.SaveChangesAsync();

        var completeDto = new CompletePickupOrderDto(
            Id: order.Id,
            ActualDepartureDateUtc: DateTime.UtcNow,
            ReceiverSignatureName: "Ing. Silva",
            DigitalProofOfDeliveryPodToken: "POD-VTXSEC-FAIL",
            CompletedByUser: "OPERADOR_1"
        );

        var result = await _service.CompletePickupOrderAsync(completeDto, 2);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Seguridad: El bulto WB-VTXSEC-UNSCAN-01 debe ser escaneado con código de barras");
    }

    [Fact]
    public async Task ReportIncidentAsync_RecordsIncidentAndSetsDelayedStatus()
    {
        var order = new FirstMilePickupOrder
        {
            CompanyId = 1,
            PickupFolio = "REC-INC-001",
            CustomerId = 77,
            CustomerRfc = "DAN800101XYZ",
            CustomerBusinessName = "Danone de México",
            OriginAddress = "Planta Toluca",
            ContactPerson = "Jaime Fuentes",
            ContactPhone = "722-123-4567",
            ScheduledPickupDateUtc = DateTime.UtcNow,
            Status = FirstMilePickupStatus.AtOriginLoading,
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 80m,
            TotalVolumetricWeightKg = 80m,
            ServiceAgreedAmount = 2100m,
            Currency = "MXN",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        _dbContext.FirstMilePickupOrders.Add(order);
        await _dbContext.SaveChangesAsync();

        var incidentDto = new ReportPickupIncidentDto(
            FirstMilePickupOrderId: order.Id,
            IncidentFolio: "INC-TOL-001",
            IncidentType: PickupIncidentType.ClientClosedOrAbsent,
            ReportedByDriverName: "Raúl Mendoza",
            DetailedDescription: "El portón de acceso del cliente se encuentra cerrado sin vigilante en caseta.",
            EvidencePhotoUrl: "https://storage.repa.com/incidents/tol_001.jpg",
            DelayTimeInMinutes: 60
        );

        var result = await _service.ReportIncidentAsync(incidentDto, 1);

        result.IsSuccess.Should().BeTrue();
        var record = result.Value;
        record.Should().NotBeNull();
        record!.IncidentFolio.Should().Be("INC-TOL-001");
        record.IncidentType.Should().Be(PickupIncidentType.ClientClosedOrAbsent);
        record.ResolutionStatus.Should().Be("PendingSupervisorReview");
        record.DelayTimeInMinutes.Should().Be(60);

        var updatedOrder = await _dbContext.FirstMilePickupOrders.FindAsync(order.Id);
        updatedOrder!.Status.Should().Be(FirstMilePickupStatus.IncidentDelayed);
    }

    [Fact]
    public async Task CreateCrossDockManifestAsync_ConsolidatesPackagesAndAssignsDocks()
    {
        var dto = new CreateCrossDockHubConsolidationDto(
            CompanyId: 1,
            HubManifestFolio: "CD-HUB-MTY-001",
            SourceHubWarehouseId: 5,
            SourceHubWarehouseName: "Hub Monterrey Logística",
            DestinationHubWarehouseId: 8,
            DestinationHubWarehouseName: "Hub Guadalajara Periférico",
            SortingDockNumber: "ANDEN-CLAS-02",
            OutboundLoadingDockNumber: "ANDEN-EMB-07",
            TotalConsolidatedPackages: 45,
            TotalConsolidatedWeightKg: 1850m,
            LinehaulTrunkAssignmentOrderId: 104,
            SupervisorEmployeeName: "Ing. Jorge Villaseñor",
            Notes: "Consolidado LTL nocturno MTY-GDL"
        );

        var result = await _service.CreateCrossDockManifestAsync(dto);

        result.IsSuccess.Should().BeTrue();
        var manifest = result.Value;
        manifest.Should().NotBeNull();
        manifest!.HubManifestFolio.Should().Be("CD-HUB-MTY-001");
        manifest.Status.Should().Be(CrossDockStatus.SortingInProcess);
        manifest.TotalConsolidatedPackages.Should().Be(45);
        manifest.TotalConsolidatedWeightKg.Should().Be(1850m);
    }

    [Fact]
    public async Task UpdateCrossDockStatusAsync_TransitionsThroughHubWorkflows()
    {
        var manifest = new CrossDockHubConsolidation
        {
            CompanyId = 1,
            HubManifestFolio = "CD-TRANS-001",
            SourceHubWarehouseId = 1,
            SourceHubWarehouseName = "Hub Monterrey",
            DestinationHubWarehouseId = 3,
            DestinationHubWarehouseName = "Hub Querétaro",
            SortingDockNumber = "D-03",
            OutboundLoadingDockNumber = "D-09",
            TotalConsolidatedPackages = 20,
            TotalConsolidatedWeightKg = 890m,
            Status = CrossDockStatus.SortingInProcess,
            SupervisorEmployeeName = "Ing. Garza",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        _dbContext.CrossDockHubConsolidations.Add(manifest);
        await _dbContext.SaveChangesAsync();

        var updateDto = new UpdateCrossDockStatusDto(
            Id: manifest.Id,
            NewStatus: CrossDockStatus.LoadedOnTrunk,
            UpdatedByUser: "JEFE_PATIO_QUERETARO",
            Notes: "Unidad troncal T-105 cargada para Querétaro"
        );

        var result = await _service.UpdateCrossDockStatusAsync(updateDto, 1);

        result.IsSuccess.Should().BeTrue();
        var updated = result.Value;
        updated.Should().NotBeNull();
        updated!.Status.Should().Be(CrossDockStatus.LoadedOnTrunk);
        updated.Notes.Should().Contain("Unidad troncal T-105");
    }
}
