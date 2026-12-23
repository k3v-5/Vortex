using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IOccupationalHealthPolicy
{
    int MaxSystolicBp { get; }
    int MaxDiastolicBp { get; }
    decimal MinRestHoursRequired { get; }
    decimal MaxDrivingHoursBeforePause { get; }
    int MinPauseMinutes { get; }
    decimal MaxAlcoholToleranceMgL { get; }
    DrugTestType DefaultDrugPanel { get; }
    int PeriodicExamValidityMonths { get; }
    bool RequireMroCertification { get; }
    bool RequireSplitSpecimen { get; }

    MedicalFitnessStatus EvaluateVitalsFitness(int systolic, int diastolic, decimal bmi, bool correctiveLenses);
    Nom087FatigueStatus EvaluateNom087Fatigue(decimal restHours, decimal drivingHoursLast24, decimal alcohol, int fatigueScore);
}

public class DefaultOccupationalHealthPolicy : IOccupationalHealthPolicy
{
    public int MaxSystolicBp => 140;
    public int MaxDiastolicBp => 90;
    public decimal MinRestHoursRequired => 8.0m;
    public decimal MaxDrivingHoursBeforePause => 5.5m;
    public int MinPauseMinutes => 30;
    public decimal MaxAlcoholToleranceMgL => 0.00m;
    public DrugTestType DefaultDrugPanel => DrugTestType.DrugUrinePanel5Sct;
    public int PeriodicExamValidityMonths => 12;
    public bool RequireMroCertification => false;
    public bool RequireSplitSpecimen => false;

    public MedicalFitnessStatus EvaluateVitalsFitness(int systolic, int diastolic, decimal bmi, bool correctiveLenses)
    {
        if (systolic >= 160 || diastolic >= 100 || bmi >= 40.0m)
        {
            return MedicalFitnessStatus.TemporarilySuspended;
        }

        if (systolic > MaxSystolicBp || diastolic > MaxDiastolicBp)
        {
            return MedicalFitnessStatus.TemporarilySuspended;
        }

        if (correctiveLenses)
        {
            return MedicalFitnessStatus.ConditionallyFitWithGlasses;
        }

        return MedicalFitnessStatus.FitForDuty;
    }

    public Nom087FatigueStatus EvaluateNom087Fatigue(decimal restHours, decimal drivingHoursLast24, decimal alcohol, int fatigueScore)
    {
        if (alcohol > MaxAlcoholToleranceMgL)
        {
            return Nom087FatigueStatus.UnfitFatigueViolation;
        }

        if (restHours < MinRestHoursRequired || drivingHoursLast24 >= 14.0m || fatigueScore >= 7)
        {
            return Nom087FatigueStatus.UnfitFatigueViolation;
        }

        if (fatigueScore >= 4 || drivingHoursLast24 > 10.0m || restHours < 9.0m)
        {
            return Nom087FatigueStatus.CautionRestRecommended;
        }

        return Nom087FatigueStatus.FitToDriveClear;
    }
}

public class StrictProfileOccupationalHealthPolicy : IOccupationalHealthPolicy
{
    public int MaxSystolicBp => 135;
    public int MaxDiastolicBp => 85;
    public decimal MinRestHoursRequired => 10.0m;
    public decimal MaxDrivingHoursBeforePause => 5.0m;
    public int MinPauseMinutes => 45;
    public decimal MaxAlcoholToleranceMgL => 0.00m;
    public DrugTestType DefaultDrugPanel => DrugTestType.DrugUrinePanel10Dot;
    public int PeriodicExamValidityMonths => 12;
    public bool RequireMroCertification => true;
    public bool RequireSplitSpecimen => true;

    public MedicalFitnessStatus EvaluateVitalsFitness(int systolic, int diastolic, decimal bmi, bool correctiveLenses)
    {
        if (systolic >= 150 || diastolic >= 95 || bmi >= 38.0m)
        {
            return MedicalFitnessStatus.TemporarilySuspended;
        }

        if (systolic > MaxSystolicBp || diastolic > MaxDiastolicBp)
        {
            return MedicalFitnessStatus.TemporarilySuspended;
        }

        if (correctiveLenses)
        {
            return MedicalFitnessStatus.ConditionallyFitWithGlasses;
        }

        return MedicalFitnessStatus.FitForDuty;
    }

    public Nom087FatigueStatus EvaluateNom087Fatigue(decimal restHours, decimal drivingHoursLast24, decimal alcohol, int fatigueScore)
    {
        if (alcohol > MaxAlcoholToleranceMgL)
        {
            return Nom087FatigueStatus.UnfitFatigueViolation;
        }

        if (restHours < MinRestHoursRequired || drivingHoursLast24 >= 11.0m || fatigueScore >= 6)
        {
            return Nom087FatigueStatus.UnfitFatigueViolation;
        }

        if (fatigueScore >= 3 || drivingHoursLast24 > 8.0m || restHours < 11.0m)
        {
            return Nom087FatigueStatus.CautionRestRecommended;
        }

        return Nom087FatigueStatus.FitToDriveClear;
    }
}
