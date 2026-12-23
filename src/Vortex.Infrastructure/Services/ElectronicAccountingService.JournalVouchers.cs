using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ElectronicAccountingService
{
    public async Task<Result<JournalVoucherDto>> CreateJournalVoucherAsync(CreateJournalVoucherRequest request, CancellationToken ct = default)
    {
        var period = await _context.AccountingPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.FiscalYear == request.FiscalYear && p.PeriodNumber == request.PeriodNumber, ct);

        if (period == null)
        {
            period = new AccountingPeriod
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                PeriodNumber = request.PeriodNumber,
                StartDateUtc = new DateTime(request.FiscalYear, Math.Min(request.PeriodNumber, 12), 1),
                EndDateUtc = new DateTime(request.FiscalYear, Math.Min(request.PeriodNumber, 12), DateTime.DaysInMonth(request.FiscalYear, Math.Min(request.PeriodNumber, 12))),
                Status = "ABIERTO",
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.AccountingPeriods.Add(period);
            await _context.SaveChangesAsync(ct);
        }

        var isPeriodClosed = period.Status == "CERRADO";
        var policy = _policyProvider.GetPolicy<IElectronicAccountingPolicy>(request.CompanyId);

        var voucher = new JournalVoucher
        {
            CompanyId = request.CompanyId,
            FiscalYear = request.FiscalYear,
            PeriodNumber = request.PeriodNumber,
            VoucherType = request.VoucherType.ToUpperInvariant(),
            Series = string.IsNullOrWhiteSpace(request.Series) ? "PLZ" : request.Series.ToUpperInvariant(),
            Folio = request.Folio,
            Concept = request.Concept.Trim(),
            VoucherDateUtc = request.VoucherDateUtc == default ? DateTime.UtcNow : request.VoucherDateUtc,
            TotalDebits = request.Items.Sum(i => i.DebitAmount),
            TotalCredits = request.Items.Sum(i => i.CreditAmount),
            Status = "APLICADA",
            Beneficiary = request.Beneficiary,
            BeneficiaryType = request.BeneficiaryType,
            SourceModule = string.IsNullOrWhiteSpace(request.SourceModule) ? "MANUAL" : request.SourceModule.ToUpperInvariant(),
            VoucherGuid = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        voucher.IsBalanced = Math.Abs(voucher.TotalDebits - voucher.TotalCredits) <= 0.01m;

        foreach (var itemReq in request.Items)
        {
            voucher.Items.Add(new JournalVoucherItem
            {
                LineNumber = itemReq.LineNumber,
                AccountId = itemReq.AccountId,
                AccountNumber = itemReq.AccountNumber.Trim(),
                AccountName = itemReq.AccountName.Trim(),
                MovementType = itemReq.MovementType.ToUpperInvariant(),
                DebitAmount = itemReq.DebitAmount,
                CreditAmount = itemReq.CreditAmount,
                Concept = itemReq.Concept.Trim(),
                Reference = itemReq.Reference,
                FiscalUuid = itemReq.FiscalUuid,
                CostCenter = itemReq.CostCenter,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        var (isValid, message) = policy.ValidateVoucher(voucher, isPeriodClosed);
        if (!isValid)
        {
            return Result<JournalVoucherDto>.Failure(message);
        }

        foreach (var item in voucher.Items)
        {
            var acc = await _context.AccountingAccounts.FindAsync(new object[] { item.AccountId }, ct);
            if (acc != null)
            {
                if (acc.Nature == "DEUDORA")
                {
                    acc.CurrentBalance += (item.DebitAmount - item.CreditAmount);
                }
                else
                {
                    acc.CurrentBalance += (item.CreditAmount - item.DebitAmount);
                }
                acc.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        if (voucher.VoucherType == "DIARIO") period.JournalVoucherCount++;
        else if (voucher.VoucherType == "INGRESOS") period.IncomeVoucherCount++;
        else if (voucher.VoucherType == "EGRESOS") period.ExpenseVoucherCount++;
        else if (voucher.PeriodNumber == 13) period.ClosingVoucherCount++;

        _context.JournalVouchers.Add(voucher);
        await _context.SaveChangesAsync(ct);

        return Result<JournalVoucherDto>.Success(MapToDto(voucher));
    }

    public async Task<Result<List<JournalVoucherDto>>> GetJournalVouchersAsync(int companyId, int? fiscalYear = null, int? periodNumber = null, string? voucherType = null, CancellationToken ct = default)
    {
        var query = _context.JournalVouchers
            .Include(v => v.Items)
            .Where(v => v.CompanyId == companyId);

        if (fiscalYear.HasValue)
            query = query.Where(v => v.FiscalYear == fiscalYear.Value);

        if (periodNumber.HasValue)
            query = query.Where(v => v.PeriodNumber == periodNumber.Value);

        if (!string.IsNullOrWhiteSpace(voucherType))
            query = query.Where(v => v.VoucherType == voucherType.ToUpperInvariant());

        var list = await query
            .OrderByDescending(v => v.VoucherDateUtc)
            .ThenByDescending(v => v.Folio)
            .ToListAsync(ct);

        return Result<List<JournalVoucherDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<JournalVoucherDto>> GetJournalVoucherByIdAsync(int id, CancellationToken ct = default)
    {
        var voucher = await _context.JournalVouchers
            .Include(v => v.Items)
            .FirstOrDefaultAsync(v => v.Id == id, ct);

        if (voucher == null)
            return Result<JournalVoucherDto>.Failure($"No se encontró la póliza contable con Id {id}.");

        return Result<JournalVoucherDto>.Success(MapToDto(voucher));
    }

    private static JournalVoucherItemDto MapToDto(JournalVoucherItem i) => new(
        i.Id, i.JournalVoucherId, i.LineNumber, i.AccountId, i.AccountNumber, i.AccountName, i.MovementType,
        i.DebitAmount, i.CreditAmount, i.Concept, i.Reference, i.FiscalUuid, i.CostCenter
    );

    private static JournalVoucherDto MapToDto(JournalVoucher v) => new(
        v.Id, v.CompanyId, v.FiscalYear, v.PeriodNumber, v.VoucherType, v.Series, v.Folio, v.Concept,
        v.VoucherDateUtc, v.TotalDebits, v.TotalCredits, v.IsBalanced, v.Status, v.Beneficiary, v.BeneficiaryType,
        v.VoucherGuid, v.SourceModule, v.Items.Select(MapToDto).ToList()
    );
}
