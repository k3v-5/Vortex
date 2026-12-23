using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkshopFacilityLegacyRecordConfiguration : IEntityTypeConfiguration<WorkshopFacilityLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopFacilityLegacyRecord> entity)
    {
        entity.ToTable("WorkshopFacilityLegacies", "Workshop");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.OperatingBase).WithMany().HasForeignKey(e => e.OperatingBaseId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OperatingBaseId, e.Name });
    }
}

internal sealed class MachineryTaskCatalogRecordConfiguration : IEntityTypeConfiguration<MachineryTaskCatalogRecord>
{
    public void Configure(EntityTypeBuilder<MachineryTaskCatalogRecord> entity)
    {
        entity.ToTable("MachineryTaskCatalogs", "Workshop");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(600).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(80).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class ModelYearFuelYieldTariffConfiguration : IEntityTypeConfiguration<ModelYearFuelYieldTariff>
{
    public void Configure(EntityTypeBuilder<ModelYearFuelYieldTariff> entity)
    {
        entity.ToTable("ModelYearFuelYieldTariffs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InitialYieldKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.FinalYieldKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.TariffAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ModelYear, e.InitialYieldKmPerLiter });
    }
}

internal sealed class HondaFuelTariffCostingConfiguration : IEntityTypeConfiguration<HondaFuelTariffCosting>
{
    public void Configure(EntityTypeBuilder<HondaFuelTariffCosting> entity)
    {
        entity.ToTable("HondaFuelTariffCostings", "FuelDiesel");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.NationalAverageDiesel).HasPrecision(18, 4);
        entity.Property(e => e.YieldKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.DieselFactor).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AuthorizedDateUtc });
    }
}

internal sealed class ManeuverTariffLegacyScheduleConfiguration : IEntityTypeConfiguration<ManeuverTariffLegacySchedule>
{
    public void Configure(EntityTypeBuilder<ManeuverTariffLegacySchedule> entity)
    {
        entity.ToTable("ManeuverTariffLegacySchedules", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Provider).WithMany().HasForeignKey(e => e.ProviderId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.ServiceType).WithMany().HasForeignKey(e => e.ServiceTypeId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ProviderId, e.ServiceTypeId, e.Currency });
    }
}
