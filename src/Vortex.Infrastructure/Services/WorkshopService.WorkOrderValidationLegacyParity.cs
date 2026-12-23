using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public Task<Result<bool>> ValidatePreviousMaintenanceOdometerKmLegacyAsync(
        int companyId,
        ValidateOdometerKmRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Task.FromResult(Result<bool>.Failure("Empresa requerida."));
        }

        if (request.IsRuleActive && request.CurrentKm < request.PreviousKm)
        {
            return Task.FromResult(Result<bool>.Failure("El Kilometraje actual no puede ser menor al anterior."));
        }

        return Task.FromResult(Result<bool>.Success(true));
    }

    public async Task<Result<string>> ReopenMaintenanceOrderLegacyAsync(
        int companyId,
        ReopenMaintenanceOrderRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.");
        }

        if (string.Equals(request.CurrentStatus, "ABIERTA", StringComparison.OrdinalIgnoreCase))
        {
            return Result<string>.Failure("La orden de mantenimiento ya se encuentra abierta.");
        }

        if (!request.PuedeReabrirOrden || !request.PermisoUsuario)
        {
            return Result<string>.Failure("No se pudo reabrir la orden de mantenimiento. Intente de nuevo mas tarte o contacte a soporte, por favor.");
        }

        if (request.WorkOrderId > 0)
        {
            var workOrder = await _dbContext.WorkOrders
                .FirstOrDefaultAsync(w => w.Id == request.WorkOrderId && w.CompanyId == companyId && !w.IsDeleted, ct);

            if (workOrder != null)
            {
                workOrder.UpdateStatus("ABIERTA", user);
                await _dbContext.SaveChangesAsync(ct);
            }
        }

        return Result<string>.Success("Orden de mantenimiento reabierta exitosamente.");
    }

    public async Task<Result<BaseMaintenanceOrderLegacyDto>> SaveBaseMaintenanceOrderLegacyAsync(
        int companyId,
        SaveBaseMaintenanceOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<BaseMaintenanceOrderLegacyDto>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.OrderType))
        {
            return Result<BaseMaintenanceOrderLegacyDto>.Failure("Tipo de orden requerido.");
        }

        var record = new WorkshopBaseMaintenanceOrderRecord
        {
            CompanyId = companyId,
            OrderType = request.OrderType.Trim(),
            OrderDate = request.OrderDate == default ? DateTime.UtcNow : request.OrderDate,
            IsExternalMaintenance = request.IsExternalMaintenance,
            SupplierId = request.SupplierId,
            QuotedAmount = request.QuotedAmount,
            BankAccountId = request.BankAccountId,
            PromisedDate = request.PromisedDate,
            Comments = request.Comments?.Trim() ?? string.Empty,
            MaintenanceCost = request.MaintenanceCost,
            LaborCost = request.LaborCost,
            SparePartsCost = request.SparePartsCost,
            TiresCost = request.TiresCost,
            MaintenanceCatalogId = request.MaintenanceCatalogId,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.WorkshopBaseMaintenanceOrderRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new BaseMaintenanceOrderLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderType,
            record.OrderDate,
            record.IsExternalMaintenance,
            record.SupplierId,
            record.QuotedAmount,
            record.BankAccountId,
            record.PromisedDate,
            record.Comments,
            record.MaintenanceCost,
            record.LaborCost,
            record.SparePartsCost,
            record.TiresCost,
            record.MaintenanceCatalogId,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<BaseMaintenanceOrderLegacyDto>.Success(dto);
    }

    public async Task<Result<BaseMaintenanceOrderLegacyDto>> GetBaseMaintenanceOrderByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<BaseMaintenanceOrderLegacyDto>.Failure("Empresa requerida.");
        }

        var record = await _dbContext.WorkshopBaseMaintenanceOrderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (record == null)
        {
            return Result<BaseMaintenanceOrderLegacyDto>.Failure("Orden de mantenimiento base no encontrada.");
        }

        var dto = new BaseMaintenanceOrderLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderType,
            record.OrderDate,
            record.IsExternalMaintenance,
            record.SupplierId,
            record.QuotedAmount,
            record.BankAccountId,
            record.PromisedDate,
            record.Comments,
            record.MaintenanceCost,
            record.LaborCost,
            record.SparePartsCost,
            record.TiresCost,
            record.MaintenanceCatalogId,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<BaseMaintenanceOrderLegacyDto>.Success(dto);
    }

    public async Task<Result<AppointmentWorkOrderLinkLegacyDto>> CreateMaintenanceOrderFromAppointmentLegacyAsync(
        int companyId,
        CreateOrderFromAppointmentLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<AppointmentWorkOrderLinkLegacyDto>.Failure("Empresa requerida.");
        }

        if (request.UnitId <= 0)
        {
            return Result<AppointmentWorkOrderLinkLegacyDto>.Failure("Unidad requerida.");
        }

        var record = new WorkshopAppointmentWorkOrderLinkRecord
        {
            CompanyId = companyId,
            AppointmentId = request.AppointmentId,
            UnitId = request.UnitId,
            WorkshopId = request.WorkshopId,
            OperatorId = request.OperatorId,
            OrderType = string.IsNullOrWhiteSpace(request.OrderType) ? "PREVENTIVO" : request.OrderType.Trim(),
            InitialKm = request.InitialKm,
            FinalKm = request.FinalKm,
            KmDifference = request.KmDifference,
            OrderDate = request.OrderDate == default ? DateTime.UtcNow : request.OrderDate,
            DeliveryDate = request.DeliveryDate,
            Efficiency = request.Efficiency,
            MaxSpeed = request.MaxSpeed,
            IsExternalMaintenance = request.IsExternalMaintenance,
            SupplierId = request.SupplierId,
            BankAccountId = request.BankAccountId,
            QuotedAmount = request.QuotedAmount,
            MaintenanceCost = request.MaintenanceCost,
            LaborCost = request.LaborCost,
            PartsCost = request.PartsCost,
            TiresCost = request.TiresCost,
            Comments = request.Comments?.Trim() ?? string.Empty,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.WorkshopAppointmentWorkOrderLinkRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new AppointmentWorkOrderLinkLegacyDto(
            record.Id,
            record.CompanyId,
            record.AppointmentId,
            record.UnitId,
            record.WorkshopId,
            record.OperatorId,
            record.OrderType,
            record.InitialKm,
            record.FinalKm,
            record.KmDifference,
            record.OrderDate,
            record.DeliveryDate,
            record.Efficiency,
            record.MaxSpeed,
            record.IsExternalMaintenance,
            record.SupplierId,
            record.BankAccountId,
            record.QuotedAmount,
            record.MaintenanceCost,
            record.LaborCost,
            record.PartsCost,
            record.TiresCost,
            record.Comments,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<AppointmentWorkOrderLinkLegacyDto>.Success(dto);
    }

    public async Task<Result<AppointmentWorkOrderLinkLegacyDto>> GetAppointmentWorkOrderLinkByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<AppointmentWorkOrderLinkLegacyDto>.Failure("Empresa requerida.");
        }

        var record = await _dbContext.WorkshopAppointmentWorkOrderLinkRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (record == null)
        {
            return Result<AppointmentWorkOrderLinkLegacyDto>.Failure("Vínculo de orden de mantenimiento y cita no encontrado.");
        }

        var dto = new AppointmentWorkOrderLinkLegacyDto(
            record.Id,
            record.CompanyId,
            record.AppointmentId,
            record.UnitId,
            record.WorkshopId,
            record.OperatorId,
            record.OrderType,
            record.InitialKm,
            record.FinalKm,
            record.KmDifference,
            record.OrderDate,
            record.DeliveryDate,
            record.Efficiency,
            record.MaxSpeed,
            record.IsExternalMaintenance,
            record.SupplierId,
            record.BankAccountId,
            record.QuotedAmount,
            record.MaintenanceCost,
            record.LaborCost,
            record.PartsCost,
            record.TiresCost,
            record.Comments,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<AppointmentWorkOrderLinkLegacyDto>.Success(dto);
    }
}
