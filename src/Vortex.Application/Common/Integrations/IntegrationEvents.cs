namespace Vortex.Application.Common.Integrations;

/// <summary>
/// Evento emitido al recibir un ping de telemetría GPS/ECM/AVL desde un microservicio o proveedor externo.
/// </summary>
public sealed record TelemetryPingReceivedEvent(
    int CompanyId,
    string UnitCode,
    string Provider,
    double Latitude,
    double Longitude,
    double SpeedKmh,
    string? AlertCode,
    DateTime FixTimestampUtc,
    string CorrelationId);

/// <summary>
/// Evento emitido al sincronizar un cruce de caseta / Tag (IAVE, TeleVía, PASE, Capufe).
/// </summary>
public sealed record TollCrossingSyncedEvent(
    int CompanyId,
    string ExternalCrossingId,
    string TagNumber,
    string Provider,
    string TollBoothCode,
    decimal AmountMxn,
    DateTime CrossingTimestampUtc,
    string CorrelationId);

/// <summary>
/// Evento emitido al actualizar o confirmar una dispersión o verificación SPEI / Banxico CEP.
/// </summary>
public sealed record SpeiDisbursementUpdatedEvent(
    int CompanyId,
    string TrackingKey,
    string ReferenceCode,
    string Status,
    decimal AmountMxn,
    string Provider,
    DateTime UpdatedAtUtc,
    string CorrelationId);

/// <summary>
/// Evento emitido al despachar o procesar una transacción EDI (Hyundai, X12 204/214, EDIFACT).
/// </summary>
public sealed record EdiTransactionProcessedEvent(
    int CompanyId,
    string BatchId,
    string TradingPartnerCode,
    string TransactionSet,
    string Direction,
    string Status,
    int ItemCount,
    DateTime ProcessedAtUtc,
    string CorrelationId);
