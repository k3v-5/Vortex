using System.Globalization;
using System.Text;
using Vortex.Application.Common.Integrations;

namespace Vortex.Infrastructure.Integrations;

internal static class InProcessIntegrationSimulatorsPart2
{
    public static EdiOutboundDispatchResult SimulateEdiOutbound(EdiOutboundDispatchRequest request, string provider)
    {
        string batchId = $"EDI-{DateTime.UtcNow:yyyyMMddHHmmss}-{InProcessIntegrationSimulatorsPart1.ComputeStableHash(request.ControlNumber):X6}";
        string payload = !string.IsNullOrWhiteSpace(request.RawPayload)
            ? request.RawPayload
            : BuildX12Envelope(request, batchId);

        return new EdiOutboundDispatchResult(
            BatchId: batchId,
            Status: "DISPATCHED",
            TransactionSet: request.TransactionSet.Trim().ToUpperInvariant(),
            GeneratedPayload: payload,
            DispatchedAtUtc: DateTime.UtcNow,
            Provider: provider);
    }

    public static EdiInboundParseResult SimulateEdiInbound(EdiInboundParseRequest request, string provider)
    {
        string batchId = $"EDI-IN-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var rawSegments = request.RawPayload.Split(['~', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var parsed = new List<EdiParsedSegmentDto>();
        foreach (var seg in rawSegments)
        {
            var elements = seg.Split('*', StringSplitOptions.TrimEntries);
            if (elements.Length == 0 || string.IsNullOrWhiteSpace(elements[0]))
                continue;

            parsed.Add(new EdiParsedSegmentDto(
                SegmentId: elements[0],
                ReferenceId: elements.Length > 1 ? elements[1] : string.Empty,
                StatusCode: elements.Length > 2 ? elements[2] : "OK",
                Description: seg,
                EventTimestampUtc: DateTime.UtcNow));
        }

        bool isValid = parsed.Count > 0 && (parsed.Any(s => s.SegmentId is "ST" or "ISA" or "UNH" or "AT7" or "B2" or "LX") || parsed.Count >= 1);
        return new EdiInboundParseResult(
            BatchId: batchId,
            TransactionSet: request.TransactionSet.Trim().ToUpperInvariant(),
            IsSchemaValid: isValid,
            SegmentsParsed: parsed.Count,
            Segments: parsed,
            Provider: provider);
    }

    public static EdiBatchStatusDto SimulateEdiBatchStatus(string batchId)
    {
        return new EdiBatchStatusDto(
            BatchId: batchId.Trim(),
            Status: "ACKNOWLEDGED_997",
            TradingPartnerCode: "HYUNDAI_MX",
            TransactionSet: "214",
            AcceptedCount: 1,
            RejectedCount: 0,
            LastUpdatedAtUtc: DateTime.UtcNow);
    }

    public static MapsRouteResult SimulateMapsRoute(MapsRouteRequest request, string provider)
    {
        double km = ComputeRouteDistanceKm(request.Origin, request.Destination, request.Waypoints);
        double durationMinutes = Math.Round((km / 74.0) * 60.0, 1);
        decimal tollCost = request.AvoidTolls ? 0m : Math.Round((decimal)km * (1.85m + (request.Axles * 0.42m)), 2);

        return new MapsRouteResult(
            DistanceKm: Math.Round(km, 2),
            EstimatedDurationMinutes: durationMinutes,
            EstimatedTollCostMxn: tollCost,
            Polyline: $"{request.Origin.Latitude:F4},{request.Origin.Longitude:F4};{request.Destination.Latitude:F4},{request.Destination.Longitude:F4}",
            HighwayCorridors: request.AvoidTolls ? ["LIBRE-FEDERAL"] : ["MEX-57D", "MEX-45D"],
            Provider: provider);
    }

