using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WarehouseOutboundItemConfiguration : IEntityTypeConfiguration<WarehouseOutboundItem>
{
    public void Configure(EntityTypeBuilder<WarehouseOutboundItem> entity)
    {
        entity.ToTable("WarehouseOutboundItems", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();

        entity.Property(e => e.QuantityDispatched).HasPrecision(18, 4);
        entity.Property(e => e.UnitCostValuation).HasPrecision(18, 4);
        entity.Property(e => e.TotalCostValuation).HasPrecision(18, 2);
        entity.Property(e => e.PreviousStock).HasPrecision(18, 4);
        entity.Property(e => e.PostStock).HasPrecision(18, 4);

        entity.HasIndex(e => e.WarehouseOutboundDispatchId);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PhysicalInventoryAuditConfiguration : IEntityTypeConfiguration<PhysicalInventoryAudit>
{
    public void Configure(EntityTypeBuilder<PhysicalInventoryAudit> entity)
    {
        entity.ToTable("PhysicalInventoryAudits", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuditFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuditorEmployeeName).HasMaxLength(150);

        entity.Property(e => e.TotalNetCostAdjustment).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AuditFolio }).IsUnique();
    }
}

internal sealed class PhysicalInventoryAuditItemConfiguration : IEntityTypeConfiguration<PhysicalInventoryAuditItem>
{
    public void Configure(EntityTypeBuilder<PhysicalInventoryAuditItem> entity)
    {
        entity.ToTable("PhysicalInventoryAuditItems", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AdjustmentStatus).HasMaxLength(50);

        entity.Property(e => e.TheoreticalStock).HasPrecision(18, 4);
        entity.Property(e => e.CountedPhysicalStock).HasPrecision(18, 4);
        entity.Property(e => e.DifferenceQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.VarianceCostAmount).HasPrecision(18, 2);

        entity.HasIndex(e => e.PhysicalInventoryAuditId);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class InventoryKardexMovementConfiguration : IEntityTypeConfiguration<InventoryKardexMovement>
{
    public void Configure(EntityTypeBuilder<InventoryKardexMovement> entity)
    {
        entity.ToTable("InventoryKardexMovements", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ReferenceDocument).HasMaxLength(250);
        entity.Property(e => e.CreatedByUser).HasMaxLength(150);

        entity.Property(e => e.QuantityChange).HasPrecision(18, 4);
        entity.Property(e => e.BalanceQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.TotalTransactionValue).HasPrecision(18, 2);
        entity.Property(e => e.BalanceTotalValue).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.WarehouseStoreId, e.ProductCode });
    }
}

internal sealed class VendorContraReceiptConfiguration : IEntityTypeConfiguration<VendorContraReceipt>
{
    public void Configure(EntityTypeBuilder<VendorContraReceipt> entity)
    {
        entity.ToTable("VendorContraReceipts", "VendorContraReceipt");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContraReceiptFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.VendorBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(3);
        entity.Property(e => e.PaymentMethodPreferred).HasMaxLength(10);
        entity.Property(e => e.PaymentTermsNotes).HasMaxLength(250);
        entity.Property(e => e.ReceptionNotes).HasMaxLength(500);
        entity.Property(e => e.ReceivedByEmployeeName).HasMaxLength(150);
        entity.Property(e => e.ApprovedBySupervisorName).HasMaxLength(150);

        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatTransferred16Amount).HasPrecision(18, 2);
        entity.Property(e => e.VatTransferred8BorderAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetainedAmount).HasPrecision(18, 2);
        entity.Property(e => e.IsrRetainedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalPaidAmount).HasPrecision(18, 2);
        entity.Property(e => e.BalanceRemainingAmount).HasPrecision(18, 2);

        entity.HasMany(e => e.Invoices)
        .WithOne(i => i.VendorContraReceipt)
        .HasForeignKey(i => i.VendorContraReceiptId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.ContraReceiptFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.VendorRfc });
            entity.Property(e => e.DraftToken).HasMaxLength(80);
            entity.HasIndex(e => new { e.CompanyId, e.DraftToken });
    }
}

internal sealed class VendorContraReceiptInvoiceItemConfiguration : IEntityTypeConfiguration<VendorContraReceiptInvoiceItem>
{
    public void Configure(EntityTypeBuilder<VendorContraReceiptInvoiceItem> entity)
    {
        entity.ToTable("VendorContraReceiptInvoiceItems", "VendorContraReceipt");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatUuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50);
        entity.Property(e => e.AccountingExpenseAccountCode).HasMaxLength(50);
        entity.Property(e => e.ExpenseConceptDescription).HasMaxLength(250);

        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetainedAmount).HasPrecision(18, 2);
        entity.Property(e => e.IsrRetainedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
        entity.Property(e => e.PendingBalance).HasPrecision(18, 2);

        entity.HasIndex(e => e.VendorContraReceiptId);
        entity.HasIndex(e => e.SatUuid);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VendorTaxInvoiceValidationConfiguration : IEntityTypeConfiguration<VendorTaxInvoiceValidation>
{
    public void Configure(EntityTypeBuilder<VendorTaxInvoiceValidation> entity)
    {
        entity.ToTable("VendorTaxInvoiceValidations", "VendorContraReceipt");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatUuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(20);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.IssuerBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ReceiverRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CfdiType).HasMaxLength(5);
        entity.Property(e => e.Currency).HasMaxLength(3);
        entity.Property(e => e.PaymentMethod).HasMaxLength(10);
        entity.Property(e => e.PaymentForm).HasMaxLength(10);
        entity.Property(e => e.SatStatus).HasMaxLength(50);
        entity.Property(e => e.EfosStatusDescription).HasMaxLength(250);

        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatTransferred16).HasPrecision(18, 2);
        entity.Property(e => e.VatTransferred8).HasPrecision(18, 2);
        entity.Property(e => e.VatRetained).HasPrecision(18, 2);
        entity.Property(e => e.IsrRetained).HasPrecision(18, 2);
        entity.Property(e => e.Total).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SatUuid }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.IssuerRfc });
    }
}

