using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<string>> ApplyPaymentCreditNoteOrBankAdvanceWave21Async(
        TreasuryAdvancesPaymentsBalanceWave21Request request,
        CancellationToken cancellationToken = default)
    {
        var account = await _context.BankAccounts
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.Id == request.BankAccountId && !b.IsDeleted, cancellationToken);
        if (account is null)
        {
            return Result<string>.Failure($"Cuenta bancaria {request.BankAccountId} no encontrada.");
        }

        var kind = request.IsCreditNote ? "NOTA_CREDITO" : "APLICACION_PAGO";
        var movement = new BankMovement(
            0,
            request.CompanyId,
            request.BankAccountId,
            $"MOV21-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            "INGRESO",
            kind,
            request.Amount,
            request.OperationKind.Trim(),
            request.ReferenceFolio.Trim());

        _context.BankMovements.Add(movement);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Aplicacion {kind} registrada ({request.ReferenceFolio.Trim()}).");
    }
}
