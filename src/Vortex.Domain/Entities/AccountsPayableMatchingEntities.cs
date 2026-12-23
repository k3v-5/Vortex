using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class VendorPayableInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public int BeneficiaryId { get; set; }
        public string VendorRfc { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;

        public string InvoiceSeries { get; set; } = string.Empty;
        public string InvoiceFolio { get; set; } = string.Empty;
        public string? UuidFiscal { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReceptionDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        public string Currency { get; set; } = "MXN";
        public decimal ExchangeRate { get; set; } = 1.0m;

        public decimal Subtotal { get; set; }
        public decimal TaxIva { get; set; }
        public decimal TaxRetIva { get; set; }
        public decimal TaxRetIsr { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal PaidAmount { get; set; }

        public string Status { get; set; } = "REGISTERED"; 
        public int? ExpenseConceptId { get; set; }
        public string? ExpenseConceptName { get; set; }

        public bool HasXml { get; set; }
        public bool HasPdf { get; set; }
        public string? XmlStoragePath { get; set; }
        public string? PdfStoragePath { get; set; }

        public bool IsWithoutXml { get; set; }
        public bool IsConsignment { get; set; }
        public bool IsLeasing { get; set; }
        public bool IsExternalMaintenance { get; set; }

        public string? PaymentMethodSat { get; set; } 
        public string? PaymentFormSat { get; set; }   
        public string? Notes { get; set; }
        public string? ApprovalNotes { get; set; }
        public string? AuthorizedBy { get; set; }

        public ICollection<VendorPayableTripAssociation> TripAssociations { get; set; } = new List<VendorPayableTripAssociation>();
        public ICollection<VendorPayablePurchaseOrderMatch> PurchaseOrderMatches { get; set; } = new List<VendorPayablePurchaseOrderMatch>();
        public ICollection<VendorPayablePaymentApplication> PaymentApplications { get; set; } = new List<VendorPayablePaymentApplication>();
        public ICollection<VendorPayableCustomerNetting> CustomerNettings { get; set; } = new List<VendorPayableCustomerNetting>();
        public ICollection<VendorPayableSplitRecord> SplitRecords { get; set; } = new List<VendorPayableSplitRecord>();

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VendorPayableTripAssociation : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public int VendorPayableInvoiceId { get; set; }
        public VendorPayableInvoice? Invoice { get; set; }

        public int TripId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public string? OperatorName { get; set; }
        public string? TractorUnitCode { get; set; }

        public decimal AllocatedAmount { get; set; }
        public string Currency { get; set; } = "MXN";
        public string AssociationType { get; set; } = "FREIGHT"; 

        public string Status { get; set; } = "LINKED"; 
        public string? ValidatedBy { get; set; }
        public DateTime? ValidatedAtUtc { get; set; }
        public string? ValidationNotes { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VendorPayablePurchaseOrderMatch : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public int VendorPayableInvoiceId { get; set; }
        public VendorPayableInvoice? Invoice { get; set; }

        public int PurchaseOrderId { get; set; }
        public string PurchaseOrderFolio { get; set; } = string.Empty;
        public int? WarehouseReceptionId { get; set; }
        public string? WarehouseReceptionFolio { get; set; }

        public decimal MatchedAmount { get; set; }
        public decimal VarianceAmount { get; set; }
        public decimal TolerancePercentage { get; set; }
        public string MatchStatus { get; set; } = "EXACT_MATCH"; 

        public string? DiscrepancyReason { get; set; }
        public string? AuthorizedBy { get; set; }
        public DateTime? AuthorizedAtUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VendorPayablePaymentApplication : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public int VendorPayableInvoiceId { get; set; }
        public VendorPayableInvoice? Invoice { get; set; }

        public int? DisbursementAccountId { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public decimal AppliedAmount { get; set; }
        public decimal ExchangeRate { get; set; } = 1.0m;
        public decimal AppliedAmountMxn { get; set; }

        public string PaymentType { get; set; } = "TRANSFER"; 
        public int? BankLayoutId { get; set; }
        public string? TreasuryTransactionFolio { get; set; }
        public string? PaymentComplementUuid { get; set; }

        public string Status { get; set; } = "APPLIED"; 
        public string? AppliedBy { get; set; }
        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VendorPayableCustomerNetting : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public int VendorPayableInvoiceId { get; set; }
        public VendorPayableInvoice? Invoice { get; set; }

        public int CustomerReceivableInvoiceId { get; set; }
        public string CustomerFolio { get; set; } = string.Empty;
        public string CustomerRfc { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;

        public string NettingFolio { get; set; } = string.Empty;
        public DateTime NettingDate { get; set; }
        public decimal NettingAmount { get; set; }
        public string Currency { get; set; } = "MXN";
        public decimal ExchangeRate { get; set; } = 1.0m;

        public string? AccountingPolicyNumber { get; set; }
        public string Status { get; set; } = "APPROVED"; 
        public string? RequestedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public string? CancellationReason { get; set; }
        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VendorPayableExpenseConcept : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public string ConceptCode { get; set; } = string.Empty;
        public string ConceptName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? AccountingAccountId { get; set; }
        public string? AccountingAccountCode { get; set; }

        public bool IsDeductible { get; set; } = true;
        public bool RequiresXmlValidation { get; set; } = true;
        public bool RequiresTripAssociation { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VendorPayableSplitRecord : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public int VendorPayableInvoiceId { get; set; }
        public VendorPayableInvoice? Invoice { get; set; }

        public int SplitSequence { get; set; }
        public decimal SplitAmount { get; set; }
        public DateTime SplitDueDate { get; set; }
        public string? CostCenterCode { get; set; }
        public string? BusinessUnitCode { get; set; }
        public string Status { get; set; } = "PENDING"; 

        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
