using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TireDamageTechnicalDiagnosisConfiguration : IEntityTypeConfiguration<TireDamageTechnicalDiagnosis>
{
    public void Configure(EntityTypeBuilder<TireDamageTechnicalDiagnosis> entity)
    {
        entity.ToTable("TireDamageTechnicalDiagnoses", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DiagnosisFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitPlate).HasMaxLength(30);
        entity.Property(e => e.PositionCode).HasMaxLength(30);
        entity.Property(e => e.AffectedZone).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DamageType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RootCause).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TreadDepthAtDiagnosisMm).HasPrecision(18, 2);
        entity.Property(e => e.TechnicalVerdict).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ResidualCasqueValue).HasPrecision(18, 2);
        entity.Property(e => e.TechnicianUsername).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DestructionCertificateFolio).HasMaxLength(60);
        entity.Property(e => e.SelloDigitalSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.DiagnosisFolio }).IsUnique();
    }
}

internal sealed class TireRoadsideEmergencyServiceConfiguration : IEntityTypeConfiguration<TireRoadsideEmergencyService>
{
    public void Configure(EntityTypeBuilder<TireRoadsideEmergencyService> entity)
    {
        entity.ToTable("TireRoadsideEmergencyServices", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ServiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitPlate).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PositionCode).HasMaxLength(30);
        entity.Property(e => e.RouteLocation).HasMaxLength(200);
        entity.Property(e => e.RepairType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ServiceProviderName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ProviderInvoiceOrTicket).HasMaxLength(60);
        entity.Property(e => e.ServiceCost).HasPrecision(18, 2);
        entity.Property(e => e.PressureBeforePsi).HasPrecision(18, 2);
        entity.Property(e => e.PressureAfterPsi).HasPrecision(18, 2);
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(40);
        entity.Property(e => e.AuthorizedByUsername).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SelloDigitalSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.ServiceFolio }).IsUnique();
    }
}

internal sealed class TireRetreadBatchItemConfiguration : IEntityTypeConfiguration<TireRetreadBatchItem>
{
    public void Configure(EntityTypeBuilder<TireRetreadBatchItem> entity)
    {
        entity.ToTable("TireRetreadBatchItems", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DotCode).HasMaxLength(40);
        entity.Property(e => e.OriginalBrand).HasMaxLength(80);
        entity.Property(e => e.SizeSpecification).HasMaxLength(40);
        entity.Property(e => e.RetreadPlantName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AppliedTreadPattern).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AppliedTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.RetreadUnitCost).HasPrecision(18, 2);
        entity.Property(e => e.CasingAcceptanceVerdict).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RejectionReason).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PlantWarrantyCertificate).HasMaxLength(60);
        entity.Property(e => e.SelloDigitalSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio, e.TireCode });
    }
}

internal sealed class ExternalRepairWorkOrderConfiguration : IEntityTypeConfiguration<ExternalRepairWorkOrder>
{
    public void Configure(EntityTypeBuilder<ExternalRepairWorkOrder> entity)
    {
        entity.ToTable("ExternalRepairWorkOrders", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.TractorPlate).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VendorContactPhone).HasMaxLength(40);
        entity.Property(e => e.DriverFullName).HasMaxLength(120);
        entity.Property(e => e.ServiceCategory).HasMaxLength(60).IsRequired();
        entity.Property(e => e.FailureDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.FailureLocationHighway).HasMaxLength(250);
        entity.Property(e => e.AuthorizedBudgetMxn).HasPrecision(18, 2);
        entity.Property(e => e.ActualCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(60);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedByUsername).HasMaxLength(80);
        entity.Property(e => e.SelloDigitalSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.WorkOrderFolio }).IsUnique();
    }
}

internal sealed class ShopBayAppointmentCalendarConfiguration : IEntityTypeConfiguration<ShopBayAppointmentCalendar>
{
    public void Configure(EntityTypeBuilder<ShopBayAppointmentCalendar> entity)
    {
        entity.ToTable("ShopBayAppointmentCalendars", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AppointmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.TractorPlate).HasMaxLength(30).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.EstimatedDurationHours).HasPrecision(6, 2);
        entity.Property(e => e.ReasonCategory).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperationalComments).HasMaxLength(500);
        entity.Property(e => e.ConfirmedByUsername).HasMaxLength(80);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AppointmentFolio }).IsUnique();
    }
}

internal sealed class PreventativeMaintenanceScheduleConfiguration : IEntityTypeConfiguration<PreventativeMaintenanceSchedule>
{
    public void Configure(EntityTypeBuilder<PreventativeMaintenanceSchedule> entity)
    {
        entity.ToTable("PreventativeMaintenanceSchedules", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.TractorPlate).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MaintenancePlanName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitTractorId, e.MaintenancePlanName });
    }
}

