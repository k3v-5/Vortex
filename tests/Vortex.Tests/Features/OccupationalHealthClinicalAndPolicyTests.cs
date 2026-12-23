using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Policies;

namespace Vortex.Tests.Features;

public class OccupationalHealthClinicalAndPolicyTests : OccupationalHealthAndQualityTestBase
{
    [Fact]
    public void Policy_Default_Has365DaysStandard_And_180DaysHazmat()
    {
        var policy = new DefaultOccupationalHealthAndQualityPolicy();

        policy.GetClinicalEvaluationValidityDays("Mecánico General").Should().Be(365);
        policy.GetClinicalEvaluationValidityDays("Operador Transporte HazMat Químicos").Should().Be(180);
        policy.IsToxicologyMandatory(1).Should().BeFalse();
        policy.IsDc3CertificationMandatory(1).Should().BeFalse();
        policy.GetMinimumPassingGrade(1).Should().Be(80.0m);

        policy.ValidateDriverFitness(120, 80, 95, 1.0m, ToxicologyTestResult.Negativo).Should().BeTrue();
        policy.ValidateDriverFitness(150, 80, 95, 1.0m, ToxicologyTestResult.Negativo).Should().BeFalse();
        policy.ValidateDriverFitness(120, 80, 220, 1.0m, ToxicologyTestResult.Negativo).Should().BeFalse();
        policy.ValidateDriverFitness(120, 80, 95, 0.4m, ToxicologyTestResult.Negativo).Should().BeFalse();
        policy.ValidateDriverFitness(120, 80, 95, 1.0m, ToxicologyTestResult.Positivo).Should().BeFalse();
    }

    [Fact]
    public void Policy_StrictProfile_Has180DaysForDrivers_MandatoryToxicology_And_85PassingGrade()
    {
        var policy = new StrictProfileOccupationalHealthAndQualityPolicy();

        policy.GetClinicalEvaluationValidityDays("Operador Quinta Rueda").Should().Be(180);
        policy.GetClinicalEvaluationValidityDays("Chofer Reparto Local").Should().Be(180);
        policy.GetClinicalEvaluationValidityDays("Auxiliar de Recursos Humanos").Should().Be(365);
        policy.IsToxicologyMandatory(2).Should().BeTrue();
        policy.IsDc3CertificationMandatory(2).Should().BeTrue();
        policy.GetMinimumPassingGrade(2).Should().Be(85.0m);

        policy.ValidateDriverFitness(130, 80, 110, 0.9m, ToxicologyTestResult.Negativo).Should().BeTrue();
        policy.ValidateDriverFitness(140, 80, 110, 0.9m, ToxicologyTestResult.Negativo).Should().BeFalse();
        policy.ValidateDriverFitness(120, 80, 170, 0.9m, ToxicologyTestResult.Negativo).Should().BeFalse();
        policy.ValidateDriverFitness(120, 80, 95, 0.7m, ToxicologyTestResult.Negativo).Should().BeFalse();
        policy.ValidateDriverFitness(120, 80, 95, 0.9m, ToxicologyTestResult.NoAplica).Should().BeFalse();
    }

