using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedOperationsPayrollService
{
    public async Task<Result<CargoLashingGroupedReceiptsReportLegacyDto>> QueryCargoLashingGroupedReceiptsLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? mode = "pendientes",
        string? workerSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CargoLashingGroupedReceiptsReportLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.CargoLashingPayrollReceipts
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (startDateUtc.HasValue)
            query = query.Where(r => r.ReceiptDate >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(r => r.ReceiptDate < endDateUtc.Value.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(workerSearch))
        {
            var term = workerSearch.Trim().ToUpperInvariant();
            query = query.Where(r => r.WorkerName.ToUpper().Contains(term) || r.EmployeeNumber.ToUpper().Contains(term));
        }

        var normalizedMode = string.IsNullOrWhiteSpace(mode) ? "pendientes" : mode.Trim().ToLowerInvariant();
        if (normalizedMode == "pendientes")
            query = query.Where(r => r.Status != "TIMBRADO");
        else if (normalizedMode == "timbrados")
            query = query.Where(r => r.Status == "TIMBRADO");

        var rows = await query.OrderBy(r => r.WorkerName).ToListAsync(ct);
        var items = rows.Select(r => new CargoLashingGroupedReceiptItemLegacyDto(
            r.Id, r.PeriodId, r.WorkerId, r.WorkerName, r.EmployeeNumber, r.ReceiptDate,
            r.GrossPerceptions, r.TotalDeductions, r.NetPayment, r.Status, r.BankDepositReference)).ToList();

        return Result<CargoLashingGroupedReceiptsReportLegacyDto>.Success(
            new CargoLashingGroupedReceiptsReportLegacyDto(
                normalizedMode,
                normalizedMode != "pendientes",
                items.Count,
                rows.Sum(r => r.GrossPerceptions),
                rows.Sum(r => r.TotalDeductions),
                rows.Sum(r => r.NetPayment),
                items));
    }

    public async Task<Result<int>> StampAndGroupCargoLashingReceiptsLegacyAsync(
        BatchCargoLashingReceiptIdsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<int>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.ReceiptIds is null || request.ReceiptIds.Count == 0)
            return Result<int>.Failure("Debe seleccionar al menos un recibo.", "EMPTY_SELECTION");

        var ids = request.ReceiptIds.Distinct().ToList();
        var receipts = await _context.CargoLashingPayrollReceipts
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var r in receipts)
        {
            r.Status = "TIMBRADO";
            r.AuthorizationToken = $"UUID-{r.Id}-{Guid.NewGuid().ToString("N")[..8]}".ToUpperInvariant();
            r.AuthorizedAtUtc = now;
            r.AuthorizedBy = actor;
            r.UpdatedAtUtc = now;
            r.UpdatedBy = actor;
        }

        if (receipts.Count > 0)
            await _context.SaveChangesAsync(ct);

        return Result<int>.Success(receipts.Count);
    }

    public async Task<Result<string>> RecordCargoLashingMailStatusLegacyAsync(
        UpdateCargoLashingMailStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ReceiptId <= 0)
            return Result<string>.Failure("CompanyId y ReceiptId son obligatorios.", "VALIDATION_ERROR");

        var receipt = await _context.CargoLashingPayrollReceipts
            .FirstOrDefaultAsync(r => r.Id == request.ReceiptId && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);
        if (receipt is null)
            return Result<string>.Failure("Recibo de amarrador no encontrado.", "NOT_FOUND");

        receipt.BankDepositReference = request.Sent
            ? "Correo Enviado"
            : $"ERROR_CORREO: {request.MailMessage?.Trim() ?? "Error de envío"}";
        receipt.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success(receipt.BankDepositReference);
    }

    public async Task<Result<CargoLashingGroupedPayrollSummaryLegacyDto>> QueryCargoLashingGroupedPayrollSummaryLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CargoLashingGroupedPayrollSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var start = startDateUtc?.Date ?? DateTime.UtcNow.Date.AddDays(-30);
        var end = endDateUtc?.Date ?? DateTime.UtcNow.Date;

        var rows = await _context.CargoLashingPayrollReceipts
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted
                        && r.ReceiptDate >= start && r.ReceiptDate < end.AddDays(1))
            .ToListAsync(ct);

        return Result<CargoLashingGroupedPayrollSummaryLegacyDto>.Success(
            new CargoLashingGroupedPayrollSummaryLegacyDto(
                start,
                end,
                rows.Count,
                rows.Sum(r => r.GrossPerceptions),
                rows.Sum(r => r.GuaranteedMinimumAdjustment),
                rows.Sum(r => r.TotalDeductions),
                rows.Sum(r => r.NetPayment)));
    }
}
