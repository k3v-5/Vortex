using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ElectronicAccountingFiscalPeriodRecordConfiguration : IEntityTypeConfiguration<ElectronicAccountingFiscalPeriodRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingFiscalPeriodRecord> entity)
    {
        entity.ToTable("ElectronicAccountingFiscalPeriodRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicAccountingFiscalPeriodRecords");
        entity.Property(e => e.CompanyRfc).IsRequired().HasMaxLength(20);
        entity.Property(e => e.SchemaVersion).IsRequired().HasMaxLength(10);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalMonth })
            .HasDatabaseName("IX_ElectronicAccountingFiscalPeriodRecords_CompanyYearMonth");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ElectronicAccountingChartAccountRecordConfiguration : IEntityTypeConfiguration<ElectronicAccountingChartAccountRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingChartAccountRecord> entity)
    {
        entity.ToTable("ElectronicAccountingChartAccountRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicAccountingChartAccountRecords");
        entity.Property(e => e.AccountNumber).IsRequired().HasMaxLength(60);
        entity.Property(e => e.AccountName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.ParentAccountNumber).HasMaxLength(60);
        entity.Property(e => e.SatGroupingCode).HasMaxLength(30);
        entity.Property(e => e.AccountNature).IsRequired().HasMaxLength(5);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber })
            .HasDatabaseName("IX_ElectronicAccountingChartAccountRecords_CompanyAccount");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ElectronicAccountingChartXmlRecordConfiguration : IEntityTypeConfiguration<ElectronicAccountingChartXmlRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingChartXmlRecord> entity)
    {
        entity.ToTable("ElectronicAccountingChartXmlRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicAccountingChartXmlRecords");
        entity.Property(e => e.CompanyRfc).IsRequired().HasMaxLength(20);
        entity.Property(e => e.SchemaVersion).IsRequired().HasMaxLength(10);
        entity.Property(e => e.FileName).IsRequired().HasMaxLength(120);
        entity.Property(e => e.XmlPayload).IsRequired().HasMaxLength(8000);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalPeriodId })
            .HasDatabaseName("IX_ElectronicAccountingChartXmlRecords_CompanyPeriod");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ElectronicAccountingTrialBalanceXmlRecordConfiguration : IEntityTypeConfiguration<ElectronicAccountingTrialBalanceXmlRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingTrialBalanceXmlRecord> entity)
    {
        entity.ToTable("ElectronicAccountingTrialBalanceXmlRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicAccountingTrialBalanceXmlRecords");
        entity.Property(e => e.CompanyRfc).IsRequired().HasMaxLength(20);
        entity.Property(e => e.SchemaVersion).IsRequired().HasMaxLength(10);
        entity.Property(e => e.SendType).IsRequired().HasMaxLength(5);
        entity.Property(e => e.OutputFormat).IsRequired().HasMaxLength(10);
        entity.Property(e => e.FileName).IsRequired().HasMaxLength(120);
        entity.Property(e => e.TotalDebit).HasPrecision(18, 4);
        entity.Property(e => e.TotalCredit).HasPrecision(18, 4);
        entity.Property(e => e.XmlPayload).IsRequired().HasMaxLength(8000);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalPeriodId, e.SendType })
            .HasDatabaseName("IX_ElectronicAccountingTrialBalanceXmlRecords_CompanyPeriodSend");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ElectronicAccountingPolicyHeaderRecordConfiguration : IEntityTypeConfiguration<ElectronicAccountingPolicyHeaderRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingPolicyHeaderRecord> entity)
    {
        entity.ToTable("ElectronicAccountingPolicyHeaderRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicAccountingPolicyHeaderRecords");
        entity.Property(e => e.CompanyRfc).IsRequired().HasMaxLength(20);
        entity.Property(e => e.SchemaVersion).IsRequired().HasMaxLength(10);
        entity.Property(e => e.RequestType).IsRequired().HasMaxLength(5);
        entity.Property(e => e.OrderNumber).HasMaxLength(40);
        entity.Property(e => e.ProcessNumber).HasMaxLength(40);
        entity.Property(e => e.FileName).HasMaxLength(120);
        entity.Property(e => e.TotalDebit).HasPrecision(18, 4);
        entity.Property(e => e.TotalCredit).HasPrecision(18, 4);
        entity.Property(e => e.XmlPayload).HasMaxLength(8000);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalPeriodId, e.RequestType })
            .HasDatabaseName("IX_ElectronicAccountingPolicyHeaderRecords_CompanyPeriodReq");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ElectronicAccountingPolicyEntryRecordConfiguration : IEntityTypeConfiguration<ElectronicAccountingPolicyEntryRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingPolicyEntryRecord> entity)
    {
        entity.ToTable("ElectronicAccountingPolicyEntryRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicAccountingPolicyEntryRecords");
        entity.Property(e => e.PolicyNumber).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Concept).IsRequired().HasMaxLength(300);
        entity.Property(e => e.AccountNumber).IsRequired().HasMaxLength(60);
        entity.Property(e => e.AccountName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.DebitAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.Property(e => e.CfdiUuid).HasMaxLength(64);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PolicyHeaderId, e.PolicyNumber })
            .HasDatabaseName("IX_ElectronicAccountingPolicyEntryRecords_CompanyHeaderPolicy");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
