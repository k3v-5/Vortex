using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ManeuverInvoiceReconciliationConfiguration : IEntityTypeConfiguration<ManeuverInvoiceReconciliation>
{
    public void Configure(EntityTypeBuilder<ManeuverInvoiceReconciliation> entity)
    {
        entity.ToTable("ManeuverInvoiceReconciliations", "ExtraordinaryExpenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceFiscalUuid).HasMaxLength(100);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ManeuverVoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VoucherAmount).HasPrecision(18, 2);
        entity.Property(e => e.ReconciledAmount).HasPrecision(18, 2);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 2);
        entity.Property(e => e.ReconciledByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.ReconciliationHashSha256).HasMaxLength(128);

        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.ManeuverVoucherId });
    }
}

internal sealed class ExpenseConceptCatalogConfiguration : IEntityTypeConfiguration<ExpenseConceptCatalog>
{
    public void Configure(EntityTypeBuilder<ExpenseConceptCatalog> entity)
    {
        entity.ToTable("ExpenseConceptCatalogs", "ExtraordinaryExpenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DefaultMaxLimit).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class TripDispatchAuthorizationConfiguration : IEntityTypeConfiguration<TripDispatchAuthorization>
{
    public void Configure(EntityTypeBuilder<TripDispatchAuthorization> entity)
    {
        entity.ToTable("TripDispatchAuthorizations", "TripDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FreightOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Trailer1Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteOrigin).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RouteDestination).HasMaxLength(150).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DispatchFolio }).IsUnique();
    }
}

internal sealed class DispatchDocumentRequirementConfiguration : IEntityTypeConfiguration<DispatchDocumentRequirement>
{
    public void Configure(EntityTypeBuilder<DispatchDocumentRequirement> entity)
    {
        entity.ToTable("DispatchDocumentRequirements", "TripDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DocumentType }).IsUnique();
    }
}

internal sealed class TripRouteStretchLogConfiguration : IEntityTypeConfiguration<TripRouteStretchLog>
{
    public void Configure(EntityTypeBuilder<TripRouteStretchLog> entity)
    {
        entity.ToTable("TripRouteStretchLogs", "TripDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DispatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedHours).HasPrecision(18, 2);
    }
}

internal sealed class TripDispatchExceptionConfiguration : IEntityTypeConfiguration<TripDispatchException>
{
    public void Configure(EntityTypeBuilder<TripDispatchException> entity)
    {
        entity.ToTable("TripDispatchExceptions", "TripDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DispatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExceptionReasonCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DelayMinutes).HasPrecision(18, 2);
    }
}

internal sealed class YardExpressDepartureConfiguration : IEntityTypeConfiguration<YardExpressDeparture>
{
    public void Configure(EntityTypeBuilder<YardExpressDeparture> entity)
    {
        entity.ToTable("YardExpressDepartures", "TripDispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DepartureFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DepartureOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.SecuritySealNumber).HasMaxLength(100).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DepartureFolio }).IsUnique();
    }
}

internal sealed class DieselFuelVoucherConfiguration : IEntityTypeConfiguration<DieselFuelVoucher>
{
    public void Configure(EntityTypeBuilder<DieselFuelVoucher> entity)
    {
        entity.ToTable("FuelVouchers", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.StationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedLiters).HasPrecision(18, 2);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.IepsAmount).HasPrecision(18, 2);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Odometer).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class FuelChargeConfiguration : IEntityTypeConfiguration<FuelCharge>
{
    public void Configure(EntityTypeBuilder<FuelCharge> entity)
    {
        entity.ToTable("FuelCharges", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.StationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TicketNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LitersCharged).HasPrecision(18, 2);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.IepsAmount).HasPrecision(18, 2);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Odometer).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasOne(e => e.FuelVoucher)
        .WithMany(v => v.Charges)
        .HasForeignKey(e => e.FuelVoucherId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FuelStationConvenioConfiguration : IEntityTypeConfiguration<FuelStationConvenio>
{
    public void Configure(EntityTypeBuilder<FuelStationConvenio> entity)
    {
        entity.ToTable("FuelStationConvenios", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CorporateName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TaxIdRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.AgreedDieselPrice).HasPrecision(18, 4);
        entity.Property(e => e.AgreedUreaPrice).HasPrecision(18, 4);
        entity.Property(e => e.CorporateDiscountPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);

        entity.HasIndex(e => new { e.CompanyId, e.StationCode }).IsUnique();
    }
}

internal sealed class FuelLayoutImportBatchConfiguration : IEntityTypeConfiguration<FuelLayoutImportBatch>
{
    public void Configure(EntityTypeBuilder<FuelLayoutImportBatch> entity)
    {
        entity.ToTable("FuelLayoutImportBatches", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginalFileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.TotalLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class FuelVoucherChargeReconciliationConfiguration : IEntityTypeConfiguration<FuelVoucherChargeReconciliation>
{
    public void Configure(EntityTypeBuilder<FuelVoucherChargeReconciliation> entity)
    {
        entity.ToTable("FuelVoucherChargeReconciliations", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReconciliationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VoucherLiters).HasPrecision(18, 2);
        entity.Property(e => e.ChargedLiters).HasPrecision(18, 2);
        entity.Property(e => e.LiterVariance).HasPrecision(18, 2);
        entity.Property(e => e.VoucherAmount).HasPrecision(18, 2);
        entity.Property(e => e.ChargedAmount).HasPrecision(18, 2);
        entity.Property(e => e.AmountVariance).HasPrecision(18, 2);
        entity.Property(e => e.AmountChargedToDriver).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationFolio }).IsUnique();
    }
}

internal sealed class DriverPayrollSettlementConfiguration : IEntityTypeConfiguration<DriverPayrollSettlement>
{
    public void Configure(EntityTypeBuilder<DriverPayrollSettlement> entity)
    {
        entity.ToTable("DriverPayrollSettlements", "DriverSettlementPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DriverRfc).HasMaxLength(20);
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FreightTotalBilled).HasPrecision(18, 2);
        entity.Property(e => e.TripBaseSalary).HasPrecision(18, 2);
        entity.Property(e => e.MileageCommissions).HasPrecision(18, 2);
        entity.Property(e => e.PerformanceBonuses).HasPrecision(18, 2);
        entity.Property(e => e.ExtraordinaryReimbursements).HasPrecision(18, 2);
        entity.Property(e => e.TotalPerceptions).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceAmortizations).HasPrecision(18, 2);
        entity.Property(e => e.DieselExcessDeductions).HasPrecision(18, 2);
        entity.Property(e => e.TollDiscrepancyDeductions).HasPrecision(18, 2);
        entity.Property(e => e.YardAndDamageDeductions).HasPrecision(18, 2);
        entity.Property(e => e.PersonalLoanDeductions).HasPrecision(18, 2);
        entity.Property(e => e.SavingsFundDeductions).HasPrecision(18, 2);
        entity.Property(e => e.TaxWithholdings).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetFiscalAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetNonFiscalAmount).HasPrecision(18, 2);
        entity.Property(e => e.ActualDieselLiters).HasPrecision(18, 2);
        entity.Property(e => e.ExpectedDieselLiters).HasPrecision(18, 2);
        entity.Property(e => e.DieselYieldKmPerLiter).HasPrecision(18, 2);
        entity.Property(e => e.TargetYieldKmPerLiter).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
    }
}

internal sealed class DriverSettlementBonusDetailConfiguration : IEntityTypeConfiguration<DriverSettlementBonusDetail>
{
    public void Configure(EntityTypeBuilder<DriverSettlementBonusDetail> entity)
    {
        entity.ToTable("DriverSettlementBonusDetails", "DriverSettlementPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BonusDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.TargetMetricValue).HasPrecision(18, 2);
        entity.Property(e => e.ActualMetricValue).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.DriverPayrollSettlementId });
    }
}

internal sealed class DriverSettlementExpenseLineConfiguration : IEntityTypeConfiguration<DriverSettlementExpenseLine>
{
    public void Configure(EntityTypeBuilder<DriverSettlementExpenseLine> entity)
    {
        entity.ToTable("DriverSettlementExpenseLines", "DriverSettlementPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TicketInvoiceNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StationOrVendorName).HasMaxLength(150);
        entity.Property(e => e.ExpenseAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.DriverPayrollSettlementId });
    }
}

internal sealed class DriverSettlementDocumentAuditConfiguration : IEntityTypeConfiguration<DriverSettlementDocumentAudit>
{
    public void Configure(EntityTypeBuilder<DriverSettlementDocumentAudit> entity)
    {
        entity.ToTable("DriverSettlementDocumentAudits", "DriverSettlementPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(100).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DriverPayrollSettlementId });
    }
}

internal sealed class FuelChargeTaxAndUreaSatelliteConfiguration : IEntityTypeConfiguration<FuelChargeTaxAndUreaSatellite>
{
    public void Configure(EntityTypeBuilder<FuelChargeTaxAndUreaSatellite> entity)
    {
        entity.ToTable("FuelChargeTaxAndUreaSatellites", "FuelAndDiesel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UreaLiters).HasPrecision(18, 2);
        entity.Property(e => e.UreaUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.UreaSubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.UreaIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.UreaIepsAmount).HasPrecision(18, 2);
        entity.Property(e => e.UreaTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.IvaPercentage).HasPrecision(6, 2);
        entity.Property(e => e.IepsFactorPerLiter).HasPrecision(18, 6);
        entity.Property(e => e.TaxBaseAmount).HasPrecision(18, 4);
        entity.Property(e => e.GalDiesel).HasPrecision(18, 4);
        entity.Property(e => e.GalUrea).HasPrecision(18, 4);
        entity.Property(e => e.TankLiters).HasPrecision(18, 2);
        entity.Property(e => e.TankDifferenceLiters).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FuelChargeId }).IsUnique();
        entity.HasOne<FuelCharge>().WithOne().HasForeignKey<FuelChargeTaxAndUreaSatellite>(e => e.FuelChargeId).OnDelete(DeleteBehavior.Cascade);
    }
}
