using System;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Common.Security;

namespace Vortex.Domain.Policies;

public interface IFuelDieselAuditPolicy
{
    decimal MaxLitersWithoutDualApproval { get; }
    decimal AllowedEcmVariancePercentage { get; }
    decimal AllowedInvoiceVarianceMxn { get; }
    bool RequiresStrictStationGeofence { get; }

    Result<bool> ValidateVoucherApproval(decimal requestedLiters, bool dualApprovalGranted);
    Result<string> ValidateStationGeofence(double? stationLat, double? stationLng, double currentLat, double currentLng);
    FuelPerformanceAuditResult AuditEcmPerformance(decimal targetKmPerLiter, decimal measuredKmPerLiter, decimal totalDistanceKm, decimal dispensedLiters);
    Result<bool> ValidateInvoiceReconciliation(decimal dispensedAmount, decimal invoicedAmount);
    string GenerateDispensationDigitalSeal(string voucherFolio, string tractorPlate, string driverLicense, decimal dispensedLiters, long odometer, decimal calculatedKml, DateTime dispensedAtUtc, int companyId);
}

public record FuelPerformanceAuditResult(
    decimal VariancePercentage,
    bool AnomalyDetected,
    string Classification,
    decimal EstimatedTheftLiters,
    string AssessmentSummary);

public class DefaultFuelDieselAuditPolicy : IFuelDieselAuditPolicy
{
    public decimal MaxLitersWithoutDualApproval => 800.0m;
    public decimal AllowedEcmVariancePercentage => 5.0m;
    public decimal AllowedInvoiceVarianceMxn => 50.0m;
    public bool RequiresStrictStationGeofence => false;

    public Result<bool> ValidateVoucherApproval(decimal requestedLiters, bool dualApprovalGranted)
    {
        if (requestedLiters <= 0)
        {
            return Result<bool>.Failure("El volumen de combustible solicitado debe ser mayor a cero.");
        }

        if (requestedLiters > MaxLitersWithoutDualApproval && !dualApprovalGranted)
        {
            return Result<bool>.Failure($"Cargas superiores a {MaxLitersWithoutDualApproval:N0} Litros exigen autorización dual de Jefatura de Tráfico.");
        }

        return Result<bool>.Success(true);
    }

    public Result<string> ValidateStationGeofence(double? stationLat, double? stationLng, double currentLat, double currentLng)
    {
        if (!stationLat.HasValue || !stationLng.HasValue)
        {
            return Result<string>.Success("Geocerca no parametrizada para la estación; se permite carga con advertencia.");
        }

        var distanceKm = CalculateDistanceKm(stationLat.Value, stationLng.Value, currentLat, currentLng);
        if (distanceKm > 1.5)
        {
            return Result<string>.Success($"Advertencia: Carga a {distanceKm:F2} km de la estación registrada; se admite bajo revisión preventiva.");
        }

        return Result<string>.Success("Ubicación dentro de la geocerca admisible.");
    }

