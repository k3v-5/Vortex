using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.DistributionNetwork.Dtos;

public record DistributionCenterDto(
    int Id,
    int CompanyId,
    string Code,
    string CommercialName,
    string LegalName,
    string TaxId,
    string ForeignTaxId,
    string FiscalResidence,
    string FacilityType,
    string BrandManufacturer,
    string Zone,
    bool IsActive,
    bool IsBorderCrossing,
    bool IsSeaport,
    bool IsWarehouse,
    bool RequiresSatCartaPorteValidation,
    DateTime CreatedAtUtc
);

public record DistributionFacilityAddressDto(
    int Id,
    int CompanyId,
    int DistributionCenterId,
    string StreetAndNumber,
    string ExteriorNumber,
    string InteriorNumber,
    string Neighborhood,
    string ZipCode,
    string City,
    string State,
    string Country,
    string Municipality,
    decimal Latitude,
    decimal Longitude,
    decimal GeofenceRadiusMeters,
    bool ValidateDeliveryCoordinates,
    double CoordinateToleranceMeters
);

public record DistributionOperatingScheduleDto(
    int Id,
    int CompanyId,
    int DistributionCenterId,
    string ReceptionHours,
    string ContactPerson,
    string PhoneNumber,
    string ManagerEmail,
    string SecondaryEmail,
    bool NotificationAlertsEnabled,
    bool AutomaticDocDeliveryEnabled,
    string Remarks
);

public record DistributionClientAssignmentDto(
    int Id,
    int CompanyId,
    int DistributionCenterId,
    int ClientId,
    string ClientCode,
    string ClientName,
    string AgreementCode,
    string GroupingCode,
    bool IsActive
);

public record DistributionSlaAgreementDto(
    int Id,
    int CompanyId,
    int DistributionCenterId,
    string AgreementFolio,
    string ServiceLevelName,
    int MaxUnloadingWindowMinutes,
    int MaxDamageClaimHours,
    bool StrictCoordinateValidation,
    bool RequiresSatCartaPorteValidation,
    bool IsActive
);

public record DistributionPortalUserDto(
    int Id,
    int CompanyId,
    int DistributionCenterId,
    string Username,
    string Email,
    string FullName,
    string Role,
    bool IsPortalAccessEnabled,
    DateTime? LastAccessUtc,
    bool IsActive
);

public record DistributionSummaryDto(
    int TotalFacilities,
    int ActiveDealers,
    int ActiveCedis,
    int SeaportsAndBorderCrossings,
    int TotalClientAssignments,
    int SlaAgreementsConfigured,
    int PortalUsersActive
);

public record DistributionFacilityDetailDto(
    DistributionCenterDto Center,
    DistributionFacilityAddressDto? Address,
    DistributionOperatingScheduleDto? Schedule,
    List<DistributionClientAssignmentDto> ClientAssignments,
    List<DistributionSlaAgreementDto> SlaAgreements,
    List<DistributionPortalUserDto> PortalUsers
);

public record CreateOrUpdateDistributionCenterPayload(
    string Code,
    string CommercialName,
    string LegalName,
    string TaxId,
    string ForeignTaxId,
    string FiscalResidence,
    int FacilityType,
    string BrandManufacturer,
    string Zone,
    bool IsActive,
    bool IsBorderCrossing,
    bool IsSeaport,
    bool IsWarehouse,
    bool RequiresSatCartaPorteValidation
);

public record ConfigureFacilityAddressPayload(
    string StreetAndNumber,
    string ExteriorNumber,
    string InteriorNumber,
    string Neighborhood,
    string ZipCode,
    string City,
    string State,
    string Country,
    string Municipality,
    decimal Latitude,
    decimal Longitude,
    decimal GeofenceRadiusMeters,
    bool ValidateDeliveryCoordinates,
    double CoordinateToleranceMeters
);

public record ConfigureOperatingSchedulePayload(
    string ReceptionHours,
    string ContactPerson,
    string PhoneNumber,
    string ManagerEmail,
    string SecondaryEmail,
    bool NotificationAlertsEnabled,
    bool AutomaticDocDeliveryEnabled,
    string Remarks
);

public record AssignClientPayload(
    int ClientId,
    string ClientCode,
    string ClientName,
    string AgreementCode,
    string GroupingCode
);

public record ConfigureSlaAgreementPayload(
    string AgreementFolio,
    string ServiceLevelName,
    int MaxUnloadingWindowMinutes,
    int MaxDamageClaimHours,
    bool StrictCoordinateValidation,
    bool RequiresSatCartaPorteValidation
);

public record RegisterPortalUserPayload(
    string Username,
    string Email,
    string FullName,
    string Role
);

public record ProximityValidationRequest(
    int DistributionCenterId,
    decimal DeliveryLatitude,
    decimal DeliveryLongitude
);

public record ProximityValidationResult(
    bool IsWithinGeofence,
    double DistanceMeters,
    double AllowedToleranceMeters,
    string FacilityName,
    string Message
);
