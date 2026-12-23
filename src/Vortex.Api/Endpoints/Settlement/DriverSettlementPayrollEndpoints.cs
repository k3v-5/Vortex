using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class DriverSettlementPayrollEndpoints
{
    public static IEndpointRouteBuilder MapDriverSettlementPayrollEndpoints(this IEndpointRouteBuilder app)
    {
        var driverSettlementPayrollGroup = app.MapGroup("/api/v1/driver-settlement-payroll")
            .WithTags("Driver Settlement Payroll");

        driverSettlementPayrollGroup.MapGet("/summary", async (int? companyId, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var summary = await service.GetSummaryAsync(companyId, ct);
            return Results.Ok(summary);
        }).WithName("DriverSettlement_GetSummary");

        driverSettlementPayrollGroup.MapGet("/settlements", async (
            int? companyId,
            string? filtro,
            int? driverId,
            string? status,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var list = await service.GetSettlementsAsync(companyId, filtro, driverId, status, ct);
            return Results.Ok(list);
        }).WithName("DriverSettlement_GetSettlements");

        driverSettlementPayrollGroup.MapGet("/settlements/{id:int}", async (int id, int? companyId, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var result = await service.GetSettlementByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("DriverSettlement_GetSettlementById");

        driverSettlementPayrollGroup.MapPost("/settlements", async (CreateDriverPayrollSettlementDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var result = await service.CreateSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/driver-settlement-payroll/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_CreateSettlement");

        driverSettlementPayrollGroup.MapPost("/settlements/{id:int}/authorize", async (int id, AuthorizeDriverPayrollSettlementDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var req = request with { SettlementId = id };
            var result = await service.AuthorizeSettlementAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_AuthorizeSettlement");

        driverSettlementPayrollGroup.MapPost("/settlements/{id:int}/revoke", async (int id, RevokeDriverPayrollSettlementDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var req = request with { SettlementId = id };
            var result = await service.RevokeSettlementAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_RevokeSettlement");

        driverSettlementPayrollGroup.MapPost("/settlements/{id:int}/cancel", async (int id, CancelDriverPayrollSettlementDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var req = request with { SettlementId = id };
            var result = await service.CancelSettlementAsync(req, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_CancelSettlement");

        driverSettlementPayrollGroup.MapPost("/settlements/{id:int}/stamp", async (int id, int companyId, string user, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var result = await service.StampCfdiAsync(id, companyId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_StampCfdi");

        driverSettlementPayrollGroup.MapPost("/bonuses", async (AddSettlementBonusDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var result = await service.CreateBonusAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/driver-settlement-payroll/bonuses/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_AddBonus");

        driverSettlementPayrollGroup.MapPost("/expenses", async (AddSettlementExpenseDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var result = await service.CreateExpenseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/driver-settlement-payroll/expenses/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_AddExpense");

        driverSettlementPayrollGroup.MapPost("/document-audits", async (AuditSettlementDocumentDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var result = await service.AuditDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/driver-settlement-payroll/document-audits/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_AuditDocument");

        driverSettlementPayrollGroup.MapGet("/bank-batches", async (int? companyId, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var list = await service.GetBankBatchesAsync(companyId, ct);
            return Results.Ok(list);
        }).WithName("DriverSettlement_GetBankBatches");

        driverSettlementPayrollGroup.MapPost("/bank-batches", async (GenerateBankBatchDto request, IDriverSettlementPayrollService service, CancellationToken ct) =>
        {
            var result = await service.GenerateBankBatchAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/driver-settlement-payroll/bank-batches/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("DriverSettlement_GenerateBankBatch");

        DriverSettlementPayrollEndpointsGastosLiquidacionesParity.MapGastosLiquidacionesLegacyParity(driverSettlementPayrollGroup);
        MapSettlementTreasuryLayoutLegacyParity(driverSettlementPayrollGroup);
        MapD01105SupportTypesLegacyParity(driverSettlementPayrollGroup);
        MapD01204SettlementReportsLegacyParity(driverSettlementPayrollGroup);
        MapWave17DriverSettlementOtherEndpoints(driverSettlementPayrollGroup);
        MapWave19DriverSettlementOtherEndpoints(driverSettlementPayrollGroup);
        MapWave20DriverSettlementOtherEndpoints(driverSettlementPayrollGroup);
        MapWave26DriverSettlementOtherEndpoints(driverSettlementPayrollGroup);

        return app;
    }
}
