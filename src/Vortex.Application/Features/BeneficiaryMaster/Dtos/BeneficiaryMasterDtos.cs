using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.BeneficiaryMaster.Dtos;

public record BeneficiaryMasterDto
{
    public int Id { get; init; }
    public string BeneficiaryCode { get; init; } = string.Empty;
    public string LegalName { get; init; } = string.Empty;
    public string CommercialName { get; init; } = string.Empty;
    public string TaxId { get; init; } = string.Empty;
    public string? Curp { get; init; }
    public string? ForeignTaxId { get; init; }
    public string PersonType { get; init; } = "MORAL";
    public string Nationality { get; init; } = "MEXICANA";
    public bool IsVendor { get; init; }
    public bool IsCustomer { get; init; }
    public bool IsCreditor { get; init; }
    public bool IsCarrierPartner { get; init; }
    public bool TimbrarCcpIngreso { get; init; }
    public bool TimbrarCcpTraslado { get; init; }
    public bool TimbrarImportePedido { get; init; }
    public bool TimbrarImporteDistinto { get; init; }
    public decimal? ImporteDistinto { get; init; }
    public bool PortalAccessEnabled { get; init; }
    public string? PortalUser { get; init; }
    public string? AdditionalEmail { get; init; }
    public string? VendorDescription { get; init; }
    public int? AssignedOwnerPermitId { get; init; }
    public string Status { get; init; } = "ACTIVO";
    public string? StatusReason { get; init; }
    public int CompanyId { get; init; }

    public BeneficiaryTaxAndFiscalProfileDto? FiscalProfile { get; init; }
    public BeneficiaryCommercialTermDto? CommercialTerm { get; init; }
    public List<BeneficiaryBranchDto> Branches { get; init; } = new();
    public List<BeneficiaryBankAccountDto> BankAccounts { get; init; } = new();
    public List<BeneficiaryContactDto> Contacts { get; init; } = new();
    public List<BeneficiaryDocumentAttachmentDto> Documents { get; init; } = new();
    public List<BeneficiaryDistributorRelationDto> Distributors { get; init; } = new();
    public List<BeneficiaryExpenseConceptMappingDto> ExpenseConcepts { get; init; } = new();
    public List<BeneficiaryUserAccountPermissionDto> UserPermissions { get; init; } = new();
    public List<BeneficiaryRouteRateDto> RouteRates { get; init; } = new();
}

public record BeneficiaryTaxAndFiscalProfileDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public string FiscalRegimeSat { get; init; } = "601";
    public string CfdiUsageDefault { get; init; } = "G03";
    public string PostalCode { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string Municipality { get; init; } = string.Empty;
    public string Neighborhood { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string ExternalNumber { get; init; } = string.Empty;
    public string? InternalNumber { get; init; }
    public string TaxValidationStatus { get; init; } = "VALIDADO";
    public DateTime? LastSatValidationDateUtc { get; init; }
    public string? ConstanciaSatUuid { get; init; }
    public bool HasPositiveOpinion32D { get; init; }
    public DateTime? Opinion32DExpirationUtc { get; init; }
}

public record BeneficiaryCommercialTermDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public int CreditDays { get; init; }
    public decimal CreditLimitAmount { get; init; }
    public string PaymentMethodDefault { get; init; } = "PPD";
    public string CurrencyDefault { get; init; } = "MXN";
    public string OperationType { get; init; } = "PROVEEDOR_SERVICIOS";
    public string SupplierCategory { get; init; } = "TRANSPORTE";
    public decimal DiscountRatePercent { get; init; }
    public bool RequiresPurchaseOrder { get; init; }
    public string? AccountingAccountVendor { get; init; }
    public string? AccountingAccountCustomer { get; init; }
}

public record BeneficiaryBranchDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public string BranchCode { get; init; } = string.Empty;
    public string BranchName { get; init; } = string.Empty;
    public string ContactPhone { get; init; } = string.Empty;
    public string ContactEmail { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string AddressLine { get; init; } = string.Empty;
    public bool IsMainBranch { get; init; }
}

public record BeneficiaryBankAccountDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public int? BranchId { get; init; }
    public string? BranchName { get; init; }
    public string BankName { get; init; } = string.Empty;
    public string BankCodeSat { get; init; } = "012";
    public string ClabeNumber { get; init; } = string.Empty;
    public string? AccountNumber { get; init; }
    public string? CardNumber { get; init; }
    public string Currency { get; init; } = "MXN";
    public bool IsDefault { get; init; }
    public string AccountHolderName { get; init; } = string.Empty;
    public string VerificationStatus { get; init; } = "VERIFICADA";
    public string? RejectionReason { get; init; }
    public int AuthorizedByUserId { get; init; }
    public DateTime? AuthorizedDateUtc { get; init; }
}

public record BeneficiaryContactDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string? MobilePhone { get; init; }
    public string Department { get; init; } = "PAGOS";
    public bool IsLegalRepresentative { get; init; }
    public bool ReceivesPaymentNotifications { get; init; }
}

public record BeneficiaryDocumentAttachmentDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public string DocumentType { get; init; } = string.Empty;
    public string DocumentFolio { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
    public string FileHashSha256 { get; init; } = string.Empty;
    public DateTime? ValidUntilUtc { get; init; }
    public string VerificationStatus { get; init; } = "VIGENTE";
    public string? Remarks { get; init; }
}

public record BeneficiaryDistributorRelationDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public string DistributorCode { get; init; } = string.Empty;
    public string CommercialZone { get; init; } = string.Empty;
    public decimal CommissionRatePercent { get; init; }
    public bool ExclusiveDealerAgreement { get; init; }
    public DateTime ActiveSinceUtc { get; init; }
}

public record BeneficiaryExpenseConceptMappingDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public string ExpenseConceptCode { get; init; } = string.Empty;
    public string ExpenseConceptName { get; init; } = string.Empty;
    public decimal SatWithholdingRatePercent { get; init; }
    public string AccountingAccountCode { get; init; } = string.Empty;
    public bool RequiresTaxVoucherUuid { get; init; }
}

public record BeneficiaryUserAccountPermissionDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public int UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public bool CanViewClabe { get; init; }
    public bool CanDispersePayment { get; init; }
    public bool CanEditBankData { get; init; }
    public DateTime AuthorizedAtUtc { get; init; }
}

public record CreateBeneficiaryMasterRequest
{
    public string BeneficiaryCode { get; init; } = string.Empty;
    public string LegalName { get; init; } = string.Empty;
    public string CommercialName { get; init; } = string.Empty;
    public string TaxId { get; init; } = string.Empty;
    public string? Curp { get; init; }
    public string? ForeignTaxId { get; init; }
    public string PersonType { get; init; } = "MORAL";
    public string Nationality { get; init; } = "MEXICANA";
    public bool IsVendor { get; init; } = true;
    public bool IsCustomer { get; init; }
    public bool IsCreditor { get; init; }
    public bool IsCarrierPartner { get; init; }
    public bool TimbrarCcpIngreso { get; init; }
    public bool TimbrarCcpTraslado { get; init; }
    public bool TimbrarImportePedido { get; init; }
    public bool TimbrarImporteDistinto { get; init; }
    public decimal? ImporteDistinto { get; init; }
    public bool PortalAccessEnabled { get; init; }
    public string? PortalUser { get; init; }
    public string? PortalPassword { get; init; }
    public string? AdditionalEmail { get; init; }
    public string? VendorDescription { get; init; }
    public int? AssignedOwnerPermitId { get; init; }
    public int CompanyId { get; init; } = 1;

