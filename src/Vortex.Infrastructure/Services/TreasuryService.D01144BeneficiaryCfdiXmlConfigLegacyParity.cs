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

public partial class TreasuryService
{
    public async Task<Result<List<BeneficiaryCfdiXmlNodeConfigLegacyDto>>> BrowseBeneficiaryCfdiXmlConfigsLegacyAsync(
        int companyId,
        string? clientName = null,
        string? rfc = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveD01142CompanyId(companyId);
        var query = _context.BeneficiaryCfdiXmlNodeConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var term = clientName.Trim().ToLowerInvariant();
            query = query.Where(x => x.BeneficiaryName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var rfcNorm = rfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.BeneficiaryRfc.ToUpper().Contains(rfcNorm));
        }

        var rows = await query.OrderBy(x => x.BeneficiaryName).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<List<BeneficiaryCfdiXmlNodeConfigLegacyDto>>.Success(rows.Select(MapBeneficiaryCfdiConfigDto).ToList());
    }

    public async Task<Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>> UpsertBeneficiaryCfdiXmlConfigLegacyAsync(
        UpsertBeneficiaryCfdiXmlConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertBeneficiaryCfdiXmlConfigLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.BeneficiaryCfdiXmlNodeConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.BeneficiaryId == request.BeneficiaryId, ct);

        if (entity == null)
        {
            entity = new BeneficiaryCfdiXmlNodeConfigRecord
            {
                CompanyId = companyId,
                BeneficiaryId = request.BeneficiaryId,
                BeneficiaryName = request.BeneficiaryName.Trim(),
                BeneficiaryRfc = request.BeneficiaryRfc.Trim().ToUpperInvariant(),
                EnableConfiguration = request.EnableConfiguration,
                IncludeLocalityNode = request.IncludeLocalityNode,
                IncludeColonyNode = request.IncludeColonyNode,
                LastChangeAuditLog = $"Configuración creada para beneficiario {request.BeneficiaryId} por {actor}.",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.BeneficiaryCfdiXmlNodeConfigRecords.Add(entity);
        }
        else
        {
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.BeneficiaryRfc = request.BeneficiaryRfc.Trim().ToUpperInvariant();
            entity.EnableConfiguration = request.EnableConfiguration;
            entity.IncludeLocalityNode = request.IncludeLocalityNode;
            entity.IncludeColonyNode = request.IncludeColonyNode;
            entity.LastChangeAuditLog = $"Configuración actualizada para beneficiario {request.BeneficiaryId} por {actor}.";
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>.Success(MapBeneficiaryCfdiConfigDto(entity));
    }

    public async Task<Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>> ToggleBeneficiaryCfdiXmlNodeParamLegacyAsync(
        ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ToggleBeneficiaryCfdiXmlNodeParamLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var entity = await _context.BeneficiaryCfdiXmlNodeConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.ConfigId && x.BeneficiaryId == request.BeneficiaryId, ct);

        if (entity == null)
            return Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>.Failure("Configuración CFDI del beneficiario no encontrada.", "NOT_FOUND");

        switch (request.ParameterName)
        {
            case "HabilitarConfiguracion":
                entity.EnableConfiguration = request.ParameterValue;
                break;
            case "Localidad":
                entity.IncludeLocalityNode = request.ParameterValue;
                break;
            case "Colonia":
                entity.IncludeColonyNode = request.ParameterValue;
                break;
            default:
                return Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>.Failure("Parámetro de nodo XML no permitido.", "INVALID_PARAM");
        }

        entity.LastChangeAuditLog =
            $"Configuración con ID {entity.Id} del beneficiario con ID {entity.BeneficiaryId} modificada, se setea el parametro {request.ParameterName} como {request.ParameterValue}";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<BeneficiaryCfdiXmlNodeConfigLegacyDto>.Success(MapBeneficiaryCfdiConfigDto(entity));
    }

    private static BeneficiaryCfdiXmlNodeConfigLegacyDto MapBeneficiaryCfdiConfigDto(BeneficiaryCfdiXmlNodeConfigRecord x) => new(
        x.Id, x.CompanyId, x.BeneficiaryId, x.BeneficiaryName, x.BeneficiaryRfc,
        x.EnableConfiguration, x.IncludeLocalityNode, x.IncludeColonyNode, x.LastChangeAuditLog);
}
