using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-mantenimiento",
        Title = "Órdenes de Mantenimiento de Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RowId", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("Unidad", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Taller", "Taller", "string", null, true, "left"),
        new BrowserColumnDto("TipoOrden", "Tipo Orden", "string", null, true, "center"),
        new BrowserColumnDto("Fecha", "Fecha Apertura", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("FechaEntrega", "Fecha Entrega", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Proveedor", "Proveedor / Taller Ext.", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Filtro General", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select", DefaultValue: ""),
        new BrowserFilterDto("B", "Es Base", "hidden", DefaultValue: 0)
        }
        },
        storedProcedure: "stp_PickOrdenesMtto_Select_V6"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "citas-taller",
        Title = "Citas y Recepción en Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Unidad", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Taller", "Taller", "string", null, true, "left"),
        new BrowserColumnDto("Fecha", "Fecha Cita", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Observaciones", "Observaciones", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("OM", "Orden Mtto", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Unidad", "No. Económico", "text"),
        new BrowserFilterDto("Taller", "Taller", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_ConfirmacionCitasTaller_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rentabilidad-viajes-bi",
        Title = "Tablero Ejecutivo de Rentabilidad de Viajes y Margen Operativo (f_ImporteVentaPorPedidoxTipo)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("OrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("RouteName", "Ruta", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (Km)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("TotalRevenueMxn", "Ingreso Flete Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDirectCostsMxn", "Costos Operativos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("GrossProfitMxn", "Margen Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProfitMarginPercent", "Margen (%)", "number", "+#,##0.0%;-#,##0.0%;0.0%", true, "right"),
        new BrowserColumnDto("MarginPerKm", "Margen/Km", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProfitabilityEvaluation", "Evaluación BI", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ProfitabilityEvaluation", "Dictamen Margen", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RentabilidadViajes_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-llantas-milimetraje",
        Title = "Control Integral de Neumáticos, Cascos y Desgaste Milimétrico",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("SerialNumber", "Serie / DOT", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("Size", "Medida", "string", null, true, "center"),
        new BrowserColumnDto("TireType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("CurrentUnitNumber", "Unidad Asignada", "string", null, true, "center"),
        new BrowserColumnDto("AxlePosition", "Posición Eje", "string", null, true, "left"),
        new BrowserColumnDto("CurrentTreadDepthMm", "Dibujo Actual (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("RetreadCount", "Ciclos Renovado", "number", null, true, "center"),
        new BrowserColumnDto("ConditionStatus", "Semáforo Condición", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ConditionStatus", "Condición", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Brand", "Marca", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Llantas_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "indicadores-financieros-ejecutivos",
        Title = "Indicadores Financieros Ejecutivos (Liquidez, Solvencia y Márgenes)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("CurrentRatio", "Liquidez Corriente", "number", "0.00", true, "right"),
        new BrowserColumnDto("QuickRatio", "Prueba del Ácido", "number", "0.00", true, "right"),
        new BrowserColumnDto("SolvencyRatio", "Solvencia (Apalancamiento)", "number", "0.00", true, "right"),
        new BrowserColumnDto("NetProfitMarginPercentage", "Margen Neto %", "number", "0.00%", true, "right"),
        new BrowserColumnDto("WorkingCapital", "Capital de Trabajo ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("HealthStatus", "Semáforo Salud", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "select", DefaultValue: "2026"),
        new BrowserFilterDto("HealthStatus", "Semáforo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_IndicadoresFinancieros_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-horas-servicio-nom087",
        Title = "Bitácora Electrónica de Horas de Servicio del Conductor (Horas de Servicio-SCT / ELD)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LogFolio", "Folio Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Conductor / Operador", "string", null, true, "left"),
        new BrowserColumnDto("EconomicNumber", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("DutyStatus", "Estatus de Servicio", "string", null, true, "center"),
        new BrowserColumnDto("StartTimeUtc", "Inicio Evento", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ContinuousDrivingMinutes", "Manejo Continuo (min)", "number", null, true, "right"),
        new BrowserColumnDto("Accumulated24hDrivingMinutes", "Acumulado 24h (min)", "number", null, true, "right"),
        new BrowserColumnDto("ViolationType", "Infracción Horas de Servicio", "string", null, true, "center"),
        new BrowserColumnDto("IsAlertActive", "Alerta Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DutyStatus", "Estatus de Servicio", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ViolationType", "Infracción", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BitacoraHorasServicio_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "casetas-autopista-catalogo",
        Title = "Catálogo Maestro de Casetas de Autopista y Tarifas por Ejes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BoothCode", "Clave Caseta", "string", null, true, "center"),
        new BrowserColumnDto("BoothName", "Nombre Caseta", "string", null, true, "left"),
        new BrowserColumnDto("HighwayName", "Autopista", "string", null, true, "left"),
        new BrowserColumnDto("ConcessionaireName", "Concesionaria", "string", null, true, "left"),
        new BrowserColumnDto("SegmentKm", "Kilómetro", "number", null, true, "right"),
        new BrowserColumnDto("StandardAxles2Cost", "Costo 2 Ejes", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("StandardAxles5Cost", "Costo 5 Ejes (T3-S2)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("StandardAxles9Cost", "Costo 9 Ejes (Full)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Latitude", "Latitud", "number", null, true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ConcessionaireName", "Concesionaria", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CasetasAutopista_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "alertas-dtc-codigos-falla",
        Title = "Catálogo y Monitor de Códigos de Falla DTC (SPN / FMI)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DtcFormattedCode", "Código DTC", "string", null, true, "center"),
        new BrowserColumnDto("SpnCode", "SPN", "number", null, true, "center"),
        new BrowserColumnDto("FmiCode", "FMI", "number", null, true, "center"),
        new BrowserColumnDto("SystemCategory", "Sistema Vehicular", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción Falla", "string", null, true, "left"),
        new BrowserColumnDto("DashLamp", "Lámpara Tablero", "string", null, true, "center"),
        new BrowserColumnDto("DerateRisk", "Riesgo Derate", "boolean", null, true, "center"),
        new BrowserColumnDto("MaxOperatingHoursBeforeLockout", "Horas Límite", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("SystemCategory", "Sistema", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("DashLamp", "Lámpara", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_AlertasDTC_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-incidencias-taller",
        Title = "Seguimiento de Incidencias de Taller y Bloqueo en Despacho",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("IncidentFolio", "Folio Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Conductor", "string", null, true, "left"),
        new BrowserColumnDto("IncidentDateUtc", "Fecha Reporte", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SpnFmiCode", "Código Falla", "string", null, true, "center"),
        new BrowserColumnDto("SystemCategory", "Subsistema", "string", null, true, "center"),
        new BrowserColumnDto("SeverityLevel", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("DashLamp", "Lámpara Tablero", "string", null, true, "center"),
        new BrowserColumnDto("BlockDispatch", "Bloquea Despacho", "boolean", null, true, "center"),
        new BrowserColumnDto("WorkshopName", "Taller Asignado", "string", null, true, "left"),
        new BrowserColumnDto("EstimatedTotalCost", "Costo Estimado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("SeverityLevel", "Severidad", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_IncidenciasTaller_Browser_v1"
        );
    }
}