internal sealed class MaintenanceTaskStandardConfiguration : IEntityTypeConfiguration<MaintenanceTaskStandard>
{
    public void Configure(EntityTypeBuilder<MaintenanceTaskStandard> entity)
    {
        entity.ToTable("MaintenanceTaskStandards", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaskCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TaskName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.VehicleSystemCode).HasMaxLength(60).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TaskCode }).IsUnique();
    }
}

internal sealed class MaintenanceTaskRequiredSupplyConfiguration : IEntityTypeConfiguration<MaintenanceTaskRequiredSupply>
{
    public void Configure(EntityTypeBuilder<MaintenanceTaskRequiredSupply> entity)
    {
        entity.ToTable("MaintenanceTaskRequiredSupplies", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartDescription).HasMaxLength(150).IsRequired();
        entity.Property(e => e.StandardQuantity).HasPrecision(12, 2);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EstimatedUnitCostMxn).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TaskId, e.PartItemCode });
    }
}

internal sealed class CustomerCommercialAgreementConfiguration : IEntityTypeConfiguration<CustomerCommercialAgreement>
{
    public void Configure(EntityTypeBuilder<CustomerCommercialAgreement> entity)
    {
        entity.ToTable("CustomerCommercialAgreements", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CreditLimitMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(60);
        entity.Property(e => e.ApprovalSealSha256).HasMaxLength(128);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.Status });
    }
}

internal sealed class AgreementRouteTariffConfiguration : IEntityTypeConfiguration<AgreementRouteTariff>
{
    public void Configure(EntityTypeBuilder<AgreementRouteTariff> entity)
    {
        entity.ToTable("AgreementRouteTariffs", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RouteCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.BaseFreightRate).HasPrecision(18, 2);
        entity.Property(e => e.FuelSurchargePercentage).HasPrecision(8, 2);
        entity.Property(e => e.EmptyReturnPercentage).HasPrecision(8, 2);
        entity.Property(e => e.TollIncludedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManiobrasAmount).HasPrecision(18, 2);
        entity.Property(e => e.DirectOperatingCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.EquipmentCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AgreementId, e.RouteCode });
    }
}

internal sealed class PartnerCarrierAgreementConfiguration : IEntityTypeConfiguration<PartnerCarrierAgreement>
{
    public void Configure(EntityTypeBuilder<PartnerCarrierAgreement> entity)
    {
        entity.ToTable("PartnerCarrierAgreements", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartnerCarrierFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartnerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PartnerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.AgreementType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CommissionPercentage).HasPrecision(8, 2);
        entity.Property(e => e.RetentionPercentage).HasPrecision(8, 2);
        entity.Property(e => e.MaxAdvancePercentage).HasPrecision(8, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PartnerCarrierFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PartnerId, e.Status });
    }
}

internal sealed class DifferentialRateTariffConfiguration : IEntityTypeConfiguration<DifferentialRateTariff>
{
    public void Configure(EntityTypeBuilder<DifferentialRateTariff> entity)
    {
        entity.ToTable("DifferentialRateTariffs", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MinWeightTons).HasPrecision(10, 2);
        entity.Property(e => e.MaxWeightTons).HasPrecision(10, 2);
        entity.Property(e => e.DifferentialRatePerKm).HasPrecision(18, 2);
        entity.Property(e => e.BaseFeeMxn).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AgreementId, e.RouteTariffId });
    }
}

internal sealed class B1FreightSettlementConfiguration : IEntityTypeConfiguration<B1FreightSettlement>
{
    public void Configure(EntityTypeBuilder<B1FreightSettlement> entity)
    {
        entity.ToTable("B1FreightSettlements", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartnerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WaybillFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SubtotalMxn).HasPrecision(18, 2);
        entity.Property(e => e.IvaPercentage).HasPrecision(8, 2);
        entity.Property(e => e.IvaAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.RetentionPercentage).HasPrecision(8, 2);
        entity.Property(e => e.RetentionAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.DieselAdvanceMxn).HasPrecision(18, 2);
        entity.Property(e => e.TollAdvanceMxn).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableMxn).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CxPInvoiceUuid).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PartnerId, e.PaymentStatus });
    }
}

internal sealed class AgreementAuditEntryConfiguration : IEntityTypeConfiguration<AgreementAuditEntry>
{
    public void Configure(EntityTypeBuilder<AgreementAuditEntry> entity)
    {
        entity.ToTable("AgreementAuditEntries", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PreviousStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.NewStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementId, e.TimestampUtc });
    }
}
