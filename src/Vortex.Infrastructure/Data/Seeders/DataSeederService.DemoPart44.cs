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
    private async Task SeedDemoPart44Async(CancellationToken cancellationToken)
    {

        var f47Tire1 = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-PATIO-101",
            DotSerialNumber = "1DOT B99R 1224",
            Brand = "Michelin",
            Model = "X Multi D",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "RACK-A-01",
            TreadDepthMm = 22.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 9800.00m,
            AccumulatedCost = 9800.00m,
            Status = "MONTADA",
            CurrentUnitEconomicNumber = "TRACTO-101",
            CurrentAxlePositionCode = "E1-DIR-IZQ",
            RetreadCycleCount = 0,
            AccumulatedKm = 24500,
            AttachedTpmsSensorCode = "TPMS-SN-9901",
            Notes = "Neumático direccional original de fábrica montado en unidad principal."
        };

        var f47Tire2 = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-PATIO-102",
            DotSerialNumber = "1DOT B99R 1324",
            Brand = "Bridgestone",
            Model = "Ecopia H/L 001",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "RACK-A-02",
            TreadDepthMm = 18.5m,
            PressurePsi = 106.0m,
            PurchaseCost = 9400.00m,
            AccumulatedCost = 9400.00m,
            Status = "EN_PATIO_STOCK",
            RetreadCycleCount = 0,
            AccumulatedKm = 0,
            Notes = "Stock en rack de patio listo para montaje en eje de tracción."
        };

        var f47Tire3 = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-PATIO-103",
            DotSerialNumber = "1DOT B99R 0823",
            Brand = "Goodyear",
            Model = "G622 RSD",
            SizeSpecification = "295/75R22.5",
            TireCondition = "RENOVADA_R1",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "RACK-C-05",
            TreadDepthMm = 19.0m,
            PressurePsi = 104.0m,
            PurchaseCost = 8900.00m,
            AccumulatedCost = 12100.00m,
            Status = "EN_PROCESO_RENOVADO",
            RetreadCycleCount = 1,
            AccumulatedKm = 98000,
            Notes = "En planta Bandag Monterrey para aplicación de banda precurada R1."
        };

        var f47Tire4 = new YardTireInventory
        {
            CompanyId = 2,
            TireCode = "LL-PATIO-201",
            DotSerialNumber = "1DOT MCH8 4423",
            Brand = "Michelin",
            Model = "X Line Energy D",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_NUEVO_LAREDO",
            CurrentRackPosition = "RACK-EXP-01",
            TreadDepthMm = 21.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 10500.00m,
            AccumulatedCost = 10500.00m,
            Status = "MONTADA",
            CurrentUnitEconomicNumber = "TRACTO-201",
            CurrentAxlePositionCode = "E2-TRAC-EXT-IZQ",
            RetreadCycleCount = 0,
            AccumulatedKm = 15200,
            AttachedTpmsSensorCode = "TPMS-SN-C772",
            Notes = "Flota Verde Eficiencia certificada con sensor de presión telemático."
        };

        var f47Tire5 = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-PATIO-105",
            DotSerialNumber = "1DOT G622 1121",
            Brand = "Continental",
            Model = "HDL2 DL",
            SizeSpecification = "295/75R22.5",
            TireCondition = "DESECHO",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "ZONA-SCRAP-BAJA",
            TreadDepthMm = 2.4m,
            PressurePsi = 0.0m,
            PurchaseCost = 8700.00m,
            AccumulatedCost = 14500.00m,
            Status = "BAJA_DESECHO",
            RetreadCycleCount = 2,
            AccumulatedKm = 240000,
            Notes = "Fin de vida útil y fatiga de cuerdas en carcasa."
        };

        var f47Mounting1 = new YardTireMounting
        {
            CompanyId = 1,
            MountingFolio = "MNT-2026-00001",
            TireInventoryId = 1,
            TireCode = "LL-PATIO-101",
            UnitId = 101,
            UnitEconomicNumber = "TRACTO-101",
            AxleNumber = 1,
            PositionCode = "E1-DIR-IZQ",
            AxleType = "DIRECCION",
            MountingDateUtc = new DateTime(2026, 2, 10, 8, 30, 0, DateTimeKind.Utc),
            MountingOdometerKm = 120500,
            MountingTreadDepthMm = 22.0m,
            TechnicianName = "Juan Pérez González",
            CalibratedTorqueFootPounds = 475.0m,
            TorqueWrenchSerial = "TORQ-SNAPON-2025-01",
            IsActive = true,
            Notes = "Montaje con torque verificado a 475 lb-ft en patrón estrella."
        };

        var f47Mounting2 = new YardTireMounting
        {
            CompanyId = 2,
            MountingFolio = "MNT-2026-00002",
            TireInventoryId = 4,
            TireCode = "LL-PATIO-201",
            UnitId = 201,
            UnitEconomicNumber = "TRACTO-201",
            AxleNumber = 2,
            PositionCode = "E2-TRAC-EXT-IZQ",
            AxleType = "TRACCION",
            MountingDateUtc = new DateTime(2026, 2, 15, 10, 0, 0, DateTimeKind.Utc),
            MountingOdometerKm = 85200,
            MountingTreadDepthMm = 21.0m,
            TechnicianName = "Carlos Mendoza Silva",
            CalibratedTorqueFootPounds = 470.0m,
            TorqueWrenchSerial = "TORQ-DIG-CENAM-88",
            IsActive = true,
            Notes = "Montaje verificado con torquímetro digital calibrado CENAM."
        };

        var f47Inspection1 = new YardTireMillimeterInspection
        {
            CompanyId = 1,
            InspectionFolio = "INSP-2026-00001",
            TireInventoryId = 1,
            TireCode = "LL-PATIO-101",
            UnitEconomicNumber = "TRACTO-101",
            PositionCode = "E1-DIR-IZQ",
            AxleType = "DIRECCION",
            InspectionDateUtc = new DateTime(2026, 3, 1, 14, 0, 0, DateTimeKind.Utc),
            InspectorTechnicianName = "Mario Delgado Soto",
            InspectionYardCode = "PATIO_CENTRAL_MTY",
            OdometerKm = 125000,
            OuterShoulderDepthMm = 20.0m,
            CenterTreadDepthMm = 20.5m,
            InnerShoulderDepthMm = 19.8m,
            AverageTreadDepthMm = 20.1m,
            TpmsMeasuredPressurePsi = 105.0m,
            NominalPressurePsi = 105.0m,
            TemperatureCelsius = 28.5m,
            WearStatusLamp = "VERDE",
            IrregularWearType = "NINGUNO",
            RequiresImmediateDismount = false,
            ActionTaken = "CONTINUAR_OPERACION",
            Notes = "Desgaste uniforme excelente en eje direccional."
        };

        var f47Inspection2 = new YardTireMillimeterInspection
        {
            CompanyId = 1,
            InspectionFolio = "INSP-2026-00002",
            TireInventoryId = 5,
            TireCode = "LL-PATIO-105",
            UnitEconomicNumber = "TRACTO-104",
            PositionCode = "E3-TRAC-INT-DER",
            AxleType = "TRACCION",
            InspectionDateUtc = new DateTime(2026, 3, 5, 11, 20, 0, DateTimeKind.Utc),
            InspectorTechnicianName = "Mario Delgado Soto",
            InspectionYardCode = "PATIO_CENTRAL_MTY",
            OdometerKm = 240000,
            OuterShoulderDepthMm = 2.4m,
            CenterTreadDepthMm = 2.6m,
            InnerShoulderDepthMm = 2.2m,
            AverageTreadDepthMm = 2.4m,
            TpmsMeasuredPressurePsi = 98.0m,
            NominalPressurePsi = 105.0m,
            TemperatureCelsius = 31.0m,
            WearStatusLamp = "ROJO_DESMONTAJE",
            IrregularWearType = "DESGASTE_HOMBRO_INTERIOR",
            RequiresImmediateDismount = true,
            ActionTaken = "PROGRAMAR_DESMONTE_INMEDIATO",
            Notes = "Límite normativo Físico-Mecánica-SCT alcanzado (< 3.0 mm en tracción). Desmonte inmediato programado."
        };

        var f47Rotation1 = new YardTireRotation
        {
            CompanyId = 1,
            RotationFolio = "ROT-2026-00001",
            UnitEconomicNumber = "TRACTO-101",
            RotationDateUtc = new DateTime(2026, 2, 28, 9, 0, 0, DateTimeKind.Utc),
            OdometerKm = 124000,
            RotationTechnicianName = "Juan Pérez González",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            RotationPattern = "CRUZADA_X",
            RequiresWheelBalancing = true,
            WheelBalancingCompleted = true,
            AppliedTorqueFootPounds = 480.0m,
            TorqueWrenchSerial = "TORQ-SNAPON-2025-01",
            TotalTiresRotated = 4,
            Status = "COMPLETADA",
            Notes = "Rotación cruzada en tándem de tracción con balanceo dinámico y reapriete a 480 lb-ft."
        };

        var f47Retread1 = new YardTireRetreadOrder
        {
            CompanyId = 1,
            OrderFolio = "REN-2026-00001",
            TireInventoryId = 3,
            TireCode = "LL-PATIO-103",
            DotSerialNumber = "1DOT B99R 0823",
            RetreadPlantName = "Bandag Planta Norte",
            ShipmentDateUtc = new DateTime(2026, 2, 20, 16, 0, 0, DateTimeKind.Utc),
            ShipmentGuideNumber = "GUIA-BANDAG-88219",
            PreRetreadCasingInspectionApproved = true,
            ApprovedRetreadTreadPattern = "Bandag BDR-AS",
            RetreadCycleIndex = "R1",
            RetreadCost = 3200.00m,
            WarrantyPeriodMonths = 12,
            Status = "EN_PLANTA_RENOVADO",
            Notes = "Envío de casco con inspección shearográfica aprobada."
        };

        var f47Scrap1 = new YardTireScrapDisposal
        {
            CompanyId = 1,
            ScrapFolio = "SCRAP-2026-00001",
            TireInventoryId = 5,
            TireCode = "LL-PATIO-105",
            DotSerialNumber = "1DOT G622 1121",
            DisposalDateUtc = new DateTime(2026, 3, 6, 12, 0, 0, DateTimeKind.Utc),
            CertifiedTechnicianName = "Mario Delgado Soto",
            AuthorizingManagerName = "Ing. Roberto Garza Treviño",
            DamageClassification = "FIN_VIDA_R3",
            FinalOdometerKm = 240000,
            AccumulatedTotalKm = 240000,
            FinalTreadDepthMm = 2.4m,
            EcologicalDisposalCertificateNumber = "CERT-ECO-SEMARNAT-2026-9902",
            ScrapRecyclingFacilityName = "Recicladora Ecológica de Neumáticos del Norte S.A.",
            SalvageRecoveryAmount = 350.00m,
            RootCauseDiagnosis = "Desgaste natural de 3 ciclos y separación incipiente de lonas en corona.",
            Notes = "Baja definitiva autorizada y entregada a planta de trituración ecológica."
        };

        _context.YardTireInventories.AddRange(f47Tire1, f47Tire2, f47Tire3, f47Tire4, f47Tire5);
        _context.YardTireMountings.AddRange(f47Mounting1, f47Mounting2);
        _context.YardTireMillimeterInspections.AddRange(f47Inspection1, f47Inspection2);
        _context.YardTireRotations.Add(f47Rotation1);
        _context.YardTireRetreadOrders.Add(f47Retread1);
        _context.YardTireScrapDisposals.Add(f47Scrap1);
    }
}
