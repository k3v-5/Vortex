using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ExecutiveFinancialHealthRatioConfiguration : IEntityTypeConfiguration<ExecutiveFinancialHealthRatio>
{
    public void Configure(EntityTypeBuilder<ExecutiveFinancialHealthRatio> entity)
    {
        entity.ToTable("ExecutiveFinancialHealthRatios", "ExecutiveBI");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.HealthStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CurrentAssets).HasPrecision(18, 2);
        entity.Property(e => e.CurrentLiabilities).HasPrecision(18, 2);
        entity.Property(e => e.InventoryAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAssets).HasPrecision(18, 2);
        entity.Property(e => e.TotalLiabilities).HasPrecision(18, 2);
        entity.Property(e => e.NetIncome).HasPrecision(18, 2);
        entity.Property(e => e.TotalRevenue).HasPrecision(18, 2);
        entity.Property(e => e.CurrentRatio).HasPrecision(18, 2);
        entity.Property(e => e.QuickRatio).HasPrecision(18, 2);
        entity.Property(e => e.SolvencyRatio).HasPrecision(18, 2);
        entity.Property(e => e.NetProfitMarginPercentage).HasPrecision(18, 2);
        entity.Property(e => e.WorkingCapital).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalMonth });
    }
}

internal sealed class ExecutiveCockpitWidgetConfigConfiguration : IEntityTypeConfiguration<ExecutiveCockpitWidgetConfig>
{
    public void Configure(EntityTypeBuilder<ExecutiveCockpitWidgetConfig> entity)
    {
        entity.ToTable("ExecutiveCockpitWidgetConfigs", "ExecutiveBI");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WidgetCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ChartType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RefreshIntervalSeconds).HasMaxLength(10).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.UserId });
    }
}

internal sealed class VehicleWeightAndDimensionAuditConfiguration : IEntityTypeConfiguration<VehicleWeightAndDimensionAudit>
{
    public void Configure(EntityTypeBuilder<VehicleWeightAndDimensionAudit> entity)
    {
        entity.ToTable("VehicleWeightAndDimensionAudits", "NormativeCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuditFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConfigurationCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RoadClassification).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ComplianceStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.MaximumAuthorizedWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.ActualGrossWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.TareWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.PayloadWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.OverweightKg).HasPrecision(18, 2);
        entity.Property(e => e.OverweightPercentage).HasPrecision(18, 2);
        entity.Property(e => e.TotalLengthMeters).HasPrecision(18, 2);
        entity.Property(e => e.MaxAuthorizedLengthMeters).HasPrecision(18, 2);
        entity.Property(e => e.TotalWidthMeters).HasPrecision(18, 2);
        entity.Property(e => e.TotalHeightMeters).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AuditFolio }).IsUnique();
    }
}

internal sealed class PhysicalMechanicalInspectionConfiguration : IEntityTypeConfiguration<PhysicalMechanicalInspection>
{
    public void Configure(EntityTypeBuilder<PhysicalMechanicalInspection> entity)
    {
        entity.ToTable("PhysicalMechanicalInspections", "NormativeCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InspectionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OverallResult).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OdometerKm).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.InspectionFolio }).IsUnique();
    }
}

internal sealed class PhysicalMechanicalInspectionItemConfiguration : IEntityTypeConfiguration<PhysicalMechanicalInspectionItem>
{
    public void Configure(EntityTypeBuilder<PhysicalMechanicalInspectionItem> entity)
    {
        entity.ToTable("PhysicalMechanicalInspectionItems", "NormativeCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SystemCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ItemConcept).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ConditionStatus).HasMaxLength(20).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.InspectionId });
    }
}

internal sealed class DriverElectronicLogRecordConfiguration : IEntityTypeConfiguration<DriverElectronicLogRecord>
{
    public void Configure(EntityTypeBuilder<DriverElectronicLogRecord> entity)
    {
        entity.ToTable("DriverElectronicLogRecords", "NormativeCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LogFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DutyStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ViolationType).HasMaxLength(50).IsRequired();

        entity.Property(e => e.WeeklyAccumulatedHours).HasPrecision(18, 2);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);

        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.StartTimeUtc });
    }
}

