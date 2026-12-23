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

public partial class BeneficiaryMasterService
{
    public async Task<Result<IReadOnlyList<BeneficiarySearchWave08ItemDto>>> SearchBeneficiariesByRoleWave08Async(
        int companyId, string? roleCategory = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted);

        var cat = roleCategory?.Trim().ToUpperInvariant() ?? string.Empty;
        query = cat switch
        {
            "PROVEEDORES" or "CXP" or "ANTICIPOS" => query.Where(b => b.IsVendor || b.IsCreditor),
            "COMERCIAL" or "COMERCIAL_B1" or "FACTURA" or "FACTURA_USA" => query.Where(b => b.IsCustomer || b.IsVendor),
            "FACTORAJE" => query.Where(b => b.IsCreditor || b.IsCustomer),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.LegalName.Contains(search) || b.CommercialName.Contains(search) || b.TaxId.Contains(search));

        var items = await query
            .OrderBy(b => b.LegalName)
            .Take(100)
            .Select(b => new BeneficiarySearchWave08ItemDto(
                b.Id, b.BeneficiaryCode, b.LegalName, b.CommercialName, b.TaxId,
                string.IsNullOrWhiteSpace(cat) ? "GENERAL" : cat,
                b.IsVendor, b.IsCustomer))
            .ToListAsync(ct);

        return Result<IReadOnlyList<BeneficiarySearchWave08ItemDto>>.Success(items);
    }

    public async Task<Result<BeneficiarySearchWave08ItemDto>> QuickCreateBillingBeneficiaryWave08Async(
        int companyId, QuickCreateBillingBeneficiaryWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var duplicate = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .AnyAsync(b => b.CompanyId == companyId && !b.IsDeleted && b.TaxId == request.TaxId.Trim(), ct);
        if (duplicate)
            return Result<BeneficiarySearchWave08ItemDto>.Failure("Ya existe un beneficiario con ese RFC/TaxId.", "DUPLICATE_TAX_ID");

        var now = DateTime.UtcNow;
        var entity = new BeneficiaryMaster
        {
            CompanyId = companyId,
            BeneficiaryCode = $"BEN-{now:yyyyMMddHHmmss}",
            LegalName = request.LegalName.Trim(),
            CommercialName = string.IsNullOrWhiteSpace(request.CommercialName) ? request.LegalName.Trim() : request.CommercialName.Trim(),
            TaxId = request.TaxId.Trim().ToUpperInvariant(),
            Nationality = request.IsUsaBilling ? "EXTRANJERA" : "MEXICANA",
            IsCustomer = true,
            IsVendor = false,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.BeneficiaryMasters.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<BeneficiarySearchWave08ItemDto>.Success(new BeneficiarySearchWave08ItemDto(
            entity.Id, entity.BeneficiaryCode, entity.LegalName, entity.CommercialName, entity.TaxId,
            request.IsUsaBilling ? "FACTURA_USA" : "FACTURA", entity.IsVendor, entity.IsCustomer));
    }

    public async Task<Result<IReadOnlyList<BeneficiaryAttachmentWave08Dto>>> GetBeneficiaryAttachmentsWave08Async(
        int companyId, int beneficiaryId, CancellationToken ct = default)
    {
        var items = await _dbContext.BeneficiaryDocumentAttachments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.BeneficiaryId == beneficiaryId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Select(a => new BeneficiaryAttachmentWave08Dto(
                a.Id, a.BeneficiaryId, a.DocumentType, a.DocumentFolio, a.FileName, a.FilePath, a.VerificationStatus))
            .ToListAsync(ct);

        return Result<IReadOnlyList<BeneficiaryAttachmentWave08Dto>>.Success(items);
    }

    public async Task<Result<BeneficiaryAttachmentWave08Dto>> ManageBeneficiaryAttachmentWave08Async(
        int companyId, ManageBeneficiaryAttachmentWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _dbContext.BeneficiaryDocumentAttachments
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<BeneficiaryAttachmentWave08Dto>.Failure("Adjunto no encontrado.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = user;
            att.VerificationStatus = "ELIMINADO";
            await _dbContext.SaveChangesAsync(ct);

            return Result<BeneficiaryAttachmentWave08Dto>.Success(new BeneficiaryAttachmentWave08Dto(
                att.Id, att.BeneficiaryId, att.DocumentType, att.DocumentFolio, att.FileName, att.FilePath, att.VerificationStatus));
        }

        var created = new BeneficiaryDocumentAttachment
        {
            CompanyId = companyId,
            BeneficiaryId = request.BeneficiaryId,
            DocumentType = request.DocumentType,
            DocumentFolio = request.DocumentFolio,
            FileName = request.FileName,
            FilePath = request.FilePath,
            VerificationStatus = "VIGENTE",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.BeneficiaryDocumentAttachments.Add(created);
        await _dbContext.SaveChangesAsync(ct);

        return Result<BeneficiaryAttachmentWave08Dto>.Success(new BeneficiaryAttachmentWave08Dto(
            created.Id, created.BeneficiaryId, created.DocumentType, created.DocumentFolio, created.FileName, created.FilePath, created.VerificationStatus));
    }
}
