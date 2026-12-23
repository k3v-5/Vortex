using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AccountExecutiveLegacyExtensionConfiguration : IEntityTypeConfiguration<AccountExecutiveLegacyExtension>
{
    public void Configure(EntityTypeBuilder<AccountExecutiveLegacyExtension> entity)
    {
        entity.ToTable("AccountExecutiveLegacyExtensions", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.AccountExecutiveRelationship)
            .WithOne()
            .HasForeignKey<AccountExecutiveLegacyExtension>(e => e.AccountExecutiveRelationshipId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150);
        entity.Property(e => e.AllowedHours).HasPrecision(10, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.AccountExecutiveRelationshipId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class TripIncidentLegacyExtensionConfiguration : IEntityTypeConfiguration<TripIncidentLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TripIncidentLegacyExtension> entity)
    {
        entity.ToTable("TripIncidentLegacyExtensions", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.TripOperationalIncident)
            .WithOne()
            .HasForeignKey<TripIncidentLegacyExtension>(e => e.TripOperationalIncidentId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ReportedByName).HasMaxLength(150);
        entity.Property(e => e.SystemGroupName).HasMaxLength(150);
        entity.Property(e => e.FailureTaskName).HasMaxLength(150);
        entity.Property(e => e.OperatorComments).HasMaxLength(500);
        entity.Property(e => e.HrComments).HasMaxLength(500);
        entity.Property(e => e.OperationsCauseTypeName).HasMaxLength(150);
        entity.Property(e => e.AssetType).HasMaxLength(80);
        entity.Property(e => e.MonitorNote).HasMaxLength(150);
        entity.Property(e => e.ClosingComments).HasMaxLength(1000);
        entity.Property(e => e.ClosedByUser).HasMaxLength(100);
        entity.HasIndex(e => e.TripOperationalIncidentId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TripLogBitacoraId });
    }
}

internal sealed class TripIncidentDocumentAttachmentConfiguration : IEntityTypeConfiguration<TripIncidentDocumentAttachment>
{
    public void Configure(EntityTypeBuilder<TripIncidentDocumentAttachment> entity)
    {
        entity.ToTable("TripIncidentDocumentAttachments", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.TripOperationalIncident)
            .WithMany()
            .HasForeignKey(e => e.TripOperationalIncidentId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(120);
        entity.Property(e => e.ContentSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TripOperationalIncidentId });
    }
}

internal sealed class IncidentAgreementCatalogConfiguration : IEntityTypeConfiguration<IncidentAgreementCatalog>
{
    public void Configure(EntityTypeBuilder<IncidentAgreementCatalog> entity)
    {
        entity.ToTable("IncidentAgreementCatalogs", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class ClientIncidentReportRecordConfiguration : IEntityTypeConfiguration<ClientIncidentReportRecord>
{
    public void Configure(EntityTypeBuilder<ClientIncidentReportRecord> entity)
    {
        entity.ToTable("ClientIncidentReportRecords", "TripIncidents");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ReporterName).HasMaxLength(150);
        entity.Property(e => e.EmployeeName).HasMaxLength(150);
        entity.Property(e => e.ClientName).HasMaxLength(150);
        entity.Property(e => e.UnitCode).HasMaxLength(50);
        entity.Property(e => e.OperatorComment).HasMaxLength(500);
        entity.Property(e => e.IncidentComment).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ClientId, e.IncidentDateUtc });
    }
}

internal sealed class GenericReportDefinitionConfiguration : IEntityTypeConfiguration<GenericReportDefinition>
{
    public void Configure(EntityTypeBuilder<GenericReportDefinition> entity)
    {
        entity.ToTable("GenericReportDefinitions", "Executive");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ReportTitle).HasMaxLength(200);
        entity.Property(e => e.ProcedureName).HasMaxLength(200);
        entity.Property(e => e.ParametersList).HasMaxLength(2000);
        entity.Property(e => e.SumEndFields).HasMaxLength(1000);
        entity.Property(e => e.SumStartFields).HasMaxLength(1000);
        entity.Property(e => e.CountEndFields).HasMaxLength(1000);
        entity.Property(e => e.ChartProcedureName).HasMaxLength(200);
        entity.Property(e => e.HideColumns).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class FleetEquipmentPlacementLegacyExtensionConfiguration : IEntityTypeConfiguration<FleetEquipmentPlacementLegacyExtension>
{
    public void Configure(EntityTypeBuilder<FleetEquipmentPlacementLegacyExtension> entity)
    {
        entity.ToTable("FleetEquipmentPlacementLegacyExtensions", "TrafficAndTripTracking");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.FleetEquipmentPlacement)
            .WithOne()
            .HasForeignKey<FleetEquipmentPlacementLegacyExtension>(e => e.FleetEquipmentPlacementId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.FleetEquipmentPlacementId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId });
    }
}
