using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SpecializedDispatch.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedDispatchService
{
    public async Task<Result<List<ReturnTripOrderDto>>> GetReturnTripsAsync(int companyId, string? status = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ReturnTripOrders
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normStatus = status.Trim().ToUpperInvariant();
                query = query.Where(r => r.ReturnStatus.ToUpper() == normStatus);
            }

            var list = await query
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new ReturnTripOrderDto(
                    r.Id,
                    r.Folio,
                    r.OriginalServiceOrderId,
                    r.OriginalTripReference,
                    r.CustomerId,
                    r.CustomerName,
                    r.ReturnType,
                    r.OriginLocation,
                    r.DestinationLocation,
                    r.InvertedSegmentsCount,
                    r.TotalDistanceKm,
                    r.AgreementId,
                    r.AgreementNumber,
                    r.ReturnStatus,
                    r.AuthorizedBy,
                    r.AuthorizationCode,
                    r.AuthorizedAtUtc,
                    r.Notes,
                    r.CompanyId,
                    r.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<ReturnTripOrderDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar retornos para empresa {CompanyId}", companyId);
            return Result<List<ReturnTripOrderDto>>.Failure($"Error al consultar retornos: {ex.Message}");
        }
    }

    public async Task<Result<ReturnTripOrderDto>> GetReturnTripByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var r = await _dbContext.ReturnTripOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (r == null)
            {
                return Result<ReturnTripOrderDto>.Failure("La orden de retorno operativo no fue encontrada.");
            }

            return Result<ReturnTripOrderDto>.Success(new ReturnTripOrderDto(
                r.Id,
                r.Folio,
                r.OriginalServiceOrderId,
                r.OriginalTripReference,
                r.CustomerId,
                r.CustomerName,
                r.ReturnType,
                r.OriginLocation,
                r.DestinationLocation,
                r.InvertedSegmentsCount,
                r.TotalDistanceKm,
                r.AgreementId,
                r.AgreementNumber,
                r.ReturnStatus,
                r.AuthorizedBy,
                r.AuthorizationCode,
                r.AuthorizedAtUtc,
                r.Notes,
                r.CompanyId,
                r.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener retorno {Id} para empresa {CompanyId}", id, companyId);
            return Result<ReturnTripOrderDto>.Failure($"Error al obtener retorno: {ex.Message}");
        }
    }

    public async Task<Result<ReturnTripOrderDto>> CreateReturnTripAsync(int companyId, string user, CreateReturnTripRequest req, CancellationToken ct = default)
    {
        try
        {
            var count = await _dbContext.ReturnTripOrders
                .CountAsync(r => r.CompanyId == companyId, ct);
            var folio = $"RET-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

            var policy = _policyProvider.GetPolicy<ISpecializedDispatchPolicy>(companyId);
            var requiresAuth = policy.RequiresSupervisorAuthForReverseLogistics(companyId);

            var entity = new ReturnTripOrder
            {
                Folio = folio,
                OriginalServiceOrderId = req.OriginalServiceOrderId,
                OriginalTripReference = req.OriginalTripReference.Trim(),
                CustomerId = req.CustomerId,
                CustomerName = req.CustomerName.Trim(),
                ReturnType = string.IsNullOrWhiteSpace(req.ReturnType) ? "MERCANCIA" : req.ReturnType.Trim().ToUpperInvariant(),
                OriginLocation = req.OriginLocation.Trim(),
                DestinationLocation = req.DestinationLocation.Trim(),
                InvertedSegmentsCount = Math.Max(1, req.InvertedSegmentsCount),
                TotalDistanceKm = req.TotalDistanceKm,
                AgreementId = req.AgreementId,
                AgreementNumber = req.AgreementNumber?.Trim() ?? string.Empty,
                ReturnStatus = requiresAuth ? "BORRADOR" : "AUTORIZADO",
                AuthorizedBy = requiresAuth ? string.Empty : user,
                AuthorizationCode = requiresAuth ? string.Empty : "SYS-AUTO-PASS",
                AuthorizedAtUtc = requiresAuth ? null : DateTime.UtcNow,
                Notes = req.Notes?.Trim() ?? string.Empty,
                CompanyId = companyId,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.ReturnTripOrders.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return await GetReturnTripByIdAsync(entity.Id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear orden de retorno en empresa {CompanyId}", companyId);
            return Result<ReturnTripOrderDto>.Failure($"Error al crear retorno: {ex.Message}");
        }
    }

    public async Task<Result<ReturnTripOrderDto>> AuthorizeReturnTripAsync(int id, int companyId, string user, AuthorizeReturnTripRequest req, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ReturnTripOrders
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

            if (entity == null)
            {
                return Result<ReturnTripOrderDto>.Failure("La orden de retorno no existe.");
            }

            if (string.IsNullOrWhiteSpace(req.AuthorizationCode))
            {
                return Result<ReturnTripOrderDto>.Failure("Se requiere un código de autorización válido.");
            }

            entity.ReturnStatus = "AUTORIZADO";
            entity.AuthorizedBy = user;
            entity.AuthorizationCode = req.AuthorizationCode.Trim();
            entity.AuthorizedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(req.Notes))
            {
                entity.Notes = string.IsNullOrWhiteSpace(entity.Notes) ? req.Notes.Trim() : $"{entity.Notes} | {req.Notes.Trim()}";
            }
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);
            return await GetReturnTripByIdAsync(id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar retorno {Id} para empresa {CompanyId}", id, companyId);
            return Result<ReturnTripOrderDto>.Failure($"Error al autorizar retorno: {ex.Message}");
        }
    }
}
