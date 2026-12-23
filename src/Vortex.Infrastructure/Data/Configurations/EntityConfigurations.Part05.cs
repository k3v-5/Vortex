using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CustomerPaymentApplicationConfiguration : IEntityTypeConfiguration<CustomerPaymentApplication>
{
    public void Configure(EntityTypeBuilder<CustomerPaymentApplication> entity)
    {
        entity.ToTable("CustomerPaymentApplications", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ApplicationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PaymentMethodSat).HasMaxLength(10);
        entity.Property(e => e.ReferenceOrTrackingKey).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.Property(e => e.PreviousBalance).HasPrecision(18, 2);
        entity.Property(e => e.AmountApplied).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBalance).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
    }
}

internal sealed class VehiclePositionFixConfiguration : IEntityTypeConfiguration<VehiclePositionFix>
{
    public void Configure(EntityTypeBuilder<VehiclePositionFix> entity)
    {
        entity.ToTable("VehiclePositionFixes", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeviceId).HasMaxLength(100);
        entity.Property(e => e.ProviderName).HasMaxLength(50);
        entity.Property(e => e.LocationDescription).HasMaxLength(300);

        entity.HasOne(e => e.EngineMetrics)
        .WithOne(m => m.PositionFix)
        .HasForeignKey<VehicleEngineTelemetry>(m => m.VehiclePositionFixId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Alerts)
        .WithOne()
        .HasForeignKey(a => a.VehiclePositionFixId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class VehicleEngineTelemetryConfiguration : IEntityTypeConfiguration<VehicleEngineTelemetry>
{
    public void Configure(EntityTypeBuilder<VehicleEngineTelemetry> entity)
    {
        entity.ToTable("VehicleEngineTelemetries", "Fleet");
        entity.HasKey(e => e.Id);
    }
}

internal sealed class GeofenceConfiguration : IEntityTypeConfiguration<Geofence>
{
    public void Configure(EntityTypeBuilder<Geofence> entity)
    {
        entity.ToTable("Geofences", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GeofenceCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.GeofenceType).HasMaxLength(50);
        entity.Property(e => e.Category).HasMaxLength(50);
    }
}

internal sealed class TelemetryAlertEventConfiguration : IEntityTypeConfiguration<TelemetryAlertEvent>
{
    public void Configure(EntityTypeBuilder<TelemetryAlertEvent> entity)
    {
        entity.ToTable("TelemetryAlertEvents", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AlertType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Severity).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Message).HasMaxLength(500).IsRequired();
        entity.Property(e => e.GeofenceName).HasMaxLength(150);
        entity.Property(e => e.AcknowledgedBy).HasMaxLength(100);
    }
}

internal sealed class BorderCrossingTransferConfiguration : IEntityTypeConfiguration<BorderCrossingTransfer>
{
    public void Configure(EntityTypeBuilder<BorderCrossingTransfer> entity)
    {
        entity.ToTable("BorderCrossingTransfers", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(150);
        entity.Property(e => e.DestinationLocation).HasMaxLength(150);
        entity.Property(e => e.BorderPortName).HasMaxLength(150);
        entity.Property(e => e.CustomsBrokerName).HasMaxLength(150);
        entity.Property(e => e.EntryNumberOrPedimento).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.CrossingCost).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.DryRunChargeAmount).HasPrecision(18, 2);

        entity.HasMany(e => e.Segments)
        .WithOne(s => s.Transfer)
        .HasForeignKey(s => s.BorderCrossingTransferId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BorderCrossingSegmentConfiguration : IEntityTypeConfiguration<BorderCrossingSegment>
{
    public void Configure(EntityTypeBuilder<BorderCrossingSegment> entity)
    {
        entity.ToTable("BorderCrossingSegments", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SegmentName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class TripProfitabilityRecordConfiguration : IEntityTypeConfiguration<TripProfitabilityRecord>
{
    public void Configure(EntityTypeBuilder<TripProfitabilityRecord> entity)
    {
        entity.ToTable("TripProfitabilityRecords", "Analytics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.RouteName).HasMaxLength(200);
        entity.Property(e => e.ProfitabilityEvaluation).HasMaxLength(50);

        entity.Property(e => e.FreightRevenueMxn).HasPrecision(18, 2);
        entity.Property(e => e.AccessorialRevenueMxn).HasPrecision(18, 2);
        entity.Property(e => e.FuelCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.TollsCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.OperatorWagesMxn).HasPrecision(18, 2);
        entity.Property(e => e.BorderTransferCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.OtherDirectCostsMxn).HasPrecision(18, 2);
    }
}

internal sealed class AccidentClaimRecordConfiguration : IEntityTypeConfiguration<AccidentClaimRecord>
{
    public void Configure(EntityTypeBuilder<AccidentClaimRecord> entity)
    {
        entity.ToTable("AccidentClaimRecords", "Security");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InsuranceClaimNumber).HasMaxLength(100);
        entity.Property(e => e.InsuranceCompany).HasMaxLength(150);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(200);
        entity.Property(e => e.IncidentType).HasMaxLength(100);
        entity.Property(e => e.Severity).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50);

        entity.Property(e => e.TowingCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.TrafficFinesCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.MaintenanceRepairCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.InsuranceDeductibleCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.OperatorChargeAmountMxn).HasPrecision(18, 2);
    }
}

internal sealed class SecurityEscortMissionConfiguration : IEntityTypeConfiguration<SecurityEscortMission>
{
    public void Configure(EntityTypeBuilder<SecurityEscortMission> entity)
    {
        entity.ToTable("SecurityEscortMissions", "Security");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OrderFolio).HasMaxLength(50);
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.EscortType).HasMaxLength(100);
        entity.Property(e => e.HighRiskCorridorName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(50);
    }
}

internal sealed class RemoteEngineCutProtocolConfiguration : IEntityTypeConfiguration<RemoteEngineCutProtocol>
{
    public void Configure(EntityTypeBuilder<RemoteEngineCutProtocol> entity)
    {
        entity.ToTable("RemoteEngineCutProtocols", "Security");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TriggerReason).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ExecutionType).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50);
    }
}

internal sealed class VendorInvoiceConfiguration : IEntityTypeConfiguration<VendorInvoice>
{
    public void Configure(EntityTypeBuilder<VendorInvoice> entity)
    {
        entity.ToTable("VendorInvoices", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VendorLegalName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(50);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Uuid).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.PaymentMethod).HasMaxLength(10);
        entity.Property(e => e.PaymentForm).HasMaxLength(10);
        entity.Property(e => e.ExpenseCategory).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50);
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(50);
        entity.Property(e => e.ContraReciboFolio).HasMaxLength(50);
    }
}

