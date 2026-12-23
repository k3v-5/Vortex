using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthService
{
    public async Task<Result<IReadOnlyList<MedicalHistorySummaryWave11Dto>>> GetMedicalHistoriesPickWave11Async(
        int companyId, int? employeeId = null, CancellationToken ct = default)
    {
        var q = _dbContext.EmployeeMedicalHistories
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && !h.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            q = q.Where(h => h.EmployeeId == employeeId.Value);

        var list = await q
            .OrderByDescending(h => h.ElaborationDateUtc)
            .Take(100)
            .Select(h => new MedicalHistorySummaryWave11Dto(h.Id, h.EmployeeId, h.EmployeeName, h.ElaborationDateUtc, h.Notes))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MedicalHistorySummaryWave11Dto>>.Success(list);
    }

    public async Task<Result<int>> AddMedicalPrescriptionWave11Async(
        int companyId, AddMedicalPrescriptionWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var rx = new WorkerMedicalPrescription
        {
            ClinicalHistoryId = request.ClinicalHistoryId,
            PrescriptionFolio = $"RX-{now:yyyyMMddHHmmss}",
            IssuedDate = now,
            MedicationName = request.MedicationName.Trim(),
            DosageAndFrequency = request.DosageAndFrequency.Trim(),
            TreatmentDurationDays = request.TreatmentDurationDays,
            ContraindicatedForDriving = request.ContraindicatedForDriving,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.WorkerMedicalPrescriptions.Add(rx);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(rx.Id);
    }
}
