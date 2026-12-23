using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Vortex.Application.Common.Integrations;

namespace Vortex.Infrastructure.Integrations;

internal static class InProcessIntegrationSimulatorsPart1
{
    public static TelemetrySyncResult SimulateTelemetrySync(TelemetrySyncRequest request, string provider)
    {
        var unit = string.IsNullOrWhiteSpace(request.UnitCode) ? "TRK-101" : request.UnitCode.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;
        var seed = ComputeStableHash(unit);
        double lat = 19.4326 + ((seed % 600) / 100.0);
        double lon = -99.1332 - ((seed % 400) / 100.0);

        var positions = new List<TelemetryUnitPositionDto>
        {
            new(
                UnitCode: unit,
                Provider: provider,
                Latitude: Math.Round(lat, 6),
                Longitude: Math.Round(lon, 6),
                SpeedKmh: 78.5,
                HeadingDegrees: 315.0,
                OdometerKm: 184_250.4 + (seed % 500),
                FuelLevelPercent: 68.0,
                EngineRpm: 1420,
                CoolantTempC: 88.5,
                IgnitionOn: true,
                FixTimestampUtc: now,
                AlertCode: null)
        };

        return new TelemetrySyncResult(provider, request.CompanyId, now, positions);
    }

    public static TelemetryUnitPositionDto SimulateTelemetryUnitPosition(string unitCode, string provider)
    {
        var unit = unitCode.Trim().ToUpperInvariant();
        var seed = ComputeStableHash(unit);
        return new TelemetryUnitPositionDto(
            UnitCode: unit,
            Provider: provider,
            Latitude: Math.Round(20.5888 + ((seed % 200) / 100.0), 6),
            Longitude: Math.Round(-100.3899 - ((seed % 200) / 100.0), 6),
            SpeedKmh: 72.0,
            HeadingDegrees: 300.0,
            OdometerKm: 210_410.2 + (seed % 300),
            FuelLevelPercent: 74.5,
            EngineRpm: 1380,
            CoolantTempC: 87.0,
            IgnitionOn: true,
            FixTimestampUtc: DateTime.UtcNow,
            AlertCode: null);
    }

    public static TollCrossingsSyncResult SimulateTollCrossingsSync(TollCrossingsSyncRequest request, string provider)
    {
        var tag = string.IsNullOrWhiteSpace(request.TagNumber) ? "IMDM00123456" : request.TagNumber.Trim().ToUpperInvariant();
        var ts = request.FromUtc <= request.ToUtc ? request.ToUtc : DateTime.UtcNow;
        var crossings = new List<TollCrossingRecordDto>
        {
            new(
                ExternalCrossingId: $"TOLL-{ComputeStableHash(tag):X8}-01",
                TagNumber: tag,
                Provider: provider,
                TollBoothCode: "CAP-TEPOZ-01",
                TollBoothName: "Caseta Tepotzotlán",
                HighwayName: "México - Querétaro (MEX-57D)",
                AmountMxn: 412.00m,
                TaxMxn: 56.83m,
                Axles: 5,
                CrossingTimestampUtc: ts.AddMinutes(-90)),
            new(
                ExternalCrossingId: $"TOLL-{ComputeStableHash(tag):X8}-02",
                TagNumber: tag,
                Provider: provider,
                TollBoothCode: "CAP-PALM-02",
                TollBoothName: "Caseta Palmillas",
                HighwayName: "México - Querétaro (MEX-57D)",
                AmountMxn: 388.00m,
                TaxMxn: 53.52m,
                Axles: 5,
                CrossingTimestampUtc: ts.AddMinutes(-25))
        };

        decimal total = crossings.Sum(c => c.AmountMxn);
        return new TollCrossingsSyncResult(provider, request.CompanyId, DateTime.UtcNow, total, crossings);
    }

    public static TollDisputeResult SimulateTollDispute(TollDisputeRequest request, string provider)
    {
        var folio = $"DSP-{DateTime.UtcNow:yyyyMMdd}-{ComputeStableHash(request.ExternalCrossingId):X6}";
        return new TollDisputeResult(folio, "SUBMITTED", provider, DateTime.UtcNow);
    }

    public static TollTagBalanceDto SimulateTollTagBalance(string tagNumber, string provider)
    {
        return new TollTagBalanceDto(
            TagNumber: tagNumber.Trim().ToUpperInvariant(),
            Provider: provider,
            Status: "ACTIVE",
            BalanceMxn: 14_850.00m,
            CreditLimitMxn: 50_000.00m,
            CheckedAtUtc: DateTime.UtcNow);
    }

