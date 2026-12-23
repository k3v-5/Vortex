using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;
using Vortex.Application.Features.VendorAccountsPayable.Interfaces;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorAccountsPayableEndpoints
{
    public static IEndpointRouteBuilder MapVendorAccountsPayableEndpoints(this IEndpointRouteBuilder app)
    {
        var vendorAccountsPayableGroup = app.MapGroup("/api/v1/vendor-accounts-payable").WithTags("Vendor Accounts Payable & Neteo");

        vendorAccountsPayableGroup.MapGet("/invoices", async (int companyId, int? vendorId, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var result = await service.GetVendorInvoicesAsync(companyId, vendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_GetInvoices");

        vendorAccountsPayableGroup.MapGet("/invoices/{id:int}", async (int id, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var result = await service.GetVendorInvoiceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("VendorAccountsPayable_GetInvoiceById");

        vendorAccountsPayableGroup.MapPost("/invoices", async (CreateVendorInvoiceCommand cmd, IValidator<CreateVendorInvoiceCommand> validator, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.CreateVendorInvoiceAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-accounts-payable/invoices/{result.Value.Invoice.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_CreateInvoice");

        vendorAccountsPayableGroup.MapPost("/invoices/{id:int}/validate-sat", async (int id, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var result = await service.ValidateSatStatusAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_ValidateSat");

        vendorAccountsPayableGroup.MapPost("/invoices/{id:int}/authorize-payment", async (int id, AuthorizeVendorPaymentCommand cmd, IValidator<AuthorizeVendorPaymentCommand> validator, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            if (id != cmd.VendorInvoiceId) cmd = cmd with { VendorInvoiceId = id };
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.AuthorizeVendorPaymentAsync(id, cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_AuthorizePayment");

        vendorAccountsPayableGroup.MapGet("/neteos", async (int companyId, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var result = await service.GetNeteosAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_GetNeteos");

        vendorAccountsPayableGroup.MapPost("/neteos", async (ApplyNeteoCommand cmd, IValidator<ApplyNeteoCommand> validator, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.ApplyNeteoAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-accounts-payable/neteos/{result.Value.NeteoId}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_ApplyNeteo");

        vendorAccountsPayableGroup.MapGet("/advances", async (int companyId, int? vendorId, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var result = await service.GetAdvancesAsync(companyId, vendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_GetAdvances");

        vendorAccountsPayableGroup.MapPost("/advances", async (CreateVendorAdvanceCommand cmd, IValidator<CreateVendorAdvanceCommand> validator, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.CreateAdvanceAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-accounts-payable/advances/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_CreateAdvance");

        vendorAccountsPayableGroup.MapPost("/advances/{id:int}/authorize", async (int id, AuthorizeVendorAdvanceCommand cmd, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            if (id != cmd.AdvanceId) cmd = cmd with { AdvanceId = id };
            var result = await service.AuthorizeAdvanceAsync(id, cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_AuthorizeAdvance");

        vendorAccountsPayableGroup.MapGet("/stats", async (int companyId, IVendorAccountsPayableService service, CancellationToken ct) =>
        {
            var result = await service.GetStatsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorAccountsPayable_GetStats");

        MapNeteosLegacyParity(vendorAccountsPayableGroup);

        return app;
    }
}
