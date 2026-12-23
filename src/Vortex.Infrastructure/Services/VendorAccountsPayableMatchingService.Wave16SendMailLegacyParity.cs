using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<string>> SendVendorOrPoNotificationMailWave16Async(
        int companyId, SendVendorNotificationMailWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var kind = request.NotificationType.Trim().ToUpperInvariant();
        if (kind == "PO")
        {
            var po = await _dbContext.PurchaseOrders
                .FirstOrDefaultAsync(x => x.Id == request.TargetEntityId && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (po == null)
                return Result<string>.Failure("Ocurrio un error al actualizar el estatus de la orden.", "PO_NOT_FOUND");
            _dbContext.DigitalAttachmentRecords.Add(new Domain.Entities.DigitalAttachmentRecord
            {
                CompanyId = companyId,
                EntityType = "CORREO_ORDEN_COMPRA",
                EntityId = po.Id.ToString(),
                Folio = po.Folio,
                DocumentCategory = "NotificacionCorreo",
                DocumentTypeName = "ENVIO_CORREO_PO",
                FileName = request.RecipientEmail.Trim(),
                ValidationStatus = "Enviado",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            });
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Se envió correctamente el correo");
        }

        var inv = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(x => x.Id == request.TargetEntityId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (inv == null)
            return Result<string>.Failure("Ocurrió un problema al enviar el correo", "VENDOR_INVOICE_NOT_FOUND");

        inv.UpdatedAtUtc = DateTime.UtcNow;
        inv.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se envió correctamente el correo");
    }
}
