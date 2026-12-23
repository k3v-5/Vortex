using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-criticos-almacen",
        Title = "Artículos Críticos, Punto de Reorden y Stock Mínimo/Máximo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ProductCode", "Código Refacción", "string", null, true, "center"),
        new BrowserColumnDto("ProductName", "Descripción de la Refacción", "string", null, true),
        new BrowserColumnDto("Category", "Familia / Categoría", "string", null, true),
        new BrowserColumnDto("CurrentStockQuantity", "Existencia Actual", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MinimumStockAlert", "Stock Mínimo", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MaximumStockLimit", "Stock Máximo", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitAverageCost", "Costo Promedio", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsBelowMinimum", "Bajo Mínimo", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Descripción o Familia", "text"),
        new BrowserFilterDto("Category", "Categoría", "select")
        }
        },
        storedProcedure: "Stp_ReporteCriticosAlmance_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-confirmar-traspaso-almacen",
        Title = "Bandeja de Recepción y Confirmación de Traspasos Inter-Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TransferFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("OriginWarehouseName", "Origen", "string", null, true),
        new BrowserColumnDto("DestinationWarehouseName", "Destino", "string", null, true),
        new BrowserColumnDto("SecuritySealNumber", "Sello Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("TotalEstimatedCost", "Monto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TransferStatus", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("ShippedAtUtc", "Fecha Envío", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Almacén", "text"),
        new BrowserFilterDto("TransferStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ConfirmarTraspasosP_select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-ajustes-almacen",
        Title = "Bitácora de Ajustes de Almacén (Mermas, Daños y Conteos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AdjustmentFolio", "Folio Ajuste", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true),
        new BrowserColumnDto("AdjustmentType", "Tipo Ajuste", "string", null, true, "center"),
        new BrowserColumnDto("Reason", "Motivo de la Discrepancia", "string", null, true),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccountingVoucherNumber", "Póliza Contable", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Motivo o Póliza", "text"),
        new BrowserFilterDto("AdjustmentType", "Tipo", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Productos_AjusteAlmacen_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-devoluciones-almacen",
        Title = "Reporte de Devoluciones de Almacén a Proveedores por Garantía",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AdjustmentFolio", "Folio Devolución", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén Emisor", "string", null, true),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("Reason", "Causa de Devolución / Falla", "string", null, true),
        new BrowserColumnDto("TotalAmount", "Importe Reclamado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Devolución", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Proveedor", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ReporteDevolucionesAlmacen_Guardar_v9"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-padron-beneficiarios",
        Title = "Padrón Maestro de Beneficiarios, Proveedores y Contratistas CXP",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TaxId", "RFC", "string"),
        new("LegalName", "Razón Social", "string"),
        new("TradeName", "Nombre Comercial", "string"),
        new("BeneficiaryType", "Tipo Beneficiario", "string"),
        new("Status", "Estado", "string"),
        new("CreditLimit", "Límite de Crédito", "currency"),
        new("CreditDays", "Días Crédito", "number")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("BeneficiaryType", "Tipo Beneficiario", "select"),
        new BrowserFilterDto("Status", "Estado", "select")
        }
        },
        storedProcedure: "stp_Beneficiarios_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-compras-proveedor",
        Title = "Reporte de Compras por Proveedor y Conciliación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Proveedor", "number"),
        new("Proveedor", "Proveedor", "string"),
        new("RFC", "RFC", "string"),
        new("OrdenesCompra", "Órdenes de Compra", "number"),
        new("TotalFacturado", "Total Facturado", "currency"),
        new("TotalPagado", "Total Liquidado", "currency"),
        new("SaldoPendiente", "Saldo Pendiente", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Proveedor", "Proveedor", "text"),
        new BrowserFilterDto("RFC", "RFC", "text")
        }
        },
        storedProcedure: "stp_ReporteComprasProveedores_Lista"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historico-entradas-almacen",
        Title = "Histórico de Entradas de Almacén por Período y Proveedor",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioMovimiento", "Folio Entrada", "string"),
        new("AlmacenNombre", "Almacén", "string"),
        new("ProveedorNombre", "Proveedor", "string"),
        new("FacturaRemision", "Factura / Remisión", "string"),
        new("TotalPiezas", "Total Piezas", "number"),
        new("ImporteTotal", "Importe Total", "currency"),
        new("RecibidoPor", "Recibió", "string"),
        new("FechaMovimiento", "Fecha Recepción", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("ProveedorNombre", "Proveedor", "text"),
        new BrowserFilterDto("FolioMovimiento", "Folio Entrada", "text")
        }
        },
        storedProcedure: "stp_HistoricoEntradasAlmacen_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-entrada-almacen",
        Title = "Reporte y Análisis de Entradas de Almacén",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("AlmacenCodigo", "Almacén", "string"),
        new("Categoria", "Familia / Categoría", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("Descripcion", "Descripción", "string"),
        new("EntradasTotales", "Entradas Acumuladas", "number"),
        new("CostoPromedioPonderado", "Costo Promedio", "currency"),
        new("ValuacionTotal", "Valuación Total", "currency"),
        new("UltimaEntradaFecha", "Última Entrada", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Categoria", "Categoría", "text"),
        new BrowserFilterDto("NumeroParte", "No. Parte", "text")
        }
        },
        storedProcedure: "stp_ReporteEntradaAlmacen_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-requisicion-sin-articulo",
        Title = "Requisiciones Especiales con Partidas Sin Artículo Codificado",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioRequisicion", "Folio Requisición", "string"),
        new("DescripcionEspecial", "Descripción Especial Solicitada", "string"),
        new("Cantidad", "Cantidad", "number"),
        new("UnidadMedida", "UM", "string"),
        new("Solicitante", "Solicitante", "string"),
        new("DestinoGasto", "Destino / Unidad", "string"),
        new("Justificacion", "Justificación Técnica", "string"),
        new("Estatus", "Estatus", "badge"),
        new("FechaSolicitud", "Fecha Solicitud", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioRequisicion", "Folio Requisición", "text"),
        new BrowserFilterDto("DescripcionEspecial", "Descripción", "text")
        }
        },
        storedProcedure: "stp_RequisicionSinArticulo_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-requisiciones-por-usuario",
        Title = "Reporte Consolidado de Requisiciones por Usuario y Mecánico",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Solicitante", "Usuario / Mecánico", "string"),
        new("PuestoArea", "Puesto / Área", "string"),
        new("TotalRequisiciones", "Total Solicitudes", "number"),
        new("Aprobadas", "Aprobadas", "number"),
        new("Rechazadas", "Rechazadas", "number"),
        new("MontoTotalAprobado", "Monto Total Aprobado", "currency"),
        new("TiempoPromedioAprobacionHoras", "Tiempo Promedio (Hrs)", "number")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Solicitante", "Usuario / Solicitante", "text")
        }
        },
        storedProcedure: "stp_ReporteRequisicionesPorUsuario_Select_v1"
        );
    }
}
