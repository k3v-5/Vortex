using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "alertas-criticas-panico-monitor",
        Title = "Monitor de Alertas Críticas, Botón de Pánico y Desvíos de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Tracking", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden", "string", null, true, "center"),
        new BrowserColumnDto("VehicleEconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("IncidentType", "Tipo Alerta", "string", null, true, "center"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("LocationName", "Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("ReportedByUsername", "Reportó", "string", null, true, "left"),
        new BrowserColumnDto("ReportedAtUtc", "Fecha/Hora UTC", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("IsResolved", "Resuelta", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("severity", "Severidad", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("isResolved", "Estatus", "select", DefaultValue: "NO_RESUELTO")
        }
        },
        storedProcedure: "stp_AlertasCriticasPanico_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "incidencias-ruta-historico",
        Title = "Histórico de Eventos en Ruta, Retenes e Incidentes Viales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Tracking", "string", null, true, "center"),
        new BrowserColumnDto("IncidentType", "Tipo Evento", "string", null, true, "center"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Detalle Evento", "string", null, true, "left"),
        new BrowserColumnDto("ReportedByUsername", "Reportado Por", "string", null, true, "left"),
        new BrowserColumnDto("ReportedAtUtc", "Fecha Reporte", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("LocationName", "Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("IsResolved", "Resuelto", "boolean", null, true, "center"),
        new BrowserColumnDto("ResolvedByUsername", "Solucionó", "string", null, true, "left"),
        new BrowserColumnDto("ResolvedAtUtc", "Fecha Solución", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("tipoIncidente", "Tipo Evento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("isResolved", "Resuelto", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_IncidenciasRutaHistorico_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "discrepancias-mermas-destino",
        Title = "Actas de Discrepancia, Faltantes y Daños en Destino",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PodFolio", "Folio POD", "string", null, true, "center"),
        new BrowserColumnDto("DiscrepancyType", "Tipo Discrepancia", "string", null, true, "center"),
        new BrowserColumnDto("ProductSku", "Código / SKU", "string", null, true, "center"),
        new BrowserColumnDto("ProductDescription", "Descripción Producto", "string", null, true, "left"),
        new BrowserColumnDto("ExpectedQuantity", "Cant. Esperada", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("DeliveredQuantity", "Cant. Recibida", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("ShortageQuantity", "Faltante / Daño", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("EstimatedLossAmount", "Importe Pérdida ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsResolved", "Resuelta", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("isResolved", "Estatus Solución", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_DiscrepanciasMermasDestino_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "documentos-adjuntos-pedido-browser",
        Title = "Expediente Digital de Embarque y Documentación Adjunta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID Documento", "number", null, true, "center"),
        new BrowserColumnDto("ShippingOrderId", "ID Pedido", "number", null, true, "center"),
        new BrowserColumnDto("DocumentCategory", "Categoría Documental", "string", null, true, "center"),
        new BrowserColumnDto("OriginalFileName", "Nombre Original", "string", null, true, "left"),
        new BrowserColumnDto("FileSizeBytes", "Tamaño (Bytes)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("DigitalSignatureSha256", "Sello Integridad", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("CreatedBy", "Subido Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Nombre o Categoría", "text"),
        new BrowserFilterDto("idPedido", "ID Pedido", "number")
        }
        },
        storedProcedure: "stp_PedidoArchivosAdjuntosConsulta"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "complementos-carta-porte-externos-browser",
        Title = "Bandeja de Complementos Carta Porte y Mercancías Externas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SatProductServiceCode", "Clave SAT Prod/Serv", "string", null, true, "center"),
        new BrowserColumnDto("ProductName", "Descripción Producto", "string", null, true, "left"),
        new BrowserColumnDto("WeightKg", "Peso (Kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("SatPackagingCode", "Clave Embalaje", "string", null, true, "center"),
        new BrowserColumnDto("CustomsPedimento", "Pedimento Aduanal", "string", null, true, "center"),
        new BrowserColumnDto("ForeignTradeUuid", "UUID Comercio Ext.", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Clave SAT o Producto", "text"),
        new BrowserFilterDto("numOperacion", "Núm Operación", "text")
        }
        },
        storedProcedure: "stp_MuestraProductosClientesExternos_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rutas-maestras-browser",
        Title = "Navegador Maestro de Rutas Carreteras y Corredores Seguros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID Ruta", "number", null, true, "center"),
        new BrowserColumnDto("RouteCode", "Código Ruta", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre de la Ruta", "string", null, true, "left"),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("DistanceKm", "Distancia (Km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("EstimatedTransitHours", "Tiempo Tránsito (Hrs)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("StandardTollCost", "Peaje Estándar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FullTollCost", "Peaje Full", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RouteType", "Tipo de Ruta", "string", null, true, "center"),
        new BrowserColumnDto("SctAuthorizedRouteCode", "Clave SCT", "string", null, true, "center"),
        new BrowserColumnDto("IsSecurityCorridor", "Corredor Seguro", "boolean", null, true, "center"),
        new BrowserColumnDto("HasDangerousMaterialsRestriction", "Restricción Mat-Pel", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código, Nombre, Origen o Destino", "text"),
        new BrowserFilterDto("esCorredorSeguro", "Corredor Seguro", "select", "si-no-todos")
        }
        },
        storedProcedure: "stp_Rutas_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rutas-tiempos-transito-browser",
        Title = "Navegador de Tiempos de Tránsito, Descansos Obligatorios y Velocidades Horas de Servicio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MasterRouteId", "ID Ruta", "number", null, true, "center"),
        new BrowserColumnDto("VehicleConfigurationType", "Configuración Vehicular", "string", null, true, "center"),
        new BrowserColumnDto("CargoType", "Tipo Carga", "string", null, true, "center"),
        new BrowserColumnDto("MinTransitHours", "Mínimo (Hrs)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("MaxTransitHours", "Máximo (Hrs)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("MaxSpeedHighwayKmH", "Velocidad Autopista (Km/h)", "number", "#,##0", true, "center"),
        new BrowserColumnDto("MaxSpeedUrbanKmH", "Velocidad Urbana (Km/h)", "number", "#,##0", true, "center"),
        new BrowserColumnDto("MaxContinuousDrivingHours", "Manejo Continuo (Hrs)", "number", "#,##0.0", true, "center"),
        new BrowserColumnDto("MandatoryRestMinutes", "Descanso Obligatorio (Min)", "number", null, true, "center"),
        new BrowserColumnDto("NightDrivingAllowed", "Conducción Nocturna", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Configuración o Carga", "text"),
        new BrowserFilterDto("idRuta", "ID Ruta Maestra", "text")
        }
        },
        storedProcedure: "stp_RutasTiemposTransito_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-admin-prebitacora-vines",
        Title = "Administración de Pre-Bitácoras de Embarque Nodriza FVL",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("PreManifestFolio", "Folio Pre-Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("CarrierEconomicNumber", "Madrina", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("CustomerName", "Cliente Armadora", "string", null, true, "left"),
        new BrowserColumnDto("DealershipName", "Concesionario Destino", "string", null, true, "left"),
        new BrowserColumnDto("TotalAssignedUnits", "Autos Estibados", "number", "#0", true, "center"),
        new BrowserColumnDto("ScheduledDepartureUtc", "Salida Programada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (km)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("RouteCostMxn", "Costo Ruta (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Operador o Madrina", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_preBitacora_Vines_Listar_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-anticipos-gastos-viaje",
        Title = "Reporte General de Anticipos y Gastos de Viaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID Bitácora", "number", null, true, "center"),
        new BrowserColumnDto("Viaje", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador Titular", "string", null, true, "left"),
        new BrowserColumnDto("Ruta", "Ruta Operativa", "string", null, true, "left"),
        new BrowserColumnDto("Anticipo", "Anticipo Otorgado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Gastos", "Gastos Comprobados", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalSueldo", "Total Liquidación", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus Bitácora", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("idOperador", "ID Operador", "number"),
        new BrowserFilterDto("Viaje", "Folio Viaje", "text"),
        new BrowserFilterDto("Ffecha1", "Fecha Inicio", "date"),
        new BrowserFilterDto("Ffecha2", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_Reporte_AnticiposGastos_Viaje_V3"
        );
    }
}
