using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ExpenseConceptB1PolicyRecordConfiguration : IEntityTypeConfiguration<ExpenseConceptB1PolicyRecord>
{
    public void Configure(EntityTypeBuilder<ExpenseConceptB1PolicyRecord> entity)
    {
        entity.ToTable("ExpenseConceptB1PolicyRecords", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MaxAdvanceLimitMxn).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode });
    }
}

internal sealed class ExpenseComplementB1RecordConfiguration : IEntityTypeConfiguration<ExpenseComplementB1Record>
{
    public void Configure(EntityTypeBuilder<ExpenseComplementB1Record> entity)
    {
        entity.ToTable("ExpenseComplementB1Records", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ConceptCategory).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PaymentMethodName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(60);
        entity.Property(e => e.AmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.AmountCurrency).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        entity.Property(e => e.Observations).HasMaxLength(500).IsRequired();
        entity.Property(e => e.PromissoryNoteInfo).HasMaxLength(300);
        entity.Property(e => e.EvidenceReference).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.TripId, e.ConceptB1PolicyId });
    }
}

internal sealed class ExpenseComplementMassUploadItemConfiguration : IEntityTypeConfiguration<ExpenseComplementMassUploadItem>
{
    public void Configure(EntityTypeBuilder<ExpenseComplementMassUploadItem> entity)
    {
        entity.ToTable("ExpenseComplementMassUploadItems", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchToken).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(60);
        entity.Property(e => e.AmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.PaymentMethodName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BatchToken });
    }
}

internal sealed class YardExpenseComplementLegacyRecordConfiguration : IEntityTypeConfiguration<YardExpenseComplementLegacyRecord>
{
    public void Configure(EntityTypeBuilder<YardExpenseComplementLegacyRecord> entity)
    {
        entity.ToTable("YardExpenseComplementLegacyRecords", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.MaxAllowedAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.Observations).HasMaxLength(500).IsRequired();
        entity.Property(e => e.EvidenceReference).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.YardExpenseConceptId });
    }
}

internal sealed class ExtraordinaryExpenseMassUploadItemConfiguration : IEntityTypeConfiguration<ExtraordinaryExpenseMassUploadItem>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryExpenseMassUploadItem> entity)
    {
        entity.ToTable("ExtraordinaryExpenseMassUploadItems", "Settlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchToken).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ExpenseType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.BatchLabel).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BatchToken });
    }
}

internal sealed class SettlementExpenseConceptCatalogItemConfiguration : IEntityTypeConfiguration<SettlementExpenseConceptCatalogItem>
{
    public void Configure(EntityTypeBuilder<SettlementExpenseConceptCatalogItem> entity)
    {
        entity.ToTable("SettlementExpenseConceptCatalogItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AccountingAccount).HasMaxLength(20);
        entity.Property(e => e.AccountingConcept).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}
