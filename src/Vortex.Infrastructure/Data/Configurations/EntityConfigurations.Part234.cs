using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ConsolidatedOrderInvoiceDraftLegacyRecordConfiguration : IEntityTypeConfiguration<ConsolidatedOrderInvoiceDraftLegacyRecord>
{
    public void Configure(EntityTypeBuilder<ConsolidatedOrderInvoiceDraftLegacyRecord> e)
    {
        e.ToTable("ConsolidatedOrderInvoiceDraftLegacyRecords", "Billing");
        e.HasKey(x => x.Id).HasName("PK_ConsolidatedOrderInvoiceDraftLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.ClientId, x.Status }).HasDatabaseName("IX_ConsolidatedOrderInvoiceDraftLegacyRecords_Company_Client_Status");
        e.Property(x => x.ClientName).HasMaxLength(180);
        e.Property(x => x.ShippingOrderIdsCsv).HasMaxLength(500);
        e.Property(x => x.BookingRef).HasMaxLength(120);
        e.Property(x => x.Series).HasMaxLength(30);
        e.Property(x => x.Status).HasMaxLength(30);
        e.Property(x => x.GeneratedInvoiceFolio).HasMaxLength(60);
        e.Property(x => x.SubtotalAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.IvaAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.RetIvaAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.RetIsrAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.DiscountAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.LocalTransferredTaxAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.LocalRetainedTaxAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.TotalAmount).HasColumnType("decimal(18,4)");
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class ConsolidatedOrderInvoiceConceptLegacyRecordConfiguration : IEntityTypeConfiguration<ConsolidatedOrderInvoiceConceptLegacyRecord>
{
    public void Configure(EntityTypeBuilder<ConsolidatedOrderInvoiceConceptLegacyRecord> e)
    {
        e.ToTable("ConsolidatedOrderInvoiceConceptLegacyRecords", "Billing");
        e.HasKey(x => x.Id).HasName("PK_ConsolidatedOrderInvoiceConceptLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.DraftId, x.LineType }).HasDatabaseName("IX_ConsolidatedOrderInvoiceConceptLegacyRecords_Company_Draft_Type");
        e.Property(x => x.LineType).HasMaxLength(30);
        e.Property(x => x.ProductServiceKey).HasMaxLength(40);
        e.Property(x => x.UnitMeasureCode).HasMaxLength(20);
        e.Property(x => x.Description).HasMaxLength(300);
        e.Property(x => x.TaxObjectCode).HasMaxLength(10);
        e.Property(x => x.LocalTaxName).HasMaxLength(120);
        e.Property(x => x.Quantity).HasColumnType("decimal(18,4)");
        e.Property(x => x.UnitPrice).HasColumnType("decimal(18,4)");
        e.Property(x => x.IvaRatePct).HasColumnType("decimal(18,4)");
        e.Property(x => x.RetIvaRatePct).HasColumnType("decimal(18,4)");
        e.Property(x => x.RetIsrRatePct).HasColumnType("decimal(18,4)");
        e.Property(x => x.DiscountAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.BaseAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.IvaAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.RetIvaAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.RetIsrAmount).HasColumnType("decimal(18,4)");
        e.Property(x => x.LineTotalAmount).HasColumnType("decimal(18,4)");
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class PendingBillingB1OrderLegacyRecordConfiguration : IEntityTypeConfiguration<PendingBillingB1OrderLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PendingBillingB1OrderLegacyRecord> e)
    {
        e.ToTable("PendingBillingB1OrderLegacyRecords", "Billing");
        e.HasKey(x => x.Id).HasName("PK_PendingBillingB1OrderLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.Status, x.OrderDateUtc }).HasDatabaseName("IX_PendingBillingB1OrderLegacyRecords_Company_Status_Date");
        e.Property(x => x.OrderFolio).HasMaxLength(60);
        e.Property(x => x.ClientName).HasMaxLength(180);
        e.Property(x => x.ClientType).HasMaxLength(30);
        e.Property(x => x.OrderKind).HasMaxLength(30);
        e.Property(x => x.Status).HasMaxLength(30);
        e.Property(x => x.UsaInvoiceFolio).HasMaxLength(60);
        e.Property(x => x.PodFileName).HasMaxLength(200);
        e.Property(x => x.TotalAmount).HasColumnType("decimal(18,4)");
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class UserBankAccountPermissionLegacyRecordConfiguration : IEntityTypeConfiguration<UserBankAccountPermissionLegacyRecord>
{
    public void Configure(EntityTypeBuilder<UserBankAccountPermissionLegacyRecord> e)
    {
        e.ToTable("UserBankAccountPermissionLegacyRecords", "Treasury");
        e.HasKey(x => x.Id).HasName("PK_UserBankAccountPermissionLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.UserLogin, x.CorporateBankAccountId }).HasDatabaseName("IX_UserBankAccountPermissionLegacyRecords_Company_User_Account");
        e.Property(x => x.UserLogin).HasMaxLength(100);
        e.Property(x => x.AccountNumber).HasMaxLength(60);
        e.Property(x => x.BankName).HasMaxLength(120);
        e.Property(x => x.CurrencyCode).HasMaxLength(10);
        e.Property(x => x.GrantedByUser).HasMaxLength(100);
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class SecurityGroupDirectoryLegacyRecordConfiguration : IEntityTypeConfiguration<SecurityGroupDirectoryLegacyRecord>
{
    public void Configure(EntityTypeBuilder<SecurityGroupDirectoryLegacyRecord> e)
    {
        e.ToTable("SecurityGroupDirectoryLegacyRecords", "Security");
        e.HasKey(x => x.Id).HasName("PK_SecurityGroupDirectoryLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.GroupCode }).HasDatabaseName("IX_SecurityGroupDirectoryLegacyRecords_Company_Code");
        e.Property(x => x.GroupCode).HasMaxLength(50);
        e.Property(x => x.GroupName).HasMaxLength(140);
        e.Property(x => x.Description).HasMaxLength(250);
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class UserGroupMembershipPermissionLegacyRecordConfiguration : IEntityTypeConfiguration<UserGroupMembershipPermissionLegacyRecord>
{
    public void Configure(EntityTypeBuilder<UserGroupMembershipPermissionLegacyRecord> e)
    {
        e.ToTable("UserGroupMembershipPermissionLegacyRecords", "Security");
        e.HasKey(x => x.Id).HasName("PK_UserGroupMembershipPermissionLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.UserLogin, x.SecurityGroupId }).HasDatabaseName("IX_UserGroupMembershipPermissionLegacyRecords_Company_User_Group");
        e.Property(x => x.UserLogin).HasMaxLength(100);
        e.Property(x => x.GroupCode).HasMaxLength(50);
        e.Property(x => x.GroupName).HasMaxLength(140);
        e.Property(x => x.GrantedByUser).HasMaxLength(100);
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class DeletedUnitVinLegacyRecordConfiguration : IEntityTypeConfiguration<DeletedUnitVinLegacyRecord>
{
    public void Configure(EntityTypeBuilder<DeletedUnitVinLegacyRecord> e)
    {
        e.ToTable("DeletedUnitVinLegacyRecords", "Fleet");
        e.HasKey(x => x.Id).HasName("PK_DeletedUnitVinLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.Vin }).HasDatabaseName("IX_DeletedUnitVinLegacyRecords_Company_Vin");
        e.Property(x => x.Vin).HasMaxLength(40);
        e.Property(x => x.EconomicNumber).HasMaxLength(40);
        e.Property(x => x.ModelName).HasMaxLength(100);
        e.Property(x => x.BrandName).HasMaxLength(80);
        e.Property(x => x.DeletionReason).HasMaxLength(200);
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}
