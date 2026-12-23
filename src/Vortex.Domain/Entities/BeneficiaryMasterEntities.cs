using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BeneficiaryMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string BeneficiaryCode { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string CommercialName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty; 
    public string? Curp { get; set; }
    public string? ForeignTaxId { get; set; }
    public string PersonType { get; set; } = "MORAL"; 
    public string Nationality { get; set; } = "MEXICANA";
    public bool IsVendor { get; set; } = true;
    public bool IsCustomer { get; set; } = false;
    public bool IsCreditor { get; set; } = false;
    public bool IsCarrierPartner { get; set; } = false;
    public bool IsTractorAgency { get; set; } = false;
    public bool IsTireAgency { get; set; } = false;
    public bool RequiresTollInvoice { get; set; } = false;
    public bool IsFuelVendor { get; set; } = false;
    public bool IsLessor { get; set; } = false;
    public bool IsMiscellaneousDebtor { get; set; } = false;
    public string? ProviderCode { get; set; }
    public string? Alias { get; set; }
    public int? AuthorizerId { get; set; }
    public bool TimbrarCcpIngreso { get; set; } = false;
    public bool TimbrarCcpTraslado { get; set; } = false;
    public bool TimbrarImportePedido { get; set; } = false;
    public bool TimbrarImporteDistinto { get; set; } = false;
    public decimal? ImporteDistinto { get; set; }
    public bool PortalAccessEnabled { get; set; } = false;
    public string? PortalUser { get; set; }
    public string? PortalPassword { get; set; }
    public string? AdditionalEmail { get; set; }
    public string? VendorDescription { get; set; }
    public int? AssignedOwnerPermitId { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public string? StatusReason { get; set; }
    public bool SendInvoiceEmails { get; set; }
    public bool SendPaymentEmails { get; set; }
    public string InvoiceEmails { get; set; } = string.Empty;
    public string PaymentEmails { get; set; } = string.Empty;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public BeneficiaryTaxAndFiscalProfile? FiscalProfile { get; set; }
    public BeneficiaryCommercialTerm? CommercialTerm { get; set; }
    public ICollection<BeneficiaryBranch> Branches { get; set; } = new List<BeneficiaryBranch>();
    public ICollection<BeneficiaryDisbursementAccount> BankAccounts { get; set; } = new List<BeneficiaryDisbursementAccount>();
    public ICollection<BeneficiaryContact> Contacts { get; set; } = new List<BeneficiaryContact>();
    public ICollection<BeneficiaryDocumentAttachment> Documents { get; set; } = new List<BeneficiaryDocumentAttachment>();
    public ICollection<BeneficiaryDistributorRelation> Distributors { get; set; } = new List<BeneficiaryDistributorRelation>();
    public ICollection<BeneficiaryExpenseConceptMapping> ExpenseConcepts { get; set; } = new List<BeneficiaryExpenseConceptMapping>();
    public ICollection<BeneficiaryUserAccountPermission> UserPermissions { get; set; } = new List<BeneficiaryUserAccountPermission>();
    public ICollection<BeneficiaryRouteRate> RouteRates { get; set; } = new List<BeneficiaryRouteRate>();
}

public class BeneficiaryTaxAndFiscalProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public string FiscalRegimeSat { get; set; } = "601"; 
    public string CfdiUsageDefault { get; set; } = "G03"; 
    public string PostalCode { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string ExternalNumber { get; set; } = string.Empty;
    public string? InternalNumber { get; set; }
    public string TaxValidationStatus { get; set; } = "VALIDADO"; 
    public DateTime? LastSatValidationDateUtc { get; set; }
    public string? ConstanciaSatUuid { get; set; }
    public bool HasPositiveOpinion32D { get; set; } = true;
    public DateTime? Opinion32DExpirationUtc { get; set; }
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryCommercialTerm : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public int CreditDays { get; set; } = 30;
    public decimal CreditLimitAmount { get; set; } = 100000.00m;
    public string PaymentMethodDefault { get; set; } = "PPD"; 
    public string CurrencyDefault { get; set; } = "MXN";
    public string OperationType { get; set; } = "PROVEEDOR_SERVICIOS";
    public string SupplierCategory { get; set; } = "TRANSPORTE";
    public decimal DiscountRatePercent { get; set; } = 0.0m;
    public bool RequiresPurchaseOrder { get; set; } = true;
    public string? AccountingAccountVendor { get; set; }
    public string? AccountingAccountCustomer { get; set; }
    public string? AccountingAccountCreditor { get; set; }
    public decimal MileageRate { get; set; } = 0.0m;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryBranch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public string BranchCode { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public bool IsMainBranch { get; set; } = false;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<BeneficiaryDisbursementAccount> BankAccounts { get; set; } = new List<BeneficiaryDisbursementAccount>();
}

public class BeneficiaryDisbursementAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public int? BranchId { get; set; }
    public BeneficiaryBranch? Branch { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankCodeSat { get; set; } = "012"; 
    public string ClabeNumber { get; set; } = string.Empty; 
    public string? AccountNumber { get; set; }
    public string? CardNumber { get; set; }
    public string Currency { get; set; } = "MXN";
    public bool IsDefault { get; set; } = true;
    public string AccountHolderName { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = "VERIFICADA"; 
    public string? RejectionReason { get; set; }
    public int AuthorizedByUserId { get; set; }
    public DateTime? AuthorizedDateUtc { get; set; }
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryContact : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? MobilePhone { get; set; }
    public string Department { get; set; } = "PAGOS";
    public bool IsLegalRepresentative { get; set; } = false;
    public bool ReceivesPaymentNotifications { get; set; } = true;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryDocumentAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public string DocumentType { get; set; } = "SAT_CONSTANCIA"; 
    public string DocumentFolio { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileHashSha256 { get; set; } = string.Empty;
    public DateTime? ValidUntilUtc { get; set; }
    public string VerificationStatus { get; set; } = "VIGENTE"; 
    public string? Remarks { get; set; }
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryDistributorRelation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public string DistributorCode { get; set; } = string.Empty;
    public string CommercialZone { get; set; } = "NORESTE";
    public decimal CommissionRatePercent { get; set; } = 5.0m;
    public bool ExclusiveDealerAgreement { get; set; } = false;
    public DateTime ActiveSinceUtc { get; set; } = DateTime.UtcNow;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryExpenseConceptMapping : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public string ExpenseConceptCode { get; set; } = string.Empty;
    public string ExpenseConceptName { get; set; } = string.Empty;
    public decimal SatWithholdingRatePercent { get; set; } = 0.0m;
    public string AccountingAccountCode { get; set; } = string.Empty;
    public bool RequiresTaxVoucherUuid { get; set; } = true;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryUserAccountPermission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public bool CanViewClabe { get; set; } = true;
    public bool CanDispersePayment { get; set; } = false;
    public bool CanEditBankData { get; set; } = false;
    public DateTime AuthorizedAtUtc { get; set; } = DateTime.UtcNow;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryRouteRate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int BeneficiaryId { get; set; }
    public BeneficiaryMaster? Beneficiary { get; set; }
    public int OriginLocalityId { get; set; }
    public string OriginLocalityName { get; set; } = string.Empty;
    public int DestinationLocalityId { get; set; }
    public string DestinationLocalityName { get; set; } = string.Empty;
    public decimal RateAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}


public class ContactClassificationCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
