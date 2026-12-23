using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart12
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "frm-mapa-ruta-cliente-gmv4-seguimiento",
        Title = "Geolocalización GPS y Monitoreo de Trayectoria de Ruta",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Registro", "number"),
        new("FolioViaje", "Folio Viaje", "string"),
        new("Tracto", "Tractocamión", "string"),
        new("Latitud", "Latitud GPS", "number"),
        new("Longitud", "Longitud GPS", "number"),
        new("VelocidadKmh", "Velocidad (km/h)", "number"),
        new("DireccionAproximada", "Georreferencia / Tramo", "string"),
        new("UltimaSenalGps", "Última Señal GPS", "date"),
        new("EstatusConexion", "Conexión Satelital", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioViaje", "Folio de Viaje", "string"),
        new BrowserFilterDto("Tracto", "Económico Tracto", "string")
        }
        },
        storedProcedure: "stp_MapaRutaCliente_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-documentos-adjuntos",
        Title = "Expediente Digital de Documentos y Evidencias de Viaje",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Expediente", "number"),
        new("Folio", "Folio Expediente", "string"),
        new("TripFolio", "Bitácora", "string"),
        new("ClientName", "Cliente", "string"),
        new("DriverName", "Operador", "string"),
        new("TractorNumber", "Tracto", "string"),
        new("Status", "Estatus", "string"),
        new("UploadedDocumentsCount", "Docs Subidos", "number"),
        new("ValidatedDocumentsCount", "Docs Validados", "number"),
        new("IsReleasedForBilling", "Liberado Facturación", "boolean"),
        new("CreatedAtUtc", "Fecha Registro", "datetime")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("TripFolio", "Bitácora", "string"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_Reporte_Documentos_Adjuntos_Bitacora_v13"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-localidades-tramos-mapa",
        Title = "Tramos y Polígonos de Cobertura Geográfica de Reparto",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Tramo", "number"),
        new("Origen", "Localidad Origen", "string"),
        new("Destino", "Localidad Destino", "string"),
        new("DistanciaKm", "Distancia (Km)", "number"),
        new("TiempoEstimadoHoras", "Tiempo (Horas)", "number"),
        new("CuotaCasetas", "Peajes ($)", "number"),
        new("Activo", "Vigente", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Origen", "Origen", "string"),
        new("Destino", "Destino", "string")
        }
        },
        storedProcedure: "stp_LocalidadesTramosMapa_Brw"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-autorizar-gasto-extraordinario",
        Title = "Bandeja de Autorización de Gastos Extraordinarios en Ruta",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripFolio", "Folio Viaje", "string"),
        new("VehicleEconomicNumber", "Económico", "string"),
        new("DriverName", "Operador", "string"),
        new("ExpenseDate", "Fecha Gasto", "date"),
        new("ExpenseCategory", "Categoría", "badge"),
        new("Amount", "Importe Solicitado", "currency"),
        new("HighwayLocationOrZone", "Tramo Carretero / Zona", "string"),
        new("Justification", "Justificación Operativa", "string"),
        new("Status", "Estatus Dictamen", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Viaje / Económico / Operador", "string"),
        new("ExpenseCategory", "Categoría de Gasto", "string"),
        new("Status", "Estatus Dictamen", "string")
        }
        },
        storedProcedure: "stp_GastosExtraordinarios_Autorizar_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-master-detalle-ruta-2",
        Title = "Consulta Maestra y Detallada de Rutas y Tramos Carreteros",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("SegmentCode", "Código Tramo", "string"),
        new("SegmentName", "Nombre de Tramo", "string"),
        new("OriginLocalityName", "Origen", "string"),
        new("DestinationLocalityName", "Destino", "string"),
        new("DistanceKm", "Distancia (Km)", "number"),
        new("StandardTransitHours", "Tiempo Estándar (Hrs)", "number"),
        new("IsCriticalRoute", "Ruta Crítica", "boolean"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Tramo / Código", "string"),
        new("IsCriticalRoute", "Es Ruta Crítica", "boolean")
        }
        },
        storedProcedure: "stp_Tramos_MasterDetalle_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "display-mapa-last-pos-gv3-r",
        Title = "Monitoreo Cartográfico de Última Posición en Ruta",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("VehicleEconomic", "Económico", "string"),
        new("CurrentRoute", "Ruta en Tránsito", "string"),
        new("SegmentProgress", "Tramo Actual", "string"),
        new("Latitude", "Latitud", "number"),
        new("Longitude", "Longitud", "number"),
        new("SpeedKmH", "Velocidad (km/h)", "number"),
        new("LastReportTime", "Último Reporte", "date"),
        new("IsCriticalCorridor", "Corredor Crítico", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Económico / Ruta", "string"),
        new("IsCriticalCorridor", "Corredor Crítico", "boolean")
        }
        },
        storedProcedure: "stp_MapaLastPosGV3_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-pricing-type-catalog",
        Title = "Catálogo de Modalidades y Tipos de Viaje en Pricing",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("TravelType", "Tipo Viaje", "string"),
        new("CargoType", "Tipo Carga", "string"),
        new("TripModality", "Modalidad", "string"),
        new("PricePerKm", "Precio/KM", "currency"),
        new("TargetProfitMarginPercentage", "Margen %", "number"),
        new("MinimumKmCharge", "KM Mínimo", "number"),
        new("Currency", "Moneda", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Tipo/Modalidad", "string")
        }
        },
        storedProcedure: "stp_e_pricing_TipoCatalogo_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-agrupacion-conceptos-apoyo-convenios-liquidados",
        Title = "Agrupación Analítica de Conceptos de Apoyo en Viajes Liquidados",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ViajeFolio", "Folio de Viaje", "string"),
        new("Operador", "Operador", "string"),
        new("ConceptoAgrupador", "Concepto Agrupador", "string"),
        new("ImporteTotalApoyo", "Total Descuento Apoyo", "currency"),
        new("DescuentoAplicado", "Descuento en Liquidación", "currency"),
        new("SaldoRestante", "Saldo por Cobrar", "currency"),
        new("FechaLiquidacion", "Fecha Liquidación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Viaje / Operador", "string"),
        new("concepto", "Concepto Agrupador", "string")
        }
        },
        storedProcedure: "stp_AgrupacionConceptosApoyoConveniosLiquidados_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "detalle-surtir-requisicion",
        Title = "Despacho y Surtido de Requisiciones en Almacén",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("RequisitionFolio", "Folio Requisición", "string"),
        new("ItemCode", "Código Insumo", "string"),
        new("ItemName", "Insumo / Refacción", "string"),
        new("QuantityRequested", "Cant. Solicitada", "number"),
        new("QuantityDispensed", "Cant. Despachada", "number"),
        new("UnitOfMeasure", "U.M.", "string"),
        new("DispensedStatus", "Estatus Despacho", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Insumo", "string"),
        new("dispensedStatus", "Estatus", "string")
        }
        },
        storedProcedure: "stp_SurtirRequisicion_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-bitacora-logistica-historial-v3",
        Title = "Historial Integral de Seguimiento y Monitoreo en Ruta V3",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioBitacora", "Folio Bitácora", "string"),
        new("UnitEconomicNumber", "Unidad", "string"),
        new("CurrentLocation", "Ubicación Actual", "string"),
        new("OdometerKm", "Odómetro (KM)", "number"),
        new("Status", "Estatus Operativo", "string"),
        new("DelayMinutes", "Demora (Min)", "number"),
        new("EventTimestampUtc", "Fecha Evento", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Ubicación", "string"),
        new("status", "Estatus Operativo", "string")
        }
        },
        storedProcedure: "stp_seguimiento_logisticaHistorico_asp3"
        );
    }
}
