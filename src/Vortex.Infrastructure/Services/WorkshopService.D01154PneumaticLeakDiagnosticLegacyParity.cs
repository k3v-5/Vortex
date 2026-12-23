using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<List<PneumaticAirLeakDiagnosticLegacyDto>>> ListPneumaticAirLeakDiagnosticsLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? severity = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PneumaticAirLeakDiagnosticLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PneumaticAirLeakDiagnosticRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber == unitNumber.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(severity))
            query = query.Where(x => x.Severity == severity.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.DiagnosticStatus == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.InspectedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PneumaticAirLeakDiagnosticLegacyDto>>.Success(rows.Select(MapAirLeakDto).ToList());
    }

    public async Task<Result<PneumaticAirLeakDiagnosticLegacyDto>> UpsertPneumaticAirLeakDiagnosticLegacyAsync(
        UpsertPneumaticAirLeakDiagnosticLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPneumaticAirLeakDiagnosticLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PneumaticAirLeakDiagnosticLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        bool critical = request.PressureDropPsiPerMin >= 5.0m || request.MeasuredPsi < request.MinimumSafePsi;
        string severity = critical
            ? "CRITICA"
            : (request.PressureDropPsiPerMin >= 2.0m ? "MODERADA" : "LEVE");

        var nowUtc = DateTime.UtcNow;
        var folio = request.DiagnosticFolio.Trim().ToUpperInvariant();
        var existing = await _dbContext.PneumaticAirLeakDiagnosticRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.DiagnosticFolio == folio, ct);

        if (existing == null)
        {
            existing = new PneumaticAirLeakDiagnosticRecord
            {
                CompanyId = request.CompanyId,
                DiagnosticFolio = folio,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.PneumaticAirLeakDiagnosticRecords.Add(existing);
        }

        existing.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        existing.AxleOrCircuit = request.AxleOrCircuit.Trim().ToUpperInvariant();
        existing.ComponentLocation = request.ComponentLocation.Trim();
        existing.MinimumSafePsi = request.MinimumSafePsi;
        existing.MeasuredPsi = request.MeasuredPsi;
        existing.PressureDropPsiPerMin = request.PressureDropPsiPerMin;
        existing.RequiresOutOfService = critical;
        existing.Severity = severity;
        existing.DiagnosticStatus = request.DiagnosticStatus.Trim().ToUpperInvariant();
        existing.WorkOrderFolio = request.WorkOrderFolio?.Trim();
        existing.InspectedAtUtc = request.InspectedAtUtc;
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PneumaticAirLeakDiagnosticLegacyDto>.Success(MapAirLeakDto(existing));
    }

    private static PneumaticAirLeakDiagnosticLegacyDto MapAirLeakDto(PneumaticAirLeakDiagnosticRecord x)
    {
        return new PneumaticAirLeakDiagnosticLegacyDto(
            x.Id, x.CompanyId, x.DiagnosticFolio, x.UnitNumber, x.AxleOrCircuit, x.ComponentLocation,
            x.MinimumSafePsi, x.MeasuredPsi, x.PressureDropPsiPerMin, x.RequiresOutOfService,
            x.Severity, x.DiagnosticStatus, x.WorkOrderFolio, x.InspectedAtUtc);
    }
}
