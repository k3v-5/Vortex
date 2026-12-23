using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// Sub-lot D-01.168 DTOs (PARITY_MATRIX L890-L895)
// =================================================================================================

// L890: brwMapaDistribuidores.aspx
public record DealerNetworkGeoMapLegacyDto(
    int Id,
    int CompanyId,
    string DealerCode,
    string DealerName,
    string CityName,
    decimal Latitude,
    decimal Longitude);

public record UpsertDealerNetworkGeoMapLegacyRequest(
    int CompanyId,
    string DealerCode,
    string DealerName,
    string CityName,
    decimal? Latitude,
    decimal? Longitude,
    string User);

// L891: brwMapaLocalidades.aspx
public record LocalityGeoMapLegacyDto(
    int Id,
    int CompanyId,
    string LocalityCode,
    string Name,
    string State,
    string PostalCode,
    string HubType,
    decimal Latitude,
    decimal Longitude,
    bool HasGeofence,
    bool IsActive);

public record UpsertLocalityGeoMapLegacyRequest(
    int CompanyId,
    string LocalityCode,
    string Name,
    string State,
    string PostalCode,
    string HubType,
    decimal? Latitude,
    decimal? Longitude,
    bool HasGeofence,
    bool IsActive,
    string User);

// L892: brwMasterDetalleRuta2.aspx
public record PreBitacoraRouteSegmentLegacyDto(
    int Id,
    int CompanyId,
    int PreBitacoraId,
    int SegmentId,
    string SegmentCode,
    string OriginLocalityName,
    string DestinationLocalityName,
    string MovementType,
    decimal DistanceKm,
    decimal TotalTollAmount,
    decimal CashTollAmount,
    decimal AgreementTollAmount,
    bool IsCriticalRoute,
    int SequenceOrder);

public record PreBitacoraRouteSummaryLegacyDto(
    int PreBitacoraId,
    int SegmentCount,
    decimal TotalDistanceKm,
    decimal TotalTollAmount,
    decimal CashTollAmount,
    decimal AgreementTollAmount,
    List<PreBitacoraRouteSegmentLegacyDto> Segments);

public record AddPreBitacoraRouteSegmentLegacyRequest(
    int CompanyId,
    int PreBitacoraId,
    int SegmentId,
    string SegmentCode,
    string OriginLocalityName,
    string DestinationLocalityName,
    string MovementType,
    decimal DistanceKm,
    decimal TotalTollAmount,
    decimal AgreementTollAmount,
    bool IsCriticalRoute,
    string User);

public record RegeneratePreBitacoraRouteLegacyRequest(
    int CompanyId,
    int PreBitacoraId,
    string User,
    List<AddPreBitacoraRouteSegmentLegacyRequest> SuggestedSegments);

// L893: brwMasterPickFerri.aspx
public record PreBitacoraFerryTicketLegacyDto(
    int Id,
    int CompanyId,
    int PreBitacoraId,
    string TripReference,
    string FerryTicketCode,
    string Observations,
    string RegisteredByUser);

public record SavePreBitacoraFerryTicketLegacyRequest(
    int CompanyId,
    int PreBitacoraId,
    string TripReference,
    string FerryTicketCode,
    string Observations,
    string User);

// L894: brwmetadatossat_comprobantes.aspx
public record SatDownloadedVoucherMetadataLegacyDto(
    int Id,
    int CompanyId,
    string Uuid,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    DateTime IssueDateUtc,
    decimal TotalAmount,
    string VoucherType,
    string SatStatus,
    DateTime? CancellationDateUtc);

public record SatDownloadedVoucherMetadataSummaryLegacyDto(
    int TotalCount,
    decimal VigenteTotalAmount,
    decimal CancelledTotalAmount,
    List<SatDownloadedVoucherMetadataLegacyDto> Items);

public record UpsertSatDownloadedVoucherMetadataLegacyRequest(
    int CompanyId,
    string Uuid,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    DateTime IssueDateUtc,
    decimal TotalAmount,
    string VoucherType,
    string SatStatus,
    DateTime? CancellationDateUtc,
    string User);

// L895: brwMetricasKPI.aspx
public record ExecutiveKpiMetricTargetLegacyDto(
    int Id,
    int CompanyId,
    string Concept,
    int TargetYear,
    int TargetMonth,
    decimal TargetGoal,
    int NaturalDays,
    int BusinessDays,
    string UpdatedByUser);

public record ExecutiveKpiMetricCatalogResponseLegacyDto(
    List<int> AvailableYears,
    List<ExecutiveKpiMetricTargetLegacyDto> Items);

public record SaveExecutiveKpiMetricTargetLegacyRequest(
    int Id,
    int CompanyId,
    string Concept,
    int TargetYear,
    int TargetMonth,
    decimal TargetGoal,
    int NaturalDays,
    int BusinessDays,
    string User);
