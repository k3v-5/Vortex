using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-gastos-incidencias",
        Title = "Gastos e Incidencias en Ruta Comprobados en Liquidación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DriverPayrollSettlementId", "ID Liq", "number", null, true, "center"),
        new BrowserColumnDto("ExpenseCategory", "Categoría Gasto", "string", null, true, "center"),
        new BrowserColumnDto("TicketInvoiceNumber", "No. Ticket", "string", null, true, "center"),
        new BrowserColumnDto("StationOrVendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("ExpenseAmount", "Monto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsReimbursable", "Reembolsable", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Gasto", "text")
        }
        },
        storedProcedure: "stp_LiquidacionGastos_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pricing-cotizador",
        Title = "Cotizador Inteligente de Rutas y Rentabilidad de Flete",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuotationFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true),
        new BrowserColumnDto("DistanceKm", "Kms", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("EstimatedTotalCost", "Costo Estimado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalFreightOffered", "Precio Cotizado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("QuotedMarginPercent", "Margen %", "number", "{0:N2}%", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_CotizarRuta_Ruta_Get_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "prefacturas-pendientes-fletes",
        Title = "Control de Prefacturas de Viajes por Facturar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TripAssignmentId", "ID Viaje", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente Destinatario", "string", null, true),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true),
        new BrowserColumnDto("EstimatedFreightAmount", "Flete Estimado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DeliveredAtUtc", "Fecha Entrega", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text")
        }
        },
        storedProcedure: "stp_PrefacturasPendientesListado_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-relacion-factura",
        Title = "Agrupación de Viajes y Pedidos Asignados a Factura de Flete",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TripAssignmentId", "ID Asignación", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción Servicio", "string", null, true),
        new BrowserColumnDto("Quantity", "Cantidad", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("UnitPrice", "Precio Unitario", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "{0:C2}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_PedidosRelacionFactura_List_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-asignar-permisionarios",
        Title = "Pedidos y Embarques Pendientes de Asignar a Permisionarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("OrderId", "ID Pedido", "number", null, true, "center"),
        new BrowserColumnDto("OrderFolio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("OrderDate", "Fecha Pedido", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Origin", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("Destination", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("RequiredUnitConfig", "Configuración Requerida", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("OrderFolio", "Folio Pedido", "text"),
        new BrowserFilterDto("CustomerName", "Cliente", "text"),
        new BrowserFilterDto("Origin", "Origen", "text"),
        new BrowserFilterDto("Destination", "Destino", "text")
        }
        },
        storedProcedure: "stp_PedidosPendientes_AsignarPermisionarios_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "convenios-flete-terceros",
        Title = "Convenios de Flete Pactados con Permisionarios (Retención 4% IVA)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID Convenio", "number", null, true, "center"),
        new BrowserColumnDto("OrderFolio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("CarrierName", "Transportista Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("RouteDescription", "Ruta Pactada", "string", null, true, "left"),
        new BrowserColumnDto("FreightSubtotal", "Subtotal Flete", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("VatAmount", "IVA (16%)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("VatRetentionAmount", "Retención IVA (4%)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalAgreedAmount", "Total Convenio", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AdvancesPaidAmount", "Anticipos Pagados", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PendingBalanceAmount", "Saldo Pendiente", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("OrderFolio", "Folio Pedido", "text"),
        new BrowserFilterDto("CarrierName", "Permisionario", "text"),
        new BrowserFilterDto("Status", "Estatus Convenio", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ConveniosViajePropietario_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliar-viaje-permisionario-factura",
        Title = "Conciliación de Facturas de Flete de Transportistas Terceros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID Convenio", "number", null, true, "center"),
        new BrowserColumnDto("OrderFolio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("CarrierName", "Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("TotalAgreedAmount", "Monto Convenio", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ProviderInvoiceUuid", "UUID Factura SAT", "string", null, true, "center"),
        new BrowserColumnDto("ProviderInvoiceAmount", "Monto Factura", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsReconciled", "Conciliado", "boolean", null, true, "center"),
        new BrowserColumnDto("ReconciledAtUtc", "Fecha Conciliación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("ReconciledByUser", "Usuario Concilió", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CarrierName", "Permisionario", "text"),
        new BrowserFilterDto("ProviderInvoiceUuid", "UUID SAT", "text"),
        new BrowserFilterDto("IsReconciled", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ConciliarViajePermisionario_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-logistica-permisionarios",
        Title = "Bitácora y Monitoreo de Eventos en Ruta de Permisionarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("OrderFolio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("CarrierName", "Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("CheckpointLocation", "Punto de Control", "string", null, true, "left"),
        new BrowserColumnDto("EventDescription", "Evento / Novedad", "string", null, true, "left"),
        new BrowserColumnDto("SystemNotes", "Notas de Tráfico", "string", null, true, "left"),
        new BrowserColumnDto("EventTimestampUtc", "Fecha / Hora", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("OrderFolio", "Folio Pedido", "text"),
        new BrowserFilterDto("CarrierName", "Permisionario", "text")
        }
        },
        storedProcedure: "stp_BitacoraLogisticaPermisionarios_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rutas-maestras-monitor",
        Title = "Monitor Maestro de Rutas e Itinerarios Operativos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RouteCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("RouteName", "Nombre de la Ruta", "string", null, true, "left"),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (Km)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("EstimatedDurationMinutes", "Duración Est. (min)", "number", null, true, "right"),
        new BrowserColumnDto("TollBoothsCount", "Casetas", "number", null, true, "center"),
        new BrowserColumnDto("EstimatedTollCostSingle", "Casetas Sencillo", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RouteType", "Tipo de Ruta", "string", null, true, "center"),
        new BrowserColumnDto("IsCriticalRoute", "Ruta Crítica", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Estatus", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("RouteCode", "Código", "text"),
        new BrowserFilterDto("RouteName", "Nombre", "text"),
        new BrowserFilterDto("OriginLocationName", "Origen", "text"),
        new BrowserFilterDto("DestinationLocationName", "Destino", "text")
        }
        },
        storedProcedure: "stp_Rutas_list"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tramos-carreteros-monitor",
        Title = "Catálogo y Monitor de Tramos Carreteros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LegCode", "Código Tramo", "string", null, true, "center"),
        new BrowserColumnDto("LegName", "Nombre del Tramo", "string", null, true, "left"),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("DistanceKm", "Distancia (Km)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("StandardTimeMinutes", "Tiempo Normal (min)", "number", null, true, "right"),
        new BrowserColumnDto("SingleFuelEfficiencyKmpl", "Rend. Sencillo (km/l)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("RoadType", "Tipo Vía", "string", null, true, "center"),
        new BrowserColumnDto("MaxSpeedLimitKmH", "Límite Vel. (km/h)", "number", null, true, "center"),
        new BrowserColumnDto("IsCriticalLeg", "Tramo Crítico", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("LegCode", "Código Tramo", "text"),
        new BrowserFilterDto("LegName", "Nombre", "text"),
        new BrowserFilterDto("RoadType", "Tipo Vía", "text")
        }
        },
        storedProcedure: "stp_TramosDetalle_Select_v2"
        );
    }
}