internal sealed class DiotTaxTransactionRecordConfiguration : IEntityTypeConfiguration<DiotTaxTransactionRecord>
{
    public void Configure(EntityTypeBuilder<DiotTaxTransactionRecord> entity)
    {
        entity.ToTable("DiotTaxTransactionRecords", "VendorContraReceipt");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorType).HasMaxLength(5).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.VendorBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ForeignTaxIdNumber).HasMaxLength(50);
        entity.Property(e => e.CountryCode).HasMaxLength(5);
        entity.Property(e => e.InvoiceSeriesAndFolio).HasMaxLength(50);
        entity.Property(e => e.SatUuid).HasMaxLength(36);
        entity.Property(e => e.ElectronicPaymentFolioOrSpei).HasMaxLength(100);
        entity.Property(e => e.ExpenseAccountCode).HasMaxLength(50);
        entity.Property(e => e.ConceptNotes).HasMaxLength(300);

        entity.Property(e => e.BaseAmount16Vat).HasPrecision(18, 2);
        entity.Property(e => e.PaidVat16Amount).HasPrecision(18, 2);
        entity.Property(e => e.BaseAmount8VatBorder).HasPrecision(18, 2);
        entity.Property(e => e.PaidVat8BorderAmount).HasPrecision(18, 2);
        entity.Property(e => e.BaseAmount0Vat).HasPrecision(18, 2);
        entity.Property(e => e.ExemptAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalDisbursedPaymentAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalMonth });
    }
}

internal sealed class DisbursementPaymentBeneficiaryConfiguration : IEntityTypeConfiguration<DisbursementPaymentBeneficiary>
{
    public void Configure(EntityTypeBuilder<DisbursementPaymentBeneficiary> entity)
    {
        entity.ToTable("DisbursementPaymentBeneficiaries", "VendorContraReceipt");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BeneficiaryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.BusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ContactName).HasMaxLength(150);
        entity.Property(e => e.Email).HasMaxLength(150);
        entity.Property(e => e.Telephone).HasMaxLength(50);
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BankClabe).HasMaxLength(18).IsRequired();
        entity.Property(e => e.BankAccountNumber).HasMaxLength(30);
        entity.Property(e => e.Currency).HasMaxLength(3);
        entity.Property(e => e.DefaultAccountingAccountCode).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(300);

        entity.Property(e => e.CreditLimitAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Rfc });
    }
}

internal sealed class FirstMilePickupOrderConfiguration : IEntityTypeConfiguration<FirstMilePickupOrder>
{
    public void Configure(EntityTypeBuilder<FirstMilePickupOrder> entity)
    {
        entity.ToTable("FirstMilePickupOrders", "FirstMilePickup");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PickupFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CustomerBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.OriginLocationCode).HasMaxLength(50);
        entity.Property(e => e.OriginAddress).HasMaxLength(300).IsRequired();
        entity.Property(e => e.ContactPerson).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ContactPhone).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignedDriverName).HasMaxLength(150);
        entity.Property(e => e.AssignedTractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(3);
        entity.Property(e => e.DigitalProofOfDeliveryPodToken).HasMaxLength(100);
        entity.Property(e => e.ReceiverSignatureName).HasMaxLength(150);
        entity.Property(e => e.GeneralNotes).HasMaxLength(500);

        entity.Property(e => e.TotalGrossWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.TotalVolumetricWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.ServiceAgreedAmount).HasPrecision(18, 2);

        entity.HasMany(e => e.Packages)
        .WithOne(p => p.FirstMilePickupOrder)
        .HasForeignKey(p => p.FirstMilePickupOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Incidents)
        .WithOne(i => i.FirstMilePickupOrder)
        .HasForeignKey(i => i.FirstMilePickupOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.PickupFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class PickupWaybillPackageItemConfiguration : IEntityTypeConfiguration<PickupWaybillPackageItem>
{
    public void Configure(EntityTypeBuilder<PickupWaybillPackageItem> entity)
    {
        entity.ToTable("PickupWaybillPackageItems", "FirstMilePickup");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WaybillTrackingCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.PackagingTypeCode).HasMaxLength(10);
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20);
        entity.Property(e => e.UnHazardousCode).HasMaxLength(10);
        entity.Property(e => e.BarcodeToken).HasMaxLength(100);

        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.LengthCm).HasPrecision(18, 2);
        entity.Property(e => e.WidthCm).HasPrecision(18, 2);
        entity.Property(e => e.HeightCm).HasPrecision(18, 2);
        entity.Property(e => e.VolumetricWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.BillableWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.DeclaredCommercialValue).HasPrecision(18, 2);

        entity.HasIndex(e => e.WaybillTrackingCode);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
