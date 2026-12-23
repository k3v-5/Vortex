using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TripAssignmentDetailHeaderRecordConfiguration : IEntityTypeConfiguration<TripAssignmentDetailHeaderRecord>
{
    public void Configure(EntityTypeBuilder<TripAssignmentDetailHeaderRecord> entity)
    {
        entity.ToTable("TripAssignmentDetailHeaderRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_TripAssignmentDetailHeaderRecords");
        entity.Property(e => e.TripNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DollyCode).HasMaxLength(60);
        entity.Property(e => e.BusinessUnit).HasMaxLength(100);
        entity.Property(e => e.Trailer1Code).HasMaxLength(60);
        entity.Property(e => e.Trailer2Code).HasMaxLength(60);
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AssistantName).HasMaxLength(150);
        entity.Property(e => e.DriverAdvanceAmount).HasPrecision(18, 4);
        entity.Property(e => e.AssistantAdvanceAmount).HasPrecision(18, 4);
        entity.Property(e => e.LoadedKms).HasPrecision(18, 4);
        entity.Property(e => e.EmptyKms).HasPrecision(18, 4);
        entity.Property(e => e.TotalKms).HasPrecision(18, 4);
        entity.Property(e => e.DieselCost).HasPrecision(18, 4);
        entity.Property(e => e.TotalTollsCost).HasPrecision(18, 4);
        entity.Property(e => e.SpecialConsiderations).HasMaxLength(500);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripNumber }).HasDatabaseName("IX_TripAssignmentDetailHeaderRecords_CompanyTrip");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripAssignmentDetailSegmentRecordConfiguration : IEntityTypeConfiguration<TripAssignmentDetailSegmentRecord>
{
    public void Configure(EntityTypeBuilder<TripAssignmentDetailSegmentRecord> entity)
    {
        entity.ToTable("TripAssignmentDetailSegmentRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_TripAssignmentDetailSegmentRecords");
        entity.Property(e => e.SegmentName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Kms).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentDetailHeaderId, e.SegmentOrder }).HasDatabaseName("IX_TripAssignmentDetailSegmentRecords_HeaderOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripAssignmentDetailTollBoothRecordConfiguration : IEntityTypeConfiguration<TripAssignmentDetailTollBoothRecord>
{
    public void Configure(EntityTypeBuilder<TripAssignmentDetailTollBoothRecord> entity)
    {
        entity.ToTable("TripAssignmentDetailTollBoothRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_TripAssignmentDetailTollBoothRecords");
        entity.Property(e => e.TollBoothName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.TollCost).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentDetailHeaderId, e.TollBoothId }).HasDatabaseName("IX_TripAssignmentDetailTollBoothRecords_HeaderBooth");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ContainerSizeCatalogRecordConfiguration : IEntityTypeConfiguration<ContainerSizeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<ContainerSizeCatalogRecord> entity)
    {
        entity.ToTable("ContainerSizeCatalogRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ContainerSizeCatalogRecords");
        entity.Property(e => e.SizeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SizeCode }).HasDatabaseName("IX_ContainerSizeCatalogRecords_CompanyCode");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AuxiliaryAccountingLedgerEntryRecordConfiguration : IEntityTypeConfiguration<AuxiliaryAccountingLedgerEntryRecord>
{
    public void Configure(EntityTypeBuilder<AuxiliaryAccountingLedgerEntryRecord> entity)
    {
        entity.ToTable("AuxiliaryAccountingLedgerEntryRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_AuxiliaryAccountingLedgerEntryRecords");
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PolicyNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PolicyType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PolicyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OriginSystem).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(180);
        entity.Property(e => e.Reference).HasMaxLength(120);
        entity.Property(e => e.Concept).HasMaxLength(300);
        entity.Property(e => e.DebitAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber, e.EntryDateUtc }).HasDatabaseName("IX_AuxiliaryAccountingLedgerEntryRecords_CompanyAcctDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SavingsFundAmortizationHeaderRecordConfiguration : IEntityTypeConfiguration<SavingsFundAmortizationHeaderRecord>
{
    public void Configure(EntityTypeBuilder<SavingsFundAmortizationHeaderRecord> entity)
    {
        entity.ToTable("SavingsFundAmortizationHeaderRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_SavingsFundAmortizationHeaderRecords");
        entity.Property(e => e.EmployeeNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.PayrollPeriodType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.MaxAllowedAmount).HasPrecision(18, 4);
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.InterestRatePercent).HasPrecision(18, 4);
        entity.Property(e => e.CapitalPerInstallment).HasPrecision(18, 4);
        entity.Property(e => e.TotalInterestAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalPayableAmount).HasPrecision(18, 4);
        entity.Property(e => e.InstallmentAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeNumber }).HasDatabaseName("IX_SavingsFundAmortizationHeaderRecords_CompanyEmp");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SavingsFundAmortizationInstallmentRecordConfiguration : IEntityTypeConfiguration<SavingsFundAmortizationInstallmentRecord>
{
    public void Configure(EntityTypeBuilder<SavingsFundAmortizationInstallmentRecord> entity)
    {
        entity.ToTable("SavingsFundAmortizationInstallmentRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_SavingsFundAmortizationInstallmentRecords");
        entity.Property(e => e.CapitalAmount).HasPrecision(18, 4);
        entity.Property(e => e.InterestAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalInstallmentAmount).HasPrecision(18, 4);
        entity.Property(e => e.RemainingBalance).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SavingsFundAmortizationHeaderId, e.InstallmentNumber }).HasDatabaseName("IX_SavingsFundAmortizationInstallmentRecords_HeaderSeq");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VoucherOriginDrilldownRecordConfiguration : IEntityTypeConfiguration<VoucherOriginDrilldownRecord>
{
    public void Configure(EntityTypeBuilder<VoucherOriginDrilldownRecord> entity)
    {
        entity.ToTable("VoucherOriginDrilldownRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_VoucherOriginDrilldownRecords");
        entity.Property(e => e.OriginSystem).HasMaxLength(40).IsRequired();
        entity.Property(e => e.FolioOrSeries).HasMaxLength(80).IsRequired();
        entity.Property(e => e.AccountCode).HasMaxLength(60);
        entity.Property(e => e.BeneficiaryNumber).HasMaxLength(40);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.DocumentStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ValidityStatus).HasMaxLength(40);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.PaidAmount).HasPrecision(18, 4);
        entity.Property(e => e.BalanceAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OriginSystem, e.ReferenceId }).HasDatabaseName("IX_VoucherOriginDrilldownRecords_CompanyOriginRef");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PettyCashReplenishmentMovementRecordConfiguration : IEntityTypeConfiguration<PettyCashReplenishmentMovementRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashReplenishmentMovementRecord> entity)
    {
        entity.ToTable("PettyCashReplenishmentMovementRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashReplenishmentMovementRecords");
        entity.Property(e => e.ReplenishmentFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PettyCashName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.NetAmount).HasPrecision(18, 4);
        entity.Property(e => e.WorkerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MovementStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VoucherType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.VoucherFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ReplenishmentFolio, e.MovementFolio }).HasDatabaseName("IX_PettyCashReplenishmentMovementRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
