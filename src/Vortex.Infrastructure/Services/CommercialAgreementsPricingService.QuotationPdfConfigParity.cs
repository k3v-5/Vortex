using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<QuotationPdfTermsLegacyDto>> GetQuotationPdfTermsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<QuotationPdfTermsLegacyDto>.Failure("Empresa requerida.");

        var item = await _dbContext.QuotationPdfTemplateConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        return Result<QuotationPdfTermsLegacyDto>.Success(new QuotationPdfTermsLegacyDto(
            item?.Id ?? 0,
            companyId,
            item?.TermsAndConditions ?? string.Empty,
            string.Empty));
    }

    public async Task<Result<QuotationPdfTermsLegacyDto>> SaveQuotationPdfTermsLegacyAsync(
        int companyId,
        SaveQuotationPdfTermsLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<QuotationPdfTermsLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrEmpty(request.TerminosYCondiciones))
            return Result<QuotationPdfTermsLegacyDto>.Failure("Para guardar, el campo de terminos y condiciones no debe estár vacío.");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var item = await _dbContext.QuotationPdfTemplateConfigurations
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item == null)
        {
            item = new QuotationPdfTemplateConfiguration
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.QuotationPdfTemplateConfigurations.Add(item);
        }

        item.TermsAndConditions = request.TerminosYCondiciones;
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<QuotationPdfTermsLegacyDto>.Success(new QuotationPdfTermsLegacyDto(
            item.Id,
            item.CompanyId,
            item.TermsAndConditions,
            "Guardado correctamente."));
    }

    public async Task<Result<List<QuotationPdfTrailerCostLegacyDto>>> GetQuotationTrailerCostsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<List<QuotationPdfTrailerCostLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.QuotationPdfTrailerCostConfigs
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Id)
            .Select(x => new QuotationPdfTrailerCostLegacyDto(
                x.Id,
                x.CompanyId,
                x.ApplicableAccessorials,
                x.Description,
                x.ThreePointFiveTonRate,
                x.RabonRate,
                x.Platform53Rate,
                string.Empty))
            .ToListAsync(cancellationToken);

        return Result<List<QuotationPdfTrailerCostLegacyDto>>.Success(items);
    }

    public async Task<Result<QuotationPdfTrailerCostLegacyDto>> GetQuotationTrailerCostByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("Ocurrió un erro al obtener la información de la configuarción, intente de nuevo más tarde o contacte a soporte, por favor.");

        var item = await _dbContext.QuotationPdfTrailerCostConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("Ocurrió un erro al obtener la información de la configuarción, intente de nuevo más tarde o contacte a soporte, por favor.");

        return Result<QuotationPdfTrailerCostLegacyDto>.Success(new QuotationPdfTrailerCostLegacyDto(
            item.Id,
            item.CompanyId,
            item.ApplicableAccessorials,
            item.Description,
            item.ThreePointFiveTonRate,
            item.RabonRate,
            item.Platform53Rate,
            string.Empty));
    }

    public async Task<Result<QuotationPdfTrailerCostLegacyDto>> SaveQuotationTrailerCostLegacyAsync(
        int companyId,
        SaveQuotationPdfTrailerCostLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrEmpty(request.AccesorialesAplicables))
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("El campo <b>Accesoriales Aplicables</b> es requerido");

        if (string.IsNullOrEmpty(request.Descripcion))
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("El campo <b>Descripción</b> es requerido");

        if (request.TresToneladasYMedia <= 0)
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("El campo <b>3.5 TON</b> es requerido");

        if (request.Rabon <= 0)
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("El campo <b>RABÓN</b> es requerido");

        if (request.Plataforma <= 0)
            return Result<QuotationPdfTrailerCostLegacyDto>.Failure("El campo <b>CAJA 53/PLATAFORMA</b> es requerido");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        QuotationPdfTrailerCostConfig entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.QuotationPdfTrailerCostConfigs
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<QuotationPdfTrailerCostLegacyDto>.Failure("Ocurrió un error al intentar guardar la configuración, intente de nuevo más tarde o contacte a soporte, por favor.");

            entity = existing;
        }
        else
        {
            entity = new QuotationPdfTrailerCostConfig
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.QuotationPdfTrailerCostConfigs.Add(entity);
        }

        entity.ApplicableAccessorials = request.AccesorialesAplicables.Trim();
        entity.Description = request.Descripcion.Trim();
        entity.ThreePointFiveTonRate = request.TresToneladasYMedia;
        entity.RabonRate = request.Rabon;
        entity.Platform53Rate = request.Plataforma;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<QuotationPdfTrailerCostLegacyDto>.Success(new QuotationPdfTrailerCostLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ApplicableAccessorials,
            entity.Description,
            entity.ThreePointFiveTonRate,
            entity.RabonRate,
            entity.Platform53Rate,
            "Guardado correctamente."));
    }

    public async Task<Result<string>> DeleteQuotationTrailerCostLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Ocurrió un erro al intentar eliminar la configuarción, intente de nuevo más tarde o contacte a soporte, por favor.");

        var entity = await _dbContext.QuotationPdfTrailerCostConfigs
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Ocurrió un erro al intentar eliminar la configuarción, intente de nuevo más tarde o contacte a soporte, por favor.");

        entity.IsDeleted = true;
        entity.Status = "CANCELADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Configuración eliminada correctamente.");
    }
}
