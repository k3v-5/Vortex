using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TelecomAccessoryConfiguration : IEntityTypeConfiguration<TelecomAccessory>
{
    public void Configure(EntityTypeBuilder<TelecomAccessory> entity)
    {
        entity.ToTable("TelecomAccessories", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccessoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccessoryType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(50);
        entity.Property(e => e.CommercialValue).HasPrecision(18, 2);
    }
}

internal sealed class TelecomAssignmentConfiguration : IEntityTypeConfiguration<TelecomAssignment>
{
    public void Configure(EntityTypeBuilder<TelecomAssignment> entity)
    {
        entity.ToTable("TelecomAssignments", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkerFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ResponsiveAgreementSignedSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentFolio }).IsUnique();
        entity.HasOne(e => e.MobileDevice)
        .WithMany()
        .HasForeignKey(e => e.MobileDeviceId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.SimCard)
        .WithMany()
        .HasForeignKey(e => e.SimCardId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TelecomBusinessLineConfiguration : IEntityTypeConfiguration<TelecomBusinessLine>
{
    public void Configure(EntityTypeBuilder<TelecomBusinessLine> entity)
    {
        entity.ToTable("TelecomBusinessLines", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LineCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LineName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SubLineCode).HasMaxLength(50);
        entity.Property(e => e.SubLineName).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.LineCode });
    }
}

internal sealed class TelecomMobileAppAccessConfiguration : IEntityTypeConfiguration<TelecomMobileAppAccess>
{
    public void Configure(EntityTypeBuilder<TelecomMobileAppAccess> entity)
    {
        entity.ToTable("TelecomMobileAppAccesses", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AppUsername).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RegisteredImei).HasMaxLength(50);
        entity.Property(e => e.UniqueDeviceToken).HasMaxLength(200);
        entity.Property(e => e.WhatsAppNotificationGroup).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId });
    }
}
internal sealed class FleetTeamCrewConfiguration : IEntityTypeConfiguration<FleetTeamCrew>
{
    public void Configure(EntityTypeBuilder<FleetTeamCrew> entity)
    {
        entity.ToTable("FleetTeamCrews", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TeamCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TractorUnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PrimaryOperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SecondaryOperatorName).HasMaxLength(150);
        entity.Property(e => e.Trailer1EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Trailer2EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DollyEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperatingBaseName).HasMaxLength(100);
        entity.Property(e => e.ProjectName).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TeamCode });
    }
}

internal sealed class FleetUnitOperationalStatusConfiguration : IEntityTypeConfiguration<FleetUnitOperationalStatus>
{
    public void Configure(EntityTypeBuilder<FleetUnitOperationalStatus> entity)
    {
        entity.ToTable("FleetUnitOperationalStatuses", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StatusCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.ColorHex).HasMaxLength(20);
        entity.HasIndex(e => new { e.CompanyId, e.StatusCode });
    }
}

internal sealed class FleetUnitStatusTransitionConfiguration : IEntityTypeConfiguration<FleetUnitStatusTransition>
{
    public void Configure(EntityTypeBuilder<FleetUnitStatusTransition> entity)
    {
        entity.ToTable("FleetUnitStatusTransitions", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PreviousStatus).HasMaxLength(50);
        entity.Property(e => e.NewStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Reason).HasMaxLength(300);
        entity.Property(e => e.Location).HasMaxLength(150);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId });
    }
}

internal sealed class FleetUnitGroupConfiguration : IEntityTypeConfiguration<FleetUnitGroup>
{
    public void Configure(EntityTypeBuilder<FleetUnitGroup> entity)
    {
        entity.ToTable("FleetUnitGroups", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GroupCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.Property(e => e.OperatingBase).HasMaxLength(100);
        entity.Property(e => e.DedicatedClient).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.GroupCode });
    }
}

internal sealed class FleetUnitCategoryConfiguration : IEntityTypeConfiguration<FleetUnitCategory>
{
    public void Configure(EntityTypeBuilder<FleetUnitCategory> entity)
    {
        entity.ToTable("FleetUnitCategories", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.Property(e => e.AxleConfiguration).HasMaxLength(50);
        entity.Property(e => e.MaxGrossWeightTon).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.CategoryCode });
    }
}

