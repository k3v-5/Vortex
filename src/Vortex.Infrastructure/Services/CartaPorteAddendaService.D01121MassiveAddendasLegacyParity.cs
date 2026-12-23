using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorteAddendaService
{
    public async Task<Result<IReadOnlyList<MassiveAddendaOptionDto>>> ListMassiveAddendaOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MassiveAddendaOptionDto>>.Failure("Empresa requerida.");

        var items = await _context.MassiveAddendaTemplateConfigs
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.AddendaName)
            .Select(x => new MassiveAddendaOptionDto(
                x.Id,
                x.CompanyId,
                x.AddendaCode,
                x.AddendaName,
                x.TemplateFileName,
                x.IsInterfactura,
                x.IsInterfactura || x.Id == 19,
                x.DisplayOrder,
                x.IsDefault))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MassiveAddendaOptionDto>>.Success(items);
    }

    public async Task<Result<MassiveAddendaTemplateMetadataDto>> GetMassiveAddendaTemplateMetadataLegacyAsync(
        int companyId,
        int templateConfigId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MassiveAddendaTemplateMetadataDto>.Failure("Empresa requerida.");

        if (templateConfigId <= 0)
            return Result<MassiveAddendaTemplateMetadataDto>.Failure("Favor de seleccionar una addenda.");

        var config = await _context.MassiveAddendaTemplateConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == templateConfigId && !x.IsDeleted && x.IsActive, ct);

        if (config is null)
            return Result<MassiveAddendaTemplateMetadataDto>.Failure("El Layout mencionado no existe.", "NOT_FOUND");

        var rules = await _context.MassiveAddendaColumnRules
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.TemplateConfigId == config.Id && !r.IsDeleted && r.IsActive)
            .OrderBy(r => r.ColumnOrder)
            .Select(r => new MassiveAddendaColumnRuleDto(
                r.Id,
                r.ColumnLetter,
                r.ColumnHeader,
                r.DataTypeRule,
                r.IsRequired,
                r.ColumnOrder))
            .ToListAsync(ct);

        return Result<MassiveAddendaTemplateMetadataDto>.Success(new MassiveAddendaTemplateMetadataDto(
            config.Id,
            config.AddendaCode,
            config.AddendaName,
            config.TemplateFileName,
            $"~/Layouts/{config.TemplateFileName}.xlsx",
            config.IsInterfactura || config.Id == 19,
            rules));
    }

    public async Task<Result<ProcessMassiveAddendaUploadResponseDto>> ProcessMassiveAddendaUploadLegacyAsync(
        int companyId,
        ProcessMassiveAddendaUploadRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure("Empresa requerida.");
        if (request.TemplateConfigId <= 0)
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure("Favor de seleccionar una addenda.");
        if (request.ClientId <= 0)
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure("Favor de seleccionar un cliente.");

        var config = await _context.MassiveAddendaTemplateConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.TemplateConfigId && !x.IsDeleted && x.IsActive, ct);

        if (config is null)
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure("El Layout mencionado no existe.");

        var columnRules = await _context.MassiveAddendaColumnRules
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.TemplateConfigId == config.Id && !r.IsDeleted && r.IsActive)
            .OrderBy(r => r.ColumnOrder)
            .ToListAsync(ct);

        if (request.ColumnsCount != columnRules.Count)
        {
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure(
                $"El archivo contiene {request.ColumnsCount} columnas, y deben ser solo {columnRules.Count} para este Layout. Descargue el layout y verifique la estructura nuevamente.");
        }

        if (request.Rows is null || request.Rows.Count == 0)
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure("Debe incluir al menos una fila para procesar.");

        var rowResults = ValidateAllLayoutRows(request.Rows, columnRules);
        if (rowResults.Count > 0)
        {
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure(
                $"El Archivo que intenta cargar contiene datos de formato incorrectos. Vea el resultado para más información ({rowResults[0].Message})");
        }

        var duplicateCheck = request.Rows
            .GroupBy(r => (r.FiscalUuid ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicateCheck is not null)
        {
            return Result<ProcessMassiveAddendaUploadResponseDto>.Failure(
                $"LA factura {duplicateCheck.Key} existe mas de una vez en el documento cargado.");
        }

        var normalizedUuids = request.Rows
            .Select(r => (r.FiscalUuid ?? string.Empty).Trim().ToUpperInvariant())
            .ToList();

        var companyInvoices = await _context.Invoices
            .Include(i => i.Timbre)
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && i.Timbre != null && i.Status == "TIMBRADO")
            .ToListAsync(ct);

        var invoiceByUuid = companyInvoices
            .Where(i => i.Timbre is not null && !string.IsNullOrWhiteSpace(i.Timbre.Uuid))
            .GroupBy(i => i.Timbre!.Uuid.Trim().ToUpperInvariant())
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var row in request.Rows)
        {
            string displayUuid = (row.FiscalUuid ?? string.Empty).Trim();
            string uuidKey = displayUuid.ToUpperInvariant();
            if (!invoiceByUuid.TryGetValue(uuidKey, out var invoice))
            {
                return Result<ProcessMassiveAddendaUploadResponseDto>.Failure(
                    $"LA factura {displayUuid} no existe en sistema, favor de verificar que la factura se encuentre en sistema y este timbrada.");
            }

            if (invoice.ClientId != request.ClientId)
            {
                return Result<ProcessMassiveAddendaUploadResponseDto>.Failure(
                    $"LA factura {displayUuid} no pertenece al cliente seleccionado.");
            }
        }

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var execution = new MassiveAddendaBatchExecution
        {
            CompanyId = companyId,
            TemplateConfigId = config.Id,
            ClientId = request.ClientId,
            ExecutedByUser = actor,
            ExecutedAtUtc = DateTime.UtcNow,
            TotalRows = request.Rows.Count,
            AppliedRows = request.Rows.Count,
            Status = "PROCESADO",
            ExecutionMessage = "Actualizado Correctamente",
            CreatedBy = actor
        };

        _context.MassiveAddendaBatchExecutions.Add(execution);
        await _context.SaveChangesAsync(ct);

        var appliedResults = new List<MassiveAddendaRowValidationDto>();
        int idx = 1;
        foreach (var row in request.Rows)
        {
            var uuidKey = (row.FiscalUuid ?? string.Empty).Trim().ToUpperInvariant();
            var invoice = invoiceByUuid[uuidKey];

            _context.MassiveAddendaBatchLineRecords.Add(new MassiveAddendaBatchLineRecord
            {
                CompanyId = companyId,
                BatchExecutionId = execution.Id,
                ClientId = request.ClientId,
                InvoiceId = invoice.Id,
                FiscalUuid = invoice.Timbre!.Uuid,
                Series = invoice.Serie,
                Folio = invoice.Folio,
                LineItemCode = row.LineItemCode?.Trim(),
                BusinessUnit = row.BusinessUnit?.Trim(),
                ContraRecibo = row.ContraRecibo?.Trim(),
                PurchaseOrder = row.PurchaseOrder?.Trim(),
                ValidationStatus = "PROCESADO",
                ValidationMessage = "Addenda aplicada correctamente",
                CreatedBy = actor
            });

            appliedResults.Add(new MassiveAddendaRowValidationDto(idx++, invoice.Timbre.Uuid, "PROCESADO", "Addenda aplicada correctamente"));
        }

        await _context.SaveChangesAsync(ct);

        return Result<ProcessMassiveAddendaUploadResponseDto>.Success(new ProcessMassiveAddendaUploadResponseDto(
            execution.Id,
            execution.TotalRows,
            execution.AppliedRows,
            "Actualizado Correctamente",
            appliedResults));
    }

    public async Task<Result<IReadOnlyList<InterfacturaPendingInvoiceRowDto>>> ListInterfacturaPendingInvoicesLegacyAsync(
        int companyId,
        int clientId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<InterfacturaPendingInvoiceRowDto>>.Failure("Empresa requerida.");
        if (clientId <= 0)
            return Result<IReadOnlyList<InterfacturaPendingInvoiceRowDto>>.Failure("Favor de seleccionar un cliente.");

        var pending = await _context.MassiveAddendaBatchLineRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && l.ClientId == clientId && l.ValidationStatus == "PENDIENTE")
            .OrderBy(l => l.Id)
            .Select(l => new InterfacturaPendingInvoiceRowDto(
                l.Id,
                l.FiscalUuid,
                l.Series,
                l.Folio,
                l.LineItemCode,
                l.BusinessUnit,
                l.ContraRecibo,
                l.PurchaseOrder))
            .ToListAsync(ct);

        return Result<IReadOnlyList<InterfacturaPendingInvoiceRowDto>>.Success(pending);
    }

    private static List<MassiveAddendaRowValidationDto> ValidateAllLayoutRows(
        IReadOnlyList<MassiveAddendaUploadRowRequest> rows,
        IReadOnlyList<MassiveAddendaColumnRule> rules)
    {
        var errors = new List<MassiveAddendaRowValidationDto>();
        for (int r = 0; r < rows.Count; r++)
        {
            int excelRow = r + 2;
            var row = rows[r];
            var cellErrors = new List<string>();

            foreach (var rule in rules)
            {
                string rawValue = string.Empty;
                if (row.Cells is not null && row.Cells.TryGetValue(rule.ColumnLetter, out var cellVal) && cellVal is not null)
                    rawValue = cellVal.Trim();

                string cellError = ValidateSingleLayoutCell(rule, rawValue, excelRow);
                if (!string.IsNullOrEmpty(cellError))
                    cellErrors.Add(cellError);
            }

            if (cellErrors.Count > 0)
                errors.Add(new MassiveAddendaRowValidationDto(excelRow, row.FiscalUuid ?? string.Empty, "ERROR", string.Join(" | ", cellErrors)));
        }

        return errors;
    }

    private static string ValidateSingleLayoutCell(MassiveAddendaColumnRule rule, string cellValue, int excelRow)
    {
        string cellRef = $"{rule.ColumnLetter}{excelRow}";
        if (rule.IsRequired && string.IsNullOrWhiteSpace(cellValue))
            return $"El valor de la celda {cellRef} es obligatorio.";

        if (string.IsNullOrWhiteSpace(cellValue))
            return string.Empty;

        string typeUpper = rule.DataTypeRule.Trim().ToUpperInvariant();
        string reqSuffix = rule.IsRequired ? " El dato es obligatorio." : string.Empty;

        if (typeUpper.StartsWith("TEXTO ENUM", StringComparison.Ordinal))
        {
            int openParen = typeUpper.IndexOf('(');
            int closeParen = typeUpper.LastIndexOf(')');
            if (openParen >= 0 && closeParen > openParen)
            {
                string list = typeUpper.Substring(openParen + 1, closeParen - openParen - 1);
                var allowed = list.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (!allowed.Any(a => string.Equals(a, cellValue, StringComparison.OrdinalIgnoreCase)))
                    return $"El valor de la celda {cellRef} no contiene un texto de la lista ({list})";
            }
            return string.Empty;
        }

        return typeUpper switch
        {
            "NUMERO" when !decimal.TryParse(cellValue, NumberStyles.Any, CultureInfo.InvariantCulture, out _) =>
                $"El valor de la celda {cellRef} no es un tipo de dato numérico.{reqSuffix}",
            "FECHA" when !DateTime.TryParse(cellValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out _) =>
                $"El valor de la celda {cellRef} no es un tipo de dato fecha.{reqSuffix}",
            "POSITIVO" => ValidatePositiveDecimalCell(cellValue, cellRef, reqSuffix),
            "NEGATIVO" => ValidateNegativeDecimalCell(cellValue, cellRef, reqSuffix),
            "ENTERO POSITIVO" => ValidatePositiveIntCell(cellValue, cellRef, reqSuffix),
            "ENTERO NEGATIVO" => ValidateNegativeIntCell(cellValue, cellRef, reqSuffix),
            _ => string.Empty
        };
    }

    private static string ValidatePositiveDecimalCell(string value, string cellRef, string reqSuffix)
    {
        if (!decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsed))
            return $"El valor de la celda {cellRef} no es un tipo de dato numerico y debe ser positivo.{reqSuffix}";
        return parsed < 0m
            ? $"El valor de la celda {cellRef} no es un tipo de dato numerico positivo.{reqSuffix}"
            : string.Empty;
    }

    private static string ValidateNegativeDecimalCell(string value, string cellRef, string reqSuffix)
    {
        if (!decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsed))
            return $"El valor de la celda {cellRef} no es un tipo de dato numerico y debe ser negativo.{reqSuffix}";
        return parsed >= 0m
            ? $"El valor de la celda {cellRef} no es un tipo de dato numerico negativo.{reqSuffix}"
            : string.Empty;
    }

    private static string ValidatePositiveIntCell(string value, string cellRef, string reqSuffix)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
            return $"El valor de la celda {cellRef} no es un tipo de dato entero y debe ser positivo.{reqSuffix}";
        return parsed < 0
            ? $"El valor de la celda {cellRef} no es un tipo de dato entero positivo.{reqSuffix}"
            : string.Empty;
    }

    private static string ValidateNegativeIntCell(string value, string cellRef, string reqSuffix)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
            return $"El valor de la celda {cellRef} no es un tipo de dato entero y debe ser negativo.{reqSuffix}";
        return parsed >= 0
            ? $"El valor de la celda {cellRef} no es un tipo de dato entero negativo.{reqSuffix}"
            : string.Empty;
    }
}
