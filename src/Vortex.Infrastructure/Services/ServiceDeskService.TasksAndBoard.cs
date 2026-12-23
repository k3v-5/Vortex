using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Application.Features.ServiceDesk.Validators;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class ServiceDeskService
    {
        public async Task<IReadOnlyList<ServiceDeskTaskDto>> GetWorkBoardTasksAsync(int companyId, int? ticketId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.ServiceDeskTasks
                .AsNoTracking()
                .Include(t => t.Ticket)
                .Where(t => !t.IsDeleted && t.Ticket != null && t.Ticket.CompanyId == companyId);

            if (ticketId.HasValue)
            {
                query = query.Where(t => t.TicketId == ticketId.Value);
            }

            var list = await query.OrderBy(t => t.OrderIndex).ThenByDescending(t => t.CreatedAtUtc).ToListAsync(cancellationToken);

            return list.Select(t => new ServiceDeskTaskDto
            {
                Id = t.Id,
                TicketId = t.TicketId,
                TaskFolio = t.TaskFolio,
                Title = t.Title,
                Description = t.Description,
                KanbanColumn = t.KanbanColumn,
                Priority = t.Priority,
                AssignedToUserName = t.AssignedToUserName,
                EstimatedHours = t.EstimatedHours,
                ActualHours = t.ActualHours,
                DueDateUtc = t.DueDateUtc,
                IsCompleted = t.IsCompleted,
                OrderIndex = t.OrderIndex
            }).ToList();
        }

        public async Task<ServiceDeskTaskDto> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
        {
            var validator = new CreateTaskRequestValidator();
            var valResult = await validator.ValidateAsync(request, cancellationToken);
            if (!valResult.IsValid)
            {
                throw new InvalidOperationException($"Error de validación al crear tarea: {string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage))}");
            }

            var ticket = await _dbContext.ServiceDeskTickets
                .FirstOrDefaultAsync(t => t.Id == request.TicketId && !t.IsDeleted, cancellationToken)
                ?? throw new KeyNotFoundException($"El ticket con ID {request.TicketId} no existe.");

            var count = await _dbContext.ServiceDeskTasks.CountAsync(t => t.TicketId == request.TicketId, cancellationToken);
            var folio = $"TSK-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

            var task = new ServiceDeskTask
            {
                TicketId = request.TicketId,
                TaskFolio = folio,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                KanbanColumn = request.KanbanColumn,
                Priority = request.Priority,
                AssignedToUserName = request.AssignedToUserName.Trim(),
                EstimatedHours = request.EstimatedHours > 0 ? request.EstimatedHours : 1.0m,
                DueDateUtc = request.DueDateUtc,
                OrderIndex = count + 1,
                CreatedBy = "SYSTEM"
            };

            _dbContext.ServiceDeskTasks.Add(task);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ServiceDeskTaskDto
            {
                Id = task.Id,
                TicketId = task.TicketId,
                TaskFolio = task.TaskFolio,
                Title = task.Title,
                Description = task.Description,
                KanbanColumn = task.KanbanColumn,
                Priority = task.Priority,
                AssignedToUserName = task.AssignedToUserName,
                EstimatedHours = task.EstimatedHours,
                ActualHours = task.ActualHours,
                DueDateUtc = task.DueDateUtc,
                IsCompleted = task.IsCompleted,
                OrderIndex = task.OrderIndex
            };
        }

        public async Task<ServiceDeskTaskDto> UpdateTaskKanbanColumnAsync(int taskId, UpdateTaskKanbanRequest request, CancellationToken cancellationToken = default)
        {
            var task = await _dbContext.ServiceDeskTasks
                .FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted, cancellationToken)
                ?? throw new KeyNotFoundException($"La tarea con ID {taskId} no existe.");

            var now = DateTime.UtcNow;
            task.KanbanColumn = request.NewKanbanColumn;
            if (request.NewKanbanColumn == "Done")
            {
                task.IsCompleted = true;
                task.CompletedDateUtc = now;
            }
            else
            {
                task.IsCompleted = false;
            }

            if (request.ActualHoursSpent.HasValue && request.ActualHoursSpent.Value > 0)
            {
                task.ActualHours = request.ActualHoursSpent.Value;
            }

            task.UpdatedAtUtc = now;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ServiceDeskTaskDto
            {
                Id = task.Id,
                TicketId = task.TicketId,
                TaskFolio = task.TaskFolio,
                Title = task.Title,
                Description = task.Description,
                KanbanColumn = task.KanbanColumn,
                Priority = task.Priority,
                AssignedToUserName = task.AssignedToUserName,
                EstimatedHours = task.EstimatedHours,
                ActualHours = task.ActualHours,
                DueDateUtc = task.DueDateUtc,
                IsCompleted = task.IsCompleted,
                OrderIndex = task.OrderIndex
            };
        }
    }
}
