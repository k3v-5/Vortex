using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FuelCardVoucherAuditLogConfiguration : IEntityTypeConfiguration<FuelCardVoucherAuditLog>
{
    public void Configure(EntityTypeBuilder<FuelCardVoucherAuditLog> entity)
    {
        entity.ToTable("FuelCardVoucherAuditLogs", "FuelCardsAndVouchers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SecurityVerificationDigest).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId });
        entity.HasIndex(e => new { e.CompanyId, e.ActionType });
        entity.HasIndex(e => new { e.CompanyId, e.EventTimestampUtc });
    }
}

internal sealed class TollBoothMasterConfiguration : IEntityTypeConfiguration<TollBoothMaster>
{
    public void Configure(EntityTypeBuilder<TollBoothMaster> entity)
    {
        entity.ToTable("TollBoothMasters", "TollBooths");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BoothCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Concessionaire).HasMaxLength(100).IsRequired();
        entity.Property(e => e.HighwaySection).HasMaxLength(200).IsRequired();
        entity.Property(e => e.State).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Municipality).HasMaxLength(100);
        entity.Property(e => e.Latitude).HasPrecision(10, 6);
        entity.Property(e => e.Longitude).HasPrecision(10, 6);
        entity.Property(e => e.Rate2Axles).HasPrecision(18, 2);
        entity.Property(e => e.Rate3Axles).HasPrecision(18, 2);
        entity.Property(e => e.Rate4Axles).HasPrecision(18, 2);
        entity.Property(e => e.Rate5Axles).HasPrecision(18, 2);
        entity.Property(e => e.Rate6Axles).HasPrecision(18, 2);
        entity.Property(e => e.Rate7Axles).HasPrecision(18, 2);
        entity.Property(e => e.Rate8Axles).HasPrecision(18, 2);
        entity.Property(e => e.Rate9Axles).HasPrecision(18, 2);
        entity.Property(e => e.IaveCode).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BoothCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Concessionaire });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class IaveTagTransactionConfiguration : IEntityTypeConfiguration<IaveTagTransaction>
{
    public void Configure(EntityTypeBuilder<IaveTagTransaction> entity)
    {
        entity.ToTable("IaveTagTransactions", "TollBooths");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TagNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehicleUnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LaneNumber).HasMaxLength(30);
        entity.Property(e => e.DebitedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TagProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoicedAmount).HasPrecision(18, 2);
        entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
        entity.Property(e => e.CfdiUuid).HasMaxLength(50);
        entity.Property(e => e.SecurityDigest).HasMaxLength(128);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizationNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TagNumber, e.CrossingDateTimeUtc });
        entity.HasIndex(e => new { e.CompanyId, e.VehicleUnitNumber });
        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationStatus });
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
    }
}

internal sealed class TollConcessionCfdiReconciliationConfiguration : IEntityTypeConfiguration<TollConcessionCfdiReconciliation>
{
    public void Configure(EntityTypeBuilder<TollConcessionCfdiReconciliation> entity)
    {
        entity.ToTable("TollConcessionCfdiReconciliations", "TollBooths");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConcessionaireRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ConcessionaireName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceSeriesFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExpectedAmount).HasPrecision(18, 2);
        entity.Property(e => e.InvoicedAmount).HasPrecision(18, 2);
        entity.Property(e => e.DifferenceAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CfdiUuid });
        entity.HasIndex(e => new { e.CompanyId, e.IaveTagTransactionId });
        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationStatus });
    }
}

internal sealed class TollClearanceDisputeConfiguration : IEntityTypeConfiguration<TollClearanceDispute>
{
    public void Configure(EntityTypeBuilder<TollClearanceDispute> entity)
    {
        entity.ToTable("TollClearanceDisputes", "TollBooths");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DisputeFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DisputeType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClaimedAmount).HasPrecision(18, 2);
        entity.Property(e => e.RefundedAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConcessionaireTicketNumber).HasMaxLength(100);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(500);
        entity.Property(e => e.RegisteredBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DisputeFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.IaveTagTransactionId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class TollTripLiquidationAssignmentConfiguration : IEntityTypeConfiguration<TollTripLiquidationAssignment>
{
    public void Configure(EntityTypeBuilder<TollTripLiquidationAssignment> entity)
    {
        entity.ToTable("TollTripLiquidationAssignments", "TollBooths");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AmountApplied).HasPrecision(18, 2);
        entity.Property(e => e.LiquidationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettlementNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.IaveTagTransactionId });
        entity.HasIndex(e => new { e.CompanyId, e.LiquidationStatus });
    }
}

