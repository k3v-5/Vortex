using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TravelExpenseVoucherTaxConfiguration : IEntityTypeConfiguration<TravelExpenseVoucherTax>
{
    public void Configure(EntityTypeBuilder<TravelExpenseVoucherTax> entity)
    {
        entity.ToTable("TravelExpenseVoucherTaxes", "TravelExpense");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaxType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TaxRate).HasColumnType("decimal(8,4)");
        entity.Property(e => e.BaseAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TravelExpenseConceptPolicyConfiguration : IEntityTypeConfiguration<TravelExpenseConceptPolicy>
{
    public void Configure(EntityTypeBuilder<TravelExpenseConceptPolicy> entity)
    {
        entity.ToTable("TravelExpenseConceptPolicies", "TravelExpense");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DailyCapAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);
    }
}

internal sealed class TravelExpenseAttachmentConfiguration : IEntityTypeConfiguration<TravelExpenseAttachment>
{
    public void Configure(EntityTypeBuilder<TravelExpenseAttachment> entity)
    {
        entity.ToTable("TravelExpenseAttachments", "TravelExpense");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100);
        entity.Property(e => e.FileHashSha256).HasMaxLength(64);
        entity.Property(e => e.UploadedBy).HasMaxLength(80);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripSettlementMasterConfiguration : IEntityTypeConfiguration<TripSettlementMaster>
{
    public void Configure(EntityTypeBuilder<TripSettlementMaster> entity)
    {
        entity.ToTable("TripSettlementMasters", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VehiclePlate).HasMaxLength(20);
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(30);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40);
        entity.Property(e => e.LoadedDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EmptyDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.GrossFreightBilledAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CommissionPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.CommissionAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EmptyKmEarningsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalBonusesAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalPerceptionsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAdvancesDeductedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalExpensesDeductedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FuelExcessDeductionAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDeductionsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetPayableAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FirstAuthorizerName).HasMaxLength(120);
        entity.Property(e => e.SecondAuthorizerName).HasMaxLength(120);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(64);
        entity.Property(e => e.Observations).HasMaxLength(500);

        entity.HasMany(e => e.Expenses)
        .WithOne(d => d.TripSettlementMaster)
        .HasForeignKey(d => d.TripSettlementMasterId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Bonuses)
        .WithOne(b => b.TripSettlementMaster)
        .HasForeignKey(b => b.TripSettlementMasterId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.AuditModifications)
        .WithOne(m => m.TripSettlementMaster)
        .HasForeignKey(m => m.TripSettlementMasterId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TripSettlementExpenseDetailConfiguration : IEntityTypeConfiguration<TripSettlementExpenseDetail>
{
    public void Configure(EntityTypeBuilder<TripSettlementExpenseDetail> entity)
    {
        entity.ToTable("TripSettlementExpenseDetails", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ReferenceDocument).HasMaxLength(80);
        entity.Property(e => e.Justification).HasMaxLength(300);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripSettlementBonusItemConfiguration : IEntityTypeConfiguration<TripSettlementBonusItem>
{
    public void Configure(EntityTypeBuilder<TripSettlementBonusItem> entity)
    {
        entity.ToTable("TripSettlementBonusItems", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CalculatedKpiValue).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TargetKpiValue).HasColumnType("decimal(18,2)");
        entity.Property(e => e.BonusAmount).HasColumnType("decimal(18,2)");

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripSettlementAuditModificationConfiguration : IEntityTypeConfiguration<TripSettlementAuditModification>
{
    public void Configure(EntityTypeBuilder<TripSettlementAuditModification> entity)
    {
        entity.ToTable("TripSettlementAuditModifications", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReasonForChange).HasMaxLength(300).IsRequired();
        entity.Property(e => e.PreviousNetPayable).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NewNetPayable).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RequestedByUsername).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ApprovedByDirectorName).HasMaxLength(120);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PartnerSettlementMasterConfiguration : IEntityTypeConfiguration<PartnerSettlementMaster>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementMaster> entity)
    {
        entity.ToTable("PartnerSettlementMasters", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PartnerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.PartnerTradeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AssignedTractorPlate).HasMaxLength(20);
        entity.Property(e => e.GrossFreightAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ManagementFeePercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.ManagementFeeAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxRetainedIvaAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxRetainedIsrAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SubtotalPartnerEarnings).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalFuelDeductionsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalTollsDeductionsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalInsuranceAndMaintenanceDeductions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalPartnerDeductionsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetPayableToPartner).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FirstAuthorizerName).HasMaxLength(120);
        entity.Property(e => e.SecondAuthorizerName).HasMaxLength(120);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(64);
        entity.Property(e => e.Observations).HasMaxLength(500);

        entity.HasMany(e => e.TripItems)
        .WithOne(t => t.PartnerSettlementMaster)
        .HasForeignKey(t => t.PartnerSettlementMasterId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.PartnerExpenses)
        .WithOne(x => x.PartnerSettlementMaster)
        .HasForeignKey(x => x.PartnerSettlementMasterId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PartnerSettlementTripDetailConfiguration : IEntityTypeConfiguration<PartnerSettlementTripDetail>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementTripDetail> entity)
    {
        entity.ToTable("PartnerSettlementTripDetails", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40);
        entity.Property(e => e.RouteOrigin).HasMaxLength(120);
        entity.Property(e => e.RouteDestination).HasMaxLength(120);
        entity.Property(e => e.DistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FreightBilledAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ManagementFeeAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetTripCredit).HasColumnType("decimal(18,2)");

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PartnerSettlementExpenseDetailConfiguration : IEntityTypeConfiguration<PartnerSettlementExpenseDetail>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementExpenseDetail> entity)
    {
        entity.ToTable("PartnerSettlementExpenseDetails", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ReferenceInvoiceFolio).HasMaxLength(80);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripTrackingControlMasterConfiguration : IEntityTypeConfiguration<TripTrackingControlMaster>
{
    public void Configure(EntityTypeBuilder<TripTrackingControlMaster> entity)
    {
        entity.ToTable("TripTrackingControlMasters", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30);
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150);
        entity.Property(e => e.VehiclePlate).HasMaxLength(20);
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(30);
        entity.Property(e => e.TrailerPlate).HasMaxLength(20);
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(30);
        entity.Property(e => e.OriginCity).HasMaxLength(100);
        entity.Property(e => e.DestinationCity).HasMaxLength(100);
        entity.Property(e => e.CurrentCheckpointName).HasMaxLength(120);
        entity.Property(e => e.LastLocationDescription).HasMaxLength(250);
        entity.Property(e => e.FirstControllerName).HasMaxLength(100);
        entity.Property(e => e.SecondSupervisorName).HasMaxLength(100);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);

        entity.Property(e => e.TotalDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CoveredDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RemainingDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.LastLatitude).HasColumnType("decimal(11,8)");
        entity.Property(e => e.LastLongitude).HasColumnType("decimal(11,8)");
        entity.Property(e => e.LastSpeedKph).HasColumnType("decimal(8,2)");
        entity.Property(e => e.LastFuelLevelPercentage).HasColumnType("decimal(5,2)");

        entity.HasMany(e => e.Checkpoints)
        .WithOne(c => c.TripTrackingControlMaster)
        .HasForeignKey(c => c.TripTrackingControlMasterId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Incidents)
        .WithOne(i => i.TripTrackingControlMaster)
        .HasForeignKey(i => i.TripTrackingControlMasterId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.GpsPositions)
        .WithOne(g => g.TripTrackingControlMaster)
        .HasForeignKey(g => g.TripTrackingControlMasterId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TripTrackingRouteCheckpointConfiguration : IEntityTypeConfiguration<TripTrackingRouteCheckpoint>
{
    public void Configure(EntityTypeBuilder<TripTrackingRouteCheckpoint> entity)
    {
        entity.ToTable("TripTrackingRouteCheckpoints", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(60);
        entity.Property(e => e.DistanceKmFromOrigin).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Latitude).HasColumnType("decimal(11,8)");
        entity.Property(e => e.Longitude).HasColumnType("decimal(11,8)");
    }
}

internal sealed class TripTrackingIncidentLogConfiguration : IEntityTypeConfiguration<TripTrackingIncidentLog>
{
    public void Configure(EntityTypeBuilder<TripTrackingIncidentLog> entity)
    {
        entity.ToTable("TripTrackingIncidentLogs", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ReportedByUsername).HasMaxLength(80);
        entity.Property(e => e.LocationName).HasMaxLength(150);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(500);
        entity.Property(e => e.ResolvedByUsername).HasMaxLength(80);
        entity.Property(e => e.Latitude).HasColumnType("decimal(11,8)");
        entity.Property(e => e.Longitude).HasColumnType("decimal(11,8)");
    }
}
