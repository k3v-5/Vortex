using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-productos-almacenes-general",
        Title = "Catálogo General de Partes, Refacciones e Insumos de Almacén",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("AlmacenCodigo", "Almacén", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("Descripcion", "Descripción", "string"),
        new("Categoria", "Categoría", "string"),
        new("StockActual", "Stock Actual", "number"),
        new("StockMinimo", "Stock Mínimo", "number"),
        new("PuntoReorden", "Punto Reorden", "number"),
        new("CostoUnitario", "Costo Unitario", "currency"),
        new("UbicacionEstante", "Ubicación Rack", "string"),
        new("UnidadMedida", "UM", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("NumeroParte", "No. Parte", "text"),
        new BrowserFilterDto("Descripcion", "Descripción", "text")
        }
        },
        storedProcedure: "stp_ProductosAlmacenesGeneral_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-solicitud-almacen-a-orden",
        Title = "Solicitudes de Almacén Vinculadas a Órdenes de Mantenimiento",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioSolicitud", "Folio Solicitud", "string"),
        new("OrdenTrabajoFolio", "Folio OT", "string"),
        new("UnidadEconomico", "Unidad Tracto/Remolque", "string"),
        new("TipoMantenimiento", "Tipo Mtto", "string"),
        new("PartidasContadas", "Partidas", "number"),
        new("CostoMateriales", "Costo Refacciones", "currency"),
        new("MecanicoLider", "Mecánico Líder", "string"),
        new("EstatusDespacho", "Estatus Despacho", "badge"),
        new("FechaSolicitud", "Fecha", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("OrdenTrabajoFolio", "Orden Trabajo", "text"),
        new BrowserFilterDto("UnidadEconomico", "Unidad", "text")
        }
        },
        storedProcedure: "stp_SolicitudAlmacenAOrden_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-material-recuperado",
        Title = "Bitácora de Material Recuperado y Reingresado de Mantenimiento",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioRecuperacion", "Folio Recuperación", "string"),
        new("AlmacenNombre", "Almacén", "string"),
        new("NumeroParteOriginal", "No. Parte Original", "string"),
        new("DescripcionRecuperada", "Descripción", "string"),
        new("OrdenTrabajoOrigen", "OT Origen", "string"),
        new("UnidadOrigen", "Unidad Origen", "string"),
        new("Condicion", "Condición", "badge"),
        new("ValuacionAsignada", "Valuación Asignada", "currency"),
        new("Estatus", "Estatus", "badge"),
        new("TecnicoInspector", "Inspector Técnico", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioRecuperacion", "Folio", "text"),
        new BrowserFilterDto("NumeroParteOriginal", "No. Parte", "text")
        }
        },
        storedProcedure: "stp_MaterialRecuperado_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-requisiciona-orden-de-compra2",
        Title = "Conversión de Requisiciones de Taller a Órdenes de Compra",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioRequisicion", "Folio Requisición", "string"),
        new("OrdenTrabajoFolio", "OT / Unidad", "string"),
        new("Solicitante", "Solicitante", "string"),
        new("Prioridad", "Prioridad", "string"),
        new("PartidasContadas", "Total Partidas", "number"),
        new("TotalEstimado", "Costo Estimado", "currency"),
        new("FolioOrdenGenerada", "OC Generada", "string"),
        new("EstatusConversion", "Estatus", "string"),
        new("FechaRequisicion", "Fecha Solicitud", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioRequisicion", "Folio Requisición", "text"),
        new BrowserFilterDto("Solicitante", "Solicitante", "text")
        }
        },
        storedProcedure: "stp_RequsicionaOrdendeCompra2_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-compras-master",
        Title = "Reporte Ejecutivo Master de Compras y Abastecimiento",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioOrden", "Folio OC", "string"),
        new("ProveedorNombre", "Proveedor", "string"),
        new("RFC", "RFC", "string"),
        new("TotalComprado", "Monto Total", "currency"),
        new("Moneda", "Moneda", "string"),
        new("CondicionPago", "Plazo Pago", "string"),
        new("FechaEmision", "Fecha Emisión", "date"),
        new("FechaPrometida", "Fecha Prometida", "date"),
        new("EstatusOC", "Estatus OC", "string"),
        new("TotalFacturado", "Facturado", "currency"),
        new("SaldoPendienteFactura", "Saldo Pend.", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioOrden", "Folio OC", "text"),
        new BrowserFilterDto("ProveedorNombre", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_ReporteComprasMaster_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-pedidos-despachados-sin-orden-compra",
        Title = "Auditoría de Insumos y Servicios Despachados sin Orden de Compra",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioSalida", "Folio Despacho", "string"),
        new("AlmacenNombre", "Almacén", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("Descripcion", "Descripción", "string"),
        new("CantidadDespachada", "Cantidad", "number"),
        new("CostoValuado", "Costo Estimado", "currency"),
        new("OrdenTrabajoFolio", "OT / Unidad", "string"),
        new("Receptor", "Entregado A", "string"),
        new("FechaDespacho", "Fecha Despacho", "date"),
        new("EstatusRegularizacion", "Regularización", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioSalida", "Folio Despacho", "text"),
        new BrowserFilterDto("NumeroParte", "No. Parte", "text")
        }
        },
        storedProcedure: "stp_ReportePedidosDespachadosSinOrdenCompra_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-panel-monitoreo-3",
        Title = "Tablero Ejecutivo de Tiempos de Ciclo de Carga y Descarga",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Maniobra", "number"),
        new("FolioManiobra", "Folio Maniobra", "string"),
        new("Anden", "Andén Asignado", "string"),
        new("Unidad", "Unidad", "string"),
        new("Cliente", "Cliente / Destinatario", "string"),
        new("TiempoMetaMinutos", "Meta (Minutos)", "number"),
        new("TiempoRealMinutos", "Real (Minutos)", "number"),
        new("VariacionMinutos", "Variación", "number"),
        new("CostoDemora", "Cargo Demora", "currency"),
        new("CumplimientoSLA", "% SLA Cumplido", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Cliente", "Cliente", "string"),
        new("Anden", "Andén", "string")
        }
        },
        storedProcedure: "Stp_PanelMonitoreo_2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-almacen-llantas",
        Title = "Inventario de Almacén de Neumáticos y Cascos",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("TireCode", "Código", "string"),
        new("SerialNumber", "Serie", "string"),
        new("DotCode", "DOT", "string"),
        new("Brand", "Marca", "string"),
        new("Model", "Modelo", "string"),
        new("Size", "Medida", "string"),
        new("CurrentTreadDepthMm", "Milimetraje (mm)", "number"),
        new("RetreadLifeCount", "Ciclos Renovado", "number"),
        new("Status", "Estatus", "string"),
        new("WarehouseLocation", "Ubicación Almacén", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Serie / Marca", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_AlmacenLlantas_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-semaforo-llantas",
        Title = "Semáforo de Desgaste y Profundidad Físico-Mecánica",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("TireCode", "Código", "string"),
        new("UnitEconomicNumber", "Unidad", "string"),
        new("WheelPosition", "Posición", "string"),
        new("OuterTreadDepthMm", "Ext (mm)", "number"),
        new("CenterTreadDepthMm", "Cen (mm)", "number"),
        new("InnerTreadDepthMm", "Int (mm)", "number"),
        new("AverageTreadDepthMm", "Promedio (mm)", "number"),
        new("SemaphoreStatus", "Semáforo Físico-Mecánica", "string"),
        new("ActionTaken", "Acción Dictaminada", "string"),
        new("InspectionDateUtc", "Fecha Inspección", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Unidad", "string"),
        new("semaphoreStatus", "Semáforo", "string")
        }
        },
        storedProcedure: "stp_SemaforoLlantasNOM068_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "mtto-bitacora",
        Title = "Mantenimiento y Horas de Uso en Bitácora de Viaje",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioBitacora", "Folio Bitácora", "string"),
        new("UnitEconomicNumber", "Unidad Tracto", "string"),
        new("MaintenanceType", "Tipo Mantenimiento", "string"),
        new("WorkshopName", "Taller Asignado", "string"),
        new("UsageHours", "Horas de Uso", "number"),
        new("Status", "Estatus Orden", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Bitácora / Unidad", "string"),
        new("status", "Estatus Mantenimiento", "string")
        }
        },
        storedProcedure: "stp_bitacora_mantenimiento_tipo_orden_mtto_consulta"
        );
    }
}
