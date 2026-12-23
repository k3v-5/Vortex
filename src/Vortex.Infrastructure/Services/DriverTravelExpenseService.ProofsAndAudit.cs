using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DriverTravelExpenseService
{
    public async Task<TravelExpenseProofDto> RegisterExpenseProofAsync(int advanceId, RegisterExpenseProofPayload payload, int companyId, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IDriverTravelExpensePolicy>(companyId);

        var advance = await _context.DriverTravelAdvances
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.CompanyId == companyId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el anticipo de viático con ID {advanceId}.");

        if (advance.Status == DriverAdvanceStatus.LIQUIDADO || advance.Status == DriverAdvanceStatus.CANCELADO)
        {
            throw new InvalidOperationException($"No se pueden registrar gastos en un anticipo con estatus '{advance.Status}'.");
        }

        if (!Enum.TryParse<DriverExpenseCategory>(payload.Category, true, out var categoryEnum))
        {
            categoryEnum = DriverExpenseCategory.OTRO;
        }

        var proof = new TravelExpenseProof
        {
            CompanyId = companyId,
            DriverTravelAdvanceId = advanceId,
            Category = categoryEnum,
            DocumentType = payload.DocumentType,
            DocumentFolio = payload.DocumentFolio,
            DocumentDateUtc = payload.DocumentDateUtc,
            SupplierRfc = payload.SupplierRfc?.Trim().ToUpperInvariant(),
            SupplierName = payload.SupplierName?.Trim(),
            Subtotal = payload.Subtotal,
            IvaAmount = payload.IvaAmount,
            IvaRetentionAmount = payload.IvaRetentionAmount,
            OtherTaxesAmount = payload.OtherTaxesAmount,
            TotalAmount = payload.TotalAmount,
            AuthorizedAmount = payload.TotalAmount,
            Status = ExpenseProofStatus.REGISTRADO,
            FiscalUuid = payload.FiscalUuid?.Trim().ToLowerInvariant(),
            IsFiscalDeductible = payload.DocumentType == "CFDI_FACTURA",
            Observations = payload.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = payload.User
        };

        var (isValid, message) = policy.ValidateExpenseProof(proof, advance);
        if (!isValid)
        {
            _logger.LogWarning("Validación de comprobante de viático fallida para folio {Folio}: {Msg}", payload.DocumentFolio, message);
            throw new InvalidOperationException(message);
        }

        _context.TravelExpenseProofs.Add(proof);

        advance.VerifiedAmount += proof.AuthorizedAmount;
        advance.BalanceAmount = advance.DisbursedAmount - advance.VerifiedAmount;
        if (advance.Status == DriverAdvanceStatus.DISPERSADO)
        {
            advance.Status = DriverAdvanceStatus.EN_COMPROBACION;
        }
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = payload.User;

        await _context.SaveChangesAsync(ct);
        return MapProofToDto(proof);
    }

    public async Task<TravelExpenseProofDto> AuditExpenseProofAsync(int proofId, AuditExpenseProofPayload payload, int companyId, CancellationToken ct = default)
    {
        var proof = await _context.TravelExpenseProofs
            .Include(p => p.DriverTravelAdvance)
            .FirstOrDefaultAsync(p => p.Id == proofId && p.CompanyId == companyId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el comprobante de viático con ID {proofId}.");

        var previousAmount = proof.AuthorizedAmount;

        if (payload.ApproveAccounting)
        {
            proof.AuthorizedAmount = payload.AuthorizedAmount;
            proof.Status = ExpenseProofStatus.AUTORIZADO_CONTABILIDAD;
            proof.AccountingAuditedBy = payload.User;
            proof.AccountingAuditedAtUtc = DateTime.UtcNow;
        }
        else
        {
            proof.Status = ExpenseProofStatus.RECHAZADO;
            proof.AuthorizedAmount = 0;
            proof.RejectionReason = payload.RejectionReason ?? "Comprobante rechazado por auditoría contable";
            proof.AccountingAuditedBy = payload.User;
            proof.AccountingAuditedAtUtc = DateTime.UtcNow;
        }

        proof.UpdatedAtUtc = DateTime.UtcNow;
        proof.UpdatedBy = payload.User;

        if (proof.DriverTravelAdvance != null)
        {
            proof.DriverTravelAdvance.VerifiedAmount = proof.DriverTravelAdvance.VerifiedAmount - previousAmount + proof.AuthorizedAmount;
            proof.DriverTravelAdvance.BalanceAmount = proof.DriverTravelAdvance.DisbursedAmount - proof.DriverTravelAdvance.VerifiedAmount;
            proof.DriverTravelAdvance.UpdatedAtUtc = DateTime.UtcNow;
            proof.DriverTravelAdvance.UpdatedBy = payload.User;
        }

        await _context.SaveChangesAsync(ct);
        return MapProofToDto(proof);
    }

    public async Task<List<TravelExpenseProofDto>> GetPendingExpenseProofsAsync(int companyId, CancellationToken ct = default)
    {
        var proofs = await _context.TravelExpenseProofs
            .Where(p => p.CompanyId == companyId && p.Status == ExpenseProofStatus.REGISTRADO)
            .OrderByDescending(p => p.CreatedAtUtc)
            .Take(100)
            .ToListAsync(ct);

        return proofs.Select(MapProofToDto).ToList();
    }

    private static TravelExpenseProofDto MapProofToDto(TravelExpenseProof proof)
    {
        return new TravelExpenseProofDto(
            proof.Id,
            proof.CompanyId,
            proof.DriverTravelAdvanceId,
            proof.Category.ToString(),
            proof.DocumentType,
            proof.DocumentFolio,
            proof.DocumentDateUtc,
            proof.SupplierRfc,
            proof.SupplierName,
            proof.Subtotal,
            proof.IvaAmount,
            proof.IvaRetentionAmount,
            proof.OtherTaxesAmount,
            proof.TotalAmount,
            proof.AuthorizedAmount,
            proof.Status.ToString(),
            proof.FiscalUuid,
            proof.IsFiscalDeductible,
            proof.IsCxPExported,
            proof.CxPAccountPayableId,
            proof.OperationalAuditedBy,
            proof.AccountingAuditedBy,
            proof.Observations
        );
    }
}
