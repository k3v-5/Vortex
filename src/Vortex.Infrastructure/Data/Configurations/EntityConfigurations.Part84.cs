using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PendingDocumentAuditAlertConfiguration : IEntityTypeConfiguration<PendingDocumentAuditAlert>
{
    public void Configure(EntityTypeBuilder<PendingDocumentAuditAlert> entity)
    {
        entity.ToTable("PendingDocumentAuditAlerts", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.DocumentType });
        entity.HasIndex(e => new { e.CompanyId, e.IsResolved });
        entity.Property(e => e.PendingAmount).HasPrecision(18, 2);
    }
}

internal sealed class PaymentReconciliationApplicationConfiguration : IEntityTypeConfiguration<PaymentReconciliationApplication>
{
    public void Configure(EntityTypeBuilder<PaymentReconciliationApplication> entity)
    {
        entity.ToTable("PaymentReconciliationApplications", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.MasterInvoiceId });
        entity.Property(e => e.PreviousBalanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBalanceAmount).HasPrecision(18, 2);
    }
}

internal sealed class CustomerDebitNoteItemConfiguration : IEntityTypeConfiguration<CustomerDebitNoteItem>
{
    public void Configure(EntityTypeBuilder<CustomerDebitNoteItem> entity)
    {
        entity.ToTable("CustomerDebitNoteItems", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.DebitNoteFolio });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.Property(e => e.DebitAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
    }
}

internal sealed class BillingFrequencyScheduleConfiguration : IEntityTypeConfiguration<BillingFrequencySchedule>
{
    public void Configure(EntityTypeBuilder<BillingFrequencySchedule> entity)
    {
        entity.ToTable("BillingFrequencySchedules", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
    }
}

internal sealed class PaymentTermsCategoryConfiguration : IEntityTypeConfiguration<PaymentTermsCategory>
{
    public void Configure(EntityTypeBuilder<PaymentTermsCategory> entity)
    {
        entity.ToTable("PaymentTermsCategories", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TermsCode });
        entity.Property(e => e.MaxCreditLimit).HasPrecision(18, 2);
    }
}

internal sealed class VendorBillingObservationIncidentConfiguration : IEntityTypeConfiguration<VendorBillingObservationIncident>
{
    public void Configure(EntityTypeBuilder<VendorBillingObservationIncident> entity)
    {
        entity.ToTable("VendorBillingObservationIncidents", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.VendorId });
        entity.HasIndex(e => new { e.CompanyId, e.SatUuid });
        entity.Property(e => e.DiscrepancyAmount).HasPrecision(18, 2);
    }
}

internal sealed class WeighingScaleTicketRecordConfiguration : IEntityTypeConfiguration<WeighingScaleTicketRecord>
{
    public void Configure(EntityTypeBuilder<WeighingScaleTicketRecord> entity)
    {
        entity.ToTable("WeighingScaleTicketRecords", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TicketFolio });
        entity.HasIndex(e => new { e.CompanyId, e.VehiclePlates });
        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.TareWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.NetWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.PricePerTon).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
    }
}

internal sealed class MaterialCollectionOrderConfiguration : IEntityTypeConfiguration<MaterialCollectionOrder>
{
    public void Configure(EntityTypeBuilder<MaterialCollectionOrder> entity)
    {
        entity.ToTable("MaterialCollectionOrders", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CollectionFolio });
        entity.HasIndex(e => new { e.CompanyId, e.ClientId });
        entity.Property(e => e.EstimatedWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.AgreedAmount).HasPrecision(18, 2);
    }
}

internal sealed class CollectionItemCargoManifestConfiguration : IEntityTypeConfiguration<CollectionItemCargoManifest>
{
    public void Configure(EntityTypeBuilder<CollectionItemCargoManifest> entity)
    {
        entity.ToTable("CollectionItemCargoManifests", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CollectionOrderId });
        entity.Property(e => e.LoadingQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnloadingQuantity).HasPrecision(18, 4);
    }
}

