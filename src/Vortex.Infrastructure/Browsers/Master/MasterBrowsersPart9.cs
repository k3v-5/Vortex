using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "programacion-tareas-grid",
        Title = "Programación y Asignación de Tareas a Mecánicos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AssignmentFolio", "Folio Asignación", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("AssignedTechnician", "Mecánico", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledDateUtc", "Fecha Programada", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ActualLaborHours", "Horas Reales", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("TechnicianNotes", "Notas", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Unidad", "text")
        }
        },
        storedProcedure: "stp_ProgramacionTareas_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ajuste-anual-isr-grid",
        Title = "Auditoría de Ajuste Anual de ISR (Art. 97 LISR)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AdjustmentFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Emp", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Nombre Empleado", "string", null, true, "left"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("TotalTaxableEarningsMxn", "Ingresos Gravados ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalIsrWithheldDuringYearMxn", "ISR Retenido ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("CalculatedAnnualIsrMxn", "ISR Anual ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("BalanceInFavorMxn", "Saldo a Favor ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("BalancePayableMxn", "Saldo a Cargo ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Empleado o RFC", "text"),
        new BrowserFilterDto("ejercicio", "Ejercicio", "text")
        }
        },
        storedProcedure: "stp_AnnualTaxAdjustmentRecords_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "generic-layouts-master-grid",
        Title = "Catálogo de Layouts Genéricos Parametrizados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("LayoutCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Layout", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("TargetEntity", "Entidad Destino", "string", null, true, "center"),
        new BrowserColumnDto("FileFormat", "Formato", "string", null, true, "center"),
        new BrowserColumnDto("Delimiter", "Delimitador", "string", null, true, "center"),
        new BrowserColumnDto("TotalFieldsConfigured", "Columnas", "number", null, true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text")
        }
        },
        storedProcedure: "stp_GenericLayoutMasters_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "impuestos-tasas-fiscales-grid",
        Title = "Catálogo Maestro de Impuestos y Retenciones Fiscales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TaxCode", "Código Impuesto", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre", "string", null, true, "left"),
        new BrowserColumnDto("TaxType", "Tipo Impuesto", "string", null, true, "center"),
        new BrowserColumnDto("SatTaxCode", "Código SAT", "string", null, true, "center"),
        new BrowserColumnDto("RatePercentage", "Tasa (%)", "number", "0.00%", true, "right"),
        new BrowserColumnDto("AppliesToFreight", "Aplica a Flete", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text")
        }
        },
        storedProcedure: "stp_FiscalTaxMasters_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "distribuidores-automotrices-grid",
        Title = "Red de Distribuidores y Concesionarios Automotrices",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DealerCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Concesionario", "string", null, true, "left"),
        new BrowserColumnDto("CommercialBrand", "Marca Comercial", "string", null, true, "center"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true, "center"),
        new BrowserColumnDto("PostalCode", "C.P.", "string", null, true, "center"),
        new BrowserColumnDto("AssignedTransitUnitsCount", "Unidades en Tránsito", "number", null, true, "right"),
        new BrowserColumnDto("ActivePlacementsCount", "Colocaciones Activas", "number", null, true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Marca", "text"),
        new BrowserFilterDto("brand", "Marca", "text")
        }
        },
        storedProcedure: "stp_AutomotiveDealers_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "massive-payment-disbursements-grid",
        Title = "Dispersión Masiva y Confirmación Bancaria",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DisbursementFolio", "Folio Dispersión", "string", null, true, "center"),
        new BrowserColumnDto("BankingReference", "Referencia Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("TotalDisbursedMxn", "Total Dispersado ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DisbursementDateUtc", "Fecha Dispersión", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ExecutedBy", "Tesorero / Ejecutor", "string", null, true, "left"),
        new BrowserColumnDto("BankConfirmationSlip", "Comprobante", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Referencia", "text")
        }
        },
        storedProcedure: "stp_MassivePaymentDisbursements_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "goods-receipt-confirmations-grid",
        Title = "Confirmación de Recepción Física en Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReceiptFolio", "Folio Recepción", "string", null, true, "center"),
        new BrowserColumnDto("PurchaseOrderFolio", "Folio OC", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true, "left"),
        new BrowserColumnDto("ReceiverName", "Receptor", "string", null, true, "left"),
        new BrowserColumnDto("ReceiptDateUtc", "Fecha Recepción", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("HasDiscrepancy", "Discrepancia", "boolean", null, true, "center"),
        new BrowserColumnDto("IsLiberated", "Liberado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio Recepción u OC", "text"),
        new BrowserFilterDto("hasDiscrepancy", "Tiene Discrepancia", "boolean")
        }
        },
        storedProcedure: "stp_GoodsReceiptConfirmations_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "sap-concepts-grid",
        Title = "Catálogo de Conceptos Contables SAP / ERP",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ConceptCode", "Código Concepto", "string", null, true, "center"),
        new BrowserColumnDto("ConceptName", "Nombre Concepto", "string", null, true, "left"),
        new BrowserColumnDto("SapAccountCode", "Cuenta Mayor SAP", "string", null, true, "center"),
        new BrowserColumnDto("AccountType", "Tipo Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("CostCenterSapCode", "Centro de Costos SAP", "string", null, true, "center"),
        new BrowserColumnDto("TaxIndicatorSap", "Indicador Impuestos", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Cuenta SAP", "text"),
        new BrowserFilterDto("accountType", "Tipo de Cuenta", "text")
        }
        },
        storedProcedure: "stp_SapAccountConcepts_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "in-process-vouchers-grid",
        Title = "Pólizas Contables en Proceso",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Póliza", "string", null, true, "center"),
        new BrowserColumnDto("VoucherType", "Tipo Póliza", "string", null, true, "center"),
        new BrowserColumnDto("VoucherDateUtc", "Fecha Póliza", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ConceptDescription", "Concepto General", "string", null, true, "left"),
        new BrowserColumnDto("TotalDebitMxn", "Total Cargo MXN", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCreditMxn", "Total Abono MXN", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsBalanced", "Cuadrada", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CreatedBy", "Creado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Concepto", "text"),
        new BrowserFilterDto("status", "Estatus Póliza", "text")
        }
        },
        storedProcedure: "stp_InProcessAccountingVouchers_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "corporate-budgets-grid",
        Title = "Presupuesto Contable Corporativo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("AccountCode", "Cuenta Contable", "string", null, true, "center"),
        new BrowserColumnDto("CostCenterCode", "Centro de Costos", "string", null, true, "center"),
        new BrowserColumnDto("AllocatedBudgetMxn", "Presupuesto Asignado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ExecutedBudgetMxn", "Presupuesto Ejercido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBudgetMxn", "Presupuesto Disponible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VariancePercentage", "% Variación", "number", "0.00%", true, "right"),
        new BrowserColumnDto("Notes", "Observaciones", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cuenta o Centro Costo", "text"),
        new BrowserFilterDto("fiscalYear", "Ejercicio Fiscal", "number")
        }
        },
        storedProcedure: "stp_CorporateBudgets_Browse_v1"
        );
    }
}
