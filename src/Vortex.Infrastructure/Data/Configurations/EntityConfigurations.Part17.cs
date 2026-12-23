using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TireDismountAndScrapRecordConfiguration : IEntityTypeConfiguration<TireDismountAndScrapRecord>
{
    public void Configure(EntityTypeBuilder<TireDismountAndScrapRecord> entity)
    {
        entity.ToTable("TireDismountAndScrapRecords", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DismountFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PositionCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DismountReason).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DismountedByTechnician).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DispositionDestination).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ScrapAuthorizationSupervisor).HasMaxLength(150);
        entity.Property(e => e.ScrapDisposalCertificateFolio).HasMaxLength(100);
        entity.Property(e => e.DiagnosticNotes).HasMaxLength(500);

        entity.Property(e => e.DismountTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.ScrapSalvageCreditAmount).HasPrecision(18, 2);

        entity.HasIndex(e => e.DismountFolio).IsUnique();
    }
}

internal sealed class TireAxleWearAnalysisConfiguration : IEntityTypeConfiguration<TireAxleWearAnalysis>
{
    public void Configure(EntityTypeBuilder<TireAxleWearAnalysis> entity)
    {
        entity.ToTable("TireAxleWearAnalyses", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AnalysisFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AxleType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EvaluatedBySpecialist).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LeftTireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RightTireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MechanicalDiagnostic).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RecommendedAction).HasMaxLength(250).IsRequired();

        entity.Property(e => e.LeftOuterMm).HasPrecision(18, 2);
        entity.Property(e => e.LeftCenterMm).HasPrecision(18, 2);
        entity.Property(e => e.LeftInnerMm).HasPrecision(18, 2);
        entity.Property(e => e.RightOuterMm).HasPrecision(18, 2);
        entity.Property(e => e.RightCenterMm).HasPrecision(18, 2);
        entity.Property(e => e.RightInnerMm).HasPrecision(18, 2);
        entity.Property(e => e.LeftWearDeltaMm).HasPrecision(18, 2);
        entity.Property(e => e.RightWearDeltaMm).HasPrecision(18, 2);
        entity.Property(e => e.CrossAxleDeltaMm).HasPrecision(18, 2);

        entity.HasIndex(e => e.AnalysisFolio).IsUnique();
    }
}

internal sealed class TireCasingRetreadEvaluationConfiguration : IEntityTypeConfiguration<TireCasingRetreadEvaluation>
{
    public void Configure(EntityTypeBuilder<TireCasingRetreadEvaluation> entity)
    {
        entity.ToTable("TireCasingRetreadEvaluations", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EvaluationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DotSerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlantInspectorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RetreadPlantName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EvaluationVerdict).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AppliedTreadModelTarget).HasMaxLength(150);
        entity.Property(e => e.TechnicalComments).HasMaxLength(500);

        entity.Property(e => e.EstimatedCasingSalvageValue).HasPrecision(18, 2);

        entity.HasIndex(e => e.EvaluationFolio).IsUnique();
    }
}

internal sealed class TireConditionCatalogConfiguration : IEntityTypeConfiguration<TireConditionCatalog>
{
    public void Configure(EntityTypeBuilder<TireConditionCatalog> entity)
    {
        entity.ToTable("TireConditionCatalogs", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConditionCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConditionName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ConditionCode });
    }
}

internal sealed class TireSizeSpecificationCatalogConfiguration : IEntityTypeConfiguration<TireSizeSpecificationCatalog>
{
    public void Configure(EntityTypeBuilder<TireSizeSpecificationCatalog> entity)
    {
        entity.ToTable("TireSizeSpecificationCatalogs", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SizeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConstructionType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SpeedRating).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RecommendedRimType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RimDiameterInches).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SizeCode });
    }
}

internal sealed class TireDamageTypeCatalogConfiguration : IEntityTypeConfiguration<TireDamageTypeCatalog>
{
    public void Configure(EntityTypeBuilder<TireDamageTypeCatalog> entity)
    {
        entity.ToTable("TireDamageTypeCatalogs", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DamageCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DamageName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TireZoneAffected).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SeverityGrade).HasMaxLength(30).IsRequired();
        entity.Property(e => e.StandardReferenceTmc).HasMaxLength(100).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DamageCode });
    }
}

