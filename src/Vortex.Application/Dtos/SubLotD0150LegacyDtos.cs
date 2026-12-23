using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ManufacturerLegacyOperationDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string CountryOfOrigin,
    string Category,
    string TaxId,
    string? NotifyEmail,
    bool IsActive,
    string Message
);

public record SaveManufacturerLegacyRequest(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string? CountryOfOrigin,
    string? Category,
    string? TaxId,
    string? NotifyEmail,
    string? SupportPhone,
    string? WebsiteUrl,
    bool RequiresCertifiedTechnicians,
    bool HasDirectWarrantyChannel,
    string? Notes,
    string? User
);

public record FactoringContractLegacyOperationDto(
    int ContractId,
    int CompanyId,
    string Folio,
    string ContractStatus,
    decimal TotalAssignedInvoicesAmount,
    decimal TotalFinancedAmount,
    decimal TotalInterestAmount,
    decimal TotalReserveAmount,
    bool PagoConFactorista,
    bool SinTimbreFiscal,
    int? LinkedDepositId,
    string Message
);

public record UpdateFactoringInvoiceAmountsLineDto(
    int AssignmentId,
    int InvoiceId,
    decimal FinancedAmount,
    decimal InterestAmount,
    decimal ReserveAmount
);

public record UpdateFactoringInvoicesLegacyRequest(
    IReadOnlyList<UpdateFactoringInvoiceAmountsLineDto> Lines,
    string? User
);

public record SaveFactoringContractLegacyRequest(
    int Id,
    int CompanyId,
    int FactoringInstitutionId,
    string FactoringInstitutionName,
    string FactoringInstitutionRfc,
    string FactoringType,
    string ContractNumber,
    int OwnBankAccountId,
    string OwnBankAccountNumber,
    int FactoringBankAccountId,
    string FactoringBankAccountNumber,
    string? ThirdPartyBankAccountCode,
    string? FactoristaName,
    string? FactoristaRfc,
    string? FactoristaAccountCode,
    bool PagoConFactorista,
    bool SinTimbreFiscal,
    string? ThirdPartyTaxHolderName,
    string? ThirdPartyTaxAddress,
    string? ThirdPartyTaxRegime,
    string? ThirdPartyTaxRfc,
    decimal DiscountRatePercentage,
    decimal RetentionReservePercentage,
    decimal BankCommissionPercentage,
    IReadOnlyList<AssignInvoiceItemDto>? Invoices,
    string? User
);

public record GenerateFactoringDepositsLegacyRequest(
    DateTime PaymentDateUtc,
    string Currency,
    decimal ExchangeRate,
    bool GenerateAccountingPolicy,
    string? User
);

public record SaveActiveFreightInvoiceLegacyRequest(
    int Id,
    int CompanyId,
    string VariantCode,
    string Serie,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string PaymentMethod,
    string PaymentForm,
    string CfdiUse,
    string Currency,
    decimal ExchangeRate,
    bool HasCartaPorteComplement,
    string? Exportacion,
    bool IsComercioExterior,
    string? ClavePedimentoCce,
    string? CertificadoOrigenCce,
    string? IncotermCce,
    decimal? TipoCambioCce,
    decimal? TotalCce,
    int? DestinatarioCceId,
    string? Observations,
    bool UpdateObservationsOnly,
    decimal? LinkedOrdersTotalAmount,
    IReadOnlyList<int>? LinkedAssignmentOrderIds,
    string? User
);

public record AddFreightInvoiceLocalTaxRequest(
    int CompanyId,
    string TaxName,
    string TaxType,
    decimal RatePercentage,
    decimal BaseAmount,
    string? User
);

public record AddFreightInvoiceCceMerchandiseRequest(
    int CompanyId,
    string TariffFraction,
    string? IdentificationNumber,
    string ProductDescription,
    decimal CustomsQuantity,
    string CustomsUnit,
    decimal CustomsUnitPrice,
    string? User
);

public record SaveFreightInvoiceAnnexRequest(
    int CompanyId,
    string? AnnexOperator,
    string? AnnexPlates,
    string? AnnexOrigin,
    string? AnnexDestination,
    string? AnnexProduct,
    string? AnnexHolderPass,
    string? AnnexNotes,
    string? AnnexStopover,
    string? AnnexVehicle,
    string? User
);

public record StampActiveFreightInvoiceLegacyRequest(
    int CompanyId,
    bool WithoutCartaPorte,
    decimal? ExpectedLinkedOrdersTotal,
    IReadOnlyList<int>? LinkedAssignmentOrderIds,
    string? User
);

public record ActiveFreightInvoiceLegacyResultDto(
    int InvoiceId,
    string Folio,
    string VariantCode,
    string Status,
    string? FiscalUuid,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal LocalTaxesAmount,
    decimal TotalAmount,
    bool IsComercioExterior,
    string? AnnexSummary,
    string Message
);

public record SaveActiveVendorInvoiceLegacyRequest(
    int Id,
    int CompanyId,
    string Series,
    string InvoiceFolio,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    string PaymentMethod,
    string PaymentFormCode,
    string CurrencyCode,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal IvaAmount,
    decimal IvaWithholdingAmount,
    decimal TotalAmount,
    decimal? PurchaseOrderTotalExpected,
    string? Observations,
    bool UpdateObservationsOnly,
    string? User
);

public record AddVendorInvoiceLocalTaxRequest(
    int CompanyId,
    string TaxName,
    string TaxType,
    decimal RatePercentage,
    decimal BaseAmount,
    string? User
);

public record StampActiveVendorInvoiceLegacyRequest(
    int CompanyId,
    decimal? ExpectedLinkedOrdersTotal,
    string? User
);

public record ActiveVendorInvoiceLegacyResultDto(
    int InvoiceId,
    string InternalFolio,
    string InvoiceFolio,
    string FiscalUuid,
    string ApprovalStatus,
    decimal SubtotalAmount,
    decimal IvaAmount,
    decimal OtherTaxesAmount,
    decimal TotalAmount,
    string Message
);
