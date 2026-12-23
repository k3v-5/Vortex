using System;

namespace Vortex.Domain.Policies;

public interface IDriverShiftAndAvailabilityPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }

        decimal MaxDailyDrivingHoursAllowed { get; }

        decimal MaxContinuousDrivingHoursWithoutBreak { get; }

        int MandatoryBreakMinutes { get; }

        decimal MandatoryConsecutiveDailyRestHours { get; }

        int MinimumAdvanceNoticeHoursForAbsence { get; }

        decimal MinimumOnCallGuardRatioPercentage { get; }

        string CryptoSealPrefix { get; }

        bool ValidateRestCycleCompliance(decimal dailyDrivingHours, decimal continuousDrivingHours, int breakMinutes, out string violationReason);

        bool ValidateAdvanceNoticeCompliance(int advanceNoticeHours, out string violationReason);
}

public class DefaultDriverShiftAndAvailabilityPolicy : IDriverShiftAndAvailabilityPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Política Estándar de Descansos Horas de Servicio-SCT y Roles de Guardia";
    public decimal MaxDailyDrivingHoursAllowed => 14.0m; 
    public decimal MaxContinuousDrivingHoursWithoutBreak => 5.0m; 
    public int MandatoryBreakMinutes => 30; 
    public decimal MandatoryConsecutiveDailyRestHours => 8.0m; 
    public int MinimumAdvanceNoticeHoursForAbsence => 24; 
    public decimal MinimumOnCallGuardRatioPercentage => 10.0m; 
    public string CryptoSealPrefix => "VTX-DRIVER-REST-NOM087-SHA256";

    public bool ValidateRestCycleCompliance(decimal dailyDrivingHours, decimal continuousDrivingHours, int breakMinutes, out string violationReason)
    {
        if (dailyDrivingHours > MaxDailyDrivingHoursAllowed)
        {
            violationReason = $"Exceso de jornada: Se acumularon {dailyDrivingHours:F1}h de conducción superando el límite Horas de Servicio de {MaxDailyDrivingHoursAllowed:F1}h.";
            return false;
        }

        if (continuousDrivingHours > MaxContinuousDrivingHoursWithoutBreak && breakMinutes < MandatoryBreakMinutes)
        {
            violationReason = $"Falta de pausa obligatoria: {continuousDrivingHours:F1}h continuas sin registrar pausa de al menos {MandatoryBreakMinutes} minutos.";
            return false;
        }

        violationReason = string.Empty;
        return true;
    }

    public bool ValidateAdvanceNoticeCompliance(int advanceNoticeHours, out string violationReason)
    {
        if (advanceNoticeHours < MinimumAdvanceNoticeHoursForAbsence)
        {
            violationReason = $"Aviso previo insuficiente: Se notificó con {advanceNoticeHours}h de anticipación. Se requieren al menos {MinimumAdvanceNoticeHoursForAbsence}h.";
            return false;
        }

        violationReason = string.Empty;
        return true;
    }
}

public class StrictProfileDriverShiftAndAvailabilityPolicy : IDriverShiftAndAvailabilityPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Política Binacional Estricta DOT HOS / Seguridad FAST Lane";
    public decimal MaxDailyDrivingHoursAllowed => 11.0m; 
    public decimal MaxContinuousDrivingHoursWithoutBreak => 8.0m; 
    public int MandatoryBreakMinutes => 30;
    public decimal MandatoryConsecutiveDailyRestHours => 10.0m; 
    public int MinimumAdvanceNoticeHoursForAbsence => 48; 
    public decimal MinimumOnCallGuardRatioPercentage => 15.0m; 
    public string CryptoSealPrefix => "VTXSEC-DRIVER-HOS-BINATIONAL-SHA256";

    public bool ValidateRestCycleCompliance(decimal dailyDrivingHours, decimal continuousDrivingHours, int breakMinutes, out string violationReason)
    {
        if (dailyDrivingHours > MaxDailyDrivingHoursAllowed)
        {
            violationReason = $"Violación DOT HOS 11-Hour Rule: Se acumularon {dailyDrivingHours:F1}h de conducción superando el límite binacional de {MaxDailyDrivingHoursAllowed:F1}h.";
            return false;
        }

        if (continuousDrivingHours > MaxContinuousDrivingHoursWithoutBreak && breakMinutes < MandatoryBreakMinutes)
        {
            violationReason = $"Violación DOT HOS 30-Minute Break: Conducción acumulada de {continuousDrivingHours:F1}h sin descanso obligatorio de {MandatoryBreakMinutes} min.";
            return false;
        }

        violationReason = string.Empty;
        return true;
    }

    public bool ValidateAdvanceNoticeCompliance(int advanceNoticeHours, out string violationReason)
    {
        if (advanceNoticeHours < MinimumAdvanceNoticeHoursForAbsence)
        {
            violationReason = $"Aviso previo extemporáneo Seguridad: Notificación con {advanceNoticeHours}h de anticipación. Rutas internacionales requieren {MinimumAdvanceNoticeHoursForAbsence}h para no afectar citas FAST.";
            return false;
        }

        violationReason = string.Empty;
        return true;
    }
}
