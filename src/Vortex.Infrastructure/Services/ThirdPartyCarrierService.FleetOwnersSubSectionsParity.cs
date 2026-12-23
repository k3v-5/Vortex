using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ThirdPartyCarrierService
{
    public async Task<Result<IReadOnlyList<FleetOwnerAdditionalConceptDto>>> ListOwnerAdditionalConceptsAsync(
        int companyId, int ownerId, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<FleetOwnerAdditionalConceptDto>>.Failure("Empresa requerida.");
        var list = await _context.FleetOwnerAdditionalSettlementConcepts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.FleetOwnerProfileId == ownerId)
            .OrderBy(c => c.Id)
            .Select(c => new FleetOwnerAdditionalConceptDto(c.Id, c.FleetOwnerProfileId, c.OperatorType, c.DeliveryEnabled, c.PickupEnabled, c.AmountMxn))
            .ToListAsync(ct);
        return Result<IReadOnlyList<FleetOwnerAdditionalConceptDto>>.Success(list);
    }

    public async Task<Result<FleetOwnerAdditionalConceptDto>> AddOwnerAdditionalConceptAsync(
        int companyId, SaveFleetOwnerAdditionalConceptRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerAdditionalConceptDto>.Failure("Empresa requerida.");
        if (!await _context.FleetOwnerProfiles.AnyAsync(o => o.CompanyId == companyId && o.Id == request.FleetOwnerProfileId, ct))
            return Result<FleetOwnerAdditionalConceptDto>.Failure("Propietario no encontrado.");

        var entity = new FleetOwnerAdditionalSettlementConcept
        {
            CompanyId = companyId,
            FleetOwnerProfileId = request.FleetOwnerProfileId,
            OperatorType = request.OperatorType.Trim(),
            DeliveryEnabled = request.DeliveryEnabled,
            PickupEnabled = request.PickupEnabled,
            AmountMxn = request.AmountMxn,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _context.FleetOwnerAdditionalSettlementConcepts.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<FleetOwnerAdditionalConceptDto>.Success(
            new FleetOwnerAdditionalConceptDto(entity.Id, entity.FleetOwnerProfileId, entity.OperatorType, entity.DeliveryEnabled, entity.PickupEnabled, entity.AmountMxn));
    }

    public async Task<Result<string>> DeleteOwnerAdditionalConceptAsync(int companyId, int conceptId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var entity = await _context.FleetOwnerAdditionalSettlementConcepts.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == conceptId, ct);
        if (entity is null) return Result<string>.Failure("Concepto adicional no encontrado.");
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Concepto adicional eliminado.");
    }

    public async Task<Result<IReadOnlyList<FleetOwnerLocalTripRateDto>>> ListOwnerLocalTripRatesAsync(
        int companyId, int ownerId, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<FleetOwnerLocalTripRateDto>>.Failure("Empresa requerida.");
        var list = await _context.FleetOwnerLocalTripRates
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.FleetOwnerProfileId == ownerId)
            .OrderBy(t => t.Id)
            .Select(t => new FleetOwnerLocalTripRateDto(t.Id, t.FleetOwnerProfileId, t.InitialTripId, t.FinalTripId, t.AmountMxn))
            .ToListAsync(ct);
        return Result<IReadOnlyList<FleetOwnerLocalTripRateDto>>.Success(list);
    }

    public async Task<Result<FleetOwnerLocalTripRateDto>> AddOwnerLocalTripRateAsync(
        int companyId, SaveFleetOwnerLocalTripRateRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerLocalTripRateDto>.Failure("Empresa requerida.");
        if (!await _context.FleetOwnerProfiles.AnyAsync(o => o.CompanyId == companyId && o.Id == request.FleetOwnerProfileId, ct))
            return Result<FleetOwnerLocalTripRateDto>.Failure("Propietario no encontrado.");

        var entity = new FleetOwnerLocalTripRate
        {
            CompanyId = companyId,
            FleetOwnerProfileId = request.FleetOwnerProfileId,
            InitialTripId = request.InitialTripId,
            FinalTripId = request.FinalTripId,
            AmountMxn = request.AmountMxn,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _context.FleetOwnerLocalTripRates.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<FleetOwnerLocalTripRateDto>.Success(
            new FleetOwnerLocalTripRateDto(entity.Id, entity.FleetOwnerProfileId, entity.InitialTripId, entity.FinalTripId, entity.AmountMxn));
    }

    public async Task<Result<string>> DeleteOwnerLocalTripRateAsync(int companyId, int localTripId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var entity = await _context.FleetOwnerLocalTripRates.FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == localTripId, ct);
        if (entity is null) return Result<string>.Failure("Viaje local no encontrado.");
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Viaje local eliminado.");
    }

    public async Task<Result<IReadOnlyList<FleetOwnerBankAccountDto>>> ListOwnerBankAccountsAsync(
        int companyId, int ownerId, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<FleetOwnerBankAccountDto>>.Failure("Empresa requerida.");
        var list = await _context.FleetOwnerBankAccounts
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.FleetOwnerProfileId == ownerId)
            .OrderBy(b => b.Id)
            .Select(b => new FleetOwnerBankAccountDto(b.Id, b.FleetOwnerProfileId, b.BankName, b.AccountNumber, b.Clabe, b.CurrencyCode, b.BeneficiaryName, b.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<FleetOwnerBankAccountDto>>.Success(list);
    }

    public async Task<Result<FleetOwnerBankAccountDto>> AddOwnerBankAccountAsync(
        int companyId, SaveFleetOwnerBankAccountRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerBankAccountDto>.Failure("Empresa requerida.");
        if (!await _context.FleetOwnerProfiles.AnyAsync(o => o.CompanyId == companyId && o.Id == request.FleetOwnerProfileId, ct))
            return Result<FleetOwnerBankAccountDto>.Failure("Propietario no encontrado.");

        var entity = new FleetOwnerBankAccount
        {
            CompanyId = companyId,
            FleetOwnerProfileId = request.FleetOwnerProfileId,
            BankName = request.BankName.Trim(),
            AccountNumber = request.AccountNumber.Trim(),
            Clabe = request.Clabe?.Trim() ?? string.Empty,
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim(),
            BeneficiaryName = request.BeneficiaryName?.Trim() ?? string.Empty,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _context.FleetOwnerBankAccounts.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<FleetOwnerBankAccountDto>.Success(
            new FleetOwnerBankAccountDto(entity.Id, entity.FleetOwnerProfileId, entity.BankName, entity.AccountNumber, entity.Clabe, entity.CurrencyCode, entity.BeneficiaryName, entity.Status));
    }

    public async Task<Result<string>> DeleteOwnerBankAccountAsync(int companyId, int accountId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var entity = await _context.FleetOwnerBankAccounts.FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == accountId, ct);
        if (entity is null) return Result<string>.Failure("Cuenta bancaria no encontrada.");
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El Registro {accountId} Fue Eliminado Correctamente");
    }

    public async Task<Result<FleetOwnerCsdMetadataDto>> UploadOwnerCerAsync(
        int companyId, int ownerId, UploadFleetOwnerCsdFileRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerCsdMetadataDto>.Failure("Empresa requerida.");
        if (request.FileBytes is null || request.FileBytes.Length < 2)
            return Result<FleetOwnerCsdMetadataDto>.Failure("No ha seleccionado ningún archivo");

        DateTime expirationUtc;
        try
        {
            using var cert = X509CertificateLoader.LoadCertificate(request.FileBytes);
            if (cert.Version != 3)
                return Result<FleetOwnerCsdMetadataDto>.Failure("El certificado no es valido. Favor de revisar");
            expirationUtc = cert.NotAfter.ToUniversalTime();
        }
        catch (CryptographicException)
        {
            return Result<FleetOwnerCsdMetadataDto>.Failure("El certificado no es valido. Favor de revisar");
        }

        var csd = await GetOrCreateCsdAsync(companyId, ownerId, request.User, ct);
        if (csd is null) return Result<FleetOwnerCsdMetadataDto>.Failure("Propietario no encontrado.");

        csd.CerFileName = request.FileName.Trim();
        csd.CerContent = request.FileBytes;
        csd.CerExpirationDateUtc = expirationUtc;
        csd.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<FleetOwnerCsdMetadataDto>.Success(MapCsdDto(csd));
    }

    public async Task<Result<FleetOwnerCsdMetadataDto>> UploadOwnerKeyAsync(
        int companyId, int ownerId, UploadFleetOwnerCsdFileRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerCsdMetadataDto>.Failure("Empresa requerida.");
        if (request.FileBytes is null || request.FileBytes.Length < 2)
            return Result<FleetOwnerCsdMetadataDto>.Failure("No ha seleccionado ningún archivo");

        var csd = await GetOrCreateCsdAsync(companyId, ownerId, request.User, ct);
        if (csd is null) return Result<FleetOwnerCsdMetadataDto>.Failure("Propietario no encontrado.");

        csd.KeyFileName = request.FileName.Trim();
        csd.KeyContent = request.FileBytes;
        csd.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<FleetOwnerCsdMetadataDto>.Success(MapCsdDto(csd));
    }

    public async Task<Result<FleetOwnerCsdMetadataDto>> SaveOwnerCsdPasswordAsync(
        int companyId, int ownerId, SaveFleetOwnerCsdPasswordRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerCsdMetadataDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Password))
            return Result<FleetOwnerCsdMetadataDto>.Failure("Favor de capturar la clave para guardar.");

        var csd = await GetOrCreateCsdAsync(companyId, ownerId, request.User, ct);
        if (csd is null) return Result<FleetOwnerCsdMetadataDto>.Failure("Propietario no encontrado.");

        csd.CsdPasswordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Password)));
        csd.HasCsdPassword = true;
        csd.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<FleetOwnerCsdMetadataDto>.Success(MapCsdDto(csd));
    }

    public async Task<Result<(string FileName, byte[] Bytes)>> DownloadOwnerCsdFileAsync(
        int companyId, int ownerId, string fileType, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<(string, byte[])>.Failure("Empresa requerida.");
        var csd = await _context.FleetOwnerCsdCredentials.AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.FleetOwnerProfileId == ownerId, ct);
        if (csd is null) return Result<(string, byte[])>.Failure("No se ha cargado ningún archivo");

        var isCer = string.Equals(fileType, "CER", StringComparison.OrdinalIgnoreCase);
        var bytes = isCer ? csd.CerContent : csd.KeyContent;
        var name = isCer ? csd.CerFileName : csd.KeyFileName;
        if (bytes is null || bytes.Length == 0)
            return Result<(string, byte[])>.Failure("No se ha cargado ningún archivo");

        return Result<(string, byte[])>.Success((name, bytes));
    }

    public async Task<Result<IReadOnlyList<FleetOwnerTemplateLinkDto>>> ListOwnerTemplateLinksAsync(
        int companyId, int ownerId, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<FleetOwnerTemplateLinkDto>>.Failure("Empresa requerida.");
        var list = await _context.FleetOwnerTemplateLinks.AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.FleetOwnerProfileId == ownerId)
            .Select(t => new FleetOwnerTemplateLinkDto(t.Id, t.FleetOwnerProfileId, t.TemplateId, t.TemplateType, t.TemplateCode))
            .ToListAsync(ct);
        return Result<IReadOnlyList<FleetOwnerTemplateLinkDto>>.Success(list);
    }

    public async Task<Result<FleetOwnerTemplateLinkDto>> AddOwnerTemplateLinkAsync(
        int companyId, AddFleetOwnerTemplateRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerTemplateLinkDto>.Failure("Empresa requerida.");
        if (!await _context.FleetOwnerProfiles.AnyAsync(o => o.CompanyId == companyId && o.Id == request.FleetOwnerProfileId, ct))
            return Result<FleetOwnerTemplateLinkDto>.Failure("Propietario no encontrado.");

        var entity = new FleetOwnerTemplateLink
        {
            CompanyId = companyId,
            FleetOwnerProfileId = request.FleetOwnerProfileId,
            TemplateId = request.TemplateId,
            TemplateType = request.TemplateType.Trim(),
            TemplateCode = request.TemplateCode.Trim(),
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _context.FleetOwnerTemplateLinks.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<FleetOwnerTemplateLinkDto>.Success(
            new FleetOwnerTemplateLinkDto(entity.Id, entity.FleetOwnerProfileId, entity.TemplateId, entity.TemplateType, entity.TemplateCode));
    }

    public async Task<Result<string>> DeleteOwnerTemplateLinkAsync(int companyId, int linkId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var entity = await _context.FleetOwnerTemplateLinks.FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == linkId, ct);
        if (entity is null) return Result<string>.Failure("Plantilla no encontrada.");
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Relación de plantilla eliminada.");
    }

    public async Task<Result<IReadOnlyList<FleetOwnerRuleSettingDto>>> ListOwnerRulesAsync(
        int companyId, int ownerId, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<FleetOwnerRuleSettingDto>>.Failure("Empresa requerida.");
        var list = await _context.FleetOwnerBusinessRuleSettings.AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.FleetOwnerProfileId == ownerId)
            .Select(r => new FleetOwnerRuleSettingDto(r.Id, r.FleetOwnerProfileId, r.RuleCode, r.RuleDescription, r.IsEnabled))
            .ToListAsync(ct);
        return Result<IReadOnlyList<FleetOwnerRuleSettingDto>>.Success(list);
    }

    public async Task<Result<FleetOwnerRuleSettingDto>> ToggleOwnerRuleAsync(
        int companyId, int ownerId, ToggleFleetOwnerRuleRequest request, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<FleetOwnerRuleSettingDto>.Failure("Empresa requerida.");
        if (!await _context.FleetOwnerProfiles.AnyAsync(o => o.CompanyId == companyId && o.Id == ownerId, ct))
            return Result<FleetOwnerRuleSettingDto>.Failure("Propietario no encontrado.");

        var code = request.RuleCode.Trim().ToUpperInvariant();
        var rule = await _context.FleetOwnerBusinessRuleSettings
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.FleetOwnerProfileId == ownerId && r.RuleCode == code, ct);

        if (rule is null)
        {
            rule = new FleetOwnerBusinessRuleSetting
            {
                CompanyId = companyId,
                FleetOwnerProfileId = ownerId,
                RuleCode = code,
                RuleDescription = request.RuleDescription?.Trim() ?? code,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.FleetOwnerBusinessRuleSettings.Add(rule);
        }

        rule.IsEnabled = request.IsEnabled;
        rule.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<FleetOwnerRuleSettingDto>.Success(
            new FleetOwnerRuleSettingDto(rule.Id, rule.FleetOwnerProfileId, rule.RuleCode, rule.RuleDescription, rule.IsEnabled));
    }

    public async Task<Result<IReadOnlyList<FleetOwnerDocumentAttachmentDto>>> ListOwnerAttachmentsAsync(
        int companyId, int ownerId, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<FleetOwnerDocumentAttachmentDto>>.Failure("Empresa requerida.");
        var list = await _context.FleetOwnerDocumentAttachments.AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.FleetOwnerProfileId == ownerId)
            .Select(a => new FleetOwnerDocumentAttachmentDto(a.Id, a.FleetOwnerProfileId, a.DocumentTypeId, a.DocumentName, a.FilePath))
            .ToListAsync(ct);
        return Result<IReadOnlyList<FleetOwnerDocumentAttachmentDto>>.Success(list);
    }

    public async Task<Result<string>> DeleteOwnerAttachmentAsync(int companyId, int attachmentId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var entity = await _context.FleetOwnerDocumentAttachments.FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == attachmentId, ct);
        if (entity is null) return Result<string>.Failure("Documento adjunto no encontrado.");
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Documento adjunto eliminado.");
    }

    private async Task<FleetOwnerCsdCredential?> GetOrCreateCsdAsync(int companyId, int ownerId, string user, CancellationToken ct)
    {
        if (!await _context.FleetOwnerProfiles.AnyAsync(o => o.CompanyId == companyId && o.Id == ownerId, ct))
            return null;

        var csd = await _context.FleetOwnerCsdCredentials
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.FleetOwnerProfileId == ownerId, ct);

        if (csd is null)
        {
            csd = new FleetOwnerCsdCredential
            {
                CompanyId = companyId,
                FleetOwnerProfileId = ownerId,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim()
            };
            _context.FleetOwnerCsdCredentials.Add(csd);
        }

        return csd;
    }

    private static FleetOwnerCsdMetadataDto MapCsdDto(FleetOwnerCsdCredential csd) =>
        new(
            csd.FleetOwnerProfileId,
            csd.CerFileName,
            csd.CerExpirationDateUtc,
            csd.KeyFileName,
            csd.HasCsdPassword,
            csd.CerContent is { Length: > 0 },
            csd.KeyContent is { Length: > 0 });
}
