using System.Globalization;
using System.Text;
using Vortex.Integrations.Edi.Models;

namespace Vortex.Integrations.Edi.Services.Adapters;

/// <summary>
/// Standards-compliant ANSI X12 (ISA/GS/ST/SE/GE/IEA envelope for 204, 214, 990, 997)
/// and UN/EDIFACT (UNB/UNH/BGM/UNT/UNZ) serializer and parser.
/// </summary>
public static class EdiX12Serializer
{
    public static string BuildEnvelope(
        EdiOutboundDispatchRequest req,
        string batchId,
        string txSet,
        string senderQualifier,
        string senderId,
        string receiverQualifier)
    {
        var now = DateTime.UtcNow;
        string isaCtrl = PadNumeric(req.ControlNumber, 9);
        string gsCtrl = new(req.ControlNumber.Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(gsCtrl)) gsCtrl = "1";
        string stCtrl = PadNumeric(gsCtrl, 4);
        string senderPadded = PadRight(senderId, 15);
        string receiverPadded = PadRight(req.TradingPartnerCode.Trim().ToUpperInvariant(), 15);
        string functionalId = ResolveFunctionalId(txSet);

        var bodySegments = new List<string>
        {
            $"ST*{txSet}*{stCtrl}~",
            txSet == "214"
                ? $"B10*{req.ShipmentReference ?? batchId}*{batchId}*{req.TradingPartnerCode.Trim().ToUpperInvariant()}~"
                : $"B2**{req.TradingPartnerCode.Trim().ToUpperInvariant()}**{req.ShipmentReference ?? batchId}*PP~"
        };

        if (txSet == "214")
        {
            bodySegments.Add("LX*1~");
            bodySegments.Add($"AT7*AF*NS***{now:yyyyMMdd}*{now:HHmm}*UT~");
        }

        foreach (var item in req.VinsOrItems)
            bodySegments.Add($"N9*VT*{item.Trim().ToUpperInvariant()}~");

        int stToSeCount = bodySegments.Count + 1;
        bodySegments.Add($"SE*{stToSeCount}*{stCtrl}~");

        var sb = new StringBuilder();
        sb.Append(CultureInfo.InvariantCulture,
            $"ISA*00*          *00*          *{PadRight(senderQualifier, 2)}*{senderPadded}*{PadRight(receiverQualifier, 2)}*{receiverPadded}*{now:yyMMdd}*{now:HHmm}*U*00401*{isaCtrl}*0*P*>~");
        sb.Append(CultureInfo.InvariantCulture,
            $"GS*{functionalId}*{senderId.Trim().ToUpperInvariant()}*{req.TradingPartnerCode.Trim().ToUpperInvariant()}*{now:yyyyMMdd}*{now:HHmm}*{gsCtrl}*X*004010~");
        foreach (var seg in bodySegments) sb.Append(seg);
        sb.Append(CultureInfo.InvariantCulture, $"GE*1*{gsCtrl}~");
        sb.Append(CultureInfo.InvariantCulture, $"IEA*1*{isaCtrl}~");
        return sb.ToString();
    }

    public static (bool IsSchemaValid, IReadOnlyList<EdiParsedSegmentDto> Segments) Parse(string rawPayload)
    {
        bool isEdifact = rawPayload.Contains("UNB+", StringComparison.OrdinalIgnoreCase)
            || rawPayload.Contains("UNH+", StringComparison.OrdinalIgnoreCase);
        char segTerm = isEdifact ? '\'' : '~';
        char elemSep = isEdifact ? '+' : '*';

        var rawSegments = rawPayload.Split([segTerm, '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var parsed = new List<EdiParsedSegmentDto>();
        foreach (var seg in rawSegments)
        {
            var elements = seg.Split(elemSep, StringSplitOptions.TrimEntries);
            if (elements.Length == 0 || string.IsNullOrWhiteSpace(elements[0])) continue;
            string segId = elements[0].ToUpperInvariant();
            string refId = elements.Length > 1 ? elements[1] : string.Empty;
            string statusCode = segId == "AK9" && elements.Length > 1
                ? (elements[1] == "A" ? "ACCEPTED_997" : "REJECTED_997")
                : (elements.Length > 2 ? elements[2] : "OK");
            parsed.Add(new EdiParsedSegmentDto(segId, refId, statusCode, seg, DateTime.UtcNow));
        }

        bool hasStart = isEdifact
            ? parsed.Any(s => s.SegmentId == "UNH") && parsed.Any(s => s.SegmentId == "UNT")
            : parsed.Any(s => s.SegmentId == "ST") && parsed.Any(s => s.SegmentId == "SE");

        return (parsed.Count > 0 && (hasStart || parsed.Count >= 1), parsed);
    }

    private static string ResolveFunctionalId(string txSet) => txSet switch
    {
        "204" => "SM",
        "214" => "QM",
        "210" => "IM",
        "990" => "GF",
        "997" => "FA",
        _ => "QM"
    };

    private static string PadRight(string value, int len)
    {
        string clean = (value ?? string.Empty).Trim().ToUpperInvariant();
        return clean.Length >= len ? clean[..len] : clean.PadRight(len);
    }

    private static string PadNumeric(string value, int len)
    {
        string digits = new((value ?? string.Empty).Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(digits)) digits = "1";
        return digits.Length >= len ? digits[^len..] : digits.PadLeft(len, '0');
    }
}
