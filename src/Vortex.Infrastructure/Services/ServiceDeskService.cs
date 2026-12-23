using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Application.Features.ServiceDesk.Services;
using Vortex.Application.Features.ServiceDesk.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services
{
    public partial class ServiceDeskService : IServiceDeskService
    {
        private readonly VortexDbContext _dbContext;
        private readonly ITenantPolicyProvider _tenantPolicyProvider;

        public ServiceDeskService(VortexDbContext dbContext, ITenantPolicyProvider tenantPolicyProvider)
        {
            _dbContext = dbContext;
            _tenantPolicyProvider = tenantPolicyProvider;
        }

        public async Task<ServiceDeskDashboardKpisDto> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default)
        {
            var tickets = await _dbContext.ServiceDeskTickets
                .AsNoTracking()
                .Where(t => t.CompanyId == companyId && !t.IsDeleted)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;
            var activeTickets = tickets.Where(t => t.Status != "Cerrado" && t.Status != "Cancelado").ToList();
            var resolvedOrClosed = tickets.Where(t => t.Status == "Resuelto" || t.Status == "Cerrado").ToList();

            var closedThisMonth = tickets.Count(t => t.Status == "Cerrado" && t.ClosedAtUtc.HasValue &&
                                                    t.ClosedAtUtc.Value.Year == now.Year && t.ClosedAtUtc.Value.Month == now.Month);

            var slaBreached = tickets.Count(t => t.IsSlaBreached || (t.Status != "Cerrado" && t.Status != "Resuelto" && t.SlaDueAtUtc < now));

            var totalEvaluated = tickets.Count(t => t.Status == "Cerrado" || t.Status == "Resuelto");
            var slaCompliance = totalEvaluated > 0
                ? Math.Round((decimal)(totalEvaluated - slaBreached) / totalEvaluated * 100m, 2)
                : 100m;

            if (slaCompliance < 0) slaCompliance = 0;

            var avgHours = resolvedOrClosed.Any(t => t.ActualLaborHours > 0)
                ? Math.Round(resolvedOrClosed.Where(t => t.ActualLaborHours > 0).Average(t => t.ActualLaborHours), 1)
                : 2.5m;

            var ratedTickets = tickets.Where(t => t.UserRatingScore > 0).ToList();
            var avgRating = ratedTickets.Any()
                ? Math.Round((decimal)ratedTickets.Average(t => t.UserRatingScore), 1)
                : 4.8m;

            return new ServiceDeskDashboardKpisDto
            {
                TotalActiveTickets = activeTickets.Count,
                NewTicketsCount = activeTickets.Count(t => t.Status == "Nuevo"),
                InProgressTicketsCount = activeTickets.Count(t => t.Status == "EnProceso" || t.Status == "Asignado" || t.Status == "EnPruebas"),
                ResolvedTicketsCount = activeTickets.Count(t => t.Status == "Resuelto"),
                ClosedThisMonthCount = closedThisMonth,
                SlaBreachedCount = slaBreached,
                SlaCompliancePercentage = slaCompliance,
                AverageResolutionHours = avgHours,
                CriticalHaltsCount = activeTickets.Count(t => t.IsCriticalSystemHalt),
                AverageUserSatisfactionScore = avgRating
            };
        }

        public async Task<IReadOnlyList<ServiceDeskTicketDto>> GetTicketsAsync(
            int companyId,
            string? status = null,
            string? priority = null,
            string? moduleCategory = null,
            string? engineer = null,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.ServiceDeskTickets
                .AsNoTracking()
                .Include(t => t.Tasks)
                .Include(t => t.Attachments)
                .Where(t => t.CompanyId == companyId && !t.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(t => t.Status == status);

            if (!string.IsNullOrWhiteSpace(priority))
                query = query.Where(t => t.Priority == priority);

            if (!string.IsNullOrWhiteSpace(moduleCategory))
                query = query.Where(t => t.SystemModuleCategory == moduleCategory);

            if (!string.IsNullOrWhiteSpace(engineer))
                query = query.Where(t => t.AssignedEngineerUserName == engineer);

            var list = await query.OrderByDescending(t => t.ReportedAtUtc).ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;
            return list.Select(t => MapTicketToDto(t, now)).ToList();
        }

        public async Task<ServiceDeskTicketDto?> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var ticket = await _dbContext.ServiceDeskTickets
                .AsNoTracking()
                .Include(t => t.Tasks)
                .Include(t => t.Attachments)
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, cancellationToken);

            return ticket == null ? null : MapTicketToDto(ticket, DateTime.UtcNow);
        }

        public async Task<ServiceDeskTicketDto> CreateTicketAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
        {
            var validator = new CreateTicketRequestValidator();
            var valResult = await validator.ValidateAsync(request, cancellationToken);
            if (!valResult.IsValid)
            {
                throw new InvalidOperationException($"Error de validación al crear ticket: {string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage))}");
            }

            var policy = _tenantPolicyProvider.GetPolicy<IServiceDeskPolicy>(request.CompanyId);
            var slaHours = policy.CalculateSlaHours(request.Priority, request.SystemModuleCategory, request.IsCriticalSystemHalt);
            var now = DateTime.UtcNow;
            var slaDue = now.AddHours(slaHours);

            var ticketCount = await _dbContext.ServiceDeskTickets.CountAsync(t => t.CompanyId == request.CompanyId, cancellationToken);
            var folio = $"TCK-{now:yyyy}-{(ticketCount + 1):D5}";

            var ticket = new ServiceDeskTicket
            {
                CompanyId = request.CompanyId,
                TicketFolio = folio,
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                TicketType = request.TicketType,
                Priority = request.Priority,
                Status = "Nuevo",
                RequesterUserName = request.RequesterUserName.Trim(),
                RequesterEmail = request.RequesterEmail.Trim(),
                RequesterDepartment = request.RequesterDepartment.Trim(),
                RequesterWorkstationOrDevice = request.RequesterWorkstationOrDevice.Trim(),
                SystemModuleCategory = request.SystemModuleCategory.Trim(),
                ReportedAtUtc = now,
                SlaCommittedHours = slaHours,
                SlaDueAtUtc = slaDue,
                IsCriticalSystemHalt = request.IsCriticalSystemHalt,
                EstimatedLaborHours = request.EstimatedLaborHours > 0 ? request.EstimatedLaborHours : 1.0m,
                ParentTicketId = request.ParentTicketId,
                CreatedBy = request.RequesterUserName
            };

            _dbContext.ServiceDeskTickets.Add(ticket);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var task = new ServiceDeskTask
            {
                TicketId = ticket.Id,
                TaskFolio = $"TSK-{now:yyyy}-00001",
                Title = $"Diagnóstico preliminar: {ticket.Title}",
                Description = "Revisión técnica inicial, reproducción del incidente y análisis de trazas.",
                KanbanColumn = "Backlog",
                Priority = ticket.Priority,
                AssignedToUserName = "Mesa de Ayuda TI",
                EstimatedHours = ticket.EstimatedLaborHours,
                OrderIndex = 1,
                CreatedBy = ticket.RequesterUserName
            };
            _dbContext.ServiceDeskTasks.Add(task);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return MapTicketToDto(ticket, now);
        }

        public async Task<ServiceDeskTicketDto> AssignTicketAsync(int id, AssignTicketRequest request, CancellationToken cancellationToken = default)
        {
            var ticket = await _dbContext.ServiceDeskTickets
                .Include(t => t.Tasks)
                .Include(t => t.Attachments)
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, cancellationToken)
                ?? throw new KeyNotFoundException($"El ticket con ID {id} no existe.");

            var now = DateTime.UtcNow;
            ticket.AssignedEngineerUserName = request.AssignedEngineerUserName.Trim();
            ticket.AssignedByUserName = request.AssignedByUserName.Trim();
            ticket.AssignedAtUtc = now;
            ticket.Status = ticket.Status == "Nuevo" ? "Asignado" : ticket.Status;
            ticket.UpdatedAtUtc = now;
            ticket.UpdatedBy = request.AssignedByUserName;

            if (request.EstimatedLaborHours.HasValue && request.EstimatedLaborHours.Value > 0)
            {
                ticket.EstimatedLaborHours = request.EstimatedLaborHours.Value;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapTicketToDto(ticket, now);
        }

        public async Task<ServiceDeskTicketDto> ResolveTicketAsync(int id, ResolveTicketRequest request, CancellationToken cancellationToken = default)
        {
            var validator = new ResolveTicketRequestValidator();
            var valResult = await validator.ValidateAsync(request, cancellationToken);
            if (!valResult.IsValid)
            {
                throw new InvalidOperationException($"Error de validación al resolver ticket: {string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage))}");
            }

            var ticket = await _dbContext.ServiceDeskTickets
                .Include(t => t.Tasks)
                .Include(t => t.Attachments)
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, cancellationToken)
                ?? throw new KeyNotFoundException($"El ticket con ID {id} no existe.");

            var now = DateTime.UtcNow;
            ticket.Status = "Resuelto";
            ticket.ResolvedAtUtc = now;
            ticket.WorkFinishedAtUtc = now;
            ticket.ResolutionNotes = request.ResolutionNotes.Trim();
            ticket.RootCauseAnalysis = request.RootCauseAnalysis?.Trim();
            ticket.ActualLaborHours = request.ActualLaborHours > 0 ? request.ActualLaborHours : 1.0m;
            ticket.IsSlaBreached = now > ticket.SlaDueAtUtc;
            ticket.UpdatedAtUtc = now;
            ticket.UpdatedBy = request.ResolvedByUserName;

            foreach (var tsk in ticket.Tasks.Where(t => !t.IsCompleted))
            {
                tsk.KanbanColumn = "Done";
                tsk.IsCompleted = true;
                tsk.CompletedDateUtc = now;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapTicketToDto(ticket, now);
        }

        public async Task<ServiceDeskTicketDto> CloseTicketAsync(int id, CloseTicketRequest request, CancellationToken cancellationToken = default)
        {
            var ticket = await _dbContext.ServiceDeskTickets
                .Include(t => t.Tasks)
                .Include(t => t.Attachments)
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, cancellationToken)
                ?? throw new KeyNotFoundException($"El ticket con ID {id} no existe.");

            var policy = _tenantPolicyProvider.GetPolicy<IServiceDeskPolicy>(ticket.CompanyId);
            var (isValid, errorMessage) = policy.ValidateTicketClosure(ticket, request.ClosingTokenHmac);
            if (!isValid)
            {
                throw new InvalidOperationException($"No se puede cerrar el ticket: {errorMessage}");
            }

            var now = DateTime.UtcNow;
            ticket.Status = "Cerrado";
            ticket.ClosedAtUtc = now;
            ticket.ClosedByUserName = request.ClosedByUserName.Trim();
            ticket.UserRatingScore = Math.Clamp(request.UserRatingScore, 1, 5);
            ticket.UserFeedbackComments = request.UserFeedbackComments?.Trim();
            ticket.DigitalClosingSealSha256 = policy.GenerateClosingSeal(ticket, request.ClosedByUserName);
            ticket.UpdatedAtUtc = now;
            ticket.UpdatedBy = request.ClosedByUserName;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapTicketToDto(ticket, now);
        }

        private static ServiceDeskTicketDto MapTicketToDto(ServiceDeskTicket t, DateTime now)
        {
            var isSlaBreached = t.IsSlaBreached || (t.Status != "Cerrado" && t.Status != "Resuelto" && t.SlaDueAtUtc < now);
            return new ServiceDeskTicketDto
            {
                Id = t.Id,
                CompanyId = t.CompanyId,
                TicketFolio = t.TicketFolio,
                Title = t.Title,
                Description = t.Description,
                TicketType = t.TicketType,
                Priority = t.Priority,
                Status = t.Status,
                RequesterUserName = t.RequesterUserName,
                RequesterEmail = t.RequesterEmail,
                RequesterDepartment = t.RequesterDepartment,
                RequesterWorkstationOrDevice = t.RequesterWorkstationOrDevice,
                SystemModuleCategory = t.SystemModuleCategory,
                AssignedEngineerUserName = t.AssignedEngineerUserName,
                AssignedAtUtc = t.AssignedAtUtc,
                ReportedAtUtc = t.ReportedAtUtc,
                WorkStartedAtUtc = t.WorkStartedAtUtc,
                WorkFinishedAtUtc = t.WorkFinishedAtUtc,
                ResolvedAtUtc = t.ResolvedAtUtc,
                ClosedAtUtc = t.ClosedAtUtc,
                ClosedByUserName = t.ClosedByUserName,
                SlaCommittedHours = t.SlaCommittedHours,
                SlaDueAtUtc = t.SlaDueAtUtc,
                IsSlaBreached = isSlaBreached,
                IsCriticalSystemHalt = t.IsCriticalSystemHalt,
                EstimatedLaborHours = t.EstimatedLaborHours,
                ActualLaborHours = t.ActualLaborHours,
                ResolutionNotes = t.ResolutionNotes,
                RootCauseAnalysis = t.RootCauseAnalysis,
                UserRatingScore = t.UserRatingScore,
                UserFeedbackComments = t.UserFeedbackComments,
                DigitalClosingSealSha256 = t.DigitalClosingSealSha256,
                ParentTicketId = t.ParentTicketId,
                ReworkCount = t.ReworkCount,
                TasksCount = t.Tasks?.Count ?? 0,
                AttachmentsCount = t.Attachments?.Count ?? 0
            };
        }
    }
}
