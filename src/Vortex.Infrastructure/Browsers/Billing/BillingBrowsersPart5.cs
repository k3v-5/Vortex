using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pronostico-cobranza-monitor",
        Title = "Tablero de Pronóstico y Proyección de Flujo de Cobranza",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("InvoiceFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("DueDateUtc", "Vencimiento", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("OverdueDays", "Días Vencido", "number", null, true, "center"),
        new BrowserColumnDto("CurrentBalance", "Saldo Actual", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ProjectedCollectionAmount", "Monto Proyectado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RiskLevel", "Nivel de Riesgo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cliente o Factura", "text"),
        new BrowserFilterDto("RiskLevel", "Nivel de Riesgo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PronosticoCobranza_Monitor_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-cobranza-corte-semanal",
        Title = "Corte Semanal de Ingresos por Cobranza y Cartera",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("WeekNumber", "Semana", "number", null, true, "center"),
        new BrowserColumnDto("StartDate", "Fecha Inicio", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("EndDate", "Fecha Fin", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalCollected", "Cobranza Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalInvoicesSaldadas", "Facturas Liquidadas", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Semana", "text")
        }
        },
        storedProcedure: "stp_ReporteCobranzaCorteSemanal_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-cobranza-corte-mensual",
        Title = "Corte Mensual Consolidado de Cobranza y Días Cartera (DSO)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("YearMonth", "Mes/Año", "string", null, true, "center"),
        new BrowserColumnDto("TotalCollected", "Cobranza Cobrada", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EndingBalance", "Saldo Cartera Cierre", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DsoDays", "DSO (Días Cartera)", "number", "{0:N1}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Mes", "text")
        }
        },
        storedProcedure: "stp_ReporteCobranzaCorteMensual_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "complementos-pago-monitor",
        Title = "Mesa de Control de Recibos Electrónicos de Pago (REP 2.0)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio REP", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("CustomerRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("PaymentDateUtc", "Fecha Pago", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("PaymentFormSat", "Forma Pago", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmountPaid", "Monto Pagado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o UUID", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ComplementoPago_Monitor_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturas-proveedor-monitor",
        Title = "Monitor General de Facturas de Proveedores (CxP)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("VendorRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceDateUtc", "Fecha Emisión", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalAmount", "Total Facturado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PendingBalance", "Saldo Pendiente", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus CxP", "string", null, true, "center"),
        new BrowserColumnDto("SatStatus", "Estatus SAT", "string", null, true, "center"),
        new BrowserColumnDto("ExpenseCategory", "Categoría Gasto", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Proveedor o RFC", "text"),
        new BrowserFilterDto("Status", "Estatus CxP", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("SatStatus", "Estatus SAT", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ComprobanteFiscalProveedores_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "validacion-facturas-proveedor",
        Title = "Mesa de Validación Fiscal y Lista Negra EFOS (Art. 69-B)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("VendorRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT CFDI 4.0", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceDateUtc", "Fecha Factura", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("SatStatus", "Validación Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("RequiresDualApproval", "Doble Autorización", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, RFC o UUID", "text"),
        new BrowserFilterDto("SatStatus", "Estatus Fiscal", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AutorizacionFacturaProveedor_Validacion_Grid"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizacion-pagos-cxp",
        Title = "Mesa de Autorización y Programación de Pagos a Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PendingBalance", "Saldo por Pagar", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("RequiresDualApproval", "Dual (> $30k)", "boolean", null, true, "center"),
        new BrowserColumnDto("IsPaymentAuthorized", "Autorizado", "boolean", null, true, "center"),
        new BrowserColumnDto("AuthorizedByUser", "Autorizado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Factura o Proveedor", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AutorizacionFacturaProveedor_Grid_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "neteo-cliente-proveedor-monitor",
        Title = "Monitor de Compensaciones Mercantiles y Neteo Cliente-Proveedor",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Neteo", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente (CxC)", "string", null, true),
        new BrowserColumnDto("VendorName", "Proveedor (CxP)", "string", null, true),
        new BrowserColumnDto("CustomerInvoiceFolio", "Factura Cliente", "string", null, true, "center"),
        new BrowserColumnDto("VendorInvoiceFolio", "Factura Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("AmountNeteado", "Monto Compensado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AgreementReference", "Convenio Firmado", "string", null, true, "center"),
        new BrowserColumnDto("AppliedByUser", "Aplicado Por", "string", null, true, "center"),
        new BrowserColumnDto("AppliedAtUtc", "Fecha Aplicación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Folio o Entidad", "text"),
        new BrowserFilterDto("Status", "Estatus Neteo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Neteo_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-facturas-cxp",
        Title = "Reporte Integral de Cuentas por Pagar e Insumos Operativos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("ExpenseCategory", "Concepto de Insumo", "string", null, true, "center"),
        new BrowserColumnDto("DueDateUtc", "Fecha Límite Pago", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalAmount", "Total Facturado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PendingBalance", "Saldo Pendiente", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Factura o Proveedor", "text"),
        new BrowserFilterDto("ExpenseCategory", "Categoría Insumo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ComprobanteFiscalProveedores_Select_13"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-polizas-existentes",
        Title = "Catálogo Maestro de Pólizas Contables (Ingreso, Egreso, Diario)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Póliza", "string", null, true, "center"),
        new BrowserColumnDto("Series", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("EntryType", "Tipo Póliza", "string", null, true, "center"),
        new BrowserColumnDto("EntryDateUtc", "Fecha Póliza", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Periodo", "number", null, true, "center"),
        new BrowserColumnDto("Concept", "Concepto General", "string", null, true),
        new BrowserColumnDto("TotalDebits", "Total Cargos", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalCredits", "Total Abonos", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsBalanced", "¿Cuadrada?", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Póliza", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Concepto o Beneficiario", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "number", DefaultValue: DateTime.UtcNow.Year),
        new BrowserFilterDto("FiscalMonth", "Mes Contable", "number", DefaultValue: DateTime.UtcNow.Month),
        new BrowserFilterDto("EntryType", "Tipo de Póliza", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("Status", "Estatus Póliza", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ContabilidadPoliza_Muestra_6"
        );
    }
}
