using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class MechanicalSystemCatalogConfiguration : IEntityTypeConfiguration<MechanicalSystemCatalog>
{
    public void Configure(EntityTypeBuilder<MechanicalSystemCatalog> entity)
    {
        entity.ToTable("MechanicalSystemCatalogs", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SystemCode }).IsUnique();
    }
}

internal sealed class PreventiveServiceClassificationConfiguration : IEntityTypeConfiguration<PreventiveServiceClassification>
{
    public void Configure(EntityTypeBuilder<PreventiveServiceClassification> entity)
    {
        entity.ToTable("PreventiveServiceClassifications", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EstimatedDurationHours).HasPrecision(18, 2);
        entity.Property(e => e.StandardLaborCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ClassificationCode }).IsUnique();
    }
}

internal sealed class PreventiveMaintenancePlanConfiguration : IEntityTypeConfiguration<PreventiveMaintenancePlan>
{
    public void Configure(EntityTypeBuilder<PreventiveMaintenancePlan> entity)
    {
        entity.ToTable("PreventiveMaintenancePlans", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EstimatedTotalCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.PlanCode }).IsUnique();
        entity.HasOne(e => e.Classification)
        .WithMany(c => c.MaintenancePlans)
        .HasForeignKey(e => e.ClassificationId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PreventivePlanTaskConfiguration : IEntityTypeConfiguration<PreventivePlanTask>
{
    public void Configure(EntityTypeBuilder<PreventivePlanTask> entity)
    {
        entity.ToTable("PreventivePlanTasks", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StandardHours).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.PlanId });
        entity.HasOne(e => e.Plan)
        .WithMany(p => p.Tasks)
        .HasForeignKey(e => e.PlanId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.MechanicalSystem)
        .WithMany(s => s.PlanTasks)
        .HasForeignKey(e => e.SystemId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class VehiclePreventiveAssignmentConfiguration : IEntityTypeConfiguration<VehiclePreventiveAssignment>
{
    public void Configure(EntityTypeBuilder<VehiclePreventiveAssignment> entity)
    {
        entity.ToTable("VehiclePreventiveAssignments", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.VehicleId });
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber });
        entity.HasOne(e => e.Plan)
        .WithMany(p => p.VehicleAssignments)
        .HasForeignKey(e => e.PlanId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PreventiveServiceForecastConfiguration : IEntityTypeConfiguration<PreventiveServiceForecast>
{
    public void Configure(EntityTypeBuilder<PreventiveServiceForecast> entity)
    {
        entity.ToTable("PreventiveServiceForecasts", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.VehicleId });
        entity.HasIndex(e => new { e.CompanyId, e.AlertStatus });
        entity.HasOne(e => e.Plan)
        .WithMany()
        .HasForeignKey(e => e.PlanId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PreventiveWorkshopAppointmentConfiguration : IEntityTypeConfiguration<PreventiveWorkshopAppointment>
{
    public void Configure(EntityTypeBuilder<PreventiveWorkshopAppointment> entity)
    {
        entity.ToTable("PreventiveWorkshopAppointments", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AppointmentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.VehicleId });
        entity.HasOne(e => e.Plan)
        .WithMany()
        .HasForeignKey(e => e.PlanId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class WorkshopNoticeOfFaultConfiguration : IEntityTypeConfiguration<WorkshopNoticeOfFault>
{
    public void Configure(EntityTypeBuilder<WorkshopNoticeOfFault> entity)
    {
        entity.ToTable("WorkshopNoticeOfFaults", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);
        entity.HasIndex(e => new { e.CompanyId, e.NoticeFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.VehicleId });
        entity.HasOne(e => e.MechanicalSystem)
        .WithMany(s => s.FaultNotices)
        .HasForeignKey(e => e.SystemId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class MaintenanceBillableOrderConfiguration : IEntityTypeConfiguration<MaintenanceBillableOrder>
{
    public void Configure(EntityTypeBuilder<MaintenanceBillableOrder> entity)
    {
        entity.ToTable("MaintenanceBillableOrders", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.QuotedLaborHours).HasPrecision(18, 2);
        entity.Property(e => e.LaborHourlyRate).HasPrecision(18, 2);
        entity.Property(e => e.LaborSubtotal).HasPrecision(18, 2);
        entity.Property(e => e.PartsSubtotal).HasPrecision(18, 2);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WorkOrderFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.BillingStatus });
    }
}

internal sealed class MaintenanceAssociatedPartConfiguration : IEntityTypeConfiguration<MaintenanceAssociatedPart>
{
    public void Configure(EntityTypeBuilder<MaintenanceAssociatedPart> entity)
    {
        entity.ToTable("MaintenanceAssociatedParts", "FleetMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Quantity).HasPrecision(18, 2);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.UnitPriceCharged).HasPrecision(18, 2);
        entity.Property(e => e.LineSubtotal).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.BillableOrderId });
        entity.HasOne(e => e.BillableOrder)
        .WithMany(o => o.AssociatedParts)
        .HasForeignKey(e => e.BillableOrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CfdiCartaPorteDocumentConfiguration : IEntityTypeConfiguration<CfdiCartaPorteDocument>
{
    public void Configure(EntityTypeBuilder<CfdiCartaPorteDocument> entity)
    {
        entity.ToTable("CartaPorteDocuments", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Series).HasMaxLength(20);
        entity.Property(e => e.CcpVersion).HasMaxLength(10);
        entity.Property(e => e.DocumentType).HasMaxLength(20);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.VehiclePlates).HasMaxLength(20);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.OperatorTaxId).HasMaxLength(20);
        entity.Property(e => e.ClientName).HasMaxLength(150);
        entity.Property(e => e.ClientTaxId).HasMaxLength(20);
        entity.Property(e => e.StampingStatus).HasMaxLength(30);
        entity.Property(e => e.SatFiscalUuid).HasMaxLength(60);
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.TotalGrossWeightKg).HasPrecision(18, 3);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxRetainedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SatFiscalUuid });
        entity.HasQueryFilter(e => !e.IsDeleted);

        entity.HasMany(e => e.Locations)
        .WithOne()
        .HasForeignKey(l => l.CartaPorteDocumentId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Merchandises)
        .WithOne()
        .HasForeignKey(m => m.CartaPorteDocumentId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.FederalTransport)
        .WithOne()
        .HasForeignKey<CartaPorteFederalTransport>(t => t.CartaPorteDocumentId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Insurance)
        .WithOne()
        .HasForeignKey<CartaPorteInsurance>(i => i.CartaPorteDocumentId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CartaPorteLocationConfiguration : IEntityTypeConfiguration<CartaPorteLocation>
{
    public void Configure(EntityTypeBuilder<CartaPorteLocation> entity)
    {
        entity.ToTable("CartaPorteLocations", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LocationType).HasMaxLength(20);
        entity.Property(e => e.LocationCodeIdSat).HasMaxLength(20);
        entity.Property(e => e.TaxIdRfc).HasMaxLength(20);
        entity.Property(e => e.NameOrBusinessName).HasMaxLength(150);
        entity.Property(e => e.Street).HasMaxLength(150);
        entity.Property(e => e.ExteriorNumber).HasMaxLength(50);
        entity.Property(e => e.ColonyName).HasMaxLength(100);
        entity.Property(e => e.MunicipalityName).HasMaxLength(100);
        entity.Property(e => e.StateCode).HasMaxLength(10);
        entity.Property(e => e.CountryCode).HasMaxLength(10);
        entity.Property(e => e.PostalCode).HasMaxLength(10);
        entity.Property(e => e.DistanceTraveledKm).HasPrecision(18, 2);
        entity.HasIndex(e => e.CartaPorteDocumentId);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CartaPorteMerchandiseConfiguration : IEntityTypeConfiguration<CartaPorteMerchandise>
{
    public void Configure(EntityTypeBuilder<CartaPorteMerchandise> entity)
    {
        entity.ToTable("CartaPorteMerchandises", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductCode).HasMaxLength(20);
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.SatUnitCode).HasMaxLength(10);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10);
        entity.Property(e => e.Quantity).HasPrecision(18, 3);
        entity.Property(e => e.WeightInKg).HasPrecision(18, 3);
        entity.Property(e => e.DeclaredValueAmount).HasPrecision(18, 2);
        entity.HasIndex(e => e.CartaPorteDocumentId);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CartaPorteFederalTransportConfiguration : IEntityTypeConfiguration<CartaPorteFederalTransport>
{
    public void Configure(EntityTypeBuilder<CartaPorteFederalTransport> entity)
    {
        entity.ToTable("CartaPorteFederalTransports", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SctPermitType).HasMaxLength(20);
        entity.Property(e => e.SctPermitNumber).HasMaxLength(50);
        entity.Property(e => e.VehicleConfigurationSat).HasMaxLength(20);
        entity.Property(e => e.LicensePlates).HasMaxLength(20);
        entity.Property(e => e.GrossVehicleWeightTons).HasPrecision(18, 2);
        entity.HasIndex(e => e.CartaPorteDocumentId).IsUnique();
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CartaPorteTransportFigureConfiguration : IEntityTypeConfiguration<CartaPorteTransportFigure>
{
    public void Configure(EntityTypeBuilder<CartaPorteTransportFigure> entity)
    {
        entity.ToTable("CartaPorteTransportFigures", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FigureTypeSat).HasMaxLength(10);
        entity.Property(e => e.TaxIdRfc).HasMaxLength(20);
        entity.Property(e => e.FullName).HasMaxLength(150);
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.CartaPorteDocumentId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CartaPorteInsuranceConfiguration : IEntityTypeConfiguration<CartaPorteInsurance>
{
    public void Configure(EntityTypeBuilder<CartaPorteInsurance> entity)
    {
        entity.ToTable("CartaPorteInsurances", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CivilLiabilityInsurer).HasMaxLength(100);
        entity.Property(e => e.CivilLiabilityPolicyNumber).HasMaxLength(50);
        entity.Property(e => e.EnvironmentalInsurer).HasMaxLength(100);
        entity.Property(e => e.EnvironmentalPolicyNumber).HasMaxLength(50);
        entity.Property(e => e.CargoInsurer).HasMaxLength(100);
        entity.Property(e => e.CargoPolicyNumber).HasMaxLength(50);
        entity.Property(e => e.InsuranceCoverageAmount).HasPrecision(18, 2);
        entity.HasIndex(e => e.CartaPorteDocumentId).IsUnique();
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CfdiCartaPorteCancellationLogConfiguration : IEntityTypeConfiguration<CfdiCartaPorteCancellationLog>
{
    public void Configure(EntityTypeBuilder<CfdiCartaPorteCancellationLog> entity)
    {
        entity.ToTable("CartaPorteCancellationLogs", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.SatFiscalUuid).HasMaxLength(60);
        entity.Property(e => e.CancellationReasonCode).HasMaxLength(10);
        entity.Property(e => e.SubstitutionSatUuid).HasMaxLength(60);
        entity.Property(e => e.RequestedByUserName).HasMaxLength(100);
        entity.Property(e => e.SatCancellationStatus).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.CartaPorteDocumentId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
