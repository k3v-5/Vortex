using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TripMasterLogOperationalSummaryRecordConfiguration : IEntityTypeConfiguration<TripMasterLogOperationalSummaryRecord>
{
    public void Configure(EntityTypeBuilder<TripMasterLogOperationalSummaryRecord> entity)
    {
        entity.ToTable("TripMasterLogOperationalSummaryRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripMasterLogOperationalSummaryRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BusinessUnitName).HasMaxLength(100);
        entity.Property(e => e.RouteName).HasMaxLength(200);
        entity.Property(e => e.OriginLocation).HasMaxLength(150);
        entity.Property(e => e.DestinationLocation).HasMaxLength(150);
        entity.Property(e => e.FinalSectionId).HasMaxLength(50);
        entity.Property(e => e.EmptyDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.LoadedDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.TotalTollCost).HasPrecision(18, 4);
        entity.Property(e => e.ContainerSize).HasMaxLength(50);
        entity.Property(e => e.AssignmentStatus).HasMaxLength(50);
        entity.Property(e => e.SpecialConsiderations).HasMaxLength(500);
        entity.Property(e => e.OperatorObservations).HasMaxLength(500);
        entity.Property(e => e.OperationsObservations).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripId }).HasDatabaseName("IX_TripMasterLogOperationalSummaryRecords_Company_Trip");
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio }).HasDatabaseName("IX_TripMasterLogOperationalSummaryRecords_Company_Folio");
    }
}

internal sealed class TripMasterPreLogConversionRecordConfiguration : IEntityTypeConfiguration<TripMasterPreLogConversionRecord>
{
    public void Configure(EntityTypeBuilder<TripMasterPreLogConversionRecord> entity)
    {
        entity.ToTable("TripMasterPreLogConversionRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripMasterPreLogConversionRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PreTripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConvertedTripFolio).HasMaxLength(50);
        entity.Property(e => e.RecalculatedExpensesAmount).HasPrecision(18, 4);
        entity.Property(e => e.RecalculatedAdvancesAmount).HasPrecision(18, 4);
        entity.Property(e => e.ConversionStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CancellationReason).HasMaxLength(300);
        entity.Property(e => e.ConversionNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PreTripId }).HasDatabaseName("IX_TripMasterPreLogConversionRecords_Company_PreTrip");
        entity.HasIndex(e => new { e.CompanyId, e.ConversionStatus }).HasDatabaseName("IX_TripMasterPreLogConversionRecords_Company_Status");
    }
}

internal sealed class TripDispatchEquipmentAssignmentRecordConfiguration : IEntityTypeConfiguration<TripDispatchEquipmentAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<TripDispatchEquipmentAssignmentRecord> entity)
    {
        entity.ToTable("TripDispatchEquipmentAssignmentRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripDispatchEquipmentAssignmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorUnitNumber).HasMaxLength(50);
        entity.Property(e => e.DollyNumber).HasMaxLength(50);
        entity.Property(e => e.Trailer1Number).HasMaxLength(50);
        entity.Property(e => e.Trailer2Number).HasMaxLength(50);
        entity.Property(e => e.LeadOperatorName).HasMaxLength(150);
        entity.Property(e => e.ReliefOperatorName).HasMaxLength(150);
        entity.Property(e => e.FuelVoucherFolio).HasMaxLength(50);
        entity.Property(e => e.DispatchStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripId }).HasDatabaseName("IX_TripDispatchEquipmentAssignmentRecords_Company_Trip");
        entity.HasIndex(e => new { e.CompanyId, e.DispatchStatus }).HasDatabaseName("IX_TripDispatchEquipmentAssignmentRecords_Company_Status");
    }
}

internal sealed class TripDispatchStampingNotificationRecordConfiguration : IEntityTypeConfiguration<TripDispatchStampingNotificationRecord>
{
    public void Configure(EntityTypeBuilder<TripDispatchStampingNotificationRecord> entity)
    {
        entity.ToTable("TripDispatchStampingNotificationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripDispatchStampingNotificationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.StampingStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100);
        entity.Property(e => e.DistributionCenterName).HasMaxLength(150);
        entity.Property(e => e.DistributionCenterEmail).HasMaxLength(200);
        entity.Property(e => e.NotificationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NotificationSentBy).HasMaxLength(100);
        entity.Property(e => e.NotificationErrorDetails).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripId }).HasDatabaseName("IX_TripDispatchStampingNotificationRecords_Company_Trip");
        entity.HasIndex(e => new { e.CompanyId, e.StampingStatus }).HasDatabaseName("IX_TripDispatchStampingNotificationRecords_Company_Status");
    }
}

internal sealed class TripDistanceOdometerAuditRecordConfiguration : IEntityTypeConfiguration<TripDistanceOdometerAuditRecord>
{
    public void Configure(EntityTypeBuilder<TripDistanceOdometerAuditRecord> entity)
    {
        entity.ToTable("TripDistanceOdometerAuditRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripDistanceOdometerAuditRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InitialHubOdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.FinalHubOdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.HubDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.GpsDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.EcmDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.ToleranceThresholdKm).HasPrecision(18, 4);
        entity.Property(e => e.VarianceKm).HasPrecision(18, 4);
        entity.Property(e => e.AuditStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuditNotes).HasMaxLength(500);
        entity.Property(e => e.AuditedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripId }).HasDatabaseName("IX_TripDistanceOdometerAuditRecords_Company_Trip");
        entity.HasIndex(e => new { e.CompanyId, e.UnitNumber }).HasDatabaseName("IX_TripDistanceOdometerAuditRecords_Company_Unit");
    }
}

internal sealed class OperatorAnnualImssDeductionRecordConfiguration : IEntityTypeConfiguration<OperatorAnnualImssDeductionRecord>
{
    public void Configure(EntityTypeBuilder<OperatorAnnualImssDeductionRecord> entity)
    {
        entity.ToTable("OperatorAnnualImssDeductionRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_OperatorAnnualImssDeductionRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(25).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DailyIntegratedSalary).HasPrecision(18, 4);
        entity.Property(e => e.TotalAnnualGrossWages).HasPrecision(18, 4);
        entity.Property(e => e.ImssEmployeeCalculatedDeduction).HasPrecision(18, 4);
        entity.Property(e => e.ImssEmployeeRetainedAmount).HasPrecision(18, 4);
        entity.Property(e => e.ImssEmployerContributionAmount).HasPrecision(18, 4);
        entity.Property(e => e.DeductionDifferenceAdjustment).HasPrecision(18, 4);
        entity.Property(e => e.SettlementStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettlementNotes).HasMaxLength(500);
        entity.Property(e => e.CalculatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId }).HasDatabaseName("IX_OperatorAnnualImssDeductionRecords_Company_Year_Emp");
        entity.HasIndex(e => new { e.CompanyId, e.SettlementStatus }).HasDatabaseName("IX_OperatorAnnualImssDeductionRecords_Company_Status");
    }
}
