using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightCommercialService
{
    public async Task<Result<ProductCodeSequenceConfigDto>> GetProductCodeSequenceConfigAsync(
        string tipo = "CODIGO",
        CancellationToken cancellationToken = default)
    {
        var normalizedType = string.IsNullOrWhiteSpace(tipo) ? "CODIGO" : tipo.Trim().ToUpperInvariant();
        var item = await _dbContext.ProductCodeSequenceConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == CurrentCompanyId && x.CodeType == normalizedType && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<ProductCodeSequenceConfigDto>.Failure("Configuración no encontrada.");

        return Result<ProductCodeSequenceConfigDto>.Success(new ProductCodeSequenceConfigDto(
            item.Id,
            item.CompanyId,
            item.CodeType,
            item.PrefixSeries,
            item.PadWithZeros,
            item.DigitCount,
            item.InitialValue,
            item.DynamicWordId,
            string.Empty
        ));
    }

    public async Task<Result<ProductCodeSequenceConfigDto>> SaveProductCodeSequenceConfigAsync(
        SaveProductCodeConfigRequest request,
        CancellationToken cancellationToken = default)
    {
        var digitsStr = request.CantidadDigitos?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(digitsStr) && request.Rellena)
            return Result<ProductCodeSequenceConfigDto>.Failure("Capture una cantidad de digitos a aplicar a la izquierda");

        int parsedDigits = 0;
        if (!string.IsNullOrEmpty(digitsStr) && request.Rellena)
        {
            if (!int.TryParse(digitsStr, out parsedDigits) || parsedDigits <= 0)
                return Result<ProductCodeSequenceConfigDto>.Failure("Sólo se permiten números mayores a cero.");
        }
        else if (!string.IsNullOrEmpty(digitsStr))
        {
            _ = int.TryParse(digitsStr, out parsedDigits);
        }

        var initialStr = request.ValorInicial?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(initialStr))
            return Result<ProductCodeSequenceConfigDto>.Failure("Capture un valor inicial.");

        if (!int.TryParse(initialStr, out var parsedInitial) || parsedInitial < 0)
            return Result<ProductCodeSequenceConfigDto>.Failure("Sólo se permiten números positivos.");

        var seriesStr = request.SerieCapturada?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(seriesStr))
            return Result<ProductCodeSequenceConfigDto>.Failure("Capture una serie.");

        var companyId = CurrentCompanyId;
        var codeType = string.IsNullOrWhiteSpace(request.Tipo) ? "CODIGO" : request.Tipo.Trim().ToUpperInvariant();
        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();

        ProductCodeSequenceConfiguration? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.ProductCodeSequenceConfigurations
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        }
        else
        {
            entity = await _dbContext.ProductCodeSequenceConfigurations
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.CodeType == codeType && !x.IsDeleted, cancellationToken);
        }

        if (entity != null)
        {
            entity.CodeType = codeType;
            entity.PrefixSeries = seriesStr;
            entity.PadWithZeros = request.Rellena;
            entity.DigitCount = parsedDigits;
            entity.InitialValue = parsedInitial;
            entity.DynamicWordId = request.IdPalabraDinamica?.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = performer;
        }
        else
        {
            entity = new ProductCodeSequenceConfiguration
            {
                CompanyId = companyId,
                CodeType = codeType,
                PrefixSeries = seriesStr,
                PadWithZeros = request.Rellena,
                DigitCount = parsedDigits,
                InitialValue = parsedInitial,
                DynamicWordId = request.IdPalabraDinamica?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.ProductCodeSequenceConfigurations.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ProductCodeSequenceConfigDto>.Success(new ProductCodeSequenceConfigDto(
            entity.Id,
            entity.CompanyId,
            entity.CodeType,
            entity.PrefixSeries,
            entity.PadWithZeros,
            entity.DigitCount,
            entity.InitialValue,
            entity.DynamicWordId,
            "La configuración fue agregada exitosamente."
        ));
    }

    public async Task<Result<string>> DeleteProductCodeSequenceConfigAsync(
        int id,
        string tipo = "CODIGO",
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var codeType = string.IsNullOrWhiteSpace(tipo) ? "CODIGO" : tipo.Trim().ToUpperInvariant();
        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        var existing = await _dbContext.ProductCodeSequenceConfigurations
            .FirstOrDefaultAsync(x => (id > 0 ? x.Id == id : x.CodeType == codeType) && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No fue posible eliminar la configuración. Favor de contactar a soporte.");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("La configuración fue eliminada.");
    }
}