internal sealed class IndustrialMachineryUnitConfiguration : IEntityTypeConfiguration<IndustrialMachineryUnit>
{
    public void Configure(EntityTypeBuilder<IndustrialMachineryUnit> entity)
    {
        entity.ToTable("IndustrialMachineryUnits", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber });
        entity.Property(e => e.CurrentHourMeter).HasPrecision(18, 2);
        entity.Property(e => e.OperatingCapacityTons).HasPrecision(18, 2);
        entity.Property(e => e.HourlyRentalRate).HasPrecision(18, 2);
    }
}

internal sealed class MachineryWorkOrderTaskConfiguration : IEntityTypeConfiguration<MachineryWorkOrderTask>
{
    public void Configure(EntityTypeBuilder<MachineryWorkOrderTask> entity)
    {
        entity.ToTable("MachineryWorkOrderTasks", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.MachineryUnitId });
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
        entity.Property(e => e.InitialHourMeter).HasPrecision(18, 2);
        entity.Property(e => e.FinalHourMeter).HasPrecision(18, 2);
        entity.Property(e => e.TotalHoursWorked).HasPrecision(18, 2);
        entity.Property(e => e.HourlyRate).HasPrecision(18, 2);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
    }
}

internal sealed class FerryCrossingTransitRecordConfiguration : IEntityTypeConfiguration<FerryCrossingTransitRecord>
{
    public void Configure(EntityTypeBuilder<FerryCrossingTransitRecord> entity)
    {
        entity.ToTable("FerryCrossingTransitRecords", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CrossingFolio });
        entity.HasIndex(e => new { e.CompanyId, e.TractorPlates });
        entity.Property(e => e.CrossingFareAmount).HasPrecision(18, 2);
    }
}

internal sealed class SanitaryLandfillHaulageUnitConfiguration : IEntityTypeConfiguration<SanitaryLandfillHaulageUnit>
{
    public void Configure(EntityTypeBuilder<SanitaryLandfillHaulageUnit> entity)
    {
        entity.ToTable("SanitaryLandfillHaulageUnits", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber });
        entity.Property(e => e.AuthorizedVolumeCapacityM3).HasPrecision(18, 2);
        entity.Property(e => e.MaxGrossPayloadTons).HasPrecision(18, 2);
    }
}

internal sealed class CofeprisSanitaryRegulatoryProfileConfiguration : IEntityTypeConfiguration<CofeprisSanitaryRegulatoryProfile>
{
    public void Configure(EntityTypeBuilder<CofeprisSanitaryRegulatoryProfile> entity)
    {
        entity.ToTable("CofeprisSanitaryRegulatoryProfiles", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
        entity.Property(e => e.TargetTemperatureCelsius).HasPrecision(6, 2);
        entity.Property(e => e.MaxTemperatureToleranceCelsius).HasPrecision(6, 2);
    }
}

internal sealed class SpecializedTankerOrderConfiguration : IEntityTypeConfiguration<SpecializedTankerOrder>
{
    public void Configure(EntityTypeBuilder<SpecializedTankerOrder> entity)
    {
        entity.ToTable("SpecializedTankerOrders", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
        entity.Property(e => e.CapacityLiters).HasPrecision(18, 2);
    }
}

internal sealed class MachineryOperationBeneficiaryTypeConfiguration : IEntityTypeConfiguration<MachineryOperationBeneficiaryType>
{
    public void Configure(EntityTypeBuilder<MachineryOperationBeneficiaryType> entity)
    {
        entity.ToTable("MachineryOperationBeneficiaryTypes", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.OperationCode });
    }
}

internal sealed class CommercialSalesChannelConfiguration : IEntityTypeConfiguration<CommercialSalesChannel>
{
    public void Configure(EntityTypeBuilder<CommercialSalesChannel> entity)
    {
        entity.ToTable("CommercialSalesChannels", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ChannelCode });
        entity.Property(e => e.DefaultCommissionRatePercent).HasPrecision(18, 2);
    }
}

internal sealed class CommercialReturnReasonConfiguration : IEntityTypeConfiguration<CommercialReturnReason>
{
    public void Configure(EntityTypeBuilder<CommercialReturnReason> entity)
    {
        entity.ToTable("CommercialReturnReasons", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ReturnTypeCode });
    }
}

