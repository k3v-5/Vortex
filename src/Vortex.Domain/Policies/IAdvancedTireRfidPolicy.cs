using System;
using Vortex.Common.Results;

namespace Vortex.Domain.Policies;

public interface IAdvancedTireRfidPolicy
{
    int CompanyId { get; }

        bool IsRfidTagMandatory { get; }

        decimal MaxAllowableAxleWearDeltaMm { get; }

        int MaxCasingRetreadCyclesAllowed { get; }

        decimal RecommendedDismountTreadDepthForRetreadMm { get; }

        bool RequireNonDestructiveShearographyInspection { get; }

        (bool IsEligible, string Reason, string Verdict) EvaluateCasingForRetread(
        int accumulatedCycles,
        bool isCrownIntact,
        bool isSidewallClean,
        bool isBeadAreaFree,
        bool isInnerLinerHermetic,
        bool shearographyApproved);

        (string Diagnostic, string RecommendedAction, bool RequiresWorkOrder) DiagnoseAxleWear(
        decimal leftOuterMm,
        decimal leftCenterMm,
        decimal leftInnerMm,
        decimal rightOuterMm,
        decimal rightCenterMm,
        decimal rightInnerMm);
}

public class DefaultAdvancedTireRfidPolicy : IAdvancedTireRfidPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public bool IsRfidTagMandatory => false;
    public decimal MaxAllowableAxleWearDeltaMm => 2.5m;
    public int MaxCasingRetreadCyclesAllowed => 2;
    public decimal RecommendedDismountTreadDepthForRetreadMm => 3.5m;
    public bool RequireNonDestructiveShearographyInspection => false;

    public (bool IsEligible, string Reason, string Verdict) EvaluateCasingForRetread(
        int accumulatedCycles,
        bool isCrownIntact,
        bool isSidewallClean,
        bool isBeadAreaFree,
        bool isInnerLinerHermetic,
        bool shearographyApproved)
    {
        if (accumulatedCycles >= MaxCasingRetreadCyclesAllowed)
        {
            return (false, $"El casco ya cuenta con {accumulatedCycles} renovados previos y alcanzó el límite máximo permitido ({MaxCasingRetreadCyclesAllowed}). Debe proceder a chatarra/scrap.", "RECHAZADO_LIMITE_CICLOS");
        }

        if (!isCrownIntact)
        {
            return (false, "Daño o deformación en el área de la corona del neumático. Carcasa no apta.", "RECHAZADO_CORONA_FATIGA");
        }

        if (!isBeadAreaFree)
        {
            return (false, "Daño o quemadura en talón/ceja por sobrecalentamiento de frenos. Riesgo de fuga en rin.", "RECHAZADO_DANO_CEJA_TALON");
        }

        if (!isSidewallClean)
        {
            return (false, "Corte o protuberancia en costado lateral con daño en cuerdas. Carcasa descartada.", "RECHAZADO_COSTADO_DANIADO");
        }

        if (!isInnerLinerHermetic)
        {
            return (false, "Liner interno poroso o con reparaciones previas excesivas.", "RECHAZADO_LINER_NO_HERMETICO");
        }

        return (true, "Casco evaluado y aprobado para proceso de renovado Bandag / Galgo.", "APROBADO_PARA_RENOVADO");
    }

    public (string Diagnostic, string RecommendedAction, bool RequiresWorkOrder) DiagnoseAxleWear(
        decimal leftOuterMm,
        decimal leftCenterMm,
        decimal leftInnerMm,
        decimal rightOuterMm,
        decimal rightCenterMm,
        decimal rightInnerMm)
    {
        var leftDelta = Math.Abs(leftOuterMm - leftInnerMm);
        var rightDelta = Math.Abs(rightOuterMm - rightInnerMm);

        var leftShoulderAvg = (leftOuterMm + leftInnerMm) / 2m;
        var rightShoulderAvg = (rightOuterMm + rightInnerMm) / 2m;

        if (leftCenterMm < leftShoulderAvg - 1.5m || rightCenterMm < rightShoulderAvg - 1.5m)
        {
            return ("SOBREINFLADO_CENTRAL", "Calibrar presión a 105 PSI nominales. Neumático operando con sobrepresión en corona.", false);
        }

        if (leftShoulderAvg < leftCenterMm - 1.5m || rightShoulderAvg < rightCenterMm - 1.5m)
        {
            return ("SUBINFLADO_HOMBROS", "Ajustar presión de inflado. Ambos hombros presentan desgaste acelerado por rodar bajo en libras.", false);
        }

        if (leftDelta > MaxAllowableAxleWearDeltaMm || rightDelta > MaxAllowableAxleWearDeltaMm)
        {
            if (leftOuterMm < leftInnerMm && rightOuterMm < rightInnerMm)
            {
                return ("DESALINEACION_CONVERGENCIA_POSITIVA", "Ingresar unidad a fosa para alineación de dirección y ajuste de varilla de convergencia (Toe-In).", true);
            }

            if (leftInnerMm < leftOuterMm && rightInnerMm < rightOuterMm)
            {
                return ("DESALINEACION_CONVERGENCIA_NEGATIVA", "Alineación correctiva requerida: convergencia divergente (Toe-Out). Desgaste en hombro interior.", true);
            }

            return ("EXCESO_CAMBER_COMBA", "Revisión en taller de pernos maestros, bujes y comba del eje.", true);
        }

        return ("DESGASTE_UNIFORME", "Patrón de desgaste normal y homogéneo. Continuar operación en ruta.", false);
    }
}