    public FuelPerformanceAuditResult AuditEcmPerformance(decimal targetKmPerLiter, decimal measuredKmPerLiter, decimal totalDistanceKm, decimal dispensedLiters)
    {
        if (targetKmPerLiter <= 0)
        {
            return new FuelPerformanceAuditResult(0m, false, "NORMAL", 0m, "Sin meta de rendimiento configurada.");
        }

        var variance = ((measuredKmPerLiter - targetKmPerLiter) / targetKmPerLiter) * 100m;

        if (variance >= -AllowedEcmVariancePercentage)
        {
            return new FuelPerformanceAuditResult(
                VariancePercentage: Math.Round(variance, 2),
                AnomalyDetected: false,
                Classification: "NORMAL",
                EstimatedTheftLiters: 0m,
                AssessmentSummary: $"Rendimiento dentro de tolerancia operativa ({measuredKmPerLiter:F2} km/L vs meta {targetKmPerLiter:F2} km/L)."
            );
        }

        var expectedLiters = totalDistanceKm > 0 ? totalDistanceKm / targetKmPerLiter : dispensedLiters;
        var diffLiters = Math.Max(0m, dispensedLiters - expectedLiters);

        if (variance < -15.0m)
        {
            return new FuelPerformanceAuditResult(
                VariancePercentage: Math.Round(variance, 2),
                AnomalyDetected: true,
                Classification: "ALERTA_CRITICA_ORDENA",
                EstimatedTheftLiters: Math.Round(diffLiters, 2),
                AssessmentSummary: $"Desviación severa de {variance:F2}%. Posible ordeña o fuga mecánica estimada en {diffLiters:F2} Litros."
            );
        }

        return new FuelPerformanceAuditResult(
            VariancePercentage: Math.Round(variance, 2),
            AnomalyDetected: true,
            Classification: "SOBRECONSUMO_MECANICO",
            EstimatedTheftLiters: Math.Round(diffLiters, 2),
            AssessmentSummary: $"Sobreconsumo moderado ({variance:F2}%). Se requiere diagnóstico de inyectores o hábitos de conducción."
        );
    }

    public Result<bool> ValidateInvoiceReconciliation(decimal dispensedAmount, decimal invoicedAmount)
    {
        var diff = Math.Abs(dispensedAmount - invoicedAmount);
        if (diff > AllowedInvoiceVarianceMxn)
        {
            return Result<bool>.Failure($"Diferencia de conciliación de combustible (${diff:N2} MXN) excede la tolerancia admisible de ${AllowedInvoiceVarianceMxn:N2} MXN.");
        }

        return Result<bool>.Success(true);
    }

    public string GenerateDispensationDigitalSeal(string voucherFolio, string tractorPlate, string driverLicense, decimal dispensedLiters, long odometer, decimal calculatedKml, DateTime dispensedAtUtc, int companyId)
    {
        var raw = $"{voucherFolio}|{tractorPlate}|{driverLicense}|{dispensedLiters:F2}|{odometer}|{calculatedKml:F2}|{dispensedAtUtc:O}|{companyId}|VORTEX_STD";
        return SecurityHelper.ComputeSha256Hash(raw);
    }

    private static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var rlat1 = Math.PI * lat1 / 180.0;
        var rlat2 = Math.PI * lat2 / 180.0;
        var theta = lon1 - lon2;
        var rtheta = Math.PI * theta / 180.0;
        var dist = Math.Sin(rlat1) * Math.Sin(rlat2) + Math.Cos(rlat1) * Math.Cos(rlat2) * Math.Cos(rtheta);
        dist = Math.Acos(Math.Min(1.0, Math.Max(-1.0, dist)));
        dist = dist * 180.0 / Math.PI;
        dist = dist * 60.0 * 1.1515 * 1.609344;
        return dist;
    }
}

public class StrictProfileFuelDieselAuditPolicy : IFuelDieselAuditPolicy
{
    public decimal MaxLitersWithoutDualApproval => 400.0m;
    public decimal AllowedEcmVariancePercentage => 2.0m; 
    public decimal AllowedInvoiceVarianceMxn => 0.0m; 
    public bool RequiresStrictStationGeofence => true; 

    public Result<bool> ValidateVoucherApproval(decimal requestedLiters, bool dualApprovalGranted)
    {
        if (requestedLiters <= 0)
        {
            return Result<bool>.Failure("El volumen de combustible solicitado debe ser mayor a cero.");
        }

        if (requestedLiters > MaxLitersWithoutDualApproval && !dualApprovalGranted)
        {
            return Result<bool>.Failure($"Cargas superiores a {MaxLitersWithoutDualApproval:N0} Litros exigen doble aprobación obligatoria de Gerencia de Operaciones y Auditoría.");
        }

        return Result<bool>.Success(true);
    }