    public static MapsReverseGeocodeResult SimulateReverseGeocode(MapsReverseGeocodeRequest request, string provider)
    {
        return new MapsReverseGeocodeResult(
            Latitude: request.Latitude,
            Longitude: request.Longitude,
            FormattedAddress: $"Corredor Carretero Km 142 ({request.Latitude:F4}, {request.Longitude:F4})",
            Municipality: "El Marqués",
            State: "Querétaro",
            PostalCode: "76246",
            CountryCode: "MX",
            Provider: provider);
    }

    public static MapsTollEstimateResult SimulateMapsTolls(MapsTollEstimateRequest request, string provider)
    {
        double km = HaversineKm(request.Origin.Latitude, request.Origin.Longitude, request.Destination.Latitude, request.Destination.Longitude) * 1.18;
        decimal baseTariff = Math.Round((decimal)Math.Max(km, 40.0) * (0.95m + (request.Axles * 0.35m)), 2);
        decimal first = Math.Round(baseTariff * 0.52m, 2);
        decimal second = baseTariff - first;

        var booths = new List<MapsTollBoothEstimateDto>
        {
            new("CAP-01", "Caseta Troncal Norte", first, "MEX-57D"),
            new("CAP-02", "Caseta Libramiento", second, "MEX-57D")
        };

        return new MapsTollEstimateResult(baseTariff, booths.Count, booths, provider);
    }

    public static MessagingDispatchResult SimulateWhatsAppSend(WhatsAppSendRequest request, string provider)
    {
        string id = $"wamid.{Guid.NewGuid():N}";
        return new MessagingDispatchResult(id, "WHATSAPP", "QUEUED", request.RecipientOrGroupId.Trim(), DateTime.UtcNow, provider);
    }

    public static MessagingDispatchResult SimulateSmsSend(SmsSendRequest request, string provider)
    {
        string id = $"SM{Guid.NewGuid():N}"[..34];
        return new MessagingDispatchResult(id, "SMS", "QUEUED", request.PhoneNumberE164.Trim(), DateTime.UtcNow, provider);
    }

    public static MessagingDeliveryStatusDto SimulateMessageStatus(string messageId)
    {
        string channel = messageId.StartsWith("wamid.", StringComparison.OrdinalIgnoreCase) ? "WHATSAPP" : "SMS";
        return new MessagingDeliveryStatusDto(messageId.Trim(), channel, "DELIVERED", DateTime.UtcNow, null);
    }

    private static string BuildX12Envelope(EdiOutboundDispatchRequest request, string batchId)
    {
        var sb = new StringBuilder();
        sb.Append(CultureInfo.InvariantCulture, $"ST*{request.TransactionSet.Trim().ToUpperInvariant()}*{request.ControlNumber.Trim()}~");
        sb.Append(CultureInfo.InvariantCulture, $"B10*{request.ShipmentReference ?? batchId}*{request.TradingPartnerCode.Trim()}~");
        foreach (var item in request.VinsOrItems)
            sb.Append(CultureInfo.InvariantCulture, $"N9*VT*{item.Trim()}~");
        sb.Append(CultureInfo.InvariantCulture, $"SE*{request.VinsOrItems.Count + 3}*{request.ControlNumber.Trim()}~");
        return sb.ToString();
    }

    private static double ComputeRouteDistanceKm(MapsWaypointDto origin, MapsWaypointDto destination, IReadOnlyList<MapsWaypointDto>? waypoints)
    {
        var points = new List<MapsWaypointDto> { origin };
        if (waypoints is { Count: > 0 })
            points.AddRange(waypoints);
        points.Add(destination);

        double straightKm = 0;
        for (int i = 0; i < points.Count - 1; i++)
            straightKm += HaversineKm(points[i].Latitude, points[i].Longitude, points[i + 1].Latitude, points[i + 1].Longitude);

        return Math.Max(1.0, straightKm * 1.18);
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double EarthRadiusKm = 6371.0;
        double dLat = (lat2 - lat1) * Math.PI / 180.0;
        double dLon = (lon2 - lon1) * Math.PI / 180.0;
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return EarthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