internal sealed class AccountExecutiveRelationshipConfiguration : IEntityTypeConfiguration<AccountExecutiveRelationship>
{
    public void Configure(EntityTypeBuilder<AccountExecutiveRelationship> entity)
    {
        entity.ToTable("AccountExecutiveRelationships", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ExecutiveCode });
        entity.HasIndex(e => new { e.CompanyId, e.ClientId });
        entity.Property(e => e.CommissionSplitPercent).HasPrecision(18, 2);
    }
}

internal sealed class ExternalCommissionAgentRecordConfiguration : IEntityTypeConfiguration<ExternalCommissionAgentRecord>
{
    public void Configure(EntityTypeBuilder<ExternalCommissionAgentRecord> entity)
    {
        entity.ToTable("ExternalCommissionAgentRecords", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AgentCode });
        entity.HasIndex(e => new { e.CompanyId, e.TaxIdRfc });
        entity.Property(e => e.TotalSalesAttributedMxn).HasPrecision(18, 2);
        entity.Property(e => e.CommissionAccruedMxn).HasPrecision(18, 2);
        entity.Property(e => e.CommissionPaidMxn).HasPrecision(18, 2);
        entity.Property(e => e.BalanceOutstandingMxn).HasPrecision(18, 2);
    }
}

internal sealed class OperationalRemittanceAuditConfiguration : IEntityTypeConfiguration<OperationalRemittanceAudit>
{
    public void Configure(EntityTypeBuilder<OperationalRemittanceAudit> entity)
    {
        entity.ToTable("OperationalRemittanceAudits", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.RemittanceFolio });
        entity.Property(e => e.TotalAmountMxn).HasPrecision(18, 2);
    }
}

internal sealed class FleetFuelElectronicCardConfiguration : IEntityTypeConfiguration<FleetFuelElectronicCard>
{
    public void Configure(EntityTypeBuilder<FleetFuelElectronicCard> entity)
    {
        entity.ToTable("FleetFuelElectronicCards", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CardNumberMasked });
        entity.HasIndex(e => new { e.CompanyId, e.AssignedEconomicNumber });
        entity.Property(e => e.MonthlySpendingLimitMxn).HasPrecision(18, 2);
        entity.Property(e => e.CurrentMonthSpentMxn).HasPrecision(18, 2);
        entity.Property(e => e.AvailableBalanceMxn).HasPrecision(18, 2);
    }
}

internal sealed class WeeklyKilometerLogConfiguration : IEntityTypeConfiguration<WeeklyKilometerLog>
{
    public void Configure(EntityTypeBuilder<WeeklyKilometerLog> entity)
    {
        entity.ToTable("WeeklyKilometerLogs", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TractorEconomicNumber });
        entity.HasIndex(e => new { e.CompanyId, e.CalendarYear, e.CalendarWeekNumber });
        entity.Property(e => e.StartOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.EndOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.TotalTraveledKm).HasPrecision(18, 2);
        entity.Property(e => e.LitersConsumedDiesel).HasPrecision(18, 2);
        entity.Property(e => e.FuelEfficiencyKmPerLiter).HasPrecision(18, 2);
    }
}

internal sealed class OperatorDailySalesSummaryConfiguration : IEntityTypeConfiguration<OperatorDailySalesSummary>
{
    public void Configure(EntityTypeBuilder<OperatorDailySalesSummary> entity)
    {
        entity.ToTable("OperatorDailySalesSummaries", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.OperationalDateUtc });
        entity.Property(e => e.FreightBilledAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.AccessorialsAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalDailyRevenueMxn).HasPrecision(18, 2);
        entity.Property(e => e.DriverEarnedCommissionMxn).HasPrecision(18, 2);
    }
}

internal sealed class BusinessUnitPerformanceSummaryConfiguration : IEntityTypeConfiguration<BusinessUnitPerformanceSummary>
{
    public void Configure(EntityTypeBuilder<BusinessUnitPerformanceSummary> entity)
    {
        entity.ToTable("BusinessUnitPerformanceSummaries", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BusinessUnitCode });
        entity.Property(e => e.GrossRevenuesMxn).HasPrecision(18, 2);
        entity.Property(e => e.OperatingCostsMxn).HasPrecision(18, 2);
        entity.Property(e => e.OperatingMarginMxn).HasPrecision(18, 2);
        entity.Property(e => e.ProfitMarginPercent).HasPrecision(18, 2);
    }
}
