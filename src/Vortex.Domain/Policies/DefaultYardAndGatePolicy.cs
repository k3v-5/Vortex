using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class DefaultYardAndGatePolicy : IYardAndGatePolicy
{
    public GateOutValidationResult ValidateGateOut(YardGateEvent gateEvent, PhysicalInspectionRecord? physicalInspection, CtpatInspectionRecord? ctpatInspection)
    {
        var blockingReasons = new List<string>();

        if (string.IsNullOrWhiteSpace(gateEvent.TractorCode))
            blockingReasons.Add("La unidad tractora es obligatoria para autorizar la salida.");
        if (string.IsNullOrWhiteSpace(gateEvent.DriverName))
            blockingReasons.Add("El operador responsable debe estar registrado en la puerta.");

        if (physicalInspection == null)
        {
            blockingReasons.Add("La unidad requiere inspección físico-mecánica previa a viaje.");
        }
        else if (physicalInspection.ResultStatus == "RECHAZADO" || physicalInspection.HasCriticalFailures)
        {
            blockingReasons.Add($"Salida denegada por dictamen físico-mecánico: {physicalInspection.ResultStatus}. Presenta fallas críticas de seguridad.");
        }

        if (gateEvent.CargoStatus == "CARGADO" && string.IsNullOrWhiteSpace(gateEvent.SealNumber1))
        {
            blockingReasons.Add("Un remolque con estatus CARGADO debe contar con al menos un sello de seguridad registrado.");
        }

        bool canExit = blockingReasons.Count == 0;
        string decisionStatus = canExit 
            ? (physicalInspection?.ResultStatus == "CONDICIONADO_TALLER" ? "CONDICIONADO" : "PERMITIDO")
            : "BLOQUEADO";

        return new GateOutValidationResult(
            canExit,
            decisionStatus,
            blockingReasons,
            RequiresImmediateSecurityAlert: false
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
                if (item.IsCritical || item.DefectSeverity == "CRITICO")
                {
                    criticalFailures.Add($"{item.Category}: {item.PointDescription} ({item.ObservedValue})");
                }
            }
        }

        bool hasCritical = criticalFailures.Count > 0;
        string status;
        bool overallPassed;

        if (hasCritical)
        {
            status = "RECHAZADO";
            overallPassed = false;
        }
        else if (failed > 0)
        {
            status = "CONDICIONADO_TALLER";
            overallPassed = true; 
        }
        else
        {
            status = "APROBADO";
            overallPassed = true;
        }

        return new Nom068EvaluationResult(
            overallPassed,
            status,
            total,
            passed,
            failed,
            hasCritical,
            criticalFailures
        );
    }

    public CtpatEvaluationResult EvaluateCtpatInspection(IEnumerable<CtpatInspectionPoint> points, bool vvttVerified, string sealNumberIso17712)
    {
        var pointList = points.ToList();
        int total = pointList.Count;
        int compliant = pointList.Count(p => p.IsCompliant);
        bool hasTampering = pointList.Any(p => !p.IsCompliant && !string.IsNullOrWhiteSpace(p.AnomalyDescription));

        bool passed = compliant >= 15 && !hasTampering;
        string status = passed ? "APROBADA_C_TPAT" : "RECHAZADA_RIESGO_CRITICO";

        return new CtpatEvaluationResult(
            passed,
            status,
            total,
            compliant,
            hasTampering,
            SecurityAlertRequired: hasTampering,
            SecurityMessage: hasTampering ? "Anomalía o manipulación detectada en contenedor." : "Inspección Seguridad completada satisfactoriamente."
        );
    }

    public YardDwellAlertResult EvaluateYardStayDuration(DateTime enteredAtUtc, string cargoStatus)
    {
        decimal elapsedHours = (decimal)(DateTime.UtcNow - enteredAtUtc).TotalHours;
        decimal maxHours = cargoStatus == "CARGADO" ? 48.0m : 96.0m;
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
