using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ExternalWorkshopOrderConfiguration : IEntityTypeConfiguration<ExternalWorkshopOrder>
{
    public void Configure(EntityTypeBuilder<ExternalWorkshopOrder> entity)
    {
        entity.ToTable("ExternalWorkshopOrders", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExternalOrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VendorSupplierName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VendorContactPhone).HasMaxLength(50);
        entity.Property(e => e.BreakdownLocation).HasMaxLength(200);
        entity.Property(e => e.FailureDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.QuotedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AuthorizedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.InvoicedAmountFinal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ReceivingTechnician).HasMaxLength(120);
        entity.Property(e => e.AuthorizedByUser).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SecondAuthorizedByUser).HasMaxLength(80);
        entity.Property(e => e.AuthorizationDigitalSealSha256).HasMaxLength(64).IsRequired();
        entity.Property(e => e.AssociatedCxPInvoiceUuid).HasMaxLength(40);
        entity.Property(e => e.InspectionChecklistResult).HasMaxLength(300);
        entity.Property(e => e.Notes).HasMaxLength(500);
    }
}

internal sealed class WorkshopMechanicTimeLogConfiguration : IEntityTypeConfiguration<WorkshopMechanicTimeLog>
{
    public void Configure(EntityTypeBuilder<WorkshopMechanicTimeLog> entity)
    {
        entity.ToTable("WorkshopMechanicTimeLogs", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TaskName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MechanicEmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MechanicName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AssistantMechanicName).HasMaxLength(150);
        entity.Property(e => e.EfficiencyPercentage).HasColumnType("decimal(8,2)");
        entity.Property(e => e.DiagnosticNotes).HasMaxLength(500);
    }
}

