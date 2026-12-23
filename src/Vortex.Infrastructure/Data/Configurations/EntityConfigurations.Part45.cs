using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WarehouseMasterConfiguration : IEntityTypeConfiguration<WarehouseMaster>
{
    public void Configure(EntityTypeBuilder<WarehouseMaster> entity)
    {
        entity.ToTable("WarehouseMasters", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WarehouseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PhysicalAddress).HasMaxLength(300);
        entity.Property(e => e.ManagerEmployeeName).HasMaxLength(150);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseCode });
        entity.HasIndex(e => new { e.CompanyId, e.IsActive });
    }
}

internal sealed class WarehouseMovementDocumentConfiguration : IEntityTypeConfiguration<WarehouseMovementDocument>
{
    public void Configure(EntityTypeBuilder<WarehouseMovementDocument> entity)
    {
        entity.ToTable("WarehouseMovementDocuments", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceWarehouseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TargetWarehouseCode).HasMaxLength(50);
        entity.Property(e => e.VehicleEcoNumber).HasMaxLength(50);
        entity.Property(e => e.SupplierInvoiceNumber).HasMaxLength(100);
        entity.Property(e => e.SupplierInvoiceUuid).HasMaxLength(50);
        entity.Property(e => e.RequesterEmployeeName).HasMaxLength(150);
        entity.Property(e => e.DispatcherEmployeeName).HasMaxLength(150);
        entity.Property(e => e.ReceiverEmployeeName).HasMaxLength(150);
        entity.Property(e => e.TotalCostMxn).HasPrecision(18, 4);
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.Property(e => e.IntegrityHash).HasMaxLength(128);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasMany(e => e.Items)
        .WithOne()
        .HasForeignKey(e => e.MovementDocumentId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.SourceWarehouseId });
        entity.HasIndex(e => new { e.CompanyId, e.DocumentDateUtc });
        entity.HasIndex(e => new { e.CompanyId, e.DocumentType });
    }
}

internal sealed class WarehouseMovementItemConfiguration : IEntityTypeConfiguration<WarehouseMovementItem>
{
    public void Configure(EntityTypeBuilder<WarehouseMovementItem> entity)
    {
        entity.ToTable("WarehouseMovementItems", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPriceMxn).HasPrecision(18, 4);
        entity.Property(e => e.LineTotalMxn).HasPrecision(18, 4);
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.BatchNumber).HasMaxLength(100);
        entity.Property(e => e.StorageBin).HasMaxLength(100);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MovementDocumentId });
        entity.HasIndex(e => new { e.CompanyId, e.ProductId });
    }
}

internal sealed class WarehouseCyclicAuditConfiguration : IEntityTypeConfiguration<WarehouseCyclicAudit>
{
    public void Configure(EntityTypeBuilder<WarehouseCyclicAudit> entity)
    {
        entity.ToTable("WarehouseCyclicAudits", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuditFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WarehouseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuditorEmployeeName).HasMaxLength(150);
        entity.Property(e => e.SupervisorEmployeeName).HasMaxLength(150);
        entity.Property(e => e.NetDiscrepancyAmountMxn).HasPrecision(18, 4);
        entity.Property(e => e.SupervisorNotes).HasMaxLength(1000);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasMany(e => e.Lines)
        .WithOne()
        .HasForeignKey(e => e.CyclicAuditId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.AuditFolio });
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId });
        entity.HasIndex(e => new { e.CompanyId, e.ScheduledDateUtc });
    }
}

internal sealed class WarehouseCyclicAuditLineConfiguration : IEntityTypeConfiguration<WarehouseCyclicAuditLine>
{
    public void Configure(EntityTypeBuilder<WarehouseCyclicAuditLine> entity)
    {
        entity.ToTable("WarehouseCyclicAuditLines", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuditFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.TheoreticalStock).HasPrecision(18, 4);
        entity.Property(e => e.CountedPhysicalStock).HasPrecision(18, 4);
        entity.Property(e => e.DiscrepancyQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCostMxn).HasPrecision(18, 4);
        entity.Property(e => e.DiscrepancyAmountMxn).HasPrecision(18, 4);
        entity.Property(e => e.DiscrepancyReason).HasMaxLength(500);
        entity.Property(e => e.StorageBinLocation).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CyclicAuditId });
        entity.HasIndex(e => new { e.CompanyId, e.ProductId });
    }
}

internal sealed class WarehouseAuditLogConfiguration : IEntityTypeConfiguration<WarehouseAuditLog>
{
    public void Configure(EntityTypeBuilder<WarehouseAuditLog> entity)
    {
        entity.ToTable("WarehouseAuditLogs", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Details).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.AuditHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.EntityId });
        entity.HasIndex(e => new { e.CompanyId, e.TimestampUtc });
    }
}

