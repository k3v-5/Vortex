using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<decimal>> ApplyOrDeleteViaticosTaxWave11Async(
        int companyId, ApplyViaticosTaxWave11Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.ExpenseVoucherId.HasValue || request.ExpenseVoucherId.Value <= 0)
            return Result<decimal>.Failure("Debe seleccionar un Comprobante.", "VOUCHER_REQUIRED");

        var exp = await _dbContext.TripExpenseVouchers
            .FirstOrDefaultAsync(e => e.Id == request.ExpenseVoucherId.Value && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (exp == null)
            return Result<decimal>.Failure("Comprobante de viatico no encontrado.", "VOUCHER_NOT_FOUND");

        if (request.IsDelete)
        {
            exp.VatAmount = 0m;
            exp.IepsAmount = 0m;
            exp.TotalAmount = exp.SubtotalAmount;
        }
        else
        {
            var vat = decimal.Round(request.SubtotalAmount * request.VatRate, 2);
            exp.SubtotalAmount = request.SubtotalAmount;
            exp.VatAmount = vat;
            exp.IepsAmount = request.IepsAmount;
            exp.TotalAmount = request.SubtotalAmount + vat + request.IepsAmount;
        }

        exp.UpdatedAtUtc = DateTime.UtcNow;
        exp.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<decimal>.Success(exp.TotalAmount);
    }
}
