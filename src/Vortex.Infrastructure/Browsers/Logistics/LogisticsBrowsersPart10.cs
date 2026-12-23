using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-documentos-despacho",
        Title = "Auditoría y Cumplimiento Documental Previo al Despacho",
        Columns = new[]
        {
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("DocumentName", "Documento", "string", null, true, "left"),
        new BrowserColumnDto("DocumentFolio", "Folio Documento", "string", null, true, "center"),
        new BrowserColumnDto("IsRequiredForDispatch", "Mandatorio", "boolean", null, true, "center"),
        new BrowserColumnDto("IsSubmitted", "Cargado", "boolean", null, true, "center"),
        new BrowserColumnDto("IsValidated", "Validado", "boolean", null, true, "center"),
        new BrowserColumnDto("ValidatedBy", "Validador", "string", null, true, "left"),
        new BrowserColumnDto("ValidationDate", "Fecha Validación", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TripFolio", "Folio de Viaje", "text"),
        new BrowserFilterDto("DocumentName", "Nombre Documento", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_BrwDocumentosDespacho_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-nomina-integra-liquidaciones",
        Title = "Conceptos de Nómina Integrados a Liquidaciones de Viaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje / Liq", "string", null, true, "center"),
        new BrowserColumnDto("OperatorCode", "Operador", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Nombre Operador", "string", null, true, "left"),
        new BrowserColumnDto("ConceptName", "Concepto Integrado", "string", null, true, "left"),
        new BrowserColumnDto("Amount", "Importe Liquidación", "number", null, true, "right"),
        new BrowserColumnDto("SettlementDate", "Fecha Liquidación", "date", null, true, "center"),
        new BrowserColumnDto("IntegrationStatus", "Estatus Integración", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TripFolio", "Folio Viaje", "text"),
        new BrowserFilterDto("OperatorCode", "Código Operador", "text")
        }
        },
        storedProcedure: "stp_ReporteNominaIntegraLiquidaciones_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historial-posiciones",
        Title = "Trazabilidad Satelital Histórica y Puntos de Rastreo GPS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FixTimestampUtc", "Fecha y Hora", "date", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", null, true, "right"),
        new BrowserColumnDto("Longitude", "Longitud", "number", null, true, "right"),
        new BrowserColumnDto("SpeedKmH", "Velocidad (Km/h)", "number", null, true, "right"),
        new BrowserColumnDto("HeadingDegrees", "Rumbo (°)", "number", null, true, "center"),
        new BrowserColumnDto("IsIgnitionOn", "Ignición", "boolean", null, true, "center"),
        new BrowserColumnDto("LocationDescription", "Referencia Geográfica", "string", null, true, "left"),
        new BrowserColumnDto("ProviderName", "Proveedor GPS", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad o Ubicación", "text"),
        new BrowserFilterDto("provider", "Proveedor GPS", "text")
        }
        },
        storedProcedure: "stp_HistorialPosiciones_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-traspasos-entre-almacen",
        Title = "Monitoreo de Traspasos Inter-Almacenes y Embarques en Tránsito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TransferFolio", "Folio Traspaso", "string", null, true, "center"),
        new BrowserColumnDto("OriginWarehouseName", "Almacén Origen", "string", null, true),
        new BrowserColumnDto("DestinationWarehouseName", "Almacén Destino", "string", null, true),
        new BrowserColumnDto("CarrierName", "Transportista / Operador", "string", null, true),
        new BrowserColumnDto("SecuritySealNumber", "Sello de Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("TotalItemsCount", "Total Piezas", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalEstimatedCost", "Valor Estimado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TransferStatus", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("ShippedAtUtc", "Fecha Envío", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Origen o Destino", "text"),
        new BrowserFilterDto("TransferStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Productos_Traspasos_AlmacenOrigen_v4"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-traspaso-almacen-urea",
        Title = "Control de Despachos y Traspasos de Urea Líquida / AdBlue (SCR)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DispersionFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("OriginWarehouseName", "Tanque / Origen", "string", null, true),
        new BrowserColumnDto("DestinationWarehouseName", "Dispensario / Destino", "string", null, true),
        new BrowserColumnDto("TargetVehicleEconomicNumber", "Unidad / Cisterna", "string", null, true, "center"),
        new BrowserColumnDto("LitersDispatched", "Litros Despachados", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("LiquidDensityGramsCm3", "Densidad (g/cm³)", "number", "0.0000", true, "right"),
        new BrowserColumnDto("UnitPricePerLiter", "Precio / Litro", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCostAmount", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Despacho", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Tanque o Unidad", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_TraspasoAlmacenUrea_TraspasoAlmacenLitros"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-default-patios",
        Title = "Directorio de Patios y Terminales Logísticas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TerminalCode", "Código Terminal", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre del Patio", "string", null, true),
        new BrowserColumnDto("City", "Ciudad", "string", null, true),
        new BrowserColumnDto("State", "Estado", "string", null, true),
        new BrowserColumnDto("TotalTractorCapacity", "Cap. Tractos", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalTrailerCapacity", "Cap. Cajas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalReeferSlots", "Bahías Reefer", "number", "#,##0", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Ciudad", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_PatiosList_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-patios",
        Title = "Reporte de Ocupación y Tiempos de Estancia en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("StayFolio", "Folio Estancia", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("VehicleType", "Tipo Unidad", "badge", null, true, "center"),
        new BrowserColumnDto("AssignedSlotNumber", "Cajón / Bahía", "string", null, true, "center"),
        new BrowserColumnDto("EntryTimeUtc", "Fecha Entrada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ExitTimeUtc", "Fecha Salida", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("DwellHours", "Horas en Patio", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("CarrierName", "Línea Transportista", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o Folio", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ReportePatios_Select_V1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-salidas-patio",
        Title = "Registro y Control de Salidas de Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("StayFolio", "Folio Estancia", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad / Caja", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador de Salida", "string", null, true),
        new BrowserColumnDto("ExitTimeUtc", "Fecha/Hora Salida", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("SecuritySealNumberOut", "Sello Fiscal Salida", "string", null, true, "center"),
        new BrowserColumnDto("FuelLevelPercentageOut", "Diesel Salida %", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("OdometerReadingOut", "Odómetro Salida", "number", "#,##0", true, "right"),
        new BrowserColumnDto("Remarks", "Observaciones", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico u Operador", "text")
        }
        },
        storedProcedure: "stp_SalidaPatio_Insert_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-movimientos-patios",
        Title = "Reporte Histórico de Reubicaciones y Movimientos Internos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("MoveFolio", "Folio Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("VehicleEconomicNumber", "Unidad / Remolque", "string", null, true, "center"),
        new BrowserColumnDto("SourceSlotNumber", "Cajón Origen", "string", null, true, "center"),
        new BrowserColumnDto("TargetSlotNumber", "Cajón Destino", "string", null, true, "center"),
        new BrowserColumnDto("YardDriverEmployeeName", "Operador Patio", "string", null, true),
        new BrowserColumnDto("MoveReason", "Motivo", "string", null, true),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("MoveStatus", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("RequestedTimeUtc", "Solicitud", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("CompletedTimeUtc", "Completado", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Unidad", "text"),
        new BrowserFilterDto("MoveStatus", "Estatus", "select"),
        new BrowserFilterDto("Priority", "Prioridad", "select")
        }
        },
        storedProcedure: "stp_ConsultaReporteMovimientosPatios"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cartas-porte",
        Title = "Cartas de Porte Emitidas y Gestión de Tráfico",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("Series", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("DocumentType", "Tipo", "badge", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true),
        new BrowserColumnDto("VehiclePlates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("StampingStatus", "Estado Timbrado", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cliente", "text"),
        new BrowserFilterDto("StampingStatus", "Estado", "select")
        }
        },
        storedProcedure: "stp_CartaPorteDocXId"
        );
    }
}
