using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<ManualBankReconciliationWave09Response>> ManualBankReconcileMovementWave09Async(
        int companyId, ManualBankReconciliationWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var mov = await _context.BankMovements
            .FirstOrDefaultAsync(m => m.Id == request.BankMovementId && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (mov == null)
            return Result<ManualBankReconciliationWave09Response>.Failure("Movimiento bancario no encontrado.", "BANK_MOV_NOT_FOUND");

        var act = request.ActionType.Trim().ToUpperInvariant();
        mov.Status = act switch
        {
            "TRANSITO" => "EN_TRANSITO",
            "ASOCIAR_CONVENIO" => "CONVENIO_ASOCIADO",
            _ => "CONCILIADO"
        };
        if (request.RelatedInvoiceId.HasValue)
            mov.RelatedInvoiceId = request.RelatedInvoiceId.Value;

        mov.UpdatedAtUtc = DateTime.UtcNow;
        mov.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<ManualBankReconciliationWave09Response>.Success(
            new ManualBankReconciliationWave09Response(mov.Id, mov.MovementFolio, mov.Amount, mov.Status));
    }

    public async Task<Result<int>> AttachDirectDepositEvidenceWave09Async(
        int companyId, AttachDirectDepositEvidenceWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var att = new DepositDocumentAttachment
        {
            CompanyId = companyId,
            DepositoId = request.DepositoId,
            TipoDocumento = request.TipoDocumento,
            NombreArchivo = request.NombreArchivo,
            StoragePath = request.StoragePath,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.DepositDocumentAttachments.Add(att);
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(att.Id);
    }
}
