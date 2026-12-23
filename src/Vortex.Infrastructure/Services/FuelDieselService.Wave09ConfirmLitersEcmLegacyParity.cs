using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<string>> ConfirmFuelLitersLoadedWave09Async(
        int companyId, ConfirmFuelLitersWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var ev = await _context.FuelLoadingEvents
            .FirstOrDefaultAsync(f => f.Id == request.FuelLoadingEventId && f.CompanyId == companyId && !f.IsDeleted, ct);
        if (ev == null)
            return Result<string>.Failure("Carga de diesel no encontrada.", "FUEL_EVENT_NOT_FOUND");

        ev.LitersLoaded = request.ConfirmedLiters;
        ev.TotalCost = decimal.Round(request.ConfirmedLiters * ev.CostPerLiter, 2);
        ev.Status = "CONFIRMADO";
        ev.UpdatedAtUtc = DateTime.UtcNow;
        ev.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Litros confirmados ({ev.LitersLoaded:F2} L) en carga {ev.LoadingFolio}.");
    }

    public async Task<Result<int>> SaveEcmDownloadAttachmentWave09Async(
        int companyId, SaveEcmDownloadAttachmentWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var entity = new EcmDownloadAttachment
        {
            CompanyId = companyId,
            DownloadRecordId = request.DownloadRecordId,
            DocumentType = request.DocumentType,
            FileName = request.FileName,
            StoragePath = request.StoragePath,
            UploadedBy = string.IsNullOrWhiteSpace(user) ? "system" : user,
            UploadedAtUtc = now,
            IsActive = true,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.EcmDownloadAttachments.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id);
    }
}
