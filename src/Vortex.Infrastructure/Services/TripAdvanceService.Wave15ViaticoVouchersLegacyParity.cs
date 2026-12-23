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
    public async Task<Result<int>> AttachViaticoVoucherWave15Async(
        int companyId, ViaticoVoucherAttachWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var advance = await _dbContext.TravelExpenseAdvances
            .FirstOrDefaultAsync(x => x.Id == request.TravelExpenseAdvanceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (advance == null)
            return Result<int>.Failure("Solicitud de viaticos no encontrada.", "VIATICO_NOT_FOUND");

        var tax = decimal.Round(request.SubtotalAmount * (request.VatPercentage / 100m), 2);
        var total = decimal.Round(request.SubtotalAmount + tax, 2);

        var voucher = new TravelExpenseExpenseVoucher
        {
            CompanyId = companyId,
            TravelExpenseAdvanceId = advance.Id,
            ExpenseConceptCode = request.ConceptCode.Trim(),
            ExpenseConceptName = request.ConceptCode.Trim(),
            DocumentFolio = request.DocumentFolio.Trim(),
            SubtotalAmount = request.SubtotalAmount,
            TaxAmount = tax,
            TotalAmount = total,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.TravelExpenseExpenseVouchers.Add(voucher);
        advance.TotalVoucherExpenses += total;
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(voucher.Id);
    }
}
