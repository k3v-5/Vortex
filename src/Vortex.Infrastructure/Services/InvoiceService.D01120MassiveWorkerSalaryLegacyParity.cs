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

public partial class InvoiceService
{
    public async Task<Result<IReadOnlyList<MassiveSalaryUploadTokenDto>>> ListMassiveSalaryUploadTokensLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MassiveSalaryUploadTokenDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var tokens = await _context.MassiveWorkerSalaryStagingRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.UploadToken != "")
            .GroupBy(x => x.UploadToken)
            .Select(g => new MassiveSalaryUploadTokenDto(
                g.Key,
                $"{g.OrderBy(r => r.Id).First().FileName} ({g.Count()})"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MassiveSalaryUploadTokenDto>>.Success(tokens);
    }

    public async Task<Result<StageMassiveWorkerSalariesResponse>> StageMassiveWorkerSalariesLegacyAsync(
        int companyId,
        StageMassiveWorkerSalariesRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<StageMassiveWorkerSalariesResponse>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (request.Rows == null || request.Rows.Count == 0)
        {
            return Result<StageMassiveWorkerSalariesResponse>.Success(
                new StageMassiveWorkerSalariesResponse(-1, "Debes seleccionar un archivo", string.Empty, 0));
        }

        foreach (var row in request.Rows)
        {
            if (row.EmployeeId <= 0 || row.DailySalarySd < 0m || row.IntegratedDailySalarySdi < 0m || row.ContributionBaseSalarySbc < 0m)
            {
                return Result<StageMassiveWorkerSalariesResponse>.Success(
                    new StageMassiveWorkerSalariesResponse(-400, "Los salarios deben ser mayores o iguales a cero y con idTrabajador válido.", string.Empty, 0));
            }
        }

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        string token = string.IsNullOrWhiteSpace(request.Token)
            ? $"SAL-{companyId}-{DateTime.UtcNow:yyyyMMddHHmmssfff}"
            : request.Token.Trim();
        string fileName = string.IsNullOrWhiteSpace(request.FileName) ? "salarios_masivo.xlsx" : request.FileName.Trim();

        var records = request.Rows.Select(r => new MassiveWorkerSalaryStagingRecord
        {
            CompanyId = companyId,
            EmployeeId = r.EmployeeId,
            PayrollNumber = r.PayrollNumber?.Trim() ?? string.Empty,
            OperatorName = r.OperatorName?.Trim() ?? string.Empty,
            DailySalarySd = decimal.Round(r.DailySalarySd, 4),
            IntegratedDailySalarySdi = decimal.Round(r.IntegratedDailySalarySdi, 4),
            ContributionBaseSalarySbc = decimal.Round(r.ContributionBaseSalarySbc, 4),
            UploadToken = token,
            FileName = fileName,
            IsApplied = false,
            Status = "CARGADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        }).ToList();

        _context.MassiveWorkerSalaryStagingRecords.AddRange(records);
        await _context.SaveChangesAsync(ct);

        return Result<StageMassiveWorkerSalariesResponse>.Success(
            new StageMassiveWorkerSalariesResponse(1, "Se cargó la información", token, records.Count));
    }

    public async Task<Result<IReadOnlyList<MassiveWorkerSalaryStagedItemDto>>> ListStagedWorkerSalariesByTokenLegacyAsync(
        int companyId,
        string token,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MassiveWorkerSalaryStagedItemDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(token) || token.Trim() == "0")
            return Result<IReadOnlyList<MassiveWorkerSalaryStagedItemDto>>.Failure("Debes seleccionar un filtro válido.", "INVALID_FILTER");

        string normalized = token.Trim();
        var items = await _context.MassiveWorkerSalaryStagingRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.UploadToken == normalized)
            .OrderBy(x => x.Id)
            .Select(x => new MassiveWorkerSalaryStagedItemDto(
                x.Id,
                x.CompanyId,
                x.EmployeeId,
                x.PayrollNumber,
                x.OperatorName,
                x.DailySalarySd,
                x.IntegratedDailySalarySdi,
                x.ContributionBaseSalarySbc,
                x.UploadToken,
                x.FileName,
                x.IsApplied,
                x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MassiveWorkerSalaryStagedItemDto>>.Success(items);
    }

    public async Task<Result<ApplyMassiveWorkerSalariesResponse>> ApplyMassiveWorkerSalariesLegacyAsync(
        int companyId,
        ApplyMassiveWorkerSalariesRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ApplyMassiveWorkerSalariesResponse>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.Token) || request.Token.Trim() == "0")
            return Result<ApplyMassiveWorkerSalariesResponse>.Failure("Debes seleccionar un filtro válido.", "INVALID_FILTER");

        string normalized = request.Token.Trim();
        var query = _context.MassiveWorkerSalaryStagingRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && !x.IsApplied && x.UploadToken == normalized);

        if (request.SelectedIds != null && request.SelectedIds.Count > 0)
            query = query.Where(x => request.SelectedIds.Contains(x.Id));

        var stagedRows = await query.OrderBy(x => x.Id).ToListAsync(ct);
        if (stagedRows.Count == 0)
        {
            return Result<ApplyMassiveWorkerSalariesResponse>.Success(
                new ApplyMassiveWorkerSalariesResponse(0, 0, "No hay registros que actualizar"));
        }

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var employeeIds = stagedRows.Select(r => r.EmployeeId).Distinct().ToList();
        var employeesById = await _context.Employees
            .Include(e => e.Employment)
            .Include(e => e.SocialSecurity)
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && employeeIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id, ct);

        int updated = 0;
        DateTime now = DateTime.UtcNow;

        foreach (var row in stagedRows)
        {
            if (employeesById.TryGetValue(row.EmployeeId, out var employee))
            {
                employee.Employment?.UpdateSalaryRates(row.DailySalarySd);
                employee.SocialSecurity?.UpdateIntegratedSalaries(row.ContributionBaseSalarySbc, row.IntegratedDailySalarySdi);
                employee.UpdatedAtUtc = now;
                employee.UpdatedBy = actor;
            }

            row.IsApplied = true;
            row.Status = "APLICADO";
            row.UpdatedAtUtc = now;
            row.UpdatedBy = actor;
            updated++;
        }

        await _context.SaveChangesAsync(ct);

        string msg = $"Se actualizaron {updated} salarios de {stagedRows.Count} trabajadores.";
        return Result<ApplyMassiveWorkerSalariesResponse>.Success(
            new ApplyMassiveWorkerSalariesResponse(updated, stagedRows.Count, msg));
    }
}
