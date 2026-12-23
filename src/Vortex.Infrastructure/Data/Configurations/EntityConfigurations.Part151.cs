using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FleetUnitSubTypeClassConfiguration : IEntityTypeConfiguration<FleetUnitSubTypeClass>
{
    public void Configure(EntityTypeBuilder<FleetUnitSubTypeClass> entity)
    {
        entity.ToTable("FleetUnitSubTypeClasses", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class TreasuryLayoutTemplateConfiguration : IEntityTypeConfiguration<TreasuryLayoutTemplate>
{
    public void Configure(EntityTypeBuilder<TreasuryLayoutTemplate> entity)
    {
        entity.ToTable("TreasuryLayoutTemplates", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BankCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.LayoutName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TreasuryType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(15).IsRequired();
        entity.Property(e => e.FieldDelimiter).HasMaxLength(10).IsRequired();
        entity.Property(e => e.LegacyLayoutCode).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.TreasuryType, e.BankId, e.IsSameBank });
    }
}

internal sealed class TreasuryLayoutExecutionArchiveConfiguration : IEntityTypeConfiguration<TreasuryLayoutExecutionArchive>
{
    public void Configure(EntityTypeBuilder<TreasuryLayoutExecutionArchive> entity)
    {
        entity.ToTable("TreasuryLayoutExecutionArchives", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<TreasuryLayoutTemplate>().WithMany().HasForeignKey(e => e.LayoutTemplateId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.TreasuryScope).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BatchToken).HasMaxLength(60).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ContentSha256).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.GeneratedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TreasuryScope, e.BatchToken });
    }
}

internal sealed class TreasuryLayoutDepositItemConfiguration : IEntityTypeConfiguration<TreasuryLayoutDepositItem>
{
    public void Configure(EntityTypeBuilder<TreasuryLayoutDepositItem> entity)
    {
        entity.ToTable("TreasuryLayoutDepositItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<TreasuryLayoutTemplate>().WithMany().HasForeignKey(e => e.LayoutTemplateId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.TreasuryScope).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceEntityType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DepositKind).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BusinessUnitName).HasMaxLength(120);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.DestinationBankName).HasMaxLength(120);
        entity.Property(e => e.BeneficiaryBankAccount).HasMaxLength(60);
        entity.Property(e => e.BeneficiaryClabe).HasMaxLength(30);
        entity.Property(e => e.BeneficiaryCardNumber).HasMaxLength(40);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.BatchToken).HasMaxLength(60);
        entity.Property(e => e.PaymentMethodCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CheckFormatCode).HasMaxLength(40);
        entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TreasuryScope, e.BatchToken, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.WithdrawalBankAccountId, e.ReferenceNumber });
    }
}
