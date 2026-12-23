using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SecuritySealInspectionConfiguration : IEntityTypeConfiguration<SecuritySealInspection>
{
    public void Configure(EntityTypeBuilder<SecuritySealInspection> entity)
    {
        entity.ToTable("SecuritySealInspections", "YardControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SealNumber1).HasMaxLength(100).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();
        entity.HasOne(e => e.GateAccessLog)
        .WithMany(g => g.SealInspections)
        .HasForeignKey(e => e.GateAccessLogId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });
        entity.HasIndex(e => new { e.CompanyId, e.SealNumber1 });
    }
}

internal sealed class YardManeuverAssignmentConfiguration : IEntityTypeConfiguration<YardManeuverAssignment>
{
    public void Configure(EntityTypeBuilder<YardManeuverAssignment> entity)
    {
        entity.ToTable("YardManeuverAssignments", "YardControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignedCrewTeamName).HasMaxLength(100);
        entity.Property(e => e.ManeuverOperatorName).HasMaxLength(150);
        entity.Property(e => e.CostAmount).HasPrecision(18, 2);
        entity.HasOne(e => e.YardDockFacility)
        .WithMany()
        .HasForeignKey(e => e.YardDockFacilityId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.YardDockBay)
        .WithMany()
        .HasForeignKey(e => e.YardDockBayId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class DockDemurrageRecordConfiguration : IEntityTypeConfiguration<DockDemurrageRecord>
{
    public void Configure(EntityTypeBuilder<DockDemurrageRecord> entity)
    {
        entity.ToTable("DockDemurrageRecords", "YardControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerChargeAmount).HasPrecision(18, 2);
        entity.HasOne(e => e.YardDockBay)
        .WithMany()
        .HasForeignKey(e => e.YardDockBayId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.DemurrageStatus });
        entity.HasIndex(e => new { e.CompanyId, e.ArrivalAtDockUtc });
    }
}

internal sealed class EquipmentToolInspectionConfiguration : IEntityTypeConfiguration<EquipmentToolInspection>
{
    public void Configure(EntityTypeBuilder<EquipmentToolInspection> entity)
    {
        entity.ToTable("EquipmentToolInspections", "YardControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });
        entity.HasIndex(e => new { e.CompanyId, e.InspectionDateUtc });
    }
}
internal sealed class TripDocumentPackageConfiguration : IEntityTypeConfiguration<TripDocumentPackage>
{
    public void Configure(EntityTypeBuilder<TripDocumentPackage> entity)
    {
        entity.ToTable("TripDocumentPackages", "DocumentControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50);
        entity.Property(e => e.ClientName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Origin).HasMaxLength(150);
        entity.Property(e => e.Destination).HasMaxLength(150);
        entity.Property(e => e.DriverName).HasMaxLength(150);
        entity.Property(e => e.TractorNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.BillingFolio).HasMaxLength(50);
        entity.Property(e => e.ReleasedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class DeliveryProofDocumentConfiguration : IEntityTypeConfiguration<DeliveryProofDocument>
{
    public void Configure(EntityTypeBuilder<DeliveryProofDocument> entity)
    {
        entity.ToTable("DeliveryProofDocuments", "DocumentControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentType).HasConversion<string>().HasMaxLength(50);
        entity.Property(e => e.CustomDocumentTypeName).HasMaxLength(100);
        entity.Property(e => e.FileName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20);
        entity.Property(e => e.StorageUri).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Sha256Checksum).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
        entity.Property(e => e.DiscrepancyNotes).HasMaxLength(500);
        entity.Property(e => e.ValidatedBy).HasMaxLength(100);
        entity.HasOne(e => e.TripDocumentPackage)
        .WithMany(p => p.ProofDocuments)
        .HasForeignKey(e => e.TripDocumentPackageId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.TripDocumentPackageId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class ClientDocumentRequirementConfiguration : IEntityTypeConfiguration<ClientDocumentRequirement>
{
    public void Configure(EntityTypeBuilder<ClientDocumentRequirement> entity)
    {
        entity.ToTable("ClientDocumentRequirements", "DocumentControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClientName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AgreementFolio).HasMaxLength(50);
        entity.Property(e => e.DocumentType).HasConversion<string>().HasMaxLength(50);
        entity.Property(e => e.RequirementName).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ClientId, e.IsActive });
    }
}

internal sealed class DocumentAttachmentGroupConfiguration : IEntityTypeConfiguration<DocumentAttachmentGroup>
{
    public void Configure(EntityTypeBuilder<DocumentAttachmentGroup> entity)
    {
        entity.ToTable("DocumentAttachmentGroups", "DocumentControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GroupCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GroupName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.AppliesTo).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.GroupCode });
    }
}

internal sealed class DocumentAuditRecordConfiguration : IEntityTypeConfiguration<DocumentAuditRecord>
{
    public void Configure(EntityTypeBuilder<DocumentAuditRecord> entity)
    {
        entity.ToTable("DocumentAuditRecords", "DocumentControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Action).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.PreviousStatus).HasMaxLength(50);
        entity.Property(e => e.NewStatus).HasMaxLength(50);
        entity.HasOne(e => e.TripDocumentPackage)
        .WithMany(p => p.AuditRecords)
        .HasForeignKey(e => e.TripDocumentPackageId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.TripDocumentPackageId });
    }
}
internal sealed class DistributionCenterConfiguration : IEntityTypeConfiguration<DistributionCenter>
{
    public void Configure(EntityTypeBuilder<DistributionCenter> entity)
    {
        entity.ToTable("DistributionCenters", "Distribution");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CommercialName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LegalName).HasMaxLength(150);
        entity.Property(e => e.TaxId).HasMaxLength(13);
        entity.Property(e => e.ForeignTaxId).HasMaxLength(50);
        entity.Property(e => e.FiscalResidence).HasMaxLength(10);
        entity.Property(e => e.FacilityType).HasConversion<string>().HasMaxLength(50);
        entity.Property(e => e.BrandManufacturer).HasMaxLength(50);
        entity.Property(e => e.Zone).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
        entity.HasIndex(e => new { e.CompanyId, e.FacilityType });
        entity.HasIndex(e => new { e.CompanyId, e.IsActive });
    }
}

internal sealed class DistributionFacilityAddressConfiguration : IEntityTypeConfiguration<DistributionFacilityAddress>
{
    public void Configure(EntityTypeBuilder<DistributionFacilityAddress> entity)
    {
        entity.ToTable("DistributionFacilityAddresses", "Distribution");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StreetAndNumber).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExteriorNumber).HasMaxLength(50);
        entity.Property(e => e.InteriorNumber).HasMaxLength(50);
        entity.Property(e => e.Neighborhood).HasMaxLength(150);
        entity.Property(e => e.ZipCode).HasMaxLength(10);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Country).HasMaxLength(100);
        entity.Property(e => e.Municipality).HasMaxLength(100);
        entity.Property(e => e.Latitude).HasColumnType("decimal(18,6)");
        entity.Property(e => e.Longitude).HasColumnType("decimal(18,6)");
        entity.Property(e => e.GeofenceRadiusMeters).HasColumnType("decimal(10,2)");
        entity.HasIndex(e => new { e.CompanyId, e.DistributionCenterId });
    }
}

internal sealed class DistributionOperatingScheduleConfiguration : IEntityTypeConfiguration<DistributionOperatingSchedule>
{
    public void Configure(EntityTypeBuilder<DistributionOperatingSchedule> entity)
    {
        entity.ToTable("DistributionOperatingSchedules", "Distribution");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceptionHours).HasMaxLength(100);
        entity.Property(e => e.ContactPerson).HasMaxLength(150);
        entity.Property(e => e.PhoneNumber).HasMaxLength(50);
        entity.Property(e => e.ManagerEmail).HasMaxLength(150);
        entity.Property(e => e.SecondaryEmail).HasMaxLength(150);
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.DistributionCenterId });
    }
}

internal sealed class DistributionClientAssignmentConfiguration : IEntityTypeConfiguration<DistributionClientAssignment>
{
    public void Configure(EntityTypeBuilder<DistributionClientAssignment> entity)
    {
        entity.ToTable("DistributionClientAssignments", "Distribution");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClientCode).HasMaxLength(50);
        entity.Property(e => e.ClientName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AgreementCode).HasMaxLength(50);
        entity.Property(e => e.GroupingCode).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.DistributionCenterId, e.ClientId });
    }
}

internal sealed class DistributionSlaAgreementConfiguration : IEntityTypeConfiguration<DistributionSlaAgreement>
{
    public void Configure(EntityTypeBuilder<DistributionSlaAgreement> entity)
    {
        entity.ToTable("DistributionSlaAgreements", "Distribution");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ServiceLevelName).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DistributionCenterId, e.AgreementFolio });
    }
}

internal sealed class DistributionPortalUserConfiguration : IEntityTypeConfiguration<DistributionPortalUser>
{
    public void Configure(EntityTypeBuilder<DistributionPortalUser> entity)
    {
        entity.ToTable("DistributionPortalUsers", "Distribution");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FullName).HasMaxLength(150);
        entity.Property(e => e.Role).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.DistributionCenterId, e.Username });
    }
}
