using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class Nom012WeightsAndDimensionsAuditRecordConfiguration : IEntityTypeConfiguration<Nom012WeightsAndDimensionsAuditRecord>
{
    public void Configure(EntityTypeBuilder<Nom012WeightsAndDimensionsAuditRecord> entity)
    {
        entity.ToTable("Nom012WeightsAndDimensionsAuditRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_Nom012WeightsAndDimensionsAuditRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ConfigurationType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.AllowedWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.WeightOverloadKg).HasPrecision(18, 4);
        entity.Property(e => e.TotalLengthMeters).HasPrecision(18, 4);
        entity.Property(e => e.AllowedLengthMeters).HasPrecision(18, 4);
        entity.Property(e => e.LengthExcessMeters).HasPrecision(18, 4);
        entity.Property(e => e.AuditLocation).HasMaxLength(150);
        entity.Property(e => e.InspectorName).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.FineAmount).HasPrecision(18, 4);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.IsDeleted })
            .HasDatabaseName("IX_Nom012WeightsAndDimensionsAuditRecords_Company_Unit");
    }
}

internal sealed class SupplierFiscalRiskAuditRecordConfiguration : IEntityTypeConfiguration<SupplierFiscalRiskAuditRecord>
{
    public void Configure(EntityTypeBuilder<SupplierFiscalRiskAuditRecord> entity)
    {
        entity.ToTable("SupplierFiscalRiskAuditRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_SupplierFiscalRiskAuditRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CompanyName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SatBlacklistStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RiskLevel).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalInvoicedAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuditorNotes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.IsDeleted })
            .HasDatabaseName("IX_SupplierFiscalRiskAuditRecords_Company_Vendor");
    }
}

internal sealed class PneumaticSystemAuditRecordConfiguration : IEntityTypeConfiguration<PneumaticSystemAuditRecord>
{
    public void Configure(EntityTypeBuilder<PneumaticSystemAuditRecord> entity)
    {
        entity.ToTable("PneumaticSystemAuditRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_PneumaticSystemAuditRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SystemPressurePsi).HasPrecision(18, 4);
        entity.Property(e => e.GovernorCutOutPressurePsi).HasPrecision(18, 4);
        entity.Property(e => e.GovernorCutInPressurePsi).HasPrecision(18, 4);
        entity.Property(e => e.PressureLeakRatePsiPerMin).HasPrecision(18, 4);
        entity.Property(e => e.AirCompressorStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DesiccantDryerStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TireInflationSystemStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SemaphoreStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.IsDeleted })
            .HasDatabaseName("IX_PneumaticSystemAuditRecords_Company_Unit");
    }
}

internal sealed class YardFuelSelfConsumptionRecordConfiguration : IEntityTypeConfiguration<YardFuelSelfConsumptionRecord>
{
    public void Configure(EntityTypeBuilder<YardFuelSelfConsumptionRecord> entity)
    {
        entity.ToTable("YardFuelSelfConsumptionRecords", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_YardFuelSelfConsumptionRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FuelType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VolumeLiters).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.StockBalanceLiters).HasPrecision(18, 4);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(60);
        entity.Property(e => e.TankCapacityLiters).HasPrecision(18, 4);
        entity.Property(e => e.FillPercentage).HasPrecision(18, 4);
        entity.Property(e => e.PolicyFolio).HasMaxLength(60);
        entity.Property(e => e.AuditNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.IsDeleted })
            .HasDatabaseName("IX_YardFuelSelfConsumptionRecords_Company_Warehouse");
    }
}

internal sealed class VendorCashAdvanceAuthorizationRecordConfiguration : IEntityTypeConfiguration<VendorCashAdvanceAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<VendorCashAdvanceAuthorizationRecord> entity)
    {
        entity.ToTable("VendorCashAdvanceAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_VendorCashAdvanceAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BankAccountNumber).HasMaxLength(50);
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.IsDeleted })
            .HasDatabaseName("IX_VendorCashAdvanceAuthorizationRecords_Company_Vendor");
    }
}

internal sealed class PettyCashExpenseAuthorizationRecordConfiguration : IEntityTypeConfiguration<PettyCashExpenseAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashExpenseAuthorizationRecord> entity)
    {
        entity.ToTable("PettyCashExpenseAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashExpenseAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Concept).HasMaxLength(250).IsRequired();
        entity.Property(e => e.NetAmount).HasPrecision(18, 4);
        entity.Property(e => e.RequesterName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedByUsername).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashMovementId, e.IsDeleted })
            .HasDatabaseName("IX_PettyCashExpenseAuthorizationRecords_Company_Movement");
    }
}
