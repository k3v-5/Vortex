using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "clientes",
        Title = "Catálogo de Clientes Comerciales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Razon", "Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("Alias", "Nombre Comercial", "string", null, true, "left"),
        new BrowserColumnDto("Telefono", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("EdoMun", "Estado / Municipio", "string", null, true, "left"),
        new BrowserColumnDto("CtaCliente", "Cuenta Contable", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Filtro General", "text"),
        new BrowserFilterDto("Frfc", "RFC", "text"),
        new BrowserFilterDto("C", "Tipo C", "hidden", DefaultValue: ""),
        new BrowserFilterDto("P", "Tipo P", "hidden", DefaultValue: ""),
        new BrowserFilterDto("A", "Tipo A", "hidden", DefaultValue: ""),
        new BrowserFilterDto("AT", "Tipo AT", "hidden", DefaultValue: ""),
        new BrowserFilterDto("AL", "Tipo AL", "hidden", DefaultValue: ""),
        new BrowserFilterDto("FiltroTipoBeneficiario", "Tipo Beneficiario", "hidden", DefaultValue: "C"),
        new BrowserFilterDto("DeudorDiverso", "Deudor Diverso", "hidden", DefaultValue: false)
        }
        },
        storedProcedure: "stp_Beneficiarios_Filtra9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-facturacion",
        Title = "Reporte de Facturación CFDI 4.0",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "Folio Fiscal (UUID)", "string", null, true, "center"),
        new BrowserColumnDto("Cliente", "Receptor / Cliente", "string", null, true, "left"),
        new BrowserColumnDto("Subtotal", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxIvaAmount", "IVA Trasladado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RetentionIvaAmount", "Retención 4%", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Total", "Total General", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("IssueDateUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda (Folio / UUID / RFC)", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: ""),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_ReporteLiberarFacturas_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-complementos-pago-sat",
        Title = "Monitor de Complementos de Pago SAT REP 2.0",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Complemento", "string", null, true, "center"),
        new BrowserColumnDto("PaymentDateUtc", "Fecha Pago", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ClientBusinessName", "Cliente Receptor", "string", null, true, "left"),
        new BrowserColumnDto("ClientRfc", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("TotalPaidAmount", "Total Pagado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaymentForm", "Forma Pago SAT", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus SAT", "string", null, true, "center"),
        new BrowserColumnDto("SatUuid", "Folio Fiscal (UUID)", "string", null, true, "center"),
        new BrowserColumnDto("StampedAtUtc", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus SAT", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ClientRfc", "RFC Receptor", "text")
        }
        },
        storedProcedure: "stp_ComplementoPago_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cartera-clientes-credito",
        Title = "Cartera de Clientes y Líneas de Crédito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CustomerCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("CreditLimit", "Límite Crédito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CreditDays", "Días Crédito", "number", null, true, "center"),
        new BrowserColumnDto("CurrentBalance", "Saldo Deudor", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AvailableCredit", "Crédito Disponible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsCreditBlocked", "Bloqueado", "boolean", null, true, "center"),
        new BrowserColumnDto("CreditBlockReason", "Motivo Bloqueo", "string", null, true, "left"),
        new BrowserColumnDto("CustomerType", "Tipo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("IsCreditBlocked", "Bloqueo de Crédito", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("CustomerType", "Tipo Cliente", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CarteraClientes_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "aplicacion-cobranza-depositos",
        Title = "Aplicación de Cobranza y Recibos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ApplicationFolio", "Folio Recibo", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("InvoiceFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("PaymentDateUtc", "Fecha Cobro", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("PreviousBalance", "Saldo Anterior", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AmountApplied", "Importe Aplicado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalance", "Saldo Insoluto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("InstallmentNumber", "No. Parcialidad", "number", null, true, "center"),
        new BrowserColumnDto("PaymentMethodSat", "Forma Pago", "string", null, true, "center"),
        new BrowserColumnDto("ReferenceOrTrackingKey", "Referencia / SPEI", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("PaymentMethodSat", "Forma Pago", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_ComprobantesFiscales_Depositos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-custodias-patrimoniales",
        Title = "Misiones de Custodia Satelital y Patrulla Armada",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Misión", "string", null, true, "center"),
        new BrowserColumnDto("OrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("TractorEconomicNumber", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("EscortType", "Tipo Custodia", "string", null, true, "center"),
        new BrowserColumnDto("HighRiskCorridorName", "Corredor de Riesgo", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledStartUtc", "Inicio Programado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("CheckpointsReportedCount", "Checkpoints", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Misión", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus Misión", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("EscortType", "Modalidad Custodia", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_Custodias_Monitor_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-facturas-proveedores-cxp",
        Title = "Monitor de Facturas de Proveedores CxP (CFDI 4.0 / e_ComprobanteFiscalProveedores)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceNumber", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Razón Social Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("IssueDateUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Subtotal", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatRetentionAmount", "Ret. IVA (4%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Factura", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentBalance", "Saldo Insoluto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("DueDateUtc", "Fecha Vencimiento", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("VendorRfc", "RFC Proveedor", "text")
        }
        },
        storedProcedure: "stp_ComprobanteFiscalProveedores_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "programacion-pagos-proveedores",
        Title = "Programación y Dispersión Bancaria a Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BatchFolio", "Lote Dispersión", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledDateUtc", "Fecha Programada", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BankAccountAlias", "Cuenta Bancaria", "string", null, true, "left"),
        new BrowserColumnDto("TotalInvoicesCount", "No. Facturas", "number", null, true, "center"),
        new BrowserColumnDto("TotalVendorsCount", "No. Proveedores", "number", null, true, "center"),
        new BrowserColumnDto("TotalDisbursementAmountMxn", "Monto Dispersión", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Lote", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizador", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("BankAccountAlias", "Cuenta Bancaria", "text")
        }
        },
        storedProcedure: "stp_ProgramacionPagos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "prefacturas-portal-proveedores",
        Title = "Pre-Facturación XML/PDF y Validación Fiscal de Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Pre-Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("Uuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("FolioFactura", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceDateUtc", "Fecha Factura", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Subtotal", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxAmount", "IVA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Total", "Total Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Validación", "string", null, true, "center"),
        new BrowserColumnDto("ValidationMessage", "Resultado Validación SAT / 3-Way", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Currency", "Moneda", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PreFacturasProveedor_Browser_v1"
        );
    }
}
