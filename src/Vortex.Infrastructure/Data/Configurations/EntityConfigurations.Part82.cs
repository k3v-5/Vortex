using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UnitClientRetentionHoldConfiguration : IEntityTypeConfiguration<UnitClientRetentionHold>
{
    public void Configure(EntityTypeBuilder<UnitClientRetentionHold> entity)
    {
        entity.ToTable("UnitClientRetentionHolds", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.ReleaseStatus });
    }
}

internal sealed class UnitEquipmentRelationConfiguration : IEntityTypeConfiguration<UnitEquipmentRelation>
{
    public void Configure(EntityTypeBuilder<UnitEquipmentRelation> entity)
    {
        entity.ToTable("UnitEquipmentRelations", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PrimaryUnitId, e.SecondaryUnitId });
    }
}

internal sealed class CarrierInstructionConfiguration : IEntityTypeConfiguration<CarrierInstruction>
{
    public void Configure(EntityTypeBuilder<CarrierInstruction> entity)
    {
        entity.ToTable("CarrierInstructions", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CarrierId });
    }
}

internal sealed class TireMasterConfiguration : IEntityTypeConfiguration<TireMaster>
{
    public void Configure(EntityTypeBuilder<TireMaster> entity)
    {
        entity.ToTable("TireMasters", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SerialNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasMany(e => e.MountHistory).WithOne(e => e.Tire).HasForeignKey(e => e.TireId);
        entity.HasMany(e => e.Inspections).WithOne(e => e.Tire).HasForeignKey(e => e.TireId);
        entity.HasMany(e => e.RetreadOrders).WithOne(e => e.Tire).HasForeignKey(e => e.TireId);
    }
}

internal sealed class TireProcessRetreadOrderConfiguration : IEntityTypeConfiguration<TireProcessRetreadOrder>
{
    public void Configure(EntityTypeBuilder<TireProcessRetreadOrder> entity)
    {
        entity.ToTable("TireProcessRetreadOrders", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TireId });
    }
}

internal sealed class TireAssignmentMountConfiguration : IEntityTypeConfiguration<TireAssignmentMount>
{
    public void Configure(EntityTypeBuilder<TireAssignmentMount> entity)
    {
        entity.ToTable("TireAssignmentMounts", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TireId, e.IsCurrentlyMounted });
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.PositionCode });
    }
}

internal sealed class TireLifecycleInspectionConfiguration : IEntityTypeConfiguration<TireLifecycleInspection>
{
    public void Configure(EntityTypeBuilder<TireLifecycleInspection> entity)
    {
        entity.ToTable("TireLifecycleInspections", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TireId, e.InspectionDateUtc });
        entity.HasIndex(e => new { e.CompanyId, e.WearStatus });
    }
}

internal sealed class TireBrandConfiguration : IEntityTypeConfiguration<TireBrand>
{
    public void Configure(EntityTypeBuilder<TireBrand> entity)
    {
        entity.ToTable("TireBrands", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BrandCode }).IsUnique();
    }
}

internal sealed class TireSizeConfiguration : IEntityTypeConfiguration<TireSize>
{
    public void Configure(EntityTypeBuilder<TireSize> entity)
    {
        entity.ToTable("TireSizes", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SizeCode }).IsUnique();
    }
}

internal sealed class TireModelConfiguration : IEntityTypeConfiguration<TireModel>
{
    public void Configure(EntityTypeBuilder<TireModel> entity)
    {
        entity.ToTable("TireModels", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ModelCode }).IsUnique();
    }
}

internal sealed class TirePositionSchemeConfiguration : IEntityTypeConfiguration<TirePositionScheme>
{
    public void Configure(EntityTypeBuilder<TirePositionScheme> entity)
    {
        entity.ToTable("TirePositionSchemes", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PositionCode }).IsUnique();
    }
}

internal sealed class TireDamageTypeConfiguration : IEntityTypeConfiguration<TireDamageType>
{
    public void Configure(EntityTypeBuilder<TireDamageType> entity)
    {
        entity.ToTable("TireDamageTypes", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.DamageCode }).IsUnique();
    }
}

internal sealed class TireScrapDisposalConfiguration : IEntityTypeConfiguration<TireScrapDisposal>
{
    public void Configure(EntityTypeBuilder<TireScrapDisposal> entity)
    {
        entity.ToTable("TireScrapDisposals", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TireId });
    }
}

internal sealed class AutomatedReportScheduleConfiguration : IEntityTypeConfiguration<AutomatedReportSchedule>
{
    public void Configure(EntityTypeBuilder<AutomatedReportSchedule> entity)
    {
        entity.ToTable("AutomatedReportSchedules", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScheduleCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ReportType });
        entity.HasIndex(e => new { e.CompanyId, e.IsActive });
        entity.HasMany(e => e.Recipients).WithOne(e => e.Schedule).HasForeignKey(e => e.ScheduleId);
        entity.HasMany(e => e.FilterParameters).WithOne(e => e.Schedule).HasForeignKey(e => e.ScheduleId);
    }
}

internal sealed class AutomatedReportRecipientConfiguration : IEntityTypeConfiguration<AutomatedReportRecipient>
{
    public void Configure(EntityTypeBuilder<AutomatedReportRecipient> entity)
    {
        entity.ToTable("AutomatedReportRecipients", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScheduleId, e.EmailAddress });
    }
}

