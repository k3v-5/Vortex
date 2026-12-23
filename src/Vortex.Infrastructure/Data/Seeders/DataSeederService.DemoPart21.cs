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
    private async Task SeedDemoPart21Async(CancellationToken cancellationToken)
    {

        var insp1 = new PhysicalMechanicalInspection
        {
            Id = 1,
            CompanyId = 1,
            InspectionFolio = "INSP-NOM068-20260211-001",
            UnitId = 1,
            EconomicNumber = "TR-101",
            OperatorId = 1,
            OperatorName = "Juan Pérez Hernández",
            InspectorName = "Ing. Roberto Garza",
            InspectionDateUtc = nowUtc.AddDays(-2),
            OdometerKm = 145200.0m,
            InspectionType = "PRE_VIAJE_PATIO",
            OverallResult = "APROBADO_CONFORME",
            IsOutOfService = false,
            Comments = "Unidad en condiciones físico-mecánicas óptimas para circular.",
            CreatedAtUtc = nowUtc.AddDays(-2),
            CreatedBy = "Ing. Roberto Garza"
        };

        var inspItem1 = new PhysicalMechanicalInspectionItem { Id = 1, CompanyId = 1, InspectionId = 1, SystemCategory = "FRENOS", ItemConcept = "Presión neumática y compresor", ConditionStatus = "OK", CreatedAtUtc = nowUtc.AddDays(-2) };
        var inspItem2 = new PhysicalMechanicalInspectionItem { Id = 2, CompanyId = 1, InspectionId = 1, SystemCategory = "DIRECCION", ItemConcept = "Juego en terminales y caja de dirección", ConditionStatus = "OK", CreatedAtUtc = nowUtc.AddDays(-2) };
        var inspItem3 = new PhysicalMechanicalInspectionItem { Id = 3, CompanyId = 1, InspectionId = 1, SystemCategory = "LLANTAS_RINES", ItemConcept = "Profundidad milimétrica (8.5 mm promedio)", ConditionStatus = "OK", CreatedAtUtc = nowUtc.AddDays(-2) };

        var insp2 = new PhysicalMechanicalInspection
        {
            Id = 2,
            CompanyId = 1,
            InspectionFolio = "INSP-NOM068-20260211-002",
            UnitId = 2,
            EconomicNumber = "TR-102",
            OperatorId = 2,
            OperatorName = "Carlos Ramírez Gómez",
            InspectorName = "Ing. Roberto Garza",
            InspectionDateUtc = nowUtc.AddDays(-1),
            OdometerKm = 210850.0m,
            InspectionType = "PRE_VIAJE_PATIO",
            OverallResult = "DEFECTO_MENOR_CONDICIONADO",
            IsOutOfService = false,
            Comments = "Defectos menores detectados. Se autoriza despacho con compromiso de reparación en taller en un plazo máximo de 48 horas.",
            CreatedAtUtc = nowUtc.AddDays(-1),
            CreatedBy = "Ing. Roberto Garza"
        };

        var inspItem4 = new PhysicalMechanicalInspectionItem { Id = 4, CompanyId = 1, InspectionId = 2, SystemCategory = "SISTEMA_ELECTRICO_LUCES", ItemConcept = "Luz calavera direccional izquierda", ConditionStatus = "NG_MENOR", DefectDescription = "Foco fundido en calavera trasera", CorrectiveAction = "Reemplazo de bombillo en taller programado en 48 hrs", CreatedAtUtc = nowUtc.AddDays(-1) };

        var insp3 = new PhysicalMechanicalInspection
        {
            Id = 3,
            CompanyId = 2,
            InspectionFolio = "INSP-NOM068-20260211-003",
            UnitId = 3,
            EconomicNumber = "TR-201",
            OperatorId = 3,
            OperatorName = "Miguel Ángel Torres",
            InspectorName = "Ing. Diana Santoyo",
            InspectionDateUtc = nowUtc.AddDays(-3),
            OdometerKm = 98400.0m,
            InspectionType = "DICTAMEN_UVA",
            OverallResult = "APROBADO_CONFORME",
            IsOutOfService = false,
            UvaDictamenFolio = "UVA-SICT-2026-8910",
            UvaVerificationCenter = "Centro de Verificación Ecológica y Físico-Mecánica del Norte",
            UvaHologramNumber = "HOL-NOM068-2026-4411",
            UvaValidityExpirationDateUtc = nowUtc.AddMonths(5),
            Comments = "Dictamen de verificación semestral aprobado con calificación excelente. Holograma oficial adherido.",
            CreatedAtUtc = nowUtc.AddDays(-3),
            CreatedBy = "Ing. Diana Santoyo"
        };

        var inspItem5 = new PhysicalMechanicalInspectionItem { Id = 5, CompanyId = 2, InspectionId = 3, SystemCategory = "QUINTA_RUEDA_ACOPLAMIENTO", ItemConcept = "Mordazas de quinta rueda y perno rey", ConditionStatus = "OK", CreatedAtUtc = nowUtc.AddDays(-3) };
        var inspItem6 = new PhysicalMechanicalInspectionItem { Id = 6, CompanyId = 2, InspectionId = 3, SystemCategory = "FRENOS", ItemConcept = "Sistema antibloqueo ABS y cámaras de frenado", ConditionStatus = "OK", CreatedAtUtc = nowUtc.AddDays(-3) };

        var insp4 = new PhysicalMechanicalInspection
        {
            Id = 4,
            CompanyId = 2,
            InspectionFolio = "INSP-NOM068-20260211-004",
            UnitId = 4,
            EconomicNumber = "TR-202",
            OperatorId = 4,
            OperatorName = "Alejandro Ruiz Mendoza",
            InspectorName = "Ing. Diana Santoyo",
            InspectionDateUtc = nowUtc.AddHours(-4),
            OdometerKm = 178900.0m,
            InspectionType = "PRE_VIAJE_PATIO",
            OverallResult = "DEFECTO_CRITICO_FUERA_SERVICIO",
            IsOutOfService = true,
            OutOfServiceReason = "Cero Tolerancia Físico-Mecánica Seguridad/FAST: Falla detectada en FRENOS (Fuga de aire severa en manguera de frenos y desgaste irregular en balata eje 2). Unidad declarada FUERA DE SERVICIO e inhabilitada para tránsito.",
            MaintenanceOrderId = 15004,
            Comments = "Bloqueo operativo inmediato. No despachar hasta dictamen aprobatorio de taller.",
            CreatedAtUtc = nowUtc.AddHours(-4),
            CreatedBy = "Ing. Diana Santoyo"
        };

        var inspItem7 = new PhysicalMechanicalInspectionItem { Id = 7, CompanyId = 2, InspectionId = 4, SystemCategory = "FRENOS", ItemConcept = "Línea neumática principal de servicio", ConditionStatus = "NG_CRITICO", DefectDescription = "Fuga audible de aire a 90 PSI en acople de manguera", CorrectiveAction = "Reemplazo inmediato de manguera y prueba de hermeticidad", CreatedAtUtc = nowUtc.AddHours(-4) };

        _context.PhysicalMechanicalInspections.AddRange(insp1, insp2, insp3, insp4);
        _context.PhysicalMechanicalInspectionItems.AddRange(inspItem1, inspItem2, inspItem3, inspItem4, inspItem5, inspItem6, inspItem7);


        var log1 = new DriverElectronicLogRecord
        {
            Id = 1,
            CompanyId = 1,
            LogFolio = "ELD-NOM087-20260211-0001",
            OperatorId = 1,
            OperatorName = "Juan Pérez Hernández",
            UnitId = 1,
            EconomicNumber = "TR-101",
            TripAssignmentFolio = "ASG-2026-001",
            DutyStatus = "DRIVING",
            StartTimeUtc = nowUtc.AddHours(-3),
            EndTimeUtc = nowUtc,
            DurationMinutes = 180,
            ContinuousDrivingMinutes = 180,
            Accumulated24hDrivingMinutes = 360,
            RestPeriodMinutes = 480,
            WeeklyAccumulatedHours = 32.5m,
            LocationName = "Carretera Federal 57D Km 180",
            Latitude = 21.1560m,
            Longitude = -100.9320m,
            ViolationType = "NINGUNA",
            IsAlertActive = false,
            CreatedAtUtc = nowUtc.AddHours(-3)
        };

        var log2 = new DriverElectronicLogRecord
        {
            Id = 2,
            CompanyId = 1,
            LogFolio = "ELD-NOM087-20260211-0002",
            OperatorId = 2,
            OperatorName = "Carlos Ramírez Gómez",
            UnitId = 2,
            EconomicNumber = "TR-102",
            TripAssignmentFolio = "ASG-2026-002",
            DutyStatus = "DRIVING",
            StartTimeUtc = nowUtc.AddMinutes(-325),
            EndTimeUtc = nowUtc,
            DurationMinutes = 325,
            ContinuousDrivingMinutes = 325,
            Accumulated24hDrivingMinutes = 620,
            RestPeriodMinutes = 480,
            WeeklyAccumulatedHours = 44.0m,
            LocationName = "Autopista México-Guadalajara Km 285",
            Latitude = 20.6597m,
            Longitude = -103.3496m,
            ViolationType = "EXCESO_CONDUCCION_CONTINUA_5H",
            IsAlertActive = true,
            SupervisorAcknowledgmentNotes = "El operador ha conducido 5.4 horas continuas, superando las 5 horas máximas de la Horas de Servicio. Alerta enviada a cabina para descenso obligatorio en parador seguro.",
            CreatedAtUtc = nowUtc.AddMinutes(-325)
        };

        var log3 = new DriverElectronicLogRecord
        {
            Id = 3,
            CompanyId = 2,
            LogFolio = "ELD-NOM087-20260211-0003",
            OperatorId = 3,
            OperatorName = "Miguel Ángel Torres",
            UnitId = 3,
            EconomicNumber = "TR-201",
            TripAssignmentFolio = "ASG-2026-003",
            DutyStatus = "ON_DUTY_NOT_DRIVING",
            StartTimeUtc = nowUtc.AddMinutes(-45),
            EndTimeUtc = nowUtc,
            DurationMinutes = 45,
            ContinuousDrivingMinutes = 0,
            Accumulated24hDrivingMinutes = 420,
            RestPeriodMinutes = 600,
            WeeklyAccumulatedHours = 28.0m,
            LocationName = "Puente Internacional Comercio Mundial III (Aduana NLD)",
            Latitude = 27.5332m,
            Longitude = -99.5398m,
            ViolationType = "NINGUNA",
            IsAlertActive = false,
            CreatedAtUtc = nowUtc.AddMinutes(-45)
        };

        var log4 = new DriverElectronicLogRecord
        {
            Id = 4,
            CompanyId = 2,
            LogFolio = "ELD-NOM087-20260211-0004",
            OperatorId = 4,
            OperatorName = "Alejandro Ruiz Mendoza",
            UnitId = 4,
            EconomicNumber = "TR-202",
            TripAssignmentFolio = "ASG-2026-004",
            DutyStatus = "SLEEPER_BERTH",
            StartTimeUtc = nowUtc.AddHours(-4),
            EndTimeUtc = nowUtc,
            DurationMinutes = 240,
            ContinuousDrivingMinutes = 0,
            Accumulated24hDrivingMinutes = 0,
            RestPeriodMinutes = 240,
            WeeklyAccumulatedHours = 15.0m,
            LocationName = "Patio Vortex Monterrey (Camarote)",
            Latitude = 25.6866m,
            Longitude = -100.3161m,
            ViolationType = "DESCANSO_INSUFICIENTE_8H",
            IsAlertActive = true,
            SupervisorAcknowledgmentNotes = "El operador requiere descanso ininterrumpido de 10 horas bajo política FAST. Faltan 6.0 horas para liberar asignación de viaje.",
            CreatedAtUtc = nowUtc.AddHours(-4)
        };

        _context.DriverElectronicLogRecords.AddRange(log1, log2, log3, log4);


        var prm1 = new SctRegulatoryPermit
        {
            Id = 1,
            CompanyId = 1,
            PermitFolio = "SICT-DGAF-2024-C8819",
            PermitType = "AUTOTRANSPORTE_FEDERAL_CARGA",
            UnitId = 1,
            EconomicNumber = "TR-101",
            IssuedByAuthority = "SICT",
            IssuedDateUtc = nowUtc.AddYears(-1),
            ExpirationDateUtc = nowUtc.AddYears(2),
            Status = "VIGENTE",
            Notes = "Permiso federal de autotransporte de carga general en vías de jurisdicción federal."
        };

        var prm2 = new SctRegulatoryPermit
        {
            Id = 2,
            CompanyId = 1,
            PermitFolio = "SICT-CONECTIVIDAD-2025-FULL-042",
            PermitType = "CONECTIVIDAD_DOBLE_REMOLQUE",
            UnitId = 2,
            EconomicNumber = "TR-102",
            IssuedByAuthority = "DGAF",
            IssuedDateUtc = nowUtc.AddMonths(-6),
            ExpirationDateUtc = nowUtc.AddDays(25),
            Status = "POR_VENCER",
            Notes = "Autorización expresa de conectividad para configuración tractocamión doblemente articulado."
        };

        var prm3 = new SctRegulatoryPermit
        {
            Id = 3,
            CompanyId = 2,
            PermitFolio = "SICT-FAST-EXP-2025-0012",
            PermitType = "CRUCE_INTERNACIONAL_FAST",
            UnitId = 3,
            EconomicNumber = "TR-201",
            IssuedByAuthority = "SICT",
            IssuedDateUtc = nowUtc.AddMonths(-8),
            ExpirationDateUtc = nowUtc.AddMonths(16),
            Status = "VIGENTE",
            Notes = "Autorización binacional de transporte para cruce expedito transfronterizo FAST."
        };

        var prm4 = new SctRegulatoryPermit
        {
            Id = 4,
            CompanyId = 2,
            PermitFolio = "UVA-NOM068-DICTAMEN-2025-119",
            PermitType = "DICTAMEN_VERIFICACION_UVA",
            UnitId = 4,
            EconomicNumber = "TR-202",
            IssuedByAuthority = "UVA_ACREDITADA",
            IssuedDateUtc = nowUtc.AddMonths(-7),
            ExpirationDateUtc = nowUtc.AddDays(-15),
            Status = "VENCIDO",
            Notes = "Dictamen de condiciones físico-mecánicas semestral vencido. Unidad requiere pase a centro de verificación UVA."
        };

        _context.SctRegulatoryPermits.AddRange(prm1, prm2, prm3, prm4);
    }
}
