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

public partial class TreasuryService
{
    public async Task<Result<IReadOnlyList<WorkerCardAssignmentRowDto>>> ListWorkerCardAssignmentsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkerCardAssignmentRowDto>>.Failure("Empresa requerida.");

        var items = await _context.WorkerCardAssignmentLegacyRecords
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted && w.IsActive)
            .OrderBy(w => w.WorkerName)
            .ThenBy(w => w.CardNumberMasked)
            .Select(w => MapWorkerCardDto(w))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkerCardAssignmentRowDto>>.Success(items);
    }

    public async Task<Result<WorkerCardAssignmentRowDto>> AssignWorkerCardLegacyAsync(
        int companyId,
        AssignWorkerCardRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkerCardAssignmentRowDto>.Failure("Empresa requerida.");
        if (request.WorkerId <= 0)
            return Result<WorkerCardAssignmentRowDto>.Failure("Debe seleccionar un trabajador");
        if (request.CardId <= 0)
            return Result<WorkerCardAssignmentRowDto>.Failure("Debe de seleccionar un numero de tarjeta");

        bool cardInUse = await _context.WorkerCardAssignmentLegacyRecords
            .AnyAsync(w => w.CompanyId == companyId && !w.IsDeleted && w.IsActive && w.CardId == request.CardId, ct);
        if (cardInUse)
        {
            return Result<WorkerCardAssignmentRowDto>.Failure(
                "La tarjeta que intenta dar de alta ya esta relacionada a un operador, NO se guardará.",
                "CONFLICT");
        }

        bool workerHasCard = await _context.WorkerCardAssignmentLegacyRecords
            .AnyAsync(w => w.CompanyId == companyId && !w.IsDeleted && w.IsActive && w.WorkerId == request.WorkerId, ct);
        if (workerHasCard)
        {
            return Result<WorkerCardAssignmentRowDto>.Failure(
                "El operador ya cuenta con una tarjeta relacionada, NO se guardará.",
                "CONFLICT");
        }

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var entity = new WorkerCardAssignmentLegacyRecord
        {
            CompanyId = companyId,
            CardId = request.CardId,
            CardNumberMasked = string.IsNullOrWhiteSpace(request.CardNumberMasked) ? $"****{request.CardId:D4}" : request.CardNumberMasked.Trim(),
            CardLabel = request.CardLabel?.Trim() ?? string.Empty,
            WorkerId = request.WorkerId,
            WorkerName = string.IsNullOrWhiteSpace(request.WorkerName) ? $"Trabajador {request.WorkerId}" : request.WorkerName.Trim(),
            AssignedBy = cleanActor,
            AssignedAtUtc = DateTime.UtcNow,
            IsActive = true,
            CreatedBy = cleanActor
        };

        _context.WorkerCardAssignmentLegacyRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<WorkerCardAssignmentRowDto>.Success(MapWorkerCardDto(entity));
    }

    public async Task<Result<string>> RemoveWorkerCardLegacyAsync(
        int companyId,
        RemoveWorkerCardRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.WorkerCardAssignmentLegacyRecords
            .FirstOrDefaultAsync(w => w.CompanyId == companyId
                && w.CardId == request.CardId
                && w.WorkerId == request.WorkerId
                && !w.IsDeleted
                && w.IsActive, ct);

        if (entity is null)
            return Result<string>.Failure("Ocurrió un error al guardar, contacte a soporte.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedBy = cleanActor;
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado correctamente.");
    }

    public async Task<Result<ReceivableAgingSummaryResponseDto>> QueryReceivablesAgingLegacyAsync(
        int companyId,
        string? filtro = null,
        string? riskLevel = null,
        DateTime? asOfDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReceivableAgingSummaryResponseDto>.Failure("Empresa requerida.");

        DateTime cutoff = (asOfDateUtc ?? DateTime.UtcNow).Date;

        var invoices = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Totals)
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && i.Status != "CANCELADO")
            .ToListAsync(ct);

        var grouped = invoices
            .GroupBy(i => new { i.ClientId, i.ClientRfc, i.ClientBusinessName })
            .Select(g =>
            {
                decimal current = 0m, b1To30 = 0m, b31To60 = 0m, b61To90 = 0m, bOver90 = 0m;
                int overdueCount = 0;

                foreach (var inv in g)
                {
                    decimal amount = inv.Totals?.Total ?? 0m;
                    if (amount <= 0m) continue;

                    int ageDays = Math.Max(0, (cutoff - inv.IssueDateUtc.Date).Days);
                    if (ageDays <= 0)
                        current += amount;
                    else if (ageDays <= 30)
                    {
                        b1To30 += amount;
                        overdueCount++;
                    }
                    else if (ageDays <= 60)
                    {
                        b31To60 += amount;
                        overdueCount++;
                    }
                    else if (ageDays <= 90)
                    {
                        b61To90 += amount;
                        overdueCount++;
                    }
                    else
                    {
                        bOver90 += amount;
                        overdueCount++;
                    }
                }

                decimal totalBalance = Math.Round(current + b1To30 + b31To60 + b61To90 + bOver90, 4);
                string calculatedRisk = bOver90 > 0m ? "ALTO" : ((b31To60 + b61To90) > 0m ? "MEDIO" : "BAJO");

                return new ReceivableAgingCustomerRowDto(
                    g.Key.ClientId,
                    $"CLI-{g.Key.ClientId:D4}",
                    g.Key.ClientBusinessName,
                    g.Key.ClientRfc,
                    totalBalance,
                    Math.Round(current, 4),
                    Math.Round(b1To30, 4),
                    Math.Round(b31To60, 4),
                    Math.Round(b61To90, 4),
                    Math.Round(bOver90, 4),
                    calculatedRisk,
                    overdueCount);
            })
            .Where(r => r.TotalBalance > 0m)
            .ToList();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            string f = filtro.Trim();
            grouped = grouped.Where(r =>
                r.ClientName.Contains(f, StringComparison.OrdinalIgnoreCase) ||
                r.ClientRfc.Contains(f, StringComparison.OrdinalIgnoreCase) ||
                r.ClientCode.Contains(f, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(riskLevel) && !string.Equals(riskLevel.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string rl = riskLevel.Trim().ToUpperInvariant();
            grouped = grouped.Where(r => r.RiskLevel == rl).ToList();
        }

        var ordered = grouped.OrderByDescending(r => r.TotalBalance).ThenBy(r => r.ClientName).ToList();

        return Result<ReceivableAgingSummaryResponseDto>.Success(new ReceivableAgingSummaryResponseDto(
            cutoff,
            ordered.Count,
            ordered.Sum(r => r.TotalBalance),
            ordered.Sum(r => r.CurrentAmount),
            ordered.Sum(r => r.Amount1To30),
            ordered.Sum(r => r.Amount31To60),
            ordered.Sum(r => r.Amount61To90),
            ordered.Sum(r => r.AmountOver90),
            ordered));
    }

    public async Task<Result<ReceivableAgingExportDto>> ExportReceivablesAgingLegacyAsync(
        int companyId,
        string? filtro = null,
        string? riskLevel = null,
        DateTime? asOfDateUtc = null,
        CancellationToken ct = default)
    {
        var summary = await QueryReceivablesAgingLegacyAsync(companyId, filtro, riskLevel, asOfDateUtc, ct);
        if (!summary.IsSuccess || summary.Value is null)
            return Result<ReceivableAgingExportDto>.Failure(summary.Error ?? "Error al generar exportación de antigüedad de saldos.");

        var s = summary.Value;
        return Result<ReceivableAgingExportDto>.Success(new ReceivableAgingExportDto(
            $"ReporteAntiguedadSaldos{DateTime.UtcNow:ddMMyyHHmmss}.xls",
            s.AsOfDateUtc,
            s.TotalCustomers,
            s.GrandTotalBalance,
            s.Rows));
    }

    private static WorkerCardAssignmentRowDto MapWorkerCardDto(WorkerCardAssignmentLegacyRecord w) => new(
        w.Id,
        w.CompanyId,
        w.CardId,
        w.CardNumberMasked,
        w.CardLabel,
        w.WorkerId,
        w.WorkerName,
        w.AssignedBy,
        w.AssignedAtUtc);
}
