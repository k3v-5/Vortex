using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AirBrakeInspectionConfiguration : IEntityTypeConfiguration<AirBrakeInspection>
{
    public void Configure(EntityTypeBuilder<AirBrakeInspection> entity)
    {
        entity.ToTable("AirBrakeInspections", "TrailerMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Verdict).HasMaxLength(50).IsRequired();

        entity.HasOne(e => e.TrailerBrakeOrder)
        .WithMany(o => o.AirBrakeInspections)
        .HasForeignKey(e => e.TrailerBrakeOrderId)
        .OnDelete(DeleteBehavior.SetNull);

        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });
    }
}

internal sealed class PneumaticValveConfigConfiguration : IEntityTypeConfiguration<PneumaticValveConfig>
{
    public void Configure(EntityTypeBuilder<PneumaticValveConfig> entity)
    {
        entity.ToTable("PneumaticValveConfigs", "TrailerMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ValveCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ValveType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Manufacturer).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ValveCode });
    }
}

internal sealed class SuspensionCalibrationConfiguration : IEntityTypeConfiguration<SuspensionCalibration>
{
    public void Configure(EntityTypeBuilder<SuspensionCalibration> entity)
    {
        entity.ToTable("SuspensionCalibrations", "TrailerMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SuspensionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasOne(e => e.TrailerBrakeOrder)
        .WithMany(o => o.SuspensionCalibrations)
        .HasForeignKey(e => e.TrailerBrakeOrderId)
        .OnDelete(DeleteBehavior.SetNull);

        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });
    }
}

internal sealed class TrailerNom068CertificationConfiguration : IEntityTypeConfiguration<TrailerNom068Certification>
{
    public void Configure(EntityTypeBuilder<TrailerNom068Certification> entity)
    {
        entity.ToTable("TrailerNom068Certifications", "TrailerMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CertificateFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.StickerNumber).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });
    }
}

internal sealed class TrailerBrakeAuditLogConfiguration : IEntityTypeConfiguration<TrailerBrakeAuditLog>
{
    public void Configure(EntityTypeBuilder<TrailerBrakeAuditLog> entity)
    {
        entity.ToTable("TrailerBrakeAuditLogs", "TrailerMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IntegrityDigest).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber });
    }
}

internal sealed class IsoQualityDocumentConfiguration : IEntityTypeConfiguration<IsoQualityDocument>
{
    public void Configure(EntityTypeBuilder<IsoQualityDocument> entity)
    {
        entity.ToTable("IsoQualityDocuments", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(250).IsRequired();
        entity.Property(e => e.HierarchyLevel).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ResponsibleAuthor).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ResponsibleReviewer).HasMaxLength(100);
        entity.Property(e => e.ResponsibleApprover).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileHashSha256).HasMaxLength(128);

        entity.HasIndex(e => new { e.CompanyId, e.DocumentCode });
    }
}

internal sealed class IsoDocumentRetentionPolicyConfiguration : IEntityTypeConfiguration<IsoDocumentRetentionPolicy>
{
    public void Configure(EntityTypeBuilder<IsoDocumentRetentionPolicy> entity)
    {
        entity.ToTable("IsoDocumentRetentionPolicies", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PolicyCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PolicyName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FinalDispositionMethod).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.PolicyCode });
    }
}

internal sealed class IsoDocumentTypeCatalogConfiguration : IEntityTypeConfiguration<IsoDocumentTypeCatalog>
{
    public void Configure(EntityTypeBuilder<IsoDocumentTypeCatalog> entity)
    {
        entity.ToTable("IsoDocumentTypeCatalogs", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TypeCode });
    }
}

internal sealed class IsoDocumentHierarchyConfiguration : IEntityTypeConfiguration<IsoDocumentHierarchy>
{
    public void Configure(EntityTypeBuilder<IsoDocumentHierarchy> entity)
    {
        entity.ToTable("IsoDocumentHierarchies", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.HierarchyCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LevelName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.HierarchyCode });
    }
}

