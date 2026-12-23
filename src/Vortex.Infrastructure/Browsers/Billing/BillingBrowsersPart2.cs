using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-cuentas-sat",
        Title = "Catálogo de Cuentas Contables y Códigos Agrupadores SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("AccountName", "Nombre de la Cuenta", "string", null, true, "left"),
        new BrowserColumnDto("SatGroupingCode", "Cód. Agrupador SAT", "string", null, true, "center"),
        new BrowserColumnDto("AccountLevel", "Nivel", "number", null, true, "center"),
        new BrowserColumnDto("Nature", "Naturaleza", "string", null, true, "center"),
        new BrowserColumnDto("IsAffectable", "Afectable", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Nature", "Naturaleza", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("AccountLevel", "Nivel", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_Cuentas_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "balanza-comprobacion-sat",
        Title = "Balanzas de Comprobación Mensual SAT (Anexo 24)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("BalanceType", "Tipo Balanza", "string", null, true, "center"),
        new BrowserColumnDto("TotalPeriodDebit", "Total Debe ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalPeriodCredit", "Total Haber ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalEndingDebit", "Saldo Final Debe ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalEndingCredit", "Saldo Final Haber ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus SAT", "string", null, true, "center"),
        new BrowserColumnDto("DeliveryDateUtc", "Fecha Generación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "select", DefaultValue: "2026"),
        new BrowserFilterDto("FiscalMonth", "Mes", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_Balanza_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "polizas-contables-periodo",
        Title = "Pólizas Contables con Soporte Fiscal CFDI / SPEI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Póliza", "string", null, true, "center"),
        new BrowserColumnDto("VoucherType", "Tipo Póliza", "string", null, true, "center"),
        new BrowserColumnDto("AccountingDateUtc", "Fecha Contable", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Concept", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("TotalDebit", "Total Debe ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalCredit", "Total Haber ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("IsBalanced", "Cuadrada", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ReferenceOrigin", "Origen Módulo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("VoucherType", "Tipo Póliza", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_Poliza_Encabezado_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-fiscal-erp-sat",
        Title = "Conciliación Fiscal Integral ERP vs Metadatos SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("Direction", "Sentido", "string", null, true, "center"),
        new BrowserColumnDto("TotalSatRecords", "Reg. SAT", "number", null, true, "center"),
        new BrowserColumnDto("TotalErpRecords", "Reg. ERP", "number", null, true, "center"),
        new BrowserColumnDto("MatchedRecordsCount", "Conciliados", "number", null, true, "center"),
        new BrowserColumnDto("DiscrepanciesCount", "Discrepancias", "number", null, true, "center"),
        new BrowserColumnDto("CriticalRiskCount", "Riesgo Crítico", "number", null, true, "center"),
        new BrowserColumnDto("TotalAmountSat", "Total SAT ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalAmountErp", "Total ERP ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("NetDiscrepancyAmount", "Diferencia ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("OverallRiskLevel", "Nivel Riesgo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "select", DefaultValue: "2026"),
        new BrowserFilterDto("FiscalMonth", "Mes", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Direction", "Sentido", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("OverallRiskLevel", "Nivel Riesgo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Fiscal_Conciliacion_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "listas-negras-sat-69b",
        Title = "Listas Negras del SAT - EFOS / EDOS (Art. 69 y 69-B CFF)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("ListType", "Supuesto Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("TaxpayerSituation", "Situación Jurídica", "string", null, true, "center"),
        new BrowserColumnDto("OfficialNoticeNumberPresumed", "Oficio Presunción", "string", null, true, "center"),
        new BrowserColumnDto("OfficialNoticeNumberDefinitive", "Oficio Definitivo", "string", null, true, "center"),
        new BrowserColumnDto("DofPublicationDateUtc", "Publicación DOF", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("IsActiveRisk", "Riesgo Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "RFC o Razón Social", "text"),
        new BrowserFilterDto("ListType", "Tipo Lista", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("TaxpayerSituation", "Situación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Sat_ListasNegras_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-preliminar-diot-sat",
        Title = "Declaración Informativa de Operaciones con Terceros (DIOT SAT)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("VendorType", "Tipo Tercero", "string", null, true, "center"),
        new BrowserColumnDto("OperationType", "Tipo Operación", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorBusinessName", "Razón Social Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("BaseAmount16Vat", "Base 16% ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaidVat16Amount", "IVA 16% ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RetainedVatAmount", "IVA Retenido ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDisbursedPaymentAmount", "Total Pagado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsIncludedInOfficialDeclarationFile", "Declarado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por RFC o Razón Social", "text"),
        new BrowserFilterDto("year", "Año Fiscal", "select", DefaultValue: "2026"),
        new BrowserFilterDto("month", "Mes Fiscal", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReportePreeliminarDIOT_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-contrarecibos-facturas",
        Title = "Catálogo y Detalle de Contra-Recibos con Facturas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ContraReceiptFolio", "Folio Contra-Recibo", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorBusinessName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ReceptionDateUtc", "Fecha Recepción", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ScheduledPaymentDateUtc", "Fecha Pago Programado", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatTransferred16Amount", "IVA 16% ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceRemainingAmount", "Saldo Pendiente ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, RFC o Proveedor", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ContraReciboFactura_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-notificaciones-clientes",
        Title = "Minutas y Seguimiento de Notificaciones Formales a Clientes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Minuta", "string", null, true, "center"),
        new BrowserColumnDto("IncidentFolio", "Folio Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerContactName", "Contacto Cliente", "string", null, true, "left"),
        new BrowserColumnDto("NotificationChannel", "Canal Notificación", "string", null, true, "center"),
        new BrowserColumnDto("OriginalEtaUtc", "ETA Original", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("RescheduledEtaUtc", "ETA Reprogramada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("AcknowledgedByCustomer", "Acuse Recibido", "boolean", null, true, "center"),
        new BrowserColumnDto("CustomerAcceptedException", "Excepción Aceptada", "boolean", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Envío", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o Contacto", "text"),
        new BrowserFilterDto("AcknowledgedByCustomer", "Acuse Cliente", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReportarIncidenciasCliente_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-planes-telefonia",
        Title = "Catálogo de Planes Tarifarios y Datos Móviles",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PlanName", "Nombre del Plan", "string", null, true, "left"),
        new BrowserColumnDto("IncludedDataGigabytes", "Datos Incluidos", "string", null, true, "center"),
        new BrowserColumnDto("IncludedMinutesAllCarriers", "Minutos Voz", "string", null, true, "center"),
        new BrowserColumnDto("IncludedSms", "Mensajes SMS", "string", null, true, "center"),
        new BrowserColumnDto("MonthlyRentPrice", "Renta Mensual", "number", null, true, "right"),
        new BrowserColumnDto("IsUnlimitedSocialMedia", "Redes Ilimitadas", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Nombre", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Telefonia_PlanSelect"
        );
    }
}
