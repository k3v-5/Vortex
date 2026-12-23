using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ShippingOrdersSpecialized.Dtos;

public record ShippingOrderPricingItemDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    string OrderFolio,
    int ChargeConceptId,
    string ChargeConceptCode,
    string ChargeConceptDescription,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxIvaPercentage,
    decimal TaxRetIva,
    decimal TaxRetIvaPercentage,
    decimal TotalAmount,
    string Currency,
    decimal ExchangeRate,
    string PricingStatus,
    string ModificationReason,
    bool IsSpecialB1Tariff,
    DateTime CreatedAtUtc
);

public record ShippingOrderPricingHistoryDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    int PricingItemId,
    decimal PreviousSubtotal,
    decimal NewSubtotal,
    decimal PreviousTotal,
    decimal NewTotal,
    decimal DeltaAmount,
    string ChangeReason,
    string AuthorizedBy,
    DateTime AuthorizationDateUtc,
    string AuthorizationStatus
);

public record ShippingOrderSpecializedProductDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    string ProductName,
    string SatProductCode,
    string TariffFraction,
    decimal Quantity,
    string UnitOfMeasure,
    decimal GrossWeightKg,
    decimal NetWeightKg,
    string PackagingType,
    bool IsHazardousMaterial,
    string HazardousMaterialCode,
    string CargoSector,
    CofeprisSanitarySectorDetailDto? CofeprisDetail,
    InternationalBondedCargoDetailDto? InternationalDetail,
    SpecializedTankerCargoDetailDto? TankerDetail
);

public record CofeprisSanitarySectorDetailDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    int ProductId,
    string SanitaryRegistrationNumber,
    string BatchNumber,
    DateTime ExpirationDate,
    decimal RequiredTemperatureMinC,
    decimal RequiredTemperatureMaxC,
    string PharmaceuticalForm,
    string IssuingLaboratory,
    bool RequiresArmedEscort
);

public record InternationalBondedCargoDetailDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    int ProductId,
    string CustomsDeclarationNumber,
    string CustomsOfficeCode,
    string CustomsBrokerPatent,
    string CustomsRegimeCode,
    string CountryOfOrigin,
    decimal DeclaredCustomsValueUsd,
    string UsCustomsManifestUuid
);

public record SpecializedTankerCargoDetailDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    int ProductId,
    string TankerType,
    int CompartmentCount,
    decimal VaporPressurePsi,
    string WashCertificateFolio,
    DateTime WashCertificateDateUtc,
    string WashingStationName,
    string DomeSecuritySeal1,
    string DischargeValveSecuritySeal,
    bool IsFoodGradeCertified
);

public record OrderPickupStopDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    int SequenceNumber,
    string FacilityName,
    string Address,
    string PostalCode,
    string City,
    string State,
    DateTime ScheduledPickupDateUtc,
    DateTime? ActualPickupDateUtc,
    string ContactPerson,
    string ContactPhone,
    string StopStatus,
    string Notes,
    List<OrderPickupProductItemDto> PickedUpProducts
);

public record OrderPickupProductItemDto(
    int Id,
    int PickupStopId,
    int ProductId,
    decimal PickedUpQuantity,
    decimal PickedUpWeightKg,
    string SealNumber,
    string ReceptionEvidenceFolio
);

public record PendingInvoicingOrderSummaryDto(
    int ShippingOrderId,
    string OrderFolio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string RouteName,
    DateTime DispatchDateUtc,
    decimal TotalPendingInvoicingAmount,
    string Currency,
    int PricingItemsCount,
    int ProductsCount,
    string OperationalStatus,
    bool HasSpecialB1Tariff
);

public record ShippingOrderPricingKpiSummaryDto(
    decimal TotalPendingInvoicingAmount,
    int TotalPendingOrdersCount,
    int SpecializedCofeprisOrdersCount,
    int InternationalBondedOrdersCount,
    int ChemicalTankerOrdersCount,
    int ModifiedPricingItemsCount
);

public record UpdateOrderPricingRequest(
    int ShippingOrderId,
    string OrderFolio,
    int ChargeConceptId,
    string ChargeConceptCode,
    string ChargeConceptDescription,
    decimal NewSubtotal,
    decimal TaxIvaPercentage,
    decimal TaxRetIvaPercentage,
    string Currency,
    string ModificationReason,
    bool IsSpecialB1Tariff,
    string AuthorizedBy
);

public record AddSpecializedProductRequest(
    int ShippingOrderId,
    string ProductName,
    string SatProductCode,
    string TariffFraction,
    decimal Quantity,
    string UnitOfMeasure,
    decimal GrossWeightKg,
    decimal NetWeightKg,
    string PackagingType,
    bool IsHazardousMaterial,
    string HazardousMaterialCode,
    string CargoSector
);

public record RegisterCofeprisDetailRequest(
    int ShippingOrderId,
    int ProductId,
    string SanitaryRegistrationNumber,
    string BatchNumber,
    DateTime ExpirationDate,
    decimal RequiredTemperatureMinC,
    decimal RequiredTemperatureMaxC,
    string PharmaceuticalForm,
    string IssuingLaboratory,
    bool RequiresArmedEscort
);

public record RegisterInternationalCargoRequest(
    int ShippingOrderId,
    int ProductId,
    string CustomsDeclarationNumber,
    string CustomsOfficeCode,
    string CustomsBrokerPatent,
    string CustomsRegimeCode,
    string CountryOfOrigin,
    decimal DeclaredCustomsValueUsd,
    string UsCustomsManifestUuid
);

public record RegisterTankerDetailRequest(
    int ShippingOrderId,
    int ProductId,
    string TankerType,
    int CompartmentCount,
    decimal VaporPressurePsi,
    string WashCertificateFolio,
    DateTime WashCertificateDateUtc,
    string WashingStationName,
    string DomeSecuritySeal1,
    string DischargeValveSecuritySeal,
    bool IsFoodGradeCertified
);

public record AddPickupStopRequest(
    int ShippingOrderId,
    int SequenceNumber,
    string FacilityName,
    string Address,
    string PostalCode,
    string City,
    string State,
    DateTime ScheduledPickupDateUtc,
    string ContactPerson,
    string ContactPhone,
    string Notes
);
