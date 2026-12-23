using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CfdiExpenseReconciliationLinkRecordConfiguration : IEntityTypeConfiguration<CfdiExpenseReconciliationLinkRecord>
{
    public void Configure(EntityTypeBuilder<CfdiExpenseReconciliationLinkRecord> entity)
    {
        entity.ToTable("CfdiExpenseReconciliationLinkRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_CfdiExpenseReconciliationLinkRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CfdiInvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CfdiNetAmount).HasPrecision(18, 4);
        entity.Property(e => e.LiquidationFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ExpenseConcept).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExpenseAmount).HasPrecision(18, 4);
        entity.Property(e => e.TolerancePercent).HasPrecision(18, 4);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DocumentFileName).HasMaxLength(250);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CfdiUuid, e.Status }).HasDatabaseName("IX_CfdiExpReconLink_Comp_Uuid_St");
    }
}

internal sealed class IaveTollReconciliationMatchRecordConfiguration : IEntityTypeConfiguration<IaveTollReconciliationMatchRecord>
{
    public void Configure(EntityTypeBuilder<IaveTollReconciliationMatchRecord> entity)
    {
        entity.ToTable("IaveTollReconciliationMatchRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_IaveTollReconciliationMatchRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<IaveTagTransaction>().WithMany().HasForeignKey(e => e.IaveTagTransactionId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TagNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.VehicleUnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DebitedAmount).HasPrecision(18, 4);
        entity.Property(e => e.ExpectedAmount).HasPrecision(18, 4);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 4);
        entity.Property(e => e.ConciliationMode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OperatorChargeAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.IaveTagTransactionId, e.Status }).HasDatabaseName("IX_IaveTollReconMatch_Comp_Tag_St");
    }
}

internal sealed class CreditNotePayableApplicationRecordConfiguration : IEntityTypeConfiguration<CreditNotePayableApplicationRecord>
{
    public void Configure(EntityTypeBuilder<CreditNotePayableApplicationRecord> entity)
    {
        entity.ToTable("CreditNotePayableApplicationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_CreditNotePayableApplicationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CreditNoteFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PayableInvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AppliedAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditNoteBalanceBefore).HasPrecision(18, 4);
        entity.Property(e => e.CreditNoteBalanceAfter).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceBalanceBefore).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceBalanceAfter).HasPrecision(18, 4);
        entity.Property(e => e.AgingBucket).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SpeiTrackingReference).HasMaxLength(80);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CreditNoteId, e.PayableInvoiceId }).HasDatabaseName("IX_CredNotePayApp_Comp_Nc_Inv");
    }
}

internal sealed class SupervisorUnitCellAssignmentRecordConfiguration : IEntityTypeConfiguration<SupervisorUnitCellAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<SupervisorUnitCellAssignmentRecord> entity)
    {
        entity.ToTable("SupervisorUnitCellAssignmentRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_SupervisorUnitCellAssignmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SupervisorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CellCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TractorPlate).HasMaxLength(30).IsRequired();
        entity.Property(e => e.FleetSegment).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SupervisorId, e.UnitId, e.Status }).HasDatabaseName("IX_SupUnitCell_Comp_Sup_Unit_St");
    }
}

internal sealed class CorporateCreditCardStatementLineRecordConfiguration : IEntityTypeConfiguration<CorporateCreditCardStatementLineRecord>
{
    public void Configure(EntityTypeBuilder<CorporateCreditCardStatementLineRecord> entity)
    {
        entity.ToTable("CorporateCreditCardStatementLineRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_CorporateCreditCardStatementLineRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<CorporateExpenseCard>().WithMany().HasForeignKey(e => e.CorporateExpenseCardId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CardNumberMasked).HasMaxLength(40).IsRequired();
        entity.Property(e => e.StatementPeriod).HasMaxLength(20).IsRequired();
        entity.Property(e => e.MerchantName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.AuthorizationCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ChargedAmount).HasPrecision(18, 4);
        entity.Property(e => e.MatchedExpenseFolio).HasMaxLength(60);
        entity.Property(e => e.MatchedExpenseAmount).HasPrecision(18, 4);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CorporateExpenseCardId, e.StatementPeriod, e.ReconciliationStatus }).HasDatabaseName("IX_CorpCardStmt_Comp_Card_Per");
    }
}
