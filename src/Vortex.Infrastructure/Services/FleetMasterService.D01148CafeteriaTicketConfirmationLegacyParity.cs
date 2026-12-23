using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<List<CafeteriaTicketLegacyDto>>> ListCafeteriaTicketsLegacyAsync(
        int companyId,
        string? workerName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CafeteriaTicketLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.CafeteriaTicketConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(workerName))
            query = query.Where(x => x.WorkerName.Contains(workerName.Trim()));

        if (startDateUtc.HasValue)
            query = query.Where(x => x.TicketDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.TicketDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.TicketDateUtc).ThenBy(x => x.TicketFolio).ToListAsync(ct);
        return Result<List<CafeteriaTicketLegacyDto>>.Success(rows.Select(MapCafeteriaTicketDto).ToList());
    }

    public async Task<Result<CafeteriaTicketLegacyDto>> UpsertCafeteriaTicketLegacyAsync(
        UpsertCafeteriaTicketLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCafeteriaTicketLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CafeteriaTicketLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.TicketFolio.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.CafeteriaTicketConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TicketFolio == folio, ct);

        if (entity == null)
        {
            entity = new CafeteriaTicketConfirmationRecord
            {
                CompanyId = request.CompanyId,
                TicketFolio = folio,
                WorkerName = request.WorkerName.Trim(),
                TicketDateUtc = request.TicketDateUtc,
                MealAmount = request.MealAmount,
                IsConfirmed = false,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.CafeteriaTicketConfirmationRecords.Add(entity);
        }
        else
        {
            entity.WorkerName = request.WorkerName.Trim();
            entity.TicketDateUtc = request.TicketDateUtc;
            entity.MealAmount = request.MealAmount;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<CafeteriaTicketLegacyDto>.Success(MapCafeteriaTicketDto(entity));
    }

    public async Task<Result<List<CafeteriaTicketLegacyDto>>> ConfirmCafeteriaTicketsBatchLegacyAsync(
        ConfirmCafeteriaTicketsBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ConfirmCafeteriaTicketsBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<CafeteriaTicketLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        // Legacy parity (brwConfirmarTicketComedor.aspx.cs L54-64): strict dd/MM/yyyy and HH:mm format checks
        if (string.IsNullOrWhiteSpace(request.ConfirmationDateDdMmYyyy)
            || !DateTime.TryParseExact(
                request.ConfirmationDateDdMmYyyy.Trim(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedDate))
        {
            return Result<List<CafeteriaTicketLegacyDto>>.Failure(
                "El formato de la fecha es incorrecto (dd/MM/yyyy), favor de verificar.",
                "INVALID_DATE_FORMAT");
        }

        if (string.IsNullOrWhiteSpace(request.ConfirmationTimeHhMm)
            || !DateTime.TryParseExact(
                request.ConfirmationTimeHhMm.Trim(),
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedTime))
        {
            return Result<List<CafeteriaTicketLegacyDto>>.Failure(
                "El formato de la hora es incorrecto (HH:mm), favor de verificar.",
                "INVALID_TIME_FORMAT");
        }

        var confirmedDateTimeUtc = DateTime.SpecifyKind(
            parsedDate.Date.AddHours(parsedTime.Hour).AddMinutes(parsedTime.Minute),
            DateTimeKind.Utc);

        var distinctIds = request.TicketIds.Where(x => x > 0).Distinct().ToList();
        var entities = await _context.CafeteriaTicketConfirmationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (entities.Count == 0)
            return Result<List<CafeteriaTicketLegacyDto>>.Failure("Ocurrió un error, contacte a soporte.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        foreach (var entity in entities)
        {
            entity.IsConfirmed = true;
            entity.ConfirmedDateTimeUtc = confirmedDateTimeUtc;
            entity.ConfirmedBy = actor;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<CafeteriaTicketLegacyDto>>.Success(entities.Select(MapCafeteriaTicketDto).ToList());
    }

    private static CafeteriaTicketLegacyDto MapCafeteriaTicketDto(CafeteriaTicketConfirmationRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.TicketFolio,
            x.WorkerName,
            x.TicketDateUtc,
            x.MealAmount,
            x.IsConfirmed,
            x.ConfirmedDateTimeUtc,
            x.ConfirmedBy);
}
