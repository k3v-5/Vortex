using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Features.CommercialAgreements.Services;
using Vortex.Application.Features.CommercialAgreements.Validators;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class FreightCommercialAgreementsEndpoints
{
    private static void MapCustomerTransfersAndCodesParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/customer-transfers/{id:int}", async (
            int id,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCustomerTransferClientByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightCommercial_GetCustomerTransferById");

        group.MapPost("/customer-transfers", async (
            [FromBody] SaveCustomerTransferClientRequest request,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validator = new SaveCustomerTransferClientRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveCustomerTransferClientAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_SaveCustomerTransfer");

        group.MapDelete("/customer-transfers/{id:int}", async (
            int id,
            [FromQuery] string? user,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteCustomerTransferClientAsync(id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_DeleteCustomerTransfer");

        group.MapGet("/product-code-sequences", async (
            [FromQuery] string? tipo,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetProductCodeSequenceConfigAsync(tipo ?? "CODIGO", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightCommercial_GetProductCodeSequence");

        group.MapPost("/product-code-sequences", async (
            [FromBody] SaveProductCodeConfigRequest request,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validator = new SaveProductCodeConfigRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveProductCodeSequenceConfigAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_SaveProductCodeSequence");

        group.MapDelete("/product-code-sequences/{id:int}", async (
            int id,
            [FromQuery] string? tipo,
            [FromQuery] string? user,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteProductCodeSequenceConfigAsync(id, tipo ?? "CODIGO", user, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_DeleteProductCodeSequence");

        group.MapGet("/credit-note-concepts/legacy/{id:int}", async (
            int id,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCreditNoteConceptByIdLegacyAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightCommercial_GetCreditNoteConceptLegacyById");

        group.MapPost("/credit-note-concepts/legacy-save", async (
            [FromBody] SaveCreditNoteConceptLegacyRequest request,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveCreditNoteConceptLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_SaveCreditNoteConceptLegacy");

        group.MapDelete("/credit-note-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] string? user,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteCreditNoteConceptLegacyAsync(id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_DeleteCreditNoteConceptLegacy");
    }
}
