using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TireModelCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<TireModelCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TireModelCatalogLegacyRecord> entity)
    {
        entity.ToTable("TireModelCatalogs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Estatus).IsRequired().HasMaxLength(25);
        entity.Property(e => e.CreatedBy).HasMaxLength(50);
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Nombre });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VehicleModelCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<VehicleModelCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<VehicleModelCatalogLegacyRecord> entity)
    {
        entity.ToTable("VehicleModelCatalogs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).IsRequired().HasMaxLength(50);
        entity.Property(e => e.CreatedBy).HasMaxLength(50);
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Nombre });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class HeavyVehicleModelDetailRecordConfiguration : IEntityTypeConfiguration<HeavyVehicleModelDetailRecord>
{
    public void Configure(EntityTypeBuilder<HeavyVehicleModelDetailRecord> entity)
    {
        entity.ToTable("HeavyVehicleModelDetails", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Codigo).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Modelo).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Descripcion).HasMaxLength(200);
        entity.Property(e => e.TipoVehiculo).HasMaxLength(2);
        entity.Property(e => e.LineaModelo).HasMaxLength(50);
        entity.Property(e => e.CreatedBy).HasMaxLength(50);
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Codigo, e.Fabricante });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VehicleModelOccupationTariffRecordConfiguration : IEntityTypeConfiguration<VehicleModelOccupationTariffRecord>
{
    public void Configure(EntityTypeBuilder<VehicleModelOccupationTariffRecord> entity)
    {
        entity.ToTable("VehicleModelOccupationTariffs", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClientName).HasMaxLength(150);
        entity.Property(e => e.CreatedBy).HasMaxLength(50);
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.ModelId, e.ClientId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class OperationCancellationReasonLegacyRecordConfiguration : IEntityTypeConfiguration<OperationCancellationReasonLegacyRecord>
{
    public void Configure(EntityTypeBuilder<OperationCancellationReasonLegacyRecord> entity)
    {
        entity.ToTable("OperationCancellationReasons", "Executive");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Descripcion).IsRequired().HasMaxLength(300);
        entity.Property(e => e.Estatus).IsRequired().HasMaxLength(50);
        entity.Property(e => e.ComentariosSistema).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(50);
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Descripcion });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
