using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<TicketMonitorResultWave13Dto>> MonitorOrCommentTicketWave13Async(
        int companyId, TicketMonitorOrCloseWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var ticket = await _dbContext.ServiceDeskTickets
            .FirstOrDefaultAsync(x => x.Id == request.TicketId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (ticket == null)
            return Result<TicketMonitorResultWave13Dto>.Failure("Ticket no encontrado.", "TICKET_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "CLOSE")
        {
            ticket.Status = "Cerrado";
            ticket.ClosedAtUtc = DateTime.UtcNow;
            ticket.ClosedByUserName = user;
            ticket.ResolutionNotes = request.CommentOrReason.Trim();
            if (request.RatingScore.HasValue) ticket.UserRatingScore = request.RatingScore.Value;
        }
        else if (action == "MONITOR")
        {
            ticket.Status = "EnMonitoreo";
            ticket.ResolutionNotes = request.CommentOrReason.Trim();
        }
        else
        {
            _dbContext.ServiceDeskTasks.Add(new ServiceDeskTask
            {
                TicketId = ticket.Id,
                TaskFolio = $"COM-{DateTime.UtcNow:yyyyMMddHHmmss}",
                Title = "Comentario usuario",
                Description = request.CommentOrReason.Trim(),
                AssignedToUserName = user,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            });
        }

        ticket.UpdatedAtUtc = DateTime.UtcNow;
        ticket.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<TicketMonitorResultWave13Dto>.Success(new TicketMonitorResultWave13Dto(
            ticket.Id, ticket.TicketFolio, ticket.Status, ticket.UserRatingScore,
            $"Ticket {ticket.TicketFolio} actualizado ({action})."));
    }
}
