using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CrossBorderCarrierInterchangeConfiguration : IEntityTypeConfiguration<CrossBorderCarrierInterchange>
{
    public void Configure(EntityTypeBuilder<CrossBorderCarrierInterchange> entity)
    {
        entity.ToTable("CrossBorderCarrierInterchanges", "CrossBorderAndForeignTrade");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InterchangeFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EquipmentNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EquipmentType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EquipmentOwnerCarrier).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UsCarrierDot).HasMaxLength(30);
        entity.Property(e => e.UsCarrierMc).HasMaxLength(30);
        entity.Property(e => e.UsCarrierScac).HasMaxLength(10);
        entity.Property(e => e.InterchangeType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BridgePortOfEntry).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DamageDescription).HasMaxLength(1000);
        entity.Property(e => e.SecuritySeal1).HasMaxLength(50);
        entity.Property(e => e.SecuritySeal2).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InterchangeFolio });
        entity.HasIndex(e => new { e.CompanyId, e.EquipmentNumber });
        entity.HasIndex(e => new { e.CompanyId, e.BridgePortOfEntry });
    }
}

internal sealed class CustomsBrokerAgencyRecordConfiguration : IEntityTypeConfiguration<CustomsBrokerAgencyRecord>
{
    public void Configure(EntityTypeBuilder<CustomsBrokerAgencyRecord> entity)
    {
        entity.ToTable("CustomsBrokerAgencyRecords", "CrossBorderAndForeignTrade");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgencyCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AgencyTradeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LegalName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TaxId).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PatentNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PrincipalBrokerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BorderCrossingPort).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ContactEmail).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.CreditLimitUsd).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AgencyCode });
        entity.HasIndex(e => new { e.CompanyId, e.PatentNumber });
        entity.HasIndex(e => new { e.CompanyId, e.TaxId });
    }
}

