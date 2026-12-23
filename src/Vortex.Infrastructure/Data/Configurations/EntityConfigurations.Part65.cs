using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class IntermodalContainerConfiguration : IEntityTypeConfiguration<IntermodalContainer>
{
    public void Configure(EntityTypeBuilder<IntermodalContainer> entity)
    {
        entity.ToTable("IntermodalContainers", "Intermodal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContainerNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ShippingLine).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ContainerNumber });
    }
}

internal sealed class ForeignUnitInterchangeConfiguration : IEntityTypeConfiguration<ForeignUnitInterchange>
{
    public void Configure(EntityTypeBuilder<ForeignUnitInterchange> entity)
    {
        entity.ToTable("ForeignUnitInterchanges", "Intermodal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ForeignCarrierLine).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });
    }
}

internal sealed class ForeignBoxMovementConfiguration : IEntityTypeConfiguration<ForeignBoxMovement>
{
    public void Configure(EntityTypeBuilder<ForeignBoxMovement> entity)
    {
        entity.ToTable("ForeignBoxMovements", "Intermodal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BoxEconomicNumber).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.MovementFolio });
    }
}

internal sealed class TeamDriverCrewConfiguration : IEntityTypeConfiguration<TeamDriverCrew>
{
    public void Configure(EntityTypeBuilder<TeamDriverCrew> entity)
    {
        entity.ToTable("TeamDriverCrews", "Intermodal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TeamCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TeamName).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TeamCode });
    }
}

internal sealed class DollyTrailerLinkConfiguration : IEntityTypeConfiguration<DollyTrailerLink>
{
    public void Configure(EntityTypeBuilder<DollyTrailerLink> entity)
    {
        entity.ToTable("DollyTrailerLinks", "Intermodal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConfigurationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DollyEconomicNumber).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ConfigurationCode });
    }
}
internal sealed class FleetTireMasterConfiguration : IEntityTypeConfiguration<FleetTireMaster>
{
    public void Configure(EntityTypeBuilder<FleetTireMaster> entity)
    {
        entity.ToTable("FleetTireMasters", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TireCode });
    }
}

internal sealed class FleetTireAssignmentConfiguration : IEntityTypeConfiguration<FleetTireAssignment>
{
    public void Configure(EntityTypeBuilder<FleetTireAssignment> entity)
    {
        entity.ToTable("FleetTireAssignments", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TireId, e.IsActive });
    }
}

internal sealed class FleetTireInspectionLogConfiguration : IEntityTypeConfiguration<FleetTireInspectionLog>
{
    public void Configure(EntityTypeBuilder<FleetTireInspectionLog> entity)
    {
        entity.ToTable("FleetTireInspectionLogs", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InspectionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InspectionFolio });
    }
}

internal sealed class FleetTireRetreadOrderConfiguration : IEntityTypeConfiguration<FleetTireRetreadOrder>
{
    public void Configure(EntityTypeBuilder<FleetTireRetreadOrder> entity)
    {
        entity.ToTable("FleetTireRetreadOrders", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RetreadFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RetreadFolio });
    }
}

internal sealed class FleetTireScrapRecordConfiguration : IEntityTypeConfiguration<FleetTireScrapRecord>
{
    public void Configure(EntityTypeBuilder<FleetTireScrapRecord> entity)
    {
        entity.ToTable("FleetTireScrapRecords", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ScrapFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ScrapFolio });
    }
}

internal sealed class CommercialPricingParameterConfiguration : IEntityTypeConfiguration<CommercialPricingParameter>
{
    public void Configure(EntityTypeBuilder<CommercialPricingParameter> entity)
    {
        entity.ToTable("CommercialPricingParameters", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AddLoadingCost).HasPrecision(18, 4);
        entity.Property(e => e.AddUnloadingCost).HasPrecision(18, 4);
        entity.Property(e => e.DivideRouteKm).HasPrecision(18, 4);
        entity.Property(e => e.DivideRouteHours).HasPrecision(18, 4);
        entity.Property(e => e.CurrentValue).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class CommercialPricingRateMatrixConfiguration : IEntityTypeConfiguration<CommercialPricingRateMatrix>
{
    public void Configure(EntityTypeBuilder<CommercialPricingRateMatrix> entity)
    {
        entity.ToTable("CommercialPricingRateMatrices", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TravelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CargoType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripModality).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PricePerKm).HasPrecision(18, 4);
        entity.Property(e => e.DriverSalaryPerKm).HasPrecision(18, 4);
        entity.Property(e => e.FixedBaseRate).HasPrecision(18, 4);
        entity.Property(e => e.TargetProfitMarginPercentage).HasPrecision(18, 4);
        entity.Property(e => e.MinimumKmCharge).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.TravelType, e.CargoType, e.TripModality });
    }
}

