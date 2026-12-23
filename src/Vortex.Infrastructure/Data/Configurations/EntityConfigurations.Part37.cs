using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CustomerShippingOrderConfiguration : IEntityTypeConfiguration<CustomerShippingOrder>
{
    public void Configure(EntityTypeBuilder<CustomerShippingOrder> entity)
    {
        entity.ToTable("CustomerShippingOrders", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AgreementFolio).HasMaxLength(50);
        entity.Property(e => e.OriginLocationName).HasMaxLength(200);
        entity.Property(e => e.DestinationLocationName).HasMaxLength(200);
        entity.Property(e => e.RouteDescription).HasMaxLength(300);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CargoClassification).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BookingReference).HasMaxLength(50);
        entity.Property(e => e.ContainerNumber).HasMaxLength(50);
        entity.Property(e => e.SealNumbers).HasMaxLength(200);
        entity.Property(e => e.ClientInternalFolio).HasMaxLength(50);
        entity.Property(e => e.PurchaseOrderNumber).HasMaxLength(50);
        entity.Property(e => e.SpecialTransportConditions).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InvoiceSeriesFolio).HasMaxLength(50);
        entity.Property(e => e.TotalWeightKg).HasPrecision(12, 2);
        entity.Property(e => e.TotalVolumeM3).HasPrecision(10, 2);
        entity.Property(e => e.TotalDeclaredValue).HasPrecision(18, 2);
        entity.Property(e => e.FreightRateAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManeuversAmount).HasPrecision(18, 2);
        entity.Property(e => e.OtherChargesAmount).HasPrecision(18, 2);
        entity.Property(e => e.FreightRateUsd).HasPrecision(18, 2);
        entity.Property(e => e.ManeuversUsd).HasPrecision(18, 2);
        entity.Property(e => e.OtherChargesUsd).HasPrecision(18, 2);
        entity.Property(e => e.TaxRateVat).HasPrecision(8, 4);
        entity.Property(e => e.RetentionRateVat).HasPrecision(8, 4);
        entity.Property(e => e.UsaCommercialInvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.EdiTransactionType).HasMaxLength(30);
        entity.Property(e => e.ExternalPartnerEdiId).HasMaxLength(50);
        entity.Property(e => e.ExternalSystemFolio).HasMaxLength(50);
        entity.Property(e => e.DispatchDigitalSealSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.ScheduledLoadingDate });

        entity.HasMany(e => e.CargoItems)
        .WithOne(c => c.ShippingOrder)
        .HasForeignKey(c => c.ShippingOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.VehicleAssignments)
        .WithOne(v => v.ShippingOrder)
        .HasForeignKey(v => v.ShippingOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.DocumentAttachments)
        .WithOne(d => d.ShippingOrder)
        .HasForeignKey(d => d.ShippingOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.EdiTransactions)
        .WithOne(t => t.ShippingOrder)
        .HasForeignKey(t => t.ShippingOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.MachinerySpec)
        .WithOne(m => m.ShippingOrder)
        .HasForeignKey<ShippingOrderMachinerySpec>(m => m.ShippingOrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ShippingOrderCargoItemConfiguration : IEntityTypeConfiguration<ShippingOrderCargoItem>
{
    public void Configure(EntityTypeBuilder<ShippingOrderCargoItem> entity)
    {
        entity.ToTable("ShippingOrderCargoItems", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatPackagingCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(12, 3);
        entity.Property(e => e.WeightKg).HasPrecision(12, 2);
        entity.Property(e => e.DeclaredValue).HasPrecision(18, 2);
        entity.Property(e => e.HazardousMaterialCode).HasMaxLength(30);
        entity.Property(e => e.PackagingMaterialDescription).HasMaxLength(200);
        entity.Property(e => e.TariffFraction).HasMaxLength(30);
        entity.Property(e => e.CustomsPedimento).HasMaxLength(50);
        entity.Property(e => e.ForeignTradeUuid).HasMaxLength(80);
        entity.Property(e => e.TrackingGuideNumber).HasMaxLength(50);
        entity.Property(e => e.CofeprisSector).HasMaxLength(100);
        entity.Property(e => e.ActiveIngredientName).HasMaxLength(200);
        entity.Property(e => e.ChemicalName).HasMaxLength(200);
        entity.Property(e => e.GenericProductName).HasMaxLength(200);
        entity.Property(e => e.DistinctiveBrandName).HasMaxLength(200);
        entity.Property(e => e.ManufacturerName).HasMaxLength(200);
        entity.Property(e => e.DrugBatchNumber).HasMaxLength(50);
        entity.Property(e => e.PharmaceuticalForm).HasMaxLength(100);
        entity.Property(e => e.SanitaryRegistrationNumber).HasMaxLength(100);
        entity.Property(e => e.ImportPermitNumber).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.SatProductServiceCode });
    }
}

internal sealed class ShippingOrderVehicleAssignmentConfiguration : IEntityTypeConfiguration<ShippingOrderVehicleAssignment>
{
    public void Configure(EntityTypeBuilder<ShippingOrderVehicleAssignment> entity)
    {
        entity.ToTable("ShippingOrderVehicleAssignments", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentFolio).HasMaxLength(50);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorPlateNumber).HasMaxLength(30);
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerPlateNumber).HasMaxLength(30);
        entity.Property(e => e.TrailerType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SecondaryTrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DollyEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AssignedBy).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ReleaseNotes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.TractorUnitId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.DriverEmployeeId });
    }
}

internal sealed class ShippingOrderEdiIntegrationConfiguration : IEntityTypeConfiguration<ShippingOrderEdiIntegration>
{
    public void Configure(EntityTypeBuilder<ShippingOrderEdiIntegration> entity)
    {
        entity.ToTable("ShippingOrderEdiIntegrations", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransactionSetId).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Direction).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PartnerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ControlNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AcknowledgementCode).HasMaxLength(10);
        entity.Property(e => e.ErrorMessage).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.PartnerCode, e.ControlNumber });
    }
}

