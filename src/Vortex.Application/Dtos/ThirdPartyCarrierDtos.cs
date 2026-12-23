using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ThirdPartyCarrierDto(
    int Id,
    int CompanyId,
    string Code,
    string BusinessName,
    string CommercialName,
    string TaxIdRfc,
    string FiscalRegime,
    string PostalCode,
    string StreetAddress,
    string Neighborhood,
    string City,
    string State,
    string ContactPhone,
    string ContactEmail,
    string CarrierType,
    string SctPermitType,
    string SctPermitNumber,
    decimal CommissionPercentage,
    bool RequiresCtpatCertification,
    bool IsForeignCarrier,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateThirdPartyCarrierDto(
    string Code,
    string BusinessName,
    string CommercialName,
    string TaxIdRfc,
    string FiscalRegime,
    string PostalCode,
    string StreetAddress,
    string Neighborhood,
    string City,
    string State,
    string ContactPhone,
    string ContactEmail,
    string CarrierType,
    string SctPermitType,
    string SctPermitNumber,
    decimal CommissionPercentage,
    bool RequiresCtpatCertification,
    bool IsForeignCarrier,
    string Notes
);

public record CarrierBankAccountDto(
    int Id,
    int CompanyId,
    int ThirdPartyCarrierId,
    string BankName,
    string AccountNumber,
    string ClabeInterbancaria,
    string Currency,
    string AccountHolder,
    string BranchName,
    bool IsPrimary,
    string Status
);

public record CreateCarrierBankAccountDto(
    int ThirdPartyCarrierId,
    string BankName,
    string AccountNumber,
    string ClabeInterbancaria,
    string Currency,
    string AccountHolder,
    string BranchName,
    bool IsPrimary
);

public record CarrierAssignedEquipmentDto(
    int Id,
    int CompanyId,
    int ThirdPartyCarrierId,
    string EconomicNumber,
    string LicensePlate,
    string VehicleYear,
    string VehicleConfiguration,
    string InsuranceCarrier,
    string InsurancePolicyNumber,
    DateTime InsuranceExpirationDate,
    string EnvironmentalPolicyNumber,
    string DriverFullName,
    string DriverTaxIdRfc,
    string DriverLicenseNumber,
    string Trailer1Plate,
    string Trailer1Type,
    string? Trailer2Plate,
    string? Trailer2Type,
    string Status
);

public record CreateCarrierAssignedEquipmentDto(
    int ThirdPartyCarrierId,
    string EconomicNumber,
    string LicensePlate,
    string VehicleYear,
    string VehicleConfiguration,
    string InsuranceCarrier,
    string InsurancePolicyNumber,
    DateTime InsuranceExpirationDate,
    string EnvironmentalPolicyNumber,
    string DriverFullName,
    string DriverTaxIdRfc,
    string DriverLicenseNumber,
    string Trailer1Plate,
    string Trailer1Type,
    string? Trailer2Plate,
    string? Trailer2Type
);

public record SubcontractedTripAssignmentDto(
    int Id,
    int CompanyId,
    string AssignmentFolio,
    int ThirdPartyCarrierId,
    string CarrierName,
    int CarrierAssignedEquipmentId,
    string EquipmentEconomicNumber,
    int TripAssignmentOrderId,
    string ClientName,
    string OriginCity,
    string DestinationCity,
    decimal AgreedFreightRate,
    decimal AdvanceFuelAmount,
    decimal AdvanceTollAmount,
    decimal AdvanceCashAmount,
    string Currency,
    DateTime ScheduledDeparture,
    DateTime? ActualDeliveryDate,
    string Status,
    string InstructionSheetNumber,
    string CartaPorteFolio,
    string Notes
);

public record CreateSubcontractedTripAssignmentDto(
    int ThirdPartyCarrierId,
    int CarrierAssignedEquipmentId,
    int TripAssignmentOrderId,
    string ClientName,
    string OriginCity,
    string DestinationCity,
    decimal AgreedFreightRate,
    decimal AdvanceFuelAmount,
    decimal AdvanceTollAmount,
    decimal AdvanceCashAmount,
    string Currency,
    DateTime ScheduledDeparture,
    string InstructionSheetNumber,
    string CartaPorteFolio,
    string Notes
);

public record CarrierFreightSettlementDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int SubcontractedTripAssignmentId,
    string AssignmentFolio,
    int ThirdPartyCarrierId,
    string CarrierName,
    decimal GrossFreightAmount,
    decimal ManeuversAndAccessorials,
    decimal TaxableAmount,
    decimal IvaRate,
    decimal IvaAmount,
    decimal IvaWithholdingRate,
    decimal IvaWithholdingAmount,
    decimal ResicoWithholdingRate,
    decimal ResicoWithholdingAmount,
    decimal TotalAdvancesDeduction,
    decimal CargoDamageDeduction,
    decimal NetPayableAmount,
    string Currency,
    DateTime SettlementDateUtc,
    string Status,
    string AuthorizedBy,
    DateTime? AuthorizationDateUtc,
    string PaymentReferenceSpei,
    DateTime? PaymentDateUtc
);

public record CreateCarrierFreightSettlementDto(
    int SubcontractedTripAssignmentId,
    decimal ManeuversAndAccessorials,
    decimal CargoDamageDeduction,
    bool IsResico,
    string Notes
);

public record AuthorizeCarrierSettlementDto(
    string AuthorizedBy,
    string? Notes
);


public record DisburseSettlementDto(
    string PaymentReferenceSpei,
    string? Notes
);

public record CarrierInvoiceReconciliationDto(
    int Id,
    int CompanyId,
    int CarrierFreightSettlementId,
    string SettlementFolio,
    int ThirdPartyCarrierId,
    string CarrierName,
    string CfdiUuid,
    string InvoiceSeries,
    string InvoiceFolio,
    DateTime InvoiceDateUtc,
    decimal InvoiceTotalAmount,
    decimal InvoiceIvaWithheld,
    bool IsSatBlacklistChecked,
    bool SatBlacklistCompliant,
    string ReconciliationStatus,
    string ReconciliationRemarks
);

public record CreateInvoiceReconciliationDto(
    int CarrierFreightSettlementId,
    string CfdiUuid,
    string InvoiceSeries,
    string InvoiceFolio,
    DateTime InvoiceDateUtc,
    decimal InvoiceTotalAmount,
    decimal InvoiceIvaWithheld,
    string ReconciliationRemarks
);

public record ThirdPartyCarrierDashboardSummaryDto(
    int TotalActiveCarriers,
    int AvailableEquipmentCount,
    int ActiveSubcontractedTrips,
    int PendingSettlementsCount,
    decimal TotalSettledAmountYtd,
    decimal TotalIvaWithheldYtd,
    int ReconciledInvoicesCount,
    int BlacklistCompliantPercentage
);
