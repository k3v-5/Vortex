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
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TripDispatchService
{
    public async Task<Result<List<TripDispatchExceptionDto>>> GetExceptionsAsync(
        int companyId,
        int? dispatchId = null,
        bool? onlyUnresolved = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TripDispatchExceptions
                .Where(e => e.CompanyId == companyId && !e.IsDeleted);

            if (dispatchId.HasValue && dispatchId.Value > 0)
                query = query.Where(e => e.DispatchAuthorizationId == dispatchId.Value);

            if (onlyUnresolved.HasValue && onlyUnresolved.Value)
                query = query.Where(e => !e.IsResolved);

            var list = await query
                .OrderByDescending(e => e.ReportedAtUtc)
                .Select(e => MapExceptionToDto(e))
                .ToListAsync(ct);

            return Result<List<TripDispatchExceptionDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar excepciones de despacho");
            return Result<List<TripDispatchExceptionDto>>.Failure($"Error en excepciones: {ex.Message}");
        }
    }

    public async Task<Result<TripDispatchExceptionDto>> ReportExceptionAsync(ReportDispatchExceptionDto dto, CancellationToken ct = default)
    {
        try
        {
            var dispatch = await _dbContext.TripDispatchAuthorizations
                .FirstOrDefaultAsync(d => d.Id == dto.DispatchAuthorizationId && !d.IsDeleted, ct);

            if (dispatch == null)
                return Result<TripDispatchExceptionDto>.Failure("Despacho asociado no encontrado.");

            var entity = new TripDispatchException
            {
                CompanyId = dto.CompanyId,
                DispatchAuthorizationId = dto.DispatchAuthorizationId,
                DispatchFolio = dispatch.DispatchFolio,
                ExceptionReasonCode = dto.ExceptionReasonCode,
                Description = dto.Description,
                DelayMinutes = dto.DelayMinutes,
                ReportedByUser = dto.ReportedByUser,
                ReportedAtUtc = DateTime.UtcNow,
                IsResolved = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.ReportedByUser
            };

            _dbContext.TripDispatchExceptions.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TripDispatchExceptionDto>.Success(MapExceptionToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al reportar excepción de despacho");
            return Result<TripDispatchExceptionDto>.Failure($"Error al reportar excepción: {ex.Message}");
        }
    }

    public async Task<Result<TripDispatchExceptionDto>> ResolveExceptionAsync(ResolveDispatchExceptionDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.TripDispatchExceptions
                .FirstOrDefaultAsync(e => e.Id == dto.ExceptionId && !e.IsDeleted, ct);

            if (entity == null)
                return Result<TripDispatchExceptionDto>.Failure("Excepción de despacho no encontrada.");

            entity.IsResolved = true;
            entity.ResolutionNotes = dto.ResolutionNotes;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = dto.ResolvedByUser;

            await _dbContext.SaveChangesAsync(ct);
            return Result<TripDispatchExceptionDto>.Success(MapExceptionToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resolver excepción {ExceptionId}", dto.ExceptionId);
            return Result<TripDispatchExceptionDto>.Failure($"Error al resolver excepción: {ex.Message}");
        }
    }

    public async Task<Result<List<YardExpressDepartureDto>>> GetYardExpressDeparturesAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.YardExpressDepartures
                .Where(y => y.CompanyId == companyId && !y.IsDeleted)
                .OrderByDescending(y => y.DepartureTimestampUtc)
                .Select(y => MapYardDepartureToDto(y))
                .ToListAsync(ct);

            return Result<List<YardExpressDepartureDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar salidas express para empresa {CompanyId}", companyId);
            return Result<List<YardExpressDepartureDto>>.Failure($"Error al listar salidas: {ex.Message}");
        }
    }

    public async Task<Result<YardExpressDepartureDto>> CreateYardExpressDepartureAsync(RegisterYardExpressDepartureDto dto, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITripDispatchPolicy>(dto.CompanyId);

            var count = await _dbContext.YardExpressDepartures
                .CountAsync(y => y.CompanyId == dto.CompanyId, ct);
            var folio = $"SAL-EXP-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

            var entity = new YardExpressDeparture
            {
                CompanyId = dto.CompanyId,
                DepartureFolio = folio,
                DispatchAuthorizationId = dto.DispatchAuthorizationId,
                DispatchFolio = dto.DispatchFolio,
                DepartureType = dto.DepartureType,
                TractorUnitCode = dto.TractorUnitCode,
                TrailerCode = dto.TrailerCode,
                DriverEmployeeId = dto.DriverEmployeeId,
                DriverFullName = dto.DriverFullName,
                DepartureOdometerKm = dto.DepartureOdometerKm,
                SecuritySealNumber = dto.SecuritySealNumber,
                GateOfficerUser = dto.GateOfficerUser,
                DepartureTimestampUtc = DateTime.UtcNow,
                YardGateLocationCode = dto.YardGateLocationCode,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.GateOfficerUser
            };

            if (!policy.IsYardDepartureAllowed(entity, out var policyError))
            {
                return Result<YardExpressDepartureDto>.Failure(policyError);
            }

            entity.DepartureHashSha256 = ComputeSha256($"{entity.CompanyId}|{entity.DepartureFolio}|{entity.DepartureOdometerKm}|{entity.SecuritySealNumber}|{DateTime.UtcNow:O}");

            _dbContext.YardExpressDepartures.Add(entity);

            if (dto.DispatchAuthorizationId > 0)
            {
                var dispatch = await _dbContext.TripDispatchAuthorizations
                    .FirstOrDefaultAsync(d => d.Id == dto.DispatchAuthorizationId && !d.IsDeleted, ct);
                if (dispatch != null)
                {
                    dispatch.Status = TripDispatchStatus.DespachadoEnRuta;
                    dispatch.ActualDepartureTimeUtc = DateTime.UtcNow;
                    dispatch.UpdatedAtUtc = DateTime.UtcNow;
                    dispatch.UpdatedBy = dto.GateOfficerUser;
                }
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<YardExpressDepartureDto>.Success(MapYardDepartureToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar salida express de patio");
            return Result<YardExpressDepartureDto>.Failure($"Error al registrar salida express: {ex.Message}");
        }
    }

    private static TripDispatchExceptionDto MapExceptionToDto(TripDispatchException e) =>
        new(
            Id: e.Id,
            CompanyId: e.CompanyId,
            DispatchAuthorizationId: e.DispatchAuthorizationId,
            DispatchFolio: e.DispatchFolio,
            ExceptionReasonCode: e.ExceptionReasonCode,
            Description: e.Description,
            DelayMinutes: e.DelayMinutes,
            ReportedByUser: e.ReportedByUser,
            ReportedAtUtc: e.ReportedAtUtc,
            IsResolved: e.IsResolved,
            ResolutionNotes: e.ResolutionNotes,
            CreatedAtUtc: e.CreatedAtUtc
        );

    private static YardExpressDepartureDto MapYardDepartureToDto(YardExpressDeparture y) =>
        new(
            Id: y.Id,
            CompanyId: y.CompanyId,
            DepartureFolio: y.DepartureFolio,
            DispatchAuthorizationId: y.DispatchAuthorizationId,
            DispatchFolio: y.DispatchFolio,
            DepartureType: y.DepartureType,
            TractorUnitCode: y.TractorUnitCode,
            TrailerCode: y.TrailerCode,
            DriverEmployeeId: y.DriverEmployeeId,
            DriverFullName: y.DriverFullName,
            DepartureOdometerKm: y.DepartureOdometerKm,
            SecuritySealNumber: y.SecuritySealNumber,
            GateOfficerUser: y.GateOfficerUser,
            DepartureTimestampUtc: y.DepartureTimestampUtc,
            YardGateLocationCode: y.YardGateLocationCode,
            DepartureHashSha256: y.DepartureHashSha256,
            CreatedAtUtc: y.CreatedAtUtc
        );
}