internal sealed class ShippingOrderDocumentAttachmentConfiguration : IEntityTypeConfiguration<ShippingOrderDocumentAttachment>
{
    public void Configure(EntityTypeBuilder<ShippingOrderDocumentAttachment> entity)
    {
        entity.ToTable("ShippingOrderDocumentAttachments", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginalFileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId, e.DocumentCategory });
    }
}

internal sealed class ShippingOrderMachinerySpecConfiguration : IEntityTypeConfiguration<ShippingOrderMachinerySpec>
{
    public void Configure(EntityTypeBuilder<ShippingOrderMachinerySpec> entity)
    {
        entity.ToTable("ShippingOrderMachinerySpecs", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MachineryType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.OperatingWeightTons).HasPrecision(10, 2);
        entity.Property(e => e.LengthMeters).HasPrecision(10, 2);
        entity.Property(e => e.WidthMeters).HasPrecision(10, 2);
        entity.Property(e => e.HeightMeters).HasPrecision(10, 2);
        entity.Property(e => e.OverweightPermitFolio).HasMaxLength(50);
        entity.Property(e => e.EscortFolio).HasMaxLength(50);
        entity.Property(e => e.SpecialTiedownRequirements).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
    }
}

internal sealed class OperationalRouteConfiguration : IEntityTypeConfiguration<OperationalRoute>
{
    public void Configure(EntityTypeBuilder<OperationalRoute> entity)
    {
        entity.ToTable("OperationalRoutes", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RouteCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000);
        entity.Property(e => e.OriginLocationName).HasMaxLength(200);
        entity.Property(e => e.DestinationLocationName).HasMaxLength(200);
        entity.Property(e => e.DistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTransitHours).HasPrecision(18, 2);
        entity.Property(e => e.StandardTollCost).HasPrecision(18, 2);
        entity.Property(e => e.FullTollCost).HasPrecision(18, 2);
        entity.Property(e => e.RouteType).HasMaxLength(50);
        entity.Property(e => e.SctAuthorizedRouteCode).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.RouteCode }).IsUnique();
    }
}

internal sealed class RouteSubSegmentConfiguration : IEntityTypeConfiguration<RouteSubSegment>
{
    public void Configure(EntityTypeBuilder<RouteSubSegment> entity)
    {
        entity.ToTable("RouteSubSegments", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SegmentCode).HasMaxLength(50);
        entity.Property(e => e.OriginPointName).HasMaxLength(200);
        entity.Property(e => e.DestinationPointName).HasMaxLength(200);
        entity.Property(e => e.DistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.RoadType).HasMaxLength(50);
        entity.Property(e => e.TollCost).HasPrecision(18, 2);
        entity.Property(e => e.HighwayName).HasMaxLength(200);
        entity.Property(e => e.ConcessionaireName).HasMaxLength(200);
        entity.Property(e => e.MaxAllowedSpeedKmH).HasPrecision(18, 2);
        entity.HasOne(e => e.Route)
        .WithMany(r => r.SubSegments)
        .HasForeignKey(e => e.RouteId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.RouteId, e.SequenceOrder });
    }
}

internal sealed class RouteCheckpointConfiguration : IEntityTypeConfiguration<RouteCheckpoint>
{
    public void Configure(EntityTypeBuilder<RouteCheckpoint> entity)
    {
        entity.ToTable("RouteCheckpoints", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CheckpointCode).HasMaxLength(50);
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CheckpointType).HasMaxLength(50);
        entity.Property(e => e.TagIaveIdentifier).HasMaxLength(50);
        entity.HasOne(e => e.Route)
        .WithMany(r => r.Checkpoints)
        .HasForeignKey(e => e.RouteId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.RouteId, e.SequenceOrder });
    }
}

internal sealed class RouteGeofenceConfiguration : IEntityTypeConfiguration<RouteGeofence>
{
    public void Configure(EntityTypeBuilder<RouteGeofence> entity)
    {
        entity.ToTable("RouteGeofences", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GeofenceCode).HasMaxLength(50);
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.GeofenceType).HasMaxLength(50);
        entity.Property(e => e.ActionOnDeviation).HasMaxLength(50);
        entity.HasOne(e => e.Route)
        .WithMany(r => r.Geofences)
        .HasForeignKey(e => e.RouteId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.RouteId });
    }
}

internal sealed class RouteTransitTimeMatrixConfiguration : IEntityTypeConfiguration<RouteTransitTimeMatrix>
{
    public void Configure(EntityTypeBuilder<RouteTransitTimeMatrix> entity)
    {
        entity.ToTable("RouteTransitTimeMatrices", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VehicleConfigurationType).HasMaxLength(50);
        entity.Property(e => e.CargoType).HasMaxLength(50);
        entity.Property(e => e.MinTransitHours).HasPrecision(18, 2);
        entity.Property(e => e.MaxTransitHours).HasPrecision(18, 2);
        entity.Property(e => e.MaxSpeedHighwayKmH).HasPrecision(18, 2);
        entity.Property(e => e.MaxSpeedUrbanKmH).HasPrecision(18, 2);
        entity.Property(e => e.MaxContinuousDrivingHours).HasPrecision(18, 2);
        entity.Property(e => e.RestrictedHoursStart).HasMaxLength(10);
        entity.Property(e => e.RestrictedHoursEnd).HasMaxLength(10);
        entity.HasOne(e => e.Route)
        .WithMany(r => r.TransitTimeMatrices)
        .HasForeignKey(e => e.RouteId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.RouteId, e.VehicleConfigurationType });
    }
}
