using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cartas-porte-advan",
        Title = "Cartas de Porte por Folio ADVAN",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FolioADVAN", "Folio ADVAN", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Carta Porte", "string", null, true, "center"),
        new BrowserColumnDto("TripReferenceFolio", "Viaje", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true),
        new BrowserColumnDto("TotalGrossWeightKg", "Peso Bruto (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[] { new BrowserFilterDto("FolioADVAN", "Folio ADVAN", "text") }
        },
        storedProcedure: "stp_CartaPorte_FolioADVAN"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-timbrado-carta-porte",
        Title = "Timbrado Fiscal SAT de Carta Porte",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CcpVersion", "Versión", "badge", null, true, "center"),
        new BrowserColumnDto("StampingStatus", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("SatFiscalUuid", "Folio Fiscal SAT", "string", null, true),
        new BrowserColumnDto("StampedAtUtc", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("PacProviderName", "Proveedor PAC", "string", null, true)
        },
        Filters = new[] { new BrowserFilterDto("StampingStatus", "Estatus Timbrado", "select") }
        },
        storedProcedure: "stp_CartasPorte_Complemento_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-timbrado-carta-porte",
        Title = "Reporte de Timbrado Fiscal XML y PDF",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio CP", "string", null, true, "center"),
        new BrowserColumnDto("SatFiscalUuid", "UUID SAT", "string", null, true),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxIvaAmount", "IVA 16%", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxRetainedAmount", "Retención 4%", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[] { new BrowserFilterDto("filtro", "Folio o UUID", "text") }
        },
        storedProcedure: "Stp_TimbradoCartaPorte_1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-timbrado-complemento-carta-porte",
        Title = "Complemento Carta Porte y Código QR",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("SatFiscalUuid", "UUID SAT", "string", null, true),
        new BrowserColumnDto("QrCodeUrl", "Verificación QR", "string", null, true),
        new BrowserColumnDto("ClientTaxId", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[] { new BrowserFilterDto("filtro", "Folio o RFC", "text") }
        },
        storedProcedure: "stp_ACtualizaCodigoQRCCP"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-timbrado-complemento-carta-porte-v2",
        Title = "Auditoría de Clientes e Importes Carta Porte",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true),
        new BrowserColumnDto("ClientTaxId", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Importe Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("StampingStatus", "Estatus", "badge", null, true, "center")
        },
        Filters = new[] { new BrowserFilterDto("ClientTaxId", "RFC Cliente", "text") }
        },
        storedProcedure: "stp_ActualizaDatosClienteImportesFacturaPedido"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-carta-porte-cancela",
        Title = "Cancelación Fiscal SAT de Cartas de Porte",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("SatFiscalUuid", "UUID Cancelado", "string", null, true),
        new BrowserColumnDto("CancellationReasonCode", "Motivo SAT", "badge", null, true, "center"),
        new BrowserColumnDto("SubstitutionSatUuid", "UUID Sustitución", "string", null, true),
        new BrowserColumnDto("RequestedByUserName", "Usuario", "string", null, true),
        new BrowserColumnDto("CancelledAtUtc", "Fecha Cancelación", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[] { new BrowserFilterDto("CancellationReasonCode", "Motivo SAT", "select") }
        },
        storedProcedure: "stp_CartaPorteCancela_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidacion-socios-detalle",
        Title = "Detalle de Viajes y Bitácoras en Liquidaciones",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("SettlementFolio", "Folio Liquidación", "string"),
        new("AssignmentOrderFolio", "Orden Asignación", "string"),
        new("WaybillFolio", "Carta Porte", "string"),
        new("TripDate", "Fecha Viaje", "date"),
        new("EconomicNumber", "Unidad", "string"),
        new("OperatorName", "Operador", "string"),
        new("FreightAmount", "Flete", "currency"),
        new("OperatorSalaryDeduction", "Deducción Operador", "currency"),
        new("PartnerGrossEarnings", "Subtotal Socio", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("AssignmentOrderFolio", "Orden Asignación", "text"),
        new BrowserFilterDto("OperatorName", "Operador", "text")
        }
        },
        storedProcedure: "stp_Get_LiquidacionSocioComercial_Detalle"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidacion-movimiento-patio",
        Title = "Liquidaciones por Movimientos y Maniobras de Patio",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ReceiptFolio", "Folio Recibo", "string"),
        new("LasherWorkerName", "Maniobrista / Amarrador", "string"),
        new("YardLocationName", "Patio", "string"),
        new("OperationType", "Maniobra", "string"),
        new("GrossPayAmount", "Importe Bruto", "currency"),
        new("NetPayAmount", "Neto a Pagar", "currency"),
        new("Status", "Estado", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("OperationType", "Tipo Maniobra", "select")
        }
        },
        storedProcedure: "stp_AmarradoresLiquidacion_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-viajes-facturas-externos",
        Title = "Relación Inversa: Viajes a Facturas de Proveedores",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Viaje", "number"),
        new("FolioViaje", "Folio Viaje", "string"),
        new("Operador", "Operador", "string"),
        new("Tractor", "Tractor", "string"),
        new("Ruta", "Ruta / Itinerario", "string"),
        new("FacturaAsociada", "Factura Asociada", "string"),
        new("MontoFactura", "Monto Factura", "currency"),
        new("Estatus", "Estatus Asociación", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioViaje", "Folio Viaje", "text"),
        new BrowserFilterDto("Operador", "Operador", "text")
        }
        },
        storedProcedure: "stp_ValidaViajesNoSeleccionadosFacturaProveedor"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-recolecciones-pedido-multistop",
        Title = "Rutas de Recolección Multistop por Pedido",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("Secuencia", "No. Parada", "number"),
        new("Instalacion", "Instalación / Bodega", "string"),
        new("Direccion", "Dirección", "string"),
        new("CiudadEstado", "Ciudad / Estado", "string"),
        new("FechaCita", "Cita Programada", "date"),
        new("Contacto", "Contacto", "string"),
        new("Estatus", "Estatus Parada", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("Instalacion", "Instalación", "text")
        }
        },
        storedProcedure: "stp_Get_RecoleccionesPedidoProductos"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "detalle-seguimiento",
        Title = "Detalle Cronológico de Eventos y Escalas de Viaje",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Evento", "number"),
        new("FolioViaje", "Folio Viaje", "string"),
        new("TipoEvento", "Tipo de Evento", "string"),
        new("Ubicacion", "Lugar / Caseta / Patio", "string"),
        new("Odometro", "Odómetro (km)", "number"),
        new("FechaEvento", "Fecha / Hora", "date"),
        new("Temperatura", "Temperatura (°C)", "number"),
        new("NivelThermo", "Combustible Thermo (%)", "number"),
        new("Estatus", "Estatus Evento", "string"),
        new("ReportadoPor", "Reportado Por", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioViaje", "Folio de Viaje", "string"),
        new BrowserFilterDto("TipoEvento", "Tipo de Evento", "string")
        }
        },
        storedProcedure: "stp_DetalleSeguimiento_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "detalle-observaciones-seguimiento",
        Title = "Historial de Observaciones, Anomalías e Incidencias en Ruta",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Observación", "number"),
        new("FolioViaje", "Folio Viaje", "string"),
        new("Categoria", "Categoría Incidencia", "string"),
        new("Severidad", "Severidad", "string"),
        new("Titulo", "Resumen / Título", "string"),
        new("Comentarios", "Detalle de Observación", "string"),
        new("FechaRegistro", "Fecha Registro", "date"),
        new("ReportadoPor", "Reportado Por", "string"),
        new("Resuelto", "Atendido / Resuelto", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioViaje", "Folio Viaje", "string"),
        new BrowserFilterDto("Categoria", "Categoría", "string")
        }
        },
        storedProcedure: "stp_ObservacionesSeguimiento_Select"
        );
    }
}
