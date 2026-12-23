using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AccountToAccountTransferRecordConfiguration : IEntityTypeConfiguration<AccountToAccountTransferRecord>
{
    public void Configure(EntityTypeBuilder<AccountToAccountTransferRecord> entity)
    {
        entity.ToTable("AccountToAccountTransfers", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.ReferenciaEgreso).HasMaxLength(100);
        entity.Property(e => e.ReferenciaIngreso).HasMaxLength(100);
        entity.Property(e => e.Monto).HasPrecision(18, 2);
        entity.Property(e => e.TipoCambio).HasPrecision(18, 4);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.Fecha });
    }
}

internal sealed class AccountToAccountTransferV2RecordConfiguration : IEntityTypeConfiguration<AccountToAccountTransferV2Record>
{
    public void Configure(EntityTypeBuilder<AccountToAccountTransferV2Record> entity)
    {
        entity.ToTable("AccountToAccountTransfersV2", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FolioMovimientoEgreso).HasMaxLength(50);
        entity.Property(e => e.ReferenciaEgreso).HasMaxLength(100);
        entity.Property(e => e.MontoEgreso).HasPrecision(18, 2);
        entity.Property(e => e.TipoCambioEgreso).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.FolioMovimientoIngreso).HasMaxLength(50);
        entity.Property(e => e.ReferenciaIngreso).HasMaxLength(100);
        entity.Property(e => e.MontoIngreso).HasPrecision(18, 2);
        entity.Property(e => e.TipoCambioIngreso).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.FechaEgreso });
    }
}

internal sealed class BorderCrossingDeadheadMovementRecordConfiguration : IEntityTypeConfiguration<BorderCrossingDeadheadMovementRecord>
{
    public void Configure(EntityTypeBuilder<BorderCrossingDeadheadMovementRecord> entity)
    {
        entity.ToTable("BorderCrossingDeadheadMovements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserMovimientoEnFalso).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.Motivo).HasMaxLength(250);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdMovimientoTransfer });
    }
}

internal sealed class YardMovementRecordConfiguration : IEntityTypeConfiguration<YardMovementRecord>
{
    public void Configure(EntityTypeBuilder<YardMovementRecord> entity)
    {
        entity.ToTable("YardMovements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TipoMovimiento).HasMaxLength(50);
        entity.Property(e => e.HoraMovimiento).HasMaxLength(10);
        entity.Property(e => e.MinutosMovimiento).HasMaxLength(10);
        entity.Property(e => e.NombreOperador).HasMaxLength(150);
        entity.Property(e => e.Linea).HasMaxLength(50);
        entity.Property(e => e.TipoCarga).HasMaxLength(30).HasDefaultValue("CARGADA");
        entity.Property(e => e.UserMovimientoEnFalso).HasMaxLength(50);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.EstatusMovimiento).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.FechaMovimiento });
    }
}

internal sealed class PettyCashMovementHeaderRecordConfiguration : IEntityTypeConfiguration<PettyCashMovementHeaderRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashMovementHeaderRecord> entity)
    {
        entity.ToTable("PettyCashMovementHeaders", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.TipoComprobante).HasMaxLength(50);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.Neto).HasPrecision(18, 2);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.Fecha });
    }
}

internal sealed class PettyCashMovementTaxRecordConfiguration : IEntityTypeConfiguration<PettyCashMovementTaxRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashMovementTaxRecord> entity)
    {
        entity.ToTable("PettyCashMovementTaxes", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TipoImpuesto).HasMaxLength(50);
        entity.Property(e => e.Cargo).HasPrecision(18, 4);
        entity.Property(e => e.Porcentaje).HasPrecision(18, 4);
        entity.Property(e => e.Importe).HasPrecision(18, 2);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.IdMovimiento, e.IsDeleted });
    }
}
