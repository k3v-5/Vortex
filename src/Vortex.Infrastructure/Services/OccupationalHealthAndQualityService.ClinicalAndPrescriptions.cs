using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthAndQualityService
{
    public async Task<Result<WorkerClinicalHistoryDto>> CreateClinicalEvaluationAsync(
        CreateWorkerClinicalHistoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _clinicalHistoryValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerClinicalHistoryDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _tenantPolicyProvider.GetPolicy<IOccupationalHealthAndQualityPolicy>(request.CompanyId);

        if (policy.IsToxicologyMandatory(request.CompanyId) && request.ToxicologyResult == ToxicologyTestResult.NoAplica)
            return Result<WorkerClinicalHistoryDto>.Failure("La prueba toxicológica (antidoping) es obligatoria bajo la política de seguridad laboral de la empresa.");

        decimal heightMeters = request.HeightCm > 0 ? request.HeightCm / 100m : 1.70m;
        decimal bmi = request.WeightKg > 0 && heightMeters > 0 ? Math.Round(request.WeightKg / (heightMeters * heightMeters), 2) : 24.5m;

        decimal avgAcuity = (request.VisualAcuityLeftEye + request.VisualAcuityRightEye) / 2m;
        bool isFit = policy.ValidateDriverFitness(
            request.SystolicPressure,
            request.DiastolicPressure,
            request.GlucoseMgDl,
            avgAcuity,
            request.ToxicologyResult);

        var aptitudeStatus = isFit
            ? (request.RequiresCorrectiveLenses ? PsychophysicalAptitudeStatus.AptoConRestricciones : PsychophysicalAptitudeStatus.Apto)
            : PsychophysicalAptitudeStatus.NoAptoTemporal;

        int validityDays = policy.GetClinicalEvaluationValidityDays(request.WorkerJobRole);
        var dueDate = request.EvaluationDate.AddDays(validityDays);

        var history = new WorkerClinicalHistory
        {
            CompanyId = request.CompanyId,
            WorkerId = request.WorkerId,
            WorkerEmployeeNumber = request.WorkerEmployeeNumber,
            WorkerFullName = request.WorkerFullName,
            WorkerJobRole = request.WorkerJobRole,
            EvaluationDate = request.EvaluationDate,
            WorkerAge = request.WorkerAge,
            Gender = request.Gender,
            BloodType = request.BloodType,
            ResponsibleDoctor = request.ResponsibleDoctor,
            MedicalLicenseNumber = request.MedicalLicenseNumber,
            SystolicPressure = request.SystolicPressure,
            DiastolicPressure = request.DiastolicPressure,
            HeartRateBpm = request.HeartRateBpm,
            GlucoseMgDl = request.GlucoseMgDl,
            WeightKg = request.WeightKg,
            HeightCm = request.HeightCm,
            BodyMassIndex = bmi,
            VisualAcuityLeftEye = request.VisualAcuityLeftEye,
            VisualAcuityRightEye = request.VisualAcuityRightEye,
            AptitudeStatus = aptitudeStatus,
            ToxicologyResult = request.ToxicologyResult,
            ToxicologySubstancesTested = request.ToxicologySubstancesTested,
            RequiresCorrectiveLenses = request.RequiresCorrectiveLenses,
            NextEvaluationDueDate = dueDate,
            ClinicalDiagnosis = request.ClinicalDiagnosis,
            MedicalObservations = request.MedicalObservations,
            Status = "ACTIVO"
        };

        if (request.ReviewDetails != null && request.ReviewDetails.Any())
        {
            foreach (var detail in request.ReviewDetails)
            {
                history.ReviewDetails.Add(new WorkerClinicalReviewDetail
                {
                    CategoryTypeId = detail.CategoryTypeId,
                    CategoryTypeName = detail.CategoryTypeName,
                    SubCategoryTypeId = detail.SubCategoryTypeId,
                    SubCategoryTypeName = detail.SubCategoryTypeName,
                    IsReviewed = detail.IsReviewed,
                    HasFindings = detail.HasFindings,
                    FindingsObservation = detail.FindingsObservation,
                    Status = "ACTIVO"
                });
            }
        }

        _context.WorkerClinicalHistories.Add(history);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<WorkerClinicalHistoryDto>.Success(MapHistoryToDto(history));
    }

    public async Task<Result<WorkerClinicalHistoryDto>> GetClinicalEvaluationByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var history = await _context.WorkerClinicalHistories
            .Include(h => h.ReviewDetails)
            .Include(h => h.Prescriptions)
            .FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

        if (history == null)
            return Result<WorkerClinicalHistoryDto>.Failure($"No se encontró la evaluación médica con ID {id}.");

        return Result<WorkerClinicalHistoryDto>.Success(MapHistoryToDto(history));
    }

    public async Task<Result<PagedResult<WorkerClinicalHistoryDto>>> GetClinicalEvaluationsPagedAsync(
        int companyId,
        int? workerId,
        PsychophysicalAptitudeStatus? aptitudeStatus,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.WorkerClinicalHistories
            .Include(h => h.ReviewDetails)
            .Include(h => h.Prescriptions)
            .AsNoTracking()
            .Where(h => companyId == 0 || h.CompanyId == companyId);

        if (workerId.HasValue && workerId.Value > 0)
            query = query.Where(h => h.WorkerId == workerId.Value);

        if (aptitudeStatus.HasValue)
            query = query.Where(h => h.AptitudeStatus == aptitudeStatus.Value);

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(h => h.EvaluationDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(h => MapHistoryToDto(h))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<WorkerClinicalHistoryDto>>.Success(
            new PagedResult<WorkerClinicalHistoryDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<WorkerMedicalPrescriptionDto>> IssuePrescriptionAsync(
        CreateWorkerPrescriptionRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _prescriptionValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerMedicalPrescriptionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var history = await _context.WorkerClinicalHistories
            .FirstOrDefaultAsync(h => h.Id == request.ClinicalHistoryId, cancellationToken);

        if (history == null)
            return Result<WorkerMedicalPrescriptionDto>.Failure($"No se encontró el historial médico asociado con ID {request.ClinicalHistoryId}.");

        string folio = $"RX-{history.Id:D5}-{DateTime.UtcNow.Ticks % 10000:D4}";

        var prescription = new WorkerMedicalPrescription
        {
            ClinicalHistoryId = request.ClinicalHistoryId,
            PrescriptionFolio = folio,
            IssuedDate = DateTime.UtcNow,
            MedicationName = request.MedicationName,
            DosageAndFrequency = request.DosageAndFrequency,
            TreatmentDurationDays = request.TreatmentDurationDays,
            Instructions = request.Instructions,
            ContraindicatedForDriving = request.ContraindicatedForDriving,
            Status = "ACTIVO"
        };

        _context.WorkerMedicalPrescriptions.Add(prescription);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<WorkerMedicalPrescriptionDto>.Success(new WorkerMedicalPrescriptionDto(
            prescription.Id,
            prescription.ClinicalHistoryId,
            prescription.PrescriptionFolio,
            prescription.IssuedDate,
            prescription.MedicationName,
            prescription.DosageAndFrequency,
            prescription.TreatmentDurationDays,
            prescription.Instructions,
            prescription.ContraindicatedForDriving,
            prescription.Status
        ));
    }

    public async Task<Result<List<WorkerMedicalPrescriptionDto>>> GetPrescriptionsByHistoryIdAsync(
        int clinicalHistoryId,
        CancellationToken cancellationToken = default)
    {
        var list = await _context.WorkerMedicalPrescriptions
            .AsNoTracking()
            .Where(p => p.ClinicalHistoryId == clinicalHistoryId)
            .OrderByDescending(p => p.IssuedDate)
            .Select(p => new WorkerMedicalPrescriptionDto(
                p.Id,
                p.ClinicalHistoryId,
                p.PrescriptionFolio,
                p.IssuedDate,
                p.MedicationName,
                p.DosageAndFrequency,
                p.TreatmentDurationDays,
                p.Instructions,
                p.ContraindicatedForDriving,
                p.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<List<WorkerMedicalPrescriptionDto>>.Success(list);
    }
}
