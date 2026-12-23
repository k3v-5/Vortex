using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TelecomMobileDeviceService
{
    public async Task<Result<IReadOnlyList<VortexMobileAccessDetailLegacyDto>>> ListVortexMobileAccessesLegacyAsync(
        int companyId,
        bool? onlyActive = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VortexMobileAccessDetailLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _context.TelecomMobileAppAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (onlyActive.HasValue)
            query = query.Where(a => a.IsAccessGranted == onlyActive.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(a => a.WorkerNumber.ToUpper().Contains(term)
                                     || a.AppUsername.ToUpper().Contains(term)
                                     || a.RegisteredImei.ToUpper().Contains(term));
        }

        var rows = await query.OrderBy(a => a.WorkerNumber).ThenBy(a => a.Id).ToListAsync(cancellationToken);
        var workerIds = rows.Select(r => r.WorkerId).Distinct().ToList();

        var workerNames = workerIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.EmployeeMasters
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(e => e.CompanyId == companyId && !e.IsDeleted && workerIds.Contains(e.Id))
                .ToDictionaryAsync(e => e.Id, e => e.FullName, cancellationToken);

        var linkedDevices = workerIds.Count == 0
            ? new List<TelecomMobileLinkedDevice>()
            : await _context.TelecomMobileLinkedDevices
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && !d.IsDeleted && d.IsLinked && workerIds.Contains(d.WorkerId))
                .ToListAsync(cancellationToken);

        var dtos = rows.Select(r => MapMobileAccessDetail(
            r,
            workerNames.GetValueOrDefault(r.WorkerId, $"Operador #{r.WorkerId}"),
            linkedDevices.Where(d => d.TelecomMobileAppAccessId == r.Id || d.WorkerId == r.WorkerId).ToList())).ToList();

        return Result<IReadOnlyList<VortexMobileAccessDetailLegacyDto>>.Success(dtos);
    }

    public async Task<Result<VortexMobileAccessDetailLegacyDto>> GetVortexMobileAccessByWorkerLegacyAsync(
        int companyId,
        int workerId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || workerId <= 0)
            return Result<VortexMobileAccessDetailLegacyDto>.Failure("Identificador de empresa o operador inválido.", "VALIDATION");

        var access = await _context.TelecomMobileAppAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.WorkerId == workerId && !a.IsDeleted, cancellationToken);
        if (access == null)
            return Result<VortexMobileAccessDetailLegacyDto>.Failure("Acceso móvil no encontrado para el operador.", "NOT_FOUND");

        var workerName = await ResolveWorkerFullNameAsync(companyId, workerId, cancellationToken);
        var linked = await _context.TelecomMobileLinkedDevices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.WorkerId == workerId && !d.IsDeleted && d.IsLinked)
            .OrderBy(d => d.ApplicationName)
            .ToListAsync(cancellationToken);

        return Result<VortexMobileAccessDetailLegacyDto>.Success(MapMobileAccessDetail(access, workerName, linked));
    }

    public async Task<Result<VortexMobileAccessDetailLegacyDto>> SaveVortexMobileAccessLegacyAsync(
        SaveVortexMobileAccessLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var val = await new SaveVortexMobileAccessLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!val.IsValid)
            return Result<VortexMobileAccessDetailLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var existing = await _context.TelecomMobileAppAccesses
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && a.WorkerId == request.WorkerId && !a.IsDeleted, cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var nextUser = (request.AppUsername ?? string.Empty).Trim();
        var incomingPass = request.AppPassword ?? string.Empty;
        var existingToken = existing?.UniqueDeviceToken ?? string.Empty;
        var hasValidGuid = Guid.TryParse(existingToken, out _);

        if (request.IsAccessGranted && !hasValidGuid && !request.AllowAutoGenerateMissingToken)
        {
            return Result<VortexMobileAccessDetailLegacyDto>.Failure(
                "Tiene que generar un TOKEN para guardar el acceso.", "VALIDATION");
        }

        if (existing == null)
        {
            existing = new TelecomMobileAppAccess
            {
                CompanyId = request.CompanyId,
                WorkerId = request.WorkerId,
                WorkerNumber = (request.WorkerNumber ?? $"OP-{request.WorkerId}").Trim(),
                AppUsername = nextUser,
                AppPasswordHash = ComputeSha256(incomingPass),
                UniqueDeviceToken = request.IsAccessGranted ? Guid.NewGuid().ToString("D") : string.Empty,
                IsAccessGranted = request.IsAccessGranted,
                WhatsAppNotificationGroup = (request.WhatsAppNotificationGroup ?? string.Empty).Trim(),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.TelecomMobileAppAccesses.Add(existing);
        }
        else
        {
            var userChanged = !string.Equals(existing.AppUsername, nextUser, StringComparison.Ordinal);
            var passwordChanged = !string.IsNullOrWhiteSpace(incomingPass)
                                  && !string.Equals(ComputeSha256(incomingPass), existing.AppPasswordHash, StringComparison.Ordinal);
            var shouldRegenerateToken = userChanged || passwordChanged || (request.IsAccessGranted && !hasValidGuid);

            if (!string.IsNullOrWhiteSpace(request.WorkerNumber))
                existing.WorkerNumber = request.WorkerNumber.Trim();
            existing.IsAccessGranted = request.IsAccessGranted;
            existing.AppUsername = nextUser;
            if (!string.IsNullOrWhiteSpace(incomingPass))
                existing.AppPasswordHash = ComputeSha256(incomingPass);
            if (request.WhatsAppNotificationGroup != null)
                existing.WhatsAppNotificationGroup = request.WhatsAppNotificationGroup.Trim();

            if (!request.IsAccessGranted)
                existing.UniqueDeviceToken = hasValidGuid ? existing.UniqueDeviceToken : string.Empty;
            else if (shouldRegenerateToken)
                existing.UniqueDeviceToken = Guid.NewGuid().ToString("D");

            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(cancellationToken);

        var workerName = await ResolveWorkerFullNameAsync(request.CompanyId, request.WorkerId, cancellationToken);
        var linked = await _context.TelecomMobileLinkedDevices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == request.CompanyId && d.WorkerId == request.WorkerId && !d.IsDeleted && d.IsLinked)
            .OrderBy(d => d.ApplicationName)
            .ToListAsync(cancellationToken);

        return Result<VortexMobileAccessDetailLegacyDto>.Success(MapMobileAccessDetail(existing, workerName, linked));
    }

    public async Task<Result<RegenerateMobileTokenResultDto>> RegenerateVortexMobileTokenLegacyAsync(
        int companyId,
        int workerId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || workerId <= 0)
            return Result<RegenerateMobileTokenResultDto>.Failure("Identificador de empresa u operador inválido.", "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var access = await _context.TelecomMobileAppAccesses
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.WorkerId == workerId && !a.IsDeleted, cancellationToken);

        var newToken = Guid.NewGuid().ToString("D");
        if (access == null)
        {
            access = new TelecomMobileAppAccess
            {
                CompanyId = companyId,
                WorkerId = workerId,
                WorkerNumber = $"OP-{workerId}",
                AppUsername = $"op{workerId}",
                AppPasswordHash = string.Empty,
                UniqueDeviceToken = newToken,
                IsAccessGranted = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.TelecomMobileAppAccesses.Add(access);
        }
        else
        {
            access.UniqueDeviceToken = newToken;
            access.UpdatedAtUtc = now;
            access.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<RegenerateMobileTokenResultDto>.Success(
            new RegenerateMobileTokenResultDto(access.Id, workerId, access.UniqueDeviceToken, access.IsAccessGranted));
    }

    public async Task<Result<UnlinkMobileDeviceResultDto>> UnlinkVortexMobileDeviceLegacyAsync(
        int companyId,
        int workerId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || workerId <= 0)
            return Result<UnlinkMobileDeviceResultDto>.Failure("Identificador de empresa u operador inválido.", "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var access = await _context.TelecomMobileAppAccesses
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.WorkerId == workerId && !a.IsDeleted, cancellationToken);

        if (access == null)
            return Result<UnlinkMobileDeviceResultDto>.Failure("Acceso móvil no encontrado para el operador.", "NOT_FOUND");

        access.RegisteredImei = string.Empty;
        access.UpdatedAtUtc = now;
        access.UpdatedBy = actor;

        var devices = await _context.TelecomMobileLinkedDevices
            .IgnoreQueryFilters()
            .Where(d => d.CompanyId == companyId && d.WorkerId == workerId && !d.IsDeleted && d.IsLinked)
            .ToListAsync(cancellationToken);

        foreach (var device in devices)
        {
            device.IsLinked = false;
            device.UnlinkedAtUtc = now;
            device.UnlinkedBy = actor;
            device.UpdatedAtUtc = now;
            device.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<UnlinkMobileDeviceResultDto>.Success(
            new UnlinkMobileDeviceResultDto(workerId, devices.Count, "OK"));
    }

    private async Task<string> ResolveWorkerFullNameAsync(int companyId, int workerId, CancellationToken ct)
    {
        var name = await _context.EmployeeMasters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.Id == workerId && !e.IsDeleted)
            .Select(e => e.FullName)
            .FirstOrDefaultAsync(ct);

        return string.IsNullOrWhiteSpace(name) ? $"Operador #{workerId}" : name;
    }

    private static VortexMobileAccessDetailLegacyDto MapMobileAccessDetail(
        TelecomMobileAppAccess a,
        string workerFullName,
        IReadOnlyList<TelecomMobileLinkedDevice> linkedDevices) =>
        new(
            a.Id,
            a.CompanyId,
            a.WorkerId,
            a.WorkerNumber,
            workerFullName,
            a.IsAccessGranted,
            a.AppUsername,
            a.UniqueDeviceToken,
            Guid.TryParse(a.UniqueDeviceToken, out _),
            !string.IsNullOrWhiteSpace(a.RegisteredImei)
                ? a.RegisteredImei
                : (linkedDevices.FirstOrDefault()?.DeviceIdentifier ?? string.Empty),
            a.LastLoginUtc,
            a.WhatsAppNotificationGroup,
            linkedDevices.Select(d => new MobileLinkedAppDeviceDto(
                d.Id,
                d.TelecomMobileAppAccessId,
                d.WorkerId,
                d.WorkerFullName,
                d.ApplicationName,
                d.DeviceIdentifier,
                d.DeviceModel,
                d.IsLinked,
                d.LinkedAtUtc)).ToList());
}
