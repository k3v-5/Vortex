using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class MobileTelephonyAssignmentConfiguration : IEntityTypeConfiguration<MobileTelephonyAssignment>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyAssignment> entity)
    {
        entity.ToTable("MobileTelephonyAssignments", "MobileTelephony");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150);
        entity.Property(e => e.SimChipPhoneNumber).HasMaxLength(30);
        entity.Property(e => e.DeviceModelAndImei).HasMaxLength(100);
        entity.Property(e => e.ThirdPartySpecification).HasMaxLength(150);
        entity.Property(e => e.UtilityVehicleEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.ReturnCondition).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DigitalBailmentToken).HasMaxLength(100);
        entity.Property(e => e.DriverSignatureUrl).HasMaxLength(250);
        entity.Property(e => e.DeductionReason).HasMaxLength(250);
        entity.Property(e => e.DeductionAmountPayroll).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AssignmentFolio });
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class MobileTelephonyCorporateAccountConfiguration : IEntityTypeConfiguration<MobileTelephonyCorporateAccount>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyCorporateAccount> entity)
    {
        entity.ToTable("MobileTelephonyCorporateAccounts", "MobileTelephony");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountDescription).HasMaxLength(150);
        entity.Property(e => e.CarrierName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreditLimitAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber });
    }
}

internal sealed class MobileTelephonyAccessoryConfiguration : IEntityTypeConfiguration<MobileTelephonyAccessory>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyAccessory> entity)
    {
        entity.ToTable("MobileTelephonyAccessories", "MobileTelephony");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccessoryType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(50);
        entity.Property(e => e.ConditionState).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200);
        entity.Property(e => e.Supplier).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CommercialValue).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AccessoryType });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class YardBayTerminalConfiguration : IEntityTypeConfiguration<YardBayTerminal>
{
    public void Configure(EntityTypeBuilder<YardBayTerminal> entity)
    {
        entity.ToTable("YardBayTerminals", "YardOperations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.YardCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.YardName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Address).HasMaxLength(250);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.YardType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ManagerContactName).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.YardCode });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class YardBaySlotConfiguration : IEntityTypeConfiguration<YardBaySlot>
{
    public void Configure(EntityTypeBuilder<YardBaySlot> entity)
    {
        entity.ToTable("YardBaySlots", "YardOperations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SlotNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BlockZone).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SlotType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OccupancyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CurrentUnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.CurrentTrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.CurrentVinOrContainer).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.YardLocationId, e.SlotNumber });
        entity.HasIndex(e => new { e.CompanyId, e.OccupancyStatus });
    }
}

internal sealed class YardGateAccessConfiguration : IEntityTypeConfiguration<YardGateAccess>
{
    public void Configure(EntityTypeBuilder<YardGateAccess> entity)
    {
        entity.ToTable("YardGateAccesses", "YardOperations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccessFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccessType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Trailer1EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Trailer2EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DollyEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(50);
        entity.Property(e => e.SecuritySealNumber).HasMaxLength(100);
        entity.Property(e => e.VisitReason).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GateGuardUser).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.AccessFolio });
        entity.HasIndex(e => new { e.CompanyId, e.YardLocationId, e.AccessDateUtc });
    }
}

internal sealed class YardMovementOrderConfiguration : IEntityTypeConfiguration<YardMovementOrder>
{
    public void Configure(EntityTypeBuilder<YardMovementOrder> entity)
    {
        entity.ToTable("YardMovementOrders", "YardOperations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitOrTrailerIdentifier).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContainerOrBooking).HasMaxLength(100);
        entity.Property(e => e.OriginSlotCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DestinationSlotCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementReason).HasMaxLength(50).IsRequired();
        entity.Property(e => e.YardMuleEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.YardOperatorFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CostAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.MovementFolio });
        entity.HasIndex(e => new { e.CompanyId, e.YardLocationId, e.Status });
    }
}

internal sealed class YardManeuverRateConfiguration : IEntityTypeConfiguration<YardManeuverRate>
{
    public void Configure(EntityTypeBuilder<YardManeuverRate> entity)
    {
        entity.ToTable("YardManeuverRates", "YardOperations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RateCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ServiceDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BaseAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxVatPercentage).HasPrecision(18, 2);
        entity.Property(e => e.TaxVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.RateCode });
    }
}

internal sealed class HighwayTollBoothConfiguration : IEntityTypeConfiguration<HighwayTollBooth>
{
    public void Configure(EntityTypeBuilder<HighwayTollBooth> entity)
    {
        entity.ToTable("HighwayTollBooths", "TollsAndTags");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BoothCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.HighwaySection).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConcessionaireName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.State).HasMaxLength(50);
        entity.Property(e => e.Municipality).HasMaxLength(100);
        entity.Property(e => e.RateC2).HasPrecision(18, 2);
        entity.Property(e => e.RateC3).HasPrecision(18, 2);
        entity.Property(e => e.RateC4).HasPrecision(18, 2);
        entity.Property(e => e.RateC5).HasPrecision(18, 2);
        entity.Property(e => e.RateC6).HasPrecision(18, 2);
        entity.Property(e => e.RateC7).HasPrecision(18, 2);
        entity.Property(e => e.RateC8).HasPrecision(18, 2);
        entity.Property(e => e.RateC9).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.BoothCode });
    }
}

