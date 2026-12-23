using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DocumentFolioSeriesConfiguration : IEntityTypeConfiguration<DocumentFolioSeries>
{
    public void Configure(EntityTypeBuilder<DocumentFolioSeries> entity)
    {
        entity.ToTable("DocumentFolioSeries", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SeriesType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SeriesCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(60);
        entity.Property(e => e.RelatedSeriesCsv).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SeriesType, e.SeriesCode }).IsUnique();
    }
}

internal sealed class DocumentFolioSeriesLogoConfiguration : IEntityTypeConfiguration<DocumentFolioSeriesLogo>
{
    public void Configure(EntityTypeBuilder<DocumentFolioSeriesLogo> entity)
    {
        entity.ToTable("DocumentFolioSeriesLogos", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.HasOne<DocumentFolioSeries>().WithMany().HasForeignKey(e => e.DocumentFolioSeriesId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FileName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DocumentFolioSeriesId });
    }
}

internal sealed class ExternalMaintenanceServiceCatalogConfiguration : IEntityTypeConfiguration<ExternalMaintenanceServiceCatalog>
{
    public void Configure(EntityTypeBuilder<ExternalMaintenanceServiceCatalog> entity)
    {
        entity.ToTable("ExternalMaintenanceServiceCatalogs", "Workshop");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.Description });
    }
}

internal sealed class TripRouteSiniestroStatusLogConfiguration : IEntityTypeConfiguration<TripRouteSiniestroStatusLog>
{
    public void Configure(EntityTypeBuilder<TripRouteSiniestroStatusLog> entity)
    {
        entity.ToTable("TripRouteSiniestroStatusLogs", "Security");
        entity.HasKey(e => e.Id);
        entity.HasOne<AccidentClaimRecord>().WithMany().HasForeignKey(e => e.AccidentClaimRecordId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TargetAssignmentStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TotalKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDiesel).HasColumnType("decimal(18,2)");
        entity.Property(e => e.GeneralObservations).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId, e.EventTimestampUtc });
    }
}

internal sealed class TripRouteSiniestroResourceStatusConfiguration : IEntityTypeConfiguration<TripRouteSiniestroResourceStatus>
{
    public void Configure(EntityTypeBuilder<TripRouteSiniestroResourceStatus> entity)
    {
        entity.ToTable("TripRouteSiniestroResourceStatuses", "Security");
        entity.HasKey(e => e.Id);
        entity.HasOne<TripRouteSiniestroStatusLog>().WithMany().HasForeignKey(e => e.TripRouteSiniestroStatusLogId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ResourceRole).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ResourceStatus).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TripRouteSiniestroStatusLogId, e.ResourceRole });
    }
}

internal sealed class CargoInsuranceClaimLegacySubmissionConfiguration : IEntityTypeConfiguration<CargoInsuranceClaimLegacySubmission>
{
    public void Configure(EntityTypeBuilder<CargoInsuranceClaimLegacySubmission> entity)
    {
        entity.ToTable("CargoInsuranceClaimLegacySubmissions", "Insurance");
        entity.HasKey(e => e.Id);
        entity.HasOne<CargoDamageClaimRecord>().WithMany().HasForeignKey(e => e.CargoDamageClaimRecordId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<VehicleCargoInsurancePolicy>().WithMany().HasForeignKey(e => e.VehicleCargoInsurancePolicyId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<AccidentSiniestroRecord>().WithMany().HasForeignKey(e => e.AccidentSiniestroRecordId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ClaimFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ClaimNumber).HasMaxLength(60);
        entity.Property(e => e.DamageOrigin).HasMaxLength(80);
        entity.Property(e => e.PolicyAppliedCode).HasMaxLength(80);
        entity.Property(e => e.ClaimStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ResolutionNotes).HasMaxLength(500);
        entity.HasIndex(e => e.CargoDamageClaimRecordId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ClaimFolio });
    }
}

internal sealed class WarehouseSupplyRequestLegacyRecordConfiguration : IEntityTypeConfiguration<WarehouseSupplyRequestLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseSupplyRequestLegacyRecord> entity)
    {
        entity.ToTable("WarehouseSupplyRequestLegacies", "Inventory");
        entity.HasKey(e => e.Id);
        entity.HasOne<WarehouseRequisition>().WithMany().HasForeignKey(e => e.WarehouseRequisitionId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DestinationType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(120);
        entity.Property(e => e.Currency).HasMaxLength(16).IsRequired();
        entity.Property(e => e.RequestStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.RequestStatus, e.RequiredDateUtc });
    }
}

internal sealed class WarehouseSupplyRequestDetailLegacyRecordConfiguration : IEntityTypeConfiguration<WarehouseSupplyRequestDetailLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseSupplyRequestDetailLegacyRecord> entity)
    {
        entity.ToTable("WarehouseSupplyRequestDetailLegacies", "Inventory");
        entity.HasKey(e => e.Id);
        entity.HasOne<WarehouseSupplyRequestLegacyRecord>().WithMany().HasForeignKey(e => e.SupplyRequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<WarehousePartItem>().WithMany().HasForeignKey(e => e.PartItemId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<WarehouseLocation>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Quantity).HasColumnType("decimal(18,4)");
        entity.Property(e => e.DispatchedQuantity).HasColumnType("decimal(18,4)");
        entity.Property(e => e.PersonalDescription).HasMaxLength(200);
        entity.Property(e => e.Comments).HasMaxLength(200);
        entity.Property(e => e.Observations).HasMaxLength(200);
        entity.Property(e => e.CancellationComments).HasMaxLength(200);
        entity.Property(e => e.AuthorizationComments).HasMaxLength(200);
        entity.Property(e => e.DetailStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RecoveryStatus).HasMaxLength(50);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SupplyRequestId, e.DetailStatus });
    }
}

internal sealed class EmployeeSeparationRequestLegacyRecordConfiguration : IEntityTypeConfiguration<EmployeeSeparationRequestLegacyRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeSeparationRequestLegacyRecord> entity)
    {
        entity.ToTable("EmployeeSeparationRequestLegacies", "Payroll");
        entity.HasKey(e => e.Id);
        entity.HasOne<EmployeeTerminationRequest>().WithMany().HasForeignKey(e => e.EmployeeTerminationRequestId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.RequesterEmployeeName).HasMaxLength(160);
        entity.Property(e => e.TargetEmployeeName).HasMaxLength(160);
        entity.Property(e => e.Observations).HasMaxLength(500).IsRequired();
        entity.Property(e => e.RequestStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(250);
        entity.HasIndex(e => new { e.CompanyId, e.TargetEmployeeId, e.RequestStatus });
    }
}
