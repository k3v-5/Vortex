using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;
using Vortex.Application.Features.CrossBorderAndForeignTrade.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.BorderCrossing;

public static class CrossBorderForeignTradeEndpoints
{
    public static IEndpointRouteBuilder MapCrossBorderForeignTradeEndpoints(this IEndpointRouteBuilder app)
    {
        var crossBorderGroup = app.MapGroup("/api/v1/cross-border")
            .WithTags("CrossBorderAndForeignTrade - Comercio Exterior, Pedimentos, Facturación CFDI y Cobranza USA");

        crossBorderGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpiSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_GetKpis");

        crossBorderGroup.MapPost("/declarations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCustomsDeclarationRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateCustomsDeclarationAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_CreateDeclaration");

        crossBorderGroup.MapPut("/declarations/{id:int}/status", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateCustomsDeclarationStatusRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.UpdateCustomsDeclarationStatusAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_UpdateDeclarationStatus");

        crossBorderGroup.MapGet("/declarations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCustomsDeclarationsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_GetDeclarations");

        crossBorderGroup.MapGet("/declarations/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCustomsDeclarationByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CrossBorder_GetDeclarationById");

        crossBorderGroup.MapPost("/tariffs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateTariffClassificationRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateTariffClassificationAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_CreateTariff");

        crossBorderGroup.MapGet("/tariffs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTariffClassificationsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_GetTariffs");

        crossBorderGroup.MapPost("/invoices", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateForeignTradeInvoiceRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateForeignTradeInvoiceAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_CreateInvoice");

        crossBorderGroup.MapPost("/invoices/{id:int}/stamp", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] StampForeignTradeInvoiceRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.StampForeignTradeInvoiceAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_StampInvoice");

        crossBorderGroup.MapGet("/invoices", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetForeignTradeInvoicesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_GetInvoices");

        crossBorderGroup.MapGet("/invoices/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetForeignTradeInvoiceByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CrossBorder_GetInvoiceById");

        crossBorderGroup.MapPost("/interchanges", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCarrierInterchangeRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateCarrierInterchangeAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_CreateInterchange");

        crossBorderGroup.MapPut("/interchanges/{id:int}/damage", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RecordInterchangeDamageRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.CreateInterchangeDamageAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_RecordInterchangeDamage");

        crossBorderGroup.MapGet("/interchanges", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCarrierInterchangesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_GetInterchanges");

        crossBorderGroup.MapPost("/agencies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCustomsBrokerAgencyRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateCustomsBrokerAgencyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_CreateAgency");

        crossBorderGroup.MapGet("/agencies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCustomsBrokerAgenciesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_GetAgencies");

        crossBorderGroup.MapPost("/receivables/{id:int}/pay", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ApplyReceivablePaymentRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.ApplyReceivablePaymentAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_ApplyReceivablePayment");

        crossBorderGroup.MapGet("/receivables", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetReceivableAccountsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_GetReceivables");

        crossBorderGroup.MapPost("/exchange-rate/calculate", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CalculateExchangeRateRequest request,
            ITenantContext tenantContext, ICrossBorderAndForeignTradeService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CalculateExchangeRateAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CrossBorder_CalculateExchangeRate");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
