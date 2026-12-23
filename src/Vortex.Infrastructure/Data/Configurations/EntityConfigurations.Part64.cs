using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FixedAssetCategoryConfiguration : IEntityTypeConfiguration<FixedAssetCategory>
{
    public void Configure(EntityTypeBuilder<FixedAssetCategory> entity)
    {
        entity.ToTable("FixedAssetCategories", "Assets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.AnnualDepreciationRatePercent).HasColumnType("decimal(6,2)");
        entity.Property(e => e.AccountingTemplateCode).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class CapitalizableAssetConfiguration : IEntityTypeConfiguration<CapitalizableAsset>
{
    public void Configure(EntityTypeBuilder<CapitalizableAsset> entity)
    {
        entity.ToTable("CapitalizableAssets", "Assets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssetCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialVinNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LicensePlates).HasMaxLength(30);
        entity.Property(e => e.Brand).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Capacity).HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.AcquisitionCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SalvageValue).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(10,4)");
        entity.Property(e => e.Currency).HasMaxLength(5);
        entity.Property(e => e.CurrentLocationOrHub).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber });
        entity.HasIndex(e => new { e.CompanyId, e.SerialVinNumber });
    }
}

internal sealed class AssetTelemetryPositionConfiguration : IEntityTypeConfiguration<AssetTelemetryPosition>
{
    public void Configure(EntityTypeBuilder<AssetTelemetryPosition> entity)
    {
        entity.ToTable("AssetTelemetryPositions", "Assets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Latitude).HasColumnType("decimal(18,6)");
        entity.Property(e => e.Longitude).HasColumnType("decimal(18,6)");
        entity.Property(e => e.AltitudeMeters).HasColumnType("decimal(10,2)");
        entity.Property(e => e.SpeedKmh).HasColumnType("decimal(8,2)");
        entity.Property(e => e.HeadingDegrees).HasColumnType("decimal(8,2)");
        entity.Property(e => e.BatteryLevelPercent).HasColumnType("decimal(5,2)");
        entity.Property(e => e.CumulativeOdometerKm).HasColumnType("decimal(14,2)");
        entity.Property(e => e.TelematicsProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LastStreetOrHighway).HasMaxLength(200);
        entity.Property(e => e.MunicipalityOrZone).HasMaxLength(100);
        entity.Property(e => e.StateOrProvince).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AssetId, e.PositionTimestampUtc });
    }
}

internal sealed class AssetBillingInvoiceConfiguration : IEntityTypeConfiguration<AssetBillingInvoice>
{
    public void Configure(EntityTypeBuilder<AssetBillingInvoice> entity)
    {
        entity.ToTable("AssetBillingInvoices", "Assets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BeneficiaryTaxId).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(5).IsRequired();
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(10,4)");
        entity.Property(e => e.SubtotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxesAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ConceptDescription).HasMaxLength(250);
        entity.Property(e => e.AccountingEntryFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceFolio });
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid });
    }
}

internal sealed class AssetDepreciationPeriodConfiguration : IEntityTypeConfiguration<AssetDepreciationPeriod>
{
    public void Configure(EntityTypeBuilder<AssetDepreciationPeriod> entity)
    {
        entity.ToTable("AssetDepreciationPeriods", "Assets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OpeningBookValue).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PeriodDepreciationAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AccumulatedDepreciationAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EndingBookValue).HasColumnType("decimal(18,2)");
        entity.Property(e => e.JournalEntryFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.AssetId, e.FiscalYear, e.FiscalMonth }).IsUnique();
    }
}
internal sealed class OperationalCashFundConfiguration : IEntityTypeConfiguration<OperationalCashFund>
{
    public void Configure(EntityTypeBuilder<OperationalCashFund> entity)
    {
        entity.ToTable("OperationalCashFunds", "Cash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FundCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.FundName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TerminalOrHub).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CustodianEmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AssignedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CurrentBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.BankAccountCode).HasMaxLength(50);
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.FundCode }).IsUnique();
    }
}

