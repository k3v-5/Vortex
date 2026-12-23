using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public static decimal ExtractDynamicChartNumericValue(string? cellValue)
    {
        if (string.IsNullOrEmpty(cellValue))
            return 0m;

        int separatorIndex = cellValue.LastIndexOf("||", StringComparison.Ordinal);
        if (separatorIndex < 0 || separatorIndex >= cellValue.Length - 2)
            return 0m;

        var numericPart = cellValue[(separatorIndex + 2)..];
        var cleanValue = Regex.Replace(numericPart, "<[^>]*>", string.Empty).Trim();
        return decimal.TryParse(cleanValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : 0m;
    }

    public async Task<Result<List<WarehouseRecoveryEntryHistoryLegacyDto>>> ListWarehouseRecoveryEntriesLegacyAsync(
        int companyId,
        int? warehouseId = null,
        string? articleQuery = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<WarehouseRecoveryEntryHistoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WarehouseRecoveryEntryHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (warehouseId is > 0)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        if (!string.IsNullOrWhiteSpace(articleQuery))
        {
            var term = articleQuery.Trim();
            query = query.Where(x => x.ArticleDescription.Contains(term) || x.ProductCode.Contains(term));
        }

        if (startDateUtc.HasValue)
            query = query.Where(x => x.EntryDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.EntryDateUtc <= endDateUtc.Value);

        var rows = await query
            .OrderByDescending(x => x.EntryDateUtc)
            .ThenBy(x => x.ProductCode)
            .ToListAsync(ct);

        return Result<List<WarehouseRecoveryEntryHistoryLegacyDto>>.Success(rows.Select(MapWarehouseRecoveryDto).ToList());
    }

    public async Task<Result<WarehouseRecoveryEntryHistoryLegacyDto>> UpsertWarehouseRecoveryEntryLegacyAsync(
        UpsertWarehouseRecoveryEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWarehouseRecoveryEntryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehouseRecoveryEntryHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        WarehouseRecoveryEntryHistoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.WarehouseRecoveryEntryHistoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<WarehouseRecoveryEntryHistoryLegacyDto>.Failure($"Registro de recuperación #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new WarehouseRecoveryEntryHistoryRecord
            {
                CompanyId = request.CompanyId,
                AuthorizationStatus = "PENDIENTE",
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.WarehouseRecoveryEntryHistoryRecords.Add(entity);
        }

        entity.WarehouseId = request.WarehouseId;
        entity.WarehouseName = request.WarehouseName.Trim();
        entity.ProductCode = request.ProductCode.Trim().ToUpperInvariant();
        entity.ArticleDescription = request.ArticleDescription.Trim();
        entity.EntryDateUtc = request.EntryDateUtc;
        entity.Quantity = decimal.Round(request.Quantity, 4);
        entity.UnitPrice = decimal.Round(request.UnitPrice, 4);
        entity.TotalCost = decimal.Round(entity.Quantity * entity.UnitPrice, 4);
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseRecoveryEntryHistoryLegacyDto>.Success(MapWarehouseRecoveryDto(entity));
    }

    public async Task<Result<WarehouseRecoveryEntryHistoryLegacyDto>> AuthorizeWarehouseRecoveryEntryLegacyAsync(
        AuthorizeWarehouseRecoveryEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.EntryId <= 0)
            return Result<WarehouseRecoveryEntryHistoryLegacyDto>.Failure("CompanyId y EntryId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.WarehouseRecoveryEntryHistoryRecords
            .FirstOrDefaultAsync(x => x.Id == request.EntryId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<WarehouseRecoveryEntryHistoryLegacyDto>.Failure($"Registro de recuperación #{request.EntryId} no encontrado.", "NOT_FOUND");

        if (request.Approve && entity.UnitPrice <= 0m)
            return Result<WarehouseRecoveryEntryHistoryLegacyDto>.Failure(
                "No es posible realizar el ajuste, producto no cuenta con precio.",
                "MISSING_UNIT_PRICE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.AuthorizationStatus = request.Approve ? "ACTIVO" : "CANCELADO";
        entity.AuthorizedBy = actor;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseRecoveryEntryHistoryLegacyDto>.Success(MapWarehouseRecoveryDto(entity));
    }

    public async Task<Result<List<DynamicReportChartConfigLegacyDto>>> ListDynamicReportChartConfigsLegacyAsync(
        int companyId,
        int? reportGeneratorId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<DynamicReportChartConfigLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.DynamicReportChartConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (reportGeneratorId is > 0)
            query = query.Where(x => x.ReportGeneratorId == reportGeneratorId.Value);

        var rows = await query.OrderBy(x => x.ChartTitle).ToListAsync(ct);
        return Result<List<DynamicReportChartConfigLegacyDto>>.Success(rows.Select(MapDynamicChartDto).ToList());
    }

    public async Task<Result<DynamicReportChartConfigLegacyDto>> SaveDynamicReportChartConfigLegacyAsync(
        SaveDynamicReportChartConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveDynamicReportChartConfigLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DynamicReportChartConfigLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        DynamicReportChartConfigRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.DynamicReportChartConfigRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<DynamicReportChartConfigLegacyDto>.Failure($"Configuración de gráfica #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new DynamicReportChartConfigRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.DynamicReportChartConfigRecords.Add(entity);
        }

        entity.ReportGeneratorId = request.ReportGeneratorId;
        entity.ChartTitle = request.ChartTitle.Trim();
        entity.ChartType = request.ChartType.Trim().ToUpperInvariant();
        entity.Dimension = request.Dimension.Trim().ToUpperInvariant();
        entity.XAxisColumns = request.XAxisColumns.Trim();
        entity.YAxisColumns = request.YAxisColumns.Trim();
        entity.JsonData = string.IsNullOrWhiteSpace(request.JsonData) ? "[]" : request.JsonData.Trim();
        entity.OwnerUserId = request.OwnerUserId;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<DynamicReportChartConfigLegacyDto>.Success(MapDynamicChartDto(entity));
    }

    public async Task<Result<bool>> DeleteDynamicReportChartConfigLegacyAsync(
        int companyId,
        int chartConfigId,
        int ownerUserId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || chartConfigId <= 0)
            return Result<bool>.Failure("CompanyId y ChartConfigId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.DynamicReportChartConfigRecords
            .FirstOrDefaultAsync(x => x.Id == chartConfigId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<bool>.Failure($"Configuración de gráfica #{chartConfigId} no encontrada.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = ownerUserId > 0 ? $"USER_{ownerUserId}" : "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static WarehouseRecoveryEntryHistoryLegacyDto MapWarehouseRecoveryDto(WarehouseRecoveryEntryHistoryRecord r) => new(
        r.Id, r.CompanyId, r.WarehouseId, r.WarehouseName, r.ProductCode, r.ArticleDescription,
        r.EntryDateUtc, r.Quantity, r.UnitPrice, r.TotalCost, r.AuthorizationStatus, r.AuthorizedBy);

    private static DynamicReportChartConfigLegacyDto MapDynamicChartDto(DynamicReportChartConfigRecord r) => new(
        r.Id, r.CompanyId, r.ReportGeneratorId, r.ChartTitle, r.ChartType, r.Dimension,
        r.XAxisColumns, r.YAxisColumns, r.JsonData, r.OwnerUserId);
}
