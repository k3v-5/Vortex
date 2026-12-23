using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TeamDriverAdvanceSettlementConfiguration : IEntityTypeConfiguration<TeamDriverAdvanceSettlement>
{
    public void Configure(EntityTypeBuilder<TeamDriverAdvanceSettlement> entity)
    {
        entity.ToTable("TeamDriverAdvanceSettlements", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PrimaryDriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SecondaryDriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TotalAdvanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.PrimaryDriverSplitPercentage).HasPrecision(18, 2);
        entity.Property(e => e.SecondaryDriverSplitPercentage).HasPrecision(18, 2);
        entity.Property(e => e.PrimaryDriverDeductionAmount).HasPrecision(18, 2);
        entity.Property(e => e.SecondaryDriverDeductionAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettledBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId });
    }
}

internal sealed class RouteFixedCashAdvancePolicyConfiguration : IEntityTypeConfiguration<RouteFixedCashAdvancePolicy>
{
    public void Configure(EntityTypeBuilder<RouteFixedCashAdvancePolicy> entity)
    {
        entity.ToTable("RouteFixedCashAdvancePolicies", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PolicyCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.VehicleTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CargoType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FixedAdvanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxAdvanceAllowed).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PolicyCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.RouteId, e.IsActive });
    }
}

internal sealed class CashAdvanceAuditLogConfiguration : IEntityTypeConfiguration<CashAdvanceAuditLog>
{
    public void Configure(EntityTypeBuilder<CashAdvanceAuditLog> entity)
    {
        entity.ToTable("CashAdvanceAuditLogs", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Details).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IpAddress).HasMaxLength(50);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.EntityId });
        entity.HasIndex(e => new { e.CompanyId, e.PerformedAtUtc });
    }
}

internal sealed class TripInTransitModificationConfiguration : IEntityTypeConfiguration<TripInTransitModification>
{
    public void Configure(EntityTypeBuilder<TripInTransitModification> entity)
    {
        entity.ToTable("TripInTransitModifications", "TripAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WaybillNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PreviousTractorCode).HasMaxLength(50);
        entity.Property(e => e.PreviousTrailerCode).HasMaxLength(50);
        entity.Property(e => e.PreviousSecondaryTrailerCode).HasMaxLength(50);
        entity.Property(e => e.PreviousOperatorName).HasMaxLength(150);
        entity.Property(e => e.PreviousRouteName).HasMaxLength(150);
        entity.Property(e => e.NewTractorCode).HasMaxLength(50);
        entity.Property(e => e.NewTrailerCode).HasMaxLength(50);
        entity.Property(e => e.NewSecondaryTrailerCode).HasMaxLength(50);
        entity.Property(e => e.NewOperatorName).HasMaxLength(150);
        entity.Property(e => e.NewRouteName).HasMaxLength(150);
        entity.Property(e => e.ModificationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Reason).HasMaxLength(500).IsRequired();
        entity.Property(e => e.OperationalStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.AuditDigestSha256).HasMaxLength(128);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.WaybillNumber });
        entity.HasIndex(e => new { e.CompanyId, e.ModificationType, e.IsAuthorized });
    }
}

internal sealed class TripScheduleAdjustmentConfiguration : IEntityTypeConfiguration<TripScheduleAdjustment>
{
    public void Configure(EntityTypeBuilder<TripScheduleAdjustment> entity)
    {
        entity.ToTable("TripScheduleAdjustments", "TripAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WaybillNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ScheduleEventType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeviationHours).HasPrecision(10, 2);
        entity.Property(e => e.AdjustmentLocationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Justification).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DelayReasonCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClientNotificationMethod).HasMaxLength(50);
        entity.Property(e => e.CancellationReason).HasMaxLength(500);
        entity.Property(e => e.AuditDigestSha256).HasMaxLength(128);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.ScheduleEventType });
        entity.HasIndex(e => new { e.CompanyId, e.AdjustedDateTimeUtc });
    }
}

