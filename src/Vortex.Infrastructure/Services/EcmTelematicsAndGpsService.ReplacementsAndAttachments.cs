using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EcmTelematicsAndGpsService
{
    public async Task<Result<GpsDeviceReplacementRequestDto>> RequestHardwareReplacementAsync(RequestHardwareReplacementRequest request, CancellationToken ct = default)
    {
        var validation = await _replacementValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GpsDeviceReplacementRequestDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = _tenantContext.CurrentCompanyId;
        var unit = await _dbContext.Units.FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId, ct);
        if (unit == null)
            return Result<GpsDeviceReplacementRequestDto>.Failure($"La unidad {request.UnitId} no existe.");

        var hardware = await _dbContext.GpsExternalDeviceHardwares.FirstOrDefaultAsync(h => h.Id == request.OriginalHardwareId, ct);
        if (hardware == null)
            return Result<GpsDeviceReplacementRequestDto>.Failure($"El hardware GPS {request.OriginalHardwareId} no existe.");

        string? driverName = null;
        if (request.ResponsibleDriverId.HasValue)
        {
            var driver = await _dbContext.Employees.FirstOrDefaultAsync(e => e.Id == request.ResponsibleDriverId.Value, ct);
            driverName = driver?.FullName;
        }

        var count = await _dbContext.GpsDeviceReplacementRequests.CountAsync(ct) + 1;
        var folio = $"REP-GPS-{DateTime.UtcNow.Year}-{count:D5}";

        var rep = new GpsDeviceReplacementRequest
        {
            CompanyId = companyId,
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            OriginalHardwareId = hardware.Id,
            ReplacementFolio = folio,
            FailureReason = request.FailureReason,
            IncidentDateUtc = DateTime.UtcNow,
            EstimatedReplacementCost = request.EstimatedReplacementCost,
            ChargeToDriver = request.ChargeToDriver,
            ResponsibleDriverId = request.ResponsibleDriverId,
            ResponsibleDriverFullName = driverName,
            WorkshopDiagnosisNotes = request.WorkshopDiagnosisNotes,
            ApprovalStatus = "PendingReview",
            CreatedBy = _tenantContext.CurrentUser
        };

        _dbContext.GpsDeviceReplacementRequests.Add(rep);
        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("GpsDeviceReplacementRequest", rep.Id, "REQUEST_REPLACEMENT", $"Folio {rep.ReplacementFolio} por {rep.FailureReason}", ct);

        return Result<GpsDeviceReplacementRequestDto>.Success(MapToDto(rep));
    }

    public async Task<Result<GpsDeviceReplacementRequestDto>> AuthorizeHardwareReplacementAsync(AuthorizeHardwareReplacementRequest request, CancellationToken ct = default)
    {
        var rep = await _dbContext.GpsDeviceReplacementRequests.FirstOrDefaultAsync(r => r.Id == request.RequestId, ct);
        if (rep == null)
            return Result<GpsDeviceReplacementRequestDto>.Failure($"Solicitud de reposición {request.RequestId} no encontrada.");

        var policy = GetCurrentPolicy();
        var user = _tenantContext.CurrentUser;

        rep.ApprovalStatus = request.IsApproved ? "Approved" : "Rejected";
        rep.AuthorizedBy = user;
        rep.AuthorizedAtUtc = DateTime.UtcNow;
        rep.WorkshopDiagnosisNotes = $"{rep.WorkshopDiagnosisNotes} | Dictamen: {request.RejectionOrApprovalNotes}".Trim(' ', '|');

        if (request.IsApproved && policy.RequiresHmacAuthorizationForReplacement(rep.EstimatedReplacementCost, rep.FailureReason))
        {
            rep.SecurityHmacToken = policy.GenerateSecurityHmacToken(rep.Id, rep.UnitId, rep.EstimatedReplacementCost, user);
        }

        rep.UpdatedBy = user;
        rep.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("GpsDeviceReplacementRequest", rep.Id, "AUTH_REPLACEMENT", $"Estatus: {rep.ApprovalStatus}, HMAC: {rep.SecurityHmacToken ?? "N/A"}", ct);

        return Result<GpsDeviceReplacementRequestDto>.Success(MapToDto(rep));
    }

    public async Task<Result<GpsDeviceReplacementRequestDto>> ConfirmHardwareInstallationAsync(ConfirmHardwareInstallationRequest request, CancellationToken ct = default)
    {
        var validation = await _confirmInstallationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GpsDeviceReplacementRequestDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var rep = await _dbContext.GpsDeviceReplacementRequests.FirstOrDefaultAsync(r => r.Id == request.RequestId, ct);
        if (rep == null)
            return Result<GpsDeviceReplacementRequestDto>.Failure($"Solicitud de reposición {request.RequestId} no encontrada.");

        if (rep.ApprovalStatus != "Approved")
            return Result<GpsDeviceReplacementRequestDto>.Failure("No se puede registrar instalación de un equipo no aprobado.");

        rep.ApprovalStatus = "HardwareInstalled";
        rep.NewSerialNumber = request.NewSerialNumber;
        rep.NewImei = request.NewImei;
        rep.WorkshopDiagnosisNotes = $"{rep.WorkshopDiagnosisNotes} | Instalado: {request.InstallationNotes}".Trim(' ', '|');
        rep.UpdatedBy = _tenantContext.CurrentUser;
        rep.UpdatedAtUtc = DateTime.UtcNow;

        var oldHardware = await _dbContext.GpsExternalDeviceHardwares.FirstOrDefaultAsync(h => h.Id == rep.OriginalHardwareId, ct);
        if (oldHardware != null)
        {
            oldHardware.HardwareStatus = "Damaged";
            oldHardware.Notes = $"{oldHardware.Notes} | Sustituido por reposición {rep.ReplacementFolio}";

            var newHardware = new GpsExternalDeviceHardware
            {
                CompanyId = rep.CompanyId,
                UnitId = rep.UnitId,
                UnitEconomicNumber = rep.UnitEconomicNumber,
                ProviderName = oldHardware.ProviderName,
                DeviceType = oldHardware.DeviceType,
                SerialNumber = request.NewSerialNumber,
                Imei = request.NewImei,
                SimCardIccid = oldHardware.SimCardIccid,
                Carrier = oldHardware.Carrier,
                MonthlyServiceCost = oldHardware.MonthlyServiceCost,
                HardwareStatus = "Active",
                Notes = $"Instalado por reposición {rep.ReplacementFolio}",
                CreatedBy = _tenantContext.CurrentUser
            };
            _dbContext.GpsExternalDeviceHardwares.Add(newHardware);
        }

        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("GpsDeviceReplacementRequest", rep.Id, "INSTALL_CONFIRMED", $"Nuevo serie {rep.NewSerialNumber} instalado en {rep.UnitEconomicNumber}", ct);

        return Result<GpsDeviceReplacementRequestDto>.Success(MapToDto(rep));
    }

    public async Task<IReadOnlyList<GpsDeviceReplacementRequestDto>> GetReplacementRequestsAsync(string? status, CancellationToken ct = default)
    {
        var query = _dbContext.GpsDeviceReplacementRequests.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.ApprovalStatus == status);

        var list = await query.OrderByDescending(r => r.IncidentDateUtc).ToListAsync(ct);
        return list.Select(MapToDto).ToList();
    }

    public async Task<Result<EcmDownloadAttachmentDto>> UploadAttachmentAsync(UploadEcmAttachmentRequest request, CancellationToken ct = default)
    {
        var validation = await _uploadAttachmentValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<EcmDownloadAttachmentDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = _tenantContext.CurrentCompanyId;
        var download = await _dbContext.EcmDownloadAuditRecords.FirstOrDefaultAsync(d => d.Id == request.DownloadRecordId && d.CompanyId == companyId, ct);
        if (download == null)
            return Result<EcmDownloadAttachmentDto>.Failure($"Descarga ECM {request.DownloadRecordId} no encontrada.");

        var att = new EcmDownloadAttachment
        {
            CompanyId = companyId,
            DownloadRecordId = download.Id,
            DocumentType = request.DocumentType,
            FileName = request.FileName,
            FileExtension = request.FileExtension,
            SizeBytes = request.SizeBytes,
            StoragePath = request.StoragePath,
            UploadedBy = _tenantContext.CurrentUser,
            UploadedAtUtc = DateTime.UtcNow,
            IsActive = true,
            CreatedBy = _tenantContext.CurrentUser
        };

        _dbContext.EcmDownloadAttachments.Add(att);
        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("EcmDownloadAttachment", att.Id, "UPLOAD_ATTACHMENT", $"{att.FileName} adjunto a descarga {download.DownloadFolio}", ct);

        return Result<EcmDownloadAttachmentDto>.Success(new EcmDownloadAttachmentDto(
            att.Id,
            att.CompanyId,
            att.DownloadRecordId,
            att.DocumentType,
            att.FileName,
            att.FileExtension,
            att.SizeBytes,
            att.StoragePath,
            att.UploadedBy,
            att.UploadedAtUtc
        ));
    }

    public async Task<IReadOnlyList<EcmDownloadAttachmentDto>> GetAttachmentsByDownloadIdAsync(int downloadId, CancellationToken ct = default)
    {
        var list = await _dbContext.EcmDownloadAttachments
            .AsNoTracking()
            .Where(a => a.DownloadRecordId == downloadId && a.IsActive)
            .OrderByDescending(a => a.UploadedAtUtc)
            .ToListAsync(ct);

        return list.Select(a => new EcmDownloadAttachmentDto(
            a.Id,
            a.CompanyId,
            a.DownloadRecordId,
            a.DocumentType,
            a.FileName,
            a.FileExtension,
            a.SizeBytes,
            a.StoragePath,
            a.UploadedBy,
            a.UploadedAtUtc
        )).ToList();
    }
}
