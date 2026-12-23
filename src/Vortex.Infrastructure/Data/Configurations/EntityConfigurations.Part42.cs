using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SpecializedPartnerExpenseItemConfiguration : IEntityTypeConfiguration<SpecializedPartnerExpenseItem>
{
    public void Configure(EntityTypeBuilder<SpecializedPartnerExpenseItem> entity)
    {
        entity.ToTable("SpecializedPartnerExpenseItems", "PartnerSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExpenseAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductionType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceiptFolio).HasMaxLength(50);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(64);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SpecializedPartnerSettlementId });
        entity.HasIndex(e => new { e.CompanyId, e.ExpenseConceptCode });
    }
}

internal sealed class AllyCarrierSettlementConfiguration : IEntityTypeConfiguration<AllyCarrierSettlement>
{
    public void Configure(EntityTypeBuilder<AllyCarrierSettlement> entity)
    {
        entity.ToTable("AllyCarrierSettlements", "PartnerSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CarrierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CarrierRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TotalAgreedFreight).HasPrecision(18, 2);
        entity.Property(e => e.RetentionTaxPercentage).HasPrecision(8, 2);
        entity.Property(e => e.RetentionTaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceDeductionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManeuverExpensesAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetDisbursementAmount).HasPrecision(18, 2);
        entity.Property(e => e.SettlementStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ApprovalToken).HasMaxLength(64);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AllyCarrierId });
        entity.HasIndex(e => new { e.CompanyId, e.SettlementStatus });
    }
}

internal sealed class YardMovementSettlementConfiguration : IEntityTypeConfiguration<YardMovementSettlement>
{
    public void Configure(EntityTypeBuilder<YardMovementSettlement> entity)
    {
        entity.ToTable("YardMovementSettlements", "PartnerSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.YardFacilityName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TractorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ShunterOperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RatePerMovement).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmountPayable).HasPrecision(18, 2);
        entity.Property(e => e.ReceiptNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettlementStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ShunterOperatorId });
    }
}

internal sealed class TieDownCrewSettlementConfiguration : IEntityTypeConfiguration<TieDownCrewSettlement>
{
    public void Configure(EntityTypeBuilder<TieDownCrewSettlement> entity)
    {
        entity.ToTable("TieDownCrewSettlements", "PartnerSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CrewLeaderName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TractorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WaybillNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TieDownType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RateAmount).HasPrecision(18, 2);
        entity.Property(e => e.ReceiptNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettlementStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CrewLeaderId });
    }
}

internal sealed class PartnerSettlementAuditLogConfiguration : IEntityTypeConfiguration<PartnerSettlementAuditLog>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementAuditLog> entity)
    {
        entity.ToTable("PartnerSettlementAuditLogs", "PartnerSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.IntegrityHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.DigitalSeal).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SpecializedPartnerSettlementId });
        entity.HasIndex(e => new { e.CompanyId, e.ActionType });
        entity.HasIndex(e => new { e.CompanyId, e.EventTimestampUtc });
    }
}

internal sealed class FinancialFactoringContractConfiguration : IEntityTypeConfiguration<FinancialFactoringContract>
{
    public void Configure(EntityTypeBuilder<FinancialFactoringContract> entity)
    {
        entity.ToTable("FinancialFactoringContracts", "FinancialFactoring");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FactoringInstitutionName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FactoringInstitutionRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.FactoringType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContractNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OwnBankAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FactoringBankAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContractStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.AuditDigestSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CancellationReason).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.FactoringInstitutionId });
        entity.HasIndex(e => new { e.CompanyId, e.ContractStatus });
        entity.HasMany(e => e.AssignedInvoices).WithOne(i => i.FactoringContract).HasForeignKey(i => i.FinancialFactoringContractId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class FactoringInvoiceAssignmentConfiguration : IEntityTypeConfiguration<FactoringInvoiceAssignment>
{
    public void Configure(EntityTypeBuilder<FactoringInvoiceAssignment> entity)
    {
        entity.ToTable("FactoringInvoiceAssignments", "FinancialFactoring");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceUuid).HasMaxLength(64).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FinancialFactoringContractId });
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId });
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceUuid });
    }
}

internal sealed class ClientBankDepositConfiguration : IEntityTypeConfiguration<ClientBankDeposit>
{
    public void Configure(EntityTypeBuilder<ClientBankDeposit> entity)
    {
        entity.ToTable("ClientBankDeposits", "FinancialFactoring");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DepositFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankMovementReference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BankAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DepositType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Token).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DepositFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationStatus });
        entity.HasMany(e => e.PaymentApplications).WithOne(p => p.BankDeposit).HasForeignKey(p => p.ClientBankDepositId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.AttachedDocuments).WithOne(d => d.BankDeposit).HasForeignKey(d => d.ClientBankDepositId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ClientPaymentApplicationConfiguration : IEntityTypeConfiguration<ClientPaymentApplication>
{
    public void Configure(EntityTypeBuilder<ClientPaymentApplication> entity)
    {
        entity.ToTable("ClientPaymentApplications", "FinancialFactoring");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(64).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TaxTreatmentCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalReceiptUuid).HasMaxLength(64);
        entity.Property(e => e.AuditSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClientBankDepositId });
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class ClientDepositDocumentConfiguration : IEntityTypeConfiguration<ClientDepositDocument>
{
    public void Configure(EntityTypeBuilder<ClientDepositDocument> entity)
    {
        entity.ToTable("ClientDepositDocuments", "FinancialFactoring");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClientBankDepositId });
    }
}

internal sealed class FactoringAuditLogConfiguration : IEntityTypeConfiguration<FactoringAuditLog>
{
    public void Configure(EntityTypeBuilder<FactoringAuditLog> entity)
    {
        entity.ToTable("FactoringAuditLogs", "FinancialFactoring");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActionType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.IntegrityHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ActionType });
        entity.HasIndex(e => new { e.CompanyId, e.EventTimestampUtc });
    }
}

internal sealed class DirectDepositRequestConfiguration : IEntityTypeConfiguration<DirectDepositRequest>
{
    public void Configure(EntityTypeBuilder<DirectDepositRequest> entity)
    {
        entity.ToTable("DirectDepositRequests", "DirectDepositReimbursement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ApplicantName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BeneficiaryBankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryAccountNumber).HasMaxLength(50);
        entity.Property(e => e.BeneficiaryClabe).HasMaxLength(30);
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(20);
        entity.Property(e => e.BeneficiaryAccountingAccount).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.PaymentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankReference).HasMaxLength(100);
        entity.Property(e => e.DispersedByUser).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CancellationReason).HasMaxLength(500);
        entity.Property(e => e.SecurityHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
    }
}
