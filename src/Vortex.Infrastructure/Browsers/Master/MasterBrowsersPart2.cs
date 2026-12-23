using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-autorizaciones-finiquito",
        Title = "Bandeja de Autorizaciones de Finiquitos y Vo.Bo. Legal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("NetSeveranceAmountToPay", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ApprovedByHR", "Aprobado RRHH", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedByLegal", "Vo.Bo. Jurídico", "string", null, true, "center"),
        new BrowserColumnDto("DisbursedByTreasury", "Dispersión Tesorería", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_FiniquitosAutorizaciones_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "confronta-retenciones-fonacot-infonavit",
        Title = "Confronta y Conciliación de Retenciones INFONAVIT / FONACOT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("FullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("CreditNumber", "No. Crédito", "string", null, true, "center"),
        new BrowserColumnDto("CreditType", "Institución / Tipo", "string", null, true, "center"),
        new BrowserColumnDto("DiscountType", "Modalidad Descuento", "string", null, true, "center"),
        new BrowserColumnDto("DiscountValue", "Factor / Cuota", "number", "0.0000", true, "right"),
        new BrowserColumnDto("CalculatedRetentionAmount", "Retención Mensual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDeductedToDate", "Acumulado Retenido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalance", "Saldo Insoluto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Crédito", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (No. Crédito, Empleado)", "text"),
        new BrowserFilterDto("creditType", "Tipo Crédito", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("status", "Estatus Retención", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ConfrontaFonacot_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "calendario-dias-festivos",
        Title = "Calendario Oficial de Días Festivos y Descanso Obligatorio (LFT Art. 74)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Año Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("HolidayDate", "Fecha Conmemorativa", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Name", "Nombre Festivo Oficial", "string", null, true, "left"),
        new BrowserColumnDto("Description", "Fundamento Legal / Detalle", "string", null, true, "left"),
        new BrowserColumnDto("IsMandatoryLftArt74", "Descanso LFT Art. 74", "boolean", null, true, "center"),
        new BrowserColumnDto("IsContractualUnionDay", "Día Contractual CCT", "boolean", null, true, "center"),
        new BrowserColumnDto("OvertimePremiumMultiplier", "Multiplicador Pago Festivo", "number", "0.0x", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("fiscalYear", "Año Fiscal", "select", DefaultValue: "2026")
        }
        },
        storedProcedure: "stp_CalendarioDiasFestivos_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "envio-recibos-liquidaciones",
        Title = "Mesa de Dispersión y Envío de Recibos de Liquidación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("NetPayableAmount", "Neto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EmailNotificationSent", "Enviado", "boolean", null, true, "center"),
        new BrowserColumnDto("EmailSentAtUtc", "Fecha Envío", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_EnvioReciboLiquidaciones_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "padron-permisionarios-monitor",
        Title = "Padrón Maestro de Permisionarios, Propietarios y Terceros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("TaxRegime", "Régimen Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("SctPermitType", "Tipo Permiso SCT", "string", null, true, "center"),
        new BrowserColumnDto("SctPermitNumber", "No. Permiso SCT", "string", null, true, "center"),
        new BrowserColumnDto("PhoneNumber", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("AllowsAdvances", "Admite Anticipos", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("LegalName", "Razón Social", "text"),
        new BrowserFilterDto("Rfc", "RFC", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Propietario_List_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dictamenes-sct-certificados",
        Title = "Certificados Oficiales SICT y Hologramas de Verificación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CertificateNumber", "No. Certificado SICT", "string", null, true, "center"),
        new BrowserColumnDto("SctStickerNumber", "Holograma Oficial", "string", null, true, "center"),
        new BrowserColumnDto("SctVerificationCenterNumber", "Centro UV Acreditado", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Emisión", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Fecha Expiración", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("CanCirculate", "Vigente y Conforme", "boolean", null, true, "center"),
        new BrowserColumnDto("InspectionSignatureSha256", "Sello Criptográfico Integridad", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("CertificateNumber", "No. Certificado", "text"),
        new BrowserFilterDto("SctStickerNumber", "Holograma", "text"),
        new BrowserFilterDto("UnitEconomicNumber", "Económico", "text")
        ]
        },
        storedProcedure: "stp_DictamenesSctCertificados_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "viaticos-revision-comprobantes",
        Title = "Mesa de Auditoría Operativa y Contable de Comprobantes de Viáticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AdvanceFolio", "Folio Anticipo", "string", null, true, "center"),
        new BrowserColumnDto("ExpenseConceptName", "Concepto Gasto", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("DocumentType", "Tipo Docto", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ExpenseDateUtc", "Fecha Gasto", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxAmount", "Impuestos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsDeductible", "Deducible SAT", "boolean", null, true, "center"),
        new BrowserColumnDto("OperationalVerificationStatus", "V°B° Operativo", "string", null, true, "center"),
        new BrowserColumnDto("AccountingVerificationStatus", "V°B° Contable", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("category", "Categoría", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("isDeductible", "Deducibilidad", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Viaticos_RevisionComprobantes_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "addendas-retail-masivas",
        Title = "Addendas Comerciales Retail Inyectadas (Walmart, Liverpool, Soriana, FEMSA)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("AddendaType", "Tipo Addenda", "string", null, true, "center"),
        new BrowserColumnDto("PurchaseOrderNumber", "Orden Compra", "string", null, true, "center"),
        new BrowserColumnDto("VendorGlnNumber", "GLN Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("DeliveryStoreOrCedisCode", "Tienda / Cedis", "string", null, true, "center"),
        new BrowserColumnDto("DockAppointmentNumber", "Cita Muelle", "string", null, true, "center"),
        new BrowserColumnDto("IsSchemaValid", "Validación XSD", "boolean", null, true, "center"),
        new BrowserColumnDto("IsInjectedToXml", "Inyectada en XML", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("addendaType", "Retailer", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AddendasRetailMasivas_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dictamenes-danios-scrap",
        Title = "Dictámenes Técnicos de Daño, Causa Raíz y Actas de Desecho",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DiagnosisFolio", "Folio Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitPlate", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("AffectedZone", "Zona Daño", "string", null, true, "center"),
        new BrowserColumnDto("DamageType", "Tipo de Daño", "string", null, true, "left"),
        new BrowserColumnDto("RootCause", "Causa Raíz", "string", null, true, "left"),
        new BrowserColumnDto("TechnicalVerdict", "Veredicto", "string", null, true, "center"),
        new BrowserColumnDto("ResidualCasqueValue", "Valor Casco ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TechnicianUsername", "Perito / Técnico", "string", null, true, "left"),
        new BrowserColumnDto("DestructionCertificateFolio", "Acta Destrucción", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Llanta o Causa", "text"),
        new BrowserFilterDto("verdict", "Veredicto", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TireDamageDiagnoses_Browse_v1"
        );
    }
}