internal sealed class TollReconciliationAuditLogConfiguration : IEntityTypeConfiguration<TollReconciliationAuditLog>
{
    public void Configure(EntityTypeBuilder<TollReconciliationAuditLog> entity)
    {
        entity.ToTable("TollReconciliationAuditLogs", "TollBooths");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Details).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SecurityHash).HasMaxLength(128).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId });
        entity.HasIndex(e => new { e.CompanyId, e.Action });
        entity.HasIndex(e => new { e.CompanyId, e.PerformedAtUtc });
    }
}

internal sealed class FleetAccessoryMasterConfiguration : IEntityTypeConfiguration<FleetAccessoryMaster>
{
    public void Configure(EntityTypeBuilder<FleetAccessoryMaster> entity)
    {
        entity.ToTable("FleetAccessories", "FleetAccessories");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FamilyClassification).HasMaxLength(100);
        entity.Property(e => e.SubClassification).HasMaxLength(100);
        entity.Property(e => e.DefaultLocation).HasMaxLength(150);
        entity.Property(e => e.EstimatedValueMxn).HasPrecision(18, 2);
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Category });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class VehicleAccessoryAssignmentConfiguration : IEntityTypeConfiguration<VehicleAccessoryAssignment>
{
    public void Configure(EntityTypeBuilder<VehicleAccessoryAssignment> entity)
    {
        entity.ToTable("VehicleAccessoryAssignments", "FleetAccessories");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccessoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccessoryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VehicleEcoNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.CustodianEmployeeName).HasMaxLength(150);
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.BrandModel).HasMaxLength(150);
        entity.Property(e => e.InstalledKilometers).HasPrecision(18, 2);
        entity.Property(e => e.AssignedQuantity).HasPrecision(18, 2);
        entity.Property(e => e.AcquisitionCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AccessoryId });
        entity.HasIndex(e => new { e.CompanyId, e.VehicleUnitId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class AccessoryInspectionComplianceConfiguration : IEntityTypeConfiguration<AccessoryInspectionCompliance>
{
    public void Configure(EntityTypeBuilder<AccessoryInspectionCompliance> entity)
    {
        entity.ToTable("AccessoryInspectionCompliances", "FleetAccessories");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InspectionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehicleEcoNumber).HasMaxLength(50);
        entity.Property(e => e.InspectionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccessoryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DiscrepancyReason).HasMaxLength(500);
        entity.Property(e => e.InspectorName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.InspectionFolio });
        entity.HasIndex(e => new { e.CompanyId, e.VehicleUnitId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class AccessoryTransferLogConfiguration : IEntityTypeConfiguration<AccessoryTransferLog>
{
    public void Configure(EntityTypeBuilder<AccessoryTransferLog> entity)
    {
        entity.ToTable("AccessoryTransferLogs", "FleetAccessories");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccessoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginIdentifier).HasMaxLength(100);
        entity.Property(e => e.DestinationIdentifier).HasMaxLength(100);
        entity.Property(e => e.PreviousCustodianName).HasMaxLength(150);
        entity.Property(e => e.NewCustodianName).HasMaxLength(150);
        entity.Property(e => e.Reason).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.TransferDateUtc });
    }
}

internal sealed class AccessoryAuditLogConfiguration : IEntityTypeConfiguration<AccessoryAuditLog>
{
    public void Configure(EntityTypeBuilder<AccessoryAuditLog> entity)
    {
        entity.ToTable("AccessoryAuditLogs", "FleetAccessories");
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

internal sealed class FleetAccessoryClassificationConfiguration : IEntityTypeConfiguration<FleetAccessoryClassification>
{
    public void Configure(EntityTypeBuilder<FleetAccessoryClassification> entity)
    {
        entity.ToTable("FleetAccessoryClassifications", "FleetAccessories");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClassificationKind).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ClassificationKind, e.Name });
    }
}