internal sealed class ElectronicTollTagConfiguration : IEntityTypeConfiguration<ElectronicTollTag>
{
    public void Configure(EntityTypeBuilder<ElectronicTollTag> entity)
    {
        entity.ToTable("ElectronicTollTags", "TollsAndTags");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TagNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TagProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignedVehicleEconomicNumber).HasMaxLength(30);
        entity.Property(e => e.AssignedDriverFullName).HasMaxLength(150);
        entity.Property(e => e.BalanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TagNumber });
    }
}

internal sealed class TollRouteConfigConfiguration : IEntityTypeConfiguration<TollRouteConfig>
{
    public void Configure(EntityTypeBuilder<TollRouteConfig> entity)
    {
        entity.ToTable("TollRouteConfigs", "TollsAndTags");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RouteCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ExpectedTollCostC5).HasPrecision(18, 2);
        entity.Property(e => e.ExpectedTollCostC9).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.RouteCode });
    }
}

internal sealed class TollCrossRecordConfiguration : IEntityTypeConfiguration<TollCrossRecord>
{
    public void Configure(EntityTypeBuilder<TollCrossRecord> entity)
    {
        entity.ToTable("TollCrossRecords", "TollsAndTags");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CrossFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TagNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.HighwayName).HasMaxLength(150);
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(150);
        entity.Property(e => e.TripAssignmentFolio).HasMaxLength(40);
        entity.Property(e => e.AxleConfigurationKey).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DebitedAmount).HasPrecision(18, 2);
        entity.Property(e => e.MatchedStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatInvoiceUuid).HasMaxLength(36);
        entity.Property(e => e.LaneNumber).HasMaxLength(40);
        entity.Property(e => e.ClassCode).HasMaxLength(30);
        entity.Property(e => e.RecordSequenceNumber).HasMaxLength(60);
        entity.Property(e => e.RemainingBalance).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CrossFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TagNumber });
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentFolio });
    }
}

internal sealed class TollBoothLegacyProfileConfiguration : IEntityTypeConfiguration<TollBoothLegacyProfile>
{
    public void Configure(EntityTypeBuilder<TollBoothLegacyProfile> entity)
    {
        entity.ToTable("TollBoothLegacyProfiles", "TollsAndTags");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CrossingType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SctOfficialName).HasMaxLength(150);
        entity.Property(e => e.RateC1).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TollBoothId }).IsUnique();
        entity.HasOne<HighwayTollBooth>().WithOne().HasForeignKey<TollBoothLegacyProfile>(e => e.TollBoothId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TollDisputeClaimConfiguration : IEntityTypeConfiguration<TollDisputeClaim>
{
    public void Configure(EntityTypeBuilder<TollDisputeClaim> entity)
    {
        entity.ToTable("TollDisputeClaims", "TollsAndTags");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClaimFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TagNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DisputeReason).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClaimStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ClaimAmount).HasPrecision(18, 2);
        entity.Property(e => e.RefundAmount).HasPrecision(18, 2);
        entity.Property(e => e.ConcessionaireTicketNumber).HasMaxLength(60);

        entity.HasIndex(e => new { e.CompanyId, e.ClaimFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CrossRecordId });
    }
}

internal sealed class SavingsFundCycleConfiguration : IEntityTypeConfiguration<SavingsFundCycle>
{
    public void Configure(EntityTypeBuilder<SavingsFundCycle> entity)
    {
        entity.ToTable("SavingsFundCycles", "Savings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CycleCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CycleName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MaxMonthlySavingsAmount).HasPrecision(18, 2);
        entity.Property(e => e.AnnualLoanInterestRatePercentage).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.CycleCode }).IsUnique();
    }
}
