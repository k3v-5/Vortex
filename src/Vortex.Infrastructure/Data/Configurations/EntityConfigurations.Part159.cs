using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class RouteLegLegacyExtensionConfiguration : IEntityTypeConfiguration<RouteLegLegacyExtension>
{
    public void Configure(EntityTypeBuilder<RouteLegLegacyExtension> entity)
    {
        entity.ToTable("RouteLegLegacyExtensions", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_RouteLegLegacyExtensions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<RouteLeg>().WithMany().HasForeignKey(e => e.RouteLegId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.RouteStrategyType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DriverPayCurrency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DistanceMiles).HasPrecision(18, 2);
        entity.Property(e => e.TransitTimeHours).HasPrecision(10, 2);
        entity.Property(e => e.DriverPayRateAmount).HasPrecision(18, 4);
        entity.Property(e => e.FuelYieldParam).HasPrecision(18, 4);
        entity.Property(e => e.CityFuelYieldParam).HasPrecision(18, 4);
        entity.Property(e => e.HighwayFuelYieldParam).HasPrecision(18, 4);
        entity.Property(e => e.FuelCostPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        entity.Property(e => e.OriginLatitude).HasPrecision(9, 6);
        entity.Property(e => e.OriginLongitude).HasPrecision(9, 6);
        entity.Property(e => e.DestinationLatitude).HasPrecision(9, 6);
        entity.Property(e => e.DestinationLongitude).HasPrecision(9, 6);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RouteLegId }).IsUnique()
            .HasDatabaseName("IX_RouteLegLegacyExtensions_Company_RouteLegId");
    }
}

internal sealed class RouteLegOperatorPayRateConfiguration : IEntityTypeConfiguration<RouteLegOperatorPayRate>
{
    public void Configure(EntityTypeBuilder<RouteLegOperatorPayRate> entity)
    {
        entity.ToTable("RouteLegOperatorPayRates", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_RouteLegOperatorPayRates");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<RouteLeg>().WithMany().HasForeignKey(e => e.RouteLegId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.MovementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LegMovementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PaymentAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaymentPercentage).HasPrecision(8, 4);
        entity.Property(e => e.FreightRate).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RouteLegId })
            .HasDatabaseName("IX_RouteLegOperatorPayRates_Company_RouteLegId");
    }
}

internal sealed class RouteLegTollBoothLinkConfiguration : IEntityTypeConfiguration<RouteLegTollBoothLink>
{
    public void Configure(EntityTypeBuilder<RouteLegTollBoothLink> entity)
    {
        entity.ToTable("RouteLegTollBoothLinks", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_RouteLegTollBoothLinks");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<RouteLeg>().WithMany().HasForeignKey(e => e.RouteLegId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.BoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TagOrAgreedCost).HasPrecision(18, 2);
        entity.Property(e => e.CashCost).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RouteLegId, e.SequenceOrder })
            .HasDatabaseName("IX_RouteLegTollBoothLinks_Company_RouteLegId_Order");
    }
}
