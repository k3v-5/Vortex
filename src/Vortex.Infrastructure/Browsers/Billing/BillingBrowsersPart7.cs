using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "mesa-control-cobranza-monitor",
        Title = "Monitor Central de Cobranza y Cartera por Cobrar (AR)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("IssuedAtUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DueDateUtc", "Fecha Vencimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaidAmount", "Pagado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingBalance", "Saldo Pendiente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OverdueDays", "Días Vencido", "number", null, true, "center"),
        new BrowserColumnDto("CurrentBucket", "Rango Vencimiento", "string", null, true, "center"),
        new BrowserColumnDto("IsCreditBlocked", "Crédito Bloqueado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("isOverdue", "Solo Vencidas", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_MesaControlCobranza_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-antiguedad-saldos-aging",
        Title = "Matriz de Antigüedad de Saldos y Cartera Vencida (Aging AR)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CustomerId", "ID Cliente", "number", null, true, "center"),
        new BrowserColumnDto("CustomerCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("Current0To15", "Corriente (0-15d)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Current16To30", "Corriente (16-30d)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Overdue1To30", "Vencido (1-30d)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Overdue31To60", "Vencido (31-60d)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Overdue61To90", "Vencido (61-90d)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OverdueMoreThan90", "Vencido (>90d)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalBalance", "Saldo Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_AntiguedadSaldosAging_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pronosticos-cobranza-flujo",
        Title = "Pronósticos de Flujo de Efectivo y Cobranza Semanal / Mensual",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ForecastFolio", "Folio Pronóstico", "string", null, true, "center"),
        new BrowserColumnDto("PeriodDescription", "Descripción Corte", "string", null, true, "left"),
        new BrowserColumnDto("CutoffDateUtc", "Fecha Corte", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalProjectedAmount", "Proyectado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCollectedAmount", "Cobrado Real ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ComplianceRatePercentage", "% Cumplimiento", "number", "0.00%", true, "right"),
        new BrowserColumnDto("IsClosed", "Corte Cerrado", "boolean", null, true, "center"),
        new BrowserColumnDto("DigitalSealSha256", "Sello Integridad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("isClosed", "Estatus Corte", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PronosticosCobranzaFlujo_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "frecuencia-facturacion-reglas",
        Title = "Reglas Contractuales de Frecuencia y Consolidación de Facturación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CustomerCode", "Código Cliente", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("Frequency", "Frecuencia Facturación", "string", null, true, "center"),
        new BrowserColumnDto("CutoffDayOfWeek", "Día Corte", "number", null, true, "center"),
        new BrowserColumnDto("RequiresSignedPodBeforeBilling", "Exige POD Firmado", "boolean", null, true, "center"),
        new BrowserColumnDto("ConsolidateMultipleTripsInSingleInvoice", "Consolida Viajes", "boolean", null, true, "center"),
        new BrowserColumnDto("MaxConsolidatedAmountPerInvoice", "Límite Consolidado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("frequency", "Frecuencia", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_FrecuenciaFacturacionReglas_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-estatus-facturas-proveedor",
        Title = "Monitor Integral de Estatus de Facturación de Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InternalFolio", "Folio CXP", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Factura Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Proveedor / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("ExpenseCategory", "Categoría Gasto", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Total ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingBalance", "Saldo Insoluto ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SatStatus", "Estatus SAT", "string", null, true, "center"),
        new BrowserColumnDto("Blacklist69BStatus", "Lista Negra 69-B", "string", null, true, "center"),
        new BrowserColumnDto("ApprovalStatus", "Estatus Aprobación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus Aprobación", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("satStatus", "Estatus SAT", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("expenseCategory", "Categoría", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_MonitorFacturasProveedor_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "procesar-facturas-proveedor-cxp",
        Title = "Procesamiento y Recepción Técnica de Facturas de Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("IssuedAtUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IvaAmount", "IVA ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IvaWithholdingAmount", "Ret. IVA ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PurchaseOrderFolio", "Orden Compra", "string", null, true, "center"),
        new BrowserColumnDto("ApprovalStatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ProcesarFacturasProveedor_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizacion-facturas-proveedor",
        Title = "Bandeja de Autorización Multidimensional de Cuentas por Pagar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InternalFolio", "Folio CXP", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Total ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingBalance", "Saldo Pendiente ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ApprovedByUsername", "Autorizado Por", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedAtUtc", "Fecha Autorización", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("DigitalSealSha256", "Sello Integridad", "string", null, true, "center"),
        new BrowserColumnDto("ApprovalStatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AutorizacionFacturasProveedor_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "contabilizacion-masiva-cxp",
        Title = "Contabilización Masiva de Facturas de Proveedores a Pólizas CXP",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("AccountingJournalEntryFolio", "Póliza Contable", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Importe Contabilizado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ExpenseCategory", "Rubro de Gasto", "string", null, true, "center"),
        new BrowserColumnDto("ApprovalStatus", "Estatus Contable", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("periodCode", "Periodo Contable", "text")
        }
        },
        storedProcedure: "stp_ContabilizacionMasivaCxp_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pricing-quote-browser",
        Title = "Bandeja de Cotizaciones Comerciales y Pricing",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuoteFolio", "Folio Cotización", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente Prospecto", "string", null, true, "left"),
        new BrowserColumnDto("RouteDescription", "Ruta Solicitada", "string", null, true, "left"),
        new BrowserColumnDto("QuotedAmountMxn", "Monto Cotizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DirectOperatingCostMxn", "Costo Operativo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EstimatedMarginPercent", "Margen %", "number", "0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Cotización", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("estatus", "Estatus", "select", "estados-cotizacion")
        }
        },
        storedProcedure: "stp_PricingQuote_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-reporte-saldo-vencido-cobrado",
        Title = "Reporte Dinámico de Cartera Vencida, Antigüedad de Mora y Montos Cobrados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Cliente", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("FechaDocumento", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("FechaVencimiento", "Fecha Vencimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("diascredito", "Días Crédito", "number", "#0", true, "center"),
        new BrowserColumnDto("Saldo", "Saldo Insoluto (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("pagado", "Total Pagado / Cobrado (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("fechapago", "Último Pago", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Intervalo", "Bucket de Mora", "string", null, true, "center"),
        new BrowserColumnDto("Tipo", "Tipo Cartera", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cliente o Folio", "text"),
        new BrowserFilterDto("FechaCorte", "Fecha de Corte", "date"),
        new BrowserFilterDto("mostrarDetalle", "Mostrar Detalle", "text")
        }
        },
        storedProcedure: "stp_ReporteSaldoVencidoCobradoDinamico_List"
        );
    }
}
