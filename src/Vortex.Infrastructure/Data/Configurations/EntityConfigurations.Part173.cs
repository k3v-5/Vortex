using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkshopActionPlanKanbanRecordConfiguration : IEntityTypeConfiguration<WorkshopActionPlanKanbanRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopActionPlanKanbanRecord> entity)
    {
        entity.ToTable("WorkshopActionPlanKanbanRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_WorkshopActionPlanKanbanRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SubStatus).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.StatusReg })
            .HasDatabaseName("IX_WorkshopActionPlanKanban_Comp_Status");
    }
}

internal sealed class AccountingFixedAssetTemplateRecordConfiguration : IEntityTypeConfiguration<AccountingFixedAssetTemplateRecord>
{
    public void Configure(EntityTypeBuilder<AccountingFixedAssetTemplateRecord> entity)
    {
        entity.ToTable("AccountingFixedAssetTemplateRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_AccountingFixedAssetTemplateRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssetType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AccountingTemplate).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AnnualDepreciationRate).HasPrecision(18, 4);
        entity.Property(e => e.OriginalAcquisitionCost).HasPrecision(18, 4);
        entity.Property(e => e.ResidualValue).HasPrecision(18, 4);
        entity.Property(e => e.AccumulatedDepreciation).HasPrecision(18, 4);
        entity.Property(e => e.CurrentBookValue).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_AccountingFixedAssetTpl_Comp_Code");
    }
}

internal sealed class IdleUnitWithoutActiveTripRecordConfiguration : IEntityTypeConfiguration<IdleUnitWithoutActiveTripRecord>
{
    public void Configure(EntityTypeBuilder<IdleUnitWithoutActiveTripRecord> entity)
    {
        entity.ToTable("IdleUnitWithoutActiveTripRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_IdleUnitWithoutActiveTripRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperatorFullName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.UnitStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.YardName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(500).IsRequired();
        entity.Property(e => e.RecordStatus).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.HideOperator })
            .HasDatabaseName("IX_IdleUnitNoTrip_Comp_Unit_Hide");
    }
}

internal sealed class ExternalImportInvoiceConceptDetailRecordConfiguration : IEntityTypeConfiguration<ExternalImportInvoiceConceptDetailRecord>
{
    public void Configure(EntityTypeBuilder<ExternalImportInvoiceConceptDetailRecord> entity)
    {
        entity.ToTable("ExternalImportInvoiceConceptDetailRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_ExternalImportInvoiceConceptDetailRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.InvoiceUuid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SupplierOrClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 4);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmissionDateUtc, e.ConceptId })
            .HasDatabaseName("IX_ExtImportConcept_Comp_Date_Concept");
    }
}

internal sealed class MassiveWorkerSalaryStagingRecordConfiguration : IEntityTypeConfiguration<MassiveWorkerSalaryStagingRecord>
{
    public void Configure(EntityTypeBuilder<MassiveWorkerSalaryStagingRecord> entity)
    {
        entity.ToTable("MassiveWorkerSalaryStagingRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_MassiveWorkerSalaryStagingRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PayrollNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.DailySalarySd).HasPrecision(18, 4);
        entity.Property(e => e.IntegratedDailySalarySdi).HasPrecision(18, 4);
        entity.Property(e => e.ContributionBaseSalarySbc).HasPrecision(18, 4);
        entity.Property(e => e.UploadToken).HasMaxLength(600).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(260).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(500).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UploadToken, e.IsApplied })
            .HasDatabaseName("IX_MassiveSalaryStaging_Comp_Token_App");
    }
}

internal sealed class PayrollAccumulatedReportRecordConfiguration : IEntityTypeConfiguration<PayrollAccumulatedReportRecord>
{
    public void Configure(EntityTypeBuilder<PayrollAccumulatedReportRecord> entity)
    {
        entity.ToTable("PayrollAccumulatedReportRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollAccumulatedReportRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.PeriodTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.TotalPayrollAmount).HasPrecision(18, 4);
        entity.Property(e => e.ExemptPayrollAmount).HasPrecision(18, 4);
        entity.Property(e => e.IsrWithheldAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PeriodTypeId, e.IsFiscal })
            .HasDatabaseName("IX_PayrollAccumReport_Comp_Type_Fiscal");
    }
}
