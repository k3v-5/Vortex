using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public interface IWorkshopExternalServicesPolicy
{
    decimal GetExternalOrderAutoApprovalBudgetMxn();
    int GetMinimumAppointmentLeadTimeHours();
    int GetPreventativeWarningKmThreshold();
    int GetMaxOverdueKmAllowed();
    bool BlocksDispatchOnOverduePreventative();
    bool RequiresVendorCtpatCertification();
    bool RequiresCryptographicDigitalSeal();

    string ValidateExternalWorkOrderCreation(decimal requestedBudgetMxn, string failureDescription, string highwayLocation);
    string ValidateAppointmentScheduling(DateTime scheduledDateUtc, string reasonCategory);
    string EvaluatePreventativeHealth(int currentOdometerKm, int nextDueOdometerKm, DateTime nextDueDateUtc);
    string GenerateExternalOrderDigitalSeal(string workOrderFolio, string tractorPlate, string vendorRfc, decimal authorizedBudgetMxn, string highwayLocation, string authorizerUsername, int companyId);
}

public class DefaultWorkshopExternalServicesPolicy : IWorkshopExternalServicesPolicy
{
    public decimal GetExternalOrderAutoApprovalBudgetMxn() => 15000.0m;
    public int GetMinimumAppointmentLeadTimeHours() => 4;
    public int GetPreventativeWarningKmThreshold() => 3000;
    public int GetMaxOverdueKmAllowed() => 1500;
    public bool BlocksDispatchOnOverduePreventative() => false;
    public bool RequiresVendorCtpatCertification() => false;
    public bool RequiresCryptographicDigitalSeal() => false;

    public string ValidateExternalWorkOrderCreation(decimal requestedBudgetMxn, string failureDescription, string highwayLocation)
    {
        if (string.IsNullOrWhiteSpace(failureDescription))
        {
            return "ERROR_DESCRIPCION: Debe detallar los síntomas mecánicos o causa de la falla para la orden externa.";
        }

        if (requestedBudgetMxn > GetExternalOrderAutoApprovalBudgetMxn())
        {
            return $"REQUIERE_AUTORIZACION_GERENCIAL: El presupuesto solicitado (${requestedBudgetMxn:N2} MXN) excede el umbral automático de ${GetExternalOrderAutoApprovalBudgetMxn():N2} MXN.";
        }

        return "VALID";
    }

    public string ValidateAppointmentScheduling(DateTime scheduledDateUtc, string reasonCategory)
    {
        var minAllowedDate = DateTime.UtcNow.AddHours(GetMinimumAppointmentLeadTimeHours());
        if (scheduledDateUtc < minAllowedDate)
        {
            return $"ERROR_ANTICIPACION: La cita de taller requiere un mínimo de {GetMinimumAppointmentLeadTimeHours()} horas de anticipación para programación de bahía.";
        }

        return "VALID";
    }

    public string EvaluatePreventativeHealth(int currentOdometerKm, int nextDueOdometerKm, DateTime nextDueDateUtc)
    {
        var kmDelta = nextDueOdometerKm - currentOdometerKm;
        var isDateOverdue = DateTime.UtcNow > nextDueDateUtc;

        if (kmDelta < -GetMaxOverdueKmAllowed() || (isDateOverdue && kmDelta <= 0))
        {
            return "VENCIDO_CRITICO";
        }

        if (kmDelta <= GetPreventativeWarningKmThreshold() || isDateOverdue)
        {
            return "PROXIMO_A_VENCER";
        }

        return "VIGENTE";
    }

    public string GenerateExternalOrderDigitalSeal(string workOrderFolio, string tractorPlate, string vendorRfc, decimal authorizedBudgetMxn, string highwayLocation, string authorizerUsername, int companyId)
    {
        var payload = $"{workOrderFolio}|{tractorPlate}|{vendorRfc}|{authorizedBudgetMxn:F2}|{highwayLocation}|{authorizerUsername}|{companyId}";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(bytes);
    }
}

public class StrictProfileWorkshopExternalServicesPolicy : IWorkshopExternalServicesPolicy
{
    public decimal GetExternalOrderAutoApprovalBudgetMxn() => 5000.0m; 
    public int GetMinimumAppointmentLeadTimeHours() => 12; 
    public int GetPreventativeWarningKmThreshold() => 5000; 
    public int GetMaxOverdueKmAllowed() => 0; 
    public bool BlocksDispatchOnOverduePreventative() => true; 
    public bool RequiresVendorCtpatCertification() => true; 
    public bool RequiresCryptographicDigitalSeal() => true;

    public string ValidateExternalWorkOrderCreation(decimal requestedBudgetMxn, string failureDescription, string highwayLocation)
    {
        if (string.IsNullOrWhiteSpace(failureDescription) || failureDescription.Length < 15)
        {
            return "ERROR_C_TPAT_DESCRIPCION: Descripción técnica forense detallada requerida (mínimo 15 caracteres) para autorizaciones externas.";
        }

        if (string.IsNullOrWhiteSpace(highwayLocation))
        {
            return "ERROR_C_TPAT_UBICACION: Ubicación exacta de la falla por tramo carretero o geolocalización mandatoria.";
        }

        if (requestedBudgetMxn > GetExternalOrderAutoApprovalBudgetMxn())
        {
            return $"REGLA_C_TPAT_DOBLE_APROBACION: Montos mayores a ${GetExternalOrderAutoApprovalBudgetMxn():N2} MXN requieren visto bueno mancomunado de Mantenimiento y Dirección.";
        }

        return "VALID";
    }

    public string ValidateAppointmentScheduling(DateTime scheduledDateUtc, string reasonCategory)
    {
        var minAllowedDate = DateTime.UtcNow.AddHours(GetMinimumAppointmentLeadTimeHours());
        if (scheduledDateUtc < minAllowedDate)
        {
            return $"ERROR_C_TPAT_ANTICIPACION: Citas en taller para cruce fronterizo requieren mínimo {GetMinimumAppointmentLeadTimeHours()} horas de anticipación para asignación de bahía segura.";
        }

        return "VALID";
    }

    public string EvaluatePreventativeHealth(int currentOdometerKm, int nextDueOdometerKm, DateTime nextDueDateUtc)
    {
        var kmDelta = nextDueOdometerKm - currentOdometerKm;
        var isDateOverdue = DateTime.UtcNow > nextDueDateUtc;

        if (kmDelta < 0 || isDateOverdue)
        {
            return "VENCIDO_CRITICO";
        }

        if (kmDelta <= GetPreventativeWarningKmThreshold())
        {
            return "PROXIMO_A_VENCER";
        }

        return "VIGENTE";
    }

    public string GenerateExternalOrderDigitalSeal(string workOrderFolio, string tractorPlate, string vendorRfc, decimal authorizedBudgetMxn, string highwayLocation, string authorizerUsername, int companyId)
    {
        var payload = $"VTXSEC-SECURE|{workOrderFolio}|{tractorPlate}|{vendorRfc}|{authorizedBudgetMxn:F2}|{highwayLocation}|{authorizerUsername}|{companyId}|STRICT_ZERO_TOLERANCE";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(bytes);
    }
}
