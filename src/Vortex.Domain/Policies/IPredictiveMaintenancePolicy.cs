using System;

namespace Vortex.Domain.Policies
{
        public interface IPredictiveMaintenancePolicy
    {
        int CompanyId { get; }
        string CompanyName { get; }

                decimal MaxGraceOverdueKm { get; }

                decimal CriticalDefThresholdPercentage { get; }

                (string Severity, bool BlockDispatch, string DiagnosticResult) EvaluateDtcSeverity(string dashLamp, bool derateRisk, string systemCategory);

                (string Status, decimal KmRemaining, bool RequiresWorkshopAppointment, bool IsOverdue) EvaluatePredictiveService(
            decimal currentOdometerKm,
            decimal lastServiceOdometerKm,
            decimal intervalKm,
            decimal advanceWarningKm);

                (bool IsLowDefAlert, bool BlockForDefDerate) EvaluateDefUreaLevel(decimal defLevelPercentage);
    }

        public class DefaultPredictiveMaintenancePolicy : IPredictiveMaintenancePolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
        public string CompanyName => "Vortex Transportes S.A. de C.V.";
        public decimal MaxGraceOverdueKm => 1000.0m;
        public decimal CriticalDefThresholdPercentage => 15.0m;

        public (string Severity, bool BlockDispatch, string DiagnosticResult) EvaluateDtcSeverity(string dashLamp, bool derateRisk, string systemCategory)
        {
            if (dashLamp == "RED_STOP_LAMP" || derateRisk)
            {

                return ("CRITICA", true, "FALLA_CRITICA_RED_STOP: Riesgo severo de daño mayor en motor/emisiones. Bloqueo en despacho activado.");
            }

            if (dashLamp == "AMBER_WARNING" || dashLamp == "MALFUNCTION_INDICATOR_MIL")
            {

                return ("MEDIA", false, "FALLA_MENOR_AMBER_WARNING: Código de falla moderado. Despacho permitido con cita en taller programada.");
            }

            return ("BAJA", false, "CODIGO_INFORMATIVO: Falla no crítica registrada para inspección rutinaria.");
        }

        public (string Status, decimal KmRemaining, bool RequiresWorkshopAppointment, bool IsOverdue) EvaluatePredictiveService(
            decimal currentOdometerKm,
            decimal lastServiceOdometerKm,
            decimal intervalKm,
            decimal advanceWarningKm)
        {
            decimal kmDrivenSinceService = Math.Max(0m, currentOdometerKm - lastServiceOdometerKm);
            decimal kmRemaining = intervalKm - kmDrivenSinceService;

            if (kmRemaining < -MaxGraceOverdueKm)
            {
                return ("VENCIDO_FUERA_SERVICIO", kmRemaining, true, true);
            }

            if (kmRemaining <= 0m)
            {

                return ("VENCIDO_EN_GRACIA", kmRemaining, true, true);
            }

            if (kmRemaining <= advanceWarningKm)
            {
                return ("PROXIMO_A_VENCER", kmRemaining, true, false);
            }

            return ("NORMAL", kmRemaining, false, false);
        }

        public (bool IsLowDefAlert, bool BlockForDefDerate) EvaluateDefUreaLevel(decimal defLevelPercentage)
        {
            bool isLow = defLevelPercentage <= CriticalDefThresholdPercentage;
            bool blockDerate = defLevelPercentage <= 5.0m; 
            return (isLow, blockDerate);
        }
    }

        public class StrictProfilePredictiveMaintenancePolicy : IPredictiveMaintenancePolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
        public string CompanyName => "Vortex Logistics México (Seguridad / Eficiencia / EPA 2024)";
        public decimal MaxGraceOverdueKm => 0.0m; 
        public decimal CriticalDefThresholdPercentage => 20.0m;

        public (string Severity, bool BlockDispatch, string DiagnosticResult) EvaluateDtcSeverity(string dashLamp, bool derateRisk, string systemCategory)
        {
            if (dashLamp == "RED_STOP_LAMP" || derateRisk || (dashLamp == "MALFUNCTION_INDICATOR_MIL" && systemCategory == "EMISIONES_AFTERTREATMENT"))
            {
                return ("CRITICA", true, "BLOQUEO_INMEDIATO_VTXSEC: Paro inmediato de unidad. Falla crítica con riesgo inminente de detención o derate en cruce fronterizo.");
            }

            if (dashLamp == "AMBER_WARNING")
            {

                bool block = systemCategory == "FRENOS_ABS" || systemCategory == "MOTOR";
                return ("ALTA", block, block
                    ? "BLOQUEO_SEGURIDAD_CRITICA: Advertencia en sistema crítico bloquea despacho fronterizo hasta certificación en taller."
                    : "ADVERTENCIA_VTXSEC_PROGRAMADA: Requiere certificación en taller dentro de 24 horas previas al cruce.");
            }

            return ("MEDIA", false, "DIAGNOSTICO_REGISTRADO: Inspección preventiva requerida en el siguiente cambio de turno.");
        }

        public (string Status, decimal KmRemaining, bool RequiresWorkshopAppointment, bool IsOverdue) EvaluatePredictiveService(
            decimal currentOdometerKm,
            decimal lastServiceOdometerKm,
            decimal intervalKm,
            decimal advanceWarningKm)
        {
            decimal kmDrivenSinceService = Math.Max(0m, currentOdometerKm - lastServiceOdometerKm);
            decimal kmRemaining = intervalKm - kmDrivenSinceService;

            if (kmRemaining <= 0m)
            {

                return ("VENCIDO_FUERA_SERVICIO", kmRemaining, true, true);
            }

            if (kmRemaining <= advanceWarningKm)
            {
                return ("PROXIMO_A_VENCER", kmRemaining, true, false);
            }

            return ("NORMAL", kmRemaining, false, false);
        }

        public (bool IsLowDefAlert, bool BlockForDefDerate) EvaluateDefUreaLevel(decimal defLevelPercentage)
        {
            bool isLow = defLevelPercentage <= CriticalDefThresholdPercentage;
            bool blockDerate = defLevelPercentage <= 10.0m; 
            return (isLow, blockDerate);
        }
    }
}
