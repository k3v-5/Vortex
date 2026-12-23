using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<string>> ProcessWorkboardPdfOrTicketActionWave20Async(
        WorkboardInspectPdfTicketWave20Request request,
        CancellationToken cancellationToken = default)
    {
        var action = request.ActionKind.Trim().ToUpperInvariant();
        if (request.TicketId.HasValue && request.TicketId.Value > 0)
        {
            var ticket = await _dbContext.ServiceDeskTickets
                .FirstOrDefaultAsync(t => t.CompanyId == request.CompanyId && t.Id == request.TicketId.Value && !t.IsDeleted, cancellationToken);
            if (ticket is null)
            {
                return Result<string>.Failure($"Ticket {request.TicketId.Value} no encontrado.");
            }

            ticket.Status = action == "CLOSE_TICKET" ? "Cerrado" : "EnRevision";
            ticket.UpdatedAtUtc = DateTime.UtcNow;
            ticket.UpdatedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<string>.Success($"Ticket {ticket.TicketFolio} actualizado a {ticket.Status}.");
        }

        _dbContext.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "WorkboardPdfInspect",
            ReferenceId = action,
            Folio = $"WB-{DateTime.UtcNow:yyyyMMddHHmmss}",
            OperationCategory = action,
            OperationSubType = "PDF_INSPECT",
            OperationName = "documento.pdf",
            FormatTag = ".pdf",
            ReferencePath = $"/service-desk/wave20/{action}",
            Status = "GENERADO",
            Notes = request.Comments?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Accion {action} registrada en ServiceDesk.");
    }
}
