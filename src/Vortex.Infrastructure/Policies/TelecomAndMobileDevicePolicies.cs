using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTelecomAndMobileDevicePolicy : ITelecomAndMobileDevicePolicy
{
    public string PolicyName => "DefaultTelecomAndMobileDevicePolicy (Telefonía y Dispositivos Móviles Estándar)";

    public decimal MaximumAllowedMonthlyGigabytes => 15.0m;
    public bool RequiresStrictImeiLockForAppLogin => false;
    public bool RequiresSignedResponsiveAgreementBeforeHandover => false;
    public int GraceDaysForDeviceReturnOnTermination => 5;

    public bool ValidateAssignment(TelecomAssignment assignment, out string validationError)
    {
        validationError = string.Empty;
        if (assignment.WorkerId <= 0 && !assignment.IsAssignedToThirdParty)
        {
            validationError = "Debe especificarse el trabajador asignado o marcarse como asignado a un tercero.";
            return false;
        }

        if (assignment.MobileDeviceId <= 0 || assignment.SimCardId <= 0)
        {
            validationError = "La asignación debe contar con un equipo móvil y una tarjeta SIM válidos.";
            return false;
        }

        return true;
    }

    public bool ValidateAppAccess(TelecomMobileAppAccess access, string incomingImei, out string validationError)
    {
        validationError = string.Empty;
        if (!access.IsAccessGranted)
        {
            validationError = "El acceso a la aplicación móvil se encuentra revocado para este usuario.";
            return false;
        }

        return true;
    }
}

public class StrictProfileTelecomAndMobileDevicePolicy : ITelecomAndMobileDevicePolicy
{
    public string PolicyName => "StrictProfileTelecomAndMobileDevicePolicy (Telefonía Especializada y Bloqueo IMEI)";

    public decimal MaximumAllowedMonthlyGigabytes => 25.0m;
    public bool RequiresStrictImeiLockForAppLogin => true; 
    public bool RequiresSignedResponsiveAgreementBeforeHandover => true; 
    public int GraceDaysForDeviceReturnOnTermination => 2;

    public bool ValidateAssignment(TelecomAssignment assignment, out string validationError)
    {
        validationError = string.Empty;
        if (assignment.WorkerId <= 0)
        {
            validationError = "[POLITICA_SEGURIDAD] Es obligatorio asignar el dispositivo a un trabajador verificado.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(assignment.ResponsiveAgreementSignedSha256))
        {
            validationError = "[POLITICA_RESPONSIVA_OBLIGATORIA] No se puede entregar la terminal móvil sin la responsiva firmada.";
            return false;
        }

        if (!assignment.IncludesHeavyDutyCase)
        {
            validationError = "[PROTECCION_INDUSTRIAL] Las terminales móviles deben contar obligatoriamente con funda de uso rudo industrial.";
            return false;
        }

        return true;
    }

    public bool ValidateAppAccess(TelecomMobileAppAccess access, string incomingImei, out string validationError)
    {
        validationError = string.Empty;
        if (!access.IsAccessGranted)
        {
            validationError = "[ACCESO_DENEGADO] Credenciales de operador revocadas por Jefatura de Seguridad.";
            return false;
        }

        if (RequiresStrictImeiLockForAppLogin)
        {
            if (string.IsNullOrWhiteSpace(incomingImei) || !string.Equals(access.RegisteredImei, incomingImei, StringComparison.OrdinalIgnoreCase))
            {
                validationError = $"[BLOQUEO_IMEI_TERMINAL_OBLIGATORIO] El IMEI de la terminal solicitante ({incomingImei}) no coincide con el hardware asignado institucionalmente ({access.RegisteredImei}).";
                return false;
            }
        }

        return true;
    }
}
