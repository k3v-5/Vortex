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

public partial class AssignmentOrderService
{
    public async Task<Result<List<PendingDispatchOrderLegacyDto>>> QueryPendingDispatchQueueLegacyAsync(
        int companyId,
        string? orderFolio = null,
        string? clientName = null,
        string? originName = null,
        string? destinationName = null,
        string? tripType = null,
        string? unitEconomicNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PendingDispatchOrderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.PendingDispatchOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(orderFolio))
        {
            var f = orderFolio.Trim().ToUpperInvariant();
            query = query.Where(r => r.OrderFolio != null && r.OrderFolio.ToUpper().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var c = clientName.Trim().ToUpperInvariant();
            query = query.Where(r => r.ClientName != null && r.ClientName.ToUpper().Contains(c));
        }

        if (!string.IsNullOrWhiteSpace(originName))
        {
            var o = originName.Trim().ToUpperInvariant();
            query = query.Where(r => r.OriginName != null && r.OriginName.ToUpper().Contains(o));
        }

        if (!string.IsNullOrWhiteSpace(destinationName))
        {
            var d = destinationName.Trim().ToUpperInvariant();
            query = query.Where(r => r.DestinationName != null && r.DestinationName.ToUpper().Contains(d));
        }

        if (!string.IsNullOrWhiteSpace(tripType))
        {
            var tt = tripType.Trim().ToUpperInvariant();
            if (tt != "SELECCIONE.." && tt != "TODOS")
                query = query.Where(r => r.TripType != null && r.TripType.ToUpper() == tt);
        }

        if (!string.IsNullOrWhiteSpace(unitEconomicNumber))
        {
            var u = unitEconomicNumber.Trim().ToUpperInvariant();
            query = query.Where(r => r.UnitEconomicNumber != null && r.UnitEconomicNumber.ToUpper().Contains(u));
        }

        var rows = await query
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);

