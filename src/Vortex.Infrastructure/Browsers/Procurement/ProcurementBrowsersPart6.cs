using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-requisicion-personal",
        Title = "Requisiciones de Insumos y Repuestos de Personal Operativo",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("RequisitionFolio", "Folio Requisición", "string"),
        new("RequestedByWorkerName", "Solicitante", "string"),
        new("Department", "Departamento", "string"),
        new("Priority", "Prioridad", "string"),
        new("Status", "Estatus", "string"),
        new("TotalEstimatedCost", "Costo Estimado", "currency"),
        new("RequiredDate", "Fecha Requerida", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Solicitante", "string"),
        new("status", "Estatus Requisición", "string"),
        new("priority", "Prioridad", "string")
        }
        },
        storedProcedure: "stp_RequisicionPersonal_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-entradas-almacen-sin-ordenes-compra",
        Title = "Entradas Directas a Almacén sin Orden de Compra",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ReceiptFolio", "Folio Entrada", "string"),
        new("ReceiptDate", "Fecha Entrada", "date"),
        new("SupplierName", "Proveedor", "string"),
        new("WarehouseName", "Almacén", "string"),
        new("ReferenceDocumentNumber", "Doc. Referencia", "string"),
        new("TotalAmount", "Importe Total", "currency"),
        new("ReceivedByWorkerName", "Recibido Por", "string"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Proveedor", "string"),
        new("status", "Estatus Entrada", "string")
        }
        },
        storedProcedure: "stp_EntradasAlmacenSinOC_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-nota-credito-completo-proveedores",
        Title = "Notas de Crédito y Bonificaciones de Proveedores",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CreditNoteUuid", "UUID Nota Crédito", "string"),
        new("SupplierRfc", "RFC", "string"),
        new("SupplierName", "Razón Social", "string"),
        new("RelatedInvoiceUuid", "UUID Factura Relacionada", "string"),
        new("TotalCreditAmount", "Importe Crédito", "currency"),
        new("ReasonCode", "Motivo Descuento", "string"),
        new("ApplicationStatus", "Estatus Aplicación", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Nota / Proveedor", "string"),
        new("applicationStatus", "Estatus", "string")
        }
        },
        storedProcedure: "stp_NotasCreditoProveedores_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "envia-correo-compra",
        Title = "Bitácora de Envío de Correos y Notificaciones de Compras",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("OrderFolio", "Folio Compra / Req.", "string"),
        new("RecipientEmail", "Correo Destinatario", "string"),
        new("Subject", "Asunto Notificación", "string"),
        new("SentAt", "Fecha Envío", "date"),
        new("DeliveryStatus", "Estatus Envío", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Destinatario", "string"),
        new("deliveryStatus", "Estatus Entrega", "string")
        }
        },
        storedProcedure: "stp_EnviaCorreoCompra_Browser_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-condicion-de-entrada",
        Title = "Inspección Físico-Mecánica y Condición de Entrada (Gate In)",
        Columns = new List<BrowserColumnDto>
        {
        new("Folio", "Folio Gate In", "string"),
        new("YardName", "Patio", "string"),
        new("AccessTimestampUtc", "Fecha y Hora Entrada", "string"),
        new("TractorUnitNumber", "Tracto", "string"),
        new("TrailerNumber", "Remolque", "string"),
        new("DriverName", "Conductor", "string"),
        new("CarrierName", "Línea Transportista", "string"),
        new("InspectionStatus", "Resultado Inspección", "string"),
        new("AssignedSpotName", "Cajón Asignado", "string"),
        new("SecurityGuardUsername", "Guardia Caseta", "string")
        }
        },
        storedProcedure: "stp_CondicionDeEntrada_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "proveedores-comerciales-grid",
        Title = "Directorio y Homologación de Proveedores Comerciales B2B",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("AccountCode", "Código Proveedor", "string"),
        new("BusinessName", "Razón Social", "string"),
        new("RfcTaxId", "RFC", "string"),
        new("StandardPaymentTermDays", "Días de Pago", "number"),
        new("RequiresFiscal32DCompliance", "Cumplimiento 32-D", "string"),
        new("HomologationStatus", "Estatus Homologación", "string"),
        new("ContactEmail", "Correo Contacto", "string"),
        new("IsActive", "Activo", "string")
        }
        },
        storedProcedure: "stp_ProveedoresComerciales_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pedidos-despachados-sin-orden-compra-grid",
        Title = "Auditoría de Pedidos Despachados sin Orden de Compra (PO)",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FreightOrderFolio", "Folio Pedido", "string"),
        new("CommercialAccountName", "Cliente", "string"),
        new("DispatchTractorUnitNumber", "Unidad Tracto", "string"),
        new("OperatorFullName", "Operador", "string"),
        new("FreightTotalAmount", "Monto Flete ($)", "number"),
        new("Currency", "Moneda", "string"),
        new("DispatchTimestampUtc", "Fecha Despacho", "datetime"),
        new("RiskLevel", "Nivel Riesgo", "string"),
        new("IsRegularized", "Regularizado", "boolean")
        }
        },
        storedProcedure: "stp_ReportePedidosDespachadosSinOrdenCompra_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "bodegas-ubicaciones-almacen-grid",
        Title = "Catálogo de Bodegas, Racks y Gavetas de Almacén",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Bodega", "number"),
        new("WarehouseCode", "Código Bodega", "string"),
        new("WarehouseName", "Nombre Bodega", "string"),
        new("Aisle", "Pasillo", "string"),
        new("Rack", "Estante / Rack", "string"),
        new("Shelf", "Nivel", "string"),
        new("Bin", "Gaveta / Posición", "string"),
        new("CapacityVolumeM3", "Capacidad (m³)", "number"),
        new("IsActive", "Activa", "boolean")
        }
        },
        storedProcedure: "stp_BodegasUbicacionesAlmacen_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pronosticos-pagos-grid",
        Title = "Calendario de Compromisos de Pago a Proveedores (Cuentas por Pagar)",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Pronóstico", "number"),
        new("ForecastFolio", "Folio Programación", "string"),
        new("PartnerName", "Proveedor", "string"),
        new("InvoiceNumber", "Factura Proveedor", "string"),
        new("DueDateUtc", "Fecha Límite Pago", "date"),
        new("ForecastedPaymentDateUtc", "Fecha Programada", "date"),
        new("ExpectedAmount", "Monto a Pagar ($)", "currency"),
        new("ActualReceivedAmount", "Pagado Real ($)", "currency"),
        new("Status", "Estatus Pago", "string")
        }
        },
        storedProcedure: "stp_PronosticosPagos_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "equipos-computo-grid",
        Title = "Inventario de Equipos de Cómputo, Laptops y Servidores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("Hostname", "Hostname / Nombre Red", "string", null, true, "left"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("Processor", "Procesador", "string", null, true, "center"),
        new BrowserColumnDto("RamGb", "RAM (GB)", "number", null, true, "right"),
        new BrowserColumnDto("CommercialValue", "Valor Comercial", "currency", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("OperatingSystem", "Sistema Operativo", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Serie, Hostname o Modelo", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_EquipoComputo_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "purchase-order-authorizations-grid",
        Title = "Bandeja de Autorización de Órdenes de Compra",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("PurchaseOrderFolio", "Folio OC", "string", null, true, "center"),
        new BrowserColumnDto("SupplierName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmountMxn", "Monto Total ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AuthorizationStatus", "Estatus Autorización", "string", null, true, "center"),
        new BrowserColumnDto("RequiresTieredAuthorization", "Escalonada", "boolean", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "left"),
        new BrowserColumnDto("OperationalBaseCode", "Base Operativa", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Proveedor", "text"),
        new BrowserFilterDto("status", "Estatus", "select", "status-autorizacion-oc")
        }
        },
        storedProcedure: "stp_PurchaseOrderAuthorizations_Browse_v1"
        );
    }
}
