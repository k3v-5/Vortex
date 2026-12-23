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

public partial class TreasuryService
{
    public async Task<Result<TravelExpenseInformativeReportLegacyDto>> GetTravelExpenseInformativeReportLegacyAsync(
        int companyId,
        int reportId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || reportId <= 0)
            return Result<TravelExpenseInformativeReportLegacyDto>.Failure("CompanyId y ReportId son obligatorios.", "VALIDATION_ERROR");

        var header = await _context.TravelExpenseInformativeHeaderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == reportId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (header == null)
            return Result<TravelExpenseInformativeReportLegacyDto>.Failure($"Informe de viáticos #{reportId} no encontrado.", "NOT_FOUND");

        var lines = await _context.TravelExpenseInformativeLineRecords
            .AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && l.HeaderRecordId == header.Id)
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        return Result<TravelExpenseInformativeReportLegacyDto>.Success(MapInformativeDto(header, lines));
    }

    public async Task<Result<List<TravelExpenseInformativeReportLegacyDto>>> ListTravelExpenseInformativeReportsLegacyAsync(
        int companyId,
        string? requestFolio = null,
        string? workerName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TravelExpenseInformativeReportLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.TravelExpenseInformativeHeaderRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(requestFolio))
            query = query.Where(x => x.RequestFolio.Contains(requestFolio.Trim()));

        if (!string.IsNullOrWhiteSpace(workerName))
            query = query.Where(x => x.WorkerName.Contains(workerName.Trim()));

        var headers = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var headerIds = headers.Select(h => h.Id).ToList();

        var allLines = await _context.TravelExpenseInformativeLineRecords
            .AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && headerIds.Contains(l.HeaderRecordId))
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        var linesByHeader = allLines.GroupBy(l => l.HeaderRecordId).ToDictionary(g => g.Key, g => g.ToList());

        return Result<List<TravelExpenseInformativeReportLegacyDto>>.Success(headers.Select(h =>
            MapInformativeDto(h, linesByHeader.TryGetValue(h.Id, out var list) ? list : [])).ToList());
    }

    public async Task<Result<TravelExpenseInformativeReportLegacyDto>> UpsertTravelExpenseInformativeReportLegacyAsync(
        UpsertTravelExpenseInformativeReportLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTravelExpenseInformativeReportLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TravelExpenseInformativeReportLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        TravelExpenseInformativeHeaderRecord header;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        if (request.Id > 0)
        {
            var existing = await _context.TravelExpenseInformativeHeaderRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<TravelExpenseInformativeReportLegacyDto>.Failure($"Informe de viáticos #{request.Id} no encontrado.", "NOT_FOUND");
            header = existing;
        }
        else
        {
            header = new TravelExpenseInformativeHeaderRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = actor
            };
            _context.TravelExpenseInformativeHeaderRecords.Add(header);
        }

        header.RequestFolio = request.RequestFolio.Trim();
        header.WorkerName = request.WorkerName.Trim();
        header.Reason = request.Reason.Trim();
        header.CommentNotes = request.CommentNotes.Trim();
        header.RequestedAmount = request.RequestedAmount;
        header.DepartureDateUtc = request.DepartureDateUtc;
        header.ReturnDateUtc = request.ReturnDateUtc;
        header.Status = string.IsNullOrWhiteSpace(request.Status) ? "EN_REVISION" : request.Status.Trim().ToUpperInvariant();
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);

        var oldLines = await _context.TravelExpenseInformativeLineRecords
            .Where(l => l.CompanyId == request.CompanyId && l.HeaderRecordId == header.Id && !l.IsDeleted)
            .ToListAsync(ct);
        foreach (var old in oldLines)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = DateTime.UtcNow;
            old.DeletedBy = actor;
        }

        var newLines = new List<TravelExpenseInformativeLineRecord>();
        if (request.Lines != null)
        {
            foreach (var item in request.Lines)
            {
                var line = new TravelExpenseInformativeLineRecord
                {
                    CompanyId = request.CompanyId,
                    HeaderRecordId = header.Id,
                    Concept = item.Concept.Trim(),
                    VouchedAmount = item.VouchedAmount,
                    CapAmount = item.CapAmount,
                    CreatedBy = actor
                };
                newLines.Add(line);
                _context.TravelExpenseInformativeLineRecords.Add(line);
            }
        }

        await _context.SaveChangesAsync(ct);
        return Result<TravelExpenseInformativeReportLegacyDto>.Success(MapInformativeDto(header, newLines));
    }

    private static TravelExpenseInformativeReportLegacyDto MapInformativeDto(
        TravelExpenseInformativeHeaderRecord header,
        List<TravelExpenseInformativeLineRecord> lines)
    {
        var lineDtos = lines.Select(l =>
        {
            var over = l.VouchedAmount > l.CapAmount ? l.VouchedAmount - l.CapAmount : 0m;
            return new TravelExpenseInformativeLineLegacyDto(
                l.Id, l.HeaderRecordId, l.Concept, l.VouchedAmount, l.CapAmount, over > 0m, over);
        }).ToList();

        var totalVouched = lineDtos.Sum(l => l.VouchedAmount);
        var totalCap = lineDtos.Sum(l => l.CapAmount);

        return new TravelExpenseInformativeReportLegacyDto(
            header.Id,
            header.CompanyId,
            header.RequestFolio,
            header.WorkerName,
            header.Reason,
            header.CommentNotes,
            header.RequestedAmount,
            header.DepartureDateUtc,
            header.ReturnDateUtc,
            header.Status,
            totalVouched,
            totalCap,
            header.RequestedAmount - totalVouched,
            lineDtos);
    }
}
