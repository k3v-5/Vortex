using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<PagedResult<PettyCashReplenishmentResponseDto>> GetReplenishmentsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _context.PettyCashReplenishments
            .Include(r => r.PettyCashFund)
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        var totalCount = await query.CountAsync(ct);

        var list = await query
            .OrderByDescending(r => r.RequestDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new PettyCashReplenishmentResponseDto(
                r.Id,
                r.CompanyId,
                r.PettyCashFundId,
                r.PettyCashFund != null ? r.PettyCashFund.FundCode : "",
                r.PettyCashFund != null ? r.PettyCashFund.FundName : "",
                r.ReplenishmentFolio,
                r.RequestDateUtc,
                r.RequestedBy,
                r.TotalExpensesCount,
                r.TotalReplenishmentAmount,
                r.Status,
                r.AuthorizedBy,
                r.AuthorizedAtUtc,
                r.DisbursementDateUtc,
                r.BankDisbursementReference,
                r.BankLayoutToken,
                r.AccountingVoucherNumber,
                r.Notes
            ))
            .ToListAsync(ct);

        return PagedResult<PettyCashReplenishmentResponseDto>.Create(list, totalCount, page, pageSize);
    }

    public async Task<Result<PettyCashReplenishmentResponseDto>> RequestReplenishmentAsync(RequestPettyCashReplenishmentDto dto, CancellationToken ct = default)
    {
        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == dto.PettyCashFundId && f.CompanyId == dto.CompanyId && !f.IsDeleted, ct);

        if (fund == null)
            return Result<PettyCashReplenishmentResponseDto>.Failure($"Fondo de caja chica {dto.PettyCashFundId} no encontrado.");

        var transactions = await _context.PettyCashTransactions
            .Where(t => t.CompanyId == dto.CompanyId &&
                        t.PettyCashFundId == dto.PettyCashFundId &&
                        dto.TransactionIdsToInclude.Contains(t.Id) &&
                        !t.IsDeleted &&
                        (t.Status == "COMPROBADO" || t.Status == "AUTORIZADO") &&
                        t.ReplenishmentId == null)
            .ToListAsync(ct);

        if (!transactions.Any())
        {
            return Result<PettyCashReplenishmentResponseDto>.Failure(
                "No se encontraron comprobantes válidos o aprobados para integrar la reposición.");
        }

        var totalAmount = transactions.Sum(t => t.TotalAmount);
        var count = await _context.PettyCashReplenishments.CountAsync(r => r.CompanyId == dto.CompanyId, ct);
        var folio = $"REP-CC-{DateTime.UtcNow.Year}-{count + 1:D5}";

        var replenishment = new PettyCashReplenishment
        {
            CompanyId = dto.CompanyId,
            PettyCashFundId = dto.PettyCashFundId,
            ReplenishmentFolio = folio,
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = dto.RequestedBy.Trim(),
            TotalExpensesCount = transactions.Count,
            TotalReplenishmentAmount = totalAmount,
            Status = "SOLICITADA",
            Notes = dto.Notes?.Trim()
        };

        _context.PettyCashReplenishments.Add(replenishment);
        await _context.SaveChangesAsync(ct);

        foreach (var t in transactions)
        {
            t.ReplenishmentId = replenishment.Id;
            t.Status = "EN_REPOSICION";
        }

        await _context.SaveChangesAsync(ct);

        var resDto = new PettyCashReplenishmentResponseDto(
            replenishment.Id,
            replenishment.CompanyId,
            replenishment.PettyCashFundId,
            fund.FundCode,
            fund.FundName,
            replenishment.ReplenishmentFolio,
            replenishment.RequestDateUtc,
            replenishment.RequestedBy,
            replenishment.TotalExpensesCount,
            replenishment.TotalReplenishmentAmount,
            replenishment.Status,
            replenishment.AuthorizedBy,
            replenishment.AuthorizedAtUtc,
            replenishment.DisbursementDateUtc,
            replenishment.BankDisbursementReference,
            replenishment.BankLayoutToken,
            replenishment.AccountingVoucherNumber,
            replenishment.Notes
        );

        return Result<PettyCashReplenishmentResponseDto>.Success(resDto);
    }

    public async Task<Result<PettyCashReplenishmentResponseDto>> DisburseReplenishmentAsync(DisbursePettyCashReplenishmentDto dto, int companyId, CancellationToken ct = default)
    {
        var replenishment = await _context.PettyCashReplenishments
            .Include(r => r.PettyCashFund)
            .FirstOrDefaultAsync(r => r.Id == dto.ReplenishmentId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (replenishment == null)
            return Result<PettyCashReplenishmentResponseDto>.Failure($"Reposición con ID {dto.ReplenishmentId} no encontrada.");

        if (replenishment.Status == "DISPERSADA_BANCO")
            return Result<PettyCashReplenishmentResponseDto>.Failure($"La reposición {replenishment.ReplenishmentFolio} ya fue dispersada previamente.");

        replenishment.Status = "DISPERSADA_BANCO";
        replenishment.AuthorizedBy = dto.AuthorizedBy;
        replenishment.AuthorizedAtUtc = DateTime.UtcNow;
        replenishment.DisbursementDateUtc = DateTime.UtcNow;
        replenishment.BankDisbursementReference = dto.BankDisbursementReference.Trim();
        replenishment.AccountingVoucherNumber = dto.AccountingVoucherNumber?.Trim();
        if (string.IsNullOrWhiteSpace(replenishment.BankLayoutToken))
            replenishment.BankLayoutToken = $"LAYOUT-SPEI-{DateTime.UtcNow:yyyyMMddHHmmss}-{replenishment.Id}";
        if (!string.IsNullOrWhiteSpace(dto.Notes))
            replenishment.Notes = $"{replenishment.Notes} | {dto.Notes}".Trim();

        if (replenishment.PettyCashFund != null)
        {
            replenishment.PettyCashFund.CurrentBalance += replenishment.TotalReplenishmentAmount;
            replenishment.PettyCashFund.PendingReplenishmentAmount = Math.Max(0m, replenishment.PettyCashFund.PendingReplenishmentAmount - replenishment.TotalReplenishmentAmount);
        }

        await _context.SaveChangesAsync(ct);

        var resDto = new PettyCashReplenishmentResponseDto(
            replenishment.Id,
            replenishment.CompanyId,
            replenishment.PettyCashFundId,
            replenishment.PettyCashFund?.FundCode ?? "",
            replenishment.PettyCashFund?.FundName ?? "",
            replenishment.ReplenishmentFolio,
            replenishment.RequestDateUtc,
            replenishment.RequestedBy,
            replenishment.TotalExpensesCount,
            replenishment.TotalReplenishmentAmount,
            replenishment.Status,
            replenishment.AuthorizedBy,
            replenishment.AuthorizedAtUtc,
            replenishment.DisbursementDateUtc,
            replenishment.BankDisbursementReference,
            replenishment.BankLayoutToken,
            replenishment.AccountingVoucherNumber,
            replenishment.Notes
        );

        return Result<PettyCashReplenishmentResponseDto>.Success(resDto);
    }

    public async Task<IReadOnlyList<PettyCashReplenishmentResponseDto>> GetPendingReplenishmentAuthorizationsAsync(int companyId, CancellationToken ct = default)
    {
        return await _context.PettyCashReplenishments
            .Include(r => r.PettyCashFund)
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && (r.Status == "SOLICITADA" || r.Status == "AUDITADA"))
            .OrderByDescending(r => r.RequestDateUtc)
            .Select(r => new PettyCashReplenishmentResponseDto(
                r.Id,
                r.CompanyId,
                r.PettyCashFundId,
                r.PettyCashFund != null ? r.PettyCashFund.FundCode : "",
                r.PettyCashFund != null ? r.PettyCashFund.FundName : "",
                r.ReplenishmentFolio,
                r.RequestDateUtc,
                r.RequestedBy,
                r.TotalExpensesCount,
                r.TotalReplenishmentAmount,
                r.Status,
                r.AuthorizedBy,
                r.AuthorizedAtUtc,
                r.DisbursementDateUtc,
                r.BankDisbursementReference,
                r.BankLayoutToken,
                r.AccountingVoucherNumber,
                r.Notes
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<PettyCashBankLayoutResultDto>> GenerateBankReplenishmentLayoutAsync(GeneratePettyCashBankLayoutDto dto, CancellationToken ct = default)
    {
        var replenishment = await _context.PettyCashReplenishments
            .Include(r => r.PettyCashFund)
            .Include(r => r.IncludedTransactions)
            .FirstOrDefaultAsync(r => r.Id == dto.ReplenishmentId && r.CompanyId == dto.CompanyId && !r.IsDeleted, ct);

        if (replenishment == null)
            return Result<PettyCashBankLayoutResultDto>.Failure("El paquete de reposición de caja chica no existe.");

        var bankCode = dto.BankCode.ToUpperInvariant().Trim();
        var token = $"LAY-PC-{bankCode}-{replenishment.Id:D6}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var dateStr = DateTime.UtcNow.ToString("yyyyMMdd");
        var account = replenishment.PettyCashFund?.GeneralLedgerAccount ?? "1105-001-001";
        var totalAmount = replenishment.TotalReplenishmentAmount;

        var sb = new StringBuilder();
        if (bankCode == "BANORTE")
        {
            sb.AppendLine($"01|VORTEX|{dateStr}|{account}|{totalAmount:F2}|{replenishment.ReplenishmentFolio}|REPOSICION FONDO FIJO");
        }
        else if (bankCode == "BBVA")
        {
            sb.AppendLine($"BBVA|PAGOPROV|{dto.CompanyId:D4}|{dateStr}|{account}|{totalAmount:F2}|{replenishment.ReplenishmentFolio}");
        }
        else
        {
            sb.AppendLine($"SAN|01|VORTEX|{dateStr}|{totalAmount:F2}|{replenishment.ReplenishmentFolio}|REPOSICION CAJA CHICA");
        }

        replenishment.BankLayoutToken = token;
        replenishment.Status = "AUTORIZADA_TESORERIA";
        replenishment.UpdatedAtUtc = DateTime.UtcNow;
        replenishment.UpdatedBy = dto.GeneratedBy;

        var auditLog = new PettyCashAuditLog
        {
            CompanyId = dto.CompanyId,
            EntityName = "PettyCashReplenishment",
            EntityId = replenishment.Id,
            Action = $"GENERATE_BANK_LAYOUT_{bankCode}",
            PerformedBy = dto.GeneratedBy,
            TimestampUtc = DateTime.UtcNow,
            DetailsJson = $"{{\"BankCode\":\"{bankCode}\",\"Token\":\"{token}\",\"Amount\":{totalAmount}}}",
            SecurityHashHmacSha256 = ComputeAuditHash($"LAYOUT|{replenishment.Id}|{bankCode}|{token}|{dto.GeneratedBy}")
        };
        _context.PettyCashAuditLogs.Add(auditLog);

        await _context.SaveChangesAsync(ct);

        var result = new PettyCashBankLayoutResultDto(
            replenishment.Id,
            token,
            bankCode,
            sb.ToString(),
            replenishment.IncludedTransactions.Count,
            totalAmount,
            DateTime.UtcNow
        );

        return Result<PettyCashBankLayoutResultDto>.Success(result);
    }
}
