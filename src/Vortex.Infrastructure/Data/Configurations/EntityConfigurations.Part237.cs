using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PricingQuoteRouteAuthorizationLegacyRecordConfiguration : IEntityTypeConfiguration<PricingQuoteRouteAuthorizationLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PricingQuoteRouteAuthorizationLegacyRecord> e)
    {
        e.ToTable("PricingQuoteRouteAuthorizationLegacyRecords", "Commercial");
        e.HasKey(x => x.Id).HasName("PK_PricingQuoteRouteAuthorizationLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.QuoteId, x.RouteStatus }).HasDatabaseName("IX_PricingQuoteRouteAuthorizationLegacyRecords_Company_Quote_Status");
        e.Property(x => x.QuoteFolio).HasMaxLength(50);
        e.Property(x => x.RouteFolio).HasMaxLength(50);
        e.Property(x => x.CustomerName).HasMaxLength(180);
        e.Property(x => x.OriginName).HasMaxLength(120);
        e.Property(x => x.DestinationName).HasMaxLength(120);
        e.Property(x => x.ContactName).HasMaxLength(140);
        e.Property(x => x.ContactEmail).HasMaxLength(180);
        e.Property(x => x.RouteStatus).HasMaxLength(30);
        e.Property(x => x.TotalCostExpense).HasColumnType("decimal(18,4)");
        e.Property(x => x.CustomerSellRate).HasColumnType("decimal(18,4)");
        e.Property(x => x.RatePerKm).HasColumnType("decimal(18,4)");
        e.Property(x => x.ProfitAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.ProfitMarginPct).HasColumnType("decimal(18,4)");
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}