public class StrictProfileAdvancedTireRfidPolicy : IAdvancedTireRfidPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public bool IsRfidTagMandatory => true;
    public decimal MaxAllowableAxleWearDeltaMm => 1.5m; 
    public int MaxCasingRetreadCyclesAllowed => 1; 
    public decimal RecommendedDismountTreadDepthForRetreadMm => 4.5m; 
    public bool RequireNonDestructiveShearographyInspection => true;

    public (bool IsEligible, string Reason, string Verdict) EvaluateCasingForRetread(
        int accumulatedCycles,
        bool isCrownIntact,
        bool isSidewallClean,
        bool isBeadAreaFree,
        bool isInnerLinerHermetic,
        bool shearographyApproved)
    {
        if (accumulatedCycles >= MaxCasingRetreadCyclesAllowed)
        {
            return (false, "Política Vortex Logistics Seguridad: Para garantizar cero reventones en autopistas binacionales, solo se autoriza 1 ciclo de renovado (R1) en remolques. Todo casco que ya fue renovado se desecha a scrap ecológico certificado.", "RECHAZADO_POLITICA_VTXSEC");
        }

        if (!isCrownIntact || !isSidewallClean || !isBeadAreaFree || !isInnerLinerHermetic)
        {
            return (false, "Rechazo estructural por daños físicos en carcasa. No cumple estándar de seguridad internacional Seguridad.", "RECHAZADO_FALLA_ESTRUCTURAL");
        }

        if (RequireNonDestructiveShearographyInspection && !shearographyApproved)
        {
            return (false, "Rechazado en planta por prueba shearográfica / ultrasonido: se detectó delaminación o micro-fisuras internas en cinturones de acero.", "RECHAZADO_PRUEBA_SHEAROGRAFIA");
        }

        return (true, "Casco 100% certificado por shearografía láser para renovado Michelin MRT / Bandag Eficiencia.", "APROBADO_PARA_RENOVADO");
    }

    public (string Diagnostic, string RecommendedAction, bool RequiresWorkOrder) DiagnoseAxleWear(
        decimal leftOuterMm,
        decimal leftCenterMm,
        decimal leftInnerMm,
        decimal rightOuterMm,
        decimal rightCenterMm,
        decimal rightInnerMm)
    {
        var leftDelta = Math.Abs(leftOuterMm - leftInnerMm);
        var rightDelta = Math.Abs(rightOuterMm - rightInnerMm);

        var leftShoulderAvg = (leftOuterMm + leftInnerMm) / 2m;
        var rightShoulderAvg = (rightOuterMm + rightInnerMm) / 2m;

        if (leftCenterMm < leftShoulderAvg - 1.0m || rightCenterMm < rightShoulderAvg - 1.0m)
        {
            return ("SOBREINFLADO_CENTRAL", "Calibrar presión a 110 PSI nominales Eficiencia. Disminuir presión excesiva.", false);
        }

        if (leftShoulderAvg < leftCenterMm - 1.0m || rightShoulderAvg < rightCenterMm - 1.0m)
        {
            return ("SUBINFLADO_HOMBROS", "Ajustar inflado inmediatamente con nitrógeno/aire seco a 110 PSI. Desgaste en hombros.", false);
        }

        if (leftDelta > MaxAllowableAxleWearDeltaMm || rightDelta > MaxAllowableAxleWearDeltaMm)
        {
            return ("DESALINEACION_CRITICA_VTXSEC", "Tolerancia binacional superada (Delta > 1.5mm). Bloquear unidad y enviar a fosa de alineación computarizada láser.", true);
        }

        return ("DESGASTE_UNIFORME", "Geometría vehicular perfecta bajo estándares Seguridad.", false);
    }
}
