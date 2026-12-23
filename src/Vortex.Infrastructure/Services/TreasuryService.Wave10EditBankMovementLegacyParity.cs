using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<string>> EditBankMovementWave10Async(
        int companyId, EditBankMovementWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var mov = await _context.BankMovements
            .FirstOrDefaultAsync(m => m.Id == request.BankMovementId && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (mov == null)
            return Result<string>.Failure("¡No se pudo modificar el movimiento, favor de intentar más tarde o llamar a Soporte!", "BANK_MOV_NOT_FOUND");

        mov.Amount = request.NewAmount;
        mov.Concept = request.Concept.Trim();
        mov.ReferenceNumber = request.ReferenceNumber.Trim();
        mov.UpdatedAtUtc = DateTime.UtcNow;
        mov.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Movimiento {mov.MovementFolio} actualizado.");
    }
}
