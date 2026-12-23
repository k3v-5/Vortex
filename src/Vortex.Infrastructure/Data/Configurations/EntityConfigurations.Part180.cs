using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TollBoothReplenishmentAuthorizationRecordConfiguration : IEntityTypeConfiguration<TollBoothReplenishmentAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<TollBoothReplenishmentAuthorizationRecord> entity)
    {
        entity.ToTable("TollBoothReplenishmentAuthorizationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TollBoothReplenishmentAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.RouteName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.TagNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.IsDeleted })
            .HasDatabaseName("IX_TollBoothReplenishmentAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.LogbookId)
            .HasDatabaseName("IX_TollBoothReplenishmentAuthorizationRecords_LogbookId");
    }
}

internal sealed class VendorAccountsPayableAuthorizationRecordConfiguration : IEntityTypeConfiguration<VendorAccountsPayableAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<VendorAccountsPayableAuthorizationRecord> entity)
    {
        entity.ToTable("VendorAccountsPayableAuthorizationRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_VendorAccountsPayableAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InvoiceNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Origin).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.RegisteredBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.RegistrationDate, e.IsDeleted })
            .HasDatabaseName("IX_VendorAccountsPayableAuthorizationRecords_Company_Status_Date");
        entity.HasIndex(e => e.VendorId)
            .HasDatabaseName("IX_VendorAccountsPayableAuthorizationRecords_VendorId");
    }
}

internal sealed class VendorTaxInvoiceApprovalRecordConfiguration : IEntityTypeConfiguration<VendorTaxInvoiceApprovalRecord>
{
    public void Configure(EntityTypeBuilder<VendorTaxInvoiceApprovalRecord> entity)
    {
        entity.ToTable("VendorTaxInvoiceApprovalRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_VendorTaxInvoiceApprovalRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.VendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VendorEmail).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InvoiceNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 4);
        entity.Property(e => e.VatAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.InstructionLettersSummary).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.ApprovalComments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.DocumentDate, e.IsDeleted })
            .HasDatabaseName("IX_VendorTaxInvoiceApprovalRecords_Company_Status_Date");
        entity.HasIndex(e => e.RequestId)
            .HasDatabaseName("IX_VendorTaxInvoiceApprovalRecords_RequestId");
        entity.HasIndex(e => e.VendorId)
            .HasDatabaseName("IX_VendorTaxInvoiceApprovalRecords_VendorId");
    }
}

internal sealed class GenericTokenAuthorizationRecordConfiguration : IEntityTypeConfiguration<GenericTokenAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<GenericTokenAuthorizationRecord> entity)
    {
        entity.ToTable("GenericTokenAuthorizationRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_GenericTokenAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AuthorizationToken).HasMaxLength(128).IsRequired();
        entity.Property(e => e.TargetModule).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TargetEntityId).HasMaxLength(60).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UsedBy).HasMaxLength(100);
        entity.Property(e => e.ResultMessage).HasMaxLength(500).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => e.AuthorizationToken).IsUnique()
            .HasDatabaseName("UQ_GenericTokenAuthorizationRecords_Token");
        entity.HasIndex(e => new { e.CompanyId, e.IsUsed, e.ExpiresAtUtc, e.IsDeleted })
            .HasDatabaseName("IX_GenericTokenAuthorizationRecords_Company_Used_Expires");
    }
}

internal sealed class DispatchOrderAuthorizationRecordConfiguration : IEntityTypeConfiguration<DispatchOrderAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<DispatchOrderAuthorizationRecord> entity)
    {
        entity.ToTable("DispatchOrderAuthorizationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_DispatchOrderAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.LoadNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SalesAgreement).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OriginCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.GoodsDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.WeightKg).HasPrecision(18, 4);
        entity.Property(e => e.VolumeM3).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ValidatedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_DispatchOrderAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.OrderId)
            .HasDatabaseName("IX_DispatchOrderAuthorizationRecords_OrderId");
    }
}

internal sealed class PersonnelRequisitionAuthorizationRecordConfiguration : IEntityTypeConfiguration<PersonnelRequisitionAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<PersonnelRequisitionAuthorizationRecord> entity)
    {
        entity.ToTable("PersonnelRequisitionAuthorizationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PersonnelRequisitionAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.RequisitionNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.JobPositionTitle).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MonthlySalaryBudget).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.HumanResourcesApprovedBy).HasMaxLength(100);
        entity.Property(e => e.ExecutiveApprovedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.RequestDate, e.IsDeleted })
            .HasDatabaseName("IX_PersonnelRequisitionAuthorizationRecords_Company_Status_Date");
        entity.HasIndex(e => e.DepartmentId)
            .HasDatabaseName("IX_PersonnelRequisitionAuthorizationRecords_DepartmentId");
    }
}
