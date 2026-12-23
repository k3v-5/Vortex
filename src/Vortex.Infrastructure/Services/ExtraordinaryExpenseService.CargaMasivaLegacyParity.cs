using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseService
{
    public async Task<Result<UploadExtraordinaryExpensesMassLegacyResultDto>> UploadExtraordinaryExpensesMassLegacyAsync(
        UploadExtraordinaryExpensesMassLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UploadExtraordinaryExpensesMassLegacyResultDto>.Failure("Empresa inválida.");
        if (string.IsNullOrWhiteSpace(request.FileName))
            return Result<UploadExtraordinaryExpensesMassLegacyResultDto>.Failure("Seleccione el Archivo de Carga");

        var extension = Path.GetExtension(request.FileName.Trim()).ToLowerInvariant();
        if (extension is not (".xls" or ".xlsx"))
            return Result<UploadExtraordinaryExpensesMassLegacyResultDto>.Failure("Archivo Invalido");

        if (request.ConceptId <= 0)
            return Result<UploadExtraordinaryExpensesMassLegacyResultDto>.Failure("Antes de Guardar los gastos hay que Seleccionar un Concepto ");

        if (request.Rows is null || request.Rows.Count == 0)
            return Result<UploadExtraordinaryExpensesMassLegacyResultDto>.Failure("El archivo no contiene registros para procesar.");

        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var token = $"{user.ToUpperInvariant()}{DateTime.UtcNow:ddMMyyHHmmss}";
        var conceptName = string.IsNullOrWhiteSpace(request.ConceptName) ? $"CONCEPTO-{request.ConceptId}" : request.ConceptName.Trim();
        var expenseType = string.IsNullOrWhiteSpace(request.ExpenseType) ? "GENERAL" : request.ExpenseType.Trim().ToUpperInvariant();

        var items = new List<ExtraordinaryExpenseMassUploadItem>();
        foreach (var row in request.Rows)
        {
            if (row.OperatorId <= 0 || row.AmountMxn <= 0m)
                continue;

            items.Add(new ExtraordinaryExpenseMassUploadItem
            {
                CompanyId = request.CompanyId,
                BatchToken = token,
                ConceptId = request.ConceptId,
                ConceptName = conceptName,
                ExpenseType = expenseType,
                OperatorId = row.OperatorId,
                OperatorName = string.IsNullOrWhiteSpace(row.OperatorName) ? $"OP-{row.OperatorId}" : row.OperatorName.Trim(),
                AmountMxn = row.AmountMxn,
                ExpenseDateUtc = row.ExpenseDateUtc ?? DateTime.UtcNow,
                Observations = row.Observations?.Trim(),
                GenerateReceipt = request.GenerateReceipt,
                BatchLabel = request.BatchLabel?.Trim(),
                Status = "PROCESADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            });
        }

        if (items.Count == 0)
            return Result<UploadExtraordinaryExpensesMassLegacyResultDto>.Failure("No existen filas válidas con operador y monto mayor a cero.");

        _dbContext.ExtraordinaryExpenseMassUploadItems.AddRange(items);
        await _dbContext.SaveChangesAsync(ct);

        var dtos = items.Select(MapExtraordinaryMassDto).ToList();
        return Result<UploadExtraordinaryExpensesMassLegacyResultDto>.Success(new UploadExtraordinaryExpensesMassLegacyResultDto(
            Message: "Datos Agregados",
            BatchToken: token,
            InsertedCount: items.Count,
            Items: dtos));
    }

    public async Task<Result<IReadOnlyList<ExtraordinaryExpenseMassItemDto>>> GetExtraordinaryExpenseMassBatchLegacyAsync(
        int companyId,
        string? batchToken = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.ExtraordinaryExpenseMassUploadItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(batchToken))
        {
            var token = batchToken.Trim();
            query = query.Where(x => x.BatchToken == token);
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        IReadOnlyList<ExtraordinaryExpenseMassItemDto> dtos = rows.Select(MapExtraordinaryMassDto).ToList();
        return Result<IReadOnlyList<ExtraordinaryExpenseMassItemDto>>.Success(dtos);
    }

    public async Task<Result<string>> DeleteExtraordinaryExpenseMassBatchLegacyAsync(
        int companyId,
        string batchToken,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(batchToken))
            return Result<string>.Failure("Token de carga requerido.");

        var token = batchToken.Trim();
        var items = await _dbContext.ExtraordinaryExpenseMassUploadItems
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.BatchToken == token)
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<string>.Failure("No se encontró carga masiva para el token indicado.");

        var deletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        foreach (var item in items)
        {
            item.Status = "CANCELADO";
            item.IsDeleted = true;
            item.DeletedAtUtc = now;
            item.DeletedBy = deletedBy;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Carga eliminada: {token}");
    }

    public async Task<Result<string>> DeleteExtraordinaryExpenseMassItemLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var item = await _dbContext.ExtraordinaryExpenseMassUploadItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item is null)
            return Result<string>.Failure("Registro de gasto extraordinario no encontrado.");

        item.Status = "CANCELADO";
        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Registro: {id} Eliminado");
    }

    private static ExtraordinaryExpenseMassItemDto MapExtraordinaryMassDto(ExtraordinaryExpenseMassUploadItem e) =>
        new(e.Id, e.CompanyId, e.BatchToken, e.ConceptId, e.ConceptName, e.ExpenseType, e.OperatorId,
            e.OperatorName, e.AmountMxn, e.ExpenseDateUtc, e.Observations, e.GenerateReceipt, e.BatchLabel, e.Status);
}
