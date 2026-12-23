using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SatAccountCatalogRecordConfiguration : IEntityTypeConfiguration<SatAccountCatalogRecord>
{
    public void Configure(EntityTypeBuilder<SatAccountCatalogRecord> entity)
    {
        entity.ToTable("SatAccountCatalogRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SatAccountCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AccountSubType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.GroupingCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.GroupingCode }).HasDatabaseName("IX_SatAccountCatalog_Company_GroupingCode");
        entity.HasIndex(e => new { e.CompanyId, e.Status }).HasDatabaseName("IX_SatAccountCatalog_Company_Status");
    }
}

internal sealed class ExistingJournalVoucherCatalogRecordConfiguration : IEntityTypeConfiguration<ExistingJournalVoucherCatalogRecord>
{
    public void Configure(EntityTypeBuilder<ExistingJournalVoucherCatalogRecord> entity)
    {
        entity.ToTable("ExistingJournalVoucherCatalogRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ExistingJournalVoucherCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.JournalNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.VoucherType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PeriodLabel).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SourceModule).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConciliationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConciliatedBy).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VoucherType, e.ConciliationStatus }).HasDatabaseName("IX_ExistingJournalVoucherCatalog_Company_Type_Status");
    }
}

internal sealed class ExistingJournalVoucherDetailCfdiRecordConfiguration : IEntityTypeConfiguration<ExistingJournalVoucherDetailCfdiRecord>
{
    public void Configure(EntityTypeBuilder<ExistingJournalVoucherDetailCfdiRecord> entity)
    {
        entity.ToTable("ExistingJournalVoucherDetailCfdiRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ExistingJournalVoucherDetailCfdiRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<ExistingJournalVoucherCatalogRecord>().WithMany().HasForeignKey(e => e.HeaderVoucherId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DebitAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.Property(e => e.DetailStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Reference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(80);
        entity.Property(e => e.IssuerRfc).HasMaxLength(20);
        entity.Property(e => e.IssuerBusinessName).HasMaxLength(200);
        entity.Property(e => e.VoucherDocumentType).HasMaxLength(20);
        entity.Property(e => e.DocumentTotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.HeaderVoucherId, e.DetailStatus }).HasDatabaseName("IX_ExistingJournalVoucherDetail_Company_Header_Status");
    }
}

internal sealed class PayrollCostCenterDeductionAccountRecordConfiguration : IEntityTypeConfiguration<PayrollCostCenterDeductionAccountRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCostCenterDeductionAccountRecord> entity)
    {
        entity.ToTable("PayrollCostCenterDeductionAccountRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollCostCenterDeductionAccountRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PayrollTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PayrollCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SeveranceAccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PayrollTypeId, e.PayrollCode }).HasDatabaseName("IX_PayrollCcDeductionAccount_Company_Type_Code");
    }
}

internal sealed class PayrollCostCenterEmployerObligationAccountRecordConfiguration : IEntityTypeConfiguration<PayrollCostCenterEmployerObligationAccountRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCostCenterEmployerObligationAccountRecord> entity)
    {
        entity.ToTable("PayrollCostCenterEmployerObligationAccountRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollCostCenterEmployerObligationAccountRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PayrollTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PayrollCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CreditAccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PayrollTypeId, e.PayrollCode }).HasDatabaseName("IX_PayrollCcObligationAccount_Company_Type_Code");
    }
}

internal sealed class PayrollCostCenterPerceptionAccountRecordConfiguration : IEntityTypeConfiguration<PayrollCostCenterPerceptionAccountRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCostCenterPerceptionAccountRecord> entity)
    {
        entity.ToTable("PayrollCostCenterPerceptionAccountRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollCostCenterPerceptionAccountRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PayrollTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PayrollCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SeveranceAccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PayrollTypeId, e.PayrollCode }).HasDatabaseName("IX_PayrollCcPerceptionAccount_Company_Type_Code");
    }
}

internal sealed class PayrollCostCenterProvisionAccountRecordConfiguration : IEntityTypeConfiguration<PayrollCostCenterProvisionAccountRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCostCenterProvisionAccountRecord> entity)
    {
        entity.ToTable("PayrollCostCenterProvisionAccountRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollCostCenterProvisionAccountRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PayrollTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PayrollCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CreditAccountingAccountCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PayrollTypeId, e.PayrollCode }).HasDatabaseName("IX_PayrollCcProvisionAccount_Company_Type_Code");
    }
}