internal sealed class IsoUncontrolledCopyLogConfiguration : IEntityTypeConfiguration<IsoUncontrolledCopyLog>
{
    public void Configure(EntityTypeBuilder<IsoUncontrolledCopyLog> entity)
    {
        entity.ToTable("IsoUncontrolledCopyLogs", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.WatermarkText).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DocumentCode });
    }
}

internal sealed class PersonnelDocumentChecklistConfiguration : IEntityTypeConfiguration<PersonnelDocumentChecklist>
{
    public void Configure(EntityTypeBuilder<PersonnelDocumentChecklist> entity)
    {
        entity.ToTable("PersonnelDocumentChecklists", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ChecklistCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ChecklistName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TargetJobRole).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ChecklistCode });
    }
}

internal sealed class PersonnelChecklistSectionConfiguration : IEntityTypeConfiguration<PersonnelChecklistSection>
{
    public void Configure(EntityTypeBuilder<PersonnelChecklistSection> entity)
    {
        entity.ToTable("PersonnelChecklistSections", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SectionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SectionName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ChecklistId });
    }
}

internal sealed class PersonnelChecklistItemConfiguration : IEntityTypeConfiguration<PersonnelChecklistItem>
{
    public void Configure(EntityTypeBuilder<PersonnelChecklistItem> entity)
    {
        entity.ToTable("PersonnelChecklistItems", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequirementName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.SectionId });
    }
}

internal sealed class DigitalAttachmentRecordConfiguration : IEntityTypeConfiguration<DigitalAttachmentRecord>
{
    public void Configure(EntityTypeBuilder<DigitalAttachmentRecord> entity)
    {
        entity.ToTable("DigitalAttachmentRecords", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntityId).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50);
        entity.Property(e => e.DocumentCategory).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ValidationStatus).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId });
    }
}

internal sealed class TripDocumentRecordConfiguration : IEntityTypeConfiguration<TripDocumentRecord>
{
    public void Configure(EntityTypeBuilder<TripDocumentRecord> entity)
    {
        entity.ToTable("TripDocumentRecords", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TripId });
    }
}

internal sealed class IsoQualityAuditLogConfiguration : IEntityTypeConfiguration<IsoQualityAuditLog>
{
    public void Configure(EntityTypeBuilder<IsoQualityAuditLog> entity)
    {
        entity.ToTable("IsoQualityAuditLogs", "QualityDocuments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.EntityKey).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IntegrityHash).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.EntityKey });
    }
}

internal sealed class CustomerBankDepositRecordConfiguration : IEntityTypeConfiguration<CustomerBankDepositRecord>
{
    public void Configure(EntityTypeBuilder<CustomerBankDepositRecord> entity)
    {
        entity.ToTable("CustomerBankDepositRecords", "CustomerBilling");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClienteNombre).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RfcCliente).HasMaxLength(20);
        entity.Property(e => e.BancoNombre).HasMaxLength(100);
        entity.Property(e => e.CuentaBancaria).HasMaxLength(50);
        entity.Property(e => e.ClabeInterbancaria).HasMaxLength(30);
        entity.Property(e => e.ReferenciaSpei).HasMaxLength(50);
        entity.Property(e => e.ClaveRastreo).HasMaxLength(50);
        entity.Property(e => e.ImporteTotal).HasPrecision(18, 4);
        entity.Property(e => e.ImporteAplicado).HasPrecision(18, 4);
        entity.Property(e => e.SaldoDisponible).HasPrecision(18, 4);
        entity.Property(e => e.ComisionBancaria).HasPrecision(18, 4);
        entity.Property(e => e.CompensacionReserva).HasPrecision(18, 4);
        entity.Property(e => e.Factoraje).HasPrecision(18, 4);
        entity.Property(e => e.TipoCambio).HasPrecision(18, 6);
        entity.Property(e => e.Moneda).HasMaxLength(10);
        entity.Property(e => e.TipoDeposito).HasMaxLength(50);
        entity.Property(e => e.Estatus).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiarioId });
        entity.HasIndex(e => new { e.CompanyId, e.ClaveRastreo });
    }
}
