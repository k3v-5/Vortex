using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeUniformService
{
    // =========================================================================
    // abcdotacionuniformes.aspx
    // =========================================================================
    public async Task<Result<UniformIssuanceLegacyDto>> SaveUniformIssuanceLegacyAsync(SaveUniformIssuanceLegacyRequest request, CancellationToken ct = default)
    {
        if (request.EmployeeId <= 0 && string.IsNullOrWhiteSpace(request.EmployeeNumber))
        {
            return Result<UniformIssuanceLegacyDto>.Failure("El colaborador es requerido para la dotación de uniformes.");
        }

        UniformIssuanceOrder? order;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            order = await _context.Set<UniformIssuanceOrder>()
                .FirstOrDefaultAsync(o => o.Id == request.Id.Value && o.CompanyId == request.CompanyId, ct);

            if (order == null)
            {
                return Result<UniformIssuanceLegacyDto>.Failure($"Dotación de uniformes con ID {request.Id.Value} no encontrada.");
            }

            order.EmployeeId = request.EmployeeId;
            order.EmployeeNumber = request.EmployeeNumber.Trim().ToUpperInvariant();
            order.EmployeeName = request.EmployeeName.Trim().ToUpperInvariant();
            order.IssuanceDate = request.IssuanceDate != default ? request.IssuanceDate : DateTime.UtcNow;
            order.DeliveryYard = !string.IsNullOrWhiteSpace(request.DeliveryYard) ? request.DeliveryYard.Trim() : "Patio Central";
            order.TotalPieces = request.TotalPieces;
            order.TotalValue = request.TotalValue;
            order.EmployeeSignatureAcuse = request.EmployeeSignatureAcuse.Trim();
            order.DeliveredByUserId = !string.IsNullOrWhiteSpace(request.DeliveredByUserId) ? request.DeliveredByUserId.Trim() : (request.User ?? "SYSTEM");
            order.Remarks = request.Remarks;
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            var folio = !string.IsNullOrWhiteSpace(request.Folio)
                ? request.Folio.Trim().ToUpperInvariant()
                : $"DOT-{DateTime.UtcNow:yyyyMM}-{request.EmployeeId:D5}";

            order = new UniformIssuanceOrder
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim().ToUpperInvariant(),
                EmployeeName = request.EmployeeName.Trim().ToUpperInvariant(),
                IssuanceDate = request.IssuanceDate != default ? request.IssuanceDate : DateTime.UtcNow,
                IssuanceType = Enum.TryParse<UniformIssuanceType>(request.IssuanceType, true, out var it) ? it : UniformIssuanceType.PeriodicaProgramada,
                DeliveryYard = !string.IsNullOrWhiteSpace(request.DeliveryYard) ? request.DeliveryYard.Trim() : "Patio Central",
                Status = Enum.TryParse<UniformOrderStatus>(request.Status, true, out var st) ? st : UniformOrderStatus.Entregado,
                TotalPieces = request.TotalPieces,
                TotalValue = request.TotalValue,
                EmployeeSignatureAcuse = request.EmployeeSignatureAcuse.Trim(),
                DeliveredByUserId = !string.IsNullOrWhiteSpace(request.DeliveredByUserId) ? request.DeliveredByUserId.Trim() : (request.User ?? "SYSTEM"),
                Remarks = request.Remarks,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _context.Set<UniformIssuanceOrder>().Add(order);
        }

        await _context.SaveChangesAsync(ct);

        var dto = new UniformIssuanceLegacyDto(
            order.Id,
            order.CompanyId,
            order.Folio,
            order.EmployeeId,
            order.EmployeeNumber,
            order.EmployeeName,
            order.IssuanceDate,
            order.IssuanceType.ToString(),
            order.DeliveryYard,
            order.Status.ToString(),
            order.TotalPieces,
            order.TotalValue,
            order.EmployeeSignatureAcuse,
            order.DeliveredByUserId,
            order.Remarks,
            order.CreatedAtUtc,
            order.CreatedBy
        );

        return Result<UniformIssuanceLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteUniformIssuanceLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var order = await _context.Set<UniformIssuanceOrder>()
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId, ct);

        if (order == null)
        {
            return Result<string>.Failure($"Dotación de uniformes {id} no encontrada.");
        }

        order.IsDeleted = true;
        order.DeletedAtUtc = DateTime.UtcNow;
        order.DeletedBy = user;
        order.Status = UniformOrderStatus.Cancelado;

        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Dotación de uniformes eliminada correctamente.");
    }

    public async Task<Result<UniformIssuanceLegacyDto>> GetUniformIssuanceByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var order = await _context.Set<UniformIssuanceOrder>()
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId, ct);

        if (order == null)
        {
            return Result<UniformIssuanceLegacyDto>.Failure($"Dotación de uniformes {id} no encontrada.");
        }

        var dto = new UniformIssuanceLegacyDto(
            order.Id,
            order.CompanyId,
            order.Folio,
            order.EmployeeId,
            order.EmployeeNumber,
            order.EmployeeName,
            order.IssuanceDate,
            order.IssuanceType.ToString(),
            order.DeliveryYard,
            order.Status.ToString(),
            order.TotalPieces,
            order.TotalValue,
            order.EmployeeSignatureAcuse,
            order.DeliveredByUserId,
            order.Remarks,
            order.CreatedAtUtc,
            order.CreatedBy
        );

        return Result<UniformIssuanceLegacyDto>.Success(dto);
    }
}
