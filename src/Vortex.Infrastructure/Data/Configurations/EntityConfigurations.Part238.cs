using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PricingSystemParameterValueRecordConfiguration : IEntityTypeConfiguration<PricingSystemParameterValueRecord>
{
    public void Configure(EntityTypeBuilder<PricingSystemParameterValueRecord> entity)
    {
        entity.ToTable("PricingSystemParameterValueRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingSystemParameterValueRecords");
        entity.Property(e => e.Value).HasPrecision(18, 4);
        entity.Property(e => e.Reference).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasOne(e => e.PricingSystemParameter)
            .WithMany()
            .HasForeignKey(e => e.PricingSystemParameterId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_PricingSysParamValues_SysParams");
        entity.HasIndex(e => new { e.CompanyId, e.PricingSystemParameterId, e.StartEffectiveDateUtc })
            .HasDatabaseName("IX_PricingSysParamValue_Comp_Param_Date");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PricingTariffPerKmRecordConfiguration : IEntityTypeConfiguration<PricingTariffPerKmRecord>
{
    public void Configure(EntityTypeBuilder<PricingTariffPerKmRecord> entity)
    {
        entity.ToTable("PricingTariffPerKmRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingTariffPerKmRecords");
        entity.Property(e => e.TripTypeName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CargoTypeName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.TripModalityName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.PricePerKm).HasPrecision(18, 4);
        entity.Property(e => e.DriverPayPerKm).HasPrecision(18, 4);
        entity.Property(e => e.FixedPay).HasPrecision(18, 4);
        entity.Property(e => e.PercentagePay).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.TripTypeId, e.CargoTypeId, e.TripModalityId, e.StatusReg })
            .HasDatabaseName("IX_PricingTariffKm_Comp_Trip_Cargo_Mod");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
