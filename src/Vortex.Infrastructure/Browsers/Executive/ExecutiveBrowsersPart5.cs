using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-posicion-activos-fijos",
        Title = "Consola de Ubicación y Posicionamiento de Activos Móviles (BrwPosicionDeActivos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("AssetType", "Tipo Activo", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("Plates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("LocationDescription", "Ubicación Actual", "string", null, true, "left"),
        new BrowserColumnDto("SpeedKmH", "Velocidad (km/h)", "number", null, true, "right"),
        new BrowserColumnDto("IgnitionStatus", "Ignición", "boolean", null, true, "center"),
        new BrowserColumnDto("OperationalStatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("AssetType", "Tipo", "select"),
        new BrowserFilterDto("OperationalStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_PosicionDeActivos_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-confronta-infonavit",
        Title = "Monitor y Confronta de Amortización de Créditos Infonavit (EBA vs Retenciones)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("CreditNumber", "No. Crédito Infonavit", "string", null, true, "center"),
        new BrowserColumnDto("DiscountType", "Tipo Descuento (UMI / Pct / Cuota)", "string", null, true, "center"),
        new BrowserColumnDto("DiscountValue", "Factor Descuento", "number", null, true, "right"),
        new BrowserColumnDto("InternalRetentionAmount", "Retenido Sistema", "number", null, true, "right"),
        new BrowserColumnDto("EbaBilledAmount", "Facturado EBA Infonavit", "number", null, true, "right"),
        new BrowserColumnDto("DifferenceAmount", "Diferencia Confronta", "number", null, true, "right"),
        new BrowserColumnDto("ConfrontaStatus", "Estatus Confronta", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Empleado o Crédito", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "select", DefaultValue: "2026")
        }
        },
        storedProcedure: "stp_Confronta_CreditoInfonavit_R20241021"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-lista-de-raya",
        Title = "Reporte Detallado de Lista de Raya Fiscal vs No Fiscal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("Position", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("FiscalBaseSalary", "Salario Base Fiscal", "number", null, true, "right"),
        new BrowserColumnDto("ProductivityBonus", "Bonos de Rendimiento", "number", null, true, "right"),
        new BrowserColumnDto("TotalFiscalWithholding", "Retenciones Fiscales", "number", null, true, "right"),
        new BrowserColumnDto("NetTakeHomePay", "Neto Pagado", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Empleado o Puesto", "text"),
        new BrowserFilterDto("Department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_ReporteListaDeRaya_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reportes-contables-periodos",
        Title = "Administración y Control de Cierre de Periodos Contables",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("MonthName", "Nombre Mes", "string", null, true),
        new BrowserColumnDto("Status", "Estatus Periodo", "badge", null, true, "center"),
        new BrowserColumnDto("TotalDebits", "Total Cargos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCredits", "Total Abonos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetIncome", "Resultado Neto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ClosedByUser", "Cerró", "string", null, true),
        new BrowserColumnDto("ClosedAtUtc", "Fecha Cierre", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Mes o Usuario", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number", DefaultValue: "2026")
        }
        },
        storedProcedure: "stp_PeriodosContbles_Administracion_Listar"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-tickets-errores",
        Title = "Bitácora y Análisis Causa-Raíz de Incidentes y Errores de Sistema",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TicketFolio", "Folio", "string", null, true),
        new BrowserColumnDto("Title", "Incidente / Error", "string", null, true),
        new BrowserColumnDto("SystemModuleCategory", "Módulo", "string", null, true),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("RootCauseAnalysis", "Causa Raíz Identificada", "string", null, true),
        new BrowserColumnDto("RequesterUserName", "Reportó", "string", null, true),
        new BrowserColumnDto("ResolvedAtUtc", "Fecha Resolución", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ReworkCount", "Reincidencias", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Causa Raíz", "text"),
        new BrowserFilterDto("SystemModuleCategory", "Módulo", "select"),
        new BrowserFilterDto("Priority", "Prioridad", "select")
        }
        },
        storedProcedure: "stp_ServiceDesk_ErrorReports_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "tickets-soporte-general",
        Title = "Consola de Tickets de Soporte General y Atención al Usuario",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TicketFolio", "Folio", "string", null, true),
        new BrowserColumnDto("Title", "Asunto", "string", null, true),
        new BrowserColumnDto("TicketType", "Tipo", "string", null, true),
        new BrowserColumnDto("SystemModuleCategory", "Módulo", "string", null, true),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("RequesterUserName", "Usuario", "string", null, true),
        new BrowserColumnDto("AssignedEngineerUserName", "Atiende", "string", null, true),
        new BrowserColumnDto("ReportedAtUtc", "Fecha", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Asunto o Usuario", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ServiceDesk_GeneralSupport_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "tickets-por-usuario",
        Title = "Historial y Seguimiento de Tickets por Usuario Solicitante",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TicketFolio", "Folio", "string", null, true),
        new BrowserColumnDto("Title", "Asunto Reportado", "string", null, true),
        new BrowserColumnDto("TicketType", "Tipo", "string", null, true),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("ReportedAtUtc", "Fecha Reporte", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ResolvedAtUtc", "Fecha Solución", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("UserRatingScore", "Calificación", "number", null, true, "center"),
        new BrowserColumnDto("UserFeedbackComments", "Comentarios de Servicio", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Asunto", "text"),
        new BrowserFilterDto("RequesterUserName", "Usuario", "text")
        }
        },
        storedProcedure: "stp_ServiceDesk_TicketsByUser_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-periodos-liquidacion-empresa",
        Title = "Control de Periodos de Liquidación por Empresa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("PeriodNumber", "Periodo #", "number", null, true, "center"),
        new BrowserColumnDto("PeriodName", "Nombre Periodo", "string", null, true),
        new BrowserColumnDto("PeriodType", "Tipo", "badge", null, true, "center"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalSettlementsCount", "Total Liqs", "number", null, true, "center"),
        new BrowserColumnDto("TotalDispersedAmount", "Monto Dispersado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsClosed", "Cerrado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre o Ejercicio", "text")
        }
        },
        storedProcedure: "stp_TripSettlements_Periods_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-papeleria-pendiente-liquidar",
        Title = "Control de Retención de Papelería y POD Pendientes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true),
        new BrowserColumnDto("DocumentType", "Tipo Documento", "badge", null, true, "center"),
        new BrowserColumnDto("DocumentDescription", "Descripción Evidencia", "string", null, true),
        new BrowserColumnDto("RetentionAmount", "Monto Retenido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsDelivered", "Entregado", "boolean", null, true, "center"),
        new BrowserColumnDto("IsReleased", "Liberado", "boolean", null, true, "center"),
        new BrowserColumnDto("ReleasedBy", "Liberó", "string", null, true),
        new BrowserColumnDto("ReleaseDateUtc", "Fecha Liberación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio Viaje o Descripción", "text")
        }
        },
        storedProcedure: "stp_TripSettlements_DocumentHolds_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autorizar-ptu",
        Title = "Mesa de Control y Autorización de Recibos de PTU",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FolioNumber", "Folio PTU", "string", null, true),
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true),
        new BrowserColumnDto("DaysWorkedInYear", "Días", "number", "0", true, "right"),
        new BrowserColumnDto("SalariesEarnedInYear", "Masa Salarial", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("GrossPtuPayable", "PTU Bruta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("WithheldIncomeTax", "Retención ISR", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPtuToPay", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina o Nombre", "text"),
        new BrowserFilterDto("Status", "Estatus", "select"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "number")
        }
        },
        storedProcedure: "stp_AutorizarPTU_List"
        );
    }
}
