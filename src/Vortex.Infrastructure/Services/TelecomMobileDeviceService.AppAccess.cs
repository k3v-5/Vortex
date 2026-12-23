using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TelecomMobileDeviceService
{
    public async Task<Result<IReadOnlyList<TelecomMobileAppAccessDto>>> GetAppAccessesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _context.TelecomMobileAppAccesses
            .Where(a => !a.IsDeleted)
            .OrderBy(a => a.WorkerNumber)
            .Select(a => new TelecomMobileAppAccessDto(
                a.Id,
                a.CompanyId,
                a.WorkerId,
                a.WorkerNumber,
                a.AppUsername,
                a.RegisteredImei,
                a.UniqueDeviceToken,
                a.IsAccessGranted,
                a.IsBiometricEnabled,
                a.LastLoginUtc,
                a.WhatsAppNotificationGroup
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomMobileAppAccessDto>>.Success(list);
    }

    public async Task<Result<TelecomMobileAppAccessDto>> ConfigureAppAccessAsync(ConfigureTelecomMobileAppAccessPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var val = await _appAccessValidator.ValidateAsync(payload, cancellationToken);
        if (!val.IsValid)
            return Result<TelecomMobileAppAccessDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var access = await _context.TelecomMobileAppAccesses.FirstOrDefaultAsync(a => a.WorkerId == payload.WorkerId && !a.IsDeleted, cancellationToken);
        if (access == null)
        {
            access = new TelecomMobileAppAccess
            {
                CompanyId = CurrentCompanyId,
                WorkerId = payload.WorkerId,
                WorkerNumber = payload.WorkerNumber,
                AppUsername = payload.AppUsername,
                AppPasswordHash = ComputeSha256(payload.AppPassword),
                RegisteredImei = payload.RegisteredImei,
                WhatsAppNotificationGroup = payload.WhatsAppNotificationGroup,
                IsAccessGranted = payload.IsAccessGranted,
                UniqueDeviceToken = Guid.NewGuid().ToString("N"),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.TelecomMobileAppAccesses.Add(access);
        }
        else
        {
            access.WorkerNumber = payload.WorkerNumber;
            access.AppUsername = payload.AppUsername;
            if (!string.IsNullOrWhiteSpace(payload.AppPassword))
                access.AppPasswordHash = ComputeSha256(payload.AppPassword);
            access.RegisteredImei = payload.RegisteredImei;
            access.WhatsAppNotificationGroup = payload.WhatsAppNotificationGroup;
            access.IsAccessGranted = payload.IsAccessGranted;
            access.UpdatedAtUtc = DateTime.UtcNow;
            access.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomMobileAppAccessDto>.Success(new TelecomMobileAppAccessDto(
            access.Id,
            access.CompanyId,
            access.WorkerId,
            access.WorkerNumber,
            access.AppUsername,
            access.RegisteredImei,
            access.UniqueDeviceToken,
            access.IsAccessGranted,
            access.IsBiometricEnabled,
            access.LastLoginUtc,
            access.WhatsAppNotificationGroup
        ));
    }

    public async Task<Result<bool>> ValidateAppLoginAsync(string username, string incomingImei, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            return Result<bool>.Failure("El nombre de usuario es requerido.");

        var access = await _context.TelecomMobileAppAccesses.FirstOrDefaultAsync(a => a.AppUsername.ToLower() == username.Trim().ToLower() && !a.IsDeleted, cancellationToken);
        if (access == null)
            return Result<bool>.Failure("Credenciales móviles no registradas.");

        var policy = _policyProvider.GetPolicy<ITelecomAndMobileDevicePolicy>(access.CompanyId);
        if (!policy.ValidateAppAccess(access, incomingImei, out var policyError))
            return Result<bool>.Failure(policyError);

        access.LastLoginUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static string ComputeSha256(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLower();
    }
}