internal sealed class VendorContraReciboConfiguration : IEntityTypeConfiguration<VendorContraRecibo>
{
    public void Configure(EntityTypeBuilder<VendorContraRecibo> entity)
    {
        entity.ToTable("VendorContraRecibos", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorLegalName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.ReceivedBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.PaymentReference).HasMaxLength(100);

        entity.HasMany(e => e.Items)
        .WithOne()
        .HasForeignKey(i => i.VendorContraReciboId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorContraReciboItemConfiguration : IEntityTypeConfiguration<VendorContraReciboItem>
{
    public void Configure(EntityTypeBuilder<VendorContraReciboItem> entity)
    {
        entity.ToTable("VendorContraReciboItems", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceSeries).HasMaxLength(50);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(100);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VendorPaymentScheduleConfiguration : IEntityTypeConfiguration<VendorPaymentSchedule>
{
    public void Configure(EntityTypeBuilder<VendorPaymentSchedule> entity)
    {
        entity.ToTable("VendorPaymentSchedules", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankAccountAlias).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.BankSpeiBatchReference).HasMaxLength(100);
    }
}

internal sealed class BankStatementItemConfiguration : IEntityTypeConfiguration<BankStatementItem>
{
    public void Configure(EntityTypeBuilder<BankStatementItem> entity)
    {
        entity.ToTable("BankStatementItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankReference).HasMaxLength(100);
        entity.Property(e => e.SpeiTrackingKey).HasMaxLength(100);
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}
