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
    public async Task<Result<IReadOnlyList<DispatchOrderAuthorizationDto>>> ListPendingDispatchOrdersLegacyAsync(
        int companyId,
        long? orderId = null,
        string? loadNumber = null,
        string? customer = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? origin = null,
        string? destination = null,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var query = _context.DispatchOrderAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted);

            if (orderId.HasValue && orderId.Value > 0)
            {
                query = query.Where(r => r.OrderId == orderId.Value);
            }

            if (!string.IsNullOrWhiteSpace(loadNumber))
            {
                var ln = loadNumber.Trim();
                query = query.Where(r => r.LoadNumber.Contains(ln));
            }

            if (!string.IsNullOrWhiteSpace(customer))
            {
                var cust = customer.Trim();
                query = query.Where(r => r.CustomerName.Contains(cust));
            }

            if (startDate.HasValue)
            {
                var startUtc = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(r => r.LoadingAppointmentStart >= startUtc);
            }

            if (endDate.HasValue)
            {
                var endUtc = DateTime.SpecifyKind(endDate.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
                query = query.Where(r => r.LoadingAppointmentEnd <= endUtc);
            }

            if (!string.IsNullOrWhiteSpace(origin))
            {
                var orig = origin.Trim();
                query = query.Where(r => r.OriginCity.Contains(orig));
            }

            if (!string.IsNullOrWhiteSpace(destination))
            {
                var dest = destination.Trim();
                query = query.Where(r => r.DestinationCity.Contains(dest));
            }

            var list = await query
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new DispatchOrderAuthorizationDto(
                    r.Id,
                    r.CompanyId,
                    r.OrderId,
                    r.LoadNumber,
                    r.CustomerId,
                    r.CustomerName,
                    r.SalesAgreement,
                    r.LoadingAppointmentStart,
                    r.LoadingAppointmentEnd,
                    r.OriginCity,
                    r.DestinationCity,
                    r.GoodsDescription,
                    r.WeightKg,
                    r.VolumeM3,
                    r.Status,
                    r.ValidatedBy,
                    r.ValidatedAtUtc))
                .ToListAsync(ct);

            return Result<IReadOnlyList<DispatchOrderAuthorizationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar pedidos pendientes de autorizar despacho para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<DispatchOrderAuthorizationDto>>.Failure($"Error al listar pedidos: {ex.Message}");
        }
    }

    public async Task<Result<DispatchOrderAuthorizationDto>> CreateDispatchOrderAuthorizationLegacyAsync(
        int companyId,
        CreateDispatchOrderAuthorizationRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var record = new DispatchOrderAuthorizationRecord
            {
                CompanyId = effectiveCompanyId,
                OrderId = request.OrderId,
                LoadNumber = request.LoadNumber.Trim(),
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                SalesAgreement = request.SalesAgreement.Trim(),
                LoadingAppointmentStart = request.LoadingAppointmentStart,
                LoadingAppointmentEnd = request.LoadingAppointmentEnd,
                OriginCity = request.OriginCity.Trim(),
                DestinationCity = request.DestinationCity.Trim(),
                GoodsDescription = request.GoodsDescription.Trim(),
                WeightKg = request.WeightKg,
                VolumeM3 = request.VolumeM3,
                Status = "PENDIENTE",
                CreatedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.DispatchOrderAuthorizationRecords.Add(record);
            await _context.SaveChangesAsync(ct);

            var dto = new DispatchOrderAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.OrderId,
                record.LoadNumber,
                record.CustomerId,
                record.CustomerName,
                record.SalesAgreement,
                record.LoadingAppointmentStart,
                record.LoadingAppointmentEnd,
                record.OriginCity,
                record.DestinationCity,
                record.GoodsDescription,
                record.WeightKg,
                record.VolumeM3,
                record.Status,
                record.ValidatedBy,
                record.ValidatedAtUtc);

            return Result<DispatchOrderAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar solicitud de despacho para pedido {OrderId}", request.OrderId);
            return Result<DispatchOrderAuthorizationDto>.Failure($"Error al crear solicitud de despacho: {ex.Message}");
        }
    }

    public async Task<Result<DispatchOrderAuthorizationDto>> ValidateDispatchOrderLegacyAsync(
        int companyId,
        long id,
        ValidateDispatchOrderRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var record = await _context.DispatchOrderAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<DispatchOrderAuthorizationDto>.Failure($"Ocurrió un error. Solicitud {id} no encontrada.");
            }

            var upperType = request.ValidationType.Trim().ToUpperInvariant();
            if (upperType == "AUTORIZADO")
            {
                record.Status = "AUTORIZADO";
                record.ValidatedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                record.ValidatedAtUtc = DateTime.UtcNow;
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = record.ValidatedBy;
            }
            else if (upperType == "RECHAZADO")
            {
                record.Status = "RECHAZADO";
                record.ValidatedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                record.ValidatedAtUtc = DateTime.UtcNow;
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = record.ValidatedBy;
            }
            else
            {
                return Result<DispatchOrderAuthorizationDto>.Failure("Tipo de validación inválido. Debe ser AUTORIZADO o RECHAZADO.");
            }

            await _context.SaveChangesAsync(ct);

            var dto = new DispatchOrderAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.OrderId,
                record.LoadNumber,
                record.CustomerId,
                record.CustomerName,
                record.SalesAgreement,
                record.LoadingAppointmentStart,
                record.LoadingAppointmentEnd,
                record.OriginCity,
                record.DestinationCity,
                record.GoodsDescription,
                record.WeightKg,
                record.VolumeM3,
                record.Status,
                record.ValidatedBy,
                record.ValidatedAtUtc);

            return Result<DispatchOrderAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar despacho para pedido {Id}", id);
            return Result<DispatchOrderAuthorizationDto>.Failure("Ocurrió un error. Concacte a soporte");
        }
    }
}
