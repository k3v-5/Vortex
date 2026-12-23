using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BankReconciliationDossierDocumentRecordConfiguration : IEntityTypeConfiguration<BankReconciliationDossierDocumentRecord>
{
    public void Configure(EntityTypeBuilder<BankReconciliationDossierDocumentRecord> entity)
    {
        entity.ToTable("BankReconciliationDossierDocumentRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_BankReconciliationDossierDocumentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<BankReconciliationRecord>().WithMany().HasForeignKey(e => e.BankReconciliationRecordId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DocumentTitle).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileChecksumSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BankReconciliationRecordId, e.DocumentType }).HasDatabaseName("IX_BankReconDossierDoc_Company_Rec_Type");
    }
}

internal sealed class MonthlyTollPayableReconciliationRecordConfiguration : IEntityTypeConfiguration<MonthlyTollPayableReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<MonthlyTollPayableReconciliationRecord> entity)
    {
        entity.ToTable("MonthlyTollPayableReconciliationRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_MonthlyTollPayableReconciliationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ReconciliationFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TagProvider).HasMaxLength(60).IsRequired();
        entity.Property(e => e.InvoiceUuid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.InvoicedAmount).HasPrecision(18, 4);
        entity.Property(e => e.CalculatedTollAmount).HasPrecision(18, 4);
        entity.Property(e => e.AmountDiscrepancy).HasPrecision(18, 4);
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TagProvider, e.ReconciliationStatus }).HasDatabaseName("IX_MonthlyTollPayRecon_Company_Prov_Status");
    }
}
