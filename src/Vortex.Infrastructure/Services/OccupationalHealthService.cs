using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthService : IOccupationalHealthService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateDriverMedicalExamDto> _createMedicalExamValidator;
    private readonly IValidator<AddMedicalExamCriterionDto> _addCriterionValidator;
    private readonly IValidator<CreateDrugAlcoholTestDto> _createDrugTestValidator;
    private readonly IValidator<CreateOccupationalDisabilityDto> _createDisabilityValidator;
    private readonly IValidator<AuthorizeDisabilityDto> _authorizeDisabilityValidator;
    private readonly IValidator<CreateFatigueAssessmentDto> _createFatigueValidator;
    private readonly IValidator<CreateConsultationPrescriptionDto> _createPrescriptionValidator;

    public OccupationalHealthService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateDriverMedicalExamDto> createMedicalExamValidator,
        IValidator<AddMedicalExamCriterionDto> addCriterionValidator,
        IValidator<CreateDrugAlcoholTestDto> createDrugTestValidator,
        IValidator<CreateOccupationalDisabilityDto> createDisabilityValidator,
        IValidator<AuthorizeDisabilityDto> authorizeDisabilityValidator,
        IValidator<CreateFatigueAssessmentDto> createFatigueValidator,
        IValidator<CreateConsultationPrescriptionDto> createPrescriptionValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _createMedicalExamValidator = createMedicalExamValidator;
        _addCriterionValidator = addCriterionValidator;
        _createDrugTestValidator = createDrugTestValidator;
        _createDisabilityValidator = createDisabilityValidator;
        _authorizeDisabilityValidator = authorizeDisabilityValidator;
        _createFatigueValidator = createFatigueValidator;
        _createPrescriptionValidator = createPrescriptionValidator;
    }

    public async Task<OccupationalHealthSummaryDto> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var totalExams = await _dbContext.DriverMedicalExams
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var activeDisabilities = await _dbContext.OccupationalDisabilityRecords
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted && (x.Status == DisabilityStatus.PendingApproval || x.Status == DisabilityStatus.AuthorizedByHR), ct);

        var totalDrugTests = await _dbContext.DrugAlcoholTestRecords
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var nom087Passes = await _dbContext.DriverFatigueAssessmentsNOM087
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.DispatchGateCleared, ct);

        var fitDrivers = await _dbContext.DriverMedicalExams
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted && (x.MedicalFitnessResult == MedicalFitnessStatus.FitForDuty || x.MedicalFitnessResult == MedicalFitnessStatus.ConditionallyFitWithGlasses), ct);

        var suspendedDrivers = await _dbContext.DriverMedicalExams
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted && (x.MedicalFitnessResult == MedicalFitnessStatus.UnfitForDuty || x.MedicalFitnessResult == MedicalFitnessStatus.TemporarilySuspended), ct);

        return new OccupationalHealthSummaryDto(
            totalExams,
            activeDisabilities,
            totalDrugTests,
            nom087Passes,
            fitDrivers,
            suspendedDrivers
        );
    }

    public async Task<IReadOnlyList<DriverMedicalExamDto>> GetMedicalExamsAsync(int companyId, string? filter = null, MedicalFitnessStatus? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.DriverMedicalExams
            .Include(x => x.EvaluationCriteria)
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(x => x.ExamFolio.ToLower().Contains(term) ||
                                     x.EmployeeFullName.ToLower().Contains(term) ||
                                     x.EmployeeRfc.ToLower().Contains(term) ||
                                     x.ExaminingPhysicianName.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.MedicalFitnessResult == status.Value);
        }

        var list = await query.OrderByDescending(x => x.ExamDateUtc).ToListAsync(ct);
        return list.Select(MapToExamDto).ToList();
    }

    public async Task<DriverMedicalExamDto?> GetMedicalExamByIdAsync(int id, CancellationToken ct = default)
    {
        var exam = await _dbContext.DriverMedicalExams
            .Include(x => x.EvaluationCriteria)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        return exam == null ? null : MapToExamDto(exam);
    }

    public async Task<DriverMedicalExamDto> CreateMedicalExamAsync(CreateDriverMedicalExamDto dto, CancellationToken ct = default)
    {
        var validation = await _createMedicalExamValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var policy = _policyProvider.GetPolicy<IOccupationalHealthPolicy>(dto.CompanyId);

        decimal heightM = dto.HeightCm / 100.0m;
        decimal bmi = heightM > 0 ? Math.Round(dto.WeightKg / (heightM * heightM), 2) : 0;

        var fitnessResult = policy.EvaluateVitalsFitness(
            dto.SystolicBloodPressure,
            dto.DiastolicBloodPressure,
            bmi,
            dto.CorrectiveLensesRequired
        );

        int countToday = await _dbContext.DriverMedicalExams.CountAsync(x => x.CompanyId == dto.CompanyId, ct);
        string folio = $"MED-{DateTime.UtcNow:yyyyMMdd}-{countToday + 1:D4}";
        var expiration = dto.ExamDateUtc.AddMonths(policy.PeriodicExamValidityMonths);

        var exam = new DriverMedicalExam
        {
            CompanyId = dto.CompanyId,
            ExamFolio = folio,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName,
            EmployeeRfc = dto.EmployeeRfc,
            EmployeeCurp = dto.EmployeeCurp,
            Age = dto.Age,
            Gender = dto.Gender,
            ExamType = dto.ExamType,
            ExamDateUtc = dto.ExamDateUtc,
            ExpirationDateUtc = expiration,
            SystolicBloodPressure = dto.SystolicBloodPressure,
            DiastolicBloodPressure = dto.DiastolicBloodPressure,
            HeartRateBpm = dto.HeartRateBpm,
            FastingGlucoseMgDl = dto.FastingGlucoseMgDl,
            WeightKg = dto.WeightKg,
            HeightCm = dto.HeightCm,
            BodyMassIndex = bmi,
            VisualAcuityRightEye = dto.VisualAcuityRightEye,
            VisualAcuityLeftEye = dto.VisualAcuityLeftEye,
            CorrectiveLensesRequired = dto.CorrectiveLensesRequired,
            EpworthSleepinessScore = dto.EpworthSleepinessScore,
            MedicalFitnessResult = fitnessResult,
            ExaminingPhysicianName = dto.ExaminingPhysicianName,
            PhysicianProfessionalLicense = dto.PhysicianProfessionalLicense,
            ClinicalObservations = dto.ClinicalObservations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.DriverMedicalExams.Add(exam);
        await _dbContext.SaveChangesAsync(ct);

        return MapToExamDto(exam);
    }

    public async Task<DriverMedicalExamDto> AddCriterionToExamAsync(int examId, AddMedicalExamCriterionDto dto, CancellationToken ct = default)
    {
        var validation = await _addCriterionValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var exam = await _dbContext.DriverMedicalExams
            .Include(x => x.EvaluationCriteria)
            .FirstOrDefaultAsync(x => x.Id == examId && !x.IsDeleted, ct);

        if (exam == null)
            throw new KeyNotFoundException($"No se encontró el examen médico con ID {examId}.");

        var criterion = new MedicalExamCriterionDetail
        {
            CompanyId = exam.CompanyId,
            DriverMedicalExamId = exam.Id,
            CategoryName = dto.CategoryName,
            CriterionName = dto.CriterionName,
            IsNormal = dto.IsNormal,
            FindingNotes = dto.FindingNotes,
            RequiresFollowUp = dto.RequiresFollowUp,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.MedicalExamCriterionDetails.Add(criterion);
        await _dbContext.SaveChangesAsync(ct);

        return MapToExamDto(exam);
    }

    private static DriverMedicalExamDto MapToExamDto(DriverMedicalExam e) =>
        new(
            e.Id,
            e.CompanyId,
            e.ExamFolio,
            e.EmployeeId,
            e.EmployeeFullName,
            e.EmployeeRfc,
            e.EmployeeCurp,
            e.Age,
            e.Gender,
            e.ExamType,
            e.ExamDateUtc,
            e.ExpirationDateUtc,
            e.SystolicBloodPressure,
            e.DiastolicBloodPressure,
            e.HeartRateBpm,
            e.FastingGlucoseMgDl,
            e.WeightKg,
            e.HeightCm,
            e.BodyMassIndex,
            e.VisualAcuityRightEye,
            e.VisualAcuityLeftEye,
            e.CorrectiveLensesRequired,
            e.EpworthSleepinessScore,
            e.MedicalFitnessResult,
            e.ExaminingPhysicianName,
            e.PhysicianProfessionalLicense,
            e.ClinicalObservations,
            e.DigitalSignatureHash,
            e.EvaluationCriteria?.Count ?? 0
        );
}