    public static SpeiCepVerifyResult SimulateSpeiCepVerify(SpeiCepVerifyRequest request, string provider)
    {
        string normalizedKey = request.TrackingKey.Trim();
        string digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{normalizedKey}|{request.AmountMxn:F2}"))).ToLowerInvariant();
        return new SpeiCepVerifyResult(
            IsValid: true,
            CepStatus: "LIQUIDADO",
            TrackingKey: normalizedKey,
            DigitalStamp: digest[..32],
            PaymentChain: $"||CEP|{request.OperationDate:yyyyMMdd}|{normalizedKey}|{request.AmountMxn:F2}||",
            CreditedAtUtc: DateTime.UtcNow,
            Provider: provider);
    }

    public static SpeiDisbursementResult SimulateSpeiDisbursement(SpeiDisbursementRequest request, string provider)
    {
        string trackingKey = $"VTX{DateTime.UtcNow:yyyyMMddHHmmss}{ComputeStableHash(request.ReferenceCode) % 10000:D4}";
        return new SpeiDisbursementResult(trackingKey, "ACCEPTED", provider, request.AmountMxn, DateTime.UtcNow);
    }

    public static BankStatementParseResult SimulateBankStatementParse(BankStatementParseRequest request)
    {
        var entries = new List<BankStatementEntryDto>();
        decimal balance = 0m;
        var lines = request.RawContent.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var line in lines)
        {
            var parts = line.Split(['|', ',', ';'], StringSplitOptions.TrimEntries);
            if (parts.Length < 4)
                continue;

            var date = DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsedDate)
                ? parsedDate
                : DateTime.UtcNow.Date;
            decimal credit = decimal.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var c) ? c : 0m;
            decimal debit = decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0m;
            balance += credit - debit;
            entries.Add(new BankStatementEntryDto(
                ValueDate: date,
                Reference: parts[1],
                Description: parts.Length > 4 ? parts[4] : "Movimiento bancario",
                CreditAmount: credit,
                DebitAmount: debit,
                RunningBalance: balance,
                TrackingKey: parts.Length > 5 ? parts[5] : null));
        }

        return new BankStatementParseResult(
            BankCode: request.BankCode.Trim().ToUpperInvariant(),
            AccountNumber: request.AccountNumber.Trim(),
            EntriesParsed: entries.Count,
            TotalCredits: entries.Sum(e => e.CreditAmount),
            TotalDebits: entries.Sum(e => e.DebitAmount),
            Entries: entries);
    }

    public static FuelTransactionsSyncResult SimulateFuelSync(FuelTransactionsSyncRequest request, string provider)
    {
        var card = string.IsNullOrWhiteSpace(request.CardNumber) ? "4915-0000-1122-3344" : request.CardNumber.Trim();
        var items = new List<FuelTransactionItemDto>
        {
            new(
                ExternalTransactionId: $"FUEL-{ComputeStableHash(card):X8}-01",
                CardNumber: card,
                Provider: provider,
                StationCode: "PEMEX-QRO-104",
                StationName: "Estación Parador Querétaro",
                FuelType: "DIESEL_ULS",
                Liters: 245.50m,
                UnitPriceMxn: 25.40m,
                TotalAmountMxn: 6_235.70m,
                OdometerKm: 184_500m,
                TransactionTimestampUtc: DateTime.UtcNow.AddHours(-2))
        };

        return new FuelTransactionsSyncResult(provider, request.CompanyId, items.Sum(i => i.Liters), items.Sum(i => i.TotalAmountMxn), items);
    }

    public static FuelCardAuthorizeResult SimulateFuelAuthorize(FuelCardAuthorizeRequest request, string provider)
    {
        string authCode = $"AUTH-{ComputeStableHash(request.CardNumber + request.UnitCode):X6}";
        return new FuelCardAuthorizeResult(
            AuthorizationCode: authCode,
            Approved: true,
            Status: "AUTHORIZED",
            AuthorizedLimitMxn: request.MaxAmountMxn,
            ExpiresAtUtc: DateTime.UtcNow.AddHours(4),
            Provider: provider);
    }

    public static FuelCardBalanceDto SimulateFuelBalance(string cardNumber, string provider)
    {
        return new FuelCardBalanceDto(
            CardNumber: cardNumber.Trim(),
            Provider: provider,
            Status: "ACTIVE",
            AvailableBalanceMxn: 32_500.00m,
            DailyLimitMxn: 45_000.00m,
            CheckedAtUtc: DateTime.UtcNow);
    }

    internal static uint ComputeStableHash(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToUInt32(bytes, 0);
    }
}
