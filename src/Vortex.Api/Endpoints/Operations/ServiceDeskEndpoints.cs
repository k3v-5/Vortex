using System;
using Vortex.Api.Extensions;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Application.Features.ServiceDesk.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ServiceDeskEndpoints
{
    public static IEndpointRouteBuilder MapServiceDeskEndpoints(this IEndpointRouteBuilder app)
    {
        var serviceDeskGroup = app.MapGroup("/api/v1/service-desk").WithTags("ServiceDesk");

        serviceDeskGroup.MapGet("/dashboard", async (
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var kpis = await service.GetDashboardKpisAsync(resolvedCompanyId, ct);
            return Results.Ok(kpis);
        }).WithName("ServiceDesk_GetDashboardKpis");

        serviceDeskGroup.MapGet("/tickets", async (
            string? status,
            string? priority,
            string? moduleCategory,
            string? engineer,
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var tickets = await service.GetTicketsAsync(resolvedCompanyId, status, priority, moduleCategory, engineer, ct);
            return Results.Ok(tickets);
        }).WithName("ServiceDesk_GetTickets");

        serviceDeskGroup.MapGet("/tickets/{id:int}", async (
            int id,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var ticket = await service.GetTicketByIdAsync(id, ct);
            return ticket != null ? Results.Ok(ticket) : Results.NotFound(new { error = $"Ticket {id} no encontrado." });
        }).WithName("ServiceDesk_GetTicketById");

        serviceDeskGroup.MapPost("/tickets", async (
            CreateTicketRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            if (request.CompanyId <= 0) request.CompanyId = resolvedCompanyId;
            try
            {
                var ticket = await service.CreateTicketAsync(request, ct);
                return Results.Created($"/api/v1/service-desk/tickets/{ticket.Id}", ticket);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ServiceDesk_CreateTicket");

        serviceDeskGroup.MapPost("/tickets/{id:int}/assign", async (
            int id,
            AssignTicketRequest request,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            try
            {
                var ticket = await service.AssignTicketAsync(id, request, ct);
                return Results.Ok(ticket);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound(new { error = $"Ticket {id} no encontrado." });
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ServiceDesk_AssignTicket");

        serviceDeskGroup.MapPost("/tickets/{id:int}/resolve", async (
            int id,
            ResolveTicketRequest request,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            try
            {
                var ticket = await service.ResolveTicketAsync(id, request, ct);
                return Results.Ok(ticket);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound(new { error = $"Ticket {id} no encontrado." });
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ServiceDesk_ResolveTicket");

        serviceDeskGroup.MapPost("/tickets/{id:int}/close", async (
            int id,
            CloseTicketRequest request,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            try
            {
                var ticket = await service.CloseTicketAsync(id, request, ct);
                return Results.Ok(ticket);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound(new { error = $"Ticket {id} no encontrado." });
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ServiceDesk_CloseTicket");

        serviceDeskGroup.MapGet("/workboard", async (
            int? ticketId,
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var tasks = await service.GetWorkBoardTasksAsync(resolvedCompanyId, ticketId, ct);
            return Results.Ok(tasks);
        }).WithName("ServiceDesk_GetWorkBoardTasks");

        serviceDeskGroup.MapPost("/tasks", async (
            CreateTaskRequest request,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            try
            {
                var task = await service.CreateTaskAsync(request, ct);
                return Results.Created($"/api/v1/service-desk/tasks/{task.Id}", task);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ServiceDesk_CreateTask");

        serviceDeskGroup.MapPut("/tasks/{taskId:int}/kanban", async (
            int taskId,
            UpdateTaskKanbanRequest request,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            try
            {
                var task = await service.UpdateTaskKanbanColumnAsync(taskId, request, ct);
                return Results.Ok(task);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound(new { error = $"Tarea {taskId} no encontrada." });
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ServiceDesk_UpdateTaskKanban");

        serviceDeskGroup.MapGet("/knowledge-articles", async (
            string? category,
            string? query,
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var articles = await service.GetKnowledgeArticlesAsync(resolvedCompanyId, category, query, ct);
            return Results.Ok(articles);
        }).WithName("ServiceDesk_GetKnowledgeArticles");

        serviceDeskGroup.MapPost("/knowledge-articles", async (
            CreateKnowledgeArticleRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            if (request.CompanyId <= 0) request.CompanyId = resolvedCompanyId;
            try
            {
                var article = await service.CreateKnowledgeArticleAsync(request, ct);
                return Results.Created($"/api/v1/service-desk/knowledge-articles/{article.Id}", article);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ServiceDesk_CreateKnowledgeArticle");

        serviceDeskGroup.MapPost("/knowledge-articles/{articleId:int}/vote", async (
            int articleId,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var voted = await service.VoteArticleHelpfulAsync(articleId, ct);
            return Results.Ok(new { success = voted });
        }).WithName("ServiceDesk_VoteArticleHelpful");

        serviceDeskGroup.MapGet("/module-classifications", async (
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var modules = await service.GetModuleClassificationsAsync(resolvedCompanyId, ct);
            return Results.Ok(modules);
        }).WithName("ServiceDesk_GetModuleClassifications");

        serviceDeskGroup.MapGet("/preventive-tasks", async (
            int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var tasks = await service.GetPreventiveTasksAsync(resolvedCompanyId, ct);
            return Results.Ok(tasks);
        }).WithName("ServiceDesk_GetPreventiveTasks");

        MapModuleClassificationsLegacyParity(serviceDeskGroup);
        MapLegacyTicketsParity(serviceDeskGroup);
        MapD01105TicketDetailLegacyParity(serviceDeskGroup);
        MapWave03TicketsTrackingLegacyParity(serviceDeskGroup);
        MapWave13ServiceDeskPickEndpoints(serviceDeskGroup);
        MapWave18ServiceDeskOtherEndpoints(serviceDeskGroup);
        MapWave19ServiceDeskOtherEndpoints(serviceDeskGroup);
        MapWave20ServiceDeskOtherEndpoints(serviceDeskGroup);

        return app;
    }
}
