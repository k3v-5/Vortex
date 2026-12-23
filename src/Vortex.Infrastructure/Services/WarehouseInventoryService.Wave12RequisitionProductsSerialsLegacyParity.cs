using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<string>> DecideRequisitionLineWave12Async(
        int companyId, DecideWarehouseRequisitionLineWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var req = await _dbContext.WorkOrderPartRequisitions
            .FirstOrDefaultAsync(r => r.Id == request.RequisitionId && r.CompanyId == companyId, ct);
        if (req == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "REQUISITION_NOT_FOUND");

        req.Status = request.Approve ? "Autorizada" : "Cancelada";
        req.DispatchedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Requisicion {req.ProductCode} actualizada a {req.Status}.");
    }

    public async Task<Result<long>> RegisterWarehouseProductOrSerialWave12Async(
        long companyId, RegisterWarehouseProductOrSerialWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var item = new WarehouseStockItem
        {
            CompanyId = companyId,
            WarehouseStoreId = request.WarehouseStoreId,
            ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            CurrentPhysicalStock = request.InitialStock,
            AvailableStock = request.InitialStock,
            BinLocation = request.SerialNumbers != null && request.SerialNumbers.Count > 0
                ? $"SERIES:{string.Join(",", request.SerialNumbers)}"
                : "SIN_SERIE",
            IsActive = true,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.WarehouseStockItems.Add(item);
        await _dbContext.SaveChangesAsync(ct);
        return Result<long>.Success(item.Id);
    }
}
