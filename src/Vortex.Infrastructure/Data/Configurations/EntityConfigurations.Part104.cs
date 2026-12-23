using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class OccupationalDisabilityLegacyExtensionConfiguration : IEntityTypeConfiguration<OccupationalDisabilityLegacyExtension>
{
    public void Configure(EntityTypeBuilder<OccupationalDisabilityLegacyExtension> entity)
    {
        entity.ToTable("OccupationalDisabilityLegacyExtensions", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentCategory).HasMaxLength(32).IsRequired();
        entity.Property(e => e.CauseCode).HasMaxLength(64).IsRequired();
        entity.Property(e => e.CauseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DisabilityTypeSubCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ImssInsuranceBranch).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500).IsRequired();
        entity.Property(e => e.LegacyStatus).HasMaxLength(32).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OccupationalDisabilityRecordId })
            .IsUnique()
            .HasDatabaseName("IX_OccDisabilityExt_Company_Parent");
        entity.HasOne(e => e.OccupationalDisabilityRecord)
            .WithOne()
            .HasForeignKey<OccupationalDisabilityLegacyExtension>(e => e.OccupationalDisabilityRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class WorkerDisabilityLegacyExtensionConfiguration : IEntityTypeConfiguration<WorkerDisabilityLegacyExtension>
{
    public void Configure(EntityTypeBuilder<WorkerDisabilityLegacyExtension> entity)
    {
        entity.ToTable("WorkerDisabilityLegacyExtensions", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CauseCode).HasMaxLength(64).IsRequired();
        entity.Property(e => e.CauseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RamoSeguroSat).HasMaxLength(80).IsRequired();
        entity.Property(e => e.TipoIncapacidadSat).HasMaxLength(40).IsRequired();
        entity.Property(e => e.MotivoCode).HasMaxLength(64).IsRequired();
        entity.Property(e => e.TipoIncapacidadStage).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(32).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerMedicalDisabilityId })
            .IsUnique()
            .HasDatabaseName("IX_WorkerDisabilityExt_Company_Parent");
        entity.HasOne(e => e.WorkerMedicalDisability)
            .WithOne()
            .HasForeignKey<WorkerDisabilityLegacyExtension>(e => e.WorkerMedicalDisabilityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class OperationsIncidentCatalogItemConfiguration : IEntityTypeConfiguration<OperationsIncidentCatalogItem>
{
    public void Configure(EntityTypeBuilder<OperationsIncidentCatalogItem> entity)
    {
        entity.ToTable("OperationsIncidentCatalogItems", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired().HasDefaultValue(string.Empty);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(400).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name })
            .HasDatabaseName("IX_OperationsIncidentCatalog_Company_Name");
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_OperationsIncidentCatalog_Company_Code");
    }
}

internal sealed class WorkshopNoticeOfFaultLegacyExtensionConfiguration : IEntityTypeConfiguration<WorkshopNoticeOfFaultLegacyExtension>
{
    public void Configure(EntityTypeBuilder<WorkshopNoticeOfFaultLegacyExtension> entity)
    {
        entity.ToTable("WorkshopNoticeOfFaultLegacyExtensions", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssetType).HasMaxLength(64).IsRequired();
        entity.Property(e => e.ReportedByWorkerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OperationsIncidentName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginBase).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DispatchBase).HasMaxLength(120).IsRequired();
        entity.Property(e => e.TripLogFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DollyEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Trailer1EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Trailer2EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ClaimNumber).HasMaxLength(120).IsRequired();
        entity.Property(e => e.InsurerReportNumber).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ClaimType1).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ClaimType2).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SiniestroType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.InsurerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConclusionTractor).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ConclusionTrailer1).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ConclusionTrailer2).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ConclusionDolly).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DetailedObservation).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.MaintenanceCost).HasPrecision(18, 2);
        entity.Property(e => e.GratuityCost).HasPrecision(18, 2);
        entity.Property(e => e.InsuranceCost).HasPrecision(18, 2);
        entity.Property(e => e.TowingCost).HasPrecision(18, 2);
        entity.Property(e => e.InfractionCost).HasPrecision(18, 2);
        entity.Property(e => e.CompanyTotalCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WorkshopNoticeOfFaultId })
            .IsUnique()
            .HasDatabaseName("IX_WorkshopFaultExt_Company_Parent");
        entity.HasOne(e => e.WorkshopNoticeOfFault)
            .WithOne()
            .HasForeignKey<WorkshopNoticeOfFaultLegacyExtension>(e => e.WorkshopNoticeOfFaultId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class DriverAbsenceTypeCatalogItemConfiguration : IEntityTypeConfiguration<DriverAbsenceTypeCatalogItem>
{
    public void Configure(EntityTypeBuilder<DriverAbsenceTypeCatalogItem> entity)
    {
        entity.ToTable("DriverAbsenceTypeCatalogItems", "DriverAvailability");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DisabilityKind).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DiscountMode).HasMaxLength(32).IsRequired();
        entity.Property(e => e.FixedAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_DriverAbsenceTypeCatalog_Company_Code");
    }
}
