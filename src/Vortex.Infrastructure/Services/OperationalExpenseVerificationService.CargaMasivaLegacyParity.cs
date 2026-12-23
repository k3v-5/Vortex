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

public partial class OperationalExpenseVerificationService
{
    private const long MaxMassUploadBytes = 5L * 1024L * 1024L;

    public async Task<Result<UploadExpenseComplementsMassLegacyResultDto>> UploadExpenseComplementsMassLegacyAsync(
        UploadExpenseComplementsMassLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<UploadExpenseComplementsMassLegacyResultDto>.Failure("Empresa inválida.");
        if (request.ConceptId <= 0)
            return Result<UploadExpenseComplementsMassLegacyResultDto>.Failure("Es necesario seleccionar un Gasto!");
        if (string.IsNullOrWhiteSpace(request.FileName))
            return Result<UploadExpenseComplementsMassLegacyResultDto>.Failure("Por favor seleccione un archivo.");
        if (request.FileSizeBytes <= 0)
            return Result<UploadExpenseComplementsMassLegacyResultDto>.Failure("El archivo seleccionado está vacío.");
        if (request.FileSizeBytes > MaxMassUploadBytes)
            return Result<UploadExpenseComplementsMassLegacyResultDto>.Failure("El archivo es demasiado grande. Tamaño máximo permitido: 5MB.");

        var extension = Path.GetExtension(request.FileName.Trim()).ToLowerInvariant();
        if (extension is not (".xls" or ".xlsx"))
            return Result<UploadExpenseComplementsMassLegacyResultDto>.Failure("Formato de archivo no válido. Solo se permiten archivos Excel (.xlsx, .xls).");

        if (request.Rows is null || request.Rows.Count == 0)
            return Result<UploadExpenseComplementsMassLegacyResultDto>.Failure("Ocurrió un error al momento de leer el archivo.");

        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var batchToken = $"{user.ToUpperInvariant()}{DateTime.UtcNow:ddMMyyHHmmss}";
        var conceptName = string.IsNullOrWhiteSpace(request.ConceptName) ? $"GASTO-{request.ConceptId}" : request.ConceptName.Trim();

        var inserted = new List<ExpenseComplementMassUploadItem>();
        var errors = new List<string>();
        var rowNumber = 1;

        foreach (var row in request.Rows)
        {
            if (row.OperatorId <= 0 || row.AmountMxn <= 0m)
            {
                errors.Add($"Fila {rowNumber}: operador o monto inválido.");
                rowNumber++;
                continue;
            }

            var entity = new ExpenseComplementMassUploadItem
            {
                CompanyId = request.CompanyId,
                BatchToken = batchToken,
                ConceptId = request.ConceptId,
                ConceptName = conceptName,
                OperatorId = row.OperatorId,
                OperatorName = string.IsNullOrWhiteSpace(row.OperatorName) ? $"OP-{row.OperatorId}" : row.OperatorName.Trim(),
                TripId = row.TripId,
                BitacoraFolio = row.BitacoraFolio?.Trim(),
                AmountMxn = row.AmountMxn,
                ExpenseDateUtc = row.ExpenseDateUtc ?? DateTime.UtcNow,
                PaymentMethodName = string.IsNullOrWhiteSpace(row.PaymentMethodName) ? "EFECTIVO" : row.PaymentMethodName.Trim(),
                Observations = row.Observations?.Trim(),
                Status = "PROCESADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            inserted.Add(entity);
            rowNumber++;
        }

        if (inserted.Count > 0)
        {
            _dbContext.ExpenseComplementMassUploadItems.AddRange(inserted);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var dtos = inserted.Select(MapMassUploadDto).ToList();
        return Result<UploadExpenseComplementsMassLegacyResultDto>.Success(new UploadExpenseComplementsMassLegacyResultDto(
            Message: $"Se insertaron {inserted.Count} Gastos.",
            BatchToken: batchToken,
            InsertedCount: inserted.Count,
            Errors: errors,
            Items: dtos));
    }

    public async Task<Result<IReadOnlyList<ExpenseComplementMassUploadItemDto>>> GetExpenseComplementsMassBatchLegacyAsync(
        int companyId,
        string? batchToken = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ExpenseComplementMassUploadItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(batchToken))
        {
            var token = batchToken.Trim();
            query = query.Where(x => x.BatchToken == token);
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(cancellationToken);
        IReadOnlyList<ExpenseComplementMassUploadItemDto> dtos = rows.Select(MapMassUploadDto).ToList();
        return Result<IReadOnlyList<ExpenseComplementMassUploadItemDto>>.Success(dtos);
    }

    public async Task<Result<string>> CancelExpenseComplementsMassBatchLegacyAsync(
        int companyId,
        string batchToken,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(batchToken))
            return Result<string>.Failure("Token de carga requerido.");

        var normalizedToken = batchToken.Trim();
        var items = await _dbContext.ExpenseComplementMassUploadItems
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.BatchToken == normalizedToken)
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
            return Result<string>.Failure("No se encontraron registros para el token indicado.");

        var deletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        foreach (var item in items)
        {
            item.Status = "CANCELADO";
            item.IsDeleted = true;
            item.DeletedAtUtc = now;
            item.DeletedBy = deletedBy;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Gastos eliminados: {normalizedToken}.");
    }

    public async Task<Result<string>> CancelExpenseComplementMassItemLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.ExpenseComplementMassUploadItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item is null)
            return Result<string>.Failure("Registro de carga masiva no encontrado.");

        item.Status = "CANCELADO";
        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success($"Registro: {id} Eliminado.");
    }

    private static ExpenseComplementMassUploadItemDto MapMassUploadDto(ExpenseComplementMassUploadItem e) =>
        new(e.Id, e.CompanyId, e.BatchToken, e.ConceptId, e.ConceptName, e.OperatorId, e.OperatorName,
            e.TripId, e.BitacoraFolio, e.AmountMxn, e.ExpenseDateUtc, e.PaymentMethodName, e.Observations, e.Status);
}