internal sealed class SctRegulatoryPermitConfiguration : IEntityTypeConfiguration<SctRegulatoryPermit>
{
    public void Configure(EntityTypeBuilder<SctRegulatoryPermit> entity)
    {
        entity.ToTable("SctRegulatoryPermits", "NormativeCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PermitFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PermitType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.PermitFolio });
    }
}

internal sealed class FuelStorageTankConfiguration : IEntityTypeConfiguration<FuelStorageTank>
{
    public void Configure(EntityTypeBuilder<FuelStorageTank> entity)
    {
        entity.ToTable("FuelStorageTanks", "FuelManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TankCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.Property(e => e.TotalCapacityLiters).HasPrecision(18, 2);
        entity.Property(e => e.CurrentVolumeLiters).HasPrecision(18, 2);
        entity.Property(e => e.SafetyMinimumLiters).HasPrecision(18, 2);
        entity.Property(e => e.CurrentTemperatureCelsius).HasPrecision(6, 2);
        entity.Property(e => e.WaterHeightMm).HasPrecision(8, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TankCode });
    }
}

internal sealed class YardTankRefillConfiguration : IEntityTypeConfiguration<YardTankRefill>
{
    public void Configure(EntityTypeBuilder<YardTankRefill> entity)
    {
        entity.ToTable("YardTankRefills", "FuelManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RefillFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeliveryPipaPlate).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.TareWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.FuelDensityCalculated).HasPrecision(8, 4);
        entity.Property(e => e.LitersInvoiced).HasPrecision(18, 2);
        entity.Property(e => e.LitersBeforeRefill).HasPrecision(18, 2);
        entity.Property(e => e.LitersAfterRefill).HasPrecision(18, 2);
        entity.Property(e => e.UnitPriceNet).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.RefillFolio });
    }
}

internal sealed class FuelDispenserTransactionConfiguration : IEntityTypeConfiguration<FuelDispenserTransaction>
{
    public void Configure(EntityTypeBuilder<FuelDispenserTransaction> entity)
    {
        entity.ToTable("FuelDispenserTransactions", "FuelManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransactionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DispenserHoseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EfficiencyStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.OdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.EcmOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.LitersDispensed).HasPrecision(18, 2);
        entity.Property(e => e.UnitCostPrice).HasPrecision(18, 4);
        entity.Property(e => e.PreviousOdometerKm).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.TransactionDateUtc });
    }
}

internal sealed class RouteFuelVoucherConfiguration : IEntityTypeConfiguration<RouteFuelVoucher>
{
    public void Configure(EntityTypeBuilder<RouteFuelVoucher> entity)
    {
        entity.ToTable("RouteFuelVouchers", "FuelManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.StationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.AuthorizedLiters).HasPrecision(18, 2);
        entity.Property(e => e.MaxAuthorizedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ConfirmedLiters).HasPrecision(18, 2);
        entity.Property(e => e.ConfirmedUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.ConfirmedTotalAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio });
    }
}

internal sealed class FuelInvoiceReconciliationRecordConfiguration : IEntityTypeConfiguration<FuelInvoiceReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<FuelInvoiceReconciliationRecord> entity)
    {
        entity.ToTable("FuelInvoiceReconciliationRecords", "FuelManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReconciliationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.TotalInvoicedLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalVoucherLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalInvoicedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalVoucherAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.PeriodStartDateUtc });
    }
}

internal sealed class TollBoothConfiguration : IEntityTypeConfiguration<TollBooth>
{
    public void Configure(EntityTypeBuilder<TollBooth> entity)
    {
        entity.ToTable("TollBooths", "TollAndManeuver");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BoothCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.HighwayRoute).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ConcessionaireName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.Latitude).HasPrecision(11, 8);
        entity.Property(e => e.Longitude).HasPrecision(11, 8);
        entity.Property(e => e.KilometerMarker).HasPrecision(10, 2);
        entity.Property(e => e.RateAxles2).HasPrecision(18, 2);
        entity.Property(e => e.RateAxles3).HasPrecision(18, 2);
        entity.Property(e => e.RateAxles5).HasPrecision(18, 2);
        entity.Property(e => e.RateAxles6).HasPrecision(18, 2);
        entity.Property(e => e.RateAxles8).HasPrecision(18, 2);
        entity.Property(e => e.RateAxles9).HasPrecision(18, 2);
        entity.Property(e => e.VatRate).HasPrecision(5, 2);

        entity.HasIndex(e => new { e.CompanyId, e.BoothCode });
    }
}

internal sealed class VehicleTollTagConfiguration : IEntityTypeConfiguration<VehicleTollTag>
{
    public void Configure(EntityTypeBuilder<VehicleTollTag> entity)
    {
        entity.ToTable("VehicleTollTags", "TollAndManeuver");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TagProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TagCardNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TagModality).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.CurrentBalanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.CreditLimitAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.TagCardNumber });
    }
}

internal sealed class YardTankRefillFiscalLinkConfiguration : IEntityTypeConfiguration<YardTankRefillFiscalLink>
{
    public void Configure(EntityTypeBuilder<YardTankRefillFiscalLink> entity)
    {
        entity.ToTable("YardTankRefillFiscalLinks", "FuelManagement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.YardTankRefillId }).IsUnique();
        entity.Property(e => e.SentToAccountsPayableBy).HasMaxLength(100);
        entity.HasOne<YardTankRefill>().WithOne().HasForeignKey<YardTankRefillFiscalLink>(e => e.YardTankRefillId).OnDelete(DeleteBehavior.Cascade);
    }
}