    public Result<string> ValidateStationGeofence(double? stationLat, double? stationLng, double currentLat, double currentLng)
    {
        if (!stationLat.HasValue || !stationLng.HasValue)
        {
            return Result<string>.Failure("La estación de combustible carece de geocerca registrada.");
        }

        var distanceKm = CalculateDistanceKm(stationLat.Value, stationLng.Value, currentLat, currentLng);
        if (distanceKm > 0.5) 
        {
            return Result<string>.Failure($"La unidad se encuentra a {distanceKm:F2} km fuera de la geocerca de la estación autorizada ({stationLat:F4}, {stationLng:F4}). Carga bloqueada.");
        }

        return Result<string>.Success("Geocerca validada con éxito.");
    }

    public FuelPerformanceAuditResult AuditEcmPerformance(decimal targetKmPerLiter, decimal measuredKmPerLiter, decimal totalDistanceKm, decimal dispensedLiters)
    {
        if (targetKmPerLiter <= 0)
        {
            return new FuelPerformanceAuditResult(0m, false, "NORMAL", 0m, "Sin meta de rendimiento configurada.");
        }

        var variance = ((measuredKmPerLiter - targetKmPerLiter) / targetKmPerLiter) * 100m;

        if (variance >= -AllowedEcmVariancePercentage)
        {
            return new FuelPerformanceAuditResult(
                VariancePercentage: Math.Round(variance, 2),
                AnomalyDetected: false,
                Classification: "NORMAL",
                EstimatedTheftLiters: 0m,
                AssessmentSummary: $"Rendimiento dentro de tolerancia ({measuredKmPerLiter:F2} km/L vs meta {targetKmPerLiter:F2} km/L)."
            );
        }

        var expectedLiters = totalDistanceKm > 0 ? totalDistanceKm / targetKmPerLiter : dispensedLiters;
        var diffLiters = Math.Max(0m, dispensedLiters - expectedLiters);

        return new FuelPerformanceAuditResult(
            VariancePercentage: Math.Round(variance, 2),
            AnomalyDetected: true,
            Classification: "ALERTA_CRITICA_ORDENA",
            EstimatedTheftLiters: Math.Round(diffLiters, 2),
            AssessmentSummary: $"Alerta de combustible: Caída de rendimiento del {variance:F2}% excede el límite del {AllowedEcmVariancePercentage:F1}%. Posible desvío estimado en {diffLiters:F2} Litros."
        );
    }

    public Result<bool> ValidateInvoiceReconciliation(decimal dispensedAmount, decimal invoicedAmount)
    {
        var diff = Math.Abs(dispensedAmount - invoicedAmount);
        if (diff > AllowedInvoiceVarianceMxn)
        {
            return Result<bool>.Failure($"Diferencia en factura de combustible (${diff:N2} MXN) excede la tolerancia permitida.");
        }

        return Result<bool>.Success(true);
    }

    public string GenerateDispensationDigitalSeal(string voucherFolio, string tractorPlate, string driverLicense, decimal dispensedLiters, long odometer, decimal calculatedKml, DateTime dispensedAtUtc, int companyId)
    {
        var raw = $"{voucherFolio}|{tractorPlate}|{driverLicense}|{dispensedLiters:F2}|{odometer}|{calculatedKml:F2}|{dispensedAtUtc:O}|{companyId}|VORTEX_SPEC";
        return SecurityHelper.ComputeSha256Hash(raw);
    }

    private static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var rlat1 = Math.PI * lat1 / 180.0;
        var rlat2 = Math.PI * lat2 / 180.0;
        var theta = lon1 - lon2;
        var rtheta = Math.PI * theta / 180.0;
        var dist = Math.Sin(rlat1) * Math.Sin(rlat2) + Math.Cos(rlat1) * Math.Cos(rlat2) * Math.Cos(rtheta);
        dist = Math.Acos(Math.Min(1.0, Math.Max(-1.0, dist)));
        dist = dist * 180.0 / Math.PI;
        dist = dist * 60.0 * 1.1515 * 1.609344;
        return dist;
    }
}
