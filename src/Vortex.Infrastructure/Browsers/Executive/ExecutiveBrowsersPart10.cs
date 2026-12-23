using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "grupos-empresa",
        Title = "Grupos Corporativos, Consorcios y Filiales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("GroupCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("GroupName", "Nombre del Grupo", "string", null, true, "left"),
        new BrowserColumnDto("GroupType", "Tipo Grupo", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("ShareData", "Comparte Datos", "boolean", null, true, "center"),
        new BrowserColumnDto("ShareCompanies", "Comparte Empresas", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text"),
        new BrowserFilterDto("groupType", "Tipo Grupo", "text")
        }
        },
        storedProcedure: "stp_CorporateCompanyGroups_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "parametros-empresa-grid",
        Title = "Matriz de Parámetros de Configuración de Empresa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ParameterKey", "Clave Parámetro", "string", null, true, "left"),
        new BrowserColumnDto("ParameterName", "Nombre Parámetro", "string", null, true, "left"),
        new BrowserColumnDto("ParameterValue", "Valor Configurado", "string", null, true, "left"),
        new BrowserColumnDto("DataType", "Tipo Dato", "string", null, true, "center"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("IsEditable", "Editable", "boolean", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Clave o Nombre", "text"),
        new BrowserFilterDto("category", "Categoría", "text")
        }
        },
        storedProcedure: "stp_CompanyParameterSettings_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-liquidacion-audit-grid",
        Title = "Bitácora Maestra de Auditoría y Eventos de Liquidación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AuditFolio", "Folio Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("EventType", "Evento", "string", null, true, "center"),
        new BrowserColumnDto("PreviousStatus", "Estatus Anterior", "string", null, true, "center"),
        new BrowserColumnDto("NewStatus", "Nuevo Estatus", "string", null, true, "center"),
        new BrowserColumnDto("NetSettlementAmountMxn", "Monto Neto Liquidación", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PerformedByUser", "Usuario Auditor", "string", null, true, "left"),
        new BrowserColumnDto("PerformedAtUtc", "Fecha y Hora UTC", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("JustificationReason", "Justificación", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Operador o Usuario", "text"),
        new BrowserFilterDto("eventType", "Tipo de Evento", "text")
        }
        },
        storedProcedure: "stp_BitacoraLiquidacionMaster2_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-revolturas-grid",
        Title = "Trazabilidad Operativa y Consumo de Lotes de Revoltura",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Lote", "number", null, true, "center"),
        new BrowserColumnDto("IngredientCode", "Código Insumo", "string", null, true, "center"),
        new BrowserColumnDto("IngredientName", "Insumo / Materia Prima", "string", null, true, "left"),
        new BrowserColumnDto("PlannedQuantity", "Cant. Teórica", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("FinalActualQuantity", "Cant. Real Consumida", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitPrice", "Costo Unitario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalPrice", "Costo Total Insumo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Detalle", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Insumo", "text"),
        new BrowserFilterDto("idRevoltura", "ID de Lote", "number")
        }
        },
        storedProcedure: "stp_ReporteRevoltura_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-empaque-grid",
        Title = "Control y Reporte de Consumo de Materiales de Empaque",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReferenceFolio", "Folio Embarque / Orden", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("UnitCode", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("WaybillFolio", "Carta Porte", "string", null, true, "center"),
        new BrowserColumnDto("TotalPackagedUnits", "Unidades Empacadas", "number", "#,##0", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o Unidad", "text")
        }
        },
        storedProcedure: "stp_ReporteEmpaque"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reportes-genericos-grid",
        Title = "Catálogo General de Reportes y Formatos del Sistema",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReportCode", "Código Reporte", "string", null, true, "center"),
        new BrowserColumnDto("ReportName", "Nombre del Reporte", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría / Módulo", "string", null, true, "center"),
        new BrowserColumnDto("DefaultFormat", "Formato Predefinido", "string", null, true, "center"),
        new BrowserColumnDto("EstimatedExecutionSeconds", "Tiempo Estimado (s)", "number", "0", true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text"),
        new BrowserFilterDto("Category", "Categoría", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReportesGenericos_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reportes-automaticos-grid",
        Title = "Programación y Distribución Automatizada de Reportes Recurrentes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ScheduleCode", "Código Tarea", "string", null, true, "center"),
        new BrowserColumnDto("ReportName", "Reporte", "string", null, true, "left"),
        new BrowserColumnDto("ReportType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("Frequency", "Frecuencia", "string", null, true, "center"),
        new BrowserColumnDto("ExecutionTime", "Hora Ejecución", "string", null, true, "center"),
        new BrowserColumnDto("ExportFormat", "Formato", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("LastExecutionUtc", "Última Ejecución", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("NextExecutionUtc", "Próxima Ejecución", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Reporte", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "usp_Analytics_AutomatedReportSchedules_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "solicitudes-reportes-asincronos-grid",
        Title = "Bandeja de Solicitudes y Encolamiento de Reportes Asíncronos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RequestFolio", "Folio Solicitud", "string", null, true, "center"),
        new BrowserColumnDto("ReportTitle", "Título Reporte", "string", null, true, "left"),
        new BrowserColumnDto("RequestedByUsername", "Usuario Solicitante", "string", null, true, "left"),
        new BrowserColumnDto("DesiredFormat", "Formato", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ProgressPercent", "Progreso (%)", "number", "0%", true, "right"),
        new BrowserColumnDto("TotalRowsProcessed", "Filas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("FileSizeBytes", "Tamaño (Bytes)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Solicitud", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Título", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "usp_Analytics_AsyncReportRequests_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-logistica-historial-grid",
        Title = "Historial Completo de Checkpoints y Eventos de Bitácora Logística",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ShipmentFolio", "Folio Embarque", "string", null, true, "center"),
        new BrowserColumnDto("EventCode", "Código Evento", "string", null, true, "center"),
        new BrowserColumnDto("EventDescription", "Descripción Checkpoint", "string", null, true, "left"),
        new BrowserColumnDto("LocationName", "Lugar / Caseta", "string", null, true, "left"),
        new BrowserColumnDto("EventTimeUtc", "Fecha/Hora Evento", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("RecordedBy", "Registrado Por", "string", null, true, "center"),
        new BrowserColumnDto("IsDeviation", "Desvío / Incidencia", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Descripción", "text"),
        new BrowserFilterDto("EventCode", "Tipo Evento", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_seguimiento_logisticaHistorico_asp3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pricing-parameters-grid",
        Title = "Parámetros del Sistema de Pricing y Costeo Operativo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ParameterKey", "Clave Parámetro", "string", null, true, "left"),
        new BrowserColumnDto("ParameterDescription", "Descripción del Parámetro", "string", null, true, "left"),
        new BrowserColumnDto("NumericValue", "Valor Numérico", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TextValue", "Valor Texto", "string", null, true, "center"),
        new BrowserColumnDto("UnitOfMeasure", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Clave o Descripción", "text")
        }
        },
        storedProcedure: "stp_PricingParameters_List"
        );
    }
}
