using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
        public interface INormativeCompliancePolicy
    {
                decimal MaxAllowedOverweightPercentage { get; }

                bool AllowDispatchWithMinorDefect { get; }

                int MaxContinuousDrivingMinutes { get; }

                int ContinuousDrivingGraceMinutes { get; }

                int MandatoryRestHours { get; }

                bool RequiresUvaDictamenForDispatch { get; }

                (string Status, string Reason) EvaluateWeightCompliance(
            string configCode,
            string roadClass,
            decimal actualWeightKg,
            decimal maxAuthorizedKg,
            bool hasConnectivity);

                (string OverallResult, bool IsOutOfService, string Reason) EvaluateInspectionResult(
            IEnumerable<PhysicalMechanicalInspectionItem> items);

                (string ViolationType, bool IsAlertActive, string Description) EvaluateDriverDutyHours(
            string dutyStatus,
            int continuousMinutes,
            int accumulated24hMinutes,
            int restMinutes);
    }

        public class DefaultNormativeCompliancePolicy : INormativeCompliancePolicy
    {
        public decimal MaxAllowedOverweightPercentage => 1.5m; 
        public bool AllowDispatchWithMinorDefect => true; 
        public int MaxContinuousDrivingMinutes => 300; 
        public int ContinuousDrivingGraceMinutes => 15; 
        public int MandatoryRestHours => 8; 
        public bool RequiresUvaDictamenForDispatch => false; 

        public (string Status, string Reason) EvaluateWeightCompliance(
            string configCode,
            string roadClass,
            decimal actualWeightKg,
            decimal maxAuthorizedKg,
            bool hasConnectivity)
        {
            if (maxAuthorizedKg <= 0)
            {
                return ("RECHAZADO", "El PBVM autorizado debe ser mayor a cero.");
            }

            if ((configCode.Contains("R4", StringComparison.OrdinalIgnoreCase) || configCode.Contains("FULL", StringComparison.OrdinalIgnoreCase)) 
                && (roadClass == "B" || roadClass == "C" || roadClass == "D") 
                && !hasConnectivity)
            {
                return ("FALTA_CONECTIVIDAD_SICT", $"La configuración {configCode} requiere autorización expresa de conectividad SICT para transitar en caminos tipo {roadClass}.");
            }

            if (roadClass == "D")
            {
                return ("RUTA_NO_AUTORIZADA", "Camino tipo D no autorizado para vehículos articulados pesados.");
            }

            decimal allowedWeightWithTolerance = maxAuthorizedKg * (1.0m + (MaxAllowedOverweightPercentage / 100.0m));
            if (actualWeightKg > allowedWeightWithTolerance)
            {
                decimal excess = actualWeightKg - maxAuthorizedKg;
                return ("SOBREPESO_DETECTADO", $"Sobrepeso de {excess:F1} kg excede el PBVM ({maxAuthorizedKg:F1} kg) superando el margen de tolerancia del {MaxAllowedOverweightPercentage}%.");
            }

            return ("APROBADO_CONFORME", "Pesos y dimensiones dentro de los límites de la NOM-012-SCT.");
        }

        public (string OverallResult, bool IsOutOfService, string Reason) EvaluateInspectionResult(
            IEnumerable<PhysicalMechanicalInspectionItem> items)
        {
            var itemList = items?.ToList() ?? new List<PhysicalMechanicalInspectionItem>();
            if (itemList.Count == 0)
            {
                return ("APROBADO_CONFORME", false, "Sin observaciones de inspección.");
            }

            bool hasCritical = itemList.Any(i => i.ConditionStatus == "NG_CRITICO");
            if (hasCritical)
            {
                var criticalItem = itemList.First(i => i.ConditionStatus == "NG_CRITICO");
                return ("DEFECTO_CRITICO_FUERA_SERVICIO", true, $"Falla crítica en sistema de {criticalItem.SystemCategory}: {criticalItem.ItemConcept}. Requiere fuera de servicio.");
            }

            bool hasMinor = itemList.Any(i => i.ConditionStatus == "NG_MENOR");
            if (hasMinor)
            {
                return ("DEFECTO_MENOR_CONDICIONADO", false, "Defectos menores detectados. Se autoriza despacho con compromiso de reparación en taller en un plazo máximo de 48 horas.");
            }

            return ("APROBADO_CONFORME", false, "Unidad en condiciones físico-mecánicas óptimas para circular.");
        }

        public (string ViolationType, bool IsAlertActive, string Description) EvaluateDriverDutyHours(
            string dutyStatus,
            int continuousMinutes,
            int accumulated24hMinutes,
            int restMinutes)
        {
            if (dutyStatus == "DRIVING")
            {
                int maxContinuousWithGrace = MaxContinuousDrivingMinutes + ContinuousDrivingGraceMinutes;
                if (continuousMinutes > maxContinuousWithGrace)
                {
                    return ("EXCESO_CONDUCCION_CONTINUA_5H", true, $"El operador ha conducido {continuousMinutes / 60.0:F1} horas continuas, superando las 5 horas máximas de la Horas de Servicio.");
                }

                if (accumulated24hMinutes > 840) 
                {
                    return ("EXCESO_JORNADA_24H_14H", true, $"Jornada de conducción acumulada de {accumulated24hMinutes / 60.0:F1} horas excede las 14 horas máximas en 24 horas.");
                }
            }

            if ((dutyStatus == "OFF_DUTY" || dutyStatus == "SLEEPER_BERTH") && restMinutes > 0 && restMinutes < (MandatoryRestHours * 60))
            {
                return ("DESCANSO_INSUFICIENTE_8H", false, $"Descanso en curso ({restMinutes / 60.0:F1}h / {MandatoryRestHours}h requeridas).");
            }

            return ("NINGUNA", false, "Conducción y descansos dentro de los parámetros de la Horas de Servicio-SCT.");
        }
    }

        public class StrictProfileNormativeCompliancePolicy : INormativeCompliancePolicy
    {
        public decimal MaxAllowedOverweightPercentage => 0.0m; 
        public bool AllowDispatchWithMinorDefect => false; 
        public int MaxContinuousDrivingMinutes => 300; 
        public int ContinuousDrivingGraceMinutes => 0; 
        public int MandatoryRestHours => 10; 
        public bool RequiresUvaDictamenForDispatch => true; 

        public (string Status, string Reason) EvaluateWeightCompliance(
            string configCode,
            string roadClass,
            decimal actualWeightKg,
            decimal maxAuthorizedKg,
            bool hasConnectivity)
        {
            if (maxAuthorizedKg <= 0)
            {
                return ("RECHAZADO", "El PBVM autorizado debe ser mayor a cero.");
            }

            if ((configCode.Contains("R4", StringComparison.OrdinalIgnoreCase) || configCode.Contains("FULL", StringComparison.OrdinalIgnoreCase)) 
                && !hasConnectivity)
            {
                return ("FALTA_CONECTIVIDAD_SICT", "Bajo estándar Seguridad/FAST, todo doble remolque requiere autorización expresa SICT vigente registrada.");
            }

            if (roadClass == "C" || roadClass == "D")
            {
                return ("RUTA_NO_AUTORIZADA", $"Ruta en camino {roadClass} estrictamente prohibida para flota de exportación.");
            }

            if (actualWeightKg > maxAuthorizedKg)
            {
                decimal excess = actualWeightKg - maxAuthorizedKg;
                return ("SOBREPESO_DETECTADO", $"Tolerancia Cero: Sobrepeso de {excess:F1} kg detectado sobre el límite estricto de {maxAuthorizedKg:F1} kg. Despacho bloqueado.");
            }

            return ("APROBADO_CONFORME", "Pesos y dimensiones certificados al 100% bajo estándar NOM-012 y DOT.");
        }

        public (string OverallResult, bool IsOutOfService, string Reason) EvaluateInspectionResult(
            IEnumerable<PhysicalMechanicalInspectionItem> items)
        {
            var itemList = items?.ToList() ?? new List<PhysicalMechanicalInspectionItem>();
            if (itemList.Count == 0)
            {
                return ("APROBADO_CONFORME", false, "Sin observaciones de inspección.");
            }

            bool hasAnyDefect = itemList.Any(i => i.ConditionStatus == "NG_CRITICO" || i.ConditionStatus == "NG_MENOR");
            if (hasAnyDefect)
            {
                var defectiveItem = itemList.First(i => i.ConditionStatus == "NG_CRITICO" || i.ConditionStatus == "NG_MENOR");
                return ("DEFECTO_CRITICO_FUERA_SERVICIO", true, 
                    $"Cero Tolerancia Físico-Mecánica Seguridad/FAST: Falla detectada en {defectiveItem.SystemCategory} ({defectiveItem.ItemConcept}). Unidad declarada FUERA DE SERVICIO e inhabilitada para tránsito.");
            }

            return ("APROBADO_CONFORME", false, "Unidad certificada con cero defectos para cruce fronterizo y carretera federal.");
        }

        public (string ViolationType, bool IsAlertActive, string Description) EvaluateDriverDutyHours(
            string dutyStatus,
            int continuousMinutes,
            int accumulated24hMinutes,
            int restMinutes)
        {
            if (dutyStatus == "DRIVING")
            {
                if (continuousMinutes >= MaxContinuousDrivingMinutes)
                {
                    return ("EXCESO_CONDUCCION_CONTINUA_5H", true, 
                        $"Alerta Crítica Binacional: Conducción de {continuousMinutes / 60.0:F1} horas ha alcanzado el límite estricto de 5 horas. Paro de motor programado.");
                }

                if (accumulated24hMinutes >= 660) 
                {
                    return ("EXCESO_JORNADA_24H_14H", true, 
                        $"Límite de jornada federal alcanzado ({accumulated24hMinutes / 60.0:F1} horas de conducción acumulada). Exige descanso de 10 horas.");
                }
            }

            if ((dutyStatus == "OFF_DUTY" || dutyStatus == "SLEEPER_BERTH") && restMinutes > 0 && restMinutes < (MandatoryRestHours * 60))
            {
                return ("DESCANSO_INSUFICIENTE_8H", true, 
                    $"El operador requiere descanso ininterrumpido de 10 horas bajo política FAST. Faltan {(MandatoryRestHours * 60 - restMinutes) / 60.0:F1} horas.");
            }

            return ("NINGUNA", false, "Bitácora en cumplimiento total con Horas de Servicio y 49 CFR Part 395.");
        }
    }
}
