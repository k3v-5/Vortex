using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<string>> ManageComplementReconcileOrAccountingWave23Async(
        TreasuryComplementReconcileAccountingWave23Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.OperationKind, "DELETE_COMPLEMENT", StringComparison.OrdinalIgnoreCase))
        {
            var existing = await _context.BankMovements
                .FirstOrDefaultAsync(m => m.CompanyId == request.CompanyId
                    && m.Id == (request.ExistingRecordId ?? 0)
                    && !m.IsDeleted, cancellationToken);
            if (existing is null)
            {
                return Result<string>.Failure($"Complemento/movimiento {request.ExistingRecordId} no encontrado.");
            }

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = "system";
            await _context.SaveChangesAsync(cancellationToken);
            return Result<string>.Success("El registro se eliminó correctamente.");
        }

        var acct = await _context.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.Id == request.BankAccountId && !b.IsDeleted, cancellationToken);
        if (acct is null)
        {
            return Result<string>.Failure($"Cuenta bancaria {request.BankAccountId} no encontrada.");
        }

        var mov = new BankMovement(
            0,
            request.CompanyId,
            request.BankAccountId,
            $"MOV23-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            "INGRESO",
            request.OperationKind.Trim(),
            request.Amount,
            request.Folio.Trim(),
            request.Folio.Trim());

        _context.BankMovements.Add(mov);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Movimiento {request.OperationKind.Trim()} registrado ({mov.Id}).");
    }
}
