using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EmployeeTypeCatalogRecordConfiguration : IEntityTypeConfiguration<EmployeeTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeTypeCatalogRecord> entity)
    {
        entity.ToTable("EmployeeTypeCatalogs", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Description).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Description })
            .HasDatabaseName("IX_EmployeeTypeCatalogs_Company_Description");
    }
}

internal sealed class PdfTemplateCatalogRecordConfiguration : IEntityTypeConfiguration<PdfTemplateCatalogRecord>
{
    public void Configure(EntityTypeBuilder<PdfTemplateCatalogRecord> entity)
    {
        entity.ToTable("PdfTemplateCatalogs", "Master");
        entity.HasKey(e => e.Id).HasName("PK_PdfTemplateCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TemplateType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OriginModule).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.OriginModule, e.Code })
            .HasDatabaseName("IX_PdfTemplateCatalogs_OriginModule_Code");
    }
}

internal sealed class PdfTemplateAssignmentLinkConfiguration : IEntityTypeConfiguration<PdfTemplateAssignmentLink>
{
    public void Configure(EntityTypeBuilder<PdfTemplateAssignmentLink> entity)
    {
        entity.ToTable("PdfTemplateAssignmentLinks", "Master");
        entity.HasKey(e => e.Id).HasName("PK_PdfTemplateAssignmentLinks");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<PdfTemplateCatalogRecord>().WithMany().HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TemplateType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TemplateCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OriginModule).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginTableName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OriginTableName, e.OriginRecordId })
            .HasDatabaseName("IX_PdfTemplateAssignmentLinks_Company_OriginRecord");
    }
}

internal sealed class ExternalWorkerRecordConfiguration : IEntityTypeConfiguration<ExternalWorkerRecord>
{
    public void Configure(EntityTypeBuilder<ExternalWorkerRecord> entity)
    {
        entity.ToTable("ExternalWorkers", "Workforce");
        entity.HasKey(e => e.Id).HasName("PK_ExternalWorkers");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ExternalCompanyName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AccessKeyHash).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FullName, e.ExternalCompanyName })
            .HasDatabaseName("IX_ExternalWorkers_Company_Name_CompanyName");
    }
}

internal sealed class WorkerTravelExpensePolicyRecordConfiguration : IEntityTypeConfiguration<WorkerTravelExpensePolicyRecord>
{
    public void Configure(EntityTypeBuilder<WorkerTravelExpensePolicyRecord> entity)
    {
        entity.ToTable("WorkerExpensePolicies", "DriverTravelExpenses");
        entity.HasKey(e => e.Id).HasName("PK_WorkerExpensePolicies");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<EmployeeMaster>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PolicySummary).HasMaxLength(500);
        entity.Property(e => e.AllowedCompanionScope).HasMaxLength(60).IsRequired();
        entity.Property(e => e.MaxDailyFoodAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxDailyLodgingAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxDailyTollAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxDailyFuelAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxDailyOtherAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId })
            .HasDatabaseName("IX_WorkerExpensePolicies_Company_EmployeeId");
    }
}

internal sealed class EmployeeLegacyProfileRecordConfiguration : IEntityTypeConfiguration<EmployeeLegacyProfileRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeLegacyProfileRecord> entity)
    {
        entity.ToTable("EmployeeLegacyProfiles", "Workforce");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeLegacyProfiles");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<EmployeeMaster>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.WeeklyGuaranteedWage).HasPrecision(18, 2);
        entity.Property(e => e.NfWeeklySalary).HasPrecision(18, 2);
        entity.Property(e => e.LoadedPrimaryMileRate).HasPrecision(18, 4);
        entity.Property(e => e.EmptyPrimaryMileRate).HasPrecision(18, 4);
        entity.Property(e => e.LoadedTeamMileRate).HasPrecision(18, 4);
        entity.Property(e => e.EmptyTeamMileRate).HasPrecision(18, 4);
        entity.Property(e => e.SavingsBoxPercentage).HasPrecision(8, 4);
        entity.Property(e => e.UnionFee).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId }).IsUnique()
            .HasDatabaseName("IX_EmployeeLegacyProfiles_Company_EmployeeId");
    }
}

internal sealed class EmployeePhoneContactRecordConfiguration : IEntityTypeConfiguration<EmployeePhoneContactRecord>
{
    public void Configure(EntityTypeBuilder<EmployeePhoneContactRecord> entity)
    {
        entity.ToTable("EmployeePhoneContacts", "Workforce");
        entity.HasKey(e => e.Id).HasName("PK_EmployeePhoneContacts");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<EmployeeMaster>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.PhoneNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId })
            .HasDatabaseName("IX_EmployeePhoneContacts_Company_EmployeeId");
    }
}

internal sealed class EmployeeAccountingAccountLinkConfiguration : IEntityTypeConfiguration<EmployeeAccountingAccountLink>
{
    public void Configure(EntityTypeBuilder<EmployeeAccountingAccountLink> entity)
    {
        entity.ToTable("EmployeeAccountingAccountLinks", "Workforce");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeAccountingAccountLinks");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<EmployeeMaster>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.AccountCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AccountType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.AccountType })
            .HasDatabaseName("IX_EmployeeAccountingAccountLinks_Company_Employee_Type");
    }
}

internal sealed class EmployeeInfonavitScheduleRecordConfiguration : IEntityTypeConfiguration<EmployeeInfonavitScheduleRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeInfonavitScheduleRecord> entity)
    {
        entity.ToTable("EmployeeInfonavitSchedules", "Workforce");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeInfonavitSchedules");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<EmployeeMaster>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.RetentionType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RetentionValue).HasPrecision(18, 4);
        entity.Property(e => e.UmaUmiValue).HasPrecision(18, 4);
        entity.Property(e => e.ComputedPeriodAmount).HasPrecision(18, 2);
        entity.Property(e => e.GenerationMode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.StartDateUtc, e.EndDateUtc })
            .HasDatabaseName("IX_EmployeeInfonavitSchedules_Company_Employee_Dates");
    }
}

internal sealed class EmployeeDocumentAttachmentRecordConfiguration : IEntityTypeConfiguration<EmployeeDocumentAttachmentRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeDocumentAttachmentRecord> entity)
    {
        entity.ToTable("EmployeeDocumentAttachments", "Workforce");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeDocumentAttachments");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<EmployeeMaster>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.DocumentName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FileToken).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId })
            .HasDatabaseName("IX_EmployeeDocumentAttachments_Company_EmployeeId");
    }
}
