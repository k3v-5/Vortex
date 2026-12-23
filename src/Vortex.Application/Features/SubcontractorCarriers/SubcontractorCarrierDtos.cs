using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.SubcontractorCarriers;

public record SubcontractorCarrierDto(
    int Id,
    int CompanyId,
    string Code,
    string LegalName,
    string TradeName,
    string Rfc,
    string TaxRegime,
    string PostalCode,
    string Street,
    string ExteriorNumber,
    string? InteriorNumber,
    string Neighborhood,
    string Municipality,
    string State,
    string Country,
    string PhoneNumber,
    string Email,
    string SctPermitType,
    string SctPermitNumber,
    decimal DefaultCommissionPercentage,
    bool AllowsAdvances,
    bool AllowsFuelVouchers,
    SubcontractorCarrierStatus Status,
    int BankAccountsCount,
    int ActiveAgreementsCount,
    DateTime CreatedAtUtc,
    string SecurityHashSha256
);

public record CreateSubcontractorCarrierRequest(
    int CompanyId,
    string Code,
    string LegalName,
    string TradeName,
    string Rfc,
    string TaxRegime,
    string PostalCode,
    string Street,
    string ExteriorNumber,
    string? InteriorNumber,
    string Neighborhood,
    string Municipality,
    string State,
    string PhoneNumber,
    string Email,
    string SctPermitType,
    string SctPermitNumber,
    decimal DefaultCommissionPercentage,
    bool AllowsAdvances,
    bool AllowsFuelVouchers
);

public record UpdateSubcontractorCarrierRequest(
    int Id,
    int CompanyId,
    string LegalName,
    string TradeName,
    string Rfc,
    string TaxRegime,
    string PostalCode,
    string Street,
    string ExteriorNumber,
    string? InteriorNumber,
    string Neighborhood,
    string Municipality,
    string State,
    string PhoneNumber,
    string Email,
    string SctPermitType,
    string SctPermitNumber,
    decimal DefaultCommissionPercentage,
    bool AllowsAdvances,
    bool AllowsFuelVouchers,
    SubcontractorCarrierStatus Status
);

public record SubcontractorBankAccountDto(
    int Id,
    int SubcontractorCarrierId,
    string BankName,
    string BankCode,
    string AccountNumber,
    string Clabe,
    string Currency,
    string BeneficiaryName,
    string Alias,
    bool IsDefault,
    bool IsActive
);

public record CreateSubcontractorBankAccountRequest(
    int SubcontractorCarrierId,
    string BankName,
    string BankCode,
    string AccountNumber,
    string Clabe,
    string Currency,
    string BeneficiaryName,
    string Alias,
    bool IsDefault
);

public record SubcontractorVehicleAssignmentDto(
    int Id,
    int SubcontractorCarrierId,
    string CarrierName,
    int AssignmentOrderId,
    string UnitEconomicNumber,
    string UnitPlate,
    string UnitYear,
    string VehicleConfiguration,
    string InsuranceCompany,
    string InsurancePolicyNumber,
    DateTime InsuranceExpirationUtc,
    string OperatorFullName,
    string OperatorRfc,
    string OperatorLicenseNumber,
    string? Trailer1Plate,
    string? Trailer1Subtype,
    string? Trailer2Plate,
    string? Trailer2Subtype,
    bool IsInsuranceExpired
);

public record AssignSubcontractorVehicleRequest(
    int SubcontractorCarrierId,
    int AssignmentOrderId,
    string UnitEconomicNumber,
    string UnitPlate,
    string UnitYear,
    string VehicleConfiguration,
    string InsuranceCompany,
    string InsurancePolicyNumber,
    DateTime InsuranceExpirationUtc,
    string OperatorFullName,
    string OperatorRfc,
    string OperatorLicenseNumber,
    string? Trailer1Plate,
    string? Trailer1Subtype,
    string? Trailer2Plate,
    string? Trailer2Subtype
);

public record SubcontractorTripAgreementDto(
    int Id,
    int CompanyId,
    int SubcontractorCarrierId,
    string CarrierName,
    string CarrierRfc,
    int OrderId,
    string OrderFolio,
    string RouteDescription,
    decimal FreightSubtotal,
    decimal VatRate,
    decimal VatAmount,
    decimal VatRetentionRate,
    decimal VatRetentionAmount,
    decimal TotalAgreedAmount,
    decimal AdvancesPaidAmount,
    decimal PendingBalanceAmount,
    string Currency,
    SubcontractorAgreementStatus Status,
    string? ProviderInvoiceUuid,
    decimal? ProviderInvoiceAmount,
    bool IsReconciled,
    DateTime? ReconciledAtUtc,
    string? ReconciledByUser,
    string SecurityHashSha256,
    int AdvancesCount
);

public record CreateSubcontractorTripAgreementRequest(
    int CompanyId,
    int SubcontractorCarrierId,
    int OrderId,
    string OrderFolio,
    string RouteDescription,
    decimal FreightSubtotal,
    decimal VatRate = 0.16m,
    decimal VatRetentionRate = 0.04m
);

public record SubcontractorTripAdvanceDto(
    int Id,
    int SubcontractorTripAgreementId,
    string OrderFolio,
    decimal Amount,
    string Concept,
    string DisbursementMethod,
    string BankReference,
    SubcontractorAdvanceStatus Status,
    string? AuthorizedByUser,
    DateTime? AuthorizedAtUtc,
    DateTime CreatedAtUtc,
    string SecurityHashSha256
);

public record RequestSubcontractorAdvanceRequest(
    int SubcontractorTripAgreementId,
    decimal Amount,
    string Concept,
    string DisbursementMethod,
    string BankReference
);

public record ReconcileTripInvoiceRequest(
    int AgreementId,
    string ProviderInvoiceUuid,
    decimal ProviderInvoiceAmount,
    string User = "SYSTEM"
);

public record SubcontractorLogisticsTrackingDto(
    int Id,
    int SubcontractorCarrierId,
    int OrderId,
    string CheckpointLocation,
    string EventDescription,
    string SystemNotes,
    DateTime EventTimestampUtc
);

public record CreateLogisticsTrackingRequest(
    int SubcontractorCarrierId,
    int OrderId,
    string CheckpointLocation,
    string EventDescription,
    string SystemNotes
);

public record SubcontractorDashboardKpisDto(
    int TotalCarriers,
    int ActiveCarriers,
    int ActiveAgreements,
    decimal TotalAgreedFreight,
    decimal TotalAdvancesDispersed,
    decimal TotalPendingBalance,
    int ReconciledInvoicesCount
);
