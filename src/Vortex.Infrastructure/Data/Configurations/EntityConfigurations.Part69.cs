using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FuelLoadingEventConfiguration : IEntityTypeConfiguration<FuelLoadingEvent>
{
    public void Configure(EntityTypeBuilder<FuelLoadingEvent> entity)
    {
        entity.ToTable("FuelLoadingEvents", "FuelDispatches");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LoadingFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehicleCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FuelCardNumber).HasMaxLength(50);
        entity.Property(e => e.TicketNumber).HasMaxLength(50);
        entity.Property(e => e.AuthorizationCode).HasMaxLength(50);
        entity.Property(e => e.GasStationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LitersLoaded).HasPrecision(18, 2);
        entity.Property(e => e.CostPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.TotalCost).HasPrecision(18, 2);
        entity.Property(e => e.OdometerAtLoading).HasPrecision(18, 2);
        entity.Property(e => e.PreviousOdometer).HasPrecision(18, 2);
        entity.Property(e => e.KilometersTraveled).HasPrecision(18, 2);
        entity.Property(e => e.EfficiencyKmL).HasPrecision(10, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.LoadingFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio, e.Status });
    }
}

internal sealed class FuelGasStationDispensaryConfiguration : IEntityTypeConfiguration<FuelGasStationDispensary>
{
    public void Configure(EntityTypeBuilder<FuelGasStationDispensary> entity)
    {
        entity.ToTable("FuelGasStationDispensaries", "FuelDispatches");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.StationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SupplierRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SupplierCommercialName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CrePermitNumber).HasMaxLength(100);
        entity.Property(e => e.HighwayLocation).HasMaxLength(200);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Latitude).HasPrecision(10, 7);
        entity.Property(e => e.Longitude).HasPrecision(10, 7);
        entity.HasIndex(e => new { e.CompanyId, e.StationCode }).IsUnique();
    }
}

internal sealed class FuelPriceAgreementConfiguration : IEntityTypeConfiguration<FuelPriceAgreement>
{
    public void Configure(EntityTypeBuilder<FuelPriceAgreement> entity)
    {
        entity.ToTable("FuelPriceAgreements", "FuelDispatches");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContractedPricePerLiter).HasPrecision(18, 4);
        entity.Property(e => e.WholesaleDiscountPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.NetPricePerLiter).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.GasStationId, e.IsActive });
    }
}

internal sealed class FuelInvoiceConciliationMatchConfiguration : IEntityTypeConfiguration<FuelInvoiceConciliationMatch>
{
    public void Configure(EntityTypeBuilder<FuelInvoiceConciliationMatch> entity)
    {
        entity.ToTable("FuelInvoiceConciliationMatches", "FuelDispatches");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SupplierInvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SupplierRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InvoicedLiters).HasPrecision(18, 2);
        entity.Property(e => e.InvoicedAmount).HasPrecision(18, 2);
        entity.Property(e => e.DispatchedLiters).HasPrecision(18, 2);
        entity.Property(e => e.DispatchedAmount).HasPrecision(18, 2);
        entity.Property(e => e.VarianceLiters).HasPrecision(18, 2);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 2);
        entity.Property(e => e.MatchStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CxpFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid });
    }
}

internal sealed class FuelTelemetryEcmComparisonConfiguration : IEntityTypeConfiguration<FuelTelemetryEcmComparison>
{
    public void Configure(EntityTypeBuilder<FuelTelemetryEcmComparison> entity)
    {
        entity.ToTable("FuelTelemetryEcmComparisons", "FuelDispatches");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VehicleCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EcmFuelConsumedLiters).HasPrecision(18, 2);
        entity.Property(e => e.ActualPumpLoadedLiters).HasPrecision(18, 2);
        entity.Property(e => e.VarianceLiters).HasPrecision(18, 2);
        entity.Property(e => e.VariancePercentage).HasPrecision(8, 2);
        entity.Property(e => e.EcmEfficiencyKmL).HasPrecision(10, 4);
        entity.Property(e => e.CalculatedEfficiencyKmL).HasPrecision(10, 4);
        entity.Property(e => e.DeviationSeverity).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.VehicleCode, e.TripFolio });
    }
}

