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
    private async Task SeedDemoPart19Async(CancellationToken cancellationToken)
    {

        var target1_1 = new ExecutiveKpiTarget
        {
            Id = 1,
            CompanyId = 1,
            KpiCode = "OTD_PCT",
            KpiName = "On-Time Delivery (Entregas a Tiempo)",
            Category = "OPERACIONAL",
            FiscalYear = 2026,
            FiscalMonth = 0, 
            TargetValue = 92.00m,
            WarningThreshold = 88.00m,
            CriticalThreshold = 82.00m,
            UnitOfMeasure = "%",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Meta corporativa de cumplimiento en citas de entrega según política general."
        };

        var target1_2 = new ExecutiveKpiTarget
        {
            Id = 2,
            CompanyId = 1,
            KpiCode = "DIESEL_KM_L",
            KpiName = "Rendimiento Diésel Promedio Flota",
            Category = "OPERACIONAL",
            FiscalYear = 2026,
            FiscalMonth = 0,
            TargetValue = 2.45m,
            WarningThreshold = 2.30m,
            CriticalThreshold = 2.15m,
            UnitOfMeasure = "KM_L",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Meta de rendimiento en ruta nacional para unidades Freightliner Cascadia DD15."
        };

        var target1_3 = new ExecutiveKpiTarget
        {
            Id = 3,
            CompanyId = 1,
            KpiCode = "EMPTY_KM_PCT",
            KpiName = "Porcentaje Máximo de Kilómetros Vacíos",
            Category = "FLOTA",
            FiscalYear = 2026,
            FiscalMonth = 0,
            TargetValue = 15.00m,
            WarningThreshold = 18.00m,
            CriticalThreshold = 22.00m,
            UnitOfMeasure = "%",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Tope máximo admisible de tránsitos en lastre sin carga facturada."
        };

        var target1_4 = new ExecutiveKpiTarget
        {
            Id = 4,
            CompanyId = 1,
            KpiCode = "GROSS_MARGIN_PCT",
            KpiName = "Margen Bruto Operativo por Viaje",
            Category = "FINANCIERO",
            FiscalYear = 2026,
            FiscalMonth = 0,
            TargetValue = 15.00m,
            WarningThreshold = 12.00m,
            CriticalThreshold = 8.00m,
            UnitOfMeasure = "%",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Margen de contribución mínimo aceptable en fletes nacionales."
        };

        var target2_1 = new ExecutiveKpiTarget
        {
            Id = 5,
            CompanyId = 2,
            KpiCode = "OTD_PCT",
            KpiName = "On-Time Delivery (Entregas a Tiempo)",
            Category = "OPERACIONAL",
            FiscalYear = 2026,
            FiscalMonth = 0,
            TargetValue = 98.50m,
            WarningThreshold = 95.00m,
            CriticalThreshold = 92.00m,
            UnitOfMeasure = "%",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Estándar de máxima excelencia para tránsitos transfronterizos Just-in-Time."
        };

        var target2_2 = new ExecutiveKpiTarget
        {
            Id = 6,
            CompanyId = 2,
            KpiCode = "DIESEL_KM_L",
            KpiName = "Rendimiento Diésel Promedio Flota",
            Category = "OPERACIONAL",
            FiscalYear = 2026,
            FiscalMonth = 0,
            TargetValue = 2.85m,
            WarningThreshold = 2.65m,
            CriticalThreshold = 2.45m,
            UnitOfMeasure = "KM_L",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Meta de alta eficiencia aerodinámica en tractos EPA 2024."
        };

        var target2_3 = new ExecutiveKpiTarget
        {
            Id = 7,
            CompanyId = 2,
            KpiCode = "EMPTY_KM_PCT",
            KpiName = "Porcentaje Máximo de Kilómetros Vacíos",
            Category = "FLOTA",
            FiscalYear = 2026,
            FiscalMonth = 0,
            TargetValue = 8.00m,
            WarningThreshold = 10.00m,
            CriticalThreshold = 12.00m,
            UnitOfMeasure = "%",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Optimización de retornos binacionales (Laredo - Monterrey - Bajío)."
        };

        var target2_4 = new ExecutiveKpiTarget
        {
            Id = 8,
            CompanyId = 2,
            KpiCode = "GROSS_MARGIN_PCT",
            KpiName = "Margen Bruto Operativo por Viaje",
            Category = "FINANCIERO",
            FiscalYear = 2026,
            FiscalMonth = 0,
            TargetValue = 22.00m,
            WarningThreshold = 18.00m,
            CriticalThreshold = 14.00m,
            UnitOfMeasure = "%",
            NaturalDays = 365,
            BusinessDays = 260,
            Status = "ACTIVO",
            Notes = "Margen de fletes internacionales y transfer especializado."
        };

        _context.ExecutiveKpiTargets.AddRange(target1_1, target1_2, target1_3, target1_4, target2_1, target2_2, target2_3, target2_4);


        var snap1 = new ExecutiveKpiSnapshot
        {
            Id = 1,
            CompanyId = 1,
            KpiCode = "OTD_PCT",
            KpiName = "On-Time Delivery (Entregas a Tiempo)",
            Category = "OPERACIONAL",
            SnapshotDateUtc = nowUtc,
            FiscalYear = 2026,
            FiscalMonth = nowUtc.Month,
            TargetValue = 92.00m,
            ActualValue = 93.40m,
            VarianceValue = 1.40m,
            AchievementPercentage = 101.52m,
            HealthStatus = "EN_META",
            UnitOfMeasure = "%",
            TotalEvaluatedItems = 120
        };

        var snap2 = new ExecutiveKpiSnapshot
        {
            Id = 2,
            CompanyId = 1,
            KpiCode = "DIESEL_KM_L",
            KpiName = "Rendimiento Diésel Promedio Flota",
            Category = "OPERACIONAL",
            SnapshotDateUtc = nowUtc,
            FiscalYear = 2026,
            FiscalMonth = nowUtc.Month,
            TargetValue = 2.45m,
            ActualValue = 2.48m,
            VarianceValue = 0.03m,
            AchievementPercentage = 101.22m,
            HealthStatus = "EN_META",
            UnitOfMeasure = "KM_L",
            TotalEvaluatedItems = 85
        };

        var snap3 = new ExecutiveKpiSnapshot
        {
            Id = 3,
            CompanyId = 2,
            KpiCode = "OTD_PCT",
            KpiName = "On-Time Delivery (Entregas a Tiempo)",
            Category = "OPERACIONAL",
            SnapshotDateUtc = nowUtc,
            FiscalYear = 2026,
            FiscalMonth = nowUtc.Month,
            TargetValue = 98.50m,
            ActualValue = 98.80m,
            VarianceValue = 0.30m,
            AchievementPercentage = 100.30m,
            HealthStatus = "OPTIMO",
            UnitOfMeasure = "%",
            TotalEvaluatedItems = 95
        };

        var snap4 = new ExecutiveKpiSnapshot
        {
            Id = 4,
            CompanyId = 2,
            KpiCode = "GROSS_MARGIN_PCT",
            KpiName = "Margen Bruto de Rentabilidad",
            Category = "FINANCIERO",
            SnapshotDateUtc = nowUtc,
            FiscalYear = 2026,
            FiscalMonth = nowUtc.Month,
            TargetValue = 22.00m,
            ActualValue = 24.20m,
            VarianceValue = 2.20m,
            AchievementPercentage = 110.00m,
            HealthStatus = "OPTIMO",
            UnitOfMeasure = "%",
            TotalEvaluatedItems = 95
        };

        _context.ExecutiveKpiSnapshots.AddRange(snap1, snap2, snap3, snap4);
    }
}