internal sealed class TripRequiredSupplyConfiguration : IEntityTypeConfiguration<TripRequiredSupply>
{
    public void Configure(EntityTypeBuilder<TripRequiredSupply> entity)
    {
        entity.ToTable("TripRequiredSupplies", "TripAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ItemName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DefaultRequiredQuantity).HasPrecision(12, 2);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ItemCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ItemCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ItemCategory, e.IsActive });
    }
}

internal sealed class TripSupplyDispersionConfiguration : IEntityTypeConfiguration<TripSupplyDispersion>
{
    public void Configure(EntityTypeBuilder<TripSupplyDispersion> entity)
    {
        entity.ToTable("TripSupplyDispersions", "TripAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WaybillNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplyName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DispersedQuantity).HasPrecision(12, 2);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SerialNumbersOrTags).HasMaxLength(500);
        entity.Property(e => e.DispersedToOperatorName).HasMaxLength(150);
        entity.Property(e => e.SubcontractorVendorName).HasMaxLength(200);
        entity.Property(e => e.DispersionStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispersedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuditNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.DispersionStatus });
    }
}

internal sealed class TripMovementTypeConfiguration : IEntityTypeConfiguration<TripMovementType>
{
    public void Configure(EntityTypeBuilder<TripMovementType> entity)
    {
        entity.ToTable("TripMovementTypes", "TripAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatorRateAmount).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MovementCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.IsActive });
    }
}

internal sealed class TripEmptyConceptConfiguration : IEntityTypeConfiguration<TripEmptyConcept>
{
    public void Configure(EntityTypeBuilder<TripEmptyConcept> entity)
    {
        entity.ToTable("TripEmptyConcepts", "TripAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DefaultRate).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.IsActive });
    }
}

internal sealed class TripInTransitAuditLogConfiguration : IEntityTypeConfiguration<TripInTransitAuditLog>
{
    public void Configure(EntityTypeBuilder<TripInTransitAuditLog> entity)
    {
        entity.ToTable("TripInTransitAuditLogs", "TripAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WaybillNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FieldName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PreviousValue).HasMaxLength(500);
        entity.Property(e => e.NewValue).HasMaxLength(500);
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.IntegrityHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.EventTimestampUtc });
        entity.HasIndex(e => new { e.CompanyId, e.ActionType });
    }
}

internal sealed class SpecializedPartnerSettlementConfiguration : IEntityTypeConfiguration<SpecializedPartnerSettlement>
{
    public void Configure(EntityTypeBuilder<SpecializedPartnerSettlement> entity)
    {
        entity.ToTable("SpecializedPartnerSettlements", "PartnerSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartnerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PartnerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalFreightRevenue).HasPrecision(18, 2);
        entity.Property(e => e.FuelDeductionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.TollDeductionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaintenanceDeductionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.OtherExpensesAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManagementFeePercentage).HasPrecision(8, 2);
        entity.Property(e => e.ManagementFeeAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);
        entity.Property(e => e.SettlementStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.DeauthorizedBy).HasMaxLength(100);
        entity.Property(e => e.DeauthorizationReason).HasMaxLength(500);
        entity.Property(e => e.AuditDigestSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.VoucherToken).HasMaxLength(64).IsRequired();
        entity.Property(e => e.BankDisbursementFolio).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PartnerId });
        entity.HasIndex(e => new { e.CompanyId, e.SettlementStatus });
        entity.HasMany(e => e.TripDetails).WithOne(d => d.PartnerSettlement).HasForeignKey(d => d.SpecializedPartnerSettlementId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.DeductibleExpenses).WithOne(x => x.PartnerSettlement).HasForeignKey(x => x.SpecializedPartnerSettlementId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SpecializedPartnerTripItemConfiguration : IEntityTypeConfiguration<SpecializedPartnerTripItem>
{
    public void Configure(EntityTypeBuilder<SpecializedPartnerTripItem> entity)
    {
        entity.ToTable("SpecializedPartnerTripItems", "PartnerSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WaybillNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.FreightAmount).HasPrecision(18, 2);
        entity.Property(e => e.FuelExpenseAmount).HasPrecision(18, 2);
        entity.Property(e => e.TollExpenseAmount).HasPrecision(18, 2);
        entity.Property(e => e.OperatorWageAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetContributionAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExclusionReason).HasMaxLength(500);
        entity.Property(e => e.ExcludedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SpecializedPartnerSettlementId });
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
    }
}
