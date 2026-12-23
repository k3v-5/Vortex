using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-solicitud-almacen-a-orden-compra-reporte",
        Title = "Reporte de Solicitudes de Almacén Canalizadas a Órdenes de Compra",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioSolicitud", "Folio Solicitud", "string"),
        new("OrdenCompraFolio", "Orden Compra", "string"),
        new("ProveedorSugerido", "Proveedor Sugerido", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("CantidadRequerida", "Cantidad Requerida", "number"),
        new("PrecioEstimado", "Precio Estimado", "currency"),
        new("CompradorAsignado", "Comprador", "string"),
        new("EstatusAdquisicion", "Estatus Adquisición", "badge"),
        new("FechaCanalizacion", "Fecha Canalización", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("OrdenCompraFolio", "Orden Compra", "text"),
        new BrowserFilterDto("ProveedorSugerido", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_SolicitudAlmacenAOrdenCompraReporte_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-entradas-almacen-sin-ordenes-compra",
        Title = "Entradas Directas a Almacén Sin Orden de Compra Previa",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioMovimiento", "Folio Entrada", "string"),
        new("AlmacenCodigo", "Almacén", "string"),
        new("MotivoEntrada", "Motivo Entrada Directa", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("Descripcion", "Descripción", "string"),
        new("Cantidad", "Cantidad", "number"),
        new("CostoUnitario", "Costo Valuación", "currency"),
        new("AutorizadoPor", "Autorizó Ingreso", "string"),
        new("FechaMovimiento", "Fecha Entrada", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioMovimiento", "Folio", "text"),
        new BrowserFilterDto("NumeroParte", "No. Parte", "text")
        }
        },
        storedProcedure: "stp_EntradasAlmacenSinOrdenesCompra_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-existencia-almacen",
        Title = "Gestión de Existencias, Ubicaciones y Stocks Mínimos/Máximos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("AlmacenCodigo", "Almacén", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("Descripcion", "Descripción", "string"),
        new("StockActual", "Stock Actual", "number"),
        new("StockMinimo", "Stock Mínimo", "number"),
        new("StockMaximo", "Stock Máximo", "number"),
        new("PuntoReorden", "Punto Reorden", "number"),
        new("CostoPromedio", "Costo Promedio", "currency"),
        new("UbicacionEstante", "Ubicación", "string"),
        new("EsConsignacion", "Consignación", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("NumeroParte", "No. Parte", "text"),
        new BrowserFilterDto("AlmacenCodigo", "Almacén", "text")
        }
        },
        storedProcedure: "stp_ExistenciaAlmacen_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-recupera-articulo",
        Title = "Inspección Técnica y Dictaminación de Artículos para Recuperación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CodigoArticulo", "Código Artículo", "string"),
        new("DescripcionArticulo", "Descripción", "string"),
        new("CondicionTecnica", "Dictamen Técnico", "string"),
        new("PorcentajeVidaRemanente", "% Vida Remanente", "number"),
        new("CostoNuevoEstimado", "Costo Nuevo Ref.", "currency"),
        new("ValuacionAceptada", "Valuación Aceptada", "currency"),
        new("DestinoReingreso", "Destino (Almacén/Scrap)", "string"),
        new("DictaminadoPor", "Dictaminó", "string"),
        new("FechaDictamen", "Fecha Dictamen", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("CodigoArticulo", "Código", "text"),
        new BrowserFilterDto("DescripcionArticulo", "Descripción", "text")
        }
        },
        storedProcedure: "stp_RecuperaArticulo_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-orden-de-compra",
        Title = "Autorización Multinivel de Órdenes de Compra",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioOrden", "Folio OC", "string"),
        new("ProveedorNombre", "Proveedor", "string"),
        new("DestinoTipo", "Destino", "string"),
        new("DestinoNombre", "Ubicación / Taller", "string"),
        new("MontoSubtotal", "Subtotal", "currency"),
        new("MontoTotal", "Total", "currency"),
        new("Moneda", "Moneda", "string"),
        new("NivelActual", "Nivel Actual", "number"),
        new("NivelesRequeridos", "Niveles Req.", "number"),
        new("Estatus", "Estatus", "string"),
        new("FechaOrden", "Fecha Emisión", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioOrden", "Folio OC", "text"),
        new BrowserFilterDto("ProveedorNombre", "Proveedor", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_AutorizaOrdenDeCompra_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-partidas-ordenes-de-compra",
        Title = "Consulta de Partidas y Desglose de Órdenes de Compra",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioOrden", "Folio OC", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("Descripcion", "Descripción", "string"),
        new("Cantidad", "Cantidad", "number"),
        new("UnidadMedida", "UM", "string"),
        new("PrecioUnitario", "Precio Unitario", "currency"),
        new("ImporteIVA", "IVA", "currency"),
        new("ImporteTotal", "Importe Línea", "currency"),
        new("CantidadEntregada", "Entregado", "number"),
        new("CantidadPendiente", "Pendiente", "number"),
        new("EstatusPartida", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioOrden", "Folio OC", "text"),
        new BrowserFilterDto("NumeroParte", "No. Parte", "text")
        }
        },
        storedProcedure: "stp_PartidasOrdenesDeCompra_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-productos-autorizacion",
        Title = "Insumos y Artículos Especiales en Espera de Autorización",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioSolicitud", "Folio Solicitud", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("DescripcionArticulo", "Descripción", "string"),
        new("Categoria", "Categoría", "string"),
        new("CantidadSolicitada", "Cantidad", "number"),
        new("PrecioEstimado", "Precio Est.", "currency"),
        new("TotalLinea", "Total", "currency"),
        new("Justificacion", "Justificación", "string"),
        new("Solicitante", "Solicitante", "string"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("NumeroParte", "No. Parte", "text"),
        new BrowserFilterDto("DescripcionArticulo", "Descripción", "text")
        }
        },
        storedProcedure: "stp_ProductosAutorizacion_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-pagos-compras-confirmacion",
        Title = "Confirmación y Dispersión de Pagos a Compras",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FacturaFolio", "Factura", "string"),
        new("ProveedorNombre", "Proveedor", "string"),
        new("MontoPagado", "Monto Pagado", "currency"),
        new("MetodoPago", "Método", "string"),
        new("CuentaBancaria", "Cuenta Origen", "string"),
        new("ReferenciaBancaria", "Referencia SPEI", "string"),
        new("ConfirmadoPor", "Confirmó", "string"),
        new("FechaPago", "Fecha Dispersión", "date"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FacturaFolio", "Factura", "text"),
        new BrowserFilterDto("ProveedorNombre", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_ReportePagosComprasConfirmacion_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-inventario-contenedores",
        Title = "Inventario y Rotación de Contenedores e Intermodal",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("ContainerNumber", "Contenedor", "string"),
        new("SizeType", "Tamaño / Tipo", "string"),
        new("ShippingLine", "Naviera", "string"),
        new("CurrentLocationOrHub", "Ubicación / Hub", "string"),
        new("Status", "Estatus", "string"),
        new("TareWeightKg", "Tara (kg)", "number"),
        new("MaxPayloadKg", "Carga Máx (kg)", "number")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Contenedor / Naviera", "string"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_InventarioContenedores_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-proveedores-garantia",
        Title = "Control de Pólizas de Garantía de Proveedores",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("SupplierName", "Proveedor", "string"),
        new("PolicyNumber", "Póliza / Contrato", "string"),
        new("CoverageType", "Tipo Cobertura", "string"),
        new("StartDate", "Inicio Cobertura", "date"),
        new("EndDate", "Fin Cobertura", "date"),
        new("CoverageAmount", "Monto Cobertura", "currency"),
        new("Status", "Estatus Póliza", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Proveedor / Póliza", "string"),
        new("coverageType", "Tipo Cobertura", "string")
        }
        },
        storedProcedure: "stp_ProveedoresGarantia_Browser_Select_v1"
        );
    }
}
