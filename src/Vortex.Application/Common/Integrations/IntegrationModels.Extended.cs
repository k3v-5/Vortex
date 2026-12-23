namespace Vortex.Application.Common.Integrations;

// ---------------------------------------------------------------------------
// 5. EDI / Customer Portals (HyundaiEdi / X12_204 / X12_214 / Edifact)
// ---------------------------------------------------------------------------
public sealed record EdiOutboundDispatchRequest(
    int CompanyId,
    string TradingPartnerCode,
    string TransactionSet,
    string ControlNumber,
    string? ShipmentReference,
    IReadOnlyList<string> VinsOrItems,
    string? RawPayload = null,
    string? Provider = null);

public sealed record EdiOutboundDispatchResult(
    string BatchId,
    string Status,
    string TransactionSet,
    string GeneratedPayload,
    DateTime DispatchedAtUtc,
    string Provider);

public sealed record EdiInboundParseRequest(
    int CompanyId,
    string TradingPartnerCode,
    string TransactionSet,
    string RawPayload,
    string? Provider = null);

public sealed record EdiParsedSegmentDto(
    string SegmentId,
    string ReferenceId,
    string StatusCode,
    string Description,
    DateTime EventTimestampUtc);

public sealed record EdiInboundParseResult(
    string BatchId,
    string TransactionSet,
    bool IsSchemaValid,
    int SegmentsParsed,
    IReadOnlyList<EdiParsedSegmentDto> Segments,
    string Provider);

public sealed record EdiBatchStatusDto(
    string BatchId,
    string Status,
    string TradingPartnerCode,
    string TransactionSet,
    int AcceptedCount,
    int RejectedCount,
    DateTime LastUpdatedAtUtc);

// ---------------------------------------------------------------------------
// 6. Maps / Routing / Tolls (Osrm / MappirSct / GoogleMaps)
// ---------------------------------------------------------------------------
public sealed record MapsWaypointDto(
    double Latitude,
    double Longitude,
    string? Label = null);

public sealed record MapsRouteRequest(
    int CompanyId,
    MapsWaypointDto Origin,
    MapsWaypointDto Destination,
    IReadOnlyList<MapsWaypointDto>? Waypoints = null,
    string VehicleClass = "T3S2",
    int Axles = 5,
    bool AvoidTolls = false,
    string? Provider = null);

public sealed record MapsRouteResult(
    double DistanceKm,
    double EstimatedDurationMinutes,
    decimal EstimatedTollCostMxn,
    string Polyline,
    IReadOnlyList<string> HighwayCorridors,
    string Provider);

public sealed record MapsReverseGeocodeRequest(
    int CompanyId,
    double Latitude,
    double Longitude,
    string? Provider = null);

public sealed record MapsReverseGeocodeResult(
    double Latitude,
    double Longitude,
    string FormattedAddress,
    string Municipality,
    string State,
    string PostalCode,
    string CountryCode,
    string Provider);

public sealed record MapsTollEstimateRequest(
    int CompanyId,
    MapsWaypointDto Origin,
    MapsWaypointDto Destination,
    string VehicleClass = "T3S2",
    int Axles = 5,
    string? Provider = null);

public sealed record MapsTollBoothEstimateDto(
    string TollBoothCode,
    string Name,
    decimal TariffMxn,
    string HighwayName);

public sealed record MapsTollEstimateResult(
    decimal TotalTollCostMxn,
    int BoothCount,
    IReadOnlyList<MapsTollBoothEstimateDto> Booths,
    string Provider);

// ---------------------------------------------------------------------------
// 7. Instant Messaging (WhatsAppCloud / TwilioSms)
// ---------------------------------------------------------------------------
public sealed record WhatsAppSendRequest(
    int CompanyId,
    string RecipientOrGroupId,
    string MessageText,
    string? TemplateName = null,
    IReadOnlyDictionary<string, string>? TemplateParameters = null,
    string? Provider = null);

public sealed record SmsSendRequest(
    int CompanyId,
    string PhoneNumberE164,
    string MessageText,
    string? SenderId = null,
    string? Provider = null);

public sealed record MessagingDispatchResult(
    string MessageId,
    string Channel,
    string Status,
    string Recipient,
    DateTime QueuedAtUtc,
    string Provider);

public sealed record MessagingDeliveryStatusDto(
    string MessageId,
    string Channel,
    string Status,
    DateTime UpdatedAtUtc,
    string? FailureReason = null);