internal sealed class PurchaseRequisitionConfiguration : IEntityTypeConfiguration<PurchaseRequisition>
{
    public void Configure(EntityTypeBuilder<PurchaseRequisition> entity)
    {
        entity.ToTable("PurchaseRequisitions", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RequestedByEmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(80);
        entity.Property(e => e.TargetUnitNumber).HasMaxLength(30);
        entity.Property(e => e.CostCenterCode).HasMaxLength(50);
        entity.Property(e => e.Justification).HasMaxLength(500).IsRequired();
        entity.Property(e => e.AuthorizedByUser).HasMaxLength(80);
        entity.Property(e => e.EstimatedSubtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedTax).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedTotal).HasColumnType("decimal(18,2)");

        entity.HasMany(e => e.Items)
        .WithOne()
        .HasForeignKey(e => e.PurchaseRequisitionId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PurchaseRequisitionItemConfiguration : IEntityTypeConfiguration<PurchaseRequisitionItem>
{
    public void Configure(EntityTypeBuilder<PurchaseRequisitionItem> entity)
    {
        entity.ToTable("PurchaseRequisitionItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PartNumber).HasMaxLength(80);
        entity.Property(e => e.QuantityRequested).HasColumnType("decimal(18,4)");
        entity.Property(e => e.QuantityApproved).HasColumnType("decimal(18,4)");
        entity.Property(e => e.QuantityFilled).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20);
        entity.Property(e => e.EstimatedUnitPrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedTotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Notes).HasMaxLength(300);
    }
}

internal sealed class VendorQuotationConfiguration : IEntityTypeConfiguration<VendorQuotation>
{
    public void Configure(EntityTypeBuilder<VendorQuotation> entity)
    {
        entity.ToTable("VendorQuotations", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PaymentTerms).HasMaxLength(100);
        entity.Property(e => e.SelectionNotes).HasMaxLength(500);
        entity.Property(e => e.SelectedByUser).HasMaxLength(80);

        entity.HasMany(e => e.Items)
        .WithOne()
        .HasForeignKey(e => e.VendorQuotationId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorQuotationItemConfiguration : IEntityTypeConfiguration<VendorQuotationItem>
{
    public void Configure(EntityTypeBuilder<VendorQuotationItem> entity)
    {
        entity.ToTable("VendorQuotationItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Quantity).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DiscountPercent).HasColumnType("decimal(8,2)");
        entity.Property(e => e.TaxPercent).HasColumnType("decimal(8,2)");
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
    }
}

internal sealed class ProcurementOrderConfiguration : IEntityTypeConfiguration<ProcurementOrder>
{
    public void Configure(EntityTypeBuilder<ProcurementOrder> entity)
    {
        entity.ToTable("ProcurementOrders", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.VendorEmail).HasMaxLength(120);
        entity.Property(e => e.VendorPhone).HasMaxLength(30);
        entity.Property(e => e.TargetUnitNumber).HasMaxLength(30);
        entity.Property(e => e.CostCenterCode).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PaymentTerms).HasMaxLength(100);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.FirstApprovedByUser).HasMaxLength(80);
        entity.Property(e => e.SecondApprovedByUser).HasMaxLength(80);
        entity.Property(e => e.ApprovalDigestSha256).HasMaxLength(64);
        entity.Property(e => e.SupplierInvoiceFolio).HasMaxLength(40);
        entity.Property(e => e.SupplierInvoiceUuid).HasMaxLength(40);

        entity.HasMany(e => e.Items)
        .WithOne()
        .HasForeignKey(e => e.ProcurementOrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ProcurementOrderItemConfiguration : IEntityTypeConfiguration<ProcurementOrderItem>
{
    public void Configure(EntityTypeBuilder<ProcurementOrderItem> entity)
    {
        entity.ToTable("ProcurementOrderItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PartNumber).HasMaxLength(80);
        entity.Property(e => e.QuantityOrdered).HasColumnType("decimal(18,4)");
        entity.Property(e => e.QuantityReceived).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20);
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DiscountPercent).HasColumnType("decimal(8,2)");
        entity.Property(e => e.TaxPercent).HasColumnType("decimal(8,2)");
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Notes).HasMaxLength(300);
    }
}

internal sealed class TravelExpenseAdvanceConfiguration : IEntityTypeConfiguration<TravelExpenseAdvance>
{
    public void Configure(EntityTypeBuilder<TravelExpenseAdvance> entity)
    {
        entity.ToTable("TravelExpenseAdvances", "TravelExpense");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VehicleUnitCode).HasMaxLength(30);
        entity.Property(e => e.TrailerNumber).HasMaxLength(30);
        entity.Property(e => e.TripAssignmentFolio).HasMaxLength(40);
        entity.Property(e => e.OriginCity).HasMaxLength(80);
        entity.Property(e => e.DestinationCity).HasMaxLength(80);
        entity.Property(e => e.RequestedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AuthorizedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DisbursedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalVoucherExpenses).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDeductibleAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalNonDeductibleAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.BalanceDifference).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Purpose).HasMaxLength(300);
        entity.Property(e => e.FirstAuthorizer).HasMaxLength(80);
        entity.Property(e => e.SecondAuthorizer).HasMaxLength(80);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(64);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasMany(e => e.Disbursements)
        .WithOne(d => d.TravelExpenseAdvance)
        .HasForeignKey(d => d.TravelExpenseAdvanceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.ExpenseVouchers)
        .WithOne(v => v.TravelExpenseAdvance)
        .HasForeignKey(v => v.TravelExpenseAdvanceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TravelExpenseDisbursementConfiguration : IEntityTypeConfiguration<TravelExpenseDisbursement>
{
    public void Configure(EntityTypeBuilder<TravelExpenseDisbursement> entity)
    {
        entity.ToTable("TravelExpenseDisbursements", "TravelExpense");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DisbursementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BankKey).HasMaxLength(20);
        entity.Property(e => e.BankAccountNumber).HasMaxLength(40);
        entity.Property(e => e.DisbursedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TransactionReference).HasMaxLength(60);
        entity.Property(e => e.DisbursedBy).HasMaxLength(80);
        entity.Property(e => e.Notes).HasMaxLength(300);
    }
}

internal sealed class TravelExpenseExpenseVoucherConfiguration : IEntityTypeConfiguration<TravelExpenseExpenseVoucher>
{
    public void Configure(EntityTypeBuilder<TravelExpenseExpenseVoucher> entity)
    {
        entity.ToTable("TravelExpenseExpenseVouchers", "TravelExpense");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(50);
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.VendorName).HasMaxLength(150);
        entity.Property(e => e.SubtotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NonDeductibleReason).HasMaxLength(200);
        entity.Property(e => e.FiscalUuid).HasMaxLength(40);
        entity.Property(e => e.XmlVerificationStatus).HasMaxLength(30);
        entity.Property(e => e.OperationalVerifiedBy).HasMaxLength(80);
        entity.Property(e => e.AccountingVerifiedBy).HasMaxLength(80);
        entity.Property(e => e.Notes).HasMaxLength(300);

        entity.HasMany(e => e.Taxes)
        .WithOne(t => t.ExpenseVoucher)
        .HasForeignKey(t => t.TravelExpenseExpenseVoucherId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Attachments)
        .WithOne(a => a.ExpenseVoucher)
        .HasForeignKey(a => a.TravelExpenseExpenseVoucherId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
