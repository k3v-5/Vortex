using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    public static void MapSubLotD01133EmailOutboxLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/email-outbox", async (
            int companyId,
            int? mailBoxId,
            string? search,
            bool? hasAttachments,
            bool? isRead,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var req = new EmailOutboxFilterRequest(companyId, mailBoxId, search, hasAttachments, isRead);
            var result = await service.GetEmailOutboxDetailsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/email-outbox/attach", async (
            AttachFileToEmailRequest request,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.AttachFileToEmailAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/email-outbox/mark-read", async (
            MarkEmailAsReadRequest request,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.MarkEmailAsReadAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();
    }
}
