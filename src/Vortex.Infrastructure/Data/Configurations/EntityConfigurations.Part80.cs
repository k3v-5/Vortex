using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class InvoicePartRelationshipConfiguration : IEntityTypeConfiguration<InvoicePartRelationship>
{
    public void Configure(EntityTypeBuilder<InvoicePartRelationship> entity)
    {
        entity.ToTable("InvoicePartRelationships", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SupplierInvoiceId, e.PartCode });
    }
}

internal sealed class PaymentSchedulingBatchConfiguration : IEntityTypeConfiguration<PaymentSchedulingBatch>
{
    public void Configure(EntityTypeBuilder<PaymentSchedulingBatch> entity)
    {
        entity.ToTable("PaymentSchedulingBatches", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class PaymentSchedulingItemConfiguration : IEntityTypeConfiguration<PaymentSchedulingItem>
{
    public void Configure(EntityTypeBuilder<PaymentSchedulingItem> entity)
    {
        entity.ToTable("PaymentSchedulingItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BatchId, e.SupplierInvoiceId });
    }
}

internal sealed class MassivePaymentDisbursementConfiguration : IEntityTypeConfiguration<MassivePaymentDisbursement>
{
    public void Configure(EntityTypeBuilder<MassivePaymentDisbursement> entity)
    {
        entity.ToTable("MassivePaymentDisbursements", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.DisbursementFolio }).IsUnique();
    }
}

internal sealed class WarehousePurchaseRequisitionConfiguration : IEntityTypeConfiguration<WarehousePurchaseRequisition>
{
    public void Configure(EntityTypeBuilder<WarehousePurchaseRequisition> entity)
    {
        entity.ToTable("WarehousePurchaseRequisitions", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionFolio }).IsUnique();
    }
}

internal sealed class GoodsReceiptConfirmationConfiguration : IEntityTypeConfiguration<GoodsReceiptConfirmation>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptConfirmation> entity)
    {
        entity.ToTable("GoodsReceiptConfirmations", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio }).IsUnique();
    }
}

internal sealed class SapAccountConceptConfiguration : IEntityTypeConfiguration<SapAccountConcept>
{
    public void Configure(EntityTypeBuilder<SapAccountConcept> entity)
    {
        entity.ToTable("SapAccountConcepts", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode }).IsUnique();
    }
}

internal sealed class ErpAccountingPeriodConfiguration : IEntityTypeConfiguration<ErpAccountingPeriod>
{
    public void Configure(EntityTypeBuilder<ErpAccountingPeriod> entity)
    {
        entity.ToTable("ErpAccountingPeriods", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodMonth }).IsUnique();
    }
}

internal sealed class InProcessAccountingVoucherConfiguration : IEntityTypeConfiguration<InProcessAccountingVoucher>
{
    public void Configure(EntityTypeBuilder<InProcessAccountingVoucher> entity)
    {
        entity.ToTable("InProcessAccountingVouchers", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio }).IsUnique();
    }
}

internal sealed class CorporateBudgetPlanningConfiguration : IEntityTypeConfiguration<CorporateBudgetPlanning>
{
    public void Configure(EntityTypeBuilder<CorporateBudgetPlanning> entity)
    {
        entity.ToTable("CorporateBudgetPlannings", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.AccountId });
    }
}

internal sealed class InterAccountFundTransferConfiguration : IEntityTypeConfiguration<InterAccountFundTransfer>
{
    public void Configure(EntityTypeBuilder<InterAccountFundTransfer> entity)
    {
        entity.ToTable("InterAccountFundTransfers", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TransferFolio }).IsUnique();
    }
}

internal sealed class FinancialBillingCutoffConfiguration : IEntityTypeConfiguration<FinancialBillingCutoff>
{
    public void Configure(EntityTypeBuilder<FinancialBillingCutoff> entity)
    {
        entity.ToTable("FinancialBillingCutoffs", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CutoffFolio }).IsUnique();
    }
}

internal sealed class LogisticsAgingBalanceItemConfiguration : IEntityTypeConfiguration<LogisticsAgingBalanceItem>
{
    public void Configure(EntityTypeBuilder<LogisticsAgingBalanceItem> entity)
    {
        entity.ToTable("LogisticsAgingBalanceItems", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId });
    }
}

internal sealed class CorporateExpenseCardConfiguration : IEntityTypeConfiguration<CorporateExpenseCard>
{
    public void Configure(EntityTypeBuilder<CorporateExpenseCard> entity)
    {
        entity.ToTable("CorporateExpenseCards", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CardNumberMasked });
    }
}

internal sealed class ExpenseCardAssignmentConfiguration : IEntityTypeConfiguration<ExpenseCardAssignment>
{
    public void Configure(EntityTypeBuilder<ExpenseCardAssignment> entity)
    {
        entity.ToTable("ExpenseCardAssignments", "Accounting");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CardId, e.EmployeeId });
    }
}

internal sealed class CorporateShareholderConfiguration : IEntityTypeConfiguration<CorporateShareholder>
{
    public void Configure(EntityTypeBuilder<CorporateShareholder> entity)
    {
        entity.ToTable("CorporateShareholders", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Rfc });
    }
}

