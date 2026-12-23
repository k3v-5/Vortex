using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<string>> QuickCreateTicketAndAlertWave18Async(
        QuickCreateTicketWave18Request request,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var ticket = new ServiceDeskTicket
        {
            CompanyId = request.CompanyId,
            TicketFolio = $"TKT-{now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            TicketType = "Incidente",
            Priority = string.IsNullOrWhiteSpace(request.Priority) ? "Media" : request.Priority.Trim(),
            Status = "Abierto",
            RequesterUserName = "system",
            ReportedAtUtc = now,
            SlaCommittedHours = 24,
            SlaDueAtUtc = now.AddHours(24),
            CreatedAtUtc = now,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.ServiceDeskTickets.Add(ticket);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Ticket Enviado ({ticket.TicketFolio})");
    }
}
