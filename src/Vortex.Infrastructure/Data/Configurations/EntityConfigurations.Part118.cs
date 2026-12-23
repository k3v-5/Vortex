using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DrayageTransferMovementLegacyRecordConfiguration : IEntityTypeConfiguration<DrayageTransferMovementLegacyRecord>
{
    public void Configure(EntityTypeBuilder<DrayageTransferMovementLegacyRecord> entity)
    {
        entity.ToTable("DrayageTransferMovements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.QuienSolicita).HasMaxLength(150);
        entity.Property(e => e.TipoMovimiento).HasMaxLength(100);
        entity.Property(e => e.Remolque).HasMaxLength(60);
        entity.Property(e => e.Linea).HasMaxLength(50);
        entity.Property(e => e.TipoCarga).HasMaxLength(30).HasDefaultValue("CARGADA");
        entity.Property(e => e.Moneda).HasMaxLength(20).HasDefaultValue("MXN");
        entity.Property(e => e.Origen).HasMaxLength(150);
        entity.Property(e => e.Destino).HasMaxLength(150);
        entity.Property(e => e.Cliente).HasMaxLength(200);
        entity.Property(e => e.ProveedorTransfer).HasMaxLength(200);
        entity.Property(e => e.Costo).HasPrecision(18, 2);
        entity.Property(e => e.Tracto).HasMaxLength(60);
        entity.Property(e => e.Operador).HasMaxLength(150);
        entity.Property(e => e.UserMovimientoEnFalso).HasMaxLength(50);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.FechaMovimiento });
    }
}

internal sealed class DrayageTransferSegmentTrackingLegacyRecordConfiguration : IEntityTypeConfiguration<DrayageTransferSegmentTrackingLegacyRecord>
{
    public void Configure(EntityTypeBuilder<DrayageTransferSegmentTrackingLegacyRecord> entity)
    {
        entity.ToTable("DrayageTransferSegmentTrackings", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Accion).HasMaxLength(50);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdMovimientoTransfer });
    }
}

internal sealed class PreventiveMaintenanceHeaderLegacyRecordConfiguration : IEntityTypeConfiguration<PreventiveMaintenanceHeaderLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PreventiveMaintenanceHeaderLegacyRecord> entity)
    {
        entity.ToTable("PreventiveMaintenanceHeaders", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(200);
        entity.Property(e => e.Comentarios).HasMaxLength(500);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.Nombre });
    }
}

internal sealed class PreventiveMaintenanceDetailLegacyRecordConfiguration : IEntityTypeConfiguration<PreventiveMaintenanceDetailLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PreventiveMaintenanceDetailLegacyRecord> entity)
    {
        entity.ToTable("PreventiveMaintenanceDetails", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdPreventivo });
    }
}

internal sealed class WorkshopMechanicalSystemLegacyRecordConfiguration : IEntityTypeConfiguration<WorkshopMechanicalSystemLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopMechanicalSystemLegacyRecord> entity)
    {
        entity.ToTable("WorkshopMechanicalSystems", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150);
        entity.Property(e => e.Descripcion).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.Nombre });
    }
}

internal sealed class WorkshopMaintenanceTaskLegacyRecordConfiguration : IEntityTypeConfiguration<WorkshopMaintenanceTaskLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopMaintenanceTaskLegacyRecord> entity)
    {
        entity.ToTable("WorkshopMaintenanceTasks", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150);
        entity.Property(e => e.Descripcion).HasMaxLength(500);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdMttoSistema });
    }
}
