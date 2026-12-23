using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart20
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-invoice-part-relationships",
        DisplayName = "Refacciones Vinculadas a Factura",
        StoredProcedureName = "stp_InvoicePartRelationships_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PartName",
        CodeColumn = "PartCode",
        VisibleColumns = new[] { "Id", "SupplierInvoiceFolio", "PartCode", "PartName", "Quantity", "UnitCostMxn", "TotalCostMxn", "WarehouseCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-payment-scheduling-batches",
        DisplayName = "Lotes de Programación de Pagos",
        StoredProcedureName = "stp_PaymentSchedulingBatches_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BatchFolio",
        CodeColumn = "BankAccountNumber",
        VisibleColumns = new[] { "Id", "BatchFolio", "ScheduledPaymentDateUtc", "BankAccountNumber", "TotalBatchAmountMxn", "TotalItemsCount", "BatchStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-payment-scheduling-items",
        DisplayName = "Partidas Programadas de Pago",
        StoredProcedureName = "stp_PaymentSchedulingItems_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SupplierInvoiceFolio",
        CodeColumn = "SupplierName",
        VisibleColumns = new[] { "Id", "BatchId", "SupplierInvoiceFolio", "SupplierName", "ScheduledAmountMxn", "RemainingBalanceMxn", "PaymentMethodCode", "PaymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-massive-payment-disbursements",
        DisplayName = "Dispersiones Masivas de Pagos",
        StoredProcedureName = "stp_MassivePaymentDisbursements_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DisbursementFolio",
        CodeColumn = "BankingReference",
        VisibleColumns = new[] { "Id", "DisbursementFolio", "BatchId", "BankingReference", "TotalDisbursedMxn", "DisbursementDateUtc", "ExecutedBy" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-warehouse-purchase-requisitions",
        DisplayName = "Requisiciones de Compra de Almacén",
        StoredProcedureName = "stp_WarehousePurchaseRequisitions_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RequisitionFolio",
        CodeColumn = "DepartmentCode",
        VisibleColumns = new[] { "Id", "RequisitionFolio", "DepartmentCode", "RequestedBy", "RequiredDateUtc", "EstimatedCostMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-goods-receipt-confirmations",
        DisplayName = "Confirmaciones de Recepción en Almacén",
        StoredProcedureName = "stp_GoodsReceiptConfirmations_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReceiptFolio",
        CodeColumn = "PurchaseOrderFolio",
        VisibleColumns = new[] { "Id", "ReceiptFolio", "PurchaseOrderFolio", "WarehouseName", "ReceiverName", "ReceiptDateUtc", "HasDiscrepancy", "IsLiberated" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-sap-concepts",
        DisplayName = "Conceptos de Cuenta SAP/ERP",
        StoredProcedureName = "stp_SapAccountConcepts_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "SapAccountCode", "AccountType", "CostCenterSapCode", "TaxIndicatorSap", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-accounting-periods",
        DisplayName = "Períodos Contables Mensuales",
        StoredProcedureName = "stp_AccountingPeriods_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodName",
        CodeColumn = "PeriodMonth",
        VisibleColumns = new[] { "Id", "FiscalYear", "PeriodMonth", "PeriodName", "StartDateUtc", "EndDateUtc", "IsClosed", "AllowAdjustmentEntries" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-in-process-vouchers",
        DisplayName = "Pólizas Contables en Proceso",
        StoredProcedureName = "stp_InProcessAccountingVouchers_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VoucherFolio",
        CodeColumn = "VoucherType",
        VisibleColumns = new[] { "Id", "VoucherFolio", "VoucherType", "PeriodId", "VoucherDateUtc", "ConceptDescription", "TotalDebitMxn", "TotalCreditMxn", "IsBalanced", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-corporate-budgets",
        DisplayName = "Presupuesto Contable Corporativo",
        StoredProcedureName = "stp_CorporateBudgetPlanning_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AccountCode",
        CodeColumn = "CostCenterCode",
        VisibleColumns = new[] { "Id", "FiscalYear", "AccountId", "AccountCode", "CostCenterCode", "AllocatedBudgetMxn", "ExecutedBudgetMxn", "RemainingBudgetMxn", "VariancePercentage" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-inter-account-transfers",
        DisplayName = "Transferencias Interbancarias Cuenta a Cuenta",
        StoredProcedureName = "stp_InterAccountFundTransfers_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TransferFolio",
        CodeColumn = "BankingReference",
        VisibleColumns = new[] { "Id", "TransferFolio", "SourceAccountNumber", "DestinationAccountNumber", "TransferAmountMxn", "CurrencyCode", "TransferDateUtc", "BankingReference", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-logistics-aging-balances",
        DisplayName = "Antigüedad de Saldos de Logística",
        StoredProcedureName = "stp_LogisticsAgingBalanceItems_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "ClientId", "ClientName", "InvoiceFolio", "FiscalUuid", "InvoiceDateUtc", "DueDateUtc", "TotalAmountMxn", "CurrentBalanceMxn", "DaysOverdue", "AgingBucket" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-corporate-expense-cards",
        DisplayName = "Tarjetas Corporativas Operativas",
        StoredProcedureName = "stp_CorporateExpenseCards_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CardNumberMasked",
        CodeColumn = "BankOrVendorName",
        VisibleColumns = new[] { "Id", "CardNumberMasked", "BankOrVendorName", "CardType", "CreditLimitMxn", "CurrentBalanceMxn", "AssignedEmployeeName", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-expense-card-assignments",
        DisplayName = "Asignaciones de Tarjeta a Personal",
        StoredProcedureName = "stp_ExpenseCardAssignments_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "CardNumberMasked",
        VisibleColumns = new[] { "Id", "CardId", "CardNumberMasked", "EmployeeId", "EmployeeName", "AssignmentDateUtc", "AssignedBy", "DailySpendingLimitMxn", "IsPrimaryCard" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-grupo-empresa",
        DisplayName = "Tipos de Grupo Corporativo",
        StoredProcedureName = "stp_TipoGrupoEmpresa_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "GroupName",
        CodeColumn = "GroupCode",
        VisibleColumns = new[] { "Id", "GroupCode", "GroupName", "GroupType", "ShareData", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-grupo-empresa-2",
        DisplayName = "Consorcios y Filiales Corporativas",
        StoredProcedureName = "stp_TipoGrupoEmpresa2_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "GroupName",
        CodeColumn = "GroupType",
        VisibleColumns = new[] { "Id", "GroupName", "GroupType", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-empresa",
        DisplayName = "Catálogo de Parámetros de Empresa",
        StoredProcedureName = "stp_ParametrosEmpresa_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ParameterName",
        CodeColumn = "ParameterKey",
        VisibleColumns = new[] { "Id", "ParameterKey", "ParameterName", "ParameterValue", "Category", "DataType" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-base",
        DisplayName = "Parámetros de Base Operativa",
        StoredProcedureName = "stp_ParametrosBase_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ParameterName",
        CodeColumn = "ParameterKey",
        VisibleColumns = new[] { "Id", "BaseId", "ParameterKey", "ParameterName", "ParameterValue" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-departamentos",
        DisplayName = "Departamentos Corporativos",
        StoredProcedureName = "stp_Departamentos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "ManagerName", "CostCenterCode", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-area-trabajo",
        DisplayName = "Áreas de Trabajo Funcionales",
        StoredProcedureName = "stp_AreaTrabajo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios",
        DisplayName = "Convenios Comerciales de Flete",
        StoredProcedureName = "stp_Convenios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CustomerName", "AgreementType", "Currency", "CreditDays", "Status" },
        RequiresCompanyId = true
        });

    }
}