internal sealed class BillingInvoiceMasterConfiguration : IEntityTypeConfiguration<BillingInvoiceMaster>
{
    public void Configure(EntityTypeBuilder<BillingInvoiceMaster> entity)
    {
        entity.ToTable("BillingInvoiceMasters", "AdvancedBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Series).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100);
        entity.Property(e => e.ClientRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ClientBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PaymentForm).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CfdiUse).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatPercentage).HasPrecision(8, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionVatPercentage).HasPrecision(8, 2);
        entity.Property(e => e.RetentionVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionIsrPercentage).HasPrecision(8, 2);
        entity.Property(e => e.RetentionIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.PendingBalance).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ClientId });
        entity.HasIndex(e => e.FiscalUuid);

        entity.HasMany(e => e.Items)
        .WithOne()
        .HasForeignKey(i => i.InvoiceMasterId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.OrderLinks)
        .WithOne()
        .HasForeignKey(l => l.InvoiceMasterId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BillingInvoiceItemConfiguration : IEntityTypeConfiguration<BillingInvoiceItem>
{
    public void Configure(EntityTypeBuilder<BillingInvoiceItem> entity)
    {
        entity.ToTable("BillingInvoiceItems", "AdvancedBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
    }
}

internal sealed class BillingOrderLinkConfiguration : IEntityTypeConfiguration<BillingOrderLink>
{
    public void Configure(EntityTypeBuilder<BillingOrderLink> entity)
    {
        entity.ToTable("BillingOrderLinks", "AdvancedBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(200);
        entity.Property(e => e.DestinationLocation).HasMaxLength(200);
        entity.Property(e => e.BilledOrderAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
    }
}

internal sealed class BillingConceptGroupConfiguration : IEntityTypeConfiguration<BillingConceptGroup>
{
    public void Configure(EntityTypeBuilder<BillingConceptGroup> entity)
    {
        entity.ToTable("BillingConceptGroups", "AdvancedBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GroupCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DefaultSatProductCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DefaultSatUnitCode).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.GroupCode });
    }
}

internal sealed class BillingClientFrequencyConfigConfiguration : IEntityTypeConfiguration<BillingClientFrequencyConfig>
{
    public void Configure(EntityTypeBuilder<BillingClientFrequencyConfig> entity)
    {
        entity.ToTable("BillingClientFrequencyConfigs", "AdvancedBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClientBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.FrequencyType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MaxCreditAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ClientId });
    }
}

internal sealed class BillingCancellationRecordConfiguration : IEntityTypeConfiguration<BillingCancellationRecord>
{
    public void Configure(EntityTypeBuilder<BillingCancellationRecord> entity)
    {
        entity.ToTable("BillingCancellationRecords", "AdvancedBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CancellationMotive).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReplacementUuid).HasMaxLength(100);
        entity.Property(e => e.CancellationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceMasterId });
    }
}

internal sealed class BillingVaultDocumentConfiguration : IEntityTypeConfiguration<BillingVaultDocument>
{
    public void Configure(EntityTypeBuilder<BillingVaultDocument> entity)
    {
        entity.ToTable("BillingVaultDocuments", "AdvancedBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceiverRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.FileName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.HashSha256).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid });
    }
}
internal sealed class TerminalYardFacilityConfiguration : IEntityTypeConfiguration<TerminalYardFacility>
{
    public void Configure(EntityTypeBuilder<TerminalYardFacility> entity)
    {
        entity.ToTable("TerminalYardFacilities", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LocationAddress).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Latitude).HasPrecision(10, 7);
        entity.Property(e => e.Longitude).HasPrecision(10, 7);
        entity.Property(e => e.OperatingHours).HasMaxLength(100);
        entity.Property(e => e.ManagerContact).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class TerminalYardParkingSpotConfiguration : IEntityTypeConfiguration<TerminalYardParkingSpot>
{
    public void Configure(EntityTypeBuilder<TerminalYardParkingSpot> entity)
    {
        entity.ToTable("TerminalYardParkingSpots", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SpotName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BlockZone).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OccupyingUnitNumber).HasMaxLength(50);
        entity.Property(e => e.OccupyingVinOrSerial).HasMaxLength(100);
        entity.Property(e => e.OccupyingTrailerNumber).HasMaxLength(50);
        entity.Property(e => e.LastMovementFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.YardFacilityId, e.SpotNumber });
        entity.HasOne(e => e.YardFacility)
        .WithMany(y => y.ParkingSpots)
        .HasForeignKey(e => e.YardFacilityId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
