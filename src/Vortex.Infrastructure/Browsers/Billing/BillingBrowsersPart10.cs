using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-timbrado-aguinaldo",
        Title = "Monitor y Auditoría de Timbrado CFDI 4.0 de Recibos de Aguinaldo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Nombre del Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("GrossBonusAmountFiscal", "Aguinaldo Bruto", "number", null, true, "right"),
        new BrowserColumnDto("ExemptAmountUmas", "Exento UMA", "number", null, true, "right"),
        new BrowserColumnDto("WithheldIsrAmount", "ISR Retenido", "number", null, true, "right"),
        new BrowserColumnDto("NetFiscalBonusPayable", "Neto Pagable", "number", null, true, "right"),
        new BrowserColumnDto("FiscalUuid", "Folio Fiscal UUID", "string", null, true, "center"),
        new BrowserColumnDto("PaymentStatus", "Estatus Timbrado", "string", null, true, "center"),
        new BrowserColumnDto("StampedAtUtc", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Empleado o UUID", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "select", DefaultValue: "2026")
        }
        },
        storedProcedure: "stp_AguinaldoReporteTimbrado_R20241217"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-finiquito-reporte-timbrado",
        Title = "Reporte de Timbrado Fiscal CFDI de Finiquitos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Finiquito", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("StampedAtUtc", "Fecha Timbrado", "date", null, true, "center"),
        new BrowserColumnDto("PacName", "PAC", "string", null, true, "left"),
        new BrowserColumnDto("GrossAmount", "Total Gravado/Exento", "number", null, true, "right"),
        new BrowserColumnDto("TotalDeductions", "Retención ISR", "number", null, true, "right"),
        new BrowserColumnDto("NetSettlementAmount", "Neto Pagado", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Trabajador o UUID", "text"),
        new BrowserFilterDto("isStamped", "Timbrado (1/0)", "text")
        }
        },
        storedProcedure: "stp_FiniquitoReporteTimbrado_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-prestamos-caja-ahorro",
        Title = "Reporte General de Cartera y Amortización de Préstamos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("LoanFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("LoanType", "Tipo Crédito", "string", null, true, "center"),
        new BrowserColumnDto("PrincipalAmount", "Monto Inicial", "number", null, true, "right"),
        new BrowserColumnDto("TotalAmountPayable", "Monto Total", "number", null, true, "right"),
        new BrowserColumnDto("TotalAmountPaid", "Amortizado", "number", null, true, "right"),
        new BrowserColumnDto("OutstandingBalance", "Saldo Insoluto", "number", null, true, "right"),
        new BrowserColumnDto("MaturityDate", "Vencimiento", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Trabajador o Folio", "text"),
        new BrowserFilterDto("loanType", "Tipo Préstamo", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReportePrestamosDeCajaDeAhorro_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-conciliacion-cfdi-gastos",
        Title = "Conciliación Fiscal de CFDI de Gastos Operativos y Viáticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReceiptFolio", "Folio Comprobación", "string", null, true),
        new BrowserColumnDto("VoucherFolio", "Vale Origen", "string", null, true),
        new BrowserColumnDto("EmployeeName", "Operador / Empleado", "string", null, true),
        new BrowserColumnDto("VendorRfc", "RFC Emisor", "string", null, true),
        new BrowserColumnDto("VendorName", "Proveedor Emisor", "string", null, true),
        new BrowserColumnDto("CfdiUuid", "UUID Fiscal SAT", "string", null, true),
        new BrowserColumnDto("MatchedKeywordCategory", "Clasificación Auto KW", "badge", null, true, "center"),
        new BrowserColumnDto("NetVerifiedAmount", "Importe Neto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, RFC, UUID o Empleado", "text")
        }
        },
        storedProcedure: "stp_ConciliacionCfdiGastos_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-balanza-fiscal",
        Title = "Balanza de Comprobación Fiscal SAT (Anexo 24)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AccountCode", "Cuenta Contable", "string", null, true),
        new BrowserColumnDto("AccountName", "Nombre de Cuenta", "string", null, true),
        new BrowserColumnDto("SatGroupingCode", "Código SAT", "badge", null, true, "center"),
        new BrowserColumnDto("InitialBalance", "Saldo Inicial", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDebits", "Cargos Periodo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCredits", "Abonos Periodo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FinalBalance", "Saldo Final", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cuenta o Código SAT", "text"),
        new BrowserFilterDto("FiscalYear", "Año Fiscal", "number", DefaultValue: "2026"),
        new BrowserFilterDto("FiscalMonth", "Mes", "number", DefaultValue: "10")
        }
        },
        storedProcedure: "stp_Reporte_BalanzaFiscal_select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-ptu-reporte-timbrado",
        Title = "Auditoría de Timbrado Fiscal SAT CFDI Nómina 1.2 de PTU",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FolioNumber", "Folio Interno", "string", null, true),
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true),
        new BrowserColumnDto("FiscalUuid", "Folio Fiscal UUID", "string", null, true),
        new BrowserColumnDto("StampedAtUtc", "Fecha Timbrado", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("GrossPtuPayable", "Total Gravado + Exento", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("WithheldIncomeTax", "ISR Retenido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SatStatus", "Estatus SAT", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "UUID o Trabajador", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number")
        }
        },
        storedProcedure: "stp_PTUReporteTimbrado_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-pricing-autoriza-cotizacion",
        Title = "Mesa de Aprobación de Márgenes y Cotizaciones de Pricing",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FolioNumber", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Empresa", "string", null, true),
        new BrowserColumnDto("BaseFreightCharge", "Tarifa Base", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EstimatedDieselCost", "Costo Diésel", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MarginPercentage", "Margen Propuesto", "number", "0.00'%'", true, "right"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("QuotationStatus", "Estatus Aprobación", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Empresa", "text"),
        new BrowserFilterDto("QuotationStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_PricingAutorizaCotizacion_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autorizar-convenio-venta",
        Title = "Mesa de Autorización de Convenios de Venta y Tarifas Comerciales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("AgreementTitle", "Título del Convenio", "string", null, true),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("AgreedFreightRate", "Tarifa Pactada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RateType", "Tipo Tarifa", "string", null, true, "center"),
        new BrowserColumnDto("RequiresCofeprisValidation", "COFEPRIS", "badge", null, true, "center"),
        new BrowserColumnDto("AgreementStatus", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("ValidFrom", "Inicio Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ValidTo", "Fin Vigencia", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Título o Cliente", "text"),
        new BrowserFilterDto("AgreementStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_AutorizarConvenioVenta_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-empresas-crm",
        Title = "Padrón Maestro de Empresas Clientes y Cuentas Prospecto CRM",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AccountCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("TaxIdRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Razón Social", "string", null, true),
        new BrowserColumnDto("TradeName", "Nombre Comercial", "string", null, true),
        new BrowserColumnDto("IndustryGiro", "Giro Comercial", "string", null, true),
        new BrowserColumnDto("CreditTermsDays", "Días Crédito", "number", null, true, "center"),
        new BrowserColumnDto("CreditLimitAmount", "Límite de Crédito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccountStatus", "Estatus Cuenta", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, RFC o Razón Social", "text"),
        new BrowserFilterDto("AccountStatus", "Estatus", "select"),
        new BrowserFilterDto("IndustryGiro", "Giro", "text")
        }
        },
        storedProcedure: "stp_EmpresasCRM_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-configuracion-beneficiario-cfdi",
        Title = "Configuración Fiscal y Parámetros CFDI 4.0 por Beneficiario",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TaxId", "RFC", "string"),
        new("LegalName", "Razón Social", "string"),
        new("FiscalRegimeCode", "Régimen Fiscal", "string"),
        new("ZipCode", "C.P. Fiscal", "string"),
        new("CfdiUseCode", "Uso de CFDI", "string"),
        new("RequiresWithholdingSat", "Aplica Retención", "boolean"),
        new("SatCompliance32DStatus", "Opinión 32-D", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FiscalRegimeCode", "Régimen Fiscal", "select"),
        new BrowserFilterDto("SatCompliance32DStatus", "Opinión 32-D", "select")
        }
        },
        storedProcedure: "stp_BeneficiarioConfiguracionCFDI_Select"
        );
    }
}
