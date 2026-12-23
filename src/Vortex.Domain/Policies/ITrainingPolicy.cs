using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITrainingPolicy
{
    decimal MinimumPassingGrade { get; }
    decimal MinimumAttendancePercentageRequired { get; }
    decimal MinimumEscuelitaHoursRequired { get; }
    int Dc3CertificateValidityMonths { get; }
    bool RequiresMandatoryCtpatAnnualCertification { get; }
    bool RequiresSimulatorHoursForSoloRouteRelease { get; }

    CertificationResult EvaluateCertification(decimal grade, decimal attendancePercentage);
    bool IsCandidateEligibleForRouteRelease(EmployeeTrainingProfile profile);
}

public class DefaultTrainingPolicy : ITrainingPolicy
{
    public decimal MinimumPassingGrade => 70.0m;
    public decimal MinimumAttendancePercentageRequired => 80.0m;
    public decimal MinimumEscuelitaHoursRequired => 80.0m;
    public int Dc3CertificateValidityMonths => 24;
    public bool RequiresMandatoryCtpatAnnualCertification => false;
    public bool RequiresSimulatorHoursForSoloRouteRelease => false;

    public CertificationResult EvaluateCertification(decimal grade, decimal attendancePercentage)
    {
        if (attendancePercentage < MinimumAttendancePercentageRequired)
            return CertificationResult.NoAcreditado;

        return grade >= MinimumPassingGrade
            ? CertificationResult.Acreditado
            : CertificationResult.NoAcreditado;
    }

    public bool IsCandidateEligibleForRouteRelease(EmployeeTrainingProfile profile)
    {
        if (profile == null) return false;

        return profile.TotalTrainingHoursCompleted >= MinimumEscuelitaHoursRequired &&
               profile.HasPassedMedicalPsychophysicalExam &&
               profile.HasPassedToxicologyAntidopingExam;
    }
}

public class StrictProfileTrainingPolicy : ITrainingPolicy
{
    public decimal MinimumPassingGrade => 85.0m;
    public decimal MinimumAttendancePercentageRequired => 95.0m;
    public decimal MinimumEscuelitaHoursRequired => 160.0m;
    public int Dc3CertificateValidityMonths => 12;
    public bool RequiresMandatoryCtpatAnnualCertification => true;
    public bool RequiresSimulatorHoursForSoloRouteRelease => true;

    public CertificationResult EvaluateCertification(decimal grade, decimal attendancePercentage)
    {
        if (attendancePercentage < MinimumAttendancePercentageRequired)
            return CertificationResult.NoAcreditado;

        return grade >= MinimumPassingGrade
            ? CertificationResult.Acreditado
            : CertificationResult.NoAcreditado;
    }

    public bool IsCandidateEligibleForRouteRelease(EmployeeTrainingProfile profile)
    {
        if (profile == null) return false;

        bool hasSufficientSimulator = profile.SimulatorHoursCompleted >= 30.0m;
        bool hasSufficientTotal = profile.TotalTrainingHoursCompleted >= MinimumEscuelitaHoursRequired;

        return hasSufficientTotal &&
               hasSufficientSimulator &&
               profile.HasPassedMedicalPsychophysicalExam &&
               profile.HasPassedToxicologyAntidopingExam &&
               profile.HasPassedCtpatBackgroundSecurityCheck;
    }
}
