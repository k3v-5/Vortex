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

public partial class FleetMasterService
{
    public async Task<Result<List<OwnerPayTripDispatchOrderLegacyDto>>> ListOwnerPayDispatchOrdersLegacyAsync(
        int companyId,
        string? status = null,
        string? unitNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<OwnerPayTripDispatchOrderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.OwnerPayTripDispatchOrderRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.OrderStatus == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber.Contains(unitNumber.Trim()));

        var rows = await query.OrderBy(x => x.OrderId).ToListAsync(ct);
        return Result<List<OwnerPayTripDispatchOrderLegacyDto>>.Success(rows.Select(MapOwnerPayDto).ToList());
    }

    public async Task<Result<OwnerPayTripDispatchOrderLegacyDto>> UpsertOwnerPayDispatchOrderLegacyAsync(
        UpsertOwnerPayDispatchOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertOwnerPayDispatchOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var entity = await _context.OwnerPayTripDispatchOrderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OrderId == request.OrderId, ct);

        if (entity == null)
        {
            entity = new OwnerPayTripDispatchOrderRecord
            {
                CompanyId = request.CompanyId,
                OrderId = request.OrderId,
                OrderStatus = "ACTIVO",
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.OwnerPayTripDispatchOrderRecords.Add(entity);
        }

        entity.TeamId = request.TeamId;
        entity.OperatorId = request.OperatorId;
        entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        entity.UnitInWorkshop = request.UnitInWorkshop;
        entity.OperatorInTransit = request.OperatorInTransit;
        entity.UnitInTransit = request.UnitInTransit;
        entity.TrailerInTransit = request.TrailerInTransit;
        entity.ValidateLicenseExpiration = request.ValidateLicenseExpiration;
        entity.DriverLicenseExpirationUtc = request.DriverLicenseExpirationUtc;
        entity.HasExpiredDocuments = request.HasExpiredDocuments;
        entity.LinkedBaseError = request.LinkedBaseError?.Trim();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<OwnerPayTripDispatchOrderLegacyDto>.Success(MapOwnerPayDto(entity));
    }

    public async Task<Result<OwnerPayTripDispatchOrderLegacyDto>> ExecuteOwnerPayTripDispatchLegacyAsync(
        ExecuteOwnerPayTripDispatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ExecuteOwnerPayTripDispatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.OwnerPayTripDispatchOrderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OrderId == request.OrderId, ct);

        if (entity == null)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        if (entity.OrderStatus != "ACTIVO")
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("No se puede despachar ya que el pedido ya se encuentra despachado (No esta ACTIVO).", "INVALID_STATE");

        if (entity.AssignmentId.HasValue && entity.AssignmentId.Value > 0)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("No se puede despachar ya que el pedido ya esta en una asignacion.", "DUPLICATE_ASSIGNMENT");

        if (!entity.OperatorId.HasValue || entity.OperatorId.Value <= 0)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure($"No hay asignado un operador para despachar el pedido {entity.OrderId} en un viaje.", "MISSING_OPERATOR");

        if (entity.OperatorInTransit)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("El operador ya se encuentra en un viaje o ha superado el maximo de viajes simultaneos permitidos por operador.", "OPERATOR_IN_TRANSIT");

        if (entity.UnitInWorkshop)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("La unidad se encuentra en TALLER y no puede despacharse.", "UNIT_IN_WORKSHOP");

        if (entity.UnitInTransit)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("La unidad ya se encuentra en un viaje o ha superado el maximo de viajes simultaneos permitidos por unidad.", "UNIT_IN_TRANSIT");

        if (entity.TrailerInTransit)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("El remolque ya se encuentra en un viaje o ha superado el maximo de viajes simultaneos permitidos por remolque.", "TRAILER_IN_TRANSIT");

        if (entity.ValidateLicenseExpiration && (!entity.DriverLicenseExpirationUtc.HasValue || entity.DriverLicenseExpirationUtc.Value < nowUtc))
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("La licencia del Operador no es vigente.", "EXPIRED_LICENSE");

        if (entity.HasExpiredDocuments)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("El operador o la unidad cuentan con documentos vencidos.", "EXPIRED_DOCUMENTS");

        if (!string.IsNullOrWhiteSpace(entity.LinkedBaseError))
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure(entity.LinkedBaseError, "LINKED_BASE_ERROR");

        entity.AssignmentId = 1000 + entity.OrderId;
        entity.AssignmentFolio = $"ASIG-PROP-{entity.OrderId}";
        entity.CartaPorteFolio = $"CP-PROP-{entity.OrderId}";
        entity.OrderStatus = "DOCUMENTADO";
        entity.TripStartDateUtc = request.TripStartDateUtc;
        entity.TripEndDateUtc = request.TripEndDateUtc;
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<OwnerPayTripDispatchOrderLegacyDto>.Success(MapOwnerPayDto(entity));
    }

    public async Task<Result<OwnerPayTripDispatchOrderLegacyDto>> RollbackOwnerDispatchToSchedulingLegacyAsync(
        int companyId,
        int orderId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || orderId <= 0 || string.IsNullOrWhiteSpace(user))
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("CompanyId, OrderId y User son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.OwnerPayTripDispatchOrderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.OrderId == orderId, ct);

        if (entity == null)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        entity.AssignmentId = null;
        entity.AssignmentFolio = null;
        entity.CartaPorteFolio = null;
        entity.OrderStatus = "ACTIVO";
        entity.UpdatedBy = user.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<OwnerPayTripDispatchOrderLegacyDto>.Success(MapOwnerPayDto(entity));
    }

    public async Task<Result<OwnerPayTripDispatchOrderLegacyDto>> ClearOwnerDispatchComponentLegacyAsync(
        ClearOwnerDispatchComponentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ClearOwnerDispatchComponentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.OwnerPayTripDispatchOrderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OrderId == request.OrderId, ct);

        if (entity == null)
            return Result<OwnerPayTripDispatchOrderLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        switch (request.Component.Trim().ToUpperInvariant())
        {
            case "TEAM":
                entity.TeamId = null;
                break;
            case "REMOLQUE":
                entity.TrailerInTransit = false;
                break;
            case "OPERADOR":
                entity.OperatorId = null;
                break;
        }

        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
        return Result<OwnerPayTripDispatchOrderLegacyDto>.Success(MapOwnerPayDto(entity));
    }

    private static OwnerPayTripDispatchOrderLegacyDto MapOwnerPayDto(OwnerPayTripDispatchOrderRecord x)
    {
        return new OwnerPayTripDispatchOrderLegacyDto(
            x.Id, x.CompanyId, x.OrderId, x.TeamId, x.OperatorId, x.UnitNumber,
            x.UnitInWorkshop, x.OperatorInTransit, x.UnitInTransit, x.TrailerInTransit,
            x.OrderStatus, x.AssignmentId, x.CartaPorteFolio, x.AssignmentFolio);
    }
}