internal sealed class CommercialCustomerAgreementConfiguration : IEntityTypeConfiguration<CommercialCustomerAgreement>
{
    public void Configure(EntityTypeBuilder<CommercialCustomerAgreement> entity)
    {
        entity.ToTable("CommercialCustomerAgreements", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BaseTariffAmount).HasPrecision(18, 4);
        entity.Property(e => e.FuelSurchargePercentage).HasPrecision(18, 4);
        entity.Property(e => e.VolumeDiscountPercentage).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.Status });
    }
}

internal sealed class CommercialAgreementVehicleCategoryRateConfiguration : IEntityTypeConfiguration<CommercialAgreementVehicleCategoryRate>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementVehicleCategoryRate> entity)
    {
        entity.ToTable("CommercialAgreementVehicleCategoryRates", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VehicleCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SurchargePerKm).HasPrecision(18, 4);
        entity.Property(e => e.GuaranteedPerformanceKmL).HasPrecision(18, 4);
        entity.Property(e => e.EmptyReturnDiscountPercentage).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerAgreementId, e.VehicleCategory });
    }
}

internal sealed class CommercialCustomerIncidentConfiguration : IEntityTypeConfiguration<CommercialCustomerIncident>
{
    public void Configure(EntityTypeBuilder<CommercialCustomerIncident> entity)
    {
        entity.ToTable("CommercialCustomerIncidents", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ClaimAmount).HasPrecision(18, 4);
        entity.Property(e => e.IndemnificationAgreedAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.IncidentFolio });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.Status });
    }
}

internal sealed class CommercialPricingAuthorizationConfiguration : IEntityTypeConfiguration<CommercialPricingAuthorization>
{
    public void Configure(EntityTypeBuilder<CommercialPricingAuthorization> entity)
    {
        entity.ToTable("CommercialPricingAuthorizations", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.UserRole).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MaxDiscountPercentageAllowed).HasPrecision(18, 4);
        entity.Property(e => e.MinProfitMarginPercentageRequired).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.UserId });
    }
}

internal sealed class CommercialPricingLookupItemConfiguration : IEntityTypeConfiguration<CommercialPricingLookupItem>
{
    public void Configure(EntityTypeBuilder<CommercialPricingLookupItem> entity)
    {
        entity.ToTable("CommercialPricingLookupItems", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LookupType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RateValue).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.LookupType, e.Code });
    }
}

internal sealed class TelecomAccountConfiguration : IEntityTypeConfiguration<TelecomAccount>
{
    public void Configure(EntityTypeBuilder<TelecomAccount> entity)
    {
        entity.ToTable("TelecomAccounts", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200);
        entity.Property(e => e.CarrierName).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber });
    }
}

internal sealed class TelecomDataPlanConfiguration : IEntityTypeConfiguration<TelecomDataPlan>
{
    public void Configure(EntityTypeBuilder<TelecomDataPlan> entity)
    {
        entity.ToTable("TelecomDataPlans", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PlanName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MonthlyRentPrice).HasPrecision(18, 2);
        entity.Property(e => e.IncludedDataGigabytes).HasPrecision(18, 2);
        entity.HasOne(e => e.TelecomAccount)
        .WithMany(a => a.DataPlans)
        .HasForeignKey(e => e.TelecomAccountId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TelecomMobileDeviceConfiguration : IEntityTypeConfiguration<TelecomMobileDevice>
{
    public void Configure(EntityTypeBuilder<TelecomMobileDevice> entity)
    {
        entity.ToTable("TelecomMobileDevices", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Imei).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(50);
        entity.Property(e => e.Brand).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PurchaseCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.Imei }).IsUnique();
    }
}

internal sealed class TelecomSimCardConfiguration : IEntityTypeConfiguration<TelecomSimCard>
{
    public void Configure(EntityTypeBuilder<TelecomSimCard> entity)
    {
        entity.ToTable("TelecomSimCards", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PhoneNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.IccidSimNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ShortVpnExtension).HasMaxLength(20);
        entity.HasIndex(e => new { e.CompanyId, e.PhoneNumber });
        entity.HasOne(e => e.TelecomAccount)
        .WithMany(a => a.SimCards)
        .HasForeignKey(e => e.TelecomAccountId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
