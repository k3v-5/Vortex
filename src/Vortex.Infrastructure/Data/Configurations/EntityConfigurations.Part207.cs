using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TripRouteDetailSegmentRecordConfiguration : IEntityTypeConfiguration<TripRouteDetailSegmentRecord>
{
    public void Configure(EntityTypeBuilder<TripRouteDetailSegmentRecord> entity)
    {
        entity.ToTable("TripRouteDetailSegmentRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripRouteDetailSegmentRecords");
        entity.Property(e => e.TripReference).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SegmentName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Kms).HasPrecision(18, 4);
        entity.Property(e => e.LoadedDriverPayKms).HasPrecision(18, 4);
        entity.Property(e => e.EmptyDriverPayKms).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BitacoraId, e.SegmentOrder }).HasDatabaseName("IX_TripRouteDetailSegmentRecords_CompanyBitacora");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripRouteDetailTollRecordConfiguration : IEntityTypeConfiguration<TripRouteDetailTollRecord>
{
    public void Configure(EntityTypeBuilder<TripRouteDetailTollRecord> entity)
    {
        entity.ToTable("TripRouteDetailTollRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripRouteDetailTollRecords");
        entity.Property(e => e.SegmentName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.TollBoothName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BitacoraId }).HasDatabaseName("IX_TripRouteDetailTollRecords_CompanyBitacora");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ClientDepositReturnRecordConfiguration : IEntityTypeConfiguration<ClientDepositReturnRecord>
{
    public void Configure(EntityTypeBuilder<ClientDepositReturnRecord> entity)
    {
        entity.ToTable("ClientDepositReturnRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ClientDepositReturnRecords");
        entity.Property(e => e.DepositFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DepositDateUtc, e.Status }).HasDatabaseName("IX_ClientDepositReturnRecords_CompanyDateStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehouseEntryPendingReturnRecordConfiguration : IEntityTypeConfiguration<WarehouseEntryPendingReturnRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseEntryPendingReturnRecord> entity)
    {
        entity.ToTable("WarehouseEntryPendingReturnRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseEntryPendingReturnRecords");
        entity.Property(e => e.SupplierRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.OriginalQuantity).HasPrecision(18, 4);
        entity.Property(e => e.AvailableQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EntryFolio, e.ProductCode }).HasDatabaseName("IX_WarehouseEntryPendingReturnRecords_CompanyFolioProd");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehouseSupplierReturnRecordConfiguration : IEntityTypeConfiguration<WarehouseSupplierReturnRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseSupplierReturnRecord> entity)
    {
        entity.ToTable("WarehouseSupplierReturnRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseSupplierReturnRecords");
        entity.Property(e => e.InitialCreditNoteBalance).HasPrecision(18, 4);
        entity.Property(e => e.ReturnedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.TotalReturnAmount).HasPrecision(18, 4);
        entity.Property(e => e.ReturnReason).HasMaxLength(300).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CreditNoteId, e.EntryFolio }).HasDatabaseName("IX_WarehouseSupplierReturnRecords_CompanyNcEntry");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class EmployeeUniformTerminationReturnRecordConfiguration : IEntityTypeConfiguration<EmployeeUniformTerminationReturnRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeUniformTerminationReturnRecord> entity)
    {
        entity.ToTable("EmployeeUniformTerminationReturnRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeUniformTerminationReturnRecords");
        entity.Property(e => e.EmployeeNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ItemCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ItemDescription).HasMaxLength(180).IsRequired();
        entity.Property(e => e.UnitReplacementCost).HasPrecision(18, 4);
        entity.Property(e => e.PayrollDeductionAmount).HasPrecision(18, 4);
        entity.Property(e => e.ReturnStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeNumber, e.TerminationDateUtc }).HasDatabaseName("IX_EmployeeUniformTerminationReturnRecords_CompanyEmpTerm");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PneumaticAirLeakDiagnosticRecordConfiguration : IEntityTypeConfiguration<PneumaticAirLeakDiagnosticRecord>
{
    public void Configure(EntityTypeBuilder<PneumaticAirLeakDiagnosticRecord> entity)
    {
        entity.ToTable("PneumaticAirLeakDiagnosticRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_PneumaticAirLeakDiagnosticRecords");
        entity.Property(e => e.DiagnosticFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AxleOrCircuit).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ComponentLocation).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MinimumSafePsi).HasPrecision(18, 4);
        entity.Property(e => e.MeasuredPsi).HasPrecision(18, 4);
        entity.Property(e => e.PressureDropPsiPerMin).HasPrecision(18, 4);
        entity.Property(e => e.Severity).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DiagnosticStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(60);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UnitNumber, e.DiagnosticStatus }).HasDatabaseName("IX_PneumaticAirLeakDiagnosticRecords_CompanyUnitStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class InsuranceAdjusterDictamenRecordConfiguration : IEntityTypeConfiguration<InsuranceAdjusterDictamenRecord>
{
    public void Configure(EntityTypeBuilder<InsuranceAdjusterDictamenRecord> entity)
    {
        entity.ToTable("InsuranceAdjusterDictamenRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_InsuranceAdjusterDictamenRecords");
        entity.Property(e => e.ClaimFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AdjusterName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InsurerCompany).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PolicyNumber).HasMaxLength(80).IsRequired();
        entity.Property(e => e.LiabilityDetermination).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EstimatedDamageAmount).HasPrecision(18, 4);
        entity.Property(e => e.DeductibleAmount).HasPrecision(18, 4);
        entity.Property(e => e.RecoveredAmount).HasPrecision(18, 4);
        entity.Property(e => e.NetExposureAmount).HasPrecision(18, 4);
        entity.Property(e => e.DictamenStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DictamenNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClaimFolio, e.DictamenStatus }).HasDatabaseName("IX_InsuranceAdjusterDictamenRecords_CompanyClaimStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