internal sealed class CfdiBillingDocumentConfiguration : IEntityTypeConfiguration<CfdiBillingDocument>
{
    public void Configure(EntityTypeBuilder<CfdiBillingDocument> entity)
    {
        entity.ToTable("CfdiBillingDocuments", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Serie).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TipoComprobante).HasMaxLength(5).IsRequired();
        entity.Property(e => e.VersionCfdi).HasMaxLength(10).IsRequired();
        entity.Property(e => e.UuidSat).HasMaxLength(36);
        entity.Property(e => e.RfcEmisor).HasMaxLength(13).IsRequired();
        entity.Property(e => e.RazonSocialEmisor).HasMaxLength(250).IsRequired();
        entity.Property(e => e.RfcReceptor).HasMaxLength(13).IsRequired();
        entity.Property(e => e.RazonSocialReceptor).HasMaxLength(250).IsRequired();
        entity.Property(e => e.DomicilioFiscalReceptorCp).HasMaxLength(5).IsRequired();
        entity.Property(e => e.UsoCfdi).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.Descuento).HasPrecision(18, 2);
        entity.Property(e => e.ImpuestosTrasladados).HasPrecision(18, 2);
        entity.Property(e => e.ImpuestosRetenidos).HasPrecision(18, 2);
        entity.Property(e => e.Total).HasPrecision(18, 2);
        entity.Property(e => e.Moneda).HasMaxLength(5).IsRequired();
        entity.Property(e => e.TipoCambio).HasPrecision(18, 4);
        entity.Property(e => e.EstadoTimbrado).HasMaxLength(30).IsRequired();

        entity.HasOne(e => e.CartaPorteSupplement)
        .WithOne(c => c.BillingDocument)
        .HasForeignKey<CfdiCartaPorteSupplement>(c => c.CfdiBillingDocumentId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.CancellationRequests)
        .WithOne(c => c.BillingDocument)
        .HasForeignKey(c => c.CfdiBillingDocumentId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.Serie, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.UuidSat });
        entity.HasIndex(e => new { e.CompanyId, e.EstadoTimbrado });
    }
}

internal sealed class CfdiCartaPorteSupplementConfiguration : IEntityTypeConfiguration<CfdiCartaPorteSupplement>
{
    public void Configure(EntityTypeBuilder<CfdiCartaPorteSupplement> entity)
    {
        entity.ToTable("CfdiCartaPorteSupplements", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IdCcp).HasMaxLength(36).IsRequired();
        entity.Property(e => e.VersionCartaPorte).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TotalDistRecKm).HasPrecision(18, 2);
        entity.Property(e => e.OrigenRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.OrigenNombre).HasMaxLength(250).IsRequired();
        entity.Property(e => e.OrigenLatitud).HasPrecision(11, 7);
        entity.Property(e => e.OrigenLongitud).HasPrecision(11, 7);
        entity.Property(e => e.DestinoRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.DestinoNombre).HasMaxLength(250).IsRequired();
        entity.Property(e => e.DestinoLatitud).HasPrecision(11, 7);
        entity.Property(e => e.DestinoLongitud).HasPrecision(11, 7);
        entity.Property(e => e.PlacaTracto).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ConfigVehicular).HasMaxLength(20).IsRequired();
        entity.Property(e => e.OperadorNumLicencia).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PesoBrutoTotalKg).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.IdCcp });
    }
}

internal sealed class CfdiRetentionPaymentConfiguration : IEntityTypeConfiguration<CfdiRetentionPayment>
{
    public void Configure(EntityTypeBuilder<CfdiRetentionPayment> entity)
    {
        entity.ToTable("CfdiRetentionPayments", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FolioInt).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UuidSat).HasMaxLength(36);
        entity.Property(e => e.CveRetenc).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DescRetenc).HasMaxLength(250).IsRequired();
        entity.Property(e => e.RfcReceptor).HasMaxLength(13).IsRequired();
        entity.Property(e => e.NombreReceptor).HasMaxLength(250).IsRequired();
        entity.Property(e => e.MontoTotOperacion).HasPrecision(18, 2);
        entity.Property(e => e.MontoTotGrav).HasPrecision(18, 2);
        entity.Property(e => e.MontoTotExent).HasPrecision(18, 2);
        entity.Property(e => e.MontoTotRet).HasPrecision(18, 2);
        entity.Property(e => e.BaseRetencionIva).HasPrecision(18, 2);
        entity.Property(e => e.PorcentajeRetencionIva).HasPrecision(5, 2);
        entity.Property(e => e.EstadoTimbrado).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.FolioInt });
        entity.HasIndex(e => new { e.CompanyId, e.UuidSat });
    }
}

internal sealed class CfdiCancellationRequestConfiguration : IEntityTypeConfiguration<CfdiCancellationRequest>
{
    public void Configure(EntityTypeBuilder<CfdiCancellationRequest> entity)
    {
        entity.ToTable("CfdiCancellationRequests", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UuidOriginal).HasMaxLength(36).IsRequired();
        entity.Property(e => e.MotivoCancelacion).HasMaxLength(5).IsRequired();
        entity.Property(e => e.FolioSustitucionUuid).HasMaxLength(36);
        entity.Property(e => e.JustificacionCancelacion).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.EstatusCancelacion).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SolicitadoPor).HasMaxLength(100).IsRequired();
        entity.Property(e => e.HashSeguridad).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.UuidOriginal });
        entity.HasIndex(e => new { e.CompanyId, e.EstatusCancelacion });
    }
}

internal sealed class CfdiCatalogUsoConfiguration : IEntityTypeConfiguration<CfdiCatalogUso>
{
    public void Configure(EntityTypeBuilder<CfdiCatalogUso> entity)
    {
        entity.ToTable("CfdiCatalogUsos", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Clave).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Descripcion).HasMaxLength(250).IsRequired();
        entity.HasIndex(e => e.Clave).IsUnique();
    }
}

internal sealed class CfdiAuditLogConfiguration : IEntityTypeConfiguration<CfdiAuditLog>
{
    public void Configure(EntityTypeBuilder<CfdiAuditLog> entity)
    {
        entity.ToTable("CfdiAuditLogs", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentFolioOrUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ActionTaken).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CryptographicHash).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DocumentFolioOrUuid });
        entity.HasIndex(e => new { e.CompanyId, e.TimestampUtc });
    }
}

internal sealed class TrailerBrakeOrderConfiguration : IEntityTypeConfiguration<TrailerBrakeOrder>
{
    public void Configure(EntityTypeBuilder<TrailerBrakeOrder> entity)
    {
        entity.ToTable("TrailerBrakeOrders", "TrailerMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Subtype).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MaintenanceType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MechanicName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}