internal sealed class AutomatedReportFilterParameterConfiguration : IEntityTypeConfiguration<AutomatedReportFilterParameter>
{
    public void Configure(EntityTypeBuilder<AutomatedReportFilterParameter> entity)
    {
        entity.ToTable("AutomatedReportFilterParameters", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScheduleId, e.ParameterKey });
    }
}

internal sealed class AsyncReportExecutionRequestConfiguration : IEntityTypeConfiguration<AsyncReportExecutionRequest>
{
    public void Configure(EntityTypeBuilder<AsyncReportExecutionRequest> entity)
    {
        entity.ToTable("AsyncReportExecutionRequests", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.RequestFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class GraphicDashboardGroupConfiguration : IEntityTypeConfiguration<GraphicDashboardGroup>
{
    public void Configure(EntityTypeBuilder<GraphicDashboardGroup> entity)
    {
        entity.ToTable("GraphicDashboardGroups", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.GroupCode }).IsUnique();
        entity.HasMany(e => e.Items).WithOne(e => e.Group).HasForeignKey(e => e.GroupId);
    }
}

internal sealed class GraphicDashboardItemConfiguration : IEntityTypeConfiguration<GraphicDashboardItem>
{
    public void Configure(EntityTypeBuilder<GraphicDashboardItem> entity)
    {
        entity.ToTable("GraphicDashboardItems", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.GroupId, e.SortOrder });
    }
}

internal sealed class AnalyticsMetricDefinitionConfiguration : IEntityTypeConfiguration<AnalyticsMetricDefinition>
{
    public void Configure(EntityTypeBuilder<AnalyticsMetricDefinition> entity)
    {
        entity.ToTable("AnalyticsMetricDefinitions", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.MetricCode }).IsUnique();
        entity.Property(e => e.TargetBenchmarkValue).HasPrecision(18, 4);
        entity.Property(e => e.WarningThresholdValue).HasPrecision(18, 4);
        entity.Property(e => e.CriticalThresholdValue).HasPrecision(18, 4);
    }
}

internal sealed class NotificationOutboxMessageConfiguration : IEntityTypeConfiguration<NotificationOutboxMessage>
{
    public void Configure(EntityTypeBuilder<NotificationOutboxMessage> entity)
    {
        entity.ToTable("NotificationOutboxMessages", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.MessageTrackingId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasMany(e => e.Attachments).WithOne(e => e.OutboxMessage).HasForeignKey(e => e.OutboxMessageId);
    }
}

internal sealed class NotificationOutboxAttachmentConfiguration : IEntityTypeConfiguration<NotificationOutboxAttachment>
{
    public void Configure(EntityTypeBuilder<NotificationOutboxAttachment> entity)
    {
        entity.ToTable("NotificationOutboxAttachments", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.OutboxMessageId });
    }
}

internal sealed class BusinessIntelligenceInsightQueryConfiguration : IEntityTypeConfiguration<BusinessIntelligenceInsightQuery>
{
    public void Configure(EntityTypeBuilder<BusinessIntelligenceInsightQuery> entity)
    {
        entity.ToTable("BusinessIntelligenceInsightQueries", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.QueryCode }).IsUnique();
    }
}

internal sealed class CustomerPortalAccountConfiguration : IEntityTypeConfiguration<CustomerPortalAccount>
{
    public void Configure(EntityTypeBuilder<CustomerPortalAccount> entity)
    {
        entity.ToTable("CustomerPortalAccounts", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Username }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
    }
}

internal sealed class FreightShipmentTrackingConfiguration : IEntityTypeConfiguration<FreightShipmentTracking>
{
    public void Configure(EntityTypeBuilder<FreightShipmentTracking> entity)
    {
        entity.ToTable("FreightShipmentTrackings", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ShipmentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.CurrentStatus });
    }
}

internal sealed class GpsAssetPositionConfiguration : IEntityTypeConfiguration<GpsAssetPosition>
{
    public void Configure(EntityTypeBuilder<GpsAssetPosition> entity)
    {
        entity.ToTable("GpsAssetPositions", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.VehicleUnitEconomic });
        entity.HasIndex(e => new { e.CompanyId, e.TrailerEconomic });
        entity.HasIndex(e => new { e.CompanyId, e.TimestampUtc });
    }
}

internal sealed class FreightCheckpointEventConfiguration : IEntityTypeConfiguration<FreightCheckpointEvent>
{
    public void Configure(EntityTypeBuilder<FreightCheckpointEvent> entity)
    {
        entity.ToTable("FreightCheckpointEvents", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ShipmentId });
        entity.HasIndex(e => new { e.CompanyId, e.EventCode });
    }
}

internal sealed class DeliveryProofEvidenceConfiguration : IEntityTypeConfiguration<DeliveryProofEvidence>
{
    public void Configure(EntityTypeBuilder<DeliveryProofEvidence> entity)
    {
        entity.ToTable("DeliveryProofEvidences", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ShipmentId });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.DocumentType });
    }
}

internal sealed class SuatSecurityAlertConfiguration : IEntityTypeConfiguration<SuatSecurityAlert>
{
    public void Configure(EntityTypeBuilder<SuatSecurityAlert> entity)
    {
        entity.ToTable("SuatSecurityAlerts", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ShipmentId });
        entity.HasIndex(e => new { e.CompanyId, e.IsResolved });
        entity.HasIndex(e => new { e.CompanyId, e.Severity });
    }
}
