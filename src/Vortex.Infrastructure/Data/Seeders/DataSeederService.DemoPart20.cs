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
    private async Task SeedDemoPart20Async(CancellationToken cancellationToken)
    {

        var ctAlert1 = new ControlTowerAlert
        {
            Id = 1,
            CompanyId = 1,
            AlertCode = "DEMORA_OTD_PREVENTIVA",
            Title = "Viaje V-2026-088 en riesgo de incumplimiento de cita OTD",
            Description = "Tracto TR-103 registra retención de 95 min en caseta Palmillas por congestionamiento vial. Cita programada en CDMX a las 14:00 hrs en riesgo de demora.",
            Category = "TRAFICO_DESPACHO",
            Severity = "ADVERTENCIA",
            RelatedEntity = "AssignmentOrder",
            RelatedEntityId = "V-2026-088",
            TriggeredAtUtc = nowUtc.AddMinutes(-40),
            IsResolved = false,
            CreatedBy = "TORRE_CONTROL_AUTO"
        };

        var ctAlert2 = new ControlTowerAlert
        {
            Id = 2,
            CompanyId = 1,
            AlertCode = "EXCESO_TIEMPO_ANDEN",
            Title = "Remolque R-501 excedió ventana de carga en patio logístico",
            Description = "El remolque R-501 acumula 5.2 horas en andén RAMPA-03 (Tolerancia máxima contractual: 4 horas). Se comienzan a generar cargos por estadías.",
            Category = "PATIOS",
            Severity = "ADVERTENCIA",
            RelatedEntity = "YardGateEvent",
            RelatedEntityId = "EVT-20260211-002",
            TriggeredAtUtc = nowUtc.AddMinutes(-75),
            IsResolved = false,
            CreatedBy = "SISTEMA_PATIOS"
        };

        var ctAlert3 = new ControlTowerAlert
        {
            Id = 3,
            CompanyId = 2,
            AlertCode = "DESVIO_CORREDOR_ROJO",
            Title = "¡ALERTA Seguridad! Desvío no autorizado de ruta en Libramiento Celaya",
            Description = "Tractocamión TR-201 con carga automotriz de exportación se desvió 3.8 km de la geocerca autorizada en corredor rojo nocturno.",
            Category = "SEGURIDAD",
            Severity = "CRITICA",
            RelatedEntity = "Unit",
            RelatedEntityId = "TR-201",
            TriggeredAtUtc = nowUtc.AddMinutes(-15),
            IsResolved = false,
            CreatedBy = "TELEMETRIA_GPS"
        };

        var ctAlert4 = new ControlTowerAlert
        {
            Id = 4,
            CompanyId = 1,
            AlertCode = "EFOS_69B_DEFINITIVO",
            Title = "Factura CxP vinculada a proveedor publicado en DOF Art. 69-B",
            Description = "Se detectó factura FAC-401 emitida por MATERIALES Y CONSTRUCCIONES EFOS SA (RFC: MCO1508209F2). Proveedor en situación DEFINITIVA.",
            Category = "FISCAL",
            Severity = "CRITICA",
            RelatedEntity = "VendorInvoice",
            RelatedEntityId = "FAC-401",
            TriggeredAtUtc = nowUtc.AddHours(-2),
            IsResolved = true,
            ResolvedAtUtc = nowUtc.AddMinutes(-10),
            ResolvedBy = "CONTRALORIA_FISCAL",
            ActionTaken = "Bloqueo operativo total de pagos y reversión de deducibilidad en póliza contable.",
            ResolutionNotes = "Dictamen emitido conforme al Art. 69-B CFF párrafo octavo.",
            CreatedBy = "AUDITORIA_FISCAL"
        };

        _context.ControlTowerAlerts.AddRange(ctAlert1, ctAlert2, ctAlert3, ctAlert4);


        var fin1 = new ExecutiveFinancialHealthRatio
        {
            Id = 1,
            CompanyId = 1,
            FiscalYear = 2026,
            FiscalMonth = nowUtc.Month,
            CurrentAssets = 24600000m,
            CurrentLiabilities = 18900000m,
            InventoryAmount = 2400000m,
            TotalAssets = 58000000m,
            TotalLiabilities = 31000000m,
            NetIncome = 2150000m,
            TotalRevenue = 19400000m,
            CurrentRatio = 1.30m,
            QuickRatio = 1.17m,
            SolvencyRatio = 0.53m,
            NetProfitMarginPercentage = 11.08m,
            WorkingCapital = 5700000m,
            HealthStatus = "SALUDABLE"
        };

        var fin2 = new ExecutiveFinancialHealthRatio
        {
            Id = 2,
            CompanyId = 2,
            FiscalYear = 2026,
            FiscalMonth = nowUtc.Month,
            CurrentAssets = 48500000m,
            CurrentLiabilities = 26200000m,
            InventoryAmount = 3800000m,
            TotalAssets = 112000000m,
            TotalLiabilities = 44000000m,
            NetIncome = 5850000m,
            TotalRevenue = 36800000m,
            CurrentRatio = 1.85m,
            QuickRatio = 1.71m,
            SolvencyRatio = 0.39m,
            NetProfitMarginPercentage = 15.90m,
            WorkingCapital = 22300000m,
            HealthStatus = "EXCELENTE"
        };

        _context.ExecutiveFinancialHealthRatios.AddRange(fin1, fin2);


        var audit1 = new VehicleWeightAndDimensionAudit
        {
            Id = 1,
            CompanyId = 1,
            AuditFolio = "AUD-NOM012-20260211-001",
            UnitId = 1,
            EconomicNumber = "TR-101",
            ConfigurationCode = "T3-S2",
            RoadClassification = "ET",
            MaximumAuthorizedWeightKg = 46500.0m,
            ActualGrossWeightKg = 45800.0m,
            TareWeightKg = 15200.0m,
            PayloadWeightKg = 30600.0m,
            OverweightKg = 0.0m,
            OverweightPercentage = 0.0m,
            TotalLengthMeters = 16.50m,
            MaxAuthorizedLengthMeters = 16.50m,
            TotalWidthMeters = 2.55m,
            TotalHeightMeters = 4.15m,
            HasConnectivityAuthorization = false,
            ScaleTicketFolio = "BASC-MTY-99120",
            OriginLocation = "Monterrey, NL",
            DestinationLocation = "San Luis Potosí, SLP",
            ComplianceStatus = "APROBADO_CONFORME",
            InspectorNotes = "Pesos y dimensiones dentro de los límites de la NOM-012-SCT.",
            CreatedAtUtc = nowUtc.AddDays(-2),
            CreatedBy = "AUDITOR_BASCULA"
        };

        var audit2 = new VehicleWeightAndDimensionAudit
        {
            Id = 2,
            CompanyId = 1,
            AuditFolio = "AUD-NOM012-20260211-002",
            UnitId = 2,
            EconomicNumber = "TR-102",
            Trailer1EconomicNumber = "R-501",
            Trailer2EconomicNumber = "R-502",
            DollyEconomicNumber = "D-101",
            ConfigurationCode = "T3-S2-R4",
            RoadClassification = "B",
            MaximumAuthorizedWeightKg = 66500.0m,
            ActualGrossWeightKg = 69800.0m,
            TareWeightKg = 22400.0m,
            PayloadWeightKg = 47400.0m,
            OverweightKg = 3300.0m,
            OverweightPercentage = 4.96m,
            TotalLengthMeters = 30.80m,
            MaxAuthorizedLengthMeters = 31.00m,
            TotalWidthMeters = 2.60m,
            TotalHeightMeters = 4.20m,
            HasConnectivityAuthorization = true,
            ConnectivityAuthorizationFolio = "SICT-CONECT-2025-042",
            ScaleTicketFolio = "BASC-QRO-55410",
            OriginLocation = "Querétaro, QRO",
            DestinationLocation = "Guadalajara, JAL",
            ComplianceStatus = "SOBREPESO_DETECTADO",
            InspectorNotes = "Sobrepeso de 3,300 kg detectado en báscula. Supera margen de tolerancia del 1.5%. Despacho condicionado a transvase.",
            CreatedAtUtc = nowUtc.AddDays(-1),
            CreatedBy = "AUDITOR_BASCULA"
        };

        var audit3 = new VehicleWeightAndDimensionAudit
        {
            Id = 3,
            CompanyId = 2,
            AuditFolio = "AUD-NOM012-20260211-003",
            UnitId = 3,
            EconomicNumber = "TR-201",
            Trailer1EconomicNumber = "R-502",
            ConfigurationCode = "T3-S2",
            RoadClassification = "ET",
            MaximumAuthorizedWeightKg = 46500.0m,
            ActualGrossWeightKg = 46200.0m,
            TareWeightKg = 15100.0m,
            PayloadWeightKg = 31100.0m,
            OverweightKg = 0.0m,
            OverweightPercentage = 0.0m,
            TotalLengthMeters = 16.20m,
            MaxAuthorizedLengthMeters = 16.50m,
            TotalWidthMeters = 2.60m,
            TotalHeightMeters = 4.20m,
            HasConnectivityAuthorization = false,
            ScaleTicketFolio = "BASC-NLD-11092",
            OriginLocation = "Silao, GTO",
            DestinationLocation = "Nuevo Laredo, TAMPS (Exportación)",
            ComplianceStatus = "APROBADO_CONFORME",
            InspectorNotes = "Pesos y dimensiones certificados al 100% bajo estándar NOM-012 y DOT.",
            CreatedAtUtc = nowUtc.AddHours(-18),
            CreatedBy = "AUDITOR_BASCULA_VTXSEC"
        };

        var audit4 = new VehicleWeightAndDimensionAudit
        {
            Id = 4,
            CompanyId = 2,
            AuditFolio = "AUD-NOM012-20260211-004",
            UnitId = 4,
            EconomicNumber = "TR-202",
            Trailer1EconomicNumber = "R-503",
            Trailer2EconomicNumber = "R-504",
            DollyEconomicNumber = "D-102",
            ConfigurationCode = "T3-S2-R4",
            RoadClassification = "C",
            MaximumAuthorizedWeightKg = 66500.0m,
            ActualGrossWeightKg = 64800.0m,
            TareWeightKg = 22100.0m,
            PayloadWeightKg = 42700.0m,
            OverweightKg = 0.0m,
            OverweightPercentage = 0.0m,
            TotalLengthMeters = 30.50m,
            MaxAuthorizedLengthMeters = 31.00m,
            TotalWidthMeters = 2.60m,
            TotalHeightMeters = 4.22m,
            HasConnectivityAuthorization = false,
            ScaleTicketFolio = "BASC-ZAC-88120",
            OriginLocation = "Zacatecas, ZAC",
            DestinationLocation = "Torreón, COAH",
            ComplianceStatus = "RUTA_NO_AUTORIZADA",
            InspectorNotes = "Ruta en camino C estrictamente prohibida para flota de exportación bajo estándar FAST/Seguridad.",
            CreatedAtUtc = nowUtc.AddHours(-6),
            CreatedBy = "AUDITOR_BASCULA_VTXSEC"
        };

        _context.VehicleWeightAndDimensionAudits.AddRange(audit1, audit2, audit3, audit4);
    }
}
