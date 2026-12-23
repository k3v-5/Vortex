using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<IReadOnlyList<CatalogLayoutDownloadItemDto>>> GetCatalogLayoutDownloadsAsync(int companyId)
    {

        var list = await _context.GenericLayoutMasters
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => new CatalogLayoutDownloadItemDto(
                x.Id,
                x.Name,
                x.SampleDownloadPath ?? string.Empty,
                x.StoredProcedureKey ?? x.LayoutCode,
                x.IsActive))
            .ToListAsync();

        return Result<IReadOnlyList<CatalogLayoutDownloadItemDto>>.Success(list);
    }

    public async Task<Result<CatalogLayoutExecutionResultDto>> ExecuteCatalogLayoutUploadAsync(
        ExecuteCatalogLayoutRequest request,
        int companyId)
    {
        if (request.Rows == null || request.Rows.Count == 0)
            return Result<CatalogLayoutExecutionResultDto>.Failure(
                "Ocurrio un error al subir el layout, por favor contacte a soporte.");

        var query = _context.GenericLayoutMasters
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IsActive && !x.IsDeleted);

        GenericLayoutMaster? layout = null;
        if (request.LayoutId.HasValue && request.LayoutId.Value > 0)
        {
            layout = await query.FirstOrDefaultAsync(x => x.Id == request.LayoutId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(request.StoredProcedureKey))
        {
            var key = request.StoredProcedureKey.Trim();
            layout = await query.FirstOrDefaultAsync(x => x.StoredProcedureKey == key || x.LayoutCode == key);
        }
        else if (!string.IsNullOrWhiteSpace(request.LayoutName))
        {
            var name = request.LayoutName.Trim();
            layout = await query.FirstOrDefaultAsync(x => x.Name == name || x.LayoutCode == name);
        }

        if (layout == null)
            return Result<CatalogLayoutExecutionResultDto>.Failure(
                "Ocurrio un error al subir el layout, por favor contacte a soporte.");

        var executionResult = await ExecuteGenericLayoutUploadAsync(
            new ExecuteGenericLayoutUploadRequest(
                layout.Id,
                layout.Name,
                layout.Category,
                1,
                request.Rows,
                request.UploadedBy),
            companyId);

        if (!executionResult.IsSuccess)
            return Result<CatalogLayoutExecutionResultDto>.Failure(executionResult.Error ?? "Error al procesar layout.");

        var imported = executionResult.Value!.AcceptedRowsCount;
        if (imported <= 0)
            return Result<CatalogLayoutExecutionResultDto>.Failure(executionResult.Value.Message);

        return Result<CatalogLayoutExecutionResultDto>.Success(
            new CatalogLayoutExecutionResultDto(
                imported,
                $"Se guardaron {imported}",
                null,
                imported));
    }
}