internal sealed class CorporateCompanyGroupConfiguration : IEntityTypeConfiguration<CorporateCompanyGroup>
{
    public void Configure(EntityTypeBuilder<CorporateCompanyGroup> entity)
    {
        entity.ToTable("CorporateCompanyGroups", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.GroupCode });
    }
}

internal sealed class CompanyParameterSettingConfiguration : IEntityTypeConfiguration<CompanyParameterSetting>
{
    public void Configure(EntityTypeBuilder<CompanyParameterSetting> entity)
    {
        entity.ToTable("CompanyParameterSettings", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ParameterKey });
    }
}

internal sealed class OperatingBaseParameterConfiguration : IEntityTypeConfiguration<OperatingBaseParameter>
{
    public void Configure(EntityTypeBuilder<OperatingBaseParameter> entity)
    {
        entity.ToTable("OperatingBaseParameters", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BaseId, e.ParameterKey });
    }
}

internal sealed class OperatingBaseConfiguration : IEntityTypeConfiguration<OperatingBase>
{
    public void Configure(EntityTypeBuilder<OperatingBase> entity)
    {
        entity.ToTable("OperatingBases", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class CorporateDepartmentConfiguration : IEntityTypeConfiguration<CorporateDepartment>
{
    public void Configure(EntityTypeBuilder<CorporateDepartment> entity)
    {
        entity.ToTable("CorporateDepartments", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class CorporateJobPositionConfiguration : IEntityTypeConfiguration<CorporateJobPosition>
{
    public void Configure(EntityTypeBuilder<CorporateJobPosition> entity)
    {
        entity.ToTable("CorporateJobPositions", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.DepartmentId, e.Code });
    }
}

internal sealed class PersonnelRequisitionConfiguration : IEntityTypeConfiguration<PersonnelRequisition>
{
    public void Configure(EntityTypeBuilder<PersonnelRequisition> entity)
    {
        entity.ToTable("PersonnelRequisitions", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class RequisitionChecklistSectionConfiguration : IEntityTypeConfiguration<RequisitionChecklistSection>
{
    public void Configure(EntityTypeBuilder<RequisitionChecklistSection> entity)
    {
        entity.ToTable("RequisitionChecklistSections", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SectionCode });
    }
}

internal sealed class RequisitionChecklistItemConfiguration : IEntityTypeConfiguration<RequisitionChecklistItem>
{
    public void Configure(EntityTypeBuilder<RequisitionChecklistItem> entity)
    {
        entity.ToTable("RequisitionChecklistItems", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SectionId, e.ItemCode });
    }
}

internal sealed class PersonnelRequisitionDocumentEvidenceConfiguration : IEntityTypeConfiguration<PersonnelRequisitionDocumentEvidence>
{
    public void Configure(EntityTypeBuilder<PersonnelRequisitionDocumentEvidence> entity)
    {
        entity.ToTable("PersonnelRequisitionDocumentEvidences", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionId, e.ChecklistItemId });
    }
}

internal sealed class CommercialAgreementProductConfiguration : IEntityTypeConfiguration<CommercialAgreementProduct>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementProduct> entity)
    {
        entity.ToTable("CommercialAgreementProducts", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialAgreementId, e.ProductCode });
    }
}

internal sealed class CommercialAgreementAddendumFolioConfiguration : IEntityTypeConfiguration<CommercialAgreementAddendumFolio>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementAddendumFolio> entity)
    {
        entity.ToTable("CommercialAgreementAddendumFolios", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialAgreementId, e.FolioNumber });
    }
}

internal sealed class CommercialAgreementApprovalLogConfiguration : IEntityTypeConfiguration<CommercialAgreementApprovalLog>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementApprovalLog> entity)
    {
        entity.ToTable("CommercialAgreementApprovalLogs", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialAgreementId, e.Decision });
    }
}

internal sealed class CustomerFreightDepositConfiguration : IEntityTypeConfiguration<CustomerFreightDeposit>
{
    public void Configure(EntityTypeBuilder<CustomerFreightDeposit> entity)
    {
        entity.ToTable("CustomerFreightDeposits", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.DepositFolio });
    }
}

internal sealed class CustomerFreightDepositRefundConfiguration : IEntityTypeConfiguration<CustomerFreightDepositRefund>
{
    public void Configure(EntityTypeBuilder<CustomerFreightDepositRefund> entity)
    {
        entity.ToTable("CustomerFreightDepositRefunds", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerFreightDepositId, e.RefundFolio });
    }
}

internal sealed class CommercialCreditNoteReasonConfiguration : IEntityTypeConfiguration<CommercialCreditNoteReason>
{
    public void Configure(EntityTypeBuilder<CommercialCreditNoteReason> entity)
    {
        entity.ToTable("CommercialCreditNoteReasons", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ReasonCode });
    }
}

internal sealed class CommercialFreightCreditNoteConfiguration : IEntityTypeConfiguration<CommercialFreightCreditNote>
{
    public void Configure(EntityTypeBuilder<CommercialFreightCreditNote> entity)
    {
        entity.ToTable("CommercialFreightCreditNotes", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.CreditNoteFolio });
    }
}
