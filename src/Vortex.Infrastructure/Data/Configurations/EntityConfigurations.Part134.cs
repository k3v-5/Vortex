using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CompanyPayrollRiskProfileConfiguration : IEntityTypeConfiguration<CompanyPayrollRiskProfile>
{
    public void Configure(EntityTypeBuilder<CompanyPayrollRiskProfile> entity)
    {
        entity.ToTable("CompanyPayrollRiskProfiles", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ImssEmployerRegistration).HasMaxLength(25);
        entity.Property(e => e.WorkRiskClassName).HasMaxLength(100);
        entity.Property(e => e.FortnightEndCalculationDays).HasPrecision(10, 4);
        entity.Property(e => e.WorkRiskFactor).HasPrecision(10, 5);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => e.CompanyId)
            .IsUnique()
            .HasDatabaseName("IX_CompanyPayrollRiskProfiles_CompanyId");
        entity.HasOne<Company>()
            .WithOne()
            .HasForeignKey<CompanyPayrollRiskProfile>(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WorkRiskClassCatalogConfiguration : IEntityTypeConfiguration<WorkRiskClassCatalog>
{
    public void Configure(EntityTypeBuilder<WorkRiskClassCatalog> entity)
    {
        entity.ToTable("WorkRiskClassCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DefaultPrimeFactor).HasPrecision(10, 5);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .IsUnique()
            .HasDatabaseName("IX_WorkRiskClassCatalogs_CompanyId_Code");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CompanyRouteParameterRecordConfiguration : IEntityTypeConfiguration<CompanyRouteParameterRecord>
{
    public void Configure(EntityTypeBuilder<CompanyRouteParameterRecord> entity)
    {
        entity.ToTable("CompanyRouteParameterRecords", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RouteType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssetType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SctConfigurationCode).HasMaxLength(50);
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(50);
        entity.Property(e => e.FuelEfficiencyKmPerLiter).HasPrecision(10, 4);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.RouteType, e.AssetType })
            .HasDatabaseName("IX_CompanyRouteParameterRecords_CompanyId_Type");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class RemoteEngineCutDispatchLogConfiguration : IEntityTypeConfiguration<RemoteEngineCutDispatchLog>
{
    public void Configure(EntityTypeBuilder<RemoteEngineCutDispatchLog> entity)
    {
        entity.ToTable("RemoteEngineCutDispatchLogs", "Security");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Imei).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DeviceModel).HasMaxLength(80);
        entity.Property(e => e.DevicePhone).HasMaxLength(40);
        entity.Property(e => e.ActionType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CommandText).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Voltage).HasMaxLength(35);
        entity.Property(e => e.GpsSignal).HasMaxLength(35);
        entity.Property(e => e.Latitude).HasMaxLength(35);
        entity.Property(e => e.Longitude).HasMaxLength(35);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DispatchStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ProtocolId })
            .HasDatabaseName("IX_RemoteEngineCutDispatchLogs_CompanyId_ProtocolId");
        entity.HasOne<RemoteEngineCutProtocol>()
            .WithMany()
            .HasForeignKey(e => e.ProtocolId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class YardFacilityLegacyVisibilityConfiguration : IEntityTypeConfiguration<YardFacilityLegacyVisibility>
{
    public void Configure(EntityTypeBuilder<YardFacilityLegacyVisibility> entity)
    {
        entity.ToTable("YardFacilityLegacyVisibilities", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => e.YardFacilityId)
            .IsUnique()
            .HasDatabaseName("IX_YardFacilityLegacyVisibilities_YardFacilityId");
        entity.HasOne<YardFacility>()
            .WithOne()
            .HasForeignKey<YardFacilityLegacyVisibility>(e => e.YardFacilityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ShippingOrderModificationMetadataConfiguration : IEntityTypeConfiguration<ShippingOrderModificationMetadata>
{
    public void Configure(EntityTypeBuilder<ShippingOrderModificationMetadata> entity)
    {
        entity.ToTable("ShippingOrderModificationMetadatas", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BusinessUnitCode).HasMaxLength(50);
        entity.Property(e => e.TripType).HasMaxLength(50);
        entity.Property(e => e.ContainerSizeCode).HasMaxLength(30);
        entity.Property(e => e.WeightUnitCode).HasMaxLength(20);
        entity.Property(e => e.MeasureUnitCode).HasMaxLength(20);
        entity.Property(e => e.OriginFacilityCode).HasMaxLength(50);
        entity.Property(e => e.DestinationFacilityCode).HasMaxLength(50);
        entity.Property(e => e.TransportMode).HasMaxLength(40);
        entity.Property(e => e.ModificationNotes).HasMaxLength(500);
        entity.Property(e => e.LastModifiedAction).HasMaxLength(30);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => e.ShippingOrderId)
            .IsUnique()
            .HasDatabaseName("IX_ShippingOrderModificationMetadatas_ShippingOrderId");
        entity.HasOne<CustomerShippingOrder>()
            .WithOne()
            .HasForeignKey<ShippingOrderModificationMetadata>(e => e.ShippingOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ShippingOrderRequiredEquipmentConfiguration : IEntityTypeConfiguration<ShippingOrderRequiredEquipment>
{
    public void Configure(EntityTypeBuilder<ShippingOrderRequiredEquipment> entity)
    {
        entity.ToTable("ShippingOrderRequiredEquipments", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EquipmentTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EquipmentDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TemperatureMinCelsius).HasPrecision(8, 2);
        entity.Property(e => e.TemperatureMaxCelsius).HasPrecision(8, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId })
            .HasDatabaseName("IX_ShippingOrderRequiredEquipments_CompanyId_OrderId");
        entity.HasOne<CustomerShippingOrder>()
            .WithMany()
            .HasForeignKey(e => e.ShippingOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
