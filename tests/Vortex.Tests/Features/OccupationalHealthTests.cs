using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class OccupationalHealthTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly IOccupationalHealthService _service;

    public OccupationalHealthTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"OccupationalHealthTestsDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IOccupationalHealthPolicy>(It.Is<int>(id => id == 2)))
            .Returns(new StrictProfileOccupationalHealthPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IOccupationalHealthPolicy>(It.Is<int>(id => id != 2)))
            .Returns(new DefaultOccupationalHealthPolicy());

        _service = new OccupationalHealthService(
            _dbContext,
            _policyProviderMock.Object,
            new CreateDriverMedicalExamDtoValidator(),
            new AddMedicalExamCriterionDtoValidator(),
            new CreateDrugAlcoholTestDtoValidator(),
            new CreateOccupationalDisabilityDtoValidator(),
            new AuthorizeDisabilityDtoValidator(),
            new CreateFatigueAssessmentDtoValidator(),
            new CreateConsultationPrescriptionDtoValidator()
        );
    }

    [Fact]
    public async Task CreateMedicalExam_CalculatesBmi_AndEvaluatesFitForDuty()
    {
        var dto = new CreateDriverMedicalExamDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez Morales",
            EmployeeRfc: "PEMJ840512AB3",
            EmployeeCurp: "PEMJ840512HDFRRN04",
            Age: 42,
            Gender: "MASCULINO",
            ExamType: MedicalExamType.AnnualPeriodicSct,
            ExamDateUtc: DateTime.UtcNow,
            SystolicBloodPressure: 120,
            DiastolicBloodPressure: 80,
            HeartRateBpm: 70,
            FastingGlucoseMgDl: 90.0m,
            WeightKg: 80.0m,
            HeightCm: 175.0m,
            VisualAcuityRightEye: "20/20",
            VisualAcuityLeftEye: "20/20",
            CorrectiveLensesRequired: false,
            EpworthSleepinessScore: 3,
            ExaminingPhysicianName: "Dra. Mariana Garza",
            PhysicianProfessionalLicense: "CED-88231",
            ClinicalObservations: "Operador sano y apto sin observaciones."
        );

        var result = await _service.CreateMedicalExamAsync(dto);

        result.Should().NotBeNull();
        result.ExamFolio.Should().StartWith("MED-");
        result.BodyMassIndex.Should().BeApproximately(26.12m, 0.05m);
        result.MedicalFitnessResult.Should().Be(MedicalFitnessStatus.FitForDuty);
        result.ExpirationDateUtc.Should().BeAfter(result.ExamDateUtc);
    }

    [Fact]
    public async Task CreateMedicalExam_SuspendsDriver_WhenBloodPressureExceedsPolicyLimit()
    {
        var dto = new CreateDriverMedicalExamDto(
            CompanyId: 1,
            EmployeeId: 102,
            EmployeeFullName: "Mario González",
            EmployeeRfc: "GOEM780918XY9",
            EmployeeCurp: "GOEM780918HNLRLR01",
            Age: 48,
            Gender: "MASCULINO",
            ExamType: MedicalExamType.AnnualPeriodicSct,
            ExamDateUtc: DateTime.UtcNow,
            SystolicBloodPressure: 165, 
            DiastolicBloodPressure: 102,
            HeartRateBpm: 88,
            FastingGlucoseMgDl: 120.0m,
            WeightKg: 95.0m,
            HeightCm: 170.0m,
            VisualAcuityRightEye: "20/20",
            VisualAcuityLeftEye: "20/20",
            CorrectiveLensesRequired: false,
            EpworthSleepinessScore: 7,
            ExaminingPhysicianName: "Dr. Héctor Treviño",
            PhysicianProfessionalLicense: "CED-56129",
            ClinicalObservations: "Crisis hipertensiva en reposo."
        );

        var result = await _service.CreateMedicalExamAsync(dto);

        result.MedicalFitnessResult.Should().Be(MedicalFitnessStatus.TemporarilySuspended);
    }

    [Fact]
    public async Task CreateMedicalExam_SetsConditionallyFit_WhenGlassesRequired()
    {
        var dto = new CreateDriverMedicalExamDto(
            CompanyId: 1,
            EmployeeId: 103,
            EmployeeFullName: "Roberto Cantú",
            EmployeeRfc: "CARR850214KJ1",
            EmployeeCurp: "CARR850214HDFRRN09",
            Age: 39,
            Gender: "MASCULINO",
            ExamType: MedicalExamType.AnnualPeriodicSct,
            ExamDateUtc: DateTime.UtcNow,
            SystolicBloodPressure: 118,
            DiastolicBloodPressure: 78,
            HeartRateBpm: 68,
            FastingGlucoseMgDl: 88.0m,
            WeightKg: 74.0m,
            HeightCm: 172.0m,
            VisualAcuityRightEye: "20/30",
            VisualAcuityLeftEye: "20/40",
            CorrectiveLensesRequired: true,
            EpworthSleepinessScore: 2,
            ExaminingPhysicianName: "Dra. Mariana Garza",
            PhysicianProfessionalLicense: "CED-88231",
            ClinicalObservations: "Requiere lentes graduados para conducir."
        );

        var result = await _service.CreateMedicalExamAsync(dto);

        result.MedicalFitnessResult.Should().Be(MedicalFitnessStatus.ConditionallyFitWithGlasses);
    }

    [Fact]
    public async Task AddCriterionToExam_AddsDetailCorrectly()
    {
        var exam = await _service.CreateMedicalExamAsync(new CreateDriverMedicalExamDto(
            1, 101, "Juan Pérez", "PEMJ840512AB3", "PEMJ840512HDFRRN04", 42, "MASCULINO",
            MedicalExamType.AnnualPeriodicSct, DateTime.UtcNow, 120, 80, 70, 90m, 80m, 175m,
            "20/20", "20/20", false, 1, "Dr. Garza", "CED-1234", "Observaciones"
        ));

        var criterionDto = new AddMedicalExamCriterionDto(
            CategoryName: "Cardiovascular",
            CriterionName: "Prueba de esfuerzo ergométrica",
            IsNormal: true,
            FindingNotes: "Respuesta cronotrópica adecuada, sin isquemia.",
            RequiresFollowUp: false
        );

        var updatedExam = await _service.AddCriterionToExamAsync(exam.Id, criterionDto);

        updatedExam.CriteriaCount.Should().Be(1);
    }

    [Fact]
    public async Task CreateDrugAlcoholTest_SetsNegativeClean_AndClearedForDispatch()
    {
        var dto = new CreateDrugAlcoholTestDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez Morales",
            Reason: DrugAlcoholTestReason.RandomPeriodic,
            TestType: DrugTestType.DrugUrinePanel5Sct,
            TestDateUtc: DateTime.UtcNow,
            BreathAlcoholLevel: 0.0000m,
            SubstancesDetectedSummary: "Negativo a reactivos SCT",
            ResultStatus: DrugTestResultStatus.NegativeClean,
            CertifiedLaboratoryName: "Laboratorio Chopo",
            ChainOfCustodyFolio: "CC-2026-001",
            MedicalReviewOfficerName: "Dr. Benavides MRO",
            AdministrativeAction: SubstanceActionTaken.ClearedForDispatch,
            IsClearinghouseReported: false
        );

        var result = await _service.CreateDrugAlcoholTestAsync(dto);

        result.Should().NotBeNull();
        result.TestFolio.Should().StartWith("TOX-");
        result.IsAlcoholNegative.Should().BeTrue();
        result.AdministrativeAction.Should().Be(SubstanceActionTaken.ClearedForDispatch);
    }

    [Fact]
    public async Task CreateDrugAlcoholTest_SuspendsDriver_WhenAlcoholDetected()
    {
        var dto = new CreateDrugAlcoholTestDto(
            CompanyId: 1,
            EmployeeId: 105,
            EmployeeFullName: "Raúl Soto",
            Reason: DrugAlcoholTestReason.PostAccidentMandatory,
            TestType: DrugTestType.BreathalyzerAlcohol,
            TestDateUtc: DateTime.UtcNow,
            BreathAlcoholLevel: 0.0350m, 
            SubstancesDetectedSummary: "Presencia de etanol en aliento",
            ResultStatus: DrugTestResultStatus.PositiveConfirmed,
            CertifiedLaboratoryName: "Toxicología Monterrey",
            ChainOfCustodyFolio: "CC-2026-099",
            MedicalReviewOfficerName: "Dr. Benavides MRO",
            AdministrativeAction: SubstanceActionTaken.ClearedForDispatch, 
            IsClearinghouseReported: true
        );

        var result = await _service.CreateDrugAlcoholTestAsync(dto);

        result.IsAlcoholNegative.Should().BeFalse();
        result.AdministrativeAction.Should().Be(SubstanceActionTaken.SuspendedPendingConfirmation);
    }

    [Fact]
    public async Task CreateDisability_AndAuthorize_UpdatesStatusToAuthorized()
    {
        var dto = new CreateOccupationalDisabilityDto(
            CompanyId: 1,
            ImssFolio: "IMSS-ST7-2026-1122",
            EmployeeId: 104,
            EmployeeFullName: "Carlos Hernández",
            DisabilityType: DisabilityType.WorkAccidentST7,
            StartDate: DateTime.UtcNow,
            EndDate: DateTime.UtcNow.AddDays(7),
            AuthorizedDays: 7,
            MedicalDiagnosisCie10: "S83.2 - Meniscopatía traumática",
            TreatingDoctorName: "Dr. Montemayor",
            ImssClinicNumber: "HGZ 33",
            HasAccidentInvestigationReport: true,
            SubsidyPercentage: 100.00m,
            ClinicalEvidenceUrl: "https://docs.vortex.com/st7.pdf"
        );

        var created = await _service.CreateDisabilityAsync(dto);
        created.Status.Should().Be(DisabilityStatus.PendingApproval);

        var authDto = new AuthorizeDisabilityDto(
            AuthorizedByHrUser: "Lic. Andrea Garza",
            Approve: true,
            RejectionNotes: null
        );

        var authorized = await _service.AuthorizeDisabilityAsync(created.Id, authDto);

        authorized.Status.Should().Be(DisabilityStatus.AuthorizedByHR);
        authorized.AuthorizedByHrUser.Should().Be("Lic. Andrea Garza");
        authorized.AuthorizedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateFatigueAssessment_PassesNOM087_WhenRestAndHoursComply()
    {
        var dto = new CreateFatigueAssessmentDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez",
            VehicleEconomicNumber: "T-101",
            ConsecutiveRestHours: 9.0m, 
            AccumulatedDrivingHoursLast24: 4.0m,
            BreathAlcoholReading: 0.0000m,
            SystolicBp: 120,
            DiastolicBp: 80,
            FatigueScore: 2,
            InspectorOrDoctorName: "Dr. Garza"
        );

        var result = await _service.CreateFatigueAssessmentAsync(dto);

        result.Nom087ComplianceStatus.Should().Be(Nom087FatigueStatus.FitToDriveClear);
        result.DispatchGateCleared.Should().BeTrue();
    }

    [Fact]
    public async Task CreateFatigueAssessment_FailsNOM087_WhenInsufficientRestHours()
    {
        var dto = new CreateFatigueAssessmentDto(
            CompanyId: 1,
            EmployeeId: 106,
            EmployeeFullName: "Esteban Quiroga",
            VehicleEconomicNumber: "T-102",
            ConsecutiveRestHours: 5.0m, 
            AccumulatedDrivingHoursLast24: 11.0m,
            BreathAlcoholReading: 0.0000m,
            SystolicBp: 130,
            DiastolicBp: 85,
            FatigueScore: 6,
            InspectorOrDoctorName: "Dr. Garza"
        );

        var result = await _service.CreateFatigueAssessmentAsync(dto);

        result.Nom087ComplianceStatus.Should().Be(Nom087FatigueStatus.UnfitFatigueViolation);
        result.DispatchGateCleared.Should().BeFalse();
    }

    [Fact]
    public async Task CreatePrescription_StoresMedication_AndGeneratesFolio()
    {
        var dto = new CreateConsultationPrescriptionDto(
            CompanyId: 1,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez",
            ChiefComplaint: "Molestia faríngea leve",
            DiagnosisCie10: "J02.9 - Faringitis aguda",
            PrescribedMedications: "Amoxicilina 500mg, Paracetamol 500mg (No sedante)",
            IsSedativeDrowsinessRisk: false,
            RestDaysGiven: 0,
            TreatingDoctorName: "Dr. Alberto Garza",
            DoctorLicenseNumber: "CED-78216"
        );

        var result = await _service.CreatePrescriptionAsync(dto);

        result.PrescriptionFolio.Should().StartWith("RX-");
        result.IsSedativeDrowsinessRisk.Should().BeFalse();
    }
}
