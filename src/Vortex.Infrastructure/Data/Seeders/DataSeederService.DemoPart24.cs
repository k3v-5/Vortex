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
    private async Task SeedDemoPart24Async(CancellationToken cancellationToken)
    {

        var ws1 = new MaintenanceWorkshop
        {
            Id = 1,
            CompanyId = 1,
            WorkshopCode = "TAL-MTY-01",
            WorkshopName = "Taller Central Patio Monterrey",
            WorkshopType = "PROPIO_PATIO",
            YardLocation = "Patio Central Monterrey",
            Address = "Av. San Nicolás 400, Col. Cuauhtémoc, San Nicolás de los Garza, N.L.",
            ContactPhone = "81-8300-1122",
            ManagerName = "Ing. Roberto Múzquiz",
            CapacityBays = 6,
            HourlyLaborRate = 480.00m,
            IsActive = true,
            Status = "ACTIVO"
        };

        var ws2 = new MaintenanceWorkshop
        {
            Id = 2,
            CompanyId = 2,
            WorkshopCode = "TAL-SIL-02",
            WorkshopName = "Centro de Servicio Freightliner Silao",
            WorkshopType = "EXTERNO_CONVENIO",
            YardLocation = "Silao Industrial Park",
            Address = "Carretera Federal 45 Km 156, Silao, Gto.",
            ContactPhone = "472-722-9900",
            ManagerName = "Lic. Fernando Elizondo",
            CapacityBays = 4,
            HourlyLaborRate = 650.00m,
            IsActive = true,
            Status = "ACTIVO"
        };

        _context.MaintenanceWorkshops.AddRange(ws1, ws2);


        var dtc1 = new DiagnosticTroubleCode
        {
            Id = 1,
            CompanyId = 1,
            SpnCode = 100,
            FmiCode = 1,
            DtcFormattedCode = "SPN 100 FMI 1",
            SystemCategory = "MOTOR",
            Description = "Baja Presión de Aceite de Motor - Nivel Crítico Inferior",
            DashLamp = "RED_STOP_LAMP",
            RecommendedAction = "Detener inmediatamente la unidad y apagar motor para evitar desbielamiento.",
            DerateRisk = true,
            MaxOperatingHoursBeforeLockout = 0,
            Status = "ACTIVO"
        };

        var dtc2 = new DiagnosticTroubleCode
        {
            Id = 2,
            CompanyId = 1,
            SpnCode = 3251,
            FmiCode = 18,
            DtcFormattedCode = "SPN 3251 FMI 18",
            SystemCategory = "EMISIONES_AFTERTREATMENT",
            Description = "Alta Presión Diferencial del Filtro de Partículas Diésel (DPF)",
            DashLamp = "AMBER_WARNING",
            RecommendedAction = "Programar regeneración estacionaria de DPF o servicio de limpieza en taller.",
            DerateRisk = false,
            MaxOperatingHoursBeforeLockout = 24,
            Status = "ACTIVO"
        };

        var dtc3 = new DiagnosticTroubleCode
        {
            Id = 3,
            CompanyId = 2,
            SpnCode = 5246,
            FmiCode = 0,
            DtcFormattedCode = "SPN 5246 FMI 0",
            SystemCategory = "EMISIONES_AFTERTREATMENT",
            Description = "Infracción de Reducción de Torque por Nivel Mínimo Crítico de DEF (Urea)",
            DashLamp = "RED_STOP_LAMP",
            RecommendedAction = "Rellenar tanque de DEF inmediatamente para evitar derate severo a ralentí por ECM.",
            DerateRisk = true,
            MaxOperatingHoursBeforeLockout = 2,
            Status = "ACTIVO"
        };

        _context.DiagnosticTroubleCodes.AddRange(dtc1, dtc2, dtc3);


        var ecm1 = new EcmTelematicsIngestion
        {
            Id = 1,
            CompanyId = 1,
            UnitId = 1,
            UnitEconomicNumber = "TR-101",
            IngestionTimestampUtc = nowUtc.AddMinutes(-15),
            OdometerKm = 125430.0m,
            EngineHours = 3450.0m,
            FuelConsumedTotalLiters = 48500.0m,
            InstantFuelEconomyKmPerLiter = 2.58m,
            DefLevelPercentage = 68.5m,
            DefConsumedTotalLiters = 1940.0m,
            EngineCoolantTempCelsius = 88.0m,
            EngineOilPressurePsi = 38.5m,
            ActiveDtcCount = 0,
            TelematicsProvider = "SAMSARA",
            Latitude = 25.6866m,
            Longitude = -100.3161m,
            IsIgnitionOn = true,
            Status = "NORMAL"
        };

        var ecm2 = new EcmTelematicsIngestion
        {
            Id = 2,
            CompanyId = 1,
            UnitId = 2,
            UnitEconomicNumber = "TR-202",
            IngestionTimestampUtc = nowUtc.AddMinutes(-5),
            OdometerKm = 210850.0m,
            EngineHours = 5620.0m,
            FuelConsumedTotalLiters = 81200.0m,
            InstantFuelEconomyKmPerLiter = 2.65m,
            DefLevelPercentage = 12.0m,
            DefConsumedTotalLiters = 3250.0m,
            EngineCoolantTempCelsius = 96.0m,
            EngineOilPressurePsi = 32.0m,
            ActiveDtcCount = 1,
            TelematicsProvider = "GEOTAB",
            Latitude = 20.9430m,
            Longitude = -101.4270m,
            IsIgnitionOn = true,
            Status = "ALERTA_DISPARADA"
        };

        _context.EcmTelematicsIngestions.AddRange(ecm1, ecm2);


        var inc1 = new WorkshopMaintenanceIncident
        {
            Id = 1,
            CompanyId = 1,
            IncidentFolio = "INC-2026-0001",
            UnitId = 2,
            UnitEconomicNumber = "TR-202",
            OperatorId = 2,
            OperatorName = "Roberto Gómez",
            IncidentDateUtc = nowUtc.AddDays(-2),
            DtcId = 2,
            SpnFmiCode = "SPN 3251 FMI 18",
            SystemCategory = "EMISIONES_AFTERTREATMENT",
            SeverityLevel = "MEDIA",
            DashLamp = "AMBER_WARNING",
            IncidentDescription = "Alerta de saturación en filtro DPF reportada en ruta Monterrey-Saltillo.",
            BlockDispatch = false,
            BlockOrderCreation = false,
            WorkshopId = 1,
            WorkshopName = "Taller Central Patio Monterrey",
            EstimatedLaborCost = 1200.00m,
            EstimatedPartsCost = 1600.00m,
            EstimatedTowingCost = 0.00m,
            EstimatedTotalCost = 2800.00m,
            Status = "EN_TALLER"
        };

        var inc2 = new WorkshopMaintenanceIncident
        {
            Id = 2,
            CompanyId = 2,
            IncidentFolio = "INC-2026-0002",
            UnitId = 4,
            UnitEconomicNumber = "TR-201",
            OperatorId = 4,
            OperatorName = "Ricardo Ramos",
            IncidentDateUtc = nowUtc.AddHours(-6),
            DtcId = 1,
            SpnFmiCode = "SPN 100 FMI 1",
            SystemCategory = "MOTOR",
            SeverityLevel = "CRITICA",
            DashLamp = "RED_STOP_LAMP",
            IncidentDescription = "Alarma sonora y lámpara roja de baja presión de aceite en trayecto Silao-Laredo.",
            Latitude = 20.5280m,
            Longitude = -100.8140m,
            BlockDispatch = true,
            BlockOrderCreation = true,
            WorkshopId = 2,
            WorkshopName = "Centro de Servicio Freightliner Silao",
            EstimatedLaborCost = 3500.00m,
            EstimatedPartsCost = 4200.00m,
            EstimatedTowingCost = 5500.00m,
            EstimatedTotalCost = 13200.00m,
            Status = "ABIERTO"
        };

        _context.WorkshopMaintenanceIncidents.AddRange(inc1, inc2);


        var plan1 = new PredictiveMaintenancePlan
        {
            Id = 1,
            CompanyId = 1,
            PlanCode = "PLAN-PREV-X15",
            PlanName = "Plan Preventivo Integral Cummins X15 Euro V",
            VehicleModelFamily = "Kenworth T680 Cummins X15",
            ServiceType = "SERVICIO_A",
            IntervalKm = 25000.0m,
            IntervalHours = 500.0m,
            AdvanceWarningKm = 2500.0m,
            AdvanceWarningHours = 50.0m,
            GraceExcessKmAllowed = 1000.0m,
            EstimatedDurationHours = 6.0m,
            ChecklistSummary = "Cambio de aceite 15W40, filtros de combustible y aceite, engrase general de chasis y quinta rueda.",
            Status = "ACTIVO"
        };

        var plan2 = new PredictiveMaintenancePlan
        {
            Id = 2,
            CompanyId = 2,
            PlanCode = "PLAN-PREV-DD15-EPA",
            PlanName = "Plan Predictivo Eficiencia Detroit DD15 Euro VI",
            VehicleModelFamily = "Freightliner Cascadia DD15",
            ServiceType = "SERVICIO_B",
            IntervalKm = 30000.0m,
            IntervalHours = 600.0m,
            AdvanceWarningKm = 3000.0m,
            AdvanceWarningHours = 60.0m,
            GraceExcessKmAllowed = 0.0m,
            EstimatedDurationHours = 8.0m,
            ChecklistSummary = "Inspección de sistema Aftertreatment SCR/DEF, filtros de aire, calibración de válvulas y prueba computarizada de inyectores.",
            Status = "ACTIVO"
        };

        _context.PredictiveMaintenancePlans.AddRange(plan1, plan2);
    }
}
