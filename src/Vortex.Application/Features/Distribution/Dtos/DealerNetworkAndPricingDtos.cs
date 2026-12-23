using System;

namespace Vortex.Application.Features.Distribution.Dtos;

public record DealerNetworkKpisDto(
    int TotalDealersCount,
    int ActiveAgreementsCount,
    int InTransitUnitsCount,
    int ModifiedPricingOrdersCount,
    int ActiveProjectsCount,
    int PlacedOrdersCount,
    decimal TotalActiveAgreedRatesSumMxn,
    decimal TotalPricedOrdersVolumeMxn
);

public record AutomotiveDealerDto(
    int Id,
    int CompanyId,
    string DealerCode,
    string Name,
    string CommercialBrand,
    string SatLocationCode,
    string FullAddress,
    string StateProvince,
    string PostalCode,
    string ContactPerson,
    string PhoneNumber,
    string EmailAddress,
    bool HasUnloadingBay,
    string ReceivingHours,
    bool IsActive,
    string Notes
);

public record CreateAutomotiveDealerRequest(
    string DealerCode,
    string Name,
    string CommercialBrand,
    string SatLocationCode,
    string FullAddress,
    string StateProvince,
    string PostalCode,
    string ContactPerson,
    string PhoneNumber,
    string EmailAddress,
    bool HasUnloadingBay,
    string ReceivingHours,
    string Notes
);

public record DealerClientRelationshipDto(
    int Id,
    int CompanyId,
    int DealerId,
    int ClientBeneficiaryId,
    string ClientName,
    string OriginSatLocation,
    string DestinationSatLocation,
    string ContractReferenceNumber,
    bool IsPreferredDealer,
    bool IsActive,
    string Notes
);

public record CreateDealerClientRelationshipRequest(
    int DealerId,
    int ClientBeneficiaryId,
    string ClientName,
    string OriginSatLocation,
    string DestinationSatLocation,
    string ContractReferenceNumber,
    bool IsPreferredDealer,
    string Notes
);

public record DealerTransitUnitDto(
    int Id,
    int CompanyId,
    int DealerId,
    int AssignmentOrderId,
    string OrderFolio,
    string VehiclePlate,
    string VehicleEconomicNumber,
    string TrailerEconomicNumber,
    string DriverFullName,
    string VinNumber,
    string TransitStatus,
    DateTime DepartureDateUtc,
    DateTime? EstimatedArrivalUtc,
    DateTime? ActualArrivalUtc,
    string DeliveryEvidenceSlip,
    string DiscrepancyNotes
);

public record RegisterDealerTransitUnitRequest(
    int DealerId,
    int AssignmentOrderId,
    string OrderFolio,
    string VehiclePlate,
    string VehicleEconomicNumber,
    string TrailerEconomicNumber,
    string DriverFullName,
    string VinNumber,
    DateTime? EstimatedArrivalUtc,
    string DeliveryEvidenceSlip
);

public record UpdateTransitStatusRequest(
    int Id,
    string TransitStatus,
    DateTime? ActualArrivalUtc,
    string DiscrepancyNotes
);

public record FreightOrderPricingDto(
    int Id,
    int CompanyId,
    int OrderId,
    string OrderFolio,
    int BillingConceptId,
    string BillingConceptCode,
    string BillingConceptName,
    decimal SubtotalMxn,
    decimal VatPercentage,
    decimal VatAmountMxn,
    decimal RetentionVatPercentage,
    decimal RetentionVatAmountMxn,
    decimal TotalAmountMxn,
    string CurrencyCode,
    decimal ExchangeRate,
    string PricingStatus,
    string AuthorizedBy,
    string ModificationJustification
);

public record CreateFreightOrderPricingRequest(
    int OrderId,
    string OrderFolio,
    int BillingConceptId,
    string BillingConceptCode,
    string BillingConceptName,
    decimal SubtotalMxn,
    decimal VatPercentage,
    decimal RetentionVatPercentage,
    string CurrencyCode,
    decimal ExchangeRate
);

public record ModifyFreightOrderPricingRequest(
    int Id,
    decimal NewSubtotalMxn,
    decimal NewVatPercentage,
    decimal NewRetentionVatPercentage,
    string AuthorizedBy,
    string ModificationJustification
);

public record FreightOrderPricingHistoryDto(
    int Id,
    int CompanyId,
    int FreightOrderPricingId,
    int OrderId,
    int ModificationVersion,
    decimal OldSubtotalMxn,
    decimal NewSubtotalMxn,
    decimal OldTotalAmountMxn,
    decimal NewTotalAmountMxn,
    string ChangedBy,
    DateTime ChangeDateUtc,
    string ReasonForChange
);

public record CommercialAgreementPricingDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int ClientBeneficiaryId,
    string ClientName,
    string RouteDescription,
    string PricingScheme,
    decimal AgreedBaseRateMxn,
    bool HasB1Bonus,
    decimal B1BonusPercentage,
    decimal AuthorizedOverheadExpensesMxn,
    DateTime ValidFromUtc,
    DateTime? ValidUntilUtc,
    bool IsActive,
    string TermsSummary
);

public record CreateCommercialAgreementPricingRequest(
    string AgreementFolio,
    int ClientBeneficiaryId,
    string ClientName,
    string RouteDescription,
    string PricingScheme,
    decimal AgreedBaseRateMxn,
    bool HasB1Bonus,
    decimal B1BonusPercentage,
    decimal AuthorizedOverheadExpensesMxn,
    string TermsSummary
);

public record DirectPaymentAgreementDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int ClientBeneficiaryId,
    string ClientName,
    string PayorEntityName,
    string PayorRfc,
    int PaymentTermsDays,
    decimal AuthorizedCreditLimitMxn,
    bool IsDirectSettlementEnabled,
    bool IsActive,
    string Notes
);

public record CreateDirectPaymentAgreementRequest(
    string AgreementFolio,
    int ClientBeneficiaryId,
    string ClientName,
    string PayorEntityName,
    string PayorRfc,
    int PaymentTermsDays,
    decimal AuthorizedCreditLimitMxn,
    string Notes
);

public record LogisticsProjectDto(
    int Id,
    int CompanyId,
    string ProjectCode,
    string Name,
    int ClientBeneficiaryId,
    string ClientName,
    DateTime StartDateUtc,
    DateTime? TargetCompletionDateUtc,
    decimal AllocatedBudgetMxn,
    string ProjectStatus,
    string ProjectManagerName,
    string Description
);

public record CreateLogisticsProjectRequest(
    string ProjectCode,
    string Name,
    int ClientBeneficiaryId,
    string ClientName,
    DateTime StartDateUtc,
    DateTime? TargetCompletionDateUtc,
    decimal AllocatedBudgetMxn,
    string ProjectManagerName,
    string Description
);

public record DistributionPlacementOrderDto(
    int Id,
    int CompanyId,
    string PlacementFolio,
    int DealerId,
    int OrderId,
    string OrderFolio,
    int VehicleId,
    string VehiclePlate,
    DateTime PlacedDateUtc,
    string PlacementStatus,
    string AssignedDispatcher,
    string Notes
);

public record CreateDistributionPlacementOrderRequest(
    int DealerId,
    int OrderId,
    string OrderFolio,
    int VehicleId,
    string VehiclePlate,
    string AssignedDispatcher,
    string Notes
);