    public string FiscalRegimeSat { get; init; } = "601";
    public string CfdiUsageDefault { get; init; } = "G03";
    public string PostalCode { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string Municipality { get; init; } = string.Empty;
    public string Neighborhood { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string ExternalNumber { get; init; } = string.Empty;
    public string? InternalNumber { get; init; }

    public int CreditDays { get; init; } = 30;
    public decimal CreditLimitAmount { get; init; } = 100000.00m;
    public string SupplierCategory { get; init; } = "TRANSPORTE";

    public string? InitialBankName { get; init; }
    public string? InitialBankCodeSat { get; init; }
    public string? InitialClabeNumber { get; init; }
}

public record UpdateBeneficiaryMasterRequest
{
    public int Id { get; init; }
    public string LegalName { get; init; } = string.Empty;
    public string CommercialName { get; init; } = string.Empty;
    public string Status { get; init; } = "ACTIVO";
    public string? StatusReason { get; init; }
    public int CreditDays { get; init; }
    public decimal CreditLimitAmount { get; init; }
    public string SupplierCategory { get; init; } = "TRANSPORTE";
    public int CompanyId { get; init; } = 1;
}

public record CreateBeneficiaryBankAccountRequest
{
    public int BeneficiaryId { get; init; }
    public int? BranchId { get; init; }
    public string BankName { get; init; } = string.Empty;
    public string BankCodeSat { get; init; } = "012";
    public string ClabeNumber { get; init; } = string.Empty;
    public string? AccountNumber { get; init; }
    public string? CardNumber { get; init; }
    public string Currency { get; init; } = "MXN";
    public bool IsDefault { get; init; } = true;
    public string AccountHolderName { get; init; } = string.Empty;
    public int AuthorizedByUserId { get; init; } = 1;
    public int CompanyId { get; init; } = 1;
}

public record VerifyBeneficiaryBankAccountRequest
{
    public int AccountId { get; init; }
    public string Decision { get; init; } = "VERIFICADA"; 
    public string? RejectionReason { get; init; }
    public int AuthorizedByUserId { get; init; }
    public string AuthorizedByUserName { get; init; } = string.Empty;
    public int CompanyId { get; init; } = 1;
}

public record CreateBeneficiaryContactRequest
{
    public int BeneficiaryId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string? MobilePhone { get; init; }
    public string Department { get; init; } = "PAGOS";
    public bool IsLegalRepresentative { get; init; }
    public bool ReceivesPaymentNotifications { get; init; } = true;
    public int CompanyId { get; init; } = 1;
}

public record CreateBeneficiaryDocumentRequest
{
    public int BeneficiaryId { get; init; }
    public string DocumentType { get; init; } = "SAT_CONSTANCIA";
    public string DocumentFolio { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
    public DateTime? ValidUntilUtc { get; init; }
    public string? Remarks { get; init; }
    public int CompanyId { get; init; } = 1;
}

public record ValidateBeneficiaryTaxStatusRequest
{
    public int BeneficiaryId { get; init; }
    public bool HasPositiveOpinion32D { get; init; } = true;
    public DateTime? Opinion32DExpirationUtc { get; init; }
    public string? ConstanciaSatUuid { get; init; }
    public int CompanyId { get; init; } = 1;
}

public record BeneficiaryRouteRateDto
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public int OriginLocalityId { get; init; }
    public string OriginLocalityName { get; init; } = string.Empty;
    public int DestinationLocalityId { get; init; }
    public string DestinationLocalityName { get; init; } = string.Empty;
    public decimal RateAmount { get; init; }
    public string Currency { get; init; } = "MXN";
    public decimal ExchangeRate { get; init; } = 1.0m;
    public bool IsActive { get; init; } = true;
}

public record CreateBeneficiaryRouteRateRequest
{
    public int BeneficiaryId { get; init; }
    public int OriginLocalityId { get; init; }
    public string OriginLocalityName { get; init; } = string.Empty;
    public int DestinationLocalityId { get; init; }
    public string DestinationLocalityName { get; init; } = string.Empty;
    public decimal RateAmount { get; init; }
    public string Currency { get; init; } = "MXN";
    public decimal ExchangeRate { get; init; } = 1.0m;
    public int CompanyId { get; init; } = 1;
}

public record DeleteBeneficiaryRouteRateRequest
{
    public int Id { get; init; }
    public int BeneficiaryId { get; init; }
    public int CompanyId { get; init; } = 1;
}


public record ContactClassificationCatalogDto(
    int Id,
    int CompanyId,
    string Description,
    bool IsActive,
    string Message
);

public record SaveContactClassificationRequest(
    int Id,
    string Description,
    int? CompanyId,
    string? User
);
