using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-comprobacion-fiscal-cajachica",
        Title = "Reporte Fiscal de Comprobación de Caja Chica con Validación CFDI SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio Gasto", "string", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha Factura", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SupplierRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("SupplierName", "Razón Social Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("CfdiUuid", "Folio Fiscal UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("Subtotal", "Subtotal Gravable", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxAmount", "IVA Trasladado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RetainedTaxAmount", "Retenciones SAT", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Fiscal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Comprobación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteDeComprobacionCajaChica_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reparto-utilidades-ptu",
        Title = "Reparto de Utilidades PTU (LFT Art. 117-131)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("DaysWorkedInYear", "Días Laborados", "number", null, true, "center"),
        new BrowserColumnDto("AnnualWagesEarned", "Salarios Anuales", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AmountByDaysWorked", "PTU por Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AmountByWagesEarned", "PTU por Salarios", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalPtuGrossAmount", "PTU Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ExemptPtuAmount", "Exención 15 UMAS", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsrWithholdingAmount", "Retención ISR", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPtuAmountToPay", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("FiscalYear", "Año Fiscal", "number", DefaultValue: 2026),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PTUReporteTimbrado_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-orden-pedido",
        Title = "Órdenes de Pedido y Bookings de Clientes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("BookingReference", "Ref. Booking", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerPurchaseOrder", "Orden Compra", "string", null, true, "center"),
        new BrowserColumnDto("CargoType", "Tipo Carga", "string", null, true, "center"),
        new BrowserColumnDto("OriginLocationName", "Origen Carga", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocationName", "Destino Entrega", "string", null, true, "left"),
        new BrowserColumnDto("TotalWeightKg", "Peso (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledLoadingDateUtc", "Fecha Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus Pedido", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Cliente / Ref / Origen / Destino", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_OrdenesPedido_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-facturar",
        Title = "Auditoría de Pedidos Entregados Pendientes de Facturación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerPurchaseOrder", "Orden Compra", "string", null, true, "center"),
        new BrowserColumnDto("ActualDeliveryDateUtc", "Fecha Entrega", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("FreightRateAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatAmount", "IVA (16%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatRetentionAmount", "Retención (4%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Neto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Cliente / Factura", "text")
        }
        },
        storedProcedure: "Stp_PedidosPendientesDeFacturarGenerico"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-liquidaciones-timbradas",
        Title = "Reporte de Recibos de Liquidación Timbrados CFDI 4.0",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liq", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("CfdiFiscalUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("NetFiscalAmount", "Neto Fiscal", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("CfdiStampedAtUtc", "Fecha Timbrado", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar UUID o Folio", "text")
        }
        },
        storedProcedure: "stp_ReporteLiquidacionesTimbradas_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cotizador-crm-monitor",
        Title = "Monitor CRM y Pipeline de Cotizaciones Comerciales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuotationFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("QuotationDateUtc", "Fecha Cotización", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Vencimiento", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalFreightOffered", "Total Flete", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("SalesRepresentativeUser", "Ejecutivo Ventas", "string", null, true),
        new BrowserColumnDto("Status", "Estatus CRM", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cliente o Folio", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CotizadorCRM_List_v6"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizacion-cotizaciones-pricing",
        Title = "Mesa de Autorización de Cotizaciones de Pricing y Márgenes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuotationFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("EstimatedTotalCost", "Costo", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalFreightOffered", "Precio", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TargetMarginPercent", "Meta %", "number", "{0:N2}%", true, "right"),
        new BrowserColumnDto("QuotedMarginPercent", "Margen %", "number", "{0:N2}%", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "PendingMarginApproval")
        }
        },
        storedProcedure: "stp_Pricing_AutorizaCotizacion_v5"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tarifas-pricing-xkm",
        Title = "Matriz de Tarifas de Transporte por Kilómetro (Pricing)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RateMatrixCode", "Código Matriz", "string", null, true, "center"),
        new BrowserColumnDto("VehicleConfiguration", "Config. Vehicular", "string", null, true),
        new BrowserColumnDto("MinDistanceKm", "Km Mín", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("MaxDistanceKm", "Km Máx", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("LoadedRatePerKm", "Tarifa Cargado / Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EmptyRatePerKm", "Tarifa Vacío / Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código", "text")
        }
        },
        storedProcedure: "stp_Pricing_TarifaXKM_List_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-cotizacion-comercial",
        Title = "Administración y Detalle de Cotizaciones Comerciales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuotationFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("VehicleConfigurationType", "Configuración", "string", null, true),
        new BrowserColumnDto("DistanceKm", "Distancia (km)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TotalFreightOffered", "Flete Ofertado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ValidityDays", "Vigencia (Días)", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_Pricing_Cotizacion_Save_v7"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "vencimiento-cotizaciones",
        Title = "Auditoría de Vencimiento y Seguimiento de Cotizaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuotationFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("ExpirationDateUtc", "Fecha Expiración", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalFreightOffered", "Monto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus Actual", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_Pricing_Vencimiento_List_v3"
        );
    }
}
