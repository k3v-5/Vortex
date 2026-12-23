using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PettyCashMovementDetailRecordConfiguration : IEntityTypeConfiguration<PettyCashMovementDetailRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashMovementDetailRecord> entity)
    {
        entity.ToTable("PettyCashMovementDetails", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Proveedor).HasMaxLength(200);
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.Concepto).HasMaxLength(250);
        entity.Property(e => e.TipoComprobante).HasMaxLength(50).HasDefaultValue("FACTURA");
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.SubTotal).HasPrecision(18, 2);
        entity.Property(e => e.Neto).HasPrecision(18, 2);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdMovimiento });
    }
}

internal sealed class PettyCashCashMovementRecordConfiguration : IEntityTypeConfiguration<PettyCashCashMovementRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashCashMovementRecord> entity)
    {
        entity.ToTable("PettyCashCashMovements", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.TipoComprobante).HasMaxLength(50).HasDefaultValue("SIN COMPROBANTE");
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.SubTotal).HasPrecision(18, 2);
        entity.Property(e => e.Neto).HasPrecision(18, 2);
        entity.Property(e => e.Concepto).HasMaxLength(250);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdCajaChica });
    }
}

internal sealed class ForeignTrailerInterchangeMovementRecordConfiguration : IEntityTypeConfiguration<ForeignTrailerInterchangeMovementRecord>
{
    public void Configure(EntityTypeBuilder<ForeignTrailerInterchangeMovementRecord> entity)
    {
        entity.ToTable("ForeignTrailerInterchangeMovements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TipoMovimiento).HasMaxLength(100);
        entity.Property(e => e.SubtipoMovimiento).HasMaxLength(100);
        entity.Property(e => e.ImporteMovimiento).HasPrecision(18, 2);
        entity.Property(e => e.Moneda).HasMaxLength(20).HasDefaultValue("PESOS");
        entity.Property(e => e.TipoDeCambio).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.SubCliente).HasMaxLength(150);
        entity.Property(e => e.Agencia).HasMaxLength(150);
        entity.Property(e => e.Destino).HasMaxLength(150);
        entity.Property(e => e.Ruta).HasMaxLength(150);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdUnidad });
    }
}

internal sealed class ForeignTrailerLarmontMovementRecordConfiguration : IEntityTypeConfiguration<ForeignTrailerLarmontMovementRecord>
{
    public void Configure(EntityTypeBuilder<ForeignTrailerLarmontMovementRecord> entity)
    {
        entity.ToTable("ForeignTrailerExtendedMovements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SubtipoMovimiento).HasMaxLength(100);
        entity.Property(e => e.ImporteMovimiento).HasPrecision(18, 2);
        entity.Property(e => e.Moneda).HasMaxLength(20).HasDefaultValue("PESOS");
        entity.Property(e => e.TipoDeCambio).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.Colocador).HasMaxLength(100);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.SubCliente).HasMaxLength(150);
        entity.Property(e => e.Agencia).HasMaxLength(150);
        entity.Property(e => e.Destino).HasMaxLength(150);
        entity.Property(e => e.Ruta).HasMaxLength(150);
        entity.Property(e => e.TipoRuta).HasMaxLength(50);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdUnidad });
    }
}

internal sealed class AdvancedYardContainerMovementRecordConfiguration : IEntityTypeConfiguration<AdvancedYardContainerMovementRecord>
{
    public void Configure(EntityTypeBuilder<AdvancedYardContainerMovementRecord> entity)
    {
        entity.ToTable("AdvancedYardContainerMovements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.KmInicial).HasPrecision(18, 2);
        entity.Property(e => e.KmFinal).HasPrecision(18, 2);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.NoContenedor).HasMaxLength(50);
        entity.Property(e => e.Booking).HasMaxLength(50);
        entity.Property(e => e.Sello).HasMaxLength(50);
        entity.Property(e => e.CodigoPostal).HasMaxLength(20);
        entity.Property(e => e.Importe).HasPrecision(18, 2);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.Fecha });
    }
}
