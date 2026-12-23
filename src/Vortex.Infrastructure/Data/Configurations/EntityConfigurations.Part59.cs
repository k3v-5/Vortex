using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BeneficiaryBranchConfiguration : IEntityTypeConfiguration<BeneficiaryBranch>
{
    public void Configure(EntityTypeBuilder<BeneficiaryBranch> entity)
    {
        entity.ToTable("BeneficiaryBranches", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BranchCode).HasMaxLength(30);
        entity.Property(e => e.BranchName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ContactPhone).HasMaxLength(30);
        entity.Property(e => e.ContactEmail).HasMaxLength(150);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.AddressLine).HasMaxLength(250);
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.Branches)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BeneficiaryDisbursementAccountConfiguration : IEntityTypeConfiguration<BeneficiaryDisbursementAccount>
{
    public void Configure(EntityTypeBuilder<BeneficiaryDisbursementAccount> entity)
    {
        entity.ToTable("BeneficiaryDisbursementAccounts", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BankCodeSat).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ClabeNumber).HasMaxLength(18).IsRequired();
        entity.Property(e => e.AccountNumber).HasMaxLength(30);
        entity.Property(e => e.CardNumber).HasMaxLength(30);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.AccountHolderName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.VerificationStatus).HasMaxLength(30);
        entity.Property(e => e.RejectionReason).HasMaxLength(250);
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.BankAccounts)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.Branch)
        .WithMany(br => br.BankAccounts)
        .HasForeignKey(e => e.BranchId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class BeneficiaryContactConfiguration : IEntityTypeConfiguration<BeneficiaryContact>
{
    public void Configure(EntityTypeBuilder<BeneficiaryContact> entity)
    {
        entity.ToTable("BeneficiaryContacts", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.JobTitle).HasMaxLength(100);
        entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Phone).HasMaxLength(30);
        entity.Property(e => e.MobilePhone).HasMaxLength(30);
        entity.Property(e => e.Department).HasMaxLength(50);
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.Contacts)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BeneficiaryDocumentAttachmentConfiguration : IEntityTypeConfiguration<BeneficiaryDocumentAttachment>
{
    public void Configure(EntityTypeBuilder<BeneficiaryDocumentAttachment> entity)
    {
        entity.ToTable("BeneficiaryDocumentAttachments", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(50);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FilePath).HasMaxLength(300);
        entity.Property(e => e.FileHashSha256).HasMaxLength(100);
        entity.Property(e => e.VerificationStatus).HasMaxLength(30);
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.Documents)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BeneficiaryDistributorRelationConfiguration : IEntityTypeConfiguration<BeneficiaryDistributorRelation>
{
    public void Configure(EntityTypeBuilder<BeneficiaryDistributorRelation> entity)
    {
        entity.ToTable("BeneficiaryDistributorRelations", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DistributorCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CommercialZone).HasMaxLength(50);
        entity.Property(e => e.CommissionRatePercent).HasPrecision(6, 2);
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.Distributors)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BeneficiaryExpenseConceptMappingConfiguration : IEntityTypeConfiguration<BeneficiaryExpenseConceptMapping>
{
    public void Configure(EntityTypeBuilder<BeneficiaryExpenseConceptMapping> entity)
    {
        entity.ToTable("BeneficiaryExpenseConceptMappings", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseConceptCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SatWithholdingRatePercent).HasPrecision(6, 4);
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.ExpenseConcepts)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BeneficiaryUserAccountPermissionConfiguration : IEntityTypeConfiguration<BeneficiaryUserAccountPermission>
{
    public void Configure(EntityTypeBuilder<BeneficiaryUserAccountPermission> entity)
    {
        entity.ToTable("BeneficiaryUserAccountPermissions", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserName).HasMaxLength(100).IsRequired();
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.UserPermissions)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BeneficiaryRouteRateConfiguration : IEntityTypeConfiguration<BeneficiaryRouteRate>
{
    public void Configure(EntityTypeBuilder<BeneficiaryRouteRate> entity)
    {
        entity.ToTable("BeneficiaryRouteRates", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginLocalityName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationLocalityName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.RateAmount).HasPrecision(18, 4);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.HasOne(e => e.Beneficiary)
        .WithMany(b => b.RouteRates)
        .HasForeignKey(e => e.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorPayableInvoiceConfiguration : IEntityTypeConfiguration<VendorPayableInvoice>
{
    public void Configure(EntityTypeBuilder<VendorPayableInvoice> entity)
    {
        entity.ToTable("VendorPayableInvoices", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UuidFiscal).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxIva).HasPrecision(18, 2);
        entity.Property(e => e.TaxRetIva).HasPrecision(18, 2);
        entity.Property(e => e.TaxRetIsr).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);
        entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("REGISTERED");
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(150);
        entity.Property(e => e.XmlStoragePath).HasMaxLength(500);
        entity.Property(e => e.PdfStoragePath).HasMaxLength(500);
        entity.Property(e => e.PaymentMethodSat).HasMaxLength(10);
        entity.Property(e => e.PaymentFormSat).HasMaxLength(10);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.ApprovalNotes).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorRfc, e.InvoiceFolio });
        entity.HasIndex(e => new { e.CompanyId, e.UuidFiscal });
    }
}

internal sealed class VendorPayableTripAssociationConfiguration : IEntityTypeConfiguration<VendorPayableTripAssociation>
{
    public void Configure(EntityTypeBuilder<VendorPayableTripAssociation> entity)
    {
        entity.ToTable("VendorPayableTripAssociations", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50);
        entity.Property(e => e.AllocatedAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.AssociationType).HasMaxLength(50).HasDefaultValue("FREIGHT");
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("LINKED");
        entity.Property(e => e.ValidatedBy).HasMaxLength(100);
        entity.Property(e => e.ValidationNotes).HasMaxLength(500);
        entity.HasOne(e => e.Invoice)
        .WithMany(i => i.TripAssociations)
        .HasForeignKey(e => e.VendorPayableInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorPayablePurchaseOrderMatchConfiguration : IEntityTypeConfiguration<VendorPayablePurchaseOrderMatch>
{
    public void Configure(EntityTypeBuilder<VendorPayablePurchaseOrderMatch> entity)
    {
        entity.ToTable("VendorPayablePurchaseOrderMatches", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WarehouseReceptionFolio).HasMaxLength(50);
        entity.Property(e => e.MatchedAmount).HasPrecision(18, 2);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 2);
        entity.Property(e => e.TolerancePercentage).HasPrecision(5, 2);
        entity.Property(e => e.MatchStatus).HasMaxLength(30).HasDefaultValue("EXACT_MATCH");
        entity.Property(e => e.DiscrepancyReason).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.HasOne(e => e.Invoice)
        .WithMany(i => i.PurchaseOrderMatches)
        .HasForeignKey(e => e.VendorPayableInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorPayablePaymentApplicationConfiguration : IEntityTypeConfiguration<VendorPayablePaymentApplication>
{
    public void Configure(EntityTypeBuilder<VendorPayablePaymentApplication> entity)
    {
        entity.ToTable("VendorPayablePaymentApplications", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PaymentReference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AppliedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.AppliedAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.PaymentType).HasMaxLength(50).HasDefaultValue("TRANSFER");
        entity.Property(e => e.TreasuryTransactionFolio).HasMaxLength(50);
        entity.Property(e => e.PaymentComplementUuid).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("APPLIED");
        entity.Property(e => e.AppliedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasOne(e => e.Invoice)
        .WithMany(i => i.PaymentApplications)
        .HasForeignKey(e => e.VendorPayableInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorPayableCustomerNettingConfiguration : IEntityTypeConfiguration<VendorPayableCustomerNetting>
{
    public void Configure(EntityTypeBuilder<VendorPayableCustomerNetting> entity)
    {
        entity.ToTable("VendorPayableCustomerNettings", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.NettingFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NettingAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.AccountingPolicyNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("APPROVED");
        entity.Property(e => e.RequestedBy).HasMaxLength(100);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.CancellationReason).HasMaxLength(500);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasOne(e => e.Invoice)
        .WithMany(i => i.CustomerNettings)
        .HasForeignKey(e => e.VendorPayableInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorPayableExpenseConceptConfiguration : IEntityTypeConfiguration<VendorPayableExpenseConcept>
{
    public void Configure(EntityTypeBuilder<VendorPayableExpenseConcept> entity)
    {
        entity.ToTable("VendorPayableExpenseConcepts", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);
    }
}

internal sealed class VendorPayableSplitRecordConfiguration : IEntityTypeConfiguration<VendorPayableSplitRecord>
{
    public void Configure(EntityTypeBuilder<VendorPayableSplitRecord> entity)
    {
        entity.ToTable("VendorPayableSplitRecords", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SplitAmount).HasPrecision(18, 2);
        entity.Property(e => e.CostCenterCode).HasMaxLength(50);
        entity.Property(e => e.BusinessUnitCode).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("PENDING");
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasOne(e => e.Invoice)
        .WithMany(i => i.SplitRecords)
        .HasForeignKey(e => e.VendorPayableInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ContactClassificationCatalogConfiguration : IEntityTypeConfiguration<ContactClassificationCatalog>
{
    public void Configure(EntityTypeBuilder<ContactClassificationCatalog> entity)
    {
        entity.ToTable("ContactClassificationCatalogs", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Description });
    }
}
