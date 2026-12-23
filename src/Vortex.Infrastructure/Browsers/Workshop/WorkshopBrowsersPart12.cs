using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart12
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "almacen-llantas-grid",
        Title = "Inventario y Almacén de Neumáticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("BrandName", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("ModelName", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("SizeName", "Medida", "string", null, true, "center"),
        new BrowserColumnDto("TireType", "Tipo Llanta", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CurrentTreadDepthMm", "Profundidad (mm)", "number", "0.0", true, "right"),
        new BrowserColumnDto("CurrentPressurePsi", "Presión (PSI)", "number", "0.0", true, "right"),
        new BrowserColumnDto("AccumulatedKilometers", "Km Acumulados", "number", "#,##0", true, "right"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico, Serie o Marca", "text"),
        new BrowserFilterDto("estatus", "Estatus (ALMACEN, MONTADA, EN_RENOVADO, DESECHO)", "text")
        }
        },
        storedProcedure: "stp_Llantas_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-llantas-grid",
        Title = "Reporte Ejecutivo y Costo por Kilómetro de Llantas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("BrandName", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("SizeName", "Medida", "string", null, true, "center"),
        new BrowserColumnDto("TireType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("RetreadCount", "Ciclos Renovado", "number", "0", true, "center"),
        new BrowserColumnDto("AccumulatedKilometers", "Km Totales", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalCost", "Costo Total ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CostPerKilometer", "CPK ($/km)", "number", "$0.0000", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o Serie", "text")
        }
        },
        storedProcedure: "stp_Llantas_Reporte_R20250828"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "semaforo-llantas-grid",
        Title = "Semáforo y Monitoreo de Desgaste Milimétrico",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireEconomicNumber", "No. Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad Montada", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("CurrentTreadDepthMm", "Milimetraje Actual", "number", "0.0", true, "right"),
        new BrowserColumnDto("WearStatus", "Semáforo Desgaste", "string", null, true, "center"),
        new BrowserColumnDto("PressurePsi", "Presión (PSI)", "number", "0.0", true, "right"),
        new BrowserColumnDto("LastInspectionDate", "Última Inspección", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "No. Llanta o Unidad", "text"),
        new BrowserFilterDto("wearStatus", "Semáforo (VERDE_OPTIMO, AMARILLO_PRECAUCION, ROJO_RETIRO_INMEDIATO)", "text")
        }
        },
        storedProcedure: "stp_ReporteSemaforeoLlantas_R20260831"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "renovado-llantas-grid",
        Title = "Control de Órdenes de Renovado y Cascos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Renovado", "string", null, true, "center"),
        new BrowserColumnDto("TireEconomicNumber", "No. Llanta", "string", null, true, "center"),
        new BrowserColumnDto("CascoQualityRating", "Calidad Casco", "string", null, true, "center"),
        new BrowserColumnDto("RetreadProviderName", "Planta Renovadora", "string", null, true, "left"),
        new BrowserColumnDto("RetreadTreadPattern", "Diseño de Banda", "string", null, true, "left"),
        new BrowserColumnDto("SentDateUtc", "Fecha Envío", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EstimatedCost", "Costo Estimado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ActualCost", "Costo Real", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Llanta o Proveedor", "text"),
        new BrowserFilterDto("status", "Estatus (ENVIADA, RECIBIDA, RECHAZADA)", "text")
        }
        },
        storedProcedure: "stp_Llantas_Renovado_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "grupos-graficas-grid",
        Title = "Administración de Tableros y Grupos de Gráficas Ejecutivas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("GroupCode", "Código Grupo", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Tablero", "string", null, true, "left"),
        new BrowserColumnDto("OperationalArea", "Área Operativa", "string", null, true, "center"),
        new BrowserColumnDto("DisplayOrder", "Orden", "number", "0", true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text")
        }
        },
        storedProcedure: "usp_Analytics_GraphicDashboardGroups_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "graficas-por-grupo-grid",
        Title = "Gráficas Dinámicas e Indicadores por Tablero Ejecutivo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("GroupId", "ID Grupo", "number", null, true, "center"),
        new BrowserColumnDto("ItemCode", "Código Elemento", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título Gráfica", "string", null, true, "left"),
        new BrowserColumnDto("ChartType", "Tipo Gráfica", "string", null, true, "center"),
        new BrowserColumnDto("MetricSourceKey", "Métrica Origen", "string", null, true, "center"),
        new BrowserColumnDto("RefreshIntervalMinutes", "Refresco (min)", "string", null, true, "center"),
        new BrowserColumnDto("SortOrder", "Orden", "number", "0", true, "right"),
        new BrowserColumnDto("IsVisible", "Visible", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Título", "text")
        }
        },
        storedProcedure: "usp_Analytics_GraphicDashboardItems_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "convenio-detalle-ruta-grid",
        Title = "Detalle de Tramos, Rutas y Tarifas Pactadas por Convenio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RouteCode", "Código Ruta", "string", null, true, "center"),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("DistanceKm", "Distancia (km)", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("VehicleType", "Configuración", "string", null, true, "center"),
        new BrowserColumnDto("AgreedBaseRate", "Tarifa Base Pactada", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RatePerKm", "Cuota por Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DemurrageRatePerHour", "Estadía/Hora", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Origen o Destino", "text"),
        new BrowserFilterDto("VehicleType", "Configuración", "text")
        }
        },
        storedProcedure: "stp_ConvenioDetalleRuta_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "relacion-ejecutivos-grid",
        Title = "Padrón de Asignación de Ejecutivos Comerciales y Cuentas Clave",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ExecutiveCode", "Código Ejecutivo", "string", null, true, "center"),
        new BrowserColumnDto("ExecutiveName", "Nombre Ejecutivo", "string", null, true, "left"),
        new BrowserColumnDto("ExecutiveEmail", "Correo Electrónico", "string", null, true, "left"),
        new BrowserColumnDto("ClientBusinessName", "Cliente Corporativo", "string", null, true, "left"),
        new BrowserColumnDto("CommissionSplitPercent", "Participación (%)", "number", "#,##0.00'%'", true, "right"),
        new BrowserColumnDto("AssignmentDateUtc", "Fecha Asignación", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Ejecutivo o Cliente", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_RelacionEjecutivos_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-comisionistas-grid",
        Title = "Reporte Ejecutivo de Comisionistas y Agentes Externos de Flete",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgentCode", "Código Agente", "string", null, true, "center"),
        new BrowserColumnDto("AgentFullName", "Nombre Completo", "string", null, true, "left"),
        new BrowserColumnDto("TaxIdRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("TotalSalesAttributedMxn", "Ventas Atribuidas", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CommissionAccruedMxn", "Comisión Devengada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CommissionPaidMxn", "Comisión Pagada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceOutstandingMxn", "Saldo Pendiente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Nombre o RFC", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReporteComisionistas_List"
        );
    }
}