internal sealed class FleetUnitCodeMappingConfiguration : IEntityTypeConfiguration<FleetUnitCodeMapping>
{
    public void Configure(EntityTypeBuilder<FleetUnitCodeMapping> entity)
    {
        entity.ToTable("FleetUnitCodeMappings", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InternalCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatVehicleCode).HasMaxLength(50);
        entity.Property(e => e.Vin).HasMaxLength(50);
        entity.Property(e => e.PlateNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.InternalCode });
    }
}

internal sealed class FleetForeignUnitTransferConfiguration : IEntityTypeConfiguration<FleetForeignUnitTransfer>
{
    public void Configure(EntityTypeBuilder<FleetForeignUnitTransfer> entity)
    {
        entity.ToTable("FleetForeignUnitTransfers", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Vin).HasMaxLength(50);
        entity.Property(e => e.UsDotNumber).HasMaxLength(50);
        entity.Property(e => e.McNumber).HasMaxLength(50);
        entity.Property(e => e.ForeignPlateState).HasMaxLength(20);
        entity.Property(e => e.ForeignPlateNumber).HasMaxLength(50);
        entity.Property(e => e.SctCrossBorderPermit).HasMaxLength(100);
        entity.Property(e => e.CarrierOwner).HasMaxLength(150);
        entity.Property(e => e.CrossBorderStatus).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });
    }
}

internal sealed class FleetTeamShiftLogConfiguration : IEntityTypeConfiguration<FleetTeamShiftLog>
{
    public void Configure(EntityTypeBuilder<FleetTeamShiftLog> entity)
    {
        entity.ToTable("FleetTeamShiftLogs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActiveOperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DrivingHours).HasPrecision(18, 2);
        entity.Property(e => e.OdometerStart).HasPrecision(18, 2);
        entity.Property(e => e.OdometerEnd).HasPrecision(18, 2);
        entity.Property(e => e.StartLocation).HasMaxLength(150);
        entity.Property(e => e.EndLocation).HasMaxLength(150);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TeamId });
    }
}
internal sealed class OperatorEconomicSupportConfiguration : IEntityTypeConfiguration<OperatorEconomicSupport>
{
    public void Configure(EntityTypeBuilder<OperatorEconomicSupport> entity)
    {
        entity.ToTable("OperatorEconomicSupports", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SupportCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkerFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SupportType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalAmountApproved).HasPrecision(18, 2);
        entity.Property(e => e.MonthlyRecoveryAmount).HasPrecision(18, 2);
        entity.Property(e => e.RecoveredAmount).HasPrecision(18, 2);
        entity.Property(e => e.BalanceDue).HasPrecision(18, 2);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Justification).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.SupportCode });
    }
}

internal sealed class SupplierCommercialAgreementConfiguration : IEntityTypeConfiguration<SupplierCommercialAgreement>
{
    public void Configure(EntityTypeBuilder<SupplierCommercialAgreement> entity)
    {
        entity.ToTable("SupplierCommercialAgreements", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.DiscountPercent).HasPrecision(18, 2);
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementCode });
    }
}

internal sealed class AgreementVehicleRateConfiguration : IEntityTypeConfiguration<AgreementVehicleRate>
{
    public void Configure(EntityTypeBuilder<AgreementVehicleRate> entity)
    {
        entity.ToTable("AgreementVehicleRates", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VehicleCategoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehicleCategoryName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AgreedRate).HasPrecision(18, 2);
        entity.Property(e => e.OvertimeRatePerHour).HasPrecision(18, 2);
        entity.Property(e => e.ManeuverCost).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AgreementId });
    }
}
internal sealed class SupplierPriceListConfiguration : IEntityTypeConfiguration<SupplierPriceList>
{
    public void Configure(EntityTypeBuilder<SupplierPriceList> entity)
    {
        entity.ToTable("SupplierPriceLists", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ListCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SupplierRfc).HasMaxLength(20);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DefaultDiscountPercent).HasPrecision(5, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.SupplierId, e.ListCode });
    }
}
