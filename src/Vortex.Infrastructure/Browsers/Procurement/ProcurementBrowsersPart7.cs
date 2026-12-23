using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "purchase-order-line-items-grid",
        Title = "Partidas y Desglose de Órdenes de Compra",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("PurchaseOrderFolio", "Folio OC", "string", null, true, "center"),
        new BrowserColumnDto("LineItemNumber", "# Partida", "number", null, true, "center"),
        new BrowserColumnDto("ProductCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción Refacción / Servicio", "string", null, true, "left"),
        new BrowserColumnDto("Quantity", "Cantidad", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitPriceMxn", "P. Unitario ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalMxn", "Total Partida ($)", "number", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Descripción", "text"),
        new BrowserFilterDto("purchaseOrderId", "ID Orden de Compra", "number")
        }
        },
        storedProcedure: "stp_PurchaseOrderLineItems_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "payment-scheduling-batches-grid",
        Title = "Lotes de Programación de Pagos a Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledPaymentDateUtc", "Fecha Programada", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BankAccountNumber", "Cuenta Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("CurrencyCode", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TotalBatchAmountMxn", "Monto Lote ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalItemsCount", "# Facturas", "number", null, true, "center"),
        new BrowserColumnDto("BatchStatus", "Estatus Lote", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cuenta", "text"),
        new BrowserFilterDto("status", "Estatus", "select", "status-lotes-pago")
        }
        },
        storedProcedure: "stp_PaymentSchedulingBatches_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "payment-scheduling-items-grid",
        Title = "Partidas Programadas para Pago a Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SupplierInvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("SupplierName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledAmountMxn", "Monto Programado ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalanceMxn", "Saldo Remanente ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaymentMethodCode", "Método SAT", "string", null, true, "center"),
        new BrowserColumnDto("PaymentStatus", "Estatus Pago", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Factura o Proveedor", "text"),
        new BrowserFilterDto("batchId", "ID Lote", "number")
        }
        },
        storedProcedure: "stp_PaymentSchedulingItems_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "requisiciones-personal",
        Title = "Mesa de Requisiciones de Personal y Autorizaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("JobPositionTitle", "Puesto Solicitado", "string", null, true, "left"),
        new BrowserColumnDto("BaseName", "Terminal / Base", "string", null, true, "left"),
        new BrowserColumnDto("PositionsRequestedCount", "Vacantes", "number", "#,##0", true, "center"),
        new BrowserColumnDto("ContractType", "Tipo Contrato", "string", null, true, "center"),
        new BrowserColumnDto("RequisitionReason", "Motivo", "string", null, true, "center"),
        new BrowserColumnDto("MaxOfferedSalaryMxn", "Salario Ofrecido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RequestedByName", "Solicitante", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Puesto o Solicitante", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_PersonnelRequisitions_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "convenio-productos-grid",
        Title = "Productos y Mercancías Autorizadas bajo Convenio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ProductCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ProductName", "Producto / Mercancía", "string", null, true, "left"),
        new BrowserColumnDto("SatProductCode", "Clave SAT", "string", null, true, "center"),
        new BrowserColumnDto("CargoSector", "Sector Carga", "string", null, true, "center"),
        new BrowserColumnDto("TemperatureControl", "Temperatura", "string", null, true, "center"),
        new BrowserColumnDto("AgreedUnitRateMxn", "Tarifa Pactada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BillingUnit", "Unidad Cobro", "string", null, true, "center"),
        new BrowserColumnDto("RequiresCofeprisPermit", "Requiere COFEPRIS", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Producto", "text"),
        new BrowserFilterDto("cargoSector", "Sector Carga", "text")
        }
        },
        storedProcedure: "stp_CommercialAgreementProducts_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-puntos-reorden-grid",
        Title = "Monitor de Puntos de Reorden y Generador de Requisiciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true, "left"),
        new BrowserColumnDto("ProductCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ProductName", "Producto / Insumo", "string", null, true, "left"),
        new BrowserColumnDto("CurrentStock", "Existencia Física", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("InTransitStock", "En Tránsito", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MinimumStock", "Stock Mínimo", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MaximumStock", "Stock Máximo", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("ReorderPoint", "Punto Reorden", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("RecommendedReplenishmentQty", "Sugerido Compra", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Abasto", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Producto", "text"),
        new BrowserFilterDto("status", "Estatus Abasto", "text")
        }
        },
        storedProcedure: "Stp_ReporteDePuntoDeReorden_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "productos-codigos-barras-grid",
        Title = "Navegador de Códigos de Barras y Etiquetas por Producto",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código Interno", "string", null, true, "center"),
        new BrowserColumnDto("BarCode", "Código de Barras", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción del Producto", "string", null, true, "left"),
        new BrowserColumnDto("Family", "Familia de Producto", "string", null, true, "left"),
        new BrowserColumnDto("MeasurementUnit", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Descripción", "text"),
        new BrowserFilterDto("family", "Familia", "text")
        }
        },
        storedProcedure: "stp_ProductoCodigoBarras_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bandeja-correo-grid",
        Title = "Bandeja de Salida y Registro de Notificaciones por Correo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MessageTrackingId", "ID Seguimiento", "string", null, true, "center"),
        new BrowserColumnDto("Subject", "Asunto", "string", null, true, "left"),
        new BrowserColumnDto("SenderEmail", "Remitente", "string", null, true, "left"),
        new BrowserColumnDto("RecipientsTo", "Destinatarios", "string", null, true, "left"),
        new BrowserColumnDto("Priority", "Prioridad", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AttemptCount", "Reintentos", "number", "0", true, "center"),
        new BrowserColumnDto("SentAtUtc", "Fecha Envío", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("HasAttachments", "Adjuntos", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Asunto o Destinatario", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "usp_Analytics_NotificationOutbox_List"
        );
    }
}
