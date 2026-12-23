using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart13
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "revision-comprobantes-viaticos-contabilidad",
        Title = "Auditoría Fiscal Contable y Deducibilidad SAT",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("SupplierRfc", "RFC Emisor", "string"),
        new("SupplierName", "Proveedor", "string"),
        new("SubtotalAmount", "Subtotal ($)", "currency"),
        new("VatAmount", "IVA ($)", "currency"),
        new("NetTotalAmount", "Total Fiscal ($)", "currency"),
        new("Status", "Estatus Fiscal", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar UUID / RFC", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_RevisionComprobantesContabilidad_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-pedidos-importes-pendientes-facturar",
        Title = "Pedidos e Importes Pendientes por Facturar",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("OrderFolio", "Pedido", "string"),
        new("TripFolio", "Viaje", "string"),
        new("ClientBusinessName", "Cliente", "string"),
        new("Subtotal", "Subtotal", "number"),
        new("VatRetention", "Retención 4%", "number"),
        new("TotalAmount", "Total", "number"),
        new("OrderStatus", "Estatus Pedido", "string")
        }
        },
        storedProcedure: "stp_PedidosImportesPendientesFacturar_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-pedidos-pendientes-facturar-b1",
        Title = "Pedidos Pendientes de Facturación Consolidada B1",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("OrderFolio", "Pedido", "string"),
        new("ClientRfc", "RFC Cliente", "string"),
        new("RouteName", "Ruta", "string"),
        new("TotalFreight", "Flete", "number"),
        new("DeliveryProofPod", "Evidencia POD", "string")
        }
        },
        storedProcedure: "stp_PedidosPendientesFacturarB1_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-anadir-quitar-pedido-to-factura",
        Title = "Gestión y Enlace de Pedidos a Factura CFDI",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Enlace", "number"),
        new("InvoiceFolio", "Factura", "string"),
        new("OrderFolio", "Pedido", "string"),
        new("TripFolio", "Viaje", "string"),
        new("BilledOrderAmount", "Importe Asignado", "number"),
        new("LinkedAtUtc", "Fecha Enlace", "date")
        }
        },
        storedProcedure: "stp_AnadirQuitarPedidoToFactura_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-facturacion-pendientes-r2",
        Title = "Prefacturas y Comprobantes Pendientes de Timbrado R2",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Series", "Serie", "string"),
        new("Folio", "Folio", "string"),
        new("ClientBusinessName", "Cliente", "string"),
        new("SubtotalAmount", "Subtotal", "number"),
        new("TotalAmount", "Total", "number"),
        new("Status", "Estatus", "string"),
        new("CreatedAtUtc", "Fecha Captura", "date")
        }
        },
        storedProcedure: "stp_FacturacionPendientes_R2_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liberar-factura-con-fecha-inicio",
        Title = "Liberación de Facturas Retenidas con Fecha de Inicio",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("ClientBusinessName", "Cliente", "string"),
        new("RetentionReason", "Motivo Retención", "string"),
        new("RetainedUntilUtc", "Retenida Hasta", "date"),
        new("TotalAmount", "Importe", "number")
        }
        },
        storedProcedure: "stp_LiberarFacturaConFechaInicio_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-factura-master",
        Title = "Reporte Maestro de Facturación CFDI 4.0",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Series", "Serie", "string"),
        new("Folio", "Folio", "string"),
        new("FiscalUuid", "UUID Fiscal", "string"),
        new("ClientBusinessName", "Cliente", "string"),
        new("PaymentMethod", "Método Pago", "string"),
        new("TotalAmount", "Total", "number"),
        new("Status", "Estatus", "string"),
        new("StampedAtUtc", "Fecha Timbrado", "date")
        }
        },
        storedProcedure: "stp_ReportefacturaMaster_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-factura-master-v2",
        Title = "Reporte Maestro de Facturación con Detalle Impositivo V2",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("SubtotalAmount", "Subtotal", "number"),
        new("VatAmount", "IVA Trasladado", "number"),
        new("RetentionVatAmount", "IVA Retenido 4%", "number"),
        new("RetentionIsrAmount", "ISR Retenido", "number"),
        new("TotalAmount", "Total", "number")
        }
        },
        storedProcedure: "stp_ReportefacturaMaster_v2_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-factura-master-completo",
        Title = "Auditoría Completa de Facturas CFDI 4.0 y Bóveda",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("FiscalUuid", "UUID Fiscal SAT", "string"),
        new("PacAuthorizationNumber", "No. Autorización PAC", "string"),
        new("DigitalStampSat", "Sello Digital SAT", "string"),
        new("TotalAmount", "Total", "number"),
        new("PendingBalance", "Saldo Insoluto", "number")
        }
        },
        storedProcedure: "stp_ReporteFacturaMasterCompleto_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-facturacion-saldo",
        Title = "Reporte de Saldos Pendientes de Facturación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("ClientBusinessName", "Cliente", "string"),
        new("TotalAmount", "Monto Facturado", "number"),
        new("PendingBalance", "Saldo Vencido", "number"),
        new("CreditDays", "Días Crédito", "number")
        }
        },
        storedProcedure: "stp_ReporteFacturacionSaldo_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-facturacion-saldo-v2",
        Title = "Reporte de Antigüedad de Saldos e Incumplimiento V2",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("ClientBusinessName", "Cliente", "string"),
        new("PendingBalance", "Saldo Insoluto", "number"),
        new("AgingBucket", "Rango Antigüedad", "string"),
        new("IsCreditExceeded", "Crédito Excedido", "string")
        }
        },
        storedProcedure: "stp_ReporteFacturacionSaldo_v2_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-subir-facturas-ingreso",
        Title = "Bóveda Fiscal - Recepción y Validación de Facturas de Ingreso",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("IssuerRfc", "RFC Emisor", "string"),
        new("ReceiverRfc", "RFC Receptor", "string"),
        new("TotalAmount", "Total", "number"),
        new("FileName", "Archivo XML", "string"),
        new("IsValidXmlStructure", "Estructura Válida", "string")
        }
        },
        storedProcedure: "stp_SubirFacturasIngreso_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-subir-facturas-ingreso-v2",
        Title = "Bóveda Fiscal - Procesamiento Avanzado de CFDI de Ingreso V2",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("FileName", "Archivo", "string"),
        new("TotalAmount", "Total", "number"),
        new("HashSha256", "Hash Integridad", "string"),
        new("CreatedAtUtc", "Fecha Subida", "date")
        }
        },
        storedProcedure: "stp_SubirFacturasIngreso_v2_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-subir-facturas-egreso",
        Title = "Bóveda Fiscal - Notas de Crédito y Facturas de Egreso",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("IssuerRfc", "RFC Proveedor", "string"),
        new("TotalAmount", "Importe Nota Crédito", "number"),
        new("FileName", "Documento", "string"),
        new("IssueDateUtc", "Fecha Emisión", "date")
        }
        },
        storedProcedure: "stp_SubirFacturasEgreso_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-agrupacion-conceptos-facturacion",
        Title = "Catálogo de Agrupaciones de Conceptos de Facturación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("GroupCode", "Código", "string"),
        new("Name", "Nombre de Agrupador", "string"),
        new("DefaultSatProductCode", "Clave SAT Prod", "string"),
        new("DefaultSatUnitCode", "Clave SAT Unidad", "string"),
        new("AppliesVatRetention4Pct", "Retención IVA 4%", "string"),
        new("IsActive", "Activo", "string")
        }
        },
        storedProcedure: "stp_AgrupacionConceptosFacturacion_List"
        );
    }
}
