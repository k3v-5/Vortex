using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CashFlowIncomeCategoryRecordConfiguration : IEntityTypeConfiguration<CashFlowIncomeCategoryRecord>
{
    public void Configure(EntityTypeBuilder<CashFlowIncomeCategoryRecord> entity)
    {
        entity.ToTable("CashFlowIncomeCategories", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Estatus).HasMaxLength(32).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Nombre })
            .HasDatabaseName("IX_CashFlowIncomeCat_Company_Name");
    }
}

internal sealed class TrailerBoxInspectionLegacyExtensionConfiguration : IEntityTypeConfiguration<TrailerBoxInspectionLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TrailerBoxInspectionLegacyExtension> entity)
    {
        entity.ToTable("TrailerBoxInspectionLegacyExtensions", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LegacyStatus).HasMaxLength(32).IsRequired();
        entity.Property(e => e.DirectionType).HasMaxLength(32).IsRequired();
        entity.Property(e => e.BeneficiaryClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TrailerBrand).HasMaxLength(80).IsRequired();
        entity.Property(e => e.TrailerSerialNumber).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SealCode).HasMaxLength(100).IsRequired();
        entity.Property(e => e.GeneralComments).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.MileageKm).HasPrecision(14, 2);
        entity.Property(e => e.FuelLevel).HasPrecision(10, 2);
        entity.Property(e => e.ThermoKingHours).HasPrecision(12, 2);
        entity.Property(e => e.ThermoKingTemperature).HasPrecision(8, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TrailerInterchangeRecordId })
            .IsUnique()
            .HasDatabaseName("IX_TrailerBoxInspExt_Company_Parent");
        entity.HasOne(e => e.TrailerInterchangeRecord)
            .WithOne()
            .HasForeignKey<TrailerBoxInspectionLegacyExtension>(e => e.TrailerInterchangeRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TrailerBoxInspectionTireItemConfiguration : IEntityTypeConfiguration<TrailerBoxInspectionTireItem>
{
    public void Configure(EntityTypeBuilder<TrailerBoxInspectionTireItem> entity)
    {
        entity.ToTable("TrailerBoxInspectionTireItems", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireBrandName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TireSizeCode).HasMaxLength(64).IsRequired();
        entity.Property(e => e.RimType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(400).IsRequired();
        entity.Property(e => e.TreadDepthMm).HasPrecision(8, 2);
        entity.Property(e => e.PressurePsi).HasPrecision(8, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TrailerInterchangeRecordId, e.PositionNumber })
            .HasDatabaseName("IX_TrailerBoxInspTire_Parent_Pos");
        entity.HasOne(e => e.TrailerInterchangeRecord)
            .WithMany()
            .HasForeignKey(e => e.TrailerInterchangeRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TrailerBoxInspectionSlotMediaItemConfiguration : IEntityTypeConfiguration<TrailerBoxInspectionSlotMediaItem>
{
    public void Configure(EntityTypeBuilder<TrailerBoxInspectionSlotMediaItem> entity)
    {
        entity.ToTable("TrailerBoxInspectionSlotMediaItems", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SectionReference).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DamageTypeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ImageContentOrUrl).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerInterchangeRecordId, e.SectionReference, e.PositionNumber })
            .HasDatabaseName("IX_TrailerBoxInspSlot_Parent_RefPos");
        entity.HasOne(e => e.TrailerInterchangeRecord)
            .WithMany()
            .HasForeignKey(e => e.TrailerInterchangeRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
