using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "salida-almacen",
        Title = "Salidas de Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Codigo", "Código Producto", "string", null, true, "left"),
        new BrowserColumnDto("Articulo", "Artículo", "string", null, true, "left"),
        new BrowserColumnDto("Almacen", "Almacén", "string", null, true, "left"),
        new BrowserColumnDto("Destino", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("Cantidad", "Cantidad", "number", "0.00", true, "right"),
        new BrowserColumnDto("Fecha", "Fecha Movimiento", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Articulo", "Artículo", "text"),
        new BrowserFilterDto("Codigo", "Código", "text"),
        new BrowserFilterDto("Destino", "Destino", "text"),
        new BrowserFilterDto("Almacen", "Almacén", "select", "almacenes"),
        new BrowserFilterDto("FechaInc", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_Productos_SalidaAlmacen1_v5"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-ordenes-compra",
        Title = "Monitoreo y Autorización de Órdenes de Compra",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Orden", "No. Orden", "number", null, true, "center"),
        new BrowserColumnDto("Proveedor", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("Solicita", "Solicitante", "string", null, true, "left"),
        new BrowserColumnDto("Codigo", "Código Producto", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus Partida", "string", null, true, "center"),
        new BrowserColumnDto("Factura", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("Importe", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Total", "Total Neto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Partidas", "Total Partidas", "number", null, true, "center"),
        new BrowserColumnDto("Fecha", "Fecha Orden", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Orden", "No. Orden", "text"),
        new BrowserFilterDto("Proveedor", "Proveedor", "text"),
        new BrowserFilterDto("Solicita", "Solicitante", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select", DefaultValue: ""),
        new BrowserFilterDto("Fechaini", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date"),
        new BrowserFilterDto("User", "Usuario", "hidden", DefaultValue: "")
        }
        },
        storedProcedure: "stp_Productos_OrdenCompra_Monitoreo_Partidas_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-contrarecibos-proveedor",
        Title = "Control y Emisión de Contra-Recibos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Contra-Recibo", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ReceptionDateUtc", "Fecha Recepción", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ScheduledPaymentDateUtc", "Fecha Tentativa Pago", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalInvoicesCount", "Facturas", "number", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingAmount", "Saldo Pendiente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ReceivedBy", "Receptor Almacén/CxP", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("VendorLegalName", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_ContraReciboFact_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cuentas-portal-proveedores",
        Title = "Cuentas de Acceso al Portal de Proveedores Externos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("UserName", "Usuario", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Razón Social Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ContactName", "Contacto", "string", null, true, "left"),
        new BrowserColumnDto("ContactEmail", "Correo Contacto", "string", null, true, "left"),
        new BrowserColumnDto("ContactPhone", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center"),
        new BrowserColumnDto("CanScheduleDocks", "Agenda Citas", "boolean", null, true, "center"),
        new BrowserColumnDto("CanSubmitInvoices", "Carga Facturas", "boolean", null, true, "center"),
        new BrowserColumnDto("LastLoginAtUtc", "Último Acceso", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("IsActive", "Estatus Cuenta", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CuentasPortalProveedores_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-riesgo-proveedores-fiscal",
        Title = "Matriz de Auditoría y Riesgo Fiscal por Proveedor",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TaxId", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("BusinessName", "Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("RiskScore", "Nivel Riesgo", "string", null, true, "center"),
        new BrowserColumnDto("IsBlockedForOperations", "Bloqueado", "boolean", null, true, "center"),
        new BrowserColumnDto("TotalSatCancelledInvoicesActiveInErp", "CFDI Canc. SAT", "number", null, true, "center"),
        new BrowserColumnDto("FiscalExposureAmount", "Exposición Fiscal ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("BlacklistStatus", "Estatus 69-B", "string", null, true, "center"),
        new BrowserColumnDto("AuditDateUtc", "Fecha Auditoría", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "RFC o Razón Social", "text"),
        new BrowserFilterDto("RiskScore", "Nivel Riesgo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("IsBlockedForOperations", "Bloqueado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Fiscal_AuditoriaProveedores_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-entradas-almacen",
        Title = "Catálogo de Entradas y Recepciones de Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReceiptFolio", "Folio Entrada", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true, "left"),
        new BrowserColumnDto("SupplierName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("SupplierInvoiceOrRemision", "Factura / Remisión", "string", null, true, "center"),
        new BrowserColumnDto("ReceiptDateUtc", "Fecha Recepción", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ReceivedByEmployeeName", "Recibido Por", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Proveedor o Factura", "text"),
        new BrowserFilterDto("status", "Estatus Entrada", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_EntradaAlmacen_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "existencias-stock-almacenes",
        Title = "Reporte de Existencias Físicas y Valuación de Stock en Almacenes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WarehouseCode", "Almacén", "string", null, true, "center"),
        new BrowserColumnDto("ProductCode", "Código SKU", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("ProductCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("UnitOfMeasure", "U.M.", "string", null, true, "center"),
        new BrowserColumnDto("CurrentPhysicalStock", "Stock Físico", "number", null, true, "right"),
        new BrowserColumnDto("ReservedStock", "Apartado", "number", null, true, "right"),
        new BrowserColumnDto("AvailableStock", "Disponible", "number", null, true, "right"),
        new BrowserColumnDto("ReorderPoint", "Punto Reorden", "number", null, true, "right"),
        new BrowserColumnDto("Shelf", "Anaquel / Ubicación", "string", null, true, "center"),
        new BrowserColumnDto("AverageUnitCost", "Costo Promedio", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalInventoryValue", "Valor Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por SKU, Descripción o Categoría", "text"),
        new BrowserFilterDto("warehouseId", "ID Almacén", "number")
        }
        },
        storedProcedure: "stp_ExistenciaAlmacen_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "kardex-movimientos-inventario",
        Title = "Auditoría de Movimientos de Kardex Perpetuo NIF C-4",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MovementDateUtc", "Fecha Movimiento", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("MovementFolio", "Folio Referencia", "string", null, true, "center"),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("ProductCode", "Código SKU", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("QuantityChange", "Variación Cantidad", "number", null, true, "right"),
        new BrowserColumnDto("BalanceQuantity", "Saldo Existencia", "number", null, true, "right"),
        new BrowserColumnDto("UnitCost", "Costo Unitario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalTransactionValue", "Valor Transacción", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceTotalValue", "Saldo Valorizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CreatedByUser", "Usuario", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por SKU o Folio", "text"),
        new BrowserFilterDto("movementType", "Tipo Movimiento", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_KardexProducto_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditorias-inventario-ciclico",
        Title = "Auditorías Físicas de Inventario y Conteos Cíclicos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AuditFolio", "Folio Auditoría", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true, "left"),
        new BrowserColumnDto("AuditType", "Tipo Auditoría", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledDateUtc", "Fecha Programada", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ExecutedDateUtc", "Fecha Ejecución", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("AuditorEmployeeName", "Auditor", "string", null, true, "left"),
        new BrowserColumnDto("TotalItemsAudited", "Partidas Auditadas", "number", null, true, "center"),
        new BrowserColumnDto("DiscrepantItemsCount", "Con Discrepancia", "number", null, true, "center"),
        new BrowserColumnDto("TotalNetCostAdjustment", "Ajuste Neto ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Auditor", "text"),
        new BrowserFilterDto("status", "Estatus Auditoría", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AlmacenesCiclicos_Grid_v1"
        );
    }
}
