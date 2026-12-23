using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<PricingMailDualConfigLegacyDto>> GetPricingMailConfigsLegacyAsync(
        int companyId,
        string? mailType = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<PricingMailDualConfigLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.PricingMailConfigurationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.StatusReg == 1);

        if (!string.IsNullOrWhiteSpace(mailType))
        {
            string normalizedType = mailType.Trim().ToUpperInvariant();
            query = query.Where(x => x.MailType == normalizedType);
        }

        var items = await query
            .OrderBy(x => x.MailType)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        var mapped = items.Select(MapPricingMailDto).ToList();
        var inbound = mapped.FirstOrDefault(x => string.Equals(x.MailType, "ENTRADA", StringComparison.OrdinalIgnoreCase));
        var outbound = mapped.FirstOrDefault(x => string.Equals(x.MailType, "SALIDA", StringComparison.OrdinalIgnoreCase));

        return Result<PricingMailDualConfigLegacyDto>.Success(
            new PricingMailDualConfigLegacyDto(inbound, outbound, mapped, string.Empty));
    }

    public async Task<Result<PricingMailConfigItemLegacyDto>> SavePricingMailConfigLegacyAsync(
        int companyId,
        SavePricingMailConfigLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var effectiveRequest = request with
        {
            CompanyId = companyId > 0 ? companyId : request.CompanyId,
            User = string.IsNullOrWhiteSpace(user) ? request.User : user.Trim()
        };

        var validation = await new SavePricingMailConfigLegacyRequestValidator().ValidateAsync(effectiveRequest, cancellationToken);
        if (!validation.IsValid)
            return Result<PricingMailConfigItemLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        string normalizedType = effectiveRequest.MailType.Trim().ToUpperInvariant();
        bool isInbound = string.Equals(normalizedType, "ENTRADA", StringComparison.OrdinalIgnoreCase);
        var now = DateTime.UtcNow;
        var actor = effectiveRequest.User.Trim();

        PricingMailConfigurationRecord? entity = null;
        if (effectiveRequest.Id > 0)
        {
            entity = await _dbContext.PricingMailConfigurationRecords
                .FirstOrDefaultAsync(
                    x => x.CompanyId == effectiveRequest.CompanyId && x.Id == effectiveRequest.Id && !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return Result<PricingMailConfigItemLegacyDto>.Failure("Configuración de correo no encontrada.", "NOT_FOUND");
        }
        else
        {
            entity = await _dbContext.PricingMailConfigurationRecords
                .FirstOrDefaultAsync(
                    x => x.CompanyId == effectiveRequest.CompanyId && x.MailType == normalizedType && x.StatusReg == 1 && !x.IsDeleted,
                    cancellationToken);
        }

        string trimmedSecret = effectiveRequest.CredentialSecret?.Trim() ?? string.Empty;
        bool isMaskedSentinel = !string.IsNullOrEmpty(trimmedSecret) && trimmedSecret.All(c => c == '*');

        if (entity == null)
        {
            if (string.IsNullOrWhiteSpace(trimmedSecret) || isMaskedSentinel)
                return Result<PricingMailConfigItemLegacyDto>.Failure("La contraseña del correo es requerida.", "VALIDATION_ERROR");

            entity = new PricingMailConfigurationRecord
            {
                CompanyId = effectiveRequest.CompanyId,
                MailType = normalizedType,
                EmailAddress = effectiveRequest.EmailAddress.Trim(),
                Username = effectiveRequest.Username.Trim(),
                MailCredentialValue = trimmedSecret,
                ServerHost = effectiveRequest.ServerHost.Trim(),
                ServerPort = effectiveRequest.ServerPort.Trim(),
                UseTls = isInbound && effectiveRequest.UseTls,
                BodyText = isInbound ? string.Empty : effectiveRequest.BodyText.Trim(),
                HtmlSignature = isInbound ? string.Empty : effectiveRequest.HtmlSignature.Trim(),
                DeleteMails = isInbound && effectiveRequest.DeleteMails,
                StatusReg = 1,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.PricingMailConfigurationRecords.Add(entity);
        }
        else
        {
            entity.MailType = normalizedType;
            entity.EmailAddress = effectiveRequest.EmailAddress.Trim();
            entity.Username = effectiveRequest.Username.Trim();
            if (!string.IsNullOrWhiteSpace(trimmedSecret) && !isMaskedSentinel)
                entity.MailCredentialValue = trimmedSecret;
            entity.ServerHost = effectiveRequest.ServerHost.Trim();
            entity.ServerPort = effectiveRequest.ServerPort.Trim();
            entity.UseTls = isInbound && effectiveRequest.UseTls;
            entity.BodyText = isInbound ? string.Empty : effectiveRequest.BodyText.Trim();
            entity.HtmlSignature = isInbound ? string.Empty : effectiveRequest.HtmlSignature.Trim();
            entity.DeleteMails = isInbound && effectiveRequest.DeleteMails;
            entity.StatusReg = 1;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<PricingMailConfigItemLegacyDto>.Success(MapPricingMailDto(entity));
    }

    public async Task<Result<string>> DeletePricingMailConfigLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son requeridos.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingMailConfigurationRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted && x.StatusReg == 1, cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Configuración de correo no encontrada.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.StatusReg = 4;
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado correctamente");
    }

    public async Task<Result<IReadOnlyList<PricingNoteCatalogLegacyDto>>> ListPricingNotesLegacyAsync(
        int companyId,
        int? id = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingNoteCatalogLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.PricingNoteCatalogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.StatusReg == 1);

        if (id.HasValue && id.Value > 0)
            query = query.Where(x => x.Id == id.Value);

        var rows = await query
            .OrderBy(x => x.Id)
            .Select(x => new PricingNoteCatalogLegacyDto(
                x.Id,
                x.CompanyId,
                x.NoteText,
                x.StatusReg,
                x.CreatedBy,
                x.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PricingNoteCatalogLegacyDto>>.Success(rows);
    }

    public async Task<Result<PricingNoteCatalogLegacyDto>> SavePricingNoteLegacyAsync(
        int companyId,
        SavePricingNoteLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var effectiveRequest = request with
        {
            CompanyId = companyId > 0 ? companyId : request.CompanyId,
            User = string.IsNullOrWhiteSpace(user) ? request.User : user.Trim()
        };

        var validation = await new SavePricingNoteLegacyRequestValidator().ValidateAsync(effectiveRequest, cancellationToken);
        if (!validation.IsValid)
            return Result<PricingNoteCatalogLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var now = DateTime.UtcNow;
        var actor = effectiveRequest.User.Trim();
        PricingNoteCatalogRecord entity;

        if (effectiveRequest.Id > 0)
        {
            var existing = await _dbContext.PricingNoteCatalogRecords
                .FirstOrDefaultAsync(x => x.CompanyId == effectiveRequest.CompanyId && x.Id == effectiveRequest.Id && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<PricingNoteCatalogLegacyDto>.Failure("Nota de pricing no encontrada.", "NOT_FOUND");

            existing.NoteText = effectiveRequest.NoteText.Trim();
            existing.StatusReg = 1;
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;
            entity = existing;
        }
        else
        {
            entity = new PricingNoteCatalogRecord
            {
                CompanyId = effectiveRequest.CompanyId,
                NoteText = effectiveRequest.NoteText.Trim(),
                StatusReg = 1,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.PricingNoteCatalogRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<PricingNoteCatalogLegacyDto>.Success(new PricingNoteCatalogLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.NoteText,
            entity.StatusReg,
            entity.CreatedBy,
            entity.CreatedAtUtc));
    }

    public async Task<Result<string>> DeletePricingNoteLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son requeridos.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingNoteCatalogRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted && x.StatusReg == 1, cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Nota de pricing no encontrada.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.StatusReg = 4;
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado con exito");
    }

    private static PricingMailConfigItemLegacyDto MapPricingMailDto(PricingMailConfigurationRecord entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.EmailAddress,
            entity.Username,
            SecurityHelper.MaskSensitiveData(entity.MailCredentialValue, 0, 0),
            !string.IsNullOrEmpty(entity.MailCredentialValue),
            entity.ServerHost,
            entity.ServerPort,
            entity.MailType,
            entity.UseTls,
            entity.BodyText,
            entity.HtmlSignature,
            entity.DeleteMails,
            entity.StatusReg);
}
