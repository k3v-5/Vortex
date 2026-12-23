using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TripDispatchService : ITripDispatchService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<TripDispatchService> _logger;
    private readonly ITenantContext? _tenantContext;

    public TripDispatchService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<TripDispatchService> logger,
        ITenantContext? tenantContext = null)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
        _tenantContext = tenantContext;
    }

    public async Task<Result<TripDispatchSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var dispatches = await _dbContext.TripDispatchAuthorizations
                .Where(d => d.CompanyId == companyId && !d.IsDeleted)
                .ToListAsync(ct);

            var totalCount = dispatches.Count;
            var pendingDocCount = dispatches.Count(d => d.Status == TripDispatchStatus.PendienteDocumentacion);
            var readyCount = dispatches.Count(d => d.Status == TripDispatchStatus.ListoParaDespacho);
            var dispatchedCount = dispatches.Count(d => d.Status == TripDispatchStatus.DespachadoEnRuta);
            var retainedCount = dispatches.Count(d => d.Status == TripDispatchStatus.RetenidoEnCaseta);

            var expressCount = await _dbContext.YardExpressDepartures
                .CountAsync(y => y.CompanyId == companyId && !y.IsDeleted, ct);

            var exceptionsCount = await _dbContext.TripDispatchExceptions
                .CountAsync(e => e.CompanyId == companyId && !e.IsDeleted && !e.IsResolved, ct);

            var totalKm = await _dbContext.TripRouteStretchLogs
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .SumAsync(s => s.DistanceKm, ct);

            var summary = new TripDispatchSummaryDto(
                TotalDispatchesCount: totalCount,
                PendingDocumentationCount: pendingDocCount,
                ReadyForDispatchCount: readyCount,
                DispatchedInRouteCount: dispatchedCount,
                RetainedAtGateCount: retainedCount,
                ExpressDeparturesCount: expressCount,
                ActiveExceptionsCount: exceptionsCount,
                TotalDispatchedKilometers: totalKm
            );

            return Result<TripDispatchSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de despachos para empresa {CompanyId}", companyId);
            return Result<TripDispatchSummaryDto>.Failure($"Error al obtener resumen: {ex.Message}");
        }
    }

    public async Task<Result<List<TripDispatchAuthorizationDto>>> GetDispatchesAsync(
        int companyId,
        TripDispatchStatus? status = null,
        int? driverId = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TripDispatchAuthorizations
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            if (driverId.HasValue && driverId.Value > 0)
                query = query.Where(d => d.DriverEmployeeId == driverId.Value);

            var list = await query
                .OrderByDescending(d => d.ScheduledDepartureTimeUtc)
                .ToListAsync(ct);

            var dispatchIds = list.Select(d => d.Id).ToList();

            var stretches = await _dbContext.TripRouteStretchLogs
                .Where(s => dispatchIds.Contains(s.DispatchAuthorizationId) && !s.IsDeleted)
                .ToListAsync(ct);

            var exceptions = await _dbContext.TripDispatchExceptions
                .Where(e => dispatchIds.Contains(e.DispatchAuthorizationId) && !e.IsDeleted)
                .ToListAsync(ct);

            var dtos = list.Select(d => MapDispatchToDto(
                d,
                stretches.Where(s => s.DispatchAuthorizationId == d.Id).Select(MapStretchToDto).ToList(),
                exceptions.Where(e => e.DispatchAuthorizationId == d.Id).Select(MapExceptionToDto).ToList()
            )).ToList();

            return Result<List<TripDispatchAuthorizationDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar despachos para empresa {CompanyId}", companyId);
            return Result<List<TripDispatchAuthorizationDto>>.Failure($"Error al listar despachos: {ex.Message}");
        }
    }

    public async Task<Result<TripDispatchAuthorizationDto>> GetDispatchByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.TripDispatchAuthorizations
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, ct);

            if (entity == null)
                return Result<TripDispatchAuthorizationDto>.Failure("Despacho operativo no encontrado.");

            var stretches = await _dbContext.TripRouteStretchLogs
                .Where(s => s.DispatchAuthorizationId == id && !s.IsDeleted)
                .OrderBy(s => s.StretchOrder)
                .Select(s => MapStretchToDto(s))
                .ToListAsync(ct);

            var exceptions = await _dbContext.TripDispatchExceptions
                .Where(e => e.DispatchAuthorizationId == id && !e.IsDeleted)
                .OrderByDescending(e => e.ReportedAtUtc)
                .Select(e => MapExceptionToDto(e))
                .ToListAsync(ct);

            return Result<TripDispatchAuthorizationDto>.Success(MapDispatchToDto(entity, stretches, exceptions));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener despacho {Id}", id);
            return Result<TripDispatchAuthorizationDto>.Failure($"Error al obtener despacho: {ex.Message}");
        }
    }

    public async Task<Result<TripDispatchAuthorizationDto>> CreateDispatchAsync(CreateTripDispatchAuthorizationDto dto, CancellationToken ct = default)
    {
        try
        {
            var driverValidation = await ValidateDriverFitnessAndAvailabilityAsync(dto.CompanyId, dto.DriverEmployeeId, dto.DriverFullName, ct);
            if (!driverValidation.IsSuccess)
            {
                return Result<TripDispatchAuthorizationDto>.Failure(driverValidation.Error);
            }

            var fleetValidation = await ValidateFleetReadinessAsync(dto.CompanyId, dto.TractorUnitCode, dto.Trailer1Code, dto.Trailer2Code, ct);
            if (!fleetValidation.IsSuccess)
            {
                return Result<TripDispatchAuthorizationDto>.Failure(fleetValidation.Error);
            }

            var freightValidation = await ValidateFreightOrderRequirementsAsync(dto.CompanyId, dto.FreightOrderId, ct);
            if (!freightValidation.IsSuccess)
            {
                return Result<TripDispatchAuthorizationDto>.Failure(freightValidation.Error);
            }

            var policy = _policyProvider.GetPolicy<ITripDispatchPolicy>(dto.CompanyId);

            var count = await _dbContext.TripDispatchAuthorizations
                .CountAsync(d => d.CompanyId == dto.CompanyId, ct);
            var folio = $"DSP-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

            var entity = new TripDispatchAuthorization
            {
                CompanyId = dto.CompanyId,
                FreightOrderId = dto.FreightOrderId,
                FreightOrderFolio = dto.FreightOrderFolio,
                AssignmentOrderId = dto.AssignmentOrderId,
                AssignmentOrderFolio = dto.AssignmentOrderFolio,
                DispatchFolio = folio,
                DriverEmployeeId = dto.DriverEmployeeId,
                DriverFullName = dto.DriverFullName,
                TractorUnitCode = dto.TractorUnitCode,
                Trailer1Code = dto.Trailer1Code,
                Trailer2Code = dto.Trailer2Code,
                RouteOrigin = dto.RouteOrigin,
                RouteDestination = dto.RouteDestination,
                ScheduledDepartureTimeUtc = dto.ScheduledDepartureTimeUtc,
                Status = TripDispatchStatus.PendienteDocumentacion,
                CartaPorteInvoiced = dto.CartaPorteInvoiced,
                CartaPorteFiscalUuid = dto.CartaPorteFiscalUuid,
                SecuritySealNumber1 = dto.SecuritySealNumber1,
                SecuritySealNumber2 = dto.SecuritySealNumber2,
                Notes = dto.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = _tenantContext?.CurrentUser ?? "DESPACHADOR_LOGISTICA"
            };

            if (dto.CartaPorteInvoiced || policy.CanDispatchWithoutInvoicedCartaPorte)
            {
                entity.Status = TripDispatchStatus.ListoParaDespacho;
            }

            var signatureRaw = $"{entity.CompanyId}|{entity.DispatchFolio}|{entity.TractorUnitCode}|{entity.DriverEmployeeId}|{entity.ScheduledDepartureTimeUtc:O}";
            entity.DigitalSignatureSha256 = ComputeSha256(signatureRaw);

            _dbContext.TripDispatchAuthorizations.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TripDispatchAuthorizationDto>.Success(MapDispatchToDto(entity, new List<TripRouteStretchLogDto>(), new List<TripDispatchExceptionDto>()));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear despacho operativo");
            return Result<TripDispatchAuthorizationDto>.Failure($"Error al crear despacho: {ex.Message}");
        }
    }

    public async Task<Result<TripDispatchAuthorizationDto>> AuthorizeDispatchAsync(AuthorizeTripDispatchDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.TripDispatchAuthorizations
                .FirstOrDefaultAsync(d => d.Id == dto.DispatchId && !d.IsDeleted, ct);

            if (entity == null)
                return Result<TripDispatchAuthorizationDto>.Failure("Despacho operativo no encontrado.");

            var policy = _policyProvider.GetPolicy<ITripDispatchPolicy>(entity.CompanyId);

            if (dto.Approved)
            {
                if (!string.IsNullOrWhiteSpace(dto.SecuritySealNumber1))
                    entity.SecuritySealNumber1 = dto.SecuritySealNumber1;

                if (!string.IsNullOrWhiteSpace(dto.SecuritySealNumber2))
                    entity.SecuritySealNumber2 = dto.SecuritySealNumber2;

                if (!policy.IsDispatchAllowed(entity, out var policyError))
                {
                    return Result<TripDispatchAuthorizationDto>.Failure(policyError);
                }

                entity.Status = TripDispatchStatus.ListoParaDespacho;
                entity.AuthorizedBy = dto.AuthorizerUser;
                entity.AuthorizedAtUtc = DateTime.UtcNow;
                entity.Notes = string.IsNullOrWhiteSpace(dto.Notes) ? entity.Notes : $"{entity.Notes} | Aut: {dto.Notes}";
                entity.DigitalSignatureSha256 = ComputeSha256($"{entity.CompanyId}|{entity.DispatchFolio}|AUTORIZADO|{dto.AuthorizerUser}|{DateTime.UtcNow:O}");
            }
            else
            {
                entity.Status = TripDispatchStatus.RetenidoEnCaseta;
                entity.Notes = $"Retenido por supervisión: {dto.Notes}";
            }

            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = dto.AuthorizerUser;

            await _dbContext.SaveChangesAsync(ct);
            return await GetDispatchByIdAsync(entity.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar despacho {DispatchId}", dto.DispatchId);
            return Result<TripDispatchAuthorizationDto>.Failure($"Error al autorizar despacho: {ex.Message}");
        }
    }

    public async Task<Result<TripDispatchAuthorizationDto>> ReleaseDispatchAtGateAsync(ReleaseTripDispatchDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.TripDispatchAuthorizations
                .FirstOrDefaultAsync(d => d.Id == dto.DispatchId && !d.IsDeleted, ct);

            if (entity == null)
                return Result<TripDispatchAuthorizationDto>.Failure("Despacho operativo no encontrado.");

            if (entity.Status != TripDispatchStatus.ListoParaDespacho)
                return Result<TripDispatchAuthorizationDto>.Failure($"El despacho no se encuentra en estatus 'Listo para Despacho' (Estatus actual: {entity.Status}).");

            var policy = _policyProvider.GetPolicy<ITripDispatchPolicy>(entity.CompanyId);

            var expressDep = new YardExpressDeparture
            {
                CompanyId = entity.CompanyId,
                DispatchAuthorizationId = entity.Id,
                DispatchFolio = entity.DispatchFolio,
                DepartureType = YardDepartureType.SalidaNormalDespachada,
                TractorUnitCode = entity.TractorUnitCode,
                TrailerCode = entity.Trailer1Code,
                DriverEmployeeId = entity.DriverEmployeeId,
                DriverFullName = entity.DriverFullName,
                DepartureOdometerKm = dto.DepartureOdometerKm,
                SecuritySealNumber = dto.SecuritySealVerified,
                GateOfficerUser = dto.GateOfficerUser,
                DepartureTimestampUtc = DateTime.UtcNow,
                YardGateLocationCode = "GATE-01"
            };

            if (!policy.IsYardDepartureAllowed(expressDep, out var gateError))
            {
                return Result<TripDispatchAuthorizationDto>.Failure(gateError);
            }

            var stretchesCheck = await ValidateRouteStretchesAsync(entity.CompanyId, entity.Id, ct);
            if (!stretchesCheck.IsSuccess)
            {
                return Result<TripDispatchAuthorizationDto>.Failure(stretchesCheck.Error);
            }

            var depCount = await _dbContext.YardExpressDepartures.CountAsync(y => y.CompanyId == entity.CompanyId, ct);
            expressDep.DepartureFolio = $"SAL-{DateTime.UtcNow:yyyy}-{(depCount + 1):D5}";
            expressDep.DepartureHashSha256 = ComputeSha256($"{expressDep.CompanyId}|{expressDep.DepartureFolio}|{expressDep.DepartureOdometerKm}|{expressDep.SecuritySealNumber}|{DateTime.UtcNow:O}");

            _dbContext.YardExpressDepartures.Add(expressDep);

            entity.Status = TripDispatchStatus.DespachadoEnRuta;
            entity.ActualDepartureTimeUtc = DateTime.UtcNow;
            entity.Notes = string.IsNullOrWhiteSpace(dto.Notes) ? entity.Notes : $"{entity.Notes} | Salida: {dto.Notes}";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = dto.GateOfficerUser;

            await _dbContext.SaveChangesAsync(ct);
            return await GetDispatchByIdAsync(entity.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al liberar salida de despacho {DispatchId}", dto.DispatchId);
            return Result<TripDispatchAuthorizationDto>.Failure($"Error al liberar salida: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelDispatchAsync(int id, string reason, string user, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.TripDispatchAuthorizations
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, ct);

            if (entity == null)
                return Result<bool>.Failure("Despacho operativo no encontrado.");

            if (entity.Status == TripDispatchStatus.DespachadoEnRuta)
                return Result<bool>.Failure("El viaje ya se encuentra en ruta; no se puede cancelar el despacho sin retorno a patio.");

            var settlementCheck = await ValidateSettlementInvariantAsync(entity.CompanyId, entity.AssignmentOrderId, ct);
            if (!settlementCheck.IsSuccess)
            {
                return Result<bool>.Failure(settlementCheck.Error);
            }

            entity.Status = TripDispatchStatus.Cancelado;
            entity.Notes = $"Cancelado: {reason}";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar despacho {Id}", id);
            return Result<bool>.Failure($"Error al cancelar despacho: {ex.Message}");
        }
    }

}

