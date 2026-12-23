using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public Task<Result<IReadOnlyList<PricingSeriesTypeOptionLegacyDto>>> GetPricingSeriesTypesLegacyAsync(
        int companyId,
        string? typeKey = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<IReadOnlyList<PricingSeriesTypeOptionLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR"));

        string effectiveType = string.IsNullOrWhiteSpace(typeKey) ? "TipoSerie" : typeKey.Trim();
        if (!string.Equals(effectiveType, "TipoSerie", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(Result<IReadOnlyList<PricingSeriesTypeOptionLegacyDto>>.Success(Array.Empty<PricingSeriesTypeOptionLegacyDto>()));

        IReadOnlyList<PricingSeriesTypeOptionLegacyDto> items =
        [
            new("COTIZACION", "PRICING", "COT"),
            new("CONVENIO", "PRICING", "CNV"),
            new("SIMULACION", "PRICING", "SIM")
        ];

        return Task.FromResult(Result<IReadOnlyList<PricingSeriesTypeOptionLegacyDto>>.Success(items));
    }

    public async Task<Result<IReadOnlyList<PricingSeriesCatalogLegacyDto>>> ListPricingSeriesCatalogLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingSeriesCatalogLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _dbContext.PricingSeriesCatalogRecords
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.Status != "ELIMINADO")
            .OrderBy(s => s.SeriesType)
            .ThenBy(s => s.SeriesName)
            .Select(s => MapPricingSeriesDto(s, string.Empty))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PricingSeriesCatalogLegacyDto>>.Success(rows);
    }

    public async Task<Result<PricingSeriesCatalogLegacyDto>> SavePricingSeriesCatalogLegacyAsync(
        int companyId,
        SavePricingSeriesCatalogLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var effectiveRequest = request with
        {
            CompanyId = companyId > 0 ? companyId : request.CompanyId,
            User = string.IsNullOrWhiteSpace(user) ? request.User : user.Trim()
        };

        var validation = await new SavePricingSeriesCatalogLegacyRequestValidator().ValidateAsync(effectiveRequest, cancellationToken);
        if (!validation.IsValid)
            return Result<PricingSeriesCatalogLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        string normalizedSeries = effectiveRequest.SeriesName.Trim().ToUpperInvariant();

        bool duplicateSeries = await _dbContext.PricingSeriesCatalogRecords
            .AsNoTracking()
            .AnyAsync(
                s => s.CompanyId == effectiveRequest.CompanyId &&
                     !s.IsDeleted &&
                     s.Status != "ELIMINADO" &&
                     s.SeriesName == normalizedSeries &&
                     s.Id != effectiveRequest.Id,
                cancellationToken);

        if (duplicateSeries)
            return Result<PricingSeriesCatalogLegacyDto>.Failure(
                "No se puede agregar la serie porque ya existe una serie con ese nombre",
                "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = effectiveRequest.User.Trim();
        PricingSeriesCatalogRecord entity;

        if (effectiveRequest.Id > 0)
        {
            var existing = await _dbContext.PricingSeriesCatalogRecords
                .FirstOrDefaultAsync(s => s.CompanyId == effectiveRequest.CompanyId && s.Id == effectiveRequest.Id && !s.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<PricingSeriesCatalogLegacyDto>.Failure("Serie no encontrada.", "NOT_FOUND");

            ApplyPricingSeriesValues(existing, effectiveRequest, normalizedSeries);
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;
            entity = existing;
        }
        else
        {
            entity = new PricingSeriesCatalogRecord
            {
                CompanyId = effectiveRequest.CompanyId,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            ApplyPricingSeriesValues(entity, effectiveRequest, normalizedSeries);
            _dbContext.PricingSeriesCatalogRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<PricingSeriesCatalogLegacyDto>.Success(MapPricingSeriesDto(entity, "Registrado con éxito"));
    }

    public async Task<Result<string>> DeletePricingSeriesCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son requeridos.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingSeriesCatalogRecords
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted && s.Status != "ELIMINADO", cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Serie no encontrada.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado con exito");
    }

    private static void ApplyPricingSeriesValues(
        PricingSeriesCatalogRecord target,
        SavePricingSeriesCatalogLegacyRequest req,
        string normalizedSeries)
    {
        target.SeriesType = req.SeriesType.Trim();
        target.SubType = req.SubType.Trim();
        target.SeriesName = normalizedSeries;
        target.InitialValue = req.InitialValue;
        target.Status = "ACTIVO";
        target.DocumentType = req.DocumentType.Trim();
        target.OmitInCollectionReports = req.OmitInCollectionReports;
        target.WithoutFiscalStamp = req.WithoutFiscalStamp;
        target.HideInPdf = req.HideInPdf;
        target.ExcludeFromCfdi = req.ExcludeFromCfdi;
        target.NoFiscalVoucherPolicy = req.NoFiscalVoucherPolicy;
        target.RelateSeries = req.RelateSeries;
        target.RelatedSeriesCsv = req.RelatedSeriesCsv.Trim();
    }

    private static PricingSeriesCatalogLegacyDto MapPricingSeriesDto(PricingSeriesCatalogRecord s, string message) =>
        new(
            s.Id,
            s.CompanyId,
            s.SeriesType,
            s.SubType,
            s.SeriesName,
            s.InitialValue,
            s.Status,
            s.DocumentType,
            s.OmitInCollectionReports,
            s.WithoutFiscalStamp,
            s.HideInPdf,
            s.ExcludeFromCfdi,
            s.NoFiscalVoucherPolicy,
            s.RelateSeries,
            s.RelatedSeriesCsv,
            message);
}