internal sealed class CrossBorderReceivableAccountConfiguration : IEntityTypeConfiguration<CrossBorderReceivableAccount>
{
    public void Configure(EntityTypeBuilder<CrossBorderReceivableAccount> entity)
    {
        entity.ToTable("CrossBorderReceivableAccounts", "CrossBorderAndForeignTrade");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerTaxId).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginalAmountUsd).HasPrecision(18, 2);
        entity.Property(e => e.BalanceDueUsd).HasPrecision(18, 2);
        entity.Property(e => e.TotalPaidUsd).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ContrareciboFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceFolio });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerTaxId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class FleetOemWarrantyPolicyConfiguration : IEntityTypeConfiguration<FleetOemWarrantyPolicy>
{
    public void Configure(EntityTypeBuilder<FleetOemWarrantyPolicy> entity)
    {
        entity.ToTable("FleetOemWarrantyPolicies", "FleetWarrantiesAndDealers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PolicyFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OemManufacturer).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EquipmentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CoverageName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LaborCoveragePercent).HasPrecision(8, 4);
        entity.Property(e => e.PartsCoveragePercent).HasPrecision(8, 4);
        entity.Property(e => e.DeductibleUsd).HasPrecision(18, 2);
        entity.Property(e => e.DeductibleMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.PolicyFolio });
        entity.HasIndex(e => new { e.CompanyId, e.OemManufacturer });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class FleetWarrantyClaimConfiguration : IEntityTypeConfiguration<FleetWarrantyClaim>
{
    public void Configure(EntityTypeBuilder<FleetWarrantyClaim> entity)
    {
        entity.ToTable("FleetWarrantyClaims", "FleetWarrantiesAndDealers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClaimFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehicleVin).HasMaxLength(20).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TechnicalDiagnosis).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.ClaimedPartsAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.ClaimedLaborAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalClaimedMxn).HasPrecision(18, 2);
        entity.Property(e => e.ApprovedAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ApprovalRejectionNotes).HasMaxLength(500);
        entity.Property(e => e.CoreReturnTrackingNumber).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClaimFolio });
        entity.HasIndex(e => new { e.CompanyId, e.VehicleVin });
        entity.HasIndex(e => new { e.CompanyId, e.UnitNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class AuthorizedDealerAgencyConfiguration : IEntityTypeConfiguration<AuthorizedDealerAgency>
{
    public void Configure(EntityTypeBuilder<AuthorizedDealerAgency> entity)
    {
        entity.ToTable("AuthorizedDealerAgencies", "FleetWarrantiesAndDealers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DealerCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.LegalBusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TradeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BrandOem).HasMaxLength(50).IsRequired();
        entity.Property(e => e.StateProvince).HasMaxLength(50).IsRequired();
        entity.Property(e => e.City).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FullAddress).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Latitude).HasPrecision(12, 8);
        entity.Property(e => e.Longitude).HasPrecision(12, 8);
        entity.Property(e => e.EmergencyPhone247).HasMaxLength(50);
        entity.Property(e => e.WarrantyEmail).HasMaxLength(150);
        entity.Property(e => e.ServiceManagerName).HasMaxLength(150);
        entity.Property(e => e.CreditLimitMxn).HasPrecision(18, 2);
        entity.Property(e => e.AgreementStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DealerCode });
        entity.HasIndex(e => new { e.CompanyId, e.BrandOem });
        entity.HasIndex(e => new { e.CompanyId, e.AgreementStatus });
    }
}

internal sealed class DealerServiceAgreementConfiguration : IEntityTypeConfiguration<DealerServiceAgreement>
{
    public void Configure(EntityTypeBuilder<DealerServiceAgreement> entity)
    {
        entity.ToTable("DealerServiceAgreements", "FleetWarrantiesAndDealers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BrandOem).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AgreedLaborHourlyRateMxn).HasPrecision(18, 2);
        entity.Property(e => e.OriginalPartsDiscountPercent).HasPrecision(8, 4);
        entity.Property(e => e.TowingDiscountPercent).HasPrecision(8, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TermsConditionsNotes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio });
        entity.HasIndex(e => new { e.CompanyId, e.DealerAgencyId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class RecoveredWorkshopPartConfiguration : IEntityTypeConfiguration<RecoveredWorkshopPart>
{
    public void Configure(EntityTypeBuilder<RecoveredWorkshopPart> entity)
    {
        entity.ToTable("RecoveredWorkshopParts", "FleetWarrantiesAndDealers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RecoveryFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceUnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BrandManufacturer).HasMaxLength(100);
        entity.Property(e => e.ComponentCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PhysicalCondition).HasMaxLength(30).IsRequired();
        entity.Property(e => e.QualityInspectorNotes).HasMaxLength(500);
        entity.Property(e => e.RecoveryCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedRefurbishedValueMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.WarehouseBinLocation).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.RecoveryFolio });
        entity.HasIndex(e => new { e.CompanyId, e.PartNumber });
        entity.HasIndex(e => new { e.CompanyId, e.PhysicalCondition });
    }
}

internal sealed class VehicleVinWarrantyAssignmentConfiguration : IEntityTypeConfiguration<VehicleVinWarrantyAssignment>
{
    public void Configure(EntityTypeBuilder<VehicleVinWarrantyAssignment> entity)
    {
        entity.ToTable("VehicleVinWarrantyAssignments", "FleetWarrantiesAndDealers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VehicleVin).HasMaxLength(20).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BrandModel).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TotalRecoveredAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.VehicleVin });
        entity.HasIndex(e => new { e.CompanyId, e.UnitNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class EquipmentManufacturerConfiguration : IEntityTypeConfiguration<EquipmentManufacturer>
{
    public void Configure(EntityTypeBuilder<EquipmentManufacturer> entity)
    {
        entity.ToTable("EquipmentManufacturers", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CountryOfOrigin).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TaxId).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ContactEmail).HasMaxLength(100);
        entity.Property(e => e.SupportPhone).HasMaxLength(50);
        entity.Property(e => e.WebsiteUrl).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
        entity.HasIndex(e => new { e.CompanyId, e.Category });
    }
}

internal sealed class EquipmentBrandConfiguration : IEntityTypeConfiguration<EquipmentBrand>
{
    public void Configure(EntityTypeBuilder<EquipmentBrand> entity)
    {
        entity.ToTable("EquipmentBrands", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Segment).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
        entity.HasIndex(e => new { e.CompanyId, e.ManufacturerId });
    }
}

internal sealed class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
{
    public void Configure(EntityTypeBuilder<VehicleModel> entity)
    {
        entity.ToTable("VehicleModels", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ModelCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CommercialName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VehicleCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DefaultEngine).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AxleConfiguration).HasMaxLength(20).IsRequired();
        entity.Property(e => e.GrossVehicleWeightRatingKg).HasPrecision(18, 2);
        entity.Property(e => e.FuelType).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ModelCode });
        entity.HasIndex(e => new { e.CompanyId, e.BrandId });
        entity.HasIndex(e => new { e.CompanyId, e.VehicleCategory });
    }
}

internal sealed class ProductFamilyConfiguration : IEntityTypeConfiguration<ProductFamily>
{
    public void Configure(EntityTypeBuilder<ProductFamily> entity)
    {
        entity.ToTable("ProductFamilies", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ClassificationGroup).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatExpenseClassification).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DefaultCostCenter).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code });
        entity.HasIndex(e => new { e.CompanyId, e.ClassificationGroup });
    }
}

internal sealed class EquipmentSeriesConfiguration : IEntityTypeConfiguration<EquipmentSeries>
{
    public void Configure(EntityTypeBuilder<EquipmentSeries> entity)
    {
        entity.ToTable("EquipmentSeries", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SeriesCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ChassisPrefix).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PowertrainConfiguration).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ListPriceMxn).HasPrecision(18, 2);
        entity.Property(e => e.EmissionStandard).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SeriesCode });
        entity.HasIndex(e => new { e.CompanyId, e.VehicleModelId });
    }
}