internal sealed class OperationalCashMovementConfiguration : IEntityTypeConfiguration<OperationalCashMovement>
{
    public void Configure(EntityTypeBuilder<OperationalCashMovement> entity)
    {
        entity.ToTable("OperationalCashMovements", "Cash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestingEmployeeName).HasMaxLength(150);
        entity.Property(e => e.SubtotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxesAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.BeneficiaryOrPayee).HasMaxLength(150);
        entity.Property(e => e.ConceptReason).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ReferenceFolio).HasMaxLength(50);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MovementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.FundId });
    }
}

internal sealed class OperationalCashVoucherConfiguration : IEntityTypeConfiguration<OperationalCashVoucher>
{
    public void Configure(EntityTypeBuilder<OperationalCashVoucher> entity)
    {
        entity.ToTable("OperationalCashVouchers", "Cash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseConceptCode).HasMaxLength(30);
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.SupplierTaxId).HasMaxLength(30);
        entity.Property(e => e.SupplierName).HasMaxLength(150);
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Taxes).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.MovementId });
    }
}

internal sealed class ExtraordinaryRouteExpenseConfiguration : IEntityTypeConfiguration<ExtraordinaryRouteExpense>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryRouteExpense> entity)
    {
        entity.ToTable("ExtraordinaryRouteExpenses", "Cash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExpenseCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Justification).HasMaxLength(500).IsRequired();
        entity.Property(e => e.HighwayLocationOrZone).HasMaxLength(150);
        entity.Property(e => e.FiscalUuid).HasMaxLength(100);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(50);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ExpenseDate });
        entity.HasIndex(e => new { e.CompanyId, e.DriverEmployeeId });
    }
}

internal sealed class OperationalCashPolicyEntityConfiguration : IEntityTypeConfiguration<OperationalCashPolicyEntity>
{
    public void Configure(EntityTypeBuilder<OperationalCashPolicyEntity> entity)
    {
        entity.ToTable("OperationalCashPolicyEntities", "Cash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MinBalanceThresholdPercent).HasColumnType("decimal(5,2)");
        entity.Property(e => e.MaxVoucherAmountWithoutCfdi).HasColumnType("decimal(18,2)");
        entity.Property(e => e.MaxExtraordinaryExpenseLimitAutoApprove).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => e.CompanyId).IsUnique();
    }
}
internal sealed class HighwaySegmentConfiguration : IEntityTypeConfiguration<HighwaySegment>
{
    public void Configure(EntityTypeBuilder<HighwaySegment> entity)
    {
        entity.ToTable("HighwaySegments", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SegmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SegmentName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginLocalityName).HasMaxLength(150);
        entity.Property(e => e.DestinationLocalityName).HasMaxLength(150);
        entity.Property(e => e.DistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DistanceMiles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.StandardTransitHours).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FullTransitHours).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FuelEfficiencySingle).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FuelEfficiencyFull).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedTollCostMxn).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.SegmentCode });
    }
}

internal sealed class RouteTrajectoryGeometryConfiguration : IEntityTypeConfiguration<RouteTrajectoryGeometry>
{
    public void Configure(EntityTypeBuilder<RouteTrajectoryGeometry> entity)
    {
        entity.ToTable("RouteTrajectoryGeometries", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TrajectoryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DistanceKm).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.SegmentId });
    }
}

internal sealed class GeographicLocalityConfiguration : IEntityTypeConfiguration<GeographicLocality>
{
    public void Configure(EntityTypeBuilder<GeographicLocality> entity)
    {
        entity.ToTable("GeographicLocalities", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LocalityCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.State).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(10);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.LocalityCode });
    }
}

internal sealed class SegmentMovementClassificationConfiguration : IEntityTypeConfiguration<SegmentMovementClassification>
{
    public void Configure(EntityTypeBuilder<SegmentMovementClassification> entity)
    {
        entity.ToTable("SegmentMovementClassifications", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClassificationCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DriverPayRateMultiplier).HasColumnType("decimal(18,4)");
        entity.Property(e => e.FuelAllowanceFactor).HasColumnType("decimal(18,4)");
        entity.HasIndex(e => new { e.CompanyId, e.ClassificationCode });
    }
}

internal sealed class RouteMapCheckpointConfiguration : IEntityTypeConfiguration<RouteMapCheckpoint>
{
    public void Configure(EntityTypeBuilder<RouteMapCheckpoint> entity)
    {
        entity.ToTable("RouteMapCheckpoints", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CheckpointName).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SegmentId });
    }
}
