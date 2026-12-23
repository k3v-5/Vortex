using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class OvertimeAuthorizationLegacyRecordConfiguration : IEntityTypeConfiguration<OvertimeAuthorizationLegacyRecord>
{
    public void Configure(EntityTypeBuilder<OvertimeAuthorizationLegacyRecord> entity)
    {
        entity.ToTable("OvertimeAuthorizationLegacyRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_OvertimeAuthorizationLegacyRecords");
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.OvertimeType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.StartTime).HasMaxLength(10).IsRequired();
        entity.Property(e => e.EndTime).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Hours).HasPrecision(18, 4);
        entity.Property(e => e.HourlyRateMxn).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmountMxn).HasPrecision(18, 4);
        entity.Property(e => e.Reason).HasMaxLength(300);
        entity.Property(e => e.SupervisorApprovedBy).HasMaxLength(80);
        entity.Property(e => e.HrApprovedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId, e.RequestDateUtc })
            .HasDatabaseName("IX_OvertimeAuthorizationLegacyRecords_CompanyWorkerDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class InsuranceIndemnityRecoveryRecordConfiguration : IEntityTypeConfiguration<InsuranceIndemnityRecoveryRecord>
{
    public void Configure(EntityTypeBuilder<InsuranceIndemnityRecoveryRecord> entity)
    {
        entity.ToTable("InsuranceIndemnityRecoveryRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_InsuranceIndemnityRecoveryRecords");
        entity.Property(e => e.InsuranceCarrierName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.PaymentConcept).HasMaxLength(180).IsRequired();
        entity.Property(e => e.IndemnifiedGrossAmount).HasPrecision(18, 4);
        entity.Property(e => e.DeductibleSubtractedAmount).HasPrecision(18, 4);
        entity.Property(e => e.NetRecoveredAmount).HasPrecision(18, 4);
        entity.Property(e => e.BankReferenceTrackingNumber).HasMaxLength(80).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AccidentSiniestroRecordId, e.PaymentDateUtc })
            .HasDatabaseName("IX_InsuranceIndemnityRecoveryRecords_CompanyClaimDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TravelExpenseInformativeHeaderRecordConfiguration : IEntityTypeConfiguration<TravelExpenseInformativeHeaderRecord>
{
    public void Configure(EntityTypeBuilder<TravelExpenseInformativeHeaderRecord> entity)
    {
        entity.ToTable("TravelExpenseInformativeHeaderRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TravelExpenseInformativeHeaderRecords");
        entity.Property(e => e.RequestFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Reason).HasMaxLength(180).IsRequired();
        entity.Property(e => e.CommentNotes).HasMaxLength(400);
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RequestFolio })
            .HasDatabaseName("IX_TravelExpenseInformativeHeaderRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TravelExpenseInformativeLineRecordConfiguration : IEntityTypeConfiguration<TravelExpenseInformativeLineRecord>
{
    public void Configure(EntityTypeBuilder<TravelExpenseInformativeLineRecord> entity)
    {
        entity.ToTable("TravelExpenseInformativeLineRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TravelExpenseInformativeLineRecords");
        entity.Property(e => e.Concept).HasMaxLength(160).IsRequired();
        entity.Property(e => e.VouchedAmount).HasPrecision(18, 4);
        entity.Property(e => e.CapAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.HeaderRecordId })
            .HasDatabaseName("IX_TravelExpenseInformativeLineRecords_CompanyHeader");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CtpatSecurityInspectionRecordConfiguration : IEntityTypeConfiguration<CtpatSecurityInspectionRecord>
{
    public void Configure(EntityTypeBuilder<CtpatSecurityInspectionRecord> entity)
    {
        entity.ToTable("CtpatSecurityInspectionRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_CtpatSecurityInspectionRecords");
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TractorCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TrailerOrContainerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContainerType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SealNumberIso17712).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.InspectionDateUtc })
            .HasDatabaseName("IX_CtpatSecurityInspectionRecords_CompanyStatusDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class Nom068PhysicalMechanicalInspectionRecordConfiguration : IEntityTypeConfiguration<Nom068PhysicalMechanicalInspectionRecord>
{
    public void Configure(EntityTypeBuilder<Nom068PhysicalMechanicalInspectionRecord> entity)
    {
        entity.ToTable("Nom068PhysicalMechanicalInspectionRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_Nom068PhysicalMechanicalInspectionRecords");
        entity.Property(e => e.InspectionFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.InspectionType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OverallResult).HasMaxLength(30).IsRequired();
        entity.Property(e => e.FindingsNotes).HasMaxLength(400);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber, e.InspectionDateUtc })
            .HasDatabaseName("IX_Nom068PhysicalMechanicalInspectionRecords_CompanyUnitDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
