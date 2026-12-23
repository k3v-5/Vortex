using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<StagedImssConfrontaPreviewDto>> StageImssConfrontaExcelAsync(
        StageImssConfrontaExcelRequest request,
        int companyId)
    {
        if (request.Rows == null || request.Rows.Count == 0)
            return Result<StagedImssConfrontaPreviewDto>.Failure("Ocurrio un error al intentar leer el archivo.");

        var uploader = string.IsNullOrWhiteSpace(request.UploadedBy) ? "SYSTEM" : request.UploadedBy.Trim();
        var token = string.IsNullOrWhiteSpace(request.Token) ? Guid.NewGuid().ToString("N") : request.Token.Trim();
        var batchType = request.LayoutType == 4 ? $"SUA_{request.PeriodKind}" : $"LAYOUT_{request.LayoutType}_{request.PeriodKind}";

        var batch = new ImssConfrontaBatch
        {
            CompanyId = companyId,
            BatchFolio = token,
            FiscalYear = request.FiscalYear,
            FiscalMonth = request.PeriodNumber,
            BatchType = batchType,
            SourceFileName = string.IsNullOrWhiteSpace(request.SourceFileName) ? $"confronta_{token}.xlsx" : $"{request.SourceFileName} ({uploader})",
            TotalRecordsProcessed = request.Rows.Count,
            DiscrepanciesCount = request.Rows.Count(r => r.HasWorkerError || string.IsNullOrWhiteSpace(r.SocialSecurityNumber) || string.IsNullOrWhiteSpace(r.EmployeeFullName)),
            TotalErpSbcSumMxn = request.Rows.Sum(r => r.ErpValue),
            TotalImssSbcSumMxn = request.Rows.Sum(r => r.ImssValue),
            TotalVarianceMxn = request.Rows.Sum(r => Math.Abs(r.ErpValue - r.ImssValue)),
            Status = "PRE_CARGA",
            ProcessedBy = uploader,
            ProcessedDateUtc = DateTime.UtcNow,
            SummaryNotes = $"Layout {request.LayoutType} {request.PeriodKind} {request.PeriodNumber}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = uploader
        };

        _context.ImssConfrontaBatches.Add(batch);
        await _context.SaveChangesAsync();

        var details = new List<ImssConfrontaDiscrepancy>();
        var idx = 1;
        foreach (var row in request.Rows)
        {
            var isErr = row.HasWorkerError || string.IsNullOrWhiteSpace(row.SocialSecurityNumber) || string.IsNullOrWhiteSpace(row.EmployeeFullName);
            details.Add(new ImssConfrontaDiscrepancy
            {
                CompanyId = companyId,
                BatchId = batch.Id,
                DiscrepancyFolio = $"{token}-{idx:D4}",
                EmployeeNumber = row.EmployeeNumber ?? string.Empty,
                SocialSecurityNumber = row.SocialSecurityNumber ?? string.Empty,
                Curp = row.Curp ?? string.Empty,
                EmployeeFullName = row.EmployeeFullName ?? string.Empty,
                DiscrepancyType = isErr ? "ERRONEOUS_WORKER" : "VALID_ROW",
                ErpValue = row.ErpValue,
                ImssValue = row.ImssValue,
                VarianceAmount = Math.Abs(row.ErpValue - row.ImssValue),
                Severity = isErr ? "HIGH" : "LOW",
                Status = isErr ? "ERROR" : "STAGED",
                ResolutionNotes = row.ErrorMessage ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = uploader
            });
            idx++;
        }

        _context.ImssConfrontaDiscrepancies.AddRange(details);
        await _context.SaveChangesAsync();

        return Result<StagedImssConfrontaPreviewDto>.Success(BuildPreviewDto(batch, details));
    }

    public async Task<Result<StagedImssConfrontaPreviewDto>> GetStagedImssConfrontaPreviewAsync(string token, int companyId)
    {
        var batch = await _context.ImssConfrontaBatches
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.BatchFolio == token && !b.IsDeleted);

        if (batch == null)
            return Result<StagedImssConfrontaPreviewDto>.Failure("No se encontró el lote de confronta solicitado.");

        var rows = await _context.ImssConfrontaDiscrepancies
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.BatchId == batch.Id && !d.IsDeleted)
            .OrderBy(d => d.Id)
            .ToListAsync();

        return Result<StagedImssConfrontaPreviewDto>.Success(BuildPreviewDto(batch, rows));
    }

    public async Task<Result<ConfirmStagedImssConfrontaResultDto>> ConfirmStagedImssConfrontaAsync(string token, int companyId, string user)
    {
        var batch = await _context.ImssConfrontaBatches
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.BatchFolio == token && !b.IsDeleted);

        if (batch == null)
            return Result<ConfirmStagedImssConfrontaResultDto>.Failure("No se encontró la carga de confronta por confirmar.");

        var rows = await _context.ImssConfrontaDiscrepancies
            .Where(d => d.CompanyId == companyId && d.BatchId == batch.Id && !d.IsDeleted)
            .ToListAsync();

        var hasInvalidWorkers = rows.Any(r =>
            r.DiscrepancyType == "ERRONEOUS_WORKER" ||
            string.IsNullOrWhiteSpace(r.SocialSecurityNumber) ||
            string.IsNullOrWhiteSpace(r.EmployeeFullName));

        if (hasInvalidWorkers)
            return Result<ConfirmStagedImssConfrontaResultDto>.Failure(
                "No puedes guardar la informacion porque tienes trabajadores con información erronea en NSS o Nombre.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        batch.Status = "PROCESSED";
        batch.UpdatedAtUtc = DateTime.UtcNow;
        batch.UpdatedBy = performer;

        foreach (var r in rows)
        {
            r.Status = "CONFIRMED";
            r.UpdatedAtUtc = DateTime.UtcNow;
            r.UpdatedBy = performer;
        }

        await _context.SaveChangesAsync();
        return Result<ConfirmStagedImssConfrontaResultDto>.Success(
            new ConfirmStagedImssConfrontaResultDto(batch.Id, batch.BatchFolio, rows.Count, $"Se guardaron {rows.Count} registros para la confronta."));
    }

    public async Task<Result<string>> DeleteStagedImssConfrontaAsync(string token, int companyId, string user)
    {
        var batch = await _context.ImssConfrontaBatches
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.BatchFolio == token && !b.IsDeleted);

        if (batch == null)
            return Result<string>.Failure("No se encontró el lote de confronta a eliminar.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var rows = await _context.ImssConfrontaDiscrepancies
            .Where(d => d.CompanyId == companyId && d.BatchId == batch.Id && !d.IsDeleted)
            .ToListAsync();

        batch.IsDeleted = true;
        batch.DeletedAtUtc = DateTime.UtcNow;
        batch.DeletedBy = performer;

        foreach (var r in rows)
        {
            r.IsDeleted = true;
            r.DeletedAtUtc = DateTime.UtcNow;
            r.DeletedBy = performer;
        }

        await _context.SaveChangesAsync();
        return Result<string>.Success("Se eliminó la carga de excel");
    }

    public async Task<Result<GenericLayoutUploadResultDto>> ExecuteGenericLayoutUploadAsync(
        ExecuteGenericLayoutUploadRequest request,
        int companyId)
    {
        if ((!request.LayoutId.HasValue || request.LayoutId.Value <= 0) &&
            string.IsNullOrWhiteSpace(request.LayoutName) &&
            string.IsNullOrWhiteSpace(request.LayoutCategory))
        {
            return Result<GenericLayoutUploadResultDto>.Failure("Nombre de Layout es requerido");
        }

        var layoutQuery = _context.GenericLayoutMasters
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.IsActive && !l.IsDeleted);

        GenericLayoutMaster? layout = null;
        if (request.LayoutId.HasValue && request.LayoutId.Value > 0)
            layout = await layoutQuery.FirstOrDefaultAsync(l => l.Id == request.LayoutId.Value);
        else if (!string.IsNullOrWhiteSpace(request.LayoutName))
        {
            var name = request.LayoutName.Trim();
            layout = await layoutQuery.FirstOrDefaultAsync(l => l.Name == name || l.LayoutCode == name);
        }
        else if (!string.IsNullOrWhiteSpace(request.LayoutCategory))
        {
            var cat = request.LayoutCategory.Trim();
            layout = await layoutQuery.FirstOrDefaultAsync(l => l.Category == cat);
        }

        if (layout == null)
            return Result<GenericLayoutUploadResultDto>.Failure("El Layout mencionado no existe.");

        var mappings = await _context.GenericLayoutFieldMappings
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && m.LayoutMasterId == layout.Id && !m.IsDeleted)
            .OrderBy(m => m.ColumnIndex)
            .ToListAsync();

        if (request.Rows == null || request.Rows.Count == 0)
            return Result<GenericLayoutUploadResultDto>.Failure("Ocurrio un error al subir el archivo.");

        var errors = new List<string>();
        for (int i = 0; i < request.Rows.Count; i++)
        {
            var row = request.Rows[i];
            if (mappings.Count > 0 && row.Count != mappings.Count)
            {
                return Result<GenericLayoutUploadResultDto>.Failure(
                    $"El archivo contiene {row.Count} columnas, y deben ser solo {mappings.Count} para este Layout. Descargue el layout y verifique la estructura nuevamente.");
            }

            for (int j = 0; j < mappings.Count; j++)
            {
                var cellMsg = ValidateGenericCell(mappings[j], row[j] ?? string.Empty, i + 1);
                if (!string.IsNullOrEmpty(cellMsg))
                    errors.Add(cellMsg);
            }
        }

        if (errors.Count > 0)
        {
            return Result<GenericLayoutUploadResultDto>.Failure(
                "El Archivo que intenta cargar contiene datos de formato incorrectos. Vea el resultado para más información: " +
                string.Join(" | ", errors.Take(5)));
        }

        return Result<GenericLayoutUploadResultDto>.Success(new GenericLayoutUploadResultDto(
            layout.Id,
            layout.Name,
            request.Rows.Count,
            0,
            Array.Empty<string>(),
            $"Se procesaron {request.Rows.Count} registros en el layout {layout.Name}."));
    }

    private static string? ValidateGenericCell(GenericLayoutFieldMapping field, string rawValue, int rowNumber)
    {
        var value = rawValue.Trim();
        var colLabel = $"{field.FieldName}{rowNumber}";

        if (field.IsRequired && string.IsNullOrEmpty(value))
            return $"El valor de la celda {colLabel} es obligatorio.";

        if (string.IsNullOrEmpty(value))
            return null;

        var typeUpper = (field.DataType ?? "TEXTO").Trim().ToUpperInvariant();
        if (typeUpper.Contains("TEXTO ENUM"))
        {
            var parts = typeUpper.Split('(');
            if (parts.Length == 2)
            {
                var rawList = parts[1].Replace(")", "");
                var allowed = rawList.Split(',').Select(x => x.Trim()).ToList();
                if (!allowed.Any(a => string.Equals(a, value, StringComparison.OrdinalIgnoreCase)))
                    return $"El valor de la celda {colLabel} no contiene un texto de la lista ({rawList})";
            }
            return null;
        }

        return typeUpper switch
        {
            "NUMERO" => decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out _)
                ? null : $"El valor de la celda {colLabel} no es un tipo de dato numérico.",
            "FECHA" => DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
                ? null : $"El valor de la celda {colLabel} no es un tipo de dato fecha.",
            "POSITIVO" => !decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var pos)
                ? $"El valor de la celda {colLabel} no es un tipo de dato numerico y debe ser positivo."
                : (pos < 0m ? $"El valor de la celda {colLabel} no es un tipo de dato numerico positivo." : null),
            "NEGATIVO" => !decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var neg)
                ? $"El valor de la celda {colLabel} no es un tipo de dato numerico y debe ser negativo."
                : (!(neg < 0m) ? $"El valor de la celda {colLabel} no es un tipo de dato numerico negativo." : null),
            "ENTERO POSITIVO" => !int.TryParse(value, out var ipos)
                ? $"El valor de la celda {colLabel} no es un tipo de dato entero y debe ser positivo."
                : (ipos < 0 ? $"El valor de la celda {colLabel} no es un tipo de dato entero positivo." : null),
            "ENTERO NEGATIVO" => !int.TryParse(value, out var ineg)
                ? $"El valor de la celda {colLabel} no es un tipo de dato entero y debe ser negativo."
                : (!(ineg < 0) ? $"El valor de la celda {colLabel} no es un tipo de dato entero negativo." : null),
            _ => null
        };
    }

    private static StagedImssConfrontaPreviewDto BuildPreviewDto(ImssConfrontaBatch batch, List<ImssConfrontaDiscrepancy> rows)
    {
        var mapped = rows.Select(d => new ImssConfrontaDiscrepancyDto(
            d.Id, d.CompanyId, d.BatchId, d.DiscrepancyFolio, d.EmployeeNumber,
            d.SocialSecurityNumber, d.Curp, d.EmployeeFullName, d.DiscrepancyType,
            d.ErpValue, d.ImssValue, d.VarianceAmount, d.Severity, d.Status,
            d.ResolutionNotes, d.ResolvedBy, d.ResolvedAtUtc)).ToList();

        var errRows = mapped.Where(r => r.DiscrepancyType == "ERRONEOUS_WORKER" || r.Status == "ERROR").ToList();
        var okRows = mapped.Where(r => r.DiscrepancyType != "ERRONEOUS_WORKER" && r.Status != "ERROR").ToList();

        return new StagedImssConfrontaPreviewDto(
            batch.Id, batch.BatchFolio, batch.Status, mapped.Count, okRows.Count, errRows.Count, okRows, errRows);
    }
}
