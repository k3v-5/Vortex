using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para emisión y cancelación de salidas express (<c>AbcSalidaExpress.aspx.cs</c>:
/// <c>stp_SalidaExpress_ValidaExistencia</c>, <c>stp_TemporalSalidaAlmacen_Insert</c>,
/// <c>stp_Producto_Surtir_Articulos_Express_v5</c>, <c>stp_Producto_Surtir_Articulos_Express_SinRequisicion_v2</c>,
/// <c>stp_Producto_Salida_Articulos_Express_v2</c>, <c>stp_Producto_Salida_Articulos_Delete</c>).
/// </summary>
public partial class WarehousePartsRequisitionService
{
    private static readonly HashSet<string> AllowedExpressDestinations = new(StringComparer.OrdinalIgnoreCase)
    {
        "ALMACEN", "TRABAJADOR", "BASE", "TALLER", "UNIDAD"
    };

    public async Task<Vortex.Common.Results.Result<IReadOnlyList<WarehouseExpressIssueLegacyDto>>> ListExpressIssuesLegacyAsync(
        int companyId,
        int? warehouseId = null,
        bool pendingConfirmationOnly = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Vortex.Common.Results.Result<IReadOnlyList<WarehouseExpressIssueLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.WarehouseExpressIssueLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status != "CANCELADA");

        if (warehouseId.HasValue && warehouseId.Value > 0)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        if (pendingConfirmationOnly)
            query = query.Where(x => !x.IsConfirmed && x.Status == "PENDIENTE");

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);

        var whIds = rows.Select(r => r.WarehouseId).Distinct().ToList();
        var partIds = rows.Select(r => r.PartItemId).Distinct().ToList();

        var whNames = await _dbContext.WarehouseLocations
            .AsNoTracking()
            .Where(w => whIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => w.WarehouseName, ct);

        var parts = await _dbContext.WarehousePartItems
            .AsNoTracking()
            .Where(p => partIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var dtos = rows.Select(r =>
        {
            parts.TryGetValue(r.PartItemId, out var part);
            whNames.TryGetValue(r.WarehouseId, out var whName);
            return MapExpressIssueDto(r, whName ?? string.Empty, part?.PartNumber ?? string.Empty, part?.Description ?? string.Empty);
        }).ToList();

        return Vortex.Common.Results.Result<IReadOnlyList<WarehouseExpressIssueLegacyDto>>.Success(dtos);
    }

    public async Task<Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>> IssueExpressPartLegacyAsync(
        int companyId,
        IssueExpressPartLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Failure("Empresa requerida.");
        if (request.WarehouseId <= 0 || request.PartItemId <= 0 || request.Quantity <= 0m)
            return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Failure("Almacen, articulo y cantidad mayor a cero son requeridos.");

        var destinationType = request.DestinationType?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!AllowedExpressDestinations.Contains(destinationType))
            return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Failure("Destino invalido para salida express.");

        var warehouse = await _dbContext.WarehouseLocations
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == request.WarehouseId && w.CompanyId == companyId && !w.IsDeleted, ct);
        if (warehouse is null)
            return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Failure($"Almacen #{request.WarehouseId} no encontrado.");

        var part = await _dbContext.WarehousePartItems
            .FirstOrDefaultAsync(p => p.Id == request.PartItemId && p.CompanyId == companyId && p.WarehouseId == request.WarehouseId && !p.IsDeleted, ct);
        if (part is null)
            return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Failure($"Articulo #{request.PartItemId} no encontrado en el almacen.");

        if (part.CurrentStock < request.Quantity)
            return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Failure("No hay suficientes articulos en el almacén para surtir la cantidad solicitada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var serialCsv = request.SerialNumbersCsv?.Trim() ?? string.Empty;
        WarehouseExpressSerialStagingRecord? stagingRecord = null;
        if (part.RequiresSerialNumberTracking)
        {
            if (!string.IsNullOrWhiteSpace(request.StagingToken))
            {
                stagingRecord = await _dbContext.WarehouseExpressSerialStagingRecords
                    .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.StagingToken == request.StagingToken.Trim() && !s.IsDeleted && !s.IsConsumed, ct);
                if (string.IsNullOrWhiteSpace(serialCsv) && stagingRecord is not null)
                    serialCsv = stagingRecord.SerialNumbersCsv;
            }

            if (string.IsNullOrWhiteSpace(serialCsv))
            {
                var token = $"{now:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..32];
                stagingRecord = new WarehouseExpressSerialStagingRecord
                {
                    CompanyId = companyId,
                    StagingToken = token,
                    WarehouseId = warehouse.Id,
                    PartItemId = part.Id,
                    RequestedQuantity = request.Quantity,
                    SerialNumbersCsv = string.Empty,
                    IsConsumed = false,
                    CreatedAtUtc = now,
                    CreatedBy = normalizedUser
                };
                _dbContext.WarehouseExpressSerialStagingRecords.Add(stagingRecord);
                await _dbContext.SaveChangesAsync(ct);

                return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Success(
                    new WarehouseExpressIssueResultDto(true, token, "Captura de numeros de serie requerida antes de surtir.", null));
            }
        }

        var unitCost = part.AverageUnitCost > 0m ? part.AverageUnitCost : part.LastPurchasePrice;
        if (unitCost <= 0m)
            return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Failure("No es posible generar la salida, producto no cuenta con precio.");

        var skipRequisition = await GetBooleanCompanyParameterAsync(companyId, "NO_GENERA_REQUISICION_EN_SALIDA_EXPRESS", ct);
        var lineTotal = Math.Round(request.Quantity * unitCost, 2, MidpointRounding.AwayFromZero);

        int? requisitionId = null;
        if (!skipRequisition)
        {
            var reqFolio = $"REQ-EXP-{now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..30];
            var requisition = new WarehouseRequisition
            {
                CompanyId = companyId,
                RequisitionFolio = reqFolio,
                WarehouseId = warehouse.Id,
                UnitEconomicNumber = destinationType == "UNIDAD" ? request.DestinationName?.Trim() : null,
                RequestedBy = normalizedUser,
                Priority = "EXPRESS",
                RequisitionStatus = "DISPATCHED",
                TotalEstimatedCost = lineTotal,
                Notes = request.Notes?.Trim() ?? $"Salida express {destinationType}",
                AuthorizedBy = normalizedUser,
                AuthorizationDateUtc = now,
                CreatedAtUtc = now,
                CreatedBy = normalizedUser
            };
            _dbContext.WarehouseRequisitions.Add(requisition);
            await _dbContext.SaveChangesAsync(ct);

            var reqItem = new WarehouseRequisitionItem
            {
                CompanyId = companyId,
                RequisitionId = requisition.Id,
                PartItemId = part.Id,
                PartNumber = part.PartNumber,
                Description = part.Description,
                RequestedQuantity = request.Quantity,
                DispatchedQuantity = request.Quantity,
                UnitCost = unitCost,
                LineTotal = lineTotal,
                ItemStatus = "DISPATCHED",
                CreatedAtUtc = now,
                CreatedBy = normalizedUser
            };
            _dbContext.WarehouseRequisitionItems.Add(reqItem);
            requisitionId = requisition.Id;
        }

        var movFolio = $"MOV-EXP-{now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..30];
        var movement = new WarehouseStockMovement
        {
            CompanyId = companyId,
            MovementFolio = movFolio,
            WarehouseId = warehouse.Id,
            MovementType = "OUT_EXPRESS",
            PartItemId = part.Id,
            PartNumber = part.PartNumber,
            Description = part.Description,
            Quantity = request.Quantity,
            UnitCost = unitCost,
            TotalAmount = lineTotal,
            ReferenceFolio = request.DestinationName?.Trim() ?? destinationType,
            SerialNumber = string.IsNullOrWhiteSpace(serialCsv) ? null : serialCsv,
            RecipientPerson = request.DestinationName?.Trim() ?? string.Empty,
            MovementDateUtc = now,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = now,
            CreatedBy = normalizedUser
        };
        _dbContext.WarehouseStockMovements.Add(movement);

        part.CurrentStock -= request.Quantity;
        part.UpdatedAtUtc = now;
        part.UpdatedBy = normalizedUser;
        await _dbContext.SaveChangesAsync(ct);

        var issueFolio = $"SE-{now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..24];
        var issue = new WarehouseExpressIssueLegacyRecord
        {
            CompanyId = companyId,
            WarehouseId = warehouse.Id,
            PartItemId = part.Id,
            StockMovementId = movement.Id,
            RequisitionId = requisitionId,
            Folio = issueFolio,
            DestinationType = destinationType,
            DestinationEntityId = request.DestinationEntityId,
            DestinationName = request.DestinationName?.Trim() ?? destinationType,
            Quantity = request.Quantity,
            UnitCost = unitCost,
            SerialNumber = serialCsv,
            GeneratesRequisition = !skipRequisition,
            IsConfirmed = false,
            Status = "PENDIENTE",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = now,
            CreatedBy = normalizedUser
        };
        _dbContext.WarehouseExpressIssueLegacyRecords.Add(issue);
        await _dbContext.SaveChangesAsync(ct);

        if (stagingRecord is not null)
        {
            stagingRecord.SerialNumbersCsv = serialCsv;
            stagingRecord.ExpressIssueId = issue.Id;
            stagingRecord.IsConsumed = true;
            stagingRecord.UpdatedAtUtc = now;
            stagingRecord.UpdatedBy = normalizedUser;
            await _dbContext.SaveChangesAsync(ct);
        }

        var dto = MapExpressIssueDto(issue, warehouse.WarehouseName, part.PartNumber, part.Description);
        return Vortex.Common.Results.Result<WarehouseExpressIssueResultDto>.Success(
            new WarehouseExpressIssueResultDto(false, stagingRecord?.StagingToken, $"Salida {issue.Id} Guardada", dto));
    }

    public async Task<Vortex.Common.Results.Result<string>> CancelExpressIssueLegacyAsync(
        int companyId,
        int issueId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Vortex.Common.Results.Result<string>.Failure("Empresa requerida.");

        var issue = await _dbContext.WarehouseExpressIssueLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == issueId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (issue is null)
            return Vortex.Common.Results.Result<string>.Failure($"Salida express #{issueId} no encontrada.");

        if (issue.IsConfirmed)
            return Vortex.Common.Results.Result<string>.Failure("No es posible cancelar una salida ya confirmada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var part = await _dbContext.WarehousePartItems
            .FirstOrDefaultAsync(p => p.Id == issue.PartItemId && p.CompanyId == companyId && !p.IsDeleted, ct);
        if (part is not null)
        {
            part.CurrentStock += issue.Quantity;
            part.UpdatedAtUtc = now;
            part.UpdatedBy = normalizedUser;
        }

        if (issue.StockMovementId.HasValue)
        {
            var mov = await _dbContext.WarehouseStockMovements
                .FirstOrDefaultAsync(m => m.Id == issue.StockMovementId.Value && m.CompanyId == companyId && !m.IsDeleted, ct);
            if (mov is not null)
            {
                mov.IsDeleted = true;
                mov.DeletedAtUtc = now;
                mov.DeletedBy = normalizedUser;
            }
        }

        if (issue.RequisitionId.HasValue)
        {
            var req = await _dbContext.WarehouseRequisitions
                .FirstOrDefaultAsync(r => r.Id == issue.RequisitionId.Value && r.CompanyId == companyId && !r.IsDeleted, ct);
            if (req is not null)
            {
                req.RequisitionStatus = "CANCELLED";
                req.IsDeleted = true;
                req.DeletedAtUtc = now;
                req.DeletedBy = normalizedUser;
            }
        }

        issue.Status = "CANCELADA";
        issue.IsDeleted = true;
        issue.DeletedAtUtc = now;
        issue.DeletedBy = normalizedUser;
        issue.UpdatedAtUtc = now;
        issue.UpdatedBy = normalizedUser;

        await _dbContext.SaveChangesAsync(ct);
        return Vortex.Common.Results.Result<string>.Success($"El registro <b>{issueId}</b> fue Cancelado!.");
    }

    private static WarehouseExpressIssueLegacyDto MapExpressIssueDto(
        WarehouseExpressIssueLegacyRecord r,
        string warehouseName,
        string partNumber,
        string partDescription) => new(
        r.Id,
        r.CompanyId,
        r.WarehouseId,
        warehouseName,
        r.PartItemId,
        partNumber,
        partDescription,
        r.StockMovementId,
        r.RequisitionId,
        r.Folio,
        r.DestinationType,
        r.DestinationEntityId,
        r.DestinationName,
        r.Quantity,
        r.UnitCost,
        Math.Round(r.Quantity * r.UnitCost, 2, MidpointRounding.AwayFromZero),
        r.SerialNumber,
        r.GeneratesRequisition,
        r.IsConfirmed,
        r.ExchangeRateDofApplied,
        r.RecipientId,
        r.RecipientName,
        r.ConfirmedAtUtc,
        r.Status,
        r.Notes,
        r.CreatedAtUtc,
        r.CreatedBy);
}
