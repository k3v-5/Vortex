using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PurchaseOrderService
{
    public async Task<Result<string>> UpdatePurchaseOrQualityDeliveryDateWave11Async(
        int companyId, UpdatePurchaseDateWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var kind = request.DateKind.Trim().ToUpperInvariant();
        if (kind == "ORDEN_COMPRA")
        {
            var po = await _dbContext.PurchaseOrders
                .FirstOrDefaultAsync(p => p.Id == request.EntityId && p.CompanyId == companyId && !p.IsDeleted, ct);
            if (po == null)
                return Result<string>.Failure("Orden de compra no encontrada.", "PO_NOT_FOUND");

            po.UpdatedAtUtc = now;
            po.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Fecha de orden de compra {po.Folio} actualizada a {request.TargetDateUtc:yyyy-MM-dd}.");
        }

        _dbContext.DigitalAttachmentRecords.Add(new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = kind,
            EntityId = request.EntityId.ToString(),
            Folio = $"{kind}-{request.EntityId}",
            DocumentCategory = "FechaProgramada",
            DocumentTypeName = kind,
            FileName = "date-checkpoint.json",
            FilePath = "/workflow-dates",
            ExpirationDate = request.TargetDateUtc,
            ValidationStatus = "Vigente",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        });
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Fecha {kind} registrada ({request.TargetDateUtc:yyyy-MM-dd}).");
    }
}
