using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> BindAgreementToTripBitacoraWave09Async(
        int companyId, BindAgreementToTripBitacoraWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .Include(o => o.Tracking)
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Bitacora no encontrada.", "ORDER_NOT_FOUND");

        var cp = order.Tracking?.CartaPorteFolio ?? "";
        var ev = $"CONV:{request.CustomerAgreementId}:{request.AgreementFolio.Trim()}";
        order.SetTracking(cp, order.Tracking?.CartaPorteStatus ?? "CONVENIO_ASIGNADO", ev);
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Convenio {request.AgreementFolio} asignado a bitacora {order.Folio}.");
    }

    public async Task<Result<string>> LinkBankDepositToTripBitacoraWave09Async(
        int companyId, LinkDepositToTripBitacoraWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .Include(o => o.Tracking)
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Bitacora no encontrada.", "ORDER_NOT_FOUND");

        var mov = await _context.BankMovements
            .FirstOrDefaultAsync(m => m.Id == request.BankMovementId && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (mov == null)
            return Result<string>.Failure("Deposito bancario no encontrado.", "MOVEMENT_NOT_FOUND");

        mov.Status = "RELACIONADO_BITACORA";
        mov.RelatedInvoiceId = order.Id;
        mov.UpdatedAtUtc = DateTime.UtcNow;
        mov.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        order.SetTracking(order.Tracking?.CartaPorteFolio ?? "", order.Tracking?.CartaPorteStatus ?? "LIQUIDACION", $"DEP:{mov.MovementFolio}");

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Deposito {mov.MovementFolio} relacionado a bitacora {order.Folio}.");
    }
}
