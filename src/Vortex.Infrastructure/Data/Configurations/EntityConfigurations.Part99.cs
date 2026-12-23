using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PaymentMethodTermLegacyExtensionConfiguration : IEntityTypeConfiguration<PaymentMethodTermLegacyExtension>
{
    public void Configure(EntityTypeBuilder<PaymentMethodTermLegacyExtension> entity)
    {
        entity.ToTable("PaymentMethodTermLegacyExtensions", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SatPaymentMethodTermId });
    }
}

internal sealed class LabelThermalFieldLegacyExtensionConfiguration : IEntityTypeConfiguration<LabelThermalFieldLegacyExtension>
{
    public void Configure(EntityTypeBuilder<LabelThermalFieldLegacyExtension> entity)
    {
        entity.ToTable("LabelThermalFieldLegacyExtensions", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Indentation).HasPrecision(10, 2);
        entity.HasIndex(e => new { e.CompanyId, e.LabelThermalFieldId });
    }
}

internal sealed class MeasurementUnitConversionRecordConfiguration : IEntityTypeConfiguration<MeasurementUnitConversionRecord>
{
    public void Configure(EntityTypeBuilder<MeasurementUnitConversionRecord> entity)
    {
        entity.ToTable("MeasurementUnitConversionRecords", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PurchaseUnitCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PurchaseUnitName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.OutputUnitCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.OutputUnitName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ConversionFactor).HasPrecision(18, 6);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OutputUnitId, e.Status });
    }
}

internal sealed class LegacyWaveOperationRecordConfiguration : IEntityTypeConfiguration<LegacyWaveOperationRecord>
{
    public void Configure(EntityTypeBuilder<LegacyWaveOperationRecord> entity)
    {
        entity.ToTable("LegacyWaveOperationRecords", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ModuleKey).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ReferenceId).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.OperationCategory).HasMaxLength(120).IsRequired();
        entity.Property(e => e.OperationSubType).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FormatTag).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ReferencePath).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(2000).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ModuleKey, e.ReferenceId });
        entity.HasIndex(e => new { e.CompanyId, e.OperationCategory });
    }
}
