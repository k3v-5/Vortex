using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TransferCustomsCrossingConfiguration : IEntityTypeConfiguration<TransferCustomsCrossing>
{
    public void Configure(EntityTypeBuilder<TransferCustomsCrossing> entity)
    {
        entity.ToTable("TransferCustomsCrossings", "InternationalDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50);
        entity.Property(e => e.Trailer1Code).HasMaxLength(50);
        entity.Property(e => e.Trailer2Code).HasMaxLength(50);
        entity.Property(e => e.TransferDriverFullName).HasMaxLength(200);
        entity.Property(e => e.DriverGafeteUnico).HasMaxLength(50);
        entity.Property(e => e.DriverFastCardId).HasMaxLength(50);
        entity.Property(e => e.ThirdPartyCarrierName).HasMaxLength(200);
        entity.Property(e => e.CustomsBridgeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomsPortCode).HasMaxLength(20);
        entity.Property(e => e.OriginLocation).HasMaxLength(200);
        entity.Property(e => e.DestinationLocation).HasMaxLength(200);
        entity.Property(e => e.DodaQrBarcode).HasMaxLength(500);
        entity.Property(e => e.MexicanCustomsPedimentoNumber).HasMaxLength(50);
        entity.Property(e => e.UsCustomsEntryNumber).HasMaxLength(50);
        entity.Property(e => e.SecuritySealNumber).HasMaxLength(50);
        entity.Property(e => e.CrossingCost).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DryRunReason).HasMaxLength(300);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.CrossingType });

        entity.HasMany(e => e.Checkpoints)
        .WithOne(c => c.TransferCrossing)
        .HasForeignKey(c => c.TransferCrossingId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TransferCustomsCrossingCheckpointConfiguration : IEntityTypeConfiguration<TransferCustomsCrossingCheckpoint>
{
    public void Configure(EntityTypeBuilder<TransferCustomsCrossingCheckpoint> entity)
    {
        entity.ToTable("TransferCustomsCrossingCheckpoints", "InternationalDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CheckpointStage).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LocationName).HasMaxLength(200);
        entity.Property(e => e.Latitude).HasPrecision(10, 6);
        entity.Property(e => e.Longitude).HasPrecision(10, 6);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.ReportedByUser).HasMaxLength(100).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TransferCrossingId });
    }
}

internal sealed class BridgeCrossingTariffConfiguration : IEntityTypeConfiguration<BridgeCrossingTariff>
{
    public void Configure(EntityTypeBuilder<BridgeCrossingTariff> entity)
    {
        entity.ToTable("BridgeCrossingTariffs", "InternationalDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ThirdPartyCarrierName).HasMaxLength(200);
        entity.Property(e => e.CustomsBridgeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BaseAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetentionPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.CustomsBridgeName, e.ServiceType });
    }
}

