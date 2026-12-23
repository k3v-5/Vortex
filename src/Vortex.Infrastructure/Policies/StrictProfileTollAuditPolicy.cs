using System;
using System.Text.RegularExpressions;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileTollAuditPolicy : ITollAuditPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName { get; set; } = "Política Corporativa Seguridad & OEA de Auditoría de Peajes";

    private static readonly Regex UuidRegex = new(
        @"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$",
        RegexOptions.Compiled);

    public bool RequiresGpsWindowVerification { get; set; } = true;
    public int GpsToleranceMinutes { get; set; } = 15;
    public decimal CentavosTolerance { get; set; } = 0.00m;
    public bool RequiresStrictUuidSat { get; set; } = true;

    public Result<bool> ValidateCrossing(TollCrossingEvent crossing, ElectronicTollBooth? booth, int authorizedAxles)
    {
        if (crossing == null)
            return Result<bool>.Failure("El evento de cruce de caseta no puede ser nulo.");

        if (string.IsNullOrWhiteSpace(crossing.TagNumber))
            return Result<bool>.Failure("Regla Inviolable Seguridad: El identificador electrónico del TAG es mandatorio.");

        if (string.IsNullOrWhiteSpace(crossing.EconomicNumber))
            return Result<bool>.Failure("Regla Inviolable Seguridad: El número económico del tractocamión es obligatorio.");

        if (crossing.CrossingDateTimeUtc == default)
            return Result<bool>.Failure("Regla Inviolable Seguridad: La estampa de tiempo del cruce provista por la concesionaria es mandatoria.");

        if (crossing.ChargedAmount <= 0)
            return Result<bool>.Failure("Regla Inviolable Seguridad: El importe de peaje cobrado debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(crossing.TripFolio))
            return Result<bool>.Failure("Regla Inviolable Seguridad: El cruce de peaje debe estar asociado a una carta de porte o viaje de tráfico activo.");

        return Result<bool>.Success(true);
    }

    public Result<TollDiscrepancyAudit?> AuditCrossingDiscrepancy(TollCrossingEvent crossing, ElectronicTollBooth? booth, int authorizedAxles)
    {
        if (crossing == null)
            return Result<TollDiscrepancyAudit?>.Failure("El evento de cruce no puede ser nulo.");

        decimal expectedRate = GetExpectedRate(booth, authorizedAxles);
        crossing.ExpectedAmount = expectedRate > 0 ? expectedRate : crossing.ChargedAmount;
        crossing.DifferenceAmount = crossing.ChargedAmount - crossing.ExpectedAmount;

        if (booth == null || crossing.GpsVerificationStatus == GpsVerificationStatus.RouteDeviation)
        {
            var audit = new TollDiscrepancyAudit
            {
                CompanyId = crossing.CompanyId,
                CrossingEventId = crossing.Id,
                CrossingFolio = crossing.CrossingFolio,
                DiscrepancyType = TollDiscrepancyType.UnauthorizedBooth,
                ExpectedValue = "Corredor Autorizado Seguridad",
                BilledValue = crossing.BoothName,
                FinancialImpact = crossing.ChargedAmount,
                OperatorId = crossing.DriverId,
                OperatorName = crossing.DriverName,
                Resolution = TollDiscrepancyResolution.OperatorDeduction,
                Notes = $"Regla Inviolable Seguridad: Caseta fuera de corredor logístico autorizado. Se programa descuento del 100% (${crossing.ChargedAmount:N2}) en liquidación de viaje."
            };
            return Result<TollDiscrepancyAudit?>.Success(audit);
        }

        if (!string.IsNullOrWhiteSpace(crossing.BilledAxleClass) &&
            !string.IsNullOrWhiteSpace(crossing.AuthorizedAxleClass) &&
            !crossing.BilledAxleClass.Equals(crossing.AuthorizedAxleClass, StringComparison.OrdinalIgnoreCase) &&
            crossing.DifferenceAmount > 0)
        {
            var audit = new TollDiscrepancyAudit
            {
                CompanyId = crossing.CompanyId,
                CrossingEventId = crossing.Id,
                CrossingFolio = crossing.CrossingFolio,
                DiscrepancyType = TollDiscrepancyType.AxleMismatch,
                ExpectedValue = crossing.AuthorizedAxleClass,
                BilledValue = crossing.BilledAxleClass,
                FinancialImpact = crossing.DifferenceAmount,
                OperatorId = crossing.DriverId,
                OperatorName = crossing.DriverName,
                Resolution = TollDiscrepancyResolution.OperatorDeduction,
                Notes = $"Regla Inviolable Seguridad: Discrepancia de configuración vehicular (Cobrado {crossing.BilledAxleClass} vs Autorizado {crossing.AuthorizedAxleClass}). Exceso de ${crossing.DifferenceAmount:N2} programado para deducción automática."
            };
            return Result<TollDiscrepancyAudit?>.Success(audit);
        }

        if (crossing.GpsVerificationStatus == GpsVerificationStatus.TimeDiscrepancy ||
            crossing.GpsVerificationStatus == GpsVerificationStatus.NotDetected)
        {
            var audit = new TollDiscrepancyAudit
            {
                CompanyId = crossing.CompanyId,
                CrossingEventId = crossing.Id,
                CrossingFolio = crossing.CrossingFolio,
                DiscrepancyType = TollDiscrepancyType.TimeDeviationGps,
                ExpectedValue = $"Telemetría GPS activa ±{GpsToleranceMinutes}m",
                BilledValue = crossing.GpsVerificationStatus.ToString(),
                FinancialImpact = crossing.ChargedAmount,
                OperatorId = crossing.DriverId,
                OperatorName = crossing.DriverName,
                Resolution = TollDiscrepancyResolution.Pending,
                Notes = $"Alerta Seguridad de Seguridad Patrimonial: Posible clonación de TAG o dispositivo desvinculado. GPS reporta desfase superior a {GpsToleranceMinutes} minutos."
            };
            return Result<TollDiscrepancyAudit?>.Success(audit);
        }

        return Result<TollDiscrepancyAudit?>.Success(null);
    }

    public Result<bool> ValidateConcessionaireStatementReconciliation(TollConcessionaireStatement statement, decimal calculatedTotal)
    {
        if (statement == null)
            return Result<bool>.Failure("El estado de cuenta de la concesionaria no puede ser nulo.");

        if (string.IsNullOrWhiteSpace(statement.InvoiceUuid) || !UuidRegex.IsMatch(statement.InvoiceUuid.Trim()))
        {
            return Result<bool>.Failure($"Regla Inviolable Seguridad: La conciliación de casetas exige un UUID fiscal del SAT válido de 36 caracteres emitido por el PAC. Folio recibido: '{statement.InvoiceUuid}'.");
        }

        decimal diff = Math.Abs(statement.TotalNetAmount - calculatedTotal);
        if (diff > CentavosTolerance)
        {
            return Result<bool>.Failure($"Regla Inviolable Seguridad: Cero tolerancia a desbalances en conciliación de casetas ($0.00). Desbalance detectado: ${diff:N2} (Factura: ${statement.TotalNetAmount:N2}, Calculado: ${calculatedTotal:N2}).");
        }

        return Result<bool>.Success(true);
    }

    private static decimal GetExpectedRate(ElectronicTollBooth? booth, int axles)
    {
        if (booth == null) return 0m;
        return axles switch
        {
            2 => booth.Rate2Axles,
            3 => booth.Rate3Axles,
            4 => booth.Rate4Axles,
            5 => booth.Rate5Axles,
            6 => booth.Rate6Axles,
            7 => booth.Rate7Axles,
            8 => booth.Rate8Axles,
            9 => booth.Rate9Axles,
            _ => booth.Rate5Axles
        };
    }
}
