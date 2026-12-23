using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record CustomerAgreementDashboardSummaryDto(
    int TotalAgreements,
    int ActiveAgreementsCount,
    int PendingApprovalCount,
    int TotalRouteTariffsCount,
    int ActivePartnersB1Count,
    decimal TotalB1SettledMxn,
    decimal AverageMarginPercent
);

public record CustomerCommercialAgreementDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    DateTime EffectiveStartDate,
    DateTime ExpirationDate,
    string Currency,
    int BillingCycleDays,
    decimal CreditLimitMxn,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? ApprovalSealSha256,
    bool HasHazmatCargo,
    bool RequiresRefrigeration,
    bool IsFullTruckload,
    string Notes,
    int RouteTariffsCount,
    DateTime CreatedAtUtc
);

public record CreateCustomerCommercialAgreementDto(
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    DateTime EffectiveStartDate,
    DateTime ExpirationDate,
    string Currency,
    int BillingCycleDays,
    decimal CreditLimitMxn,
    bool HasHazmatCargo,
    bool RequiresRefrigeration,
    bool IsFullTruckload,
    string Notes
);

public record AuthorizeCustomerCommercialAgreementDto(
    int AgreementId,
    string AuthorizerUsername,
    string ApprovalNotes
);

public record AgreementRouteTariffDto(
    int Id,
    int CompanyId,
    int AgreementId,
    string RouteCode,
    string OriginName,
    string DestinationName,
    int DistanceKm,
    decimal BaseFreightRate,
    decimal FuelSurchargePercentage,
    decimal EmptyReturnPercentage,
    decimal TollIncludedAmount,
    decimal ManiobrasAmount,
    decimal DirectOperatingCostMxn,
    string EquipmentCategory,
    string Currency,
    string Status,
    decimal CalculatedProfitMxn,
    decimal CalculatedMarginPercent,
    DateTime CreatedAtUtc
);

public record CreateAgreementRouteTariffDto(
    int AgreementId,
    string RouteCode,
    string OriginName,
    string DestinationName,
    int DistanceKm,
    decimal BaseFreightRate,
    decimal FuelSurchargePercentage,
    decimal EmptyReturnPercentage,
    decimal TollIncludedAmount,
    decimal ManiobrasAmount,
    decimal DirectOperatingCostMxn,
    string EquipmentCategory,
    string Currency
);

public record PartnerCarrierAgreementDto(
    int Id,
    int CompanyId,
    string PartnerCarrierFolio,
    int PartnerId,
    string PartnerName,
    string PartnerRfc,
    string AgreementType,
    decimal CommissionPercentage,
    decimal RetentionPercentage,
    bool AllowsAdvancePayment,
    decimal MaxAdvancePercentage,
    bool RequiresGpsTracking,
    bool RequiresCtpatCertification,
    int PaymentTermDays,
    string Status,
    DateTime CreatedAtUtc
);

public record CreatePartnerCarrierAgreementDto(
    int PartnerId,
    string PartnerName,
    string PartnerRfc,
    string AgreementType,
    decimal CommissionPercentage,
    decimal RetentionPercentage,
    bool AllowsAdvancePayment,
    decimal MaxAdvancePercentage,
    bool RequiresGpsTracking,
    bool RequiresCtpatCertification,
    int PaymentTermDays
);

public record DifferentialRateTariffDto(
    int Id,
    int CompanyId,
    int AgreementId,
    int RouteTariffId,
    decimal MinWeightTons,
    decimal MaxWeightTons,
    decimal DifferentialRatePerKm,
    decimal BaseFeeMxn,
    string Currency,
    DateTime ActiveFromDate,
    DateTime ActiveToDate,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateDifferentialRateTariffDto(
    int AgreementId,
    int RouteTariffId,
    decimal MinWeightTons,
    decimal MaxWeightTons,
    decimal DifferentialRatePerKm,
    decimal BaseFeeMxn,
    string Currency,
    DateTime ActiveFromDate,
    DateTime ActiveToDate
);

public record B1FreightSettlementDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int PartnerAgreementId,
    int PartnerId,
    string PartnerName,
    string WaybillFolio,
    decimal SubtotalMxn,
    decimal IvaPercentage,
    decimal IvaAmountMxn,
    decimal RetentionPercentage,
    decimal RetentionAmountMxn,
    decimal DieselAdvanceMxn,
    decimal TollAdvanceMxn,
    decimal NetPayableMxn,
    string Currency,
    string PaymentStatus,
    string? CxPInvoiceUuid,
    DateTime CreatedAtUtc
);

public record CreateB1FreightSettlementDto(
    int PartnerAgreementId,
    int PartnerId,
    string PartnerName,
    string WaybillFolio,
    decimal SubtotalMxn,
    decimal IvaPercentage,
    decimal RetentionPercentage,
    decimal DieselAdvanceMxn,
    decimal TollAdvanceMxn,
    string Currency,
    bool HasActiveGps,
    bool IsCtpatCertified
);

public record AuthorizeB1SettlementDto(
    int SettlementId,
    string AuthorizerUsername,
    string CxPInvoiceUuid
);

public record AgreementAuditEntryDto(
    int Id,
    int CompanyId,
    int AgreementId,
    string ActionType,
    string PreviousStatus,
    string NewStatus,
    string PerformedBy,
    DateTime TimestampUtc,
    string? DigitalSealSha256,
    string Comments
);

public record AllyAgreementPaymentConfigLegacyDto(
    int Id,
    int CompanyId,
    int IdConvenio,
    string Convenio,
    int IdAliado,
    string Aliado,
    decimal ImportePago,
    decimal LitrosDiesel,
    decimal Casetas,
    int Recolecciones,
    decimal PrecioXRecoleccion,
    decimal ImporteRecolecciones,
    DateTime APartirDe,
    string Status,
    string Message
);

public record SaveAllyAgreementPaymentConfigLegacyRequest(
    int Id,
    int? CompanyId,
    int IdAliado,
    string? Aliado,
    int IdConvenio,
    string? Convenio,
    decimal ImportePago,
    decimal LitrosDiesel,
    decimal Casetas,
    DateTime APartirDe,
    int Recolecciones,
    decimal PrecioXStop,
    string? User
);
