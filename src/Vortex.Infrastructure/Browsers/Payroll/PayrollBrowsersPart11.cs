using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "incidencias-operativas-grid",
        Title = "Auditoría de Incidencias Operativas, Mecánicas y Reclamaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("IncidentFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("IncidentType", "Tipo Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("SeverityLevel", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("LocationCorridor", "Ubicación / Corredor", "string", null, true, "left"),
        new BrowserColumnDto("EstimatedDamageCostMxn", "Costo Estimado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IncidentDateUtc", "Fecha Incidencia", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Tractor u Operador", "text")
        }
        },
        storedProcedure: "stp_ReportarIncidencias_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "caja-ahorro-trabajadores-grid",
        Title = "Padrón y Aportaciones de Trabajadores a Caja de Ahorro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SavingsPeriodYear", "Ejercicio Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeTaxIdRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("BiweeklyContributionAmountMxn", "Aportación Quincenal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CompanyMatchingPercentage", "Aportación Empresa (%)", "number", "#,##0.00'%'", true, "right"),
        new BrowserColumnDto("TotalAccumulatedBalanceMxn", "Saldo Acumulado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Trabajador o RFC", "text")
        }
        },
        storedProcedure: "stp_CajaAhorroTrabajadores_List"
        );
    }
}
