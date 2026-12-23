using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CustomerPaymentApplicationRecordConfiguration : IEntityTypeConfiguration<CustomerPaymentApplicationRecord>
{
    public void Configure(EntityTypeBuilder<CustomerPaymentApplicationRecord> entity)
    {
        entity.ToTable("CustomerPaymentApplicationRecords", "CustomerBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClienteNombre).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MontoTotalAplicado).HasPrecision(18, 4);
        entity.Property(e => e.MontoComision).HasPrecision(18, 4);
        entity.Property(e => e.MontoCompensacion).HasPrecision(18, 4);
        entity.Property(e => e.SaldoRestanteDeposito).HasPrecision(18, 4);
        entity.Property(e => e.TokenAplicacion).HasMaxLength(100);
        entity.Property(e => e.Estatus).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DepositoId });
        entity.HasOne(e => e.Deposito)
        .WithMany(d => d.Aplicaciones)
        .HasForeignKey(e => e.DepositoId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CustomerPaymentApplicationItemRecordConfiguration : IEntityTypeConfiguration<CustomerPaymentApplicationItemRecord>
{
    public void Configure(EntityTypeBuilder<CustomerPaymentApplicationItemRecord> entity)
    {
        entity.ToTable("CustomerPaymentApplicationItemRecords", "CustomerBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SerieDR).HasMaxLength(20);
        entity.Property(e => e.FolioDR).HasMaxLength(50);
        entity.Property(e => e.UuidFactura).HasMaxLength(100);
        entity.Property(e => e.MonedaDR).HasMaxLength(10);
        entity.Property(e => e.EquivalenciaDR).HasPrecision(18, 6);
        entity.Property(e => e.ImpSaldoAnt).HasPrecision(18, 4);
        entity.Property(e => e.ImpPagado).HasPrecision(18, 4);
        entity.Property(e => e.ImpSaldoInsoluto).HasPrecision(18, 4);
        entity.Property(e => e.ObjetoImpDR).HasMaxLength(10);
        entity.Property(e => e.BaseIva16).HasPrecision(18, 4);
        entity.Property(e => e.ImporteIva16).HasPrecision(18, 4);
        entity.Property(e => e.RetencionIva4).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.AplicacionId, e.FacturaId });
        entity.HasOne(e => e.Aplicacion)
        .WithMany(a => a.Partidas)
        .HasForeignKey(e => e.AplicacionId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CfdiPaymentComplementRepConfiguration : IEntityTypeConfiguration<CfdiPaymentComplementRep>
{
    public void Configure(EntityTypeBuilder<CfdiPaymentComplementRep> entity)
    {
        entity.ToTable("CfdiPaymentComplementReps", "CustomerBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Serie).HasMaxLength(20);
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.FormaPagoSat).HasMaxLength(10);
        entity.Property(e => e.MonedaPago).HasMaxLength(10);
        entity.Property(e => e.TipoCambioPago).HasPrecision(18, 6);
        entity.Property(e => e.MontoTotal).HasPrecision(18, 4);
        entity.Property(e => e.RfcEmisor).HasMaxLength(20);
        entity.Property(e => e.NombreEmisor).HasMaxLength(200);
        entity.Property(e => e.RfcReceptor).HasMaxLength(20);
        entity.Property(e => e.NombreReceptor).HasMaxLength(200);
        entity.Property(e => e.UuidSat).HasMaxLength(100);
        entity.Property(e => e.EstatusTimbrado).HasMaxLength(50);
        entity.Property(e => e.TotalTrasladosBaseIva16).HasPrecision(18, 4);
        entity.Property(e => e.TotalTrasladosIva16).HasPrecision(18, 4);
        entity.Property(e => e.TotalRetencionesIva).HasPrecision(18, 4);
        entity.Property(e => e.TotalRetencionesIsr).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.UuidSat });
        entity.HasOne(e => e.Aplicacion)
        .WithOne(a => a.ComplementoPago)
        .HasForeignKey<CfdiPaymentComplementRep>(e => e.AplicacionId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PaymentComplementDoctoRelacionadoConfiguration : IEntityTypeConfiguration<PaymentComplementDoctoRelacionado>
{
    public void Configure(EntityTypeBuilder<PaymentComplementDoctoRelacionado> entity)
    {
        entity.ToTable("PaymentComplementDoctoRelacionados", "CustomerBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IdDocumentoDR).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SerieDR).HasMaxLength(20);
        entity.Property(e => e.FolioDR).HasMaxLength(50);
        entity.Property(e => e.MonedaDR).HasMaxLength(10);
        entity.Property(e => e.EquivalenciaDR).HasPrecision(18, 6);
        entity.Property(e => e.ImpSaldoAnt).HasPrecision(18, 4);
        entity.Property(e => e.ImpPagado).HasPrecision(18, 4);
        entity.Property(e => e.ImpSaldoInsoluto).HasPrecision(18, 4);
        entity.Property(e => e.ObjetoImpDR).HasMaxLength(10);
        entity.Property(e => e.BaseIva16DR).HasPrecision(18, 4);
        entity.Property(e => e.ImporteIva16DR).HasPrecision(18, 4);
        entity.Property(e => e.RetencionIvaDR).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.ComplementoId, e.IdDocumentoDR });
        entity.HasOne(e => e.Complemento)
        .WithMany(c => c.DocumentosRelacionados)
        .HasForeignKey(e => e.ComplementoId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class DepositDocumentAttachmentConfiguration : IEntityTypeConfiguration<DepositDocumentAttachment>
{
    public void Configure(EntityTypeBuilder<DepositDocumentAttachment> entity)
    {
        entity.ToTable("DepositDocumentAttachments", "CustomerBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TipoDocumento).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NombreArchivo).HasMaxLength(255).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.HashSha256).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DepositoId });
        entity.HasOne(e => e.Deposito)
        .WithMany(d => d.Documentos)
        .HasForeignKey(e => e.DepositoId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CustomerPaymentAuditLogConfiguration : IEntityTypeConfiguration<CustomerPaymentAuditLog>
{
    public void Configure(EntityTypeBuilder<CustomerPaymentAuditLog> entity)
    {
        entity.ToTable("CustomerPaymentAuditLogs", "CustomerBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Entidad).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Accion).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Usuario).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IpAddress).HasMaxLength(50);
        entity.Property(e => e.DigestSha256).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.Entidad, e.EntidadId });
    }
}

internal sealed class TrailerLineOwnerConfiguration : IEntityTypeConfiguration<TrailerLineOwner>
{
    public void Configure(EntityTypeBuilder<TrailerLineOwner> entity)
    {
        entity.ToTable("TrailerLineOwners", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LineCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LineName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ScacCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Country).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ContactEmail).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.DefaultDailyPerDiemUsd).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.LineCode }).IsUnique();
    }
}

internal sealed class TrailerInterchangeRecordConfiguration : IEntityTypeConfiguration<TrailerInterchangeRecord>
{
    public void Configure(EntityTypeBuilder<TrailerInterchangeRecord> entity)
    {
        entity.ToTable("TrailerInterchangeRecords", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InterchangeFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InterchangeType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlateNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PlateState).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TrailerType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(200);
        entity.Property(e => e.TransferCarrierName).HasMaxLength(150);
        entity.Property(e => e.YardLocationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectionBay).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SealNumber1).HasMaxLength(100);
        entity.Property(e => e.SealNumber2).HasMaxLength(100);
        entity.Property(e => e.SealStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalEstimatedRepairCostUsd).HasPrecision(18, 2);
        entity.Property(e => e.InspectorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DriverSignatureToken).HasMaxLength(128);
        entity.Property(e => e.InspectorSignatureToken).HasMaxLength(128);
        entity.Property(e => e.EirDigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.InterchangeFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Status });

        entity.HasOne(e => e.TrailerLineOwner)
        .WithMany(l => l.Interchanges)
        .HasForeignKey(e => e.TrailerLineOwnerId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TrailerDamageRecordConfiguration : IEntityTypeConfiguration<TrailerDamageRecord>
{
    public void Configure(EntityTypeBuilder<TrailerDamageRecord> entity)
    {
        entity.ToTable("TrailerDamageRecords", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DamageSeverity).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DamageLocation).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SpecificComponent).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ResponsibleParty).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EstimatedRepairCostUsd).HasPrecision(18, 2);
        entity.Property(e => e.PhotographicEvidenceUrl).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.TrailerInterchangeRecordId });

        entity.HasOne(e => e.TrailerInterchangeRecord)
        .WithMany(i => i.Damages)
        .HasForeignKey(e => e.TrailerInterchangeRecordId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.DamageClassification)
        .WithMany()
        .HasForeignKey(e => e.DamageClassificationId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class TrailerDamageClassificationConfiguration : IEntityTypeConfiguration<TrailerDamageClassification>
{
    public void Configure(EntityTypeBuilder<TrailerDamageClassification> entity)
    {
        entity.ToTable("TrailerDamageClassifications", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClassificationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClassificationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DefaultSeverity).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EstimatedStandardCostUsd).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ClassificationCode }).IsUnique();
    }
}

internal sealed class ForeignTrailerYardMovementConfiguration : IEntityTypeConfiguration<ForeignTrailerYardMovement>
{
    public void Configure(EntityTypeBuilder<ForeignTrailerYardMovement> entity)
    {
        entity.ToTable("ForeignTrailerYardMovements", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceYardLocation).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationYardLocation).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SourceBayNumber).HasMaxLength(50);
        entity.Property(e => e.DestinationBayNumber).HasMaxLength(50);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(200);
        entity.Property(e => e.RelatedOrderFolio).HasMaxLength(50);
        entity.Property(e => e.PerDiemRateUsd).HasPrecision(18, 2);
        entity.Property(e => e.TotalDemurrageAmountUsd).HasPrecision(18, 2);
        entity.Property(e => e.DemurrageStatus).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.MovementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });

        entity.HasOne(e => e.TrailerLineOwner)
        .WithMany(l => l.Movements)
        .HasForeignKey(e => e.TrailerLineOwnerId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class InterchangeAuthorizedTractorConfiguration : IEntityTypeConfiguration<InterchangeAuthorizedTractor>
{
    public void Configure(EntityTypeBuilder<InterchangeAuthorizedTractor> entity)
    {
        entity.ToTable("InterchangeAuthorizedTractors", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VinNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlateNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DotNumber).HasMaxLength(50);
        entity.Property(e => e.McNumber).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber }).IsUnique();
    }
}