    [Fact]
    public async Task RegisterClinicalEvaluation_ValidData_CalculatesBmiAndStatusApto()
    {
        var request = new CreateWorkerClinicalHistoryRequest(
            CompanyId: 1,
            WorkerId: 101,
            WorkerEmployeeNumber: "EMP-0101",
            WorkerFullName: "Carlos Mendoza Ramos",
            WorkerJobRole: "Operador de Carretera",
            EvaluationDate: DateTime.UtcNow,
            WorkerAge: 38,
            Gender: "M",
            BloodType: "O+",
            ResponsibleDoctor: "Dra. Laura Escamilla",
            MedicalLicenseNumber: "MED-987654",
            SystolicPressure: 118,
            DiastolicPressure: 78,
            HeartRateBpm: 72,
            GlucoseMgDl: 95,
            WeightKg: 78.5m,
            HeightCm: 175m,
            VisualAcuityLeftEye: 1.0m,
            VisualAcuityRightEye: 0.9m,
            ToxicologyResult: ToxicologyTestResult.Negativo,
            ToxicologySubstancesTested: "THC, COC, AMP, MET, BZO",
            RequiresCorrectiveLenses: false,
            ClinicalDiagnosis: "Operador en óptimas condiciones físicas y psicométricas.",
            MedicalObservations: "Sin hallazgos clínicos relevantes.",
            ReviewDetails: new List<CreateClinicalReviewDetailRequest>
            {
                new(1, "Sistema Cardiovascular", 11, "Presión y Pulso", true, false, "Ritmo regular normal")
            }
        );

        var result = await _service.CreateClinicalEvaluationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.WorkerFullName.Should().Be("Carlos Mendoza Ramos");
        result.Value.AptitudeStatus.Should().Be(PsychophysicalAptitudeStatus.Apto);
        result.Value.BodyMassIndex.Should().Be(25.63m);
        result.Value.NextEvaluationDueDate.Should().BeAfter(DateTime.UtcNow.AddDays(300));
        result.Value.ReviewDetails.Should().HaveCount(1);
    }

