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

public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<ToolAccessoryReportRowDto>>> QueryToolAccessoryReportLegacyAsync(
        int companyId,
        int? typeId = null,
        int? subTypeId = null,
        int? workerId = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ToolAccessoryReportRowDto>>.Failure("Empresa requerida.");

        var query = from d in _dbContext.ToolAccessoryAssignmentDetails.AsNoTracking()
                    join h in _dbContext.ToolAccessoryAssignmentHeaders.AsNoTracking() on d.HeaderId equals h.Id
                    join t in _dbContext.ToolAccessoryTypeCatalogs.AsNoTracking() on h.TypeId equals t.Id into tg
                    from t in tg.DefaultIfEmpty()
                    join s in _dbContext.ToolAccessorySubTypeCatalogs.AsNoTracking() on h.SubTypeId equals s.Id into sg
                    from s in sg.DefaultIfEmpty()
                    where d.CompanyId == companyId && !d.IsDeleted && d.Status != "ELIMINADO" && !h.IsDeleted
                    select new { d, h, TypeName = t != null ? t.Name : string.Empty, SubTypeName = s != null ? s.Name : string.Empty };

        if (typeId.HasValue && typeId.Value > 0)
            query = query.Where(x => x.h.TypeId == typeId.Value);
        if (subTypeId.HasValue && subTypeId.Value > 0)
            query = query.Where(x => x.h.SubTypeId == subTypeId.Value);
        if (workerId.HasValue && workerId.Value > 0)
            query = query.Where(x => x.d.WorkerId == workerId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            string f = search.Trim().ToUpperInvariant();
            query = query.Where(x => x.d.WorkerName.ToUpper().Contains(f) || x.d.UnitEconomicNumber.ToUpper().Contains(f) || x.h.DestinationText.ToUpper().Contains(f));
        }

        var list = await query.OrderByDescending(x => x.d.Id).ToListAsync(ct);
        var detailIds = list.Select(x => x.d.Id).ToList();
        var prodItems = detailIds.Count == 0
            ? new List<ToolAccessoryAssignmentProductItem>()
            : await _dbContext.ToolAccessoryAssignmentProductItems
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted && detailIds.Contains(p.DetailId))
                .ToListAsync(ct);

        var prodTotals = prodItems
            .GroupBy(p => p.DetailId)
            .ToDictionary(
                g => g.Key,
                g => (Assigned: g.Sum(i => i.AssignedQuantity), Returned: g.Sum(i => i.ReturnedQuantity)));

        var rows = list.Select(x =>
        {
            prodTotals.TryGetValue(x.d.Id, out var sums);
            return new ToolAccessoryReportRowDto(
                x.d.Id,
                x.h.Id,
                x.h.TypeId,
                x.TypeName,
                x.h.SubTypeId,
                x.SubTypeName,
                x.d.WorkerId,
                x.d.WorkerName,
                x.d.UnitId,
                x.d.UnitEconomicNumber,
                x.h.DestinationText,
                sums.Assigned,
                sums.Returned,
                x.d.ResponsibleChangedAtUtc,
                x.d.Status);
        }).ToList();

        return Result<IReadOnlyList<ToolAccessoryReportRowDto>>.Success(rows);
    }

    public async Task<Result<string>> GroupToolAccessoriesLegacyAsync(
        int companyId,
        GroupToolAccessoriesRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        var detailIds = (request.DetailIds ?? Array.Empty<int>()).Where(id => id > 0).Distinct().ToList();
        if (detailIds.Count < 2)
            return Result<string>.Failure("Selecciona al menos 2 asignaciones");
        if (request.TargetWorkerId <= 0)
            return Result<string>.Failure("Debe seleccionar un responsable para agrupar las asignaciones");

        var targetWorker = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.TargetWorkerId && !e.IsDeleted, ct);
        if (targetWorker is null)
            return Result<string>.Failure("Trabajador responsable no encontrado.", "NOT_FOUND");

        var details = await _dbContext.ToolAccessoryAssignmentDetails
            .Where(d => d.CompanyId == companyId && detailIds.Contains(d.Id) && !d.IsDeleted && d.Status != "ELIMINADO")
            .ToListAsync(ct);
        if (details.Count < 2)
            return Result<string>.Failure("Selecciona al menos 2 asignaciones");

        var sourceHeader = await _dbContext.ToolAccessoryAssignmentHeaders
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.CompanyId == companyId && h.Id == details[0].HeaderId && !h.IsDeleted, ct);
        if (sourceHeader is null)
            return Result<string>.Failure("Encabezado origen no encontrado.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var groupedHeader = new ToolAccessoryAssignmentHeader
        {
            CompanyId = companyId,
            TypeId = sourceHeader.TypeId,
            SubTypeId = sourceHeader.SubTypeId,
            DestinationText = $"Agrupación {targetWorker.FullName}",
            Observations = (request.Observations ?? string.Empty).Trim(),
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = normalizedActor,
            UpdatedAtUtc = now,
            UpdatedBy = normalizedActor
        };
        _dbContext.ToolAccessoryAssignmentHeaders.Add(groupedHeader);
        await _dbContext.SaveChangesAsync(ct);

        foreach (var d in details)
        {
            int previousWorkerId = d.WorkerId;
            d.HeaderId = groupedHeader.Id;
            d.WorkerId = targetWorker.Id;
            d.WorkerName = targetWorker.FullName;
            d.ResponsibleChangedAtUtc = now;
            d.UpdatedAtUtc = now;
            d.UpdatedBy = normalizedActor;

            _dbContext.ToolAccessoryResponsibleHistories.Add(new ToolAccessoryResponsibleHistory
            {
                CompanyId = companyId,
                HeaderId = groupedHeader.Id,
                DetailId = d.Id,
                PreviousWorkerId = previousWorkerId,
                NewWorkerId = targetWorker.Id,
                UnitId = d.UnitId,
                OperationType = "AGRUPACION",
                ChangeDateUtc = now,
                Observations = (request.Observations ?? string.Empty).Trim(),
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = normalizedActor
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se agruparon las asignaciones correctamente");
    }

    public async Task<Result<string>> ChangeToolAccessoryResponsibleLegacyAsync(
        int companyId,
        ChangeToolAccessoryResponsibleRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (request.NewWorkerId <= 0)
            return Result<string>.Failure("Debe seleccionar un nuevo responsable");

        var detail = await _dbContext.ToolAccessoryAssignmentDetails
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == request.DetailId && !d.IsDeleted && d.Status != "ELIMINADO", ct);
        if (detail is null)
            return Result<string>.Failure("Asignación no encontrada.", "NOT_FOUND");

        var newWorker = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.NewWorkerId && !e.IsDeleted, ct);
        if (newWorker is null)
            return Result<string>.Failure("Nuevo responsable no encontrado.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        int prevWorkerId = detail.WorkerId;
        detail.WorkerId = newWorker.Id;
        detail.WorkerName = newWorker.FullName;
        detail.ResponsibleChangedAtUtc = now;
        detail.UpdatedAtUtc = now;
        detail.UpdatedBy = normalizedActor;

        _dbContext.ToolAccessoryResponsibleHistories.Add(new ToolAccessoryResponsibleHistory
        {
            CompanyId = companyId,
            HeaderId = detail.HeaderId,
            DetailId = detail.Id,
            PreviousWorkerId = prevWorkerId,
            NewWorkerId = newWorker.Id,
            UnitId = detail.UnitId,
            OperationType = "CAMBIO_RESPONSABLE",
            ChangeDateUtc = now,
            Observations = (request.Observations ?? string.Empty).Trim(),
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = normalizedActor
        });

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Responsable actualizado correctamente");
    }
}
