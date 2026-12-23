using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class GeoPointGeofenceLegacyRecordConfiguration : IEntityTypeConfiguration<GeoPointGeofenceLegacyRecord>
{
    public void Configure(EntityTypeBuilder<GeoPointGeofenceLegacyRecord> entity)
    {
        entity.ToTable("GeoPointGeofences", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GeofenceCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.GeoType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ClientId });
        entity.HasIndex(e => new { e.CompanyId, e.RouteId });
        entity.HasMany(e => e.Vertices)
            .WithOne(v => v.GeoPointGeofence)
            .HasForeignKey(v => v.GeoPointGeofenceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class GeoPointGeofenceVertexItemConfiguration : IEntityTypeConfiguration<GeoPointGeofenceVertexItem>
{
    public void Configure(EntityTypeBuilder<GeoPointGeofenceVertexItem> entity)
    {
        entity.ToTable("GeoPointGeofenceVertices", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.GeoPointGeofenceId, e.VertexOrder });
    }
}

internal sealed class AttachmentTypeGroupCatalogItemConfiguration : IEntityTypeConfiguration<AttachmentTypeGroupCatalogItem>
{
    public void Configure(EntityTypeBuilder<AttachmentTypeGroupCatalogItem> entity)
    {
        entity.ToTable("AttachmentTypeGroupCatalogItems", "Governance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SortOrder });
    }
}

internal sealed class EmployeeMedicalHistoryRecordConfiguration : IEntityTypeConfiguration<EmployeeMedicalHistoryRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeMedicalHistoryRecord> entity)
    {
        entity.ToTable("EmployeeMedicalHistories", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ElaborationTime).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Sex).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Religion).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasMany(e => e.Details)
            .WithOne(d => d.MedicalHistory)
            .HasForeignKey(d => d.MedicalHistoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class EmployeeMedicalHistoryDetailItemConfiguration : IEntityTypeConfiguration<EmployeeMedicalHistoryDetailItem>
{
    public void Configure(EntityTypeBuilder<EmployeeMedicalHistoryDetailItem> entity)
    {
        entity.ToTable("EmployeeMedicalHistoryDetails", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TypeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SubTypeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(1000).IsRequired();
        entity.HasIndex(e => new { e.MedicalHistoryId, e.MedicalTypeId, e.MedicalSubTypeId });
    }
}
