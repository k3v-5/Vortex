using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<GenericTokenAuthorizationDto>> CreateGenericTokenAuthorizationLegacyAsync(
        int companyId,
        CreateGenericTokenAuthorizationRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var tokenString = Convert.ToHexString(tokenBytes).ToLowerInvariant();

            var record = new GenericTokenAuthorizationRecord
            {
                CompanyId = effectiveCompanyId,
                AuthorizationToken = tokenString,
                TargetModule = request.TargetModule.Trim(),
                TargetEntityId = request.TargetEntityId.Trim(),
                RequestedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(request.ExpirationMinutes > 0 ? request.ExpirationMinutes : 1440),
                IsUsed = false,
                ResponseStatusCode = 0,
                ResultMessage = "Pendiente de validación",
                CreatedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.GenericTokenAuthorizationRecords.Add(record);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new GenericTokenAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.AuthorizationToken,
                record.TargetModule,
                record.TargetEntityId,
                record.RequestedBy,
                record.ExpiresAtUtc,
                record.IsUsed,
                record.UsedAtUtc,
                record.UsedBy,
                record.ResponseStatusCode,
                record.ResultMessage);

            return Result<GenericTokenAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar token de autorización genérica para módulo {Module}", request.TargetModule);
            return Result<GenericTokenAuthorizationDto>.Failure($"Error al crear token: {ex.Message}");
        }
    }

    public async Task<Result<GenericTokenAuthorizationResultDto>> RedeemGenericTokenAuthorizationLegacyAsync(
        int companyId,
        RedeemGenericTokenAuthorizationRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var tokenTrimmed = request.Token?.Trim() ?? string.Empty;

            var record = await _dbContext.GenericTokenAuthorizationRecords
                .FirstOrDefaultAsync(r => r.AuthorizationToken == tokenTrimmed && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<GenericTokenAuthorizationResultDto>.Success(new GenericTokenAuthorizationResultDto(
                    StatusCode: 404,
                    Message: "Token inválido o no encontrado.",
                    UserMessage: "Error al consultar la información de la autorización. Contacte a soporte.",
                    IsSuccess: false));
            }

            if (record.IsUsed)
            {
                return Result<GenericTokenAuthorizationResultDto>.Success(new GenericTokenAuthorizationResultDto(
                    StatusCode: 409,
                    Message: "El token ya ha sido utilizado previamente.",
                    UserMessage: "Esta autorización ya fue procesada anteriormente.",
                    IsSuccess: false));
            }

            if (record.ExpiresAtUtc < DateTime.UtcNow)
            {
                return Result<GenericTokenAuthorizationResultDto>.Success(new GenericTokenAuthorizationResultDto(
                    StatusCode: 410,
                    Message: "El token de autorización ha expirado.",
                    UserMessage: "El enlace de autorización ha caducado. Solicite un nuevo enlace.",
                    IsSuccess: false));
            }

            // Autorización exitosa (stp_AutorizacionGenerica)
            record.IsUsed = true;
            record.UsedAtUtc = DateTime.UtcNow;
            record.UsedBy = string.IsNullOrWhiteSpace(username) ? "TOKEN_AUTH" : username.Trim();
            record.ResponseStatusCode = 200;
            record.ResultMessage = "Autorización procesada exitosamente.";
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = record.UsedBy;

            await _dbContext.SaveChangesAsync(ct);

            return Result<GenericTokenAuthorizationResultDto>.Success(new GenericTokenAuthorizationResultDto(
                StatusCode: 200,
                Message: "Autorización procesada exitosamente.",
                UserMessage: "Su autorización ha sido registrada correctamente.",
                IsSuccess: true));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al canjear token de autorización genérica");
            return Result<GenericTokenAuthorizationResultDto>.Success(new GenericTokenAuthorizationResultDto(
                StatusCode: 500,
                Message: ex.Message,
                UserMessage: "Error al consultar la información de la autorización. Contacte a soporte.",
                IsSuccess: false));
        }
    }

    public async Task<Result<IReadOnlyList<GenericTokenAuthorizationDto>>> ListGenericTokenAuthorizationsLegacyAsync(
        int companyId,
        string? targetModule = null,
        bool? isUsed = null,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var query = _dbContext.GenericTokenAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(targetModule))
            {
                var mod = targetModule.Trim();
                query = query.Where(r => r.TargetModule == mod);
            }

            if (isUsed.HasValue)
            {
                query = query.Where(r => r.IsUsed == isUsed.Value);
            }

            var list = await query
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new GenericTokenAuthorizationDto(
                    r.Id,
                    r.CompanyId,
                    r.AuthorizationToken,
                    r.TargetModule,
                    r.TargetEntityId,
                    r.RequestedBy,
                    r.ExpiresAtUtc,
                    r.IsUsed,
                    r.UsedAtUtc,
                    r.UsedBy,
                    r.ResponseStatusCode,
                    r.ResultMessage))
                .ToListAsync(ct);

            return Result<IReadOnlyList<GenericTokenAuthorizationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar tokens de autorización genérica");
            return Result<IReadOnlyList<GenericTokenAuthorizationDto>>.Failure($"Error al listar tokens: {ex.Message}");
        }
    }
}
