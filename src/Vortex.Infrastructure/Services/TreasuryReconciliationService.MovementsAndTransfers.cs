using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryReconciliationService
{
    public async Task<Result<List<BankMovementTransactionDto>>> GetBankMovementsAsync(int companyId, int? accountId, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.BankMovementTransactions
                .Include(m => m.CorporateBankAccount)
                .Where(m => m.CompanyId == companyId && !m.IsDeleted);

            if (accountId.HasValue && accountId.Value > 0)
                query = query.Where(m => m.CorporateBankAccountId == accountId.Value);

            if (fromDate.HasValue)
                query = query.Where(m => m.ValueDate >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(m => m.ValueDate <= toDate.Value.Date.AddDays(1).AddTicks(-1));

            var movements = await query
                .OrderByDescending(m => m.ValueDate)
                .ThenByDescending(m => m.Id)
                .Select(m => MapToMovementDto(m))
                .ToListAsync(ct);

            return Result<List<BankMovementTransactionDto>>.Success(movements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar movimientos bancarios para empresa {CompanyId}", companyId);
            return Result<List<BankMovementTransactionDto>>.Failure("No fue posible consultar los movimientos bancarios.");
        }
    }

    public async Task<Result<BankMovementTransactionDto>> CreateBankMovementAsync(int companyId, RegisterBankMovementRequest request, CancellationToken ct = default)
    {
        try
        {
            var account = await _dbContext.CorporateBankAccounts
                .FirstOrDefaultAsync(a => a.Id == request.CorporateBankAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
            {
                return Result<BankMovementTransactionDto>.Failure($"La cuenta bancaria con ID {request.CorporateBankAccountId} no existe.");
            }

            var folio = $"MOV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var movement = new BankMovementTransaction
            {
                CompanyId = companyId,
                CorporateBankAccountId = account.Id,
                MovementFolio = folio,
                ValueDate = request.ValueDate,
                MovementType = request.MovementType,
                Amount = request.Amount,
                Currency = request.Currency.ToUpperInvariant(),
                ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
                ReferenceNumber = request.ReferenceNumber.Trim(),
                BeneficiaryOrPayerName = request.BeneficiaryOrPayerName?.Trim() ?? string.Empty,
                BeneficiaryRfc = request.BeneficiaryRfc?.Trim() ?? string.Empty,
                Description = request.Description?.Trim() ?? string.Empty,
                LinkedTripLogisticsId = request.LinkedTripLogisticsId,
                AccountingVoucherFolio = request.AccountingVoucherFolio?.Trim(),
                IsReconciled = false
            };

            if (request.MovementType == BankMovementType.DepositoCliente ||
                request.MovementType == BankMovementType.InteresGanado)
            {
                account.CurrentBalance += request.Amount;
            }
            else
            {
                account.CurrentBalance -= request.Amount;
            }

            _dbContext.BankMovementTransactions.Add(movement);
            await _dbContext.SaveChangesAsync(ct);

            movement.CorporateBankAccount = account;
            return Result<BankMovementTransactionDto>.Success(MapToMovementDto(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar movimiento bancario para empresa {CompanyId}", companyId);
            return Result<BankMovementTransactionDto>.Failure("Ocurrió un error al registrar el movimiento bancario.");
        }
    }

    public async Task<Result<BankMovementTransactionDto>> TransferBetweenAccountsAsync(int companyId, TransferBetweenAccountsRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITreasuryReconciliationPolicy>(companyId);
            var threshold = policy.GetDualAuthorizationTransferThreshold();

            if (request.Amount >= threshold)
            {
                if (string.IsNullOrWhiteSpace(request.AuthorizerSignature1) || string.IsNullOrWhiteSpace(request.AuthorizerSignature2))
                {
                    return Result<BankMovementTransactionDto>.Failure($"El traspaso por {request.Amount:C2} supera el umbral de política ({threshold:C2}) y requiere doble autorización gerencial obligatoria.");
                }
            }

            var sourceAccount = await _dbContext.CorporateBankAccounts
                .FirstOrDefaultAsync(a => a.Id == request.SourceAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (sourceAccount == null)
                return Result<BankMovementTransactionDto>.Failure("La cuenta de origen no existe o no pertenece a la empresa.");

            var destAccount = await _dbContext.CorporateBankAccounts
                .FirstOrDefaultAsync(a => a.Id == request.DestinationAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (destAccount == null)
                return Result<BankMovementTransactionDto>.Failure("La cuenta de destino no existe o no pertenece a la empresa.");

            if (sourceAccount.CurrentBalance < request.Amount)
            {
                return Result<BankMovementTransactionDto>.Failure($"Saldo insuficiente en cuenta origen ({sourceAccount.AccountNumber}). Saldo actual: {sourceAccount.CurrentBalance:C2}.");
            }

            var batchRef = $"TRASP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            sourceAccount.CurrentBalance -= request.Amount;
            var outbound = new BankMovementTransaction
            {
                CompanyId = companyId,
                CorporateBankAccountId = sourceAccount.Id,
                MovementFolio = $"{batchRef}-OUT",
                ValueDate = DateTime.UtcNow,
                MovementType = BankMovementType.TraspasoEntreCuentas,
                Amount = request.Amount,
                Currency = request.Currency.ToUpperInvariant(),
                ExchangeRate = 1.0m,
                ReferenceNumber = request.ReferenceNumber.Trim(),
                BeneficiaryOrPayerName = destAccount.BankName + " - " + destAccount.AccountNumber,
                Description = $"Traspaso interbancario a cuenta {destAccount.AccountNumber}: {request.Concept}",
                IsReconciled = false
            };

            destAccount.CurrentBalance += request.Amount;
            var inbound = new BankMovementTransaction
            {
                CompanyId = companyId,
                CorporateBankAccountId = destAccount.Id,
                MovementFolio = $"{batchRef}-IN",
                ValueDate = DateTime.UtcNow,
                MovementType = BankMovementType.TraspasoEntreCuentas,
                Amount = request.Amount,
                Currency = request.Currency.ToUpperInvariant(),
                ExchangeRate = 1.0m,
                ReferenceNumber = request.ReferenceNumber.Trim(),
                BeneficiaryOrPayerName = sourceAccount.BankName + " - " + sourceAccount.AccountNumber,
                Description = $"Traspaso interbancario recibido de cuenta {sourceAccount.AccountNumber}: {request.Concept}",
                IsReconciled = false
            };

            _dbContext.BankMovementTransactions.Add(outbound);
            _dbContext.BankMovementTransactions.Add(inbound);
            await _dbContext.SaveChangesAsync(ct);

            outbound.CorporateBankAccount = sourceAccount;
            return Result<BankMovementTransactionDto>.Success(MapToMovementDto(outbound));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar traspaso entre cuentas para empresa {CompanyId}", companyId);
            return Result<BankMovementTransactionDto>.Failure("Ocurrió un error al procesar el traspaso entre cuentas bancarias.");
        }
    }

    public async Task<Result<BankMovementTransactionDto>> LinkDepositToTripAsync(int companyId, LinkDepositToTripRequest request, CancellationToken ct = default)
    {
        try
        {
            var movement = await _dbContext.BankMovementTransactions
                .Include(m => m.CorporateBankAccount)
                .FirstOrDefaultAsync(m => m.Id == request.MovementId && m.CompanyId == companyId && !m.IsDeleted, ct);

            if (movement == null)
                return Result<BankMovementTransactionDto>.Failure("El movimiento bancario no existe.");

            movement.LinkedTripLogisticsId = request.TripLogisticsId;
            await _dbContext.SaveChangesAsync(ct);

            return Result<BankMovementTransactionDto>.Success(MapToMovementDto(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al vincular depósito a viaje en empresa {CompanyId}", companyId);
            return Result<BankMovementTransactionDto>.Failure("Ocurrió un error al vincular el depósito bancario a la bitácora logística.");
        }
    }

    public async Task<Result<BankMovementTransactionDto>> AuthorizePensionDisbursementAsync(int companyId, AuthorizePensionDisbursementRequest request, CancellationToken ct = default)
    {
        try
        {
            var movement = await _dbContext.BankMovementTransactions
                .Include(m => m.CorporateBankAccount)
                .FirstOrDefaultAsync(m => m.Id == request.MovementId && m.CompanyId == companyId && !m.IsDeleted, ct);

            if (movement == null)
                return Result<BankMovementTransactionDto>.Failure("El movimiento bancario de pensión alimenticia no existe.");

            movement.AccountingVoucherFolio = $"POL-PENS-{DateTime.UtcNow:yyyyMM}-{movement.Id}";
            movement.Description = $"{movement.Description} | Aut: {request.AuthorizedBy.Trim()} - {request.Notes.Trim()}";

            await _dbContext.SaveChangesAsync(ct);
            return Result<BankMovementTransactionDto>.Success(MapToMovementDto(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar dispersión de pensión alimenticia en empresa {CompanyId}", companyId);
            return Result<BankMovementTransactionDto>.Failure("Ocurrió un error al autorizar la pensión alimenticia.");
        }
    }

    public async Task<Result<BankMovementTransactionDto>> ResolveSpeiReturnAsync(int companyId, ResolveSpeiReturnRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITreasuryReconciliationPolicy>(companyId);
            var movement = await _dbContext.BankMovementTransactions
                .Include(m => m.CorporateBankAccount)
                .FirstOrDefaultAsync(m => m.Id == request.MovementId && m.CompanyId == companyId && !m.IsDeleted, ct);

            if (movement == null)
                return Result<BankMovementTransactionDto>.Failure("El movimiento SPEI no existe.");

            if (policy.RequireInvestigationForDevolucionSpei(movement.Amount) && string.IsNullOrWhiteSpace(request.InvestigationFolio))
            {
                return Result<BankMovementTransactionDto>.Failure("La política corporativa exige un folio formal de investigación para devoluciones bancarias SPEI.");
            }

            movement.Description = $"{movement.Description} | Devolución resuelta (Folio: {request.InvestigationFolio}): {request.ResolutionNotes}";
            await _dbContext.SaveChangesAsync(ct);

            return Result<BankMovementTransactionDto>.Success(MapToMovementDto(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resolver devolución SPEI en empresa {CompanyId}", companyId);
            return Result<BankMovementTransactionDto>.Failure("Ocurrió un error al resolver la devolución SPEI.");
        }
    }

    private static BankMovementTransactionDto MapToMovementDto(BankMovementTransaction m) => new(
        m.Id,
        m.CompanyId,
        m.CorporateBankAccountId,
        m.CorporateBankAccount != null ? $"{m.CorporateBankAccount.BankName} - {m.CorporateBankAccount.AccountNumber}" : $"Cta #{m.CorporateBankAccountId}",
        m.MovementFolio,
        m.ValueDate,
        m.MovementType.ToString(),
        m.Amount,
        m.Currency,
        m.ExchangeRate,
        m.ReferenceNumber,
        m.BeneficiaryOrPayerName,
        m.BeneficiaryRfc,
        m.Description,
        m.IsReconciled,
        m.ManualBankReconciliationBatchId,
        m.ReconciledAtUtc,
        m.ReconciledBy,
        m.AccountingVoucherFolio,
        m.LinkedTripLogisticsId
    );
}