    [Fact]
    public async Task RegisterClinicalEvaluation_WithLenses_CalculatesStatusAptoConRestricciones()
    {
        var request = new CreateWorkerClinicalHistoryRequest(
            CompanyId: 1,
            WorkerId: 102,
            WorkerEmployeeNumber: "EMP-0102",
            WorkerFullName: "Héctor Valenzuela Ríos",
            WorkerJobRole: "Operador Foráneo",
            EvaluationDate: DateTime.UtcNow,
            WorkerAge: 45,
            Gender: "M",
            BloodType: "A+",
            ResponsibleDoctor: "Dr. Roberto Casas",
            MedicalLicenseNumber: "MED-543210",
            SystolicPressure: 125,
            DiastolicPressure: 82,
            HeartRateBpm: 76,
            GlucoseMgDl: 105,
            WeightKg: 85.0m,
            HeightCm: 170m,
            VisualAcuityLeftEye: 0.8m,
            VisualAcuityRightEye: 0.8m,
            ToxicologyResult: ToxicologyTestResult.Negativo,
            ToxicologySubstancesTested: "5 Paneles",
            RequiresCorrectiveLenses: true,
            ClinicalDiagnosis: "Ametropía corregida.",
            MedicalObservations: "Uso obligatorio de lentes graduados durante conducción.",
            ReviewDetails: null
        );

        var result = await _service.CreateClinicalEvaluationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AptitudeStatus.Should().Be(PsychophysicalAptitudeStatus.AptoConRestricciones);
        result.Value.RequiresCorrectiveLenses.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterClinicalEvaluation_WithToxicologyMandatory_FailsWhenToxicologyNoAplica()
    {
        var request = new CreateWorkerClinicalHistoryRequest(
            CompanyId: 2,
            WorkerId: 103,
            WorkerEmployeeNumber: "EMP-0103",
            WorkerFullName: "Jorge Salinas Treviño",
            WorkerJobRole: "Operador Hazmat",
            EvaluationDate: DateTime.UtcNow,
            WorkerAge: 35,
            Gender: "M",
            BloodType: "O+",
            ResponsibleDoctor: "Dra. Laura Escamilla",
            MedicalLicenseNumber: "MED-987654",
            SystolicPressure: 120,
            DiastolicPressure: 80,
            HeartRateBpm: 70,
            GlucoseMgDl: 90,
            WeightKg: 75.0m,
            HeightCm: 172m,
            VisualAcuityLeftEye: 1.0m,
            VisualAcuityRightEye: 1.0m,
            ToxicologyResult: ToxicologyTestResult.NoAplica,
            ToxicologySubstancesTested: string.Empty,
            RequiresCorrectiveLenses: false,
            ClinicalDiagnosis: "Sin antidoping",
            MedicalObservations: string.Empty,
            ReviewDetails: null
        );

        var result = await _service.CreateClinicalEvaluationAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("prueba toxicológica (antidoping) es obligatoria");
    }

    [Fact]
    public async Task IssuePrescription_ValidHistory_CreatesPrescriptionWithFolio()
    {
        var evalReq = new CreateWorkerClinicalHistoryRequest(
            CompanyId: 1,
            WorkerId: 104,
            WorkerEmployeeNumber: "EMP-0104",
            WorkerFullName: "Guillermo Pérez Soto",
            WorkerJobRole: "Mecánico Diesel",
            EvaluationDate: DateTime.UtcNow,
            WorkerAge: 32,
            Gender: "M",
            BloodType: "B+",
            ResponsibleDoctor: "Dr. Ernesto Vidal",
            MedicalLicenseNumber: "MED-112233",
            SystolicPressure: 120,
            DiastolicPressure: 80,
            HeartRateBpm: 75,
            GlucoseMgDl: 92,
            WeightKg: 77.0m,
            HeightCm: 175m,
            VisualAcuityLeftEye: 1.0m,
            VisualAcuityRightEye: 1.0m,
            ToxicologyResult: ToxicologyTestResult.Negativo,
            ToxicologySubstancesTested: "5 Paneles",
            RequiresCorrectiveLenses: false,
            ClinicalDiagnosis: "Lumbalgia mecánica aguda por esfuerzo.",
            MedicalObservations: "Reposo relativo y medicación.",
            ReviewDetails: null
        );

        var evalResult = await _service.CreateClinicalEvaluationAsync(evalReq);
        evalResult.IsSuccess.Should().BeTrue();

        var rxReq = new CreateWorkerPrescriptionRequest(
            ClinicalHistoryId: evalResult.Value.Id,
            MedicationName: "Ketorolaco con Tramadol 10mg/25mg",
            DosageAndFrequency: "1 tableta cada 12 horas",
            TreatmentDurationDays: 5,
            Instructions: "Tomar con alimentos. Evitar manejar maquinaria pesada.",
            ContraindicatedForDriving: true
        );

        var rxResult = await _service.IssuePrescriptionAsync(rxReq);

        rxResult.IsSuccess.Should().BeTrue();
        rxResult.Value.PrescriptionFolio.Should().StartWith("RX-");
        rxResult.Value.MedicationName.Should().Be("Ketorolaco con Tramadol 10mg/25mg");
        rxResult.Value.ContraindicatedForDriving.Should().BeTrue();

        var listResult = await _service.GetPrescriptionsByHistoryIdAsync(evalResult.Value.Id);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetKpiSummary_CalculatesMetricsCorrectly()
    {
        var evalReq = new CreateWorkerClinicalHistoryRequest(
            CompanyId: 1,
            WorkerId: 701,
            WorkerEmployeeNumber: "OP-0701",
            WorkerFullName: "Pedro Infante Cruz",
            WorkerJobRole: "Operador de Carretera",
            EvaluationDate: DateTime.UtcNow,
            WorkerAge: 40,
            Gender: "M",
            BloodType: "O+",
            ResponsibleDoctor: "Dr. Laura Escamilla",
            MedicalLicenseNumber: "MED-987654",
            SystolicPressure: 115,
            DiastolicPressure: 75,
            HeartRateBpm: 68,
            GlucoseMgDl: 90,
            WeightKg: 80.0m,
            HeightCm: 178m,
            VisualAcuityLeftEye: 1.0m,
            VisualAcuityRightEye: 1.0m,
            ToxicologyResult: ToxicologyTestResult.Negativo,
            ToxicologySubstancesTested: "5 Paneles",
            RequiresCorrectiveLenses: false,
            ClinicalDiagnosis: "Apto",
            MedicalObservations: string.Empty,
            ReviewDetails: null
        );

        await _service.CreateClinicalEvaluationAsync(evalReq);

        var kpis = await _service.GetKpiSummaryAsync(1);

        kpis.IsSuccess.Should().BeTrue();
        kpis.Value.TotalClinicalEvaluationsCount.Should().BeGreaterOrEqualTo(1);
        kpis.Value.FitDriversCount.Should().BeGreaterOrEqualTo(1);
        kpis.Value.DriverFitnessRatePercentage.Should().Be(100.0m);
    }
}
