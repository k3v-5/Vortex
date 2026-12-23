using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Features.TripLogistics.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripLogisticsService
{
    private IValidator<SaveEmptyTripDispatchLogRequest>? _emptyTripDispatchValidator;

    private IValidator<SaveEmptyTripDispatchLogRequest> GetEmptyTripDispatchValidator() =>
        _emptyTripDispatchValidator ??= new SaveEmptyTripDispatchLogRequestValidator();

    private string CurrentUserName => string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? "SYSTEM" : _tenantContext.CurrentUser;

    public async Task<Result<IReadOnlyList<EmptyTripDispatchLogDto>>> GetEmptyTripDispatchLogsAsync(
        CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.EmptyTripDispatchLogs
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmptyTripDispatchLogDto>>.Success(list.Select(MapEmptyTripDispatchToDto).ToList());
    }

    public async Task<Result<EmptyTripDispatchLogDto>> GetEmptyTripDispatchLogByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var log = await _dbContext.EmptyTripDispatchLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken);

        if (log == null)
            return Result<EmptyTripDispatchLogDto>.Failure($"No se encontró la bitácora en vacío con ID {id}.");

        return Result<EmptyTripDispatchLogDto>.Success(MapEmptyTripDispatchToDto(log));
    }

    public async Task<Result<EmptyTripDispatchLogDto>> SaveEmptyTripDispatchLogAsync(
        SaveEmptyTripDispatchLogRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await GetEmptyTripDispatchValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<EmptyTripDispatchLogDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        DateTime.TryParseExact(
            request.DepartureDateTimeText.Trim(),
            "dd/MM/yyyy HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.NoCurrentDateDefault,
            out var parsedDeparture);

        var scheduledDepartureUtc = DateTime.SpecifyKind(parsedDeparture, DateTimeKind.Utc);
        EmptyTripDispatchLog entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.EmptyTripDispatchLogs
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken)
                ?? null!;

            if (entity == null)
                return Result<EmptyTripDispatchLogDto>.Failure($"No se encontró la bitácora en vacío con ID {request.Id.Value}.");

            if (entity.IsLiquidated || string.Equals(entity.Status, "LIQUIDADA", StringComparison.OrdinalIgnoreCase))
                return Result<EmptyTripDispatchLogDto>.Failure("Bitacora Liquidada no se puede modificar.");

            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = CurrentUserName;
        }
        else
        {
            entity = new EmptyTripDispatchLog
            {
                CompanyId = CurrentCompanyId,
                Status = "PENDIENTE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = CurrentUserName
            };
            _dbContext.EmptyTripDispatchLogs.Add(entity);
        }

        entity.TripReference = request.TripReference ?? string.Empty;
        entity.UnitId = request.UnitId;
        entity.UnitEconomicNumber = request.UnitEconomicNumber ?? string.Empty;
        entity.PrimaryOperatorId = request.PrimaryOperatorId;
        entity.PrimaryOperatorName = request.PrimaryOperatorName ?? string.Empty;
        entity.HelperOperatorId = request.HelperOperatorId;
        entity.HelperOperatorName = request.HelperOperatorName;
        entity.OriginLocalityId = request.OriginLocalityId;
        entity.OriginLocalityName = request.OriginLocalityName ?? string.Empty;
        entity.DestinationLocalityId = request.DestinationLocalityId;
        entity.DestinationLocalityName = request.DestinationLocalityName ?? string.Empty;
        entity.EmptyTripConceptId = request.EmptyTripConceptId;
        entity.RouteName = request.RouteName ?? string.Empty;
        entity.DieselLiters = request.DieselLiters;
        entity.TotalKm = request.TotalKm;
        entity.OperatorAdvance = request.OperatorAdvance;
        entity.HelperAdvance = request.HelperAdvance;
        entity.ScheduledDepartureUtc = scheduledDepartureUtc;
        entity.IsCarCarrier = request.IsCarCarrier;
        entity.Observations = request.Observations ?? string.Empty;

        if (request.WithoutRouteStretchesMode)
        {
            entity.ActualDepartureUtc ??= DateTime.UtcNow;
            entity.DocumentationGenerated = true;
            entity.FuelVouchersGenerated = true;
            entity.Status = "ACTIVA";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<EmptyTripDispatchLogDto>.Success(MapEmptyTripDispatchToDto(entity));
    }

    public async Task<Result<EmptyTripDispatchLogDto>> GenerateEmptyTripDocumentationAsync(
        int id,
        bool withoutRouteStretchesMode = false,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.EmptyTripDispatchLogs
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<EmptyTripDispatchLogDto>.Failure($"No se encontró la bitácora en vacío con ID {id}.");

        if (entity.IsLiquidated || string.Equals(entity.Status, "LIQUIDADA", StringComparison.OrdinalIgnoreCase))
            return Result<EmptyTripDispatchLogDto>.Failure("Bitacora Liquidada no se puede modificar.");

        if (!withoutRouteStretchesMode && string.IsNullOrWhiteSpace(entity.RouteName))
            return Result<EmptyTripDispatchLogDto>.Failure("No Existe Ruta, Favor de Crearla.");

        entity.ActualDepartureUtc ??= DateTime.UtcNow;
        entity.DocumentationGenerated = true;
        entity.FuelVouchersGenerated = true;
        entity.Status = "ACTIVA";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = CurrentUserName;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<EmptyTripDispatchLogDto>.Success(MapEmptyTripDispatchToDto(entity));
    }

    private static EmptyTripDispatchLogDto MapEmptyTripDispatchToDto(EmptyTripDispatchLog x) => new(
        x.Id,
        x.CompanyId,
        x.TripReference,
        x.UnitId,
        x.UnitEconomicNumber,
        x.PrimaryOperatorId,
        x.PrimaryOperatorName,
        x.HelperOperatorId,
        x.HelperOperatorName,
        x.OriginLocalityId,
        x.OriginLocalityName,
        x.DestinationLocalityId,
        x.DestinationLocalityName,
        x.EmptyTripConceptId,
        x.RouteName,
        x.DieselLiters,
        x.TotalKm,
        x.OperatorAdvance,
        x.HelperAdvance,
        x.ScheduledDepartureUtc,
        x.ActualDepartureUtc,
        x.IsCarCarrier,
        x.IsLiquidated,
        x.DocumentationGenerated,
        x.FuelVouchersGenerated,
        x.Status,
        x.Observations,
        x.CreatedAtUtc
    );
}