        return Result<List<PendingDispatchOrderLegacyDto>>.Success(
            rows.Select(MapPendingDispatchToDto).ToList());
    }

    public async Task<Result<PendingDispatchOrderLegacyDto>> SavePendingDispatchQueueOrderLegacyAsync(
        SavePendingDispatchOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SavePendingDispatchOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PendingDispatchOrderLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var folio = request.OrderFolio.Trim().ToUpperInvariant();
        var existing = await _context.PendingDispatchOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.OrderFolio == folio, ct);

        if (existing is null)
        {
            existing = new PendingDispatchOrderLegacyRecord
            {
                CompanyId = request.CompanyId,
                OrderFolio = folio,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.PendingDispatchOrderLegacyRecords.Add(existing);
        }

        existing.ClientName = request.ClientName.Trim();
        existing.OriginName = request.OriginName.Trim();
        existing.DestinationName = request.DestinationName.Trim();
        existing.TripType = string.IsNullOrWhiteSpace(request.TripType) ? "EXPO" : request.TripType.Trim().ToUpperInvariant();
        existing.TeamId = request.TeamId;
        existing.UnitId = request.UnitId;
        existing.UnitEconomicNumber = (request.UnitEconomicNumber ?? string.Empty).Trim().ToUpperInvariant();
        existing.UnitStateFlag = string.IsNullOrWhiteSpace(request.UnitStateFlag) ? "DISPONIBLE" : request.UnitStateFlag.Trim().ToUpperInvariant();
        existing.DriverStateFlag = string.IsNullOrWhiteSpace(request.DriverStateFlag) ? "OK" : request.DriverStateFlag.Trim().ToUpperInvariant();
        existing.HasTrailer1 = request.HasTrailer1;
        existing.HasAgreement = request.HasAgreement;
        existing.HasTollSegments = request.HasTollSegments;
        existing.HasTollsCostRows = request.HasTollsCostRows;
        existing.PreviousTripLastDestination = (request.PreviousTripLastDestination ?? string.Empty).Trim();
        existing.MissingCartaPorteInfo = request.MissingCartaPorteInfo;
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<PendingDispatchOrderLegacyDto>.Success(MapPendingDispatchToDto(existing));
    }

    public async Task<Result<PendingDispatchOrderLegacyDto>> ClearTeamFromDispatchOrderLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PendingDispatchOrderLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.PendingDispatchOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);
        if (row is null)
            return Result<PendingDispatchOrderLegacyDto>.Failure("Pedido pendiente de asignar no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        row.TeamId = 0;
        row.UnitId = 0;
        row.UnitEconomicNumber = string.Empty;
        row.HasTrailer1 = false;
        row.UpdatedBy = actor;
        row.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<PendingDispatchOrderLegacyDto>.Success(MapPendingDispatchToDto(row));
    }

    public async Task<Result<PendingDispatchOrderLegacyDto>> ProgramDispatchOrderLegacyAsync(
        int companyId,
        int recordId,
        bool validateTollsCostRule = true,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PendingDispatchOrderLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.PendingDispatchOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);
        if (row is null)
            return Result<PendingDispatchOrderLegacyDto>.Failure("Pedido pendiente de asignar no encontrado.", "NOT_FOUND");

        if (validateTollsCostRule && !row.HasTollsCostRows)
            return Result<PendingDispatchOrderLegacyDto>.Failure("Tramos sin Casetas. Favor de revisar", "NO_TOLLS_ON_SEGMENTS");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        row.DispatchStatus = "PROGRAMADO";
        row.UpdatedBy = actor;
        row.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<PendingDispatchOrderLegacyDto>.Success(MapPendingDispatchToDto(row));
    }

    public async Task<Result<bool>> DeletePendingDispatchOrderLegacyAsync(
        int companyId,
        int recordId,
        string comments,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<bool>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var words = string.IsNullOrWhiteSpace(comments)
            ? Array.Empty<string>()
            : comments.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length < 5)
            return Result<bool>.Failure("El comentario debe contener al menos cinco palabras", "REASON_TOO_SHORT");

        var row = await _context.PendingDispatchOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);
        if (row is null)
            return Result<bool>.Failure("Pedido pendiente de asignar no encontrado.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        row.DispatchStatus = "ELIMINADO";
        row.SpecialInstructions = comments.Trim();
        row.IsDeleted = true;
        row.DeletedAtUtc = now;
        row.DeletedBy = actor;
        row.UpdatedBy = actor;
        row.UpdatedAtUtc = now;

        await _dbContextSaveAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<DispatchOrderExecutionResultLegacyDto>> ExecuteDispatchOrderAndDocsLegacyAsync(
        int companyId,
        int recordId,
        bool validateOriginContinuity = true,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.PendingDispatchOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);
        if (row is null)
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure("Pedido pendiente de asignar no encontrado.", "NOT_FOUND");

        if (string.Equals(row.DispatchStatus, "ACTIVO", StringComparison.OrdinalIgnoreCase))
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "El pedido no esta disponible, por favor verifiquelo e intentelo de nuevo.",
                "ORDER_UNAVAILABLE");

        if (!row.HasAgreement)
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "El pedido no tiene convenio, por favor anexe un convenio al pedido e intentelo de nuevo.",
                "MISSING_AGREEMENT");

        if (!row.HasTollSegments)
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "El pedido no tiene tramos, por favor agregue tramos al convenio e intentelo de nuevo.",
                "MISSING_ROUTE_SEGMENTS");

        if (string.Equals(row.UnitStateFlag, "TALLER", StringComparison.OrdinalIgnoreCase))
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "No se puede despachar una Unidad en TALLER",
                "UNIT_IN_WORKSHOP");

        if (string.Equals(row.UnitStateFlag, "EN_VIAJE", StringComparison.OrdinalIgnoreCase))
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "La Unidad seleccionada ya se encuentra en un viaje, por favor termine el viaje e intentelo de nuevo.",
                "UNIT_ALREADY_ON_TRIP");

        if (string.Equals(row.DriverStateFlag, "TITULAR_INCIDENCIA", StringComparison.OrdinalIgnoreCase))
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "El operador principal tiene incidencias activas que impiden el despacho, por favor elija otro operador para poder despachar el viaje.",
                "PRIMARY_DRIVER_INCIDENT");

        if (!row.HasTrailer1)
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "No hay caja asignada, favor de anexarla para generar el viaje.",
                "MISSING_TRAILER");

        if (string.Equals(row.DriverStateFlag, "TEAM_INCIDENCIA", StringComparison.OrdinalIgnoreCase))
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "El team driver tiene incidencias activas que impiden el despacho, por favor elija otro operador para poder despachar el viaje.",
                "TEAM_DRIVER_INCIDENT");

        if (validateOriginContinuity
            && !string.IsNullOrWhiteSpace(row.PreviousTripLastDestination)
            && !string.Equals(row.OriginName.Trim(), row.PreviousTripLastDestination.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                $"El origen del viaje debe ser al último destino [{row.PreviousTripLastDestination}] del viaje anterior",
                "ORIGIN_MISMATCH_PREVIOUS_DESTINATION");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (row.MissingCartaPorteInfo)
        {
            row.AssignedDispatchId = null;
            row.DispatchStatus = "PROGRAMADO";
            row.UpdatedBy = actor;
            row.UpdatedAtUtc = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);

            return Result<DispatchOrderExecutionResultLegacyDto>.Failure(
                "Falta informacion obligatoria para Carta Porte; despacho regresado a programacion.",
                "MISSING_CARTA_PORTE_ROLLBACK");
        }

        var nextDispatchId = (await _context.PendingDispatchOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.AssignedDispatchId != null)
            .MaxAsync(r => (int?)r.AssignedDispatchId, ct) ?? 10000) + 1;

        row.AssignedDispatchId = nextDispatchId;
        row.DispatchStatus = "ACTIVO";
        row.UpdatedBy = actor;
        row.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        var cp = $"CP-{nextDispatchId}";
        var voucher = $"VAL-{nextDispatchId}";
        return Result<DispatchOrderExecutionResultLegacyDto>.Success(
            new DispatchOrderExecutionResultLegacyDto(
                row.Id, nextDispatchId, row.DispatchStatus, cp, voucher, "Documentacion Generada"));
    }

    private Task<int> _dbContextSaveAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

    private static PendingDispatchOrderLegacyDto MapPendingDispatchToDto(PendingDispatchOrderLegacyRecord r) => new(
        r.Id, r.CompanyId, r.OrderFolio, r.ClientName, r.OriginName, r.DestinationName, r.TripType,
        r.TeamId, r.UnitId, r.UnitEconomicNumber, r.UnitStateFlag, r.DriverStateFlag, r.HasTrailer1,
        r.HasAgreement, r.HasTollSegments, r.HasTollsCostRows, r.PreviousTripLastDestination,
        r.MissingCartaPorteInfo, r.AssignedDispatchId,
        r.AssignedDispatchId.HasValue ? $"CP-{r.AssignedDispatchId.Value}" : string.Empty,
        r.AssignedDispatchId.HasValue ? $"VAL-{r.AssignedDispatchId.Value}" : string.Empty,
        r.DispatchStatus, r.CrossingDriverId, r.SpecialInstructions,
        ShowCrossingDropdown: r.TeamId > 0 && !string.Equals(r.TripType, "IMPO", StringComparison.OrdinalIgnoreCase));
}
