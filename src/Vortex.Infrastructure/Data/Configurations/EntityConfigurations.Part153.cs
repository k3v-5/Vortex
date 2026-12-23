using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ServiceDeskTiTicketScheduleDetailConfiguration : IEntityTypeConfiguration<ServiceDeskTiTicketScheduleDetail>
{
    public void Configure(EntityTypeBuilder<ServiceDeskTiTicketScheduleDetail> entity)
    {
        entity.ToTable("TiTicketScheduleDetails", "ServiceDesk");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.ServiceDeskTicket).WithMany().HasForeignKey(e => e.ServiceDeskTicketId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.Title).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(8000);
        entity.Property(e => e.AssignedToUserName).HasMaxLength(100);
        entity.Property(e => e.ServiceLevelCode).HasMaxLength(10).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ServiceDeskTicketId }).IsUnique();
    }
}

internal sealed class TimeOffLegacyExtensionConfiguration : IEntityTypeConfiguration<TimeOffLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TimeOffLegacyExtension> entity)
    {
        entity.ToTable("TimeOffLegacyExtensions", "Workforce");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TimeOffRequestRecord).WithMany().HasForeignKey(e => e.TimeOffRequestRecordId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.PositionTitle).HasMaxLength(200);
        entity.Property(e => e.Department).HasMaxLength(150);
        entity.Property(e => e.SubType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizerEmails).HasMaxLength(1000);
        entity.Property(e => e.AuthorizerCopyEmails).HasMaxLength(1000);
        entity.Property(e => e.NotificationMessage).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.TimeOffRequestRecordId }).IsUnique();
    }
}

internal sealed class IncidentAuthorizationEmailRecipientConfiguration : IEntityTypeConfiguration<IncidentAuthorizationEmailRecipient>
{
    public void Configure(EntityTypeBuilder<IncidentAuthorizationEmailRecipient> entity)
    {
        entity.ToTable("IncidentAuthorizationEmailRecipients", "Workforce");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PositionTitle).HasMaxLength(500).IsRequired();
        entity.Property(e => e.EmailsCsv).HasMaxLength(2000).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class FleetUnitAssetTypeCatalogItemConfiguration : IEntityTypeConfiguration<FleetUnitAssetTypeCatalogItem>
{
    public void Configure(EntityTypeBuilder<FleetUnitAssetTypeCatalogItem> entity)
    {
        entity.ToTable("UnitAssetTypeCatalogItems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SubType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class SettlementSupportTypeCatalogItemConfiguration : IEntityTypeConfiguration<SettlementSupportTypeCatalogItem>
{
    public void Configure(EntityTypeBuilder<SettlementSupportTypeCatalogItem> entity)
    {
        entity.ToTable("SupportTypeCatalogItems", "Settlements");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class DailyCurrencyRateLegacyRecordConfiguration : IEntityTypeConfiguration<DailyCurrencyRateLegacyRecord>
{
    public void Configure(EntityTypeBuilder<DailyCurrencyRateLegacyRecord> entity)
    {
        entity.ToTable("DailyCurrencyRateLegacyRecords", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PesosPerDollar).HasPrecision(18, 4);
        entity.Property(e => e.SaleRate).HasPrecision(18, 4);
        entity.Property(e => e.PurchaseRate).HasPrecision(18, 4);
        entity.Property(e => e.OperatorPayRate).HasPrecision(18, 4);
        entity.Property(e => e.FixRate).HasPrecision(18, 4);
        entity.Property(e => e.FlRate).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RateDateUtc });
    }
}

internal sealed class AverageExchangeRateHeaderRecordConfiguration : IEntityTypeConfiguration<AverageExchangeRateHeaderRecord>
{
    public void Configure(EntityTypeBuilder<AverageExchangeRateHeaderRecord> entity)
    {
        entity.ToTable("AverageExchangeRateHeaders", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AverageExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasMany(e => e.HouseRates)
            .WithOne(h => h.AverageExchangeRateHeader)
            .HasForeignKey(h => h.AverageExchangeRateHeaderId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.RateDateUtc, e.Code });
    }
}

internal sealed class ExchangeHouseAverageRateItemConfiguration : IEntityTypeConfiguration<ExchangeHouseAverageRateItem>
{
    public void Configure(EntityTypeBuilder<ExchangeHouseAverageRateItem> entity)
    {
        entity.ToTable("ExchangeHouseAverageRateItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ExchangeHouseName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AverageExchangeRateHeaderId, e.ExchangeHouseName });
    }
}
