using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
    public interface ITrailerAirBrakeAndSuspensionPolicy
    {
        long CompanyId { get; }
        string PolicyName { get; }

        decimal MaxStrokeAllowedMm { get; }
        decimal MinLiningThicknessMm { get; }
        decimal MaxAirLeakPsiPerMin { get; }
        decimal MaxSuspensionDeviationMm { get; }
        int PreventiveMaintenanceIntervalKm { get; }
        bool RequireStrictNom068Certification { get; }

        (bool IsApproved, string Verdict, string Recommendations) EvaluateBrakeInspection(AirBrakeInspection inspection);
        (bool IsApproved, string Status, string Recommendations) EvaluateSuspensionCalibration(SuspensionCalibration calibration);
        string GenerateIntegrityDigest(string entityName, long entityId, string trailerNumber, string action, string details);
    }

    public class DefaultTrailerAirBrakeAndSuspensionPolicy : ITrailerAirBrakeAndSuspensionPolicy
    {
        public long CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
        public string PolicyName => "Vortex Standard Trailer Brakes & Suspension Policy";

        public decimal MaxStrokeAllowedMm => 50.8m; 
        public decimal MinLiningThicknessMm => 6.35m; 
        public decimal MaxAirLeakPsiPerMin => 3.0m; 
        public decimal MaxSuspensionDeviationMm => 6.35m; 
        public int PreventiveMaintenanceIntervalKm => 30000;
        public bool RequireStrictNom068Certification => false;

        public (bool IsApproved, string Verdict, string Recommendations) EvaluateBrakeInspection(AirBrakeInspection inspection)
        {
            if (inspection == null) throw new ArgumentNullException(nameof(inspection));

            bool strokeOk = inspection.StrokeMeasurementMmAxle1 <= MaxStrokeAllowedMm &&
                            inspection.StrokeMeasurementMmAxle2 <= MaxStrokeAllowedMm;

            bool liningOk = inspection.LiningThicknessMmAxle1 >= MinLiningThicknessMm &&
                            inspection.LiningThicknessMmAxle2 >= MinLiningThicknessMm;

            bool leakOk = inspection.AirPressureLeakPsiPerMin <= MaxAirLeakPsiPerMin;

            if (strokeOk && liningOk && leakOk)
            {
                return (true, "APROBADO", "Frenos dentro de norma operativa estándar FMVSS 121.");
            }

            if (!strokeOk)
            {
                return (false, "REPARACION_REQUERIDA", $"Carrera de vástago excede {MaxStrokeAllowedMm} mm. Calibrar matracas ajustadoras.");
            }

            if (!liningOk)
            {
                return (false, "REPARACION_REQUERIDA", $"Espesor de balata inferior a {MinLiningThicknessMm} mm. Cambio de balatas obligatorio.");
            }

            return (false, "RECHAZADO", $"Fuga neumática de {inspection.AirPressureLeakPsiPerMin} psi/min excede tolerancia de {MaxAirLeakPsiPerMin} psi/min.");
        }

        public (bool IsApproved, string Status, string Recommendations) EvaluateSuspensionCalibration(SuspensionCalibration calibration)
        {
            if (calibration == null) throw new ArgumentNullException(nameof(calibration));

            decimal diff = Math.Abs(calibration.RideHeightActualMm - calibration.RideHeightTargetMm);
            bool heightOk = diff <= MaxSuspensionDeviationMm;
            bool bagOk = calibration.AirBagCondition != "REEMPLAZO_INMEDIATO";

            if (heightOk && bagOk && calibration.ShockAbsorberStatus != "FUGA_ACEITE")
            {
                return (true, "CALIBRADA", "Altura de manejo y componentes de suspensión verificados correctamente.");
            }

            if (!heightOk)
            {
                return (false, "REQUIERE_NIVELACION", $"Desviación de altura ({diff:F1} mm) excede tolerancia ({MaxSuspensionDeviationMm} mm). Ajustar válvula de nivelación.");
            }

            return (false, "DESALINEADA", "Reemplazo de bolsa de aire o amortiguador dañado requerido.");
        }

        public string GenerateIntegrityDigest(string entityName, long entityId, string trailerNumber, string action, string details)
        {
            var raw = $"VTX:{CompanyId}:{entityName}:{entityId}:{trailerNumber}:{action}:{details}:{DateTime.UtcNow:yyyyMMddHHmmss}";
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
            return Convert.ToHexString(sha.ComputeHash(bytes)).ToLowerInvariant();
        }
    }

    public class StrictProfileTrailerAirBrakeAndSuspensionPolicy : ITrailerAirBrakeAndSuspensionPolicy
    {
        public long CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
        public string PolicyName => "Vortex Specialized Air Brake & Dolly Suspension Policy (Double Articulated)";

        public decimal MaxStrokeAllowedMm => 44.45m; 
        public decimal MinLiningThicknessMm => 8.0m; 
        public decimal MaxAirLeakPsiPerMin => 2.0m; 
        public decimal MaxSuspensionDeviationMm => 3.175m; 
        public int PreventiveMaintenanceIntervalKm => 15000; 
        public bool RequireStrictNom068Certification => true;

        public (bool IsApproved, string Verdict, string Recommendations) EvaluateBrakeInspection(AirBrakeInspection inspection)
        {
            if (inspection == null) throw new ArgumentNullException(nameof(inspection));

            bool strokeOk = inspection.StrokeMeasurementMmAxle1 <= MaxStrokeAllowedMm &&
                            inspection.StrokeMeasurementMmAxle2 <= MaxStrokeAllowedMm;

            bool liningOk = inspection.LiningThicknessMmAxle1 >= MinLiningThicknessMm &&
                            inspection.LiningThicknessMmAxle2 >= MinLiningThicknessMm;

            bool leakOk = inspection.AirPressureLeakPsiPerMin <= MaxAirLeakPsiPerMin;

            if (strokeOk && liningOk && leakOk)
            {
                return (true, "APROBADO", "Certificación estricta de frenos para full aprobada sin observaciones.");
            }

            if (!strokeOk)
            {
                return (false, "REPARACION_REQUERIDA", $"Ajuste urgente: carrera supera umbral estricto de {MaxStrokeAllowedMm} mm.");
            }

            if (!liningOk)
            {
                return (false, "REPARACION_REQUERIDA", $"Reemplazo preventivo requerido: balatas < {MinLiningThicknessMm} mm para doble articulado.");
            }

            return (false, "RECHAZADO", $"Fuga de aire {inspection.AirPressureLeakPsiPerMin} psi/min inaceptable en configuración Full. Inspeccionar válvula relay y mangueras.");
        }

        public (bool IsApproved, string Status, string Recommendations) EvaluateSuspensionCalibration(SuspensionCalibration calibration)
        {
            if (calibration == null) throw new ArgumentNullException(nameof(calibration));

            decimal diff = Math.Abs(calibration.RideHeightActualMm - calibration.RideHeightTargetMm);
            bool heightOk = diff <= MaxSuspensionDeviationMm;
            bool bagOk = calibration.AirBagCondition == "EXCELENTE" || calibration.AirBagCondition == "BUENA";
            bool alignmentOk = Math.Abs(calibration.AxleAlignmentDeviationDegrees) <= 0.25m;

            if (heightOk && bagOk && alignmentOk && calibration.ShockAbsorberStatus == "OPERATIVO")
            {
                return (true, "CALIBRADA", "Suspensión y alineación milimétrica certificada para operación full de alta velocidad.");
            }

            if (!alignmentOk)
            {
                return (false, "DESALINEADA", $"Desalineación de eje ({calibration.AxleAlignmentDeviationDegrees:F2}°) excede 0.25°. Alineación láser obligatoria.");
            }

            if (!heightOk)
            {
                return (false, "REQUIERE_NIVELACION", $"Desviación de altura ({diff:F1} mm) excede límite de {MaxSuspensionDeviationMm} mm.");
            }

            return (false, "DESALINEADA", "Reemplazo de fuelles neumáticos agrietados obligatorio bajo norma de seguridad.");
        }

        public string GenerateIntegrityDigest(string entityName, long entityId, string trailerNumber, string action, string details)
        {
            var raw = $"VTX-SPEC:{CompanyId}:{entityName}:{entityId}:{trailerNumber}:{action}:{details}:{DateTime.UtcNow:yyyyMMddHHmmss}";
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
            return Convert.ToHexString(sha.ComputeHash(bytes)).ToLowerInvariant();
        }
    }
}
