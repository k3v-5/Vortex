using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart16
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "paises-sat-grid",
        Title = "Catálogo Maestro de Países SAT / ISO 3166-1",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código ISO-3", "string", null, true, "center"),
        new BrowserColumnDto("Iso2Code", "Código ISO-2", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre del País", "string", null, true, "left"),
        new BrowserColumnDto("Continent", "Continente", "string", null, true, "center"),
        new BrowserColumnDto("PhonePrefix", "Prefijo Telefónico", "string", null, true, "center"),
        new BrowserColumnDto("CurrencyCode", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre de País", "text")
        }
        },
        storedProcedure: "stp_Paises_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "estados-provincias-grid",
        Title = "Entidades Federativas y Provincias SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SatStateCode", "Clave SAT", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre del Estado", "string", null, true, "left"),
        new BrowserColumnDto("CountryCode", "País", "string", null, true, "center"),
        new BrowserColumnDto("NissanCode", "Clave Nissan", "string", null, true, "center"),
        new BrowserColumnDto("CapitalCity", "Capital", "string", null, true, "left"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Clave SAT o Nombre", "text")
        }
        },
        storedProcedure: "stp_Estados_SelectFiltros"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturas-activos-grid",
        Title = "Pólizas y Facturas de Compra de Activos Informáticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Razón Social Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmountMxn", "Monto Total MXN", "currency", null, true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("PurchaseDate", "Fecha Compra", "date", null, true, "center"),
        new BrowserColumnDto("DepreciationYears", "Años Depreciación", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, RFC o Proveedor", "text")
        }
        },
        storedProcedure: "stp_FacturaActivo_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conceptos-comprobante-fiscal-grid",
        Title = "Catálogo de Conceptos de Comprobante Fiscal SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ConceptCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("SatClaveProdServ", "Clave Prod/Serv", "string", null, true, "center"),
        new BrowserColumnDto("SatClaveUnidad", "Unidad SAT", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Concepto", "string", null, true, "left"),
        new BrowserColumnDto("DefaultUnitPriceMxn", "Precio Base ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("DefaultVatRate", "Tasa IVA", "number", "0.00%", true, "right"),
        new BrowserColumnDto("AppliesToFreight", "Aplica Flete", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Clave SAT", "text")
        }
        },
        storedProcedure: "stp_FiscalVoucherConcepts_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "xml-cfdi-audits-grid",
        Title = "Auditoría de XML CFDI 4.0 y Respuestas de PAC",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Uuid", "UUID Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio ERP", "string", null, true, "center"),
        new BrowserColumnDto("CfdiType", "Tipo CFDI", "string", null, true, "center"),
        new BrowserColumnDto("IssuerRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("ReceiverRfc", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmountMxn", "Monto Total ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("PacRfc", "RFC PAC", "string", null, true, "center"),
        new BrowserColumnDto("SatStatus", "Estatus SAT", "string", null, true, "center"),
        new BrowserColumnDto("HasValidDigitalStamp", "Sello Válido", "boolean", null, true, "center"),
        new BrowserColumnDto("HasValidXmlSchema", "Esquema Válido", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "UUID, RFC o Folio", "text"),
        new BrowserFilterDto("status", "Estatus SAT", "select", "status-cfdi-sat")
        }
        },
        storedProcedure: "stp_XmlCfdiAuditRecords_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dealer-client-relationships-grid",
        Title = "Relaciones Distribuidor - Clientes Beneficiarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DealerName", "Distribuidor", "string", null, true, "left"),
        new BrowserColumnDto("ClientName", "Cliente Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("ClientRfc", "RFC Cliente", "string", null, true, "center"),
        new BrowserColumnDto("RelationshipType", "Tipo Relación", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cliente o RFC", "text")
        }
        },
        storedProcedure: "stp_DealerClientRelationships_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "commercial-agreements-grid",
        Title = "Convenios Comerciales y Tarifas Pactadas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("AgreedBaseRateMxn", "Tarifa Base ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("AgreedDieselSurchargePercentage", "Sobrecargo Diésel %", "number", "0.00%", true, "right"),
        new BrowserColumnDto("EffectiveStartDateUtc", "Vigencia Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EffectiveEndDateUtc", "Vigencia Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cliente", "text")
        }
        },
        storedProcedure: "stp_CommercialAgreementPricings_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "invoice-po-links-grid",
        Title = "Vinculación y Conciliación Factura - Orden de Compra",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SupplierInvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("PurchaseOrderFolio", "Folio OC", "string", null, true, "center"),
        new BrowserColumnDto("LinkedAmountMxn", "Importe Vinculado ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("InvoiceTotalMxn", "Total Factura ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PendingBalanceMxn", "Saldo Pendiente ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LinkStatus", "Estatus Conciliación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio Factura, UUID u OC", "text"),
        new BrowserFilterDto("status", "Estatus", "select", "status-vinculacion-factura-oc")
        }
        },
        storedProcedure: "stp_InvoicePurchaseOrderLinks_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "financial-cutoffs-grid",
        Title = "Cortes Financieros de Facturación y Cobranza",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CutoffFolio", "Folio Corte", "string", null, true, "center"),
        new BrowserColumnDto("CutoffDateUtc", "Fecha Corte", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("CutoffType", "Tipo Corte", "string", null, true, "center"),
        new BrowserColumnDto("PeriodYear", "Año Período", "number", null, true, "center"),
        new BrowserColumnDto("TotalOrdersCount", "Total Órdenes/Viajes", "number", null, true, "right"),
        new BrowserColumnDto("TotalBilledMxn", "Total Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCollectedMxn", "Total Cobrado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PendingBalanceMxn", "Saldo Pendiente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedBy", "Aprobado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Tipo Corte", "text"),
        new BrowserFilterDto("cutoffType", "Tipo de Corte", "text")
        }
        },
        storedProcedure: "stp_FinancialBillingCutoffs_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "logistics-aging-balances-grid",
        Title = "Antigüedad de Saldos de Facturación de Logística",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceDateUtc", "Fecha Factura", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DueDateUtc", "Fecha Vencimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalAmountMxn", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentBalanceMxn", "Saldo Actual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DaysOverdue", "Días Vencidos", "number", null, true, "right"),
        new BrowserColumnDto("AgingBucket", "Rango Antigüedad", "string", null, true, "center"),
        new BrowserColumnDto("LastPaymentDateUtc", "Último Abono", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cliente, Folio o UUID", "text"),
        new BrowserFilterDto("agingBucket", "Rango Antigüedad", "text")
        }
        },
        storedProcedure: "stp_LogisticsAgingBalances_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizar-convenios-grid",
        Title = "Mesa de Autorización Comercial y Precios de Convenios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("AgreedFreightRateMxn", "Tarifa Flete", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TargetProfitMarginPercentage", "% Margen Estimado", "number", "0.00%", true, "right"),
        new BrowserColumnDto("ApprovalLevelRequired", "Nivel Requerido", "string", null, true, "center"),
        new BrowserColumnDto("Decision", "Decisión", "string", null, true, "center"),
        new BrowserColumnDto("ReviewerUserName", "Revisor", "string", null, true, "left"),
        new BrowserColumnDto("DecidedAtUtc", "Fecha Resolución", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cliente", "text"),
        new BrowserFilterDto("decision", "Decisión", "text")
        }
        },
        storedProcedure: "stp_CommercialAgreementApprovals_Browse_v1"
        );
    }
}
