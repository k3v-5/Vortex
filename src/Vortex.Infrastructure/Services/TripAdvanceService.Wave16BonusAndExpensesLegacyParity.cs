using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<string>> RecordAdvanceOrBonusExpenseWave16Async(
        int companyId, AdvanceBonusExpenseWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var advance = await _dbContext.TravelExpenseAdvances
            .FirstOrDefaultAsync(x => x.Id == request.TravelExpenseAdvanceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (advance == null)
            return Result<string>.Failure("Anticipo de gastos no encontrado.", "ADVANCE_NOT_FOUND");

        if (request.IsProductivityBonus)
        {
            var hasBonus = await _dbContext.TravelExpenseExpenseVouchers
                .AnyAsync(x => x.TravelExpenseAdvanceId == advance.Id && x.CompanyId == companyId && !x.IsDeleted && x.ExpenseConceptCode == "BONO_PRODUCTIVIDAD", ct);
            if (hasBonus)
                return Result<string>.Failure("El operador ya cuenta con un bono de productividad.", "DUPLICATE_PRODUCTIVITY_BONUS");
        }

        var vat = decimal.Round(request.SubtotalAmount * (request.VatPercentage / 100m), 2);
        var ret = decimal.Round(request.SubtotalAmount * (request.VatRetentionPercentage / 100m), 2);
        var net = decimal.Round(request.SubtotalAmount + vat - ret, 2);

        _dbContext.TravelExpenseExpenseVouchers.Add(new TravelExpenseExpenseVoucher
        {
            CompanyId = companyId,
            TravelExpenseAdvanceId = advance.Id,
            ExpenseConceptCode = request.IsProductivityBonus ? "BONO_PRODUCTIVIDAD" : request.ExpenseType.Trim().ToUpperInvariant(),
            ExpenseConceptName = request.IsProductivityBonus ? "Bono Productividad" : request.ExpenseType.Trim(),
            DocumentFolio = $"DET-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            SubtotalAmount = request.SubtotalAmount,
            TaxAmount = vat,
            TotalAmount = net,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        });
        advance.TotalVoucherExpenses += net;
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Detalle de gasto registrado ({net:0.00}).");
    }
}
