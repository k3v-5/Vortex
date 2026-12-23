using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SpecialRouteLegacyExtensionConfiguration : IEntityTypeConfiguration<SpecialRouteLegacyExtension>
{
    public void Configure(EntityTypeBuilder<SpecialRouteLegacyExtension> entity)
    {
        entity.ToTable("SpecialRouteLegacyExtensions", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.SpecialRoute)
            .WithOne()
            .HasForeignKey<SpecialRouteLegacyExtension>(e => e.SpecialRouteId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OriginLocalityName).HasMaxLength(150);
        entity.Property(e => e.DestinationLocalityName).HasMaxLength(150);
        entity.Property(e => e.NormalExpense).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FullExpense).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExtraDieselKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => e.SpecialRouteId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OriginLocalityId, e.DestinationLocalityId });
    }
}

internal sealed class SpecialRouteSegmentLegacyLinkConfiguration : IEntityTypeConfiguration<SpecialRouteSegmentLegacyLink>
{
    public void Configure(EntityTypeBuilder<SpecialRouteSegmentLegacyLink> entity)
    {
        entity.ToTable("SpecialRouteSegmentLegacyLinks", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.SpecialRoute).WithMany().HasForeignKey(e => e.SpecialRouteId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SegmentName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Axles2Cost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Axles3Cost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Axles5Cost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Axles6Cost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Axles7Cost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CashTollCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AgreementTollCost).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.SpecialRouteId, e.SegmentId });
    }
}

internal sealed class MasterRouteLegacyExtensionConfiguration : IEntityTypeConfiguration<MasterRouteLegacyExtension>
{
    public void Configure(EntityTypeBuilder<MasterRouteLegacyExtension> entity)
    {
        entity.ToTable("MasterRouteLegacyExtensions", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.MasterRoute)
            .WithOne()
            .HasForeignKey<MasterRouteLegacyExtension>(e => e.MasterRouteId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BaseName).HasMaxLength(150);
        entity.Property(e => e.NormalExpense).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FullExpense).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RouteVersion).HasMaxLength(10).IsRequired();
        entity.Property(e => e.LegacyNote).HasMaxLength(500);
        entity.HasIndex(e => e.MasterRouteId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.RouteVersion });
    }
}

internal sealed class MasterRouteSegmentLegacyLinkConfiguration : IEntityTypeConfiguration<MasterRouteSegmentLegacyLink>
{
    public void Configure(EntityTypeBuilder<MasterRouteSegmentLegacyLink> entity)
    {
        entity.ToTable("MasterRouteSegmentLegacyLinks", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.MasterRoute).WithMany().HasForeignKey(e => e.MasterRouteId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SegmentName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TollCostSingle).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TollCostFull).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.MasterRouteId, e.SequenceOrder });
    }
}

internal sealed class ClientRouteTariffMasterConfiguration : IEntityTypeConfiguration<ClientRouteTariffMaster>
{
    public void Configure(EntityTypeBuilder<ClientRouteTariffMaster> entity)
    {
        entity.ToTable("ClientRouteTariffMasters", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.ManufacturerName).HasMaxLength(150);
        entity.Property(e => e.AlternateLocalityName).HasMaxLength(150);
        entity.Property(e => e.Kilometers).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Corridor).HasMaxLength(100);
        entity.Property(e => e.Zone).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.LegacyStatus).HasMaxLength(25).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.OriginLocalityId, e.DestinationLocalityId });
    }
}

internal sealed class ClientRouteTariffRateDetailConfiguration : IEntityTypeConfiguration<ClientRouteTariffRateDetail>
{
    public void Configure(EntityTypeBuilder<ClientRouteTariffRateDetail> entity)
    {
        entity.ToTable("ClientRouteTariffRateDetails", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.TariffMaster).WithMany().HasForeignKey(e => e.ClientRouteTariffMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BillingTypePrimary).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BillingTypeSecondary).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RatePerVehicle).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RatePerTrip).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RatePerKm).HasColumnType("decimal(18,4)");
        entity.Property(e => e.OtherCharge).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RatePerVehicleSec).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RatePerTripSec).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RatePerKmSec).HasColumnType("decimal(18,4)");
        entity.Property(e => e.OtherChargeSec).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AutoHaulerCapacity).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FlagfallAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.BranchLineAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TollTariffAmount).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.ClientRouteTariffMasterId, e.EffectiveDate });
    }
}

internal sealed class ClientRouteTariffBrandLinkConfiguration : IEntityTypeConfiguration<ClientRouteTariffBrandLink>
{
    public void Configure(EntityTypeBuilder<ClientRouteTariffBrandLink> entity)
    {
        entity.ToTable("ClientRouteTariffBrandLinks", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.TariffMaster).WithMany().HasForeignKey(e => e.ClientRouteTariffMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BrandName).HasMaxLength(120).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ClientRouteTariffMasterId, e.BrandId });
    }
}

internal sealed class ClientRouteTariffConceptConfiguration : IEntityTypeConfiguration<ClientRouteTariffConcept>
{
    public void Configure(EntityTypeBuilder<ClientRouteTariffConcept> entity)
    {
        entity.ToTable("ClientRouteTariffConcepts", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.TariffMaster).WithMany().HasForeignKey(e => e.ClientRouteTariffMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.VatAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RetentionAmount).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.ClientRouteTariffMasterId, e.ConceptCode });
    }
}

internal sealed class ClientRouteDistributorRateConfiguration : IEntityTypeConfiguration<ClientRouteDistributorRate>
{
    public void Configure(EntityTypeBuilder<ClientRouteDistributorRate> entity)
    {
        entity.ToTable("ClientRouteDistributorRates", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.TariffMaster).WithMany().HasForeignKey(e => e.ClientRouteTariffMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DistributorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TariffAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.ClientRouteTariffMasterId, e.DistributorId });
    }
}

internal sealed class MinimumWageScheduleLegacyRecordConfiguration : IEntityTypeConfiguration<MinimumWageScheduleLegacyRecord>
{
    public void Configure(EntityTypeBuilder<MinimumWageScheduleLegacyRecord> entity)
    {
        entity.ToTable("MinimumWageScheduleLegacies", "Payroll");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DailyAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.EffectiveDate });
    }
}
