using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ProfitSharingAuthorizationRecordConfiguration : IEntityTypeConfiguration<ProfitSharingAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<ProfitSharingAuthorizationRecord> entity)
    {
        entity.ToTable("ProfitSharingAuthorizationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_ProfitSharingAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TaxableProfitAmount).HasPrecision(18, 4);
        entity.Property(e => e.ExemptProfitAmount).HasPrecision(18, 4);
        entity.Property(e => e.WithholdingTaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.NetProfitSharingAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalWorkedDays).HasPrecision(18, 4);
        entity.Property(e => e.AccruedSalary).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizationType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CancelledBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.PeriodId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_ProfitSharingAuthorizationRecords_Company_Period_Status");
    }
}

internal sealed class OperatorPerDiemTravelExpenseAuthorizationRecordConfiguration : IEntityTypeConfiguration<OperatorPerDiemTravelExpenseAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<OperatorPerDiemTravelExpenseAuthorizationRecord> entity)
    {
        entity.ToTable("OperatorPerDiemTravelExpenseAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_OperatorPerDiemTravelExpenseAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExpenseConcept).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CancelledBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizationNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_OperatorPerDiemTravelExpenseAuthorizationRecords_Company_Folio_Status");
    }
}

internal sealed class DieselFuelVoucherAuthorizationRecordConfiguration : IEntityTypeConfiguration<DieselFuelVoucherAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<DieselFuelVoucherAuthorizationRecord> entity)
    {
        entity.ToTable("DieselFuelVoucherAuthorizationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_DieselFuelVoucherAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ProviderName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RelatedTripLogFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RequestingOperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.HologramCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FuelType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RequestedLiters).HasPrecision(18, 4);
        entity.Property(e => e.VoucherAmount).HasPrecision(18, 4);
        entity.Property(e => e.Comments).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizationEmail).HasMaxLength(150);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.VoucherId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_DieselFuelVoucherAuthorizationRecords_Company_Voucher_Status");
    }
}

internal sealed class GeneralLedgerAuxiliaryInquiryRecordConfiguration : IEntityTypeConfiguration<GeneralLedgerAuxiliaryInquiryRecord>
{
    public void Configure(EntityTypeBuilder<GeneralLedgerAuxiliaryInquiryRecord> entity)
    {
        entity.ToTable("GeneralLedgerAuxiliaryInquiryRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_GeneralLedgerAuxiliaryInquiryRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VoucherNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VoucherType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PolicyOrigin).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Reference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(300).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InitialBalance).HasPrecision(18, 4);
        entity.Property(e => e.DebitAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.Property(e => e.RunningBalance).HasPrecision(18, 4);
        entity.Property(e => e.ReportToken).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PolicyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber, e.VoucherDate, e.IsDeleted })
            .HasDatabaseName("IX_GeneralLedgerAuxiliaryInquiryRecords_Company_Account_Date");
    }
}

internal sealed class SystemModuleHelpDocumentationRecordConfiguration : IEntityTypeConfiguration<SystemModuleHelpDocumentationRecord>
{
    public void Configure(EntityTypeBuilder<SystemModuleHelpDocumentationRecord> entity)
    {
        entity.ToTable("SystemModuleHelpDocumentationRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_SystemModuleHelpDocumentationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PageReference).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SectionTitle).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TextContent).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileToken).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AssistantId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.PageReference, e.IsActive, e.IsDeleted })
            .HasDatabaseName("IX_SystemModuleHelpDocumentationRecords_Company_Page_Active");
    }
}

internal sealed class FreightOrderInvoiceAttachmentRecordConfiguration : IEntityTypeConfiguration<FreightOrderInvoiceAttachmentRecord>
{
    public void Configure(EntityTypeBuilder<FreightOrderInvoiceAttachmentRecord> entity)
    {
        entity.ToTable("FreightOrderInvoiceAttachmentRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_FreightOrderInvoiceAttachmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WaybillFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContainerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BookingNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FreightCostAmount).HasPrecision(18, 4);
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OrderStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AttachmentStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AttachedBy).HasMaxLength(100);
        entity.Property(e => e.DetachedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId, e.TransportOrderId, e.IsDeleted })
            .HasDatabaseName("IX_FreightOrderInvoiceAttachmentRecords_Company_Invoice_Order");
    }
}
