using System;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTollAuditPolicy : ITollAuditPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex Transportes - Política Estándar de Auditoría de Peajes y TAGs";

    public bool RequiresGpsWindowVerification => true;
    public int GpsToleranceMinutes => 30;
    public decimal CentavosTolerance => 5.00m;
    public bool RequiresStrictUuidSat => false;

    public Result<bool> ValidateCrossing(TollCrossingEvent crossing, ElectronicTollBooth? booth, int authorizedAxles)
    {
        if (crossing == null)
            return Result<bool>.Failure("El evento de cruce de caseta no puede ser nulo.");

        if (string.IsNullOrWhiteSpace(crossing.TagNumber))
            return Result<bool>.Failure("El número de TAG electrónico es obligatorio.");

        if (string.IsNullOrWhiteSpace(crossing.EconomicNumber))
            return Result<bool>.Failure("El número económico de la unidad es mandatorio.");

        if (crossing.CrossingDateTimeUtc == default)
            return Result<bool>.Failure("La fecha y hora del cruce reportada por la concesionaria es obligatoria.");

        if (crossing.ChargedAmount <= 0)
            return Result<bool>.Failure("El importe cobrado por la caseta debe ser mayor a cero.");

        return Result<bool>.Success(true);
    }

    public Result<TollDiscrepancyAudit?> AuditCrossingDiscrepancy(TollCrossingEvent crossing, ElectronicTollBooth? booth, int authorizedAxles)
    {
        if (crossing == null)
            return Result<TollDiscrepancyAudit?>.Failure("El evento de cruce no puede ser nulo.");

        decimal expectedRate = GetExpectedRate(booth, authorizedAxles);
        crossing.ExpectedAmount = expectedRate > 0 ? expectedRate : crossing.ChargedAmount;
        crossing.DifferenceAmount = crossing.ChargedAmount - crossing.ExpectedAmount;

        string authorizedClassStr = $"C{authorizedAxles}";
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
                Resolution = TollDiscrepancyResolution.Pending,
                Notes = $"Discrepancia de ejes detectada: Cobrado {crossing.BilledAxleClass} vs Autorizado {crossing.AuthorizedAxleClass}. Diferencia: ${crossing.DifferenceAmount:N2}."
            };
            return Result<TollDiscrepancyAudit?>.Success(audit);
        }

        if (booth == null || crossing.GpsVerificationStatus == GpsVerificationStatus.RouteDeviation)
        {
            var audit = new TollDiscrepancyAudit
            {
                CompanyId = crossing.CompanyId,
                CrossingEventId = crossing.Id,
                CrossingFolio = crossing.CrossingFolio,
                DiscrepancyType = TollDiscrepancyType.UnauthorizedBooth,
                ExpectedValue = "Ruta Autorizada",
                BilledValue = crossing.BoothName,
                FinancialImpact = crossing.ChargedAmount,
                OperatorId = crossing.DriverId,
                OperatorName = crossing.DriverName,
                Resolution = TollDiscrepancyResolution.Pending,
                Notes = $"Cruce en caseta no programada en bitácora de ruta: {crossing.BoothName}. Impacto total: ${crossing.ChargedAmount:N2}."
            };
            return Result<TollDiscrepancyAudit?>.Success(audit);
        }

        if (crossing.GpsVerificationStatus == GpsVerificationStatus.TimeDiscrepancy)
        {
            var audit = new TollDiscrepancyAudit
            {
                CompanyId = crossing.CompanyId,
                CrossingEventId = crossing.Id,
                CrossingFolio = crossing.CrossingFolio,
                DiscrepancyType = TollDiscrepancyType.TimeDeviationGps,
                ExpectedValue = $"Ventana GPS ±{GpsToleranceMinutes}m",
                BilledValue = crossing.CrossingDateTimeUtc.ToString("HH:mm:ss"),
                FinancialImpact = 0m,
                OperatorId = crossing.DriverId,
                OperatorName = crossing.DriverName,
                Resolution = TollDiscrepancyResolution.Pending,
                Notes = $"Desfase de tiempo GPS mayor a {GpsToleranceMinutes} minutos respecto al cruce reportado por concesionaria."
            };
            return Result<TollDiscrepancyAudit?>.Success(audit);
        }

        return Result<TollDiscrepancyAudit?>.Success(null);
    }

    public Result<bool> ValidateConcessionaireStatementReconciliation(TollConcessionaireStatement statement, decimal calculatedTotal)
    {
        if (statement == null)
            return Result<bool>.Failure("El estado de cuenta de la concesionaria no puede ser nulo.");

        decimal diff = Math.Abs(statement.TotalNetAmount - calculatedTotal);
        if (diff > CentavosTolerance)
        {
            return Result<bool>.Failure($"Diferencia de conciliación de ${diff:N2} excede el margen de tolerancia permitido (${CentavosTolerance:N2}). Factura: ${statement.TotalNetAmount:N2}, Calculado: ${calculatedTotal:N2}.");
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
