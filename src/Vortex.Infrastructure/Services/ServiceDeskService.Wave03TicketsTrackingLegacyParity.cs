using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<ServiceDeskTrackingReportWave03Dto>> QueryTicketsTrackingWave03Async(
        int companyId,
        string? status = null,
        string? moduleCategory = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ServiceDeskTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.ServiceDeskTickets
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status == status.Trim());

        if (!string.IsNullOrWhiteSpace(moduleCategory))
            query = query.Where(t => t.SystemModuleCategory.Contains(moduleCategory.Trim()));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(t => t.TicketFolio.Contains(term) || t.Title.Contains(term) || t.RequesterUserName.Contains(term));
        }

        var items = await query
            .OrderByDescending(t => t.ReportedAtUtc)
            .Select(t => new ServiceDeskTrackingItemWave03Dto(
                t.Id,
                t.TicketFolio,
                t.Title,
                t.TicketType,
                t.Priority,
                t.Status,
                t.RequesterUserName,
                t.RequesterDepartment,
                t.SystemModuleCategory,
                t.AssignedEngineerUserName,
                t.ReportedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<ServiceDeskTrackingReportWave03Dto>.Success(
            new ServiceDeskTrackingReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<TransitionTicketWave03Response>> TransitionTicketWave03Async(
        int companyId,
        int ticketId,
        TransitionTicketWave03Request request,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _dbContext.ServiceDeskTickets
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == ticketId, cancellationToken);

        if (ticket is null)
            return Result<TransitionTicketWave03Response>.Failure("Ocurrió un error, contacte a soporte.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var act = request.Action.Trim().ToUpperInvariant();
        string msg;

        switch (act)
        {
            case "REVIEW":
                ticket.Status = "EN_REVISION";
                ticket.WorkStartedAtUtc ??= now;
                msg = "Ticket marcado en revisión.";
                break;
            case "CANCEL_REVIEW":
                ticket.Status = "ABIERTO";
                msg = "Revisión cancelada.";
                break;
            case "SEND_VORTEX":
                ticket.Status = "ENVIADO_VORTEX";
                msg = "Ticket enviado a Vortex.";
                break;
            case "RELEASE":
                ticket.Status = "LIBERADO";
                msg = "Ticket liberado.";
                break;
            case "CLOSE":
                ticket.Status = "CERRADO";
                ticket.WorkFinishedAtUtc = now;
                msg = "Ticket cerrado correctamente.";
                break;
            default:
                return Result<TransitionTicketWave03Response>.Failure("Ocurrió un error, contacte a soporte.", "VALIDATION_ERROR");
        }

        ticket.UpdatedBy = user;
        ticket.UpdatedAtUtc = now;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TransitionTicketWave03Response>.Success(
            new TransitionTicketWave03Response(ticket.Id, ticket.TicketFolio, ticket.Status, msg));
    }

    public async Task<Result<ServiceDeskTrackingReportWave03Dto>> QueryItTicketsTrackingWave03Async(
        int companyId,
        string? status = null,
        string? engineerSearch = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ServiceDeskTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.ServiceDeskTickets
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && (t.TicketType == "TI" || t.SystemModuleCategory == "TI"));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status == status.Trim());

        if (!string.IsNullOrWhiteSpace(engineerSearch))
            query = query.Where(t => t.AssignedEngineerUserName != null && t.AssignedEngineerUserName.Contains(engineerSearch.Trim()));

        var items = await query
            .OrderByDescending(t => t.ReportedAtUtc)
            .Select(t => new ServiceDeskTrackingItemWave03Dto(
                t.Id,
                t.TicketFolio,
                t.Title,
                t.TicketType,
                t.Priority,
                t.Status,
                t.RequesterUserName,
                t.RequesterDepartment,
                t.SystemModuleCategory,
                t.AssignedEngineerUserName,
                t.ReportedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<ServiceDeskTrackingReportWave03Dto>.Success(
            new ServiceDeskTrackingReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<AutoCloseItTicketsWave03Response>> AutoCloseItTicketsWave03Async(
        int companyId,
        int daysThreshold = 3,
        string? performedBy = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<AutoCloseItTicketsWave03Response>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var cutoff = DateTime.UtcNow.AddDays(-Math.Max(0, daysThreshold));
        var user = string.IsNullOrWhiteSpace(performedBy) ? "system" : performedBy.Trim();
        var now = DateTime.UtcNow;

        var candidates = await _dbContext.ServiceDeskTickets
            .IgnoreQueryFilters()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.Status == "RESUELTO" && t.ReportedAtUtc <= cutoff)
            .ToListAsync(cancellationToken);

        foreach (var t in candidates)
        {
            t.Status = "CERRADO";
            t.WorkFinishedAtUtc ??= now;
            t.UpdatedBy = user;
            t.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<AutoCloseItTicketsWave03Response>.Success(
            new AutoCloseItTicketsWave03Response(candidates.Count, $"Se cerraron automáticamente {candidates.Count} tickets TI."));
    }
}
