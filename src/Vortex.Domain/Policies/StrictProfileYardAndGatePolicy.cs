using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class StrictProfileYardAndGatePolicy : IYardAndGatePolicy
{
    public GateOutValidationResult ValidateGateOut(YardGateEvent gateEvent, PhysicalInspectionRecord? physicalInspection, CtpatInspectionRecord? ctpatInspection)
    {
        var blockingReasons = new List<string>();
        bool requiresSecurityAlert = false;

        if (string.IsNullOrWhiteSpace(gateEvent.TractorCode))
            blockingReasons.Add("La unidad tractora es obligatoria para autorizar la salida.");
        if (string.IsNullOrWhiteSpace(gateEvent.DriverName))
            blockingReasons.Add("El operador responsable debe estar registrado en la caseta de control.");

        if (physicalInspection == null)
        {
            blockingReasons.Add("La unidad requiere dictamen físico-mecánico Físico-Mecánica vigente previo a salida.");
        }
        else if (physicalInspection.ResultStatus != "APROBADO")
        {
            blockingReasons.Add($"Salida denegada por dictamen físico-mecánico: {physicalInspection.ResultStatus}. Vortex Logistics prohíbe salidas con estatus no aprobado.");
        }

        if (ctpatInspection == null)
        {
            blockingReasons.Add("Inspección Seguridad de 17 puntos obligatoria para autorizar Gate-Out transfronterizo.");
        }
        else
        {
            if (ctpatInspection.Status != "APROBADA_C_TPAT")
            {
                blockingReasons.Add("Salida bloqueada: La inspección de seguridad fue dictaminada con RECHAZO por riesgo de seguridad.");
                requiresSecurityAlert = true;
            }

            if (!ctpatInspection.VvttMethodVerified)
            {
                blockingReasons.Add("Protocolo de verificación de sello VVTT (View, Verify, Tug, Twist) no completado.");
            }

            if (string.IsNullOrWhiteSpace(ctpatInspection.SealNumberIso17712))
            {
                blockingReasons.Add("Sello de alta seguridad ISO 17712 obligatorio para remolques o contenedores transfronterizos.");
            }
        }

        if (gateEvent.CargoStatus == "CARGADO" && string.IsNullOrWhiteSpace(gateEvent.SealNumber1))
        {
            blockingReasons.Add("Unidad con carga no cuenta con sello de seguridad registrado en el evento de puerta.");
        }

        bool canExit = blockingReasons.Count == 0;
        string decisionStatus = canExit ? "PERMITIDO" : "BLOQUEADO";

        return new GateOutValidationResult(
            canExit,
            decisionStatus,
            blockingReasons,
            requiresSecurityAlert
        );
    }

    public Nom068EvaluationResult EvaluateNom068Inspection(IEnumerable<PhysicalInspectionItem> items)
    {
        var itemList = items.ToList();
        int total = itemList.Count;
        var criticalFailures = new List<string>();
        int passed = 0;
        int failed = 0;

        foreach (var item in itemList)
        {
            if (item.Passed)
            {
                passed++;
            }
            else
            {
                failed++;
                criticalFailures.Add($"{item.Category}: {item.PointDescription} ({item.ObservedValue})");
            }
        }

        bool overallPassed = failed == 0;
        string status = overallPassed ? "APROBADO" : "RECHAZADO";

        return new Nom068EvaluationResult(
            overallPassed,
            status,
            total,
            passed,
            failed,
            HasCriticalDefects: failed > 0,
            criticalFailures
        );
    }

    public CtpatEvaluationResult EvaluateCtpatInspection(IEnumerable<CtpatInspectionPoint> points, bool vvttVerified, string sealNumberIso17712)
    {
        var pointList = points.ToList();
        int total = pointList.Count;
        int compliant = pointList.Count(p => p.IsCompliant);
        bool hasTampering = pointList.Any(p => !p.IsCompliant || !string.IsNullOrWhiteSpace(p.AnomalyDescription));
        bool validSeal = !string.IsNullOrWhiteSpace(sealNumberIso17712);

        bool passed = compliant == 17 && !hasTampering && vvttVerified && validSeal;
        string status = passed ? "APROBADA_C_TPAT" : "RECHAZADA_RIESGO_CRITICO";

        string message = passed
            ? "Inspección de 17 Puntos validada y certificada para cruce transfronterizo."
            : "ALERTA: Discrepancia crítica, manipulación o sello no conforme detectado. Despacho retenido.";

        return new CtpatEvaluationResult(
            passed,
            status,
            total,
            compliant,
            hasTampering,
            SecurityAlertRequired: !passed,
            message
        );
    }

    public YardDwellAlertResult EvaluateYardStayDuration(DateTime enteredAtUtc, string cargoStatus)
    {
        decimal elapsedHours = (decimal)(DateTime.UtcNow - enteredAtUtc).TotalHours;

        decimal maxHours = cargoStatus == "CARGADO" ? 24.0m : 72.0m;
        decimal warningThreshold = maxHours * 0.75m;

        bool isOverdue = elapsedHours > maxHours;
        bool isWarning = elapsedHours >= warningThreshold && !isOverdue;

        string alertLevel = isOverdue ? "CRITICO" : (isWarning ? "ADVERTENCIA" : "NORMAL");

        return new YardDwellAlertResult(
            isOverdue,
            isWarning,
            Math.Round(elapsedHours, 1),
            maxHours,
            alertLevel
        );
    }
}
