using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<string>> AuthorizeOrRejectSavingsLoanWave18Async(
        AuthorizeSavingsLoanWave18Request request,
        CancellationToken cancellationToken = default)
    {
        var loan = await _context.SavingsLoans
            .FirstOrDefaultAsync(l => l.CompanyId == request.CompanyId && l.Id == request.LoanId && !l.IsDeleted, cancellationToken);
        if (loan is null)
        {
            return Result<string>.Failure($"Prestamo de caja de ahorro {request.LoanId} no encontrado.");
        }

        if (!request.Approve && string.IsNullOrWhiteSpace(request.Reason))
        {
            return Result<string>.Failure("Debe indicar el motivo del rechazo del prestamo.");
        }

        loan.Status = request.Approve ? "AUTORIZADO" : "RECHAZADO";
        loan.RejectionReason = request.Approve ? null : request.Reason!.Trim();
        loan.UpdatedAtUtc = DateTime.UtcNow;
        loan.UpdatedBy = "system";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Prestamo {loan.LoanFolio} actualizado a estado {loan.Status}.");
    }
}
