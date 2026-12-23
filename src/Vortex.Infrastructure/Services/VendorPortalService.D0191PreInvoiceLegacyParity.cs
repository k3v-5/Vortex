using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorPortalService
{
    public async Task<Result<SubmitVendorPreInvoiceLegacyResult>> SubmitPreInvoiceLegacyAsync(
        int companyId,
        SubmitPreInvoiceRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SubmitVendorPreInvoiceLegacyResult>.Failure("Empresa requerida.");

        if (request.PurchaseOrderId.HasValue && request.PurchaseOrderId.Value > 0)
        {
            var poExistsInTenant = await _context.PurchaseOrders
                .AsNoTracking()
                .AnyAsync(p => p.Id == request.PurchaseOrderId.Value && p.CompanyId == companyId && !p.IsDeleted, ct);

            if (!poExistsInTenant)
                return Result<SubmitVendorPreInvoiceLegacyResult>.Failure("La orden de compra no pertenece a la empresa activa.");
        }

        var scopedRequest = request with { CompanyId = companyId };
        var result = await SubmitPreInvoiceAsync(scopedRequest, ct);
        if (!result.IsSuccess)
            return Result<SubmitVendorPreInvoiceLegacyResult>.Failure(result.Error ?? "Error al enviar prefactura.", result.ErrorCode);

        return Result<SubmitVendorPreInvoiceLegacyResult>.Success(
            new SubmitVendorPreInvoiceLegacyResult(result.Value!, "Prefactura de proveedor enviada correctamente."));
    }

    public async Task<Result<VendorPreInvoiceSubmissionDto>> AuthorizePreInvoiceLegacyAsync(
        int companyId,
        int submissionId,
        string authorizedBy,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorPreInvoiceSubmissionDto>.Failure("Empresa requerida.");

        var belongsToTenant = await _context.VendorPreInvoiceSubmissions
            .AsNoTracking()
            .AnyAsync(s => s.Id == submissionId && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (!belongsToTenant)
            return Result<VendorPreInvoiceSubmissionDto>.Failure("Prefactura no encontrada en la empresa activa.");

        var actor = string.IsNullOrWhiteSpace(authorizedBy) ? "SYSTEM" : authorizedBy.Trim();
        return await AuthorizePreInvoiceAsync(submissionId, actor, ct);
    }

    public async Task<Result<VendorSubmissionObservationDto>> CreateObservationLegacyAsync(
        int companyId,
        AddSubmissionObservationRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorSubmissionObservationDto>.Failure("Empresa requerida.");

        var belongsToTenant = await _context.VendorPreInvoiceSubmissions
            .AsNoTracking()
            .AnyAsync(s => s.Id == request.SubmissionId && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (!belongsToTenant)
            return Result<VendorSubmissionObservationDto>.Failure("Prefactura no encontrada en la empresa activa.");

        return await CreateObservationAsync(request, ct);
    }
}
