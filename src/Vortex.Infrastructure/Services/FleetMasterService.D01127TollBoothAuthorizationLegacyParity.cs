using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<TollBoothAuthorizationDto>>> ListTollBoothAuthorizationsLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var query = _context.TollBoothReplenishmentAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(r => r.AuthorizationStatus == upperStatus);
            }

            if (startDate.HasValue)
            {
                var startUtc = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(r => r.RequestedAtUtc >= startUtc);
            }

            if (endDate.HasValue)
            {
                var endUtc = DateTime.SpecifyKind(endDate.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
                query = query.Where(r => r.RequestedAtUtc <= endUtc);
            }

            var list = await query
                .OrderByDescending(r => r.RequestedAtUtc)
                .Select(r => new TollBoothAuthorizationDto(
                    r.Id,
                    r.CompanyId,
                    r.LogbookId,
                    r.UnitId,
                    r.OperatorEmployeeId,
                    r.RouteName,
                    r.BoothName,
                    r.Amount,
                    r.TagNumber,
                    r.AuthorizationStatus,
                    r.AuthorizedBy,
                    r.AuthorizedAtUtc,
                    r.RequestedBy,
                    r.RequestedAtUtc,
                    r.Notes))
                .ToListAsync(ct);

            return Result<IReadOnlyList<TollBoothAuthorizationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar autorizaciones de casetas legacy para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<TollBoothAuthorizationDto>>.Failure($"Error al consultar autorizaciones de casetas: {ex.Message}");
        }
    }

    public async Task<Result<TollBoothAuthorizationDto>> GetTollBoothAuthorizationByIdLegacyAsync(
        int companyId,
        long id,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var record = await _context.TollBoothReplenishmentAuthorizationRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<TollBoothAuthorizationDto>.Failure($"No se encontró la solicitud de reposición de caseta {id}.");
            }

            var dto = new TollBoothAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.LogbookId,
                record.UnitId,
                record.OperatorEmployeeId,
                record.RouteName,
                record.BoothName,
                record.Amount,
                record.TagNumber,
                record.AuthorizationStatus,
                record.AuthorizedBy,
                record.AuthorizedAtUtc,
                record.RequestedBy,
                record.RequestedAtUtc,
                record.Notes);

            return Result<TollBoothAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener autorización de caseta {Id}", id);
            return Result<TollBoothAuthorizationDto>.Failure($"Error al obtener autorización de caseta: {ex.Message}");
        }
    }

    public async Task<Result<TollBoothAuthorizationDto>> CreateTollBoothReplenishmentLegacyAsync(
        int companyId,
        CreateTollBoothReplenishmentRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var record = new TollBoothReplenishmentAuthorizationRecord
            {
                CompanyId = effectiveCompanyId,
                LogbookId = request.LogbookId,
                UnitId = request.UnitId,
                OperatorEmployeeId = request.OperatorEmployeeId,
                RouteName = request.RouteName.Trim(),
                BoothName = request.BoothName.Trim(),
                Amount = request.Amount,
                TagNumber = request.TagNumber.Trim(),
                AuthorizationStatus = "PENDIENTE",
                RequestedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                RequestedAtUtc = DateTime.UtcNow,
                Notes = request.Notes?.Trim(),
                CreatedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.TollBoothReplenishmentAuthorizationRecords.Add(record);
            await _context.SaveChangesAsync(ct);

            var dto = new TollBoothAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.LogbookId,
                record.UnitId,
                record.OperatorEmployeeId,
                record.RouteName,
                record.BoothName,
                record.Amount,
                record.TagNumber,
                record.AuthorizationStatus,
                record.AuthorizedBy,
                record.AuthorizedAtUtc,
                record.RequestedBy,
                record.RequestedAtUtc,
                record.Notes);

            return Result<TollBoothAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar reposición de caseta para bitácora {LogbookId}", request.LogbookId);
            return Result<TollBoothAuthorizationDto>.Failure($"Error al registrar reposición de caseta: {ex.Message}");
        }
    }

    public async Task<Result<TollBoothAuthorizationDto>> ProcessTollBoothAuthorizationLegacyAsync(
        int companyId,
        long id,
        ProcessTollBoothAuthorizationRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var record = await _context.TollBoothReplenishmentAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<TollBoothAuthorizationDto>.Failure($"No se encontró el registro de caseta {id}.");
            }

            // Reglas de negocio legacy brwAutorizaCasetas.aspx
            switch (record.AuthorizationStatus)
            {
                case "AUTORIZADA":
                    return Result<TollBoothAuthorizationDto>.Failure("EL REPOSICION YA FUE AUTORIZADO.");
                case "ELIMINADO":
                    return Result<TollBoothAuthorizationDto>.Failure("EL REPOSICION YA FUE ELIMINADO.");
                case "CANCELADA":
                    return Result<TollBoothAuthorizationDto>.Failure("EL REPOSICION YA FUE RECHAZADO.");
            }

            if (request.AuthorizeFlag == 1)
            {
                record.AuthorizationStatus = "AUTORIZADA";
                record.AuthorizedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                record.AuthorizedAtUtc = DateTime.UtcNow;
            }
            else
            {
                record.AuthorizationStatus = "CANCELADA";
                record.AuthorizedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                record.AuthorizedAtUtc = DateTime.UtcNow;
            }

            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                record.Notes = request.Notes.Trim();
            }

            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();

            await _context.SaveChangesAsync(ct);

            var dto = new TollBoothAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.LogbookId,
                record.UnitId,
                record.OperatorEmployeeId,
                record.RouteName,
                record.BoothName,
                record.Amount,
                record.TagNumber,
                record.AuthorizationStatus,
                record.AuthorizedBy,
                record.AuthorizedAtUtc,
                record.RequestedBy,
                record.RequestedAtUtc,
                record.Notes);

            return Result<TollBoothAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar autorización de caseta {Id}", id);
            return Result<TollBoothAuthorizationDto>.Failure($"El registro no fue actualizado: {ex.Message}");
        }
    }

    public async Task<Result<TollBoothAuthorizationSummaryDto>> GetTollBoothAuthorizationSummaryLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var records = await _context.TollBoothReplenishmentAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted)
                .ToListAsync(ct);

            var total = records.Count;
            var pending = records.Count(r => r.AuthorizationStatus == "PENDIENTE");
            var authorized = records.Count(r => r.AuthorizationStatus == "AUTORIZADA");
            var rejected = records.Count(r => r.AuthorizationStatus == "CANCELADA" || r.AuthorizationStatus == "ELIMINADO");
            var totalAmount = records.Where(r => r.AuthorizationStatus == "AUTORIZADA").Sum(r => r.Amount);

            var summary = new TollBoothAuthorizationSummaryDto(total, pending, authorized, rejected, totalAmount);
            return Result<TollBoothAuthorizationSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de autorizaciones de casetas para empresa {CompanyId}", companyId);
            return Result<TollBoothAuthorizationSummaryDto>.Failure($"Error al obtener resumen de casetas: {ex.Message}");
        }
    }
}
