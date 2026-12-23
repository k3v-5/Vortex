using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart36Async(CancellationToken cancellationToken)
    {

        var f39Exam1 = new DriverMedicalExam
        {
            CompanyId = 1,
            ExamFolio = "MED-20261014-0001",
            EmployeeId = 101,
            EmployeeFullName = "Juan Pérez Morales (Operador Foráneo)",
            EmployeeRfc = "PEMJ840512AB3",
            EmployeeCurp = "PEMJ840512HDFRRN04",
            Age = 42,
            Gender = "MASCULINO",
            ExamType = MedicalExamType.AnnualPeriodicSct,
            ExamDateUtc = DateTime.UtcNow.AddDays(-15),
            ExpirationDateUtc = DateTime.UtcNow.AddMonths(12).AddDays(-15),
            SystolicBloodPressure = 122,
            DiastolicBloodPressure = 80,
            HeartRateBpm = 72,
            FastingGlucoseMgDl = 92.5m,
            WeightKg = 84.0m,
            HeightCm = 175.0m,
            BodyMassIndex = 27.43m,
            VisualAcuityRightEye = "20/20",
            VisualAcuityLeftEye = "20/25",
            CorrectiveLensesRequired = true,
            EpworthSleepinessScore = 4,
            MedicalFitnessResult = MedicalFitnessStatus.ConditionallyFitWithGlasses,
            ExaminingPhysicianName = "Dra. Mariana Garza Villarreal",
            PhysicianProfessionalLicense = "CED-PROF-8921475",
            ClinicalObservations = "Operador en óptimo estado de salud general. Apto para autotransporte federal de carga condicionante a uso obligatorio de anteojos graduados en ruta.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-15)
        };

        f39Exam1.EvaluationCriteria.Add(new MedicalExamCriterionDetail
        {
            CompanyId = 1,
            CategoryName = "Aparato Cardiovascular",
            CriterionName = "Electrocardiograma y Ritmo Cardíaco",
            IsNormal = true,
            FindingNotes = "Ritmo sinusal normal, 72 lpm, sin soplos ni arritmias.",
            RequiresFollowUp = false
        });

        f39Exam1.EvaluationCriteria.Add(new MedicalExamCriterionDetail
        {
            CompanyId = 1,
            CategoryName = "Agudeza Visual",
            CriterionName = "Campimetría y Visión Cromática",
            IsNormal = true,
            FindingNotes = "Visión corregida 20/20 con lente bifocal; discriminación de colores perfecta para señalización vial.",
            RequiresFollowUp = false
        });

        var f39Exam2 = new DriverMedicalExam
        {
            CompanyId = 2,
            ExamFolio = "MED-20261014-0002",
            EmployeeId = 102,
            EmployeeFullName = "Mario González Elizondo (Operador Seguridad)",
            EmployeeRfc = "GOEM780918XY9",
            EmployeeCurp = "GOEM780918HNLRLR01",
            Age = 47,
            Gender = "MASCULINO",
            ExamType = MedicalExamType.AnnualPeriodicSct,
            ExamDateUtc = DateTime.UtcNow.AddDays(-3),
            ExpirationDateUtc = DateTime.UtcNow.AddDays(30),
            SystolicBloodPressure = 152,
            DiastolicBloodPressure = 96,
            HeartRateBpm = 88,
            FastingGlucoseMgDl = 118.0m,
            WeightKg = 98.5m,
            HeightCm = 170.0m,
            BodyMassIndex = 34.08m,
            VisualAcuityRightEye = "20/20",
            VisualAcuityLeftEye = "20/20",
            CorrectiveLensesRequired = false,
            EpworthSleepinessScore = 8,
            MedicalFitnessResult = MedicalFitnessStatus.TemporarilySuspended,
            ExaminingPhysicianName = "Dr. Héctor Treviño Leal",
            PhysicianProfessionalLicense = "CED-PROF-5612984",
            ClinicalObservations = "Hipertensión reactiva etapa 1 (152/96 mmHg). Suspensión temporal preventiva de ruta foránea. Canalizado a medicina interna para ajuste antihipertensivo y revaloración en 15 días.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
        };

        var f39Drug1 = new DrugAlcoholTestRecord
        {
            CompanyId = 1,
            TestFolio = "TOX-20261014-0001",
            EmployeeId = 101,
            EmployeeFullName = "Juan Pérez Morales (Operador Foráneo)",
            Reason = DrugAlcoholTestReason.RandomPeriodic,
            TestType = DrugTestType.DrugUrinePanel5Sct,
            TestDateUtc = DateTime.UtcNow.AddDays(-10),
            BreathAlcoholLevel = 0.0000m,
            IsAlcoholNegative = true,
            SubstancesDetectedSummary = "Negativo a las 5 sustancias (THC, Cocaína, Opiáceos, Anfetaminas, Metanfetaminas)",
            ResultStatus = DrugTestResultStatus.NegativeClean,
            CertifiedLaboratoryName = "Laboratorios Médicos Chopo Monterrey",
            ChainOfCustodyFolio = "CC-CH-2026-8819",
            MedicalReviewOfficerName = "Dr. Santiago Benavides MRO",
            AdministrativeAction = SubstanceActionTaken.ClearedForDispatch,
            IsClearinghouseReported = false,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
        };

        var f39Drug2 = new DrugAlcoholTestRecord
        {
            CompanyId = 2,
            TestFolio = "TOX-20261014-0002",
            EmployeeId = 103,
            EmployeeFullName = "Pedro Ramírez Ortiz (Operador Transfronterizo FAST)",
            Reason = DrugAlcoholTestReason.RandomPeriodic,
            TestType = DrugTestType.DrugUrinePanel10Dot,
            TestDateUtc = DateTime.UtcNow.AddDays(-5),
            BreathAlcoholLevel = 0.0000m,
            IsAlcoholNegative = true,
            SubstancesDetectedSummary = "Negativo a panel extendido 10 sustancias DOT FMCSA 49 CFR Part 40",
            ResultStatus = DrugTestResultStatus.NegativeClean,
            CertifiedLaboratoryName = "Quest Diagnostics Monterrey / Laredo",
            ChainOfCustodyFolio = "CC-QD-2026-9044",
            MedicalReviewOfficerName = "Dr. Robert J. Vance MD MRO Certified",
            AdministrativeAction = SubstanceActionTaken.ClearedForDispatch,
            IsClearinghouseReported = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-5)
        };

        var f39Dis1 = new OccupationalDisabilityRecord
        {
            CompanyId = 1,
            ImssFolio = "IMSS-ST7-2026-9921",
            EmployeeId = 104,
            EmployeeFullName = "Carlos Hernández Lozano (Mecánico de Patio)",
            DisabilityType = DisabilityType.WorkAccidentST7,
            StartDate = DateTime.UtcNow.AddDays(-8),
            EndDate = DateTime.UtcNow.AddDays(6),
            AuthorizedDays = 14,
            MedicalDiagnosisCie10 = "S83.2 - Desgarro de menisco actual en rodilla derecha por esfuerzo de torsión",
            TreatingDoctorName = "Dr. Rogelio Montemayor (IMSS Traumatología)",
            ImssClinicNumber = "HGZ No. 33 IMSS Monterrey",
            Status = DisabilityStatus.AuthorizedByHR,
            AuthorizedByHrUser = "Lic. Andrea Garza (Jefa de RRHH)",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-7),
            HasAccidentInvestigationReport = true,
            SubsidyPercentage = 100.00m,
            ClinicalEvidenceUrl = "https://storage.vortex.com/docs/imss/st7_carlos_hernandez_signed.pdf",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-8)
        };

        var f39Fatigue1 = new DriverFatigueAssessmentNOM087
        {
            CompanyId = 1,
            AssessmentFolio = "FAT-20261014-0001",
            EmployeeId = 101,
            EmployeeFullName = "Juan Pérez Morales (Operador Foráneo)",
            VehicleEconomicNumber = "T-101",
            AssessmentDateUtc = DateTime.UtcNow.AddHours(-2),
            ConsecutiveRestHours = 9.5m,
            AccumulatedDrivingHoursLast24 = 3.0m,
            BreathAlcoholReading = 0.0000m,
            SystolicBp = 120,
            DiastolicBp = 80,
            FatigueScore = 1,
            Nom087ComplianceStatus = Nom087FatigueStatus.FitToDriveClear,
            InspectorOrDoctorName = "Dr. Alberto Garza Peña (Médico de Guardia Patio)",
            DispatchGateCleared = true,
            CreatedAtUtc = DateTime.UtcNow.AddHours(-2)
        };

        var f39Rx1 = new OccupationalConsultationPrescription
        {
            CompanyId = 1,
            PrescriptionFolio = "RX-20261014-0001",
            EmployeeId = 101,
            EmployeeFullName = "Juan Pérez Morales (Operador Foráneo)",
            ConsultationDateUtc = DateTime.UtcNow.AddDays(-2),
            ChiefComplaint = "Cefalea leve tensional y congestión nasal sin fiebre.",
            DiagnosisCie10 = "J00 - Rinofaringitis aguda (resfriado común)",
            PrescribedMedications = "Paracetamol 500mg c/8hrs por 3 días; Solución salina nasal. (Sin antihistamínicos sedantes, apto para conducción).",
            IsSedativeDrowsinessRisk = false,
            RestDaysGiven = 0,
            TreatingDoctorName = "Dr. Alberto Garza Peña",
            DoctorLicenseNumber = "CED-PROF-7821634",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
        };

        _context.DriverMedicalExams.Add(f39Exam1);
        _context.DriverMedicalExams.Add(f39Exam2);
        _context.DrugAlcoholTestRecords.Add(f39Drug1);
        _context.DrugAlcoholTestRecords.Add(f39Drug2);
        _context.OccupationalDisabilityRecords.Add(f39Dis1);
        _context.DriverFatigueAssessmentsNOM087.Add(f39Fatigue1);
        _context.OccupationalConsultationPrescriptions.Add(f39Rx1);
    }
}
