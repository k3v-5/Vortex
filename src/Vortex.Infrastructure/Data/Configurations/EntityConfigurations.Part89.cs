using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FuelPurchaseCostingConfiguration : IEntityTypeConfiguration<FuelPurchaseCosting>
{
    public void Configure(EntityTypeBuilder<FuelPurchaseCosting> entity)
    {
        entity.ToTable("FuelPurchaseCostings", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.Corridor).HasMaxLength(100);
        entity.Property(e => e.BaseFuelCost).HasPrecision(18, 4);
        entity.Property(e => e.FuelEfficiency).HasPrecision(18, 4);
        entity.Property(e => e.IncrementAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasMany(e => e.ConventionItems)
            .WithOne(c => c.FuelPurchaseCosting)
            .HasForeignKey(c => c.FuelPurchaseCostingId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.DetailsV2)
            .WithOne(d => d.FuelPurchaseCosting)
            .HasForeignKey(d => d.FuelPurchaseCostingId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.IsDeleted });
    }
}

internal sealed class FuelPurchaseCostingConventionItemConfiguration : IEntityTypeConfiguration<FuelPurchaseCostingConventionItem>
{
    public void Configure(EntityTypeBuilder<FuelPurchaseCostingConventionItem> entity)
    {
        entity.ToTable("FuelPurchaseCostingConventionItems", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Corridor).HasMaxLength(100);
        entity.Property(e => e.FuelCost).HasPrecision(18, 4);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FuelPurchaseCostingId, e.CommercialFreightAgreementId });
    }
}

internal sealed class FuelPurchaseCostingDetailV2Configuration : IEntityTypeConfiguration<FuelPurchaseCostingDetailV2>
{
    public void Configure(EntityTypeBuilder<FuelPurchaseCostingDetailV2> entity)
    {
        entity.ToTable("FuelPurchaseCostingDetailsV2", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Factor).HasPrecision(18, 4);
        entity.Property(e => e.Efficiency).HasPrecision(18, 4);
        entity.Property(e => e.IepsAmount).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FuelPurchaseCostingId, e.CommercialFreightAgreementId });
    }
}

internal sealed class TripCostMatrixLegacyProfileConfiguration : IEntityTypeConfiguration<TripCostMatrixLegacyProfile>
{
    public void Configure(EntityTypeBuilder<TripCostMatrixLegacyProfile> entity)
    {
        entity.ToTable("TripCostMatrixLegacyProfiles", "TripCosts");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OperatorLoadedKm).HasPrecision(18, 4);
        entity.Property(e => e.OperatorEmptyKm).HasPrecision(18, 4);
        entity.Property(e => e.HelperLoadedKm).HasPrecision(18, 4);
        entity.Property(e => e.HelperEmptyKm).HasPrecision(18, 4);
        entity.Property(e => e.YardRate).HasPrecision(18, 4);
        entity.Property(e => e.LeadOperatorPercentage).HasPrecision(18, 4);
        entity.Property(e => e.HelperOperatorPercentage).HasPrecision(18, 4);
        entity.Property(e => e.OperatorLicenseType).HasMaxLength(50);
        entity.Property(e => e.SalaryPerKm).HasPrecision(18, 4);
        entity.Property(e => e.PaymentTariffUnitSubtype).HasMaxLength(100);
        entity.Property(e => e.OperatorOutboundKm).HasPrecision(18, 4);
        entity.Property(e => e.OperatorReturnKm).HasPrecision(18, 4);
        entity.Property(e => e.HelperOutboundKm).HasPrecision(18, 4);
        entity.Property(e => e.HelperReturnKm).HasPrecision(18, 4);
        entity.Property(e => e.OperatorLoadedFullKm).HasPrecision(18, 4);
        entity.Property(e => e.OperatorReturnFullKm).HasPrecision(18, 4);
        entity.Property(e => e.HelperLoadedFullKm).HasPrecision(18, 4);
        entity.Property(e => e.HelperReturnFullKm).HasPrecision(18, 4);
        entity.Property(e => e.SalaryOperationType).HasMaxLength(100);
        entity.Property(e => e.AssetType).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(20);
        entity.Property(e => e.MinKm).HasPrecision(18, 4);
        entity.Property(e => e.MaxKm).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.TripCostMatrix)
            .WithOne()
            .HasForeignKey<TripCostMatrixLegacyProfile>(p => p.TripCostMatrixId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.TripCostMatrixId }).IsUnique();
    }
}