internal sealed class CustomsManeuverVoucherConfiguration : IEntityTypeConfiguration<CustomsManeuverVoucher>
{
    public void Configure(EntityTypeBuilder<CustomsManeuverVoucher> entity)
    {
        entity.ToTable("CustomsManeuverVouchers", "InternationalDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProviderName).HasMaxLength(200);
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50);
        entity.Property(e => e.OperatorFullName).HasMaxLength(200);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetentionPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CancellationReason).HasMaxLength(300);
        entity.Property(e => e.CancelledBy).HasMaxLength(100);
        entity.Property(e => e.QrCodePayload).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class ManeuverVoucherReconciliationConfiguration : IEntityTypeConfiguration<ManeuverVoucherReconciliation>
{
    public void Configure(EntityTypeBuilder<ManeuverVoucherReconciliation> entity)
    {
        entity.ToTable("ManeuverVoucherReconciliations", "InternationalDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProviderName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ProviderRfc).HasMaxLength(20);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.InvoiceTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManeuverVoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VoucherTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.DiscrepancyAmount).HasPrecision(18, 2);
        entity.Property(e => e.ReconciledBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CxPPaymentReference).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceUuid });
        entity.HasIndex(e => new { e.CompanyId, e.ManeuverVoucherId });

        entity.HasOne(e => e.ManeuverVoucher)
        .WithMany()
        .HasForeignKey(e => e.ManeuverVoucherId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CustomerFreightOrderConfiguration : IEntityTypeConfiguration<CustomerFreightOrder>
{
    public void Configure(EntityTypeBuilder<CustomerFreightOrder> entity)
    {
        entity.ToTable("CustomerFreightOrders", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BookingReference).HasMaxLength(100);
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustomerPurchaseOrder).HasMaxLength(100);
        entity.Property(e => e.CommercialAgreementCode).HasMaxLength(50);
        entity.Property(e => e.CommercialAgreementName).HasMaxLength(150);
        entity.Property(e => e.OriginLocationName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.OriginAddress).HasMaxLength(250);
        entity.Property(e => e.DestinationLocationName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DestinationAddress).HasMaxLength(250);
        entity.Property(e => e.ContainerNumber).HasMaxLength(50);
        entity.Property(e => e.ContainerType).HasMaxLength(30);
        entity.Property(e => e.TotalWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedKm).HasPrecision(18, 2);
        entity.Property(e => e.FreightRateAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetentionPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50);
        entity.Property(e => e.AssignedTractorCode).HasMaxLength(30);
        entity.Property(e => e.AssignedTrailerCode).HasMaxLength(30);
        entity.Property(e => e.AssignedDriverFullName).HasMaxLength(150);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(36);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.CloningToken).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.Property(e => e.ConfirmationDigitalSealSha256).HasMaxLength(128);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.ScheduledLoadingDateUtc });

        entity.HasMany(e => e.Products)
        .WithOne(p => p.FreightOrder)
        .HasForeignKey(p => p.FreightOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Charges)
        .WithOne(c => c.FreightOrder)
        .HasForeignKey(c => c.FreightOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Attachments)
        .WithOne(a => a.FreightOrder)
        .HasForeignKey(a => a.FreightOrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class FreightOrderItemProductConfiguration : IEntityTypeConfiguration<FreightOrderItemProduct>
{
    public void Configure(EntityTypeBuilder<FreightOrderItemProduct> entity)
    {
        entity.ToTable("FreightOrderItemProducts", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);
        entity.Property(e => e.SatUnitCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.WeightKg).HasPrecision(18, 2);
        entity.Property(e => e.VolumeM3).HasPrecision(18, 2);
        entity.Property(e => e.SatPackagingCode).HasMaxLength(20);
        entity.Property(e => e.HazMatCode).HasMaxLength(30);
        entity.Property(e => e.CustomsPedimentoNumber).HasMaxLength(30);
        entity.Property(e => e.EstimatedValueMxn).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => e.FreightOrderId);
    }
}

internal sealed class FreightOrderCommercialChargeConfiguration : IEntityTypeConfiguration<FreightOrderCommercialCharge>
{
    public void Configure(EntityTypeBuilder<FreightOrderCommercialCharge> entity)
    {
        entity.ToTable("FreightOrderCommercialCharges", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetentionPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.InvoiceUuid).HasMaxLength(36);

        entity.HasIndex(e => e.FreightOrderId);
    }
}

internal sealed class FreightOrderAttachmentConfiguration : IEntityTypeConfiguration<FreightOrderAttachment>
{
    public void Configure(EntityTypeBuilder<FreightOrderAttachment> entity)
    {
        entity.ToTable("FreightOrderAttachments", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20);
        entity.Property(e => e.StorageUrl).HasMaxLength(500);
        entity.Property(e => e.MimeType).HasMaxLength(100);
        entity.Property(e => e.UploadedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.HashSha256).HasMaxLength(128);

        entity.HasIndex(e => e.FreightOrderId);
    }
}

internal sealed class FreightOrderCloningLogConfiguration : IEntityTypeConfiguration<FreightOrderCloningLog>
{
    public void Configure(EntityTypeBuilder<FreightOrderCloningLog> entity)
    {
        entity.ToTable("FreightOrderCloningLogs", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SourceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TargetFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClonedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.SourceFreightOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.TargetFreightOrderId });
    }
}
