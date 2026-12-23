using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart35Async(CancellationToken cancellationToken)
    {

        var zt1 = new PickupZoneTariffAgreement
        {
            Id = 1,
            CompanyId = 1,
            AgreementCode = "CONV-LTL-2026-Z1",
            ZoneName = "Zona Metropolitana Monterrey - Apodaca / Escobedo",
            ZoneClassification = "MetropolitanUrban",
            BasePickupFee = 850.0m,
            IncludedWeightBaseKg = 100.0m,
            PricePerExcessKg = 3.50m,
            SpecialHandlingPalletFee = 150.0m,
            FreeWaitTimeMinutes = 45,
            DetentionFeePerHour = 450.0m,
            IsActive = true,
            Notes = "Tarifa estándar distribución metropolitana grupo A"
        };

        var zt2 = new PickupZoneTariffAgreement
        {
            Id = 2,
            CompanyId = 2,
            AgreementCode = "CONV-LTL-2026-Z2",
            ZoneName = "Corredor Industrial Saltillo - Ramos Arizpe",
            ZoneClassification = "IndustrialSuburban",
            BasePickupFee = 1450.0m,
            IncludedWeightBaseKg = 200.0m,
            PricePerExcessKg = 4.20m,
            SpecialHandlingPalletFee = 250.0m,
            FreeWaitTimeMinutes = 30,
            DetentionFeePerHour = 750.0m,
            IsActive = true,
            Notes = "Tarifa express Seguridad automotriz"
        };

        var f38Pickup1 = new FirstMilePickupOrder
        {
            Id = 1,
            CompanyId = 1,
            PickupFolio = "REC-2026-00101",
            OrderId = 101,
            CustomerId = 1,
            CustomerRfc = "TME850101XYZ",
            CustomerBusinessName = "Ternium México S.A. de C.V.",
            OriginLocationCode = "PLANTA-CHURUBUSCO",
            OriginAddress = "Av. Churubusco 1000, Monterrey, N.L.",
            ContactPerson = "Ing. Miguel Ángel Peña",
            ContactPhone = "81-8123-4567",
            ScheduledPickupDateUtc = DateTime.UtcNow.AddHours(-4),
            ActualArrivalDateUtc = DateTime.UtcNow.AddHours(-3),
            ActualDepartureDateUtc = DateTime.UtcNow.AddHours(-2),
            Status = FirstMilePickupStatus.Completed,
            AssignedDriverEmployeeId = 1,
            AssignedDriverName = "Juan Pérez González",
            AssignedTractorEconomicNumber = "T-101",
            TotalPackagesCount = 2,
            TotalGrossWeightKg = 350.0m,
            TotalVolumetricWeightKg = 240.0m,
            ServiceAgreedAmount = 1850.0m,
            Currency = "MXN",
            DigitalProofOfDeliveryPodToken = "POD-REC-2026-880011",
            ReceiverSignatureName = "Miguel Ángel Peña (Almacén Embarques)",
            GeneralNotes = "Recolección de cajas de herramentales y piezas maquinadas"
        };

        var pkg1 = new PickupWaybillPackageItem
        {
            Id = 1,
            FirstMilePickupOrderId = 1,
            WaybillTrackingCode = "GUIA-2026-00101-1",
            ProductDescription = "Caja con herramentales de corte CNC",
            PackagingTypeCode = "4H",
            QuantityPieces = 5,
            GrossWeightKg = 150.0m,
            LengthCm = 80.0m,
            WidthCm = 60.0m,
            HeightCm = 50.0m,
            VolumetricWeightKg = 48.0m,
            BillableWeightKg = 150.0m,
            SatProductServiceCode = "78101802",
            IsHazardousMaterial = false,
            DeclaredCommercialValue = 35000.0m,
            IsScannedAtPickup = true,
            ScannedAtPickupDateUtc = DateTime.UtcNow.AddHours(-3),
            BarcodeToken = "BC-GUIA-2026-00101-1-A901"
        };

        var pkg2 = new PickupWaybillPackageItem
        {
            Id = 2,
            FirstMilePickupOrderId = 1,
            WaybillTrackingCode = "GUIA-2026-00101-2",
            ProductDescription = "Pallet con piezas forjadas especiales",
            PackagingTypeCode = "PL",
            QuantityPieces = 1,
            GrossWeightKg = 200.0m,
            LengthCm = 120.0m,
            WidthCm = 100.0m,
            HeightCm = 80.0m,
            VolumetricWeightKg = 192.0m,
            BillableWeightKg = 200.0m,
            SatProductServiceCode = "78101802",
            IsHazardousMaterial = false,
            DeclaredCommercialValue = 55000.0m,
            IsScannedAtPickup = true,
            ScannedAtPickupDateUtc = DateTime.UtcNow.AddHours(-3),
            BarcodeToken = "BC-GUIA-2026-00101-2-B202"
        };
        f38Pickup1.Packages.Add(pkg1);
        f38Pickup1.Packages.Add(pkg2);

        var f38Pickup2 = new FirstMilePickupOrder
        {
            Id = 2,
            CompanyId = 2,
            PickupFolio = "REC-2026-00102",
            OrderId = 102,
            CustomerId = 2,
            CustomerRfc = "CME900215AB1",
            CustomerBusinessName = "Carrier México S.A. de C.V.",
            OriginLocationCode = "PARQUE-KALOS",
            OriginAddress = "Parque Industrial Kalos Nave 4, Santa Catarina, N.L.",
            ContactPerson = "Lic. Andrea Garza",
            ContactPhone = "81-8901-2345",
            ScheduledPickupDateUtc = DateTime.UtcNow.AddHours(2),
            Status = FirstMilePickupStatus.Scheduled,
            AssignedDriverEmployeeId = 2,
            AssignedDriverName = "Carlos Gómez Morales",
            AssignedTractorEconomicNumber = "T-201",
            TotalPackagesCount = 1,
            TotalGrossWeightKg = 420.0m,
            TotalVolumetricWeightKg = 380.0m,
            ServiceAgreedAmount = 2400.0m,
            Currency = "MXN",
            GeneralNotes = "Seguridad: Tarima con compresores herméticos de exportación"
        };

        var pkg3 = new PickupWaybillPackageItem
        {
            Id = 3,
            FirstMilePickupOrderId = 2,
            WaybillTrackingCode = "GUIA-2026-00102-1",
            ProductDescription = "Tarima de compresores de refrigeración comercial",
            PackagingTypeCode = "PL",
            QuantityPieces = 4,
            GrossWeightKg = 420.0m,
            LengthCm = 120.0m,
            WidthCm = 100.0m,
            HeightCm = 142.5m,
            VolumetricWeightKg = 380.0m,
            BillableWeightKg = 420.0m,
            SatProductServiceCode = "78101802",
            IsHazardousMaterial = false,
            DeclaredCommercialValue = 75000.0m,
            IsScannedAtPickup = false,
            BarcodeToken = "BC-GUIA-2026-00102-1-C303"
        };
        f38Pickup2.Packages.Add(pkg3);

        var f38Inc1 = new PickupDeliveryIncidentRecord
        {
            Id = 1,
            FirstMilePickupOrderId = 1,
            IncidentFolio = "INC-REC-2026-001",
            IncidentType = PickupIncidentType.CargoNotReady,
            ReportedAtUtc = DateTime.UtcNow.AddHours(-3),
            ReportedByDriverName = "Juan Pérez González",
            DetailedDescription = "La mercancía en planta aún se encontraba en proceso de emplayado y flejado de seguridad.",
            ResolutionStatus = "ResolvedCargoAccepted",
            ResolutionNotes = "Cliente concluyó emplayado con 20 minutos de retraso sin aplicar cobro adicional de estadía.",
            DelayTimeInMinutes = 20
        };
        f38Pickup1.Incidents.Add(f38Inc1);

        var cd1 = new CrossDockHubConsolidation
        {
            Id = 1,
            CompanyId = 1,
            HubManifestFolio = "HUB-MF-2026-0044",
            SourceHubWarehouseId = 1,
            SourceHubWarehouseName = "CEDIS Central Monterrey (Apodaca)",
            DestinationHubWarehouseId = 2,
            DestinationHubWarehouseName = "Hub Fronterizo Nuevo Laredo",
            InboundArrivalDateUtc = DateTime.UtcNow.AddHours(-6),
            SortingDockNumber = "ANDEN-02",
            OutboundLoadingDockNumber = "ANDEN-08",
            TotalConsolidatedPackages = 12,
            TotalConsolidatedWeightKg = 3450.0m,
            LinehaulTrunkAssignmentOrderId = 8801,
            Status = CrossDockStatus.Consolidated,
            SupervisorEmployeeName = "Ing. Roberto Cavazos (Jefe de Patio Hub)",
            Notes = "Consolidado LTL nocturno ruta troncal MTY-NLD"
        };

        _context.PickupZoneTariffAgreements.Add(zt1);
        _context.PickupZoneTariffAgreements.Add(zt2);
        _context.FirstMilePickupOrders.Add(f38Pickup1);
        _context.FirstMilePickupOrders.Add(f38Pickup2);
        _context.CrossDockHubConsolidations.Add(cd1);
    }
}
