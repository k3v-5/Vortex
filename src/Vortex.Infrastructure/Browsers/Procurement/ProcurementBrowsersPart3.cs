using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-compra-monitor",
        Title = "Monitor Integral de Órdenes de Compra y Seguimiento de Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio OC", "string", null, true, "center"),
        new BrowserColumnDto("OrderDateUtc", "Fecha Orden", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("VendorRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("DestinationType", "Destino", "string", null, true, "center"),
        new BrowserColumnDto("TargetUnitNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Subtotal", "Subtotal", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxAmount", "IVA", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FirstApprovedByUser", "1er Autorizador", "string", null, true, "left"),
        new BrowserColumnDto("SecondApprovedByUser", "2do Autorizador", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Proveedor o RFC", "text"),
        new BrowserFilterDto("status", "Estatus", "text"),
        new BrowserFilterDto("vendorId", "ID Proveedor", "number")
        }
        },
        storedProcedure: "stp_OrdenDeCompra_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "requisiciones-compra-kanban",
        Title = "Tablero Kanban de Requisiciones de Materiales e Insumos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Requisición", "string", null, true, "center"),
        new BrowserColumnDto("RequestDateUtc", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("RequiredDateUtc", "Fecha Requerida", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("RequestedByEmployeeName", "Solicitante", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("DestinationType", "Destino", "string", null, true, "center"),
        new BrowserColumnDto("TargetUnitNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("CostCenterCode", "Centro Costos", "string", null, true, "center"),
        new BrowserColumnDto("EstimatedTotal", "Monto Estimado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Solicitante o Depto", "text"),
        new BrowserFilterDto("status", "Estatus", "text"),
        new BrowserFilterDto("department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_Requisiciones_Select_6_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-compra-por-autorizar",
        Title = "Bandeja de Autorización Multinivel de Órdenes de Compra",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio OC", "string", null, true, "center"),
        new BrowserColumnDto("OrderDateUtc", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RequiresDualApproval", "Doble Firma Requerida", "boolean", null, true, "center"),
        new BrowserColumnDto("FirstApprovedByUser", "1ra Firma Registrada", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Proveedor", "text"),
        new BrowserFilterDto("requiresDual", "Requiere Doble Firma", "boolean")
        }
        },
        storedProcedure: "stp_OrdendeCompraAutoriza_SelectInfo"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "surtido-requisiciones-almacen",
        Title = "Monitor de Surtido y Recepción de Requisiciones en Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID Partida", "number", null, true, "center"),
        new BrowserColumnDto("PurchaseRequisitionId", "ID Requisición", "number", null, true, "center"),
        new BrowserColumnDto("ItemCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("QuantityRequested", "Cantidad Solicitada", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("QuantityFilled", "Cantidad Surtida", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitOfMeasure", "U.M.", "string", null, true, "center"),
        new BrowserColumnDto("Notes", "Notas", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("requisitionId", "ID Requisición", "number"),
        new BrowserFilterDto("itemCode", "Código Artículo", "text")
        }
        },
        storedProcedure: "stp_Requisicion_aOrdenProductos_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-anticipo-proveedor",
        Title = "Autorización de Anticipos a Proveedores Permisionarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("id", "ID Anticipo", "number", null, true, "center"),
        new BrowserColumnDto("Proveedor", "Transportista / Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("Banco", "Banco Receptor", "string", null, true, "center"),
        new BrowserColumnDto("CuentaBanco", "Cuenta / CLABE", "string", null, true, "center"),
        new BrowserColumnDto("Importe", "Importe Anticipo", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Fecha", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Observaciones", "Observaciones", "string", null, false, "left"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("id", "ID Anticipo", "number"),
        new BrowserFilterDto("Proveedor", "Nombre Proveedor", "text"),
        new BrowserFilterDto("Fstatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_SolicitudAnticiposAutorizacion_SelectInfo"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-entrada-almacen",
        Title = "Navegador de Entradas, Recepciones y Órdenes de Compra a Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Entrada", "string", null, true, "center"),
        new BrowserColumnDto("Almacen", "Almacén Receptor", "string", null, true, "center"),
        new BrowserColumnDto("Proveedor", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("FacturaProveedor", "Factura Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "Folio Fiscal SAT", "string", null, true, "center"),
        new BrowserColumnDto("Receptor", "Almacenista Receptor", "string", null, true, "left"),
        new BrowserColumnDto("TotalPartidas", "Partidas", "number", null, true, "right"),
        new BrowserColumnDto("TotalMxn", "Importe Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FechaEntrada", "Fecha Recepción", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio Entrada", "text"),
        new BrowserFilterDto("Almacen", "Almacén", "text"),
        new BrowserFilterDto("Proveedor", "Proveedor", "text"),
        new BrowserFilterDto("FacturaProveedor", "Factura", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_EntradaAlmacen_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-traspasos-almacen",
        Title = "Navegador de Traspasos Inter-Almacén y Transferencias en Tránsito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Traspaso", "string", null, true, "center"),
        new BrowserColumnDto("Origen", "Almacén Origen", "string", null, true, "center"),
        new BrowserColumnDto("Destino", "Almacén Destino", "string", null, true, "center"),
        new BrowserColumnDto("Despachador", "Almacenista Origen", "string", null, true, "left"),
        new BrowserColumnDto("Receptor", "Almacenista Destino", "string", null, true, "left"),
        new BrowserColumnDto("TotalPartidas", "Partidas", "number", null, true, "right"),
        new BrowserColumnDto("TotalMxn", "Valor Valuado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FechaDespacho", "Fecha Despacho", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FechaRecepcion", "Fecha Recepción", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus Traspaso", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio Traspaso", "text"),
        new BrowserFilterDto("Origen", "Almacén Origen", "text"),
        new BrowserFilterDto("Destino", "Almacén Destino", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_TraspasosdeEntreAlmacen_Select_v5"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autorizacion-requisicion-personal",
        Title = "Bandeja de Autorización y Seguimiento de Requisiciones de Personal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("RequisitionNumber", "Folio Requisición", "string", null, true),
        new BrowserColumnDto("JobPosition", "Puesto Solicitado", "string", null, true),
        new BrowserColumnDto("Department", "Departamento", "string", null, true),
        new BrowserColumnDto("HeadcountRequired", "Plazas", "number", "0", true, "right"),
        new BrowserColumnDto("UrgencyLevel", "Urgencia", "badge", null, true, "center"),
        new BrowserColumnDto("RequestedBy", "Solicitante", "string", null, true),
        new BrowserColumnDto("RequiredDate", "Fecha Requerida", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true),
        new BrowserColumnDto("AuthorizedAtUtc", "Fecha Autorización", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Puesto o Depto", "text"),
        new BrowserFilterDto("Status", "Estatus", "select"),
        new BrowserFilterDto("UrgencyLevel", "Nivel de Urgencia", "select"),
        new BrowserFilterDto("Department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_AutorizacionRequisicionPersonal_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-valuacion-inventario",
        Title = "Valuación Integral de Inventarios y Análisis de Costo Promedio / PEPS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true),
        new BrowserColumnDto("ValuationMethod", "Método Valuación", "string", null, true, "center"),
        new BrowserColumnDto("TotalProductsValuated", "Artículos Valuados", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalInventoryCostValue", "Valor Total Inventario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CriticalItemsBelowMinimum", "Críticos Bajo Mínimo", "number", "#,##0", true, "center"),
        new BrowserColumnDto("ValuationDateUtc", "Fecha Valuación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ValuationStatus", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Almacén", "text"),
        new BrowserFilterDto("ValuationMethod", "Método", "select"),
        new BrowserFilterDto("ValuationStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ValuacionInventario_v1"
        );
    }
}
