using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementPayrollService
{
    public async Task<Result<string>> TransferOrInspectDriverExpenseAdvanceWave20Async(
        TransferDriverExpenseDepositWave20Request request,
        CancellationToken cancellationToken = default)
    {
        if (!request.BitacoraTripId.HasValue || request.BitacoraTripId.Value <= 0)
        {
            return Result<string>.Failure("Favor de seleccionar una bitacora.");
        }

        if (!request.DepositAdvanceId.HasValue || request.DepositAdvanceId.Value <= 0)
        {
            return Result<string>.Failure("Favor de seleccionar una deposito por favor");
        }

        var advance = await _context.TravelExpenseAdvances
            .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && a.Id == request.DepositAdvanceId.Value && !a.IsDeleted, cancellationToken);
        if (advance is null)
        {
            return Result<string>.Failure($"Anticipo/deposito {request.DepositAdvanceId.Value} no encontrado.");
        }

        advance.TripAssignmentFolio = request.Unlink ? string.Empty : $"BIT-{request.BitacoraTripId.Value}";
        advance.Status = request.Unlink ? TravelExpenseStatus.Dispersado : TravelExpenseStatus.Comprobado;
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = "system";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(request.Unlink
            ? $"Deposito {advance.Id} desligado de bitacora."
            : $"Deposito {advance.Id} transferido a bitacora {request.BitacoraTripId.Value} (${request.TransferAmount:0.00}).");
    }
}