internal sealed class TireBrandModelCatalogConfiguration : IEntityTypeConfiguration<TireBrandModelCatalog>
{
    public void Configure(EntityTypeBuilder<TireBrandModelCatalog> entity)
    {
        entity.ToTable("TireBrandModelCatalogs", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BrandName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ModelName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TargetAxleApplication).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CountryOfOrigin).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OriginalTreadDepthMm).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.BrandName, e.ModelName });
    }
}

internal sealed class TripOperationalIncidentConfiguration : IEntityTypeConfiguration<TripOperationalIncident>
{
    public void Configure(EntityTypeBuilder<TripOperationalIncident> entity)
    {
        entity.ToTable("TripOperationalIncidents", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.IncidentLocation).HasMaxLength(250).IsRequired();
        entity.Property(e => e.IncidentTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SeverityLevel).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RootCauseCategory).HasMaxLength(50);
        entity.Property(e => e.EstimatedEconomicCost).HasPrecision(18, 2);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);

        entity.HasIndex(e => new { e.CompanyId, e.IncidentFolio });
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class CustomerIncidentNotificationConfiguration : IEntityTypeConfiguration<CustomerIncidentNotification>
{
    public void Configure(EntityTypeBuilder<CustomerIncidentNotification> entity)
    {
        entity.ToTable("CustomerIncidentNotifications", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.NotificationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustomerContactName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustomerContactEmail).HasMaxLength(150).IsRequired();
        entity.Property(e => e.NotificationMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClientAcknowledgmentStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AcknowledgedByContact).HasMaxLength(150);

        entity.HasIndex(e => new { e.CompanyId, e.NotificationFolio });
        entity.HasIndex(e => new { e.CompanyId, e.IncidentId });
    }
}

internal sealed class CustomerServiceLevelAgreementIncidentConfiguration : IEntityTypeConfiguration<CustomerServiceLevelAgreementIncident>
{
    public void Configure(EntityTypeBuilder<CustomerServiceLevelAgreementIncident> entity)
    {
        entity.ToTable("CustomerServiceLevelAgreementIncidents", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.IncidentTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PenaltyPerHourExcessAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxPenaltyCapAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.IncidentTypeCode });
    }
}

internal sealed class TripIncidentTypeCatalogConfiguration : IEntityTypeConfiguration<TripIncidentTypeCatalog>
{
    public void Configure(EntityTypeBuilder<TripIncidentTypeCatalog> entity)
    {
        entity.ToTable("TripIncidentTypeCatalogs", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TypeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DefaultSeverityLevel).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TypeCode });
    }
}

internal sealed class MobileTelephonyDeviceConfiguration : IEntityTypeConfiguration<MobileTelephonyDevice>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyDevice> entity)
    {
        entity.ToTable("MobileTelephonyDevices", "MobileTelephony");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Brand).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Imei).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InternalStorage).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Processor).HasMaxLength(50);
        entity.Property(e => e.FrontCamera).HasMaxLength(50);
        entity.Property(e => e.RearCamera).HasMaxLength(50);
        entity.Property(e => e.Supplier).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DeviceType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OperatingSystem).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MacAddressWifi).HasMaxLength(50);
        entity.Property(e => e.CommercialValue).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Imei });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class MobileTelephonySimChipConfiguration : IEntityTypeConfiguration<MobileTelephonySimChip>
{
    public void Configure(EntityTypeBuilder<MobileTelephonySimChip> entity)
    {
        entity.ToTable("MobileTelephonySimChips", "MobileTelephony");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SimCardIccid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PhoneNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.NetworkShortNumber).HasMaxLength(30);
        entity.Property(e => e.CarrierCompany).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CorporateAccountNumber).HasMaxLength(50);
        entity.Property(e => e.ParentAccountNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ApnConfiguration).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.SimCardIccid });
        entity.HasIndex(e => new { e.CompanyId, e.PhoneNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class MobileTelephonyDataPlanConfiguration : IEntityTypeConfiguration<MobileTelephonyDataPlan>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyDataPlan> entity)
    {
        entity.ToTable("MobileTelephonyDataPlans", "MobileTelephony");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PlanName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IncludedMinutesAllCarriers).HasMaxLength(50);
        entity.Property(e => e.IncludedMinutesVpn).HasMaxLength(50);
        entity.Property(e => e.IncludedSms).HasMaxLength(50);
        entity.Property(e => e.IncludedDataGigabytes).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MonthlyRentPrice).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.PlanName });
    }
}
