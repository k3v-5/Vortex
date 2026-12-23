using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-traspasos-cuentas-bancarias",
        Title = "Navegador de Traspasos Entre Cuentas (brwReporteTraspasosEntreCuentas)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransferFolio", "Folio Traspaso", "string", null, true, "center"),
        new BrowserColumnDto("TransferDate", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SourceAmount", "Monto Origen", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SourceCurrency", "Moneda Origen", "string", null, true, "center"),
        new BrowserColumnDto("TargetAmount", "Monto Destino", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TargetCurrency", "Moneda Destino", "string", null, true, "center"),
        new BrowserColumnDto("BankFee", "Comisión", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Reference", "Referencia", "string", null, true, "left"),
        new BrowserColumnDto("Concept", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("ConfirmedBy", "Confirmado Por", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_TraspasosCuentas_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-saldo-de-viaticos-a-convenio",
        Title = "Saldos de Viáticos y Gastos No Comprobados Convertidos a Convenio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true),
        new BrowserColumnDto("VoucherFolio", "Vale Origen", "string", null, true),
        new BrowserColumnDto("EmployeeName", "Operador / Empleado", "string", null, true),
        new BrowserColumnDto("OriginalUnverifiedBalance", "Saldo Original", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAgreementAmount", "Total Convenio", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalanceAmount", "Saldo Restante", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DeductionFrequency", "Frecuencia", "badge", null, true, "center"),
        new BrowserColumnDto("InstallmentAmount", "Parcialidad", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Convenio, Vale u Operador", "text")
        }
        },
        storedProcedure: "stp_SaldoDeViaticosaConvenio_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "compobacion-gastos-autoriza",
        Title = "Bandeja de Autorización Contable de Comprobaciones de Gastos (Nivel 1)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReceiptFolio", "Folio Comprobante", "string", null, true),
        new BrowserColumnDto("VoucherFolio", "Vale", "string", null, true),
        new BrowserColumnDto("EmployeeName", "Operador", "string", null, true),
        new BrowserColumnDto("DocumentType", "Tipo Docto", "badge", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("NetVerifiedAmount", "Neto Comprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AuthorizedByUser", "Autorizó", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Proveedor u Operador", "text")
        }
        },
        storedProcedure: "stp_ComprobacionGastosAutoriza_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "compobacion-gastos-autoriza-1",
        Title = "Bandeja de Segunda Firma y Auditoría Fiscal de Gastos (Nivel 2 Control Interno)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReceiptFolio", "Folio Comprobante", "string", null, true),
        new BrowserColumnDto("EmployeeName", "Operador", "string", null, true),
        new BrowserColumnDto("CfdiUuid", "UUID SAT", "string", null, true),
        new BrowserColumnDto("NetVerifiedAmount", "Neto Comprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AuthorizationTokenHmac", "Firma HMAC", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, UUID o Firma", "text")
        }
        },
        storedProcedure: "stp_ComprobacionGastosAutorizaNivel2_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "compobacion-gastos-autoriza-b1",
        Title = "Autorización de Comprobación de Gastos Fronterizos B1 (USD / EFS)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("VoucherFolio", "Folio Vale B1", "string", null, true),
        new BrowserColumnDto("EmployeeName", "Operador B1", "string", null, true),
        new BrowserColumnDto("DriverClassificationB1", "Clasificación B1", "badge", null, true, "center"),
        new BrowserColumnDto("CurrencyCodeB1", "Moneda", "badge", null, true, "center"),
        new BrowserColumnDto("EfsInvoiceNumber", "Invoice EFS", "string", null, true),
        new BrowserColumnDto("AdvancedAmount", "Anticipo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VerifiedAmount", "Comprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio B1, Operador o Invoice EFS", "text")
        }
        },
        storedProcedure: "stp_ComprobacionGastosAutorizaB1_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-balance-general",
        Title = "Balance General Contable y Comprobación de Ecuación Patrimonial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SectionClassification", "Clasificación", "badge", null, true, "center"),
        new BrowserColumnDto("SectionTitle", "Rubro de Balance", "string", null, true),
        new BrowserColumnDto("AccountCode", "Cuenta", "string", null, true),
        new BrowserColumnDto("AccountName", "Nombre Cuenta", "string", null, true),
        new BrowserColumnDto("CurrentBalance", "Saldo Actual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PreviousBalance", "Saldo Anterior", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VarianceAmount", "Diferencia", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cuenta o Rubro", "text"),
        new BrowserFilterDto("CutoffDate", "Fecha de Corte", "date")
        }
        },
        storedProcedure: "stp_CuentasBalanceGrl_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-balance-general-periodos",
        Title = "Comparativa Multi-Periodo de Balance General",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AccountCode", "Cuenta", "string", null, true),
        new BrowserColumnDto("AccountName", "Descripción de Cuenta", "string", null, true),
        new BrowserColumnDto("Period1Amount", "Trimestre 1", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Period2Amount", "Trimestre 2", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Period3Amount", "Trimestre 3", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Period4Amount", "Trimestre 4", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VariancePercentage", "Tendencia %", "percent", "0.00%", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cuenta Contable", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "number", DefaultValue: "2026")
        }
        },
        storedProcedure: "stp_BalanceGeneral_Periodos_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-detalle-de-auxiliar",
        Title = "Detalle Analítico de Movimientos en Auxiliar Contable",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("JournalEntryFolio", "Póliza", "string", null, true),
        new BrowserColumnDto("JournalEntryType", "Tipo", "badge", null, true, "center"),
        new BrowserColumnDto("EntryDate", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("AccountCode", "Cuenta", "string", null, true),
        new BrowserColumnDto("AccountName", "Nombre Cuenta", "string", null, true),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario / Tercero", "string", null, true),
        new BrowserColumnDto("Debit", "Cargos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Credit", "Abonos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RunningBalance", "Saldo Acumulado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Concept", "Concepto Contable", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Póliza, Cuenta o Beneficiario", "text")
        }
        },
        storedProcedure: "stp_Reporte_Auxiliar_Contable_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-agrupacion-conceptos-liquidados",
        Title = "Agrupación Analítica de Conceptos y Gastos Liquidados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ConceptCode", "Código", "string", null, true),
        new BrowserColumnDto("ConceptName", "Concepto de Liquidación", "string", null, true),
        new BrowserColumnDto("ExpenseCategory", "Categoría", "badge", null, true, "center"),
        new BrowserColumnDto("Amount", "Importe Acumulado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Divisa", "badge", null, true, "center"),
        new BrowserColumnDto("IsTaxDeductible", "Deducible SAT", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Concepto", "text"),
        new BrowserFilterDto("ExpenseCategory", "Categoría", "select")
        }
        },
        storedProcedure: "stp_TripSettlements_ExpenseConcepts_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-layout-tesoreria-nf",
        Title = "Control de Layouts de Dispersión Bancaria Tesorería NF",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("BatchFolio", "Lote Layout", "string", null, true),
        new BrowserColumnDto("BankName", "Banco Dispersor", "string", null, true),
        new BrowserColumnDto("LayoutFormat", "Formato Archivo", "badge", null, true, "center"),
        new BrowserColumnDto("TotalRecords", "Registros", "number", null, true, "center"),
        new BrowserColumnDto("TotalDispersedAmount", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Lote", "badge", null, true, "center"),
        new BrowserColumnDto("GeneratedBy", "Generó", "string", null, true),
        new BrowserColumnDto("GeneratedDateUtc", "Fecha Generación", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Lote o Banco", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_TripSettlements_NonFiscalLayouts_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autorizacion-liquidaciones",
        Title = "Bandeja de Autorización de Saldos Netos de Liquidación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Liquidación", "string"),
        new("PartnerName", "Socio", "string"),
        new("SettlementType", "Tipo", "string"),
        new("TotalFreightRevenue", "Fletes", "currency"),
        new("TotalDeductions", "Deducciones", "currency"),
        new("NetPayableAmount", "Saldo Autorizable", "currency"),
        new("Status", "Estado", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Status", "Estado", "select")
        }
        },
        storedProcedure: "stp_LiquidacionSocioAutorizacion_Select"
        );
    }
}
