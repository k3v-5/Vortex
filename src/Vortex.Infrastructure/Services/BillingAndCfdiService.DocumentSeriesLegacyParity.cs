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

public partial class BillingAndCfdiService
{
    private static readonly DocumentFolioSeriesTypeTemplateDto[] SeriesCatalogTemplates =
    [
        new("FACTURA", "CFDI", "INGRESO", true),
        new("NOTACREDITO", "CFDI", "EGRESO", true),
        new("NOTADEBITO", "CFDI", "INGRESO", true),
        new("NOMINA", "COMPLEMENTO", "NOMINA", false),
        new("PAGO", "COMPLEMENTO", "PAGO", false),
        new("CARTAPORTEINGRESO", "CARTAPORTE", "INGRESO", false),
        new("CARTAPORTETRASLADO", "CARTAPORTE", "TRASLADO", false),
    ];

    private static readonly HashSet<string> FiscalStampEligibleTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "FACTURA", "NOTACREDITO", "NOTADEBITO"
    };

    public Task<Result<IReadOnlyList<DocumentFolioSeriesTypeTemplateDto>>> GetDocumentSeriesTemplatesLegacyAsync(
        CancellationToken ct = default)
    {
        IReadOnlyList<DocumentFolioSeriesTypeTemplateDto> list = SeriesCatalogTemplates;
        return Task.FromResult(Result<IReadOnlyList<DocumentFolioSeriesTypeTemplateDto>>.Success(list));
    }

    public async Task<Result<IReadOnlyList<DocumentFolioSeriesLegacyDto>>> ListDocumentSeriesLegacyAsync(
        int companyId,
        string? seriesType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DocumentFolioSeriesLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.DocumentFolioSeries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(seriesType))
        {
            var normalizedType = seriesType.Trim().ToUpperInvariant();
            query = query.Where(s => s.SeriesType == normalizedType);
        }

        var items = await query
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.SeriesType)
            .ThenBy(s => s.SeriesCode)
            .ToListAsync(ct);

        var ids = items.Select(i => i.Id).ToList();
        var logoSeriesIds = await _dbContext.DocumentFolioSeriesLogos
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && l.Status == "ACTIVO" && ids.Contains(l.DocumentFolioSeriesId))
            .Select(l => l.DocumentFolioSeriesId)
            .ToListAsync(ct);

        var hasLogoSet = logoSeriesIds.ToHashSet();
        var dtos = items.Select(s => MapSeriesDto(s, hasLogoSet.Contains(s.Id))).ToList();
        return Result<IReadOnlyList<DocumentFolioSeriesLegacyDto>>.Success(dtos);
    }

    public async Task<Result<DocumentFolioSeriesLegacyDto>> GetDocumentSeriesLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DocumentFolioSeriesLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.DocumentFolioSeries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);

        if (entity == null)
            return Result<DocumentFolioSeriesLegacyDto>.Failure("Serie documental no encontrada.", "NOT_FOUND");

        var hasLogo = await _dbContext.DocumentFolioSeriesLogos
            .IgnoreQueryFilters()
            .AnyAsync(l => l.CompanyId == companyId && l.DocumentFolioSeriesId == entity.Id && !l.IsDeleted && l.Status == "ACTIVO", ct);

        return Result<DocumentFolioSeriesLegacyDto>.Success(MapSeriesDto(entity, hasLogo));
    }

    public async Task<Result<SaveDocumentFolioSeriesLegacyResultDto>> SaveDocumentSeriesLegacyAsync(
        SaveDocumentFolioSeriesLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.SeriesType))
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure("Debes seleccionar un tipo de serie.");

        if (string.IsNullOrWhiteSpace(request.SeriesCode))
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure("Debes ingresar una serie valida.");

        if (request.InitialNumber < 0)
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure("Debes ingresar un valor numerico valido y positivo en Inicial.");

        var seriesType = request.SeriesType.Trim().ToUpperInvariant();
        if (!SeriesCatalogTemplates.Any(t => t.SeriesType == seriesType))
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure($"Tipo de serie inválido: {seriesType}.");

        if (request.DisableFiscalStamp && !FiscalStampEligibleTypes.Contains(seriesType))
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure(
                "La opción No Permitir Timbre Fiscal únicamente aplica para tipos CFDI (FACTURA, NOTACREDITO, NOTADEBITO).");

        var normalizedCode = request.SeriesCode.Trim().ToUpperInvariant();
        var relatedCsv = NormalizeRelatedSeriesCsv(request.RelateSeries, request.RelatedSeriesCsv, out var relError);
        if (relError != null)
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure(relError);

        var duplicateExists = await _dbContext.DocumentFolioSeries
            .IgnoreQueryFilters()
            .AnyAsync(s =>
                s.CompanyId == request.CompanyId &&
                !s.IsDeleted &&
                s.Status == "ACTIVO" &&
                s.SeriesType == seriesType &&
                s.SeriesCode == normalizedCode &&
                s.Id != request.Id, ct);

        if (duplicateExists)
            return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure(
                $"Ya existe la serie {normalizedCode} para el tipo {seriesType}.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var template = SeriesCatalogTemplates.First(t => t.SeriesType == seriesType);
        var documentType = string.IsNullOrWhiteSpace(request.DocumentType) ? template.DefaultDocumentType : request.DocumentType.Trim().ToUpperInvariant();

        DocumentFolioSeries entity;
        if (request.Id > 0)
        {
            var found = await _dbContext.DocumentFolioSeries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.Id == request.Id && !s.IsDeleted, ct);
            if (found == null)
                return Result<SaveDocumentFolioSeriesLegacyResultDto>.Failure($"Serie con ID {request.Id} no encontrada.", "NOT_FOUND");
            entity = found;

            entity.SeriesType = seriesType;
            entity.SeriesCode = normalizedCode;
            entity.InitialNumber = request.InitialNumber;
            entity.CurrentNumber = request.CurrentNumber ?? Math.Max(entity.CurrentNumber, request.InitialNumber);
            entity.FilterType = request.FilterType;
            entity.DocumentType = documentType;
            entity.DisplayOrder = request.DisplayOrder;
            entity.OmitInCollectionReports = request.OmitInCollectionReports;
            entity.HideInPdf = request.HideInPdf;
            entity.DisableFiscalStamp = request.DisableFiscalStamp;
            entity.ExcludeFromCfdi = request.ExcludeFromCfdi;
            entity.SkipFiscalPolicy = request.SkipFiscalPolicy;
            entity.RelateSeries = request.RelateSeries;
            entity.RelatedSeriesCsv = relatedCsv;
            entity.ExternalMaintenanceService = request.ExternalMaintenanceService;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            entity = new DocumentFolioSeries
            {
                CompanyId = request.CompanyId,
                SeriesType = seriesType,
                SeriesCode = normalizedCode,
                InitialNumber = request.InitialNumber,
                CurrentNumber = request.CurrentNumber ?? request.InitialNumber,
                FilterType = request.FilterType,
                DocumentType = documentType,
                DisplayOrder = request.DisplayOrder,
                OmitInCollectionReports = request.OmitInCollectionReports,
                HideInPdf = request.HideInPdf,
                DisableFiscalStamp = request.DisableFiscalStamp,
                ExcludeFromCfdi = request.ExcludeFromCfdi,
                SkipFiscalPolicy = request.SkipFiscalPolicy,
                RelateSeries = request.RelateSeries,
                RelatedSeriesCsv = relatedCsv,
                ExternalMaintenanceService = request.ExternalMaintenanceService,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _dbContext.DocumentFolioSeries.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var hasLogo = await _dbContext.DocumentFolioSeriesLogos
            .IgnoreQueryFilters()
            .AnyAsync(l => l.CompanyId == request.CompanyId && l.DocumentFolioSeriesId == entity.Id && !l.IsDeleted && l.Status == "ACTIVO", ct);

        return Result<SaveDocumentFolioSeriesLegacyResultDto>.Success(
            new SaveDocumentFolioSeriesLegacyResultDto(
                entity.Id,
                "El registro se guardo correctamente.",
                MapSeriesDto(entity, hasLogo)));
    }

    public async Task<Result<string>> DeleteDocumentSeriesLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.DocumentFolioSeries
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Serie documental no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;

        var activeLogos = await _dbContext.DocumentFolioSeriesLogos
            .IgnoreQueryFilters()
            .Where(l => l.CompanyId == companyId && l.DocumentFolioSeriesId == id && !l.IsDeleted)
            .ToListAsync(ct);

        foreach (var logo in activeLogos)
        {
            logo.Status = "ELIMINADO";
            logo.IsDeleted = true;
            logo.DeletedBy = actor;
            logo.DeletedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Serie eliminada correctamente.");
    }

    private static string NormalizeRelatedSeriesCsv(bool relateSeries, string? rawCsv, out string? error)
    {
        error = null;
        if (!relateSeries)
            return string.Empty;

        if (string.IsNullOrWhiteSpace(rawCsv))
        {
            error = "Debes ingresar las series relacionadas.";
            return string.Empty;
        }

        var parts = rawCsv
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => p.ToUpperInvariant())
            .Distinct()
            .ToArray();

        if (parts.Length == 0)
        {
            error = "Debes ingresar las series relacionadas.";
            return string.Empty;
        }

        return string.Join(",", parts);
    }

    private static DocumentFolioSeriesLegacyDto MapSeriesDto(DocumentFolioSeries s, bool hasLogo) => new(
        s.Id,
        s.CompanyId,
        s.SeriesType,
        s.SeriesCode,
        s.InitialNumber,
        s.CurrentNumber,
        s.FilterType,
        s.DocumentType,
        s.DisplayOrder,
        s.OmitInCollectionReports,
        s.HideInPdf,
        s.DisableFiscalStamp,
        s.ExcludeFromCfdi,
        s.SkipFiscalPolicy,
        s.RelateSeries,
        s.RelatedSeriesCsv,
        s.ExternalMaintenanceService,
        s.Status,
        hasLogo,
        s.CreatedAtUtc);
}
