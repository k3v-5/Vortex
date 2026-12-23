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

public partial class TreasuryService
{
    public async Task<Result<List<BeneficiaryPortfolioItemDto>>> GetBeneficiaryCustomerPortfolioAsync(
        BeneficiaryPortfolioFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<BeneficiaryPortfolioItemDto>>.Failure("Empresa inválida.");

        var query = _context.BeneficiaryCustomerPortfolioRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (!string.IsNullOrWhiteSpace(request.BeneficiaryType))
            query = query.Where(x => x.BeneficiaryType == request.BeneficiaryType.Trim());

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(x => x.Status == request.Status.Trim());

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(x => x.BeneficiaryName.ToLower().Contains(search) || x.BeneficiaryCode.ToLower().Contains(search) || x.TaxId.ToLower().Contains(search));
        }

        var list = await query.OrderBy(x => x.BeneficiaryName).Select(x => new BeneficiaryPortfolioItemDto(
            x.Id,
            x.CompanyId,
            x.BeneficiaryCode,
            x.BeneficiaryName,
            x.TaxId,
            x.BeneficiaryType,
            x.CreditLimit,
            x.CreditDays,
            x.CurrentBalance,
            x.OverdueBalance,
            x.PaymentTerms,
            x.BankName,
            x.BankAccount,
            x.Clabe,
            x.ContactEmail,
            x.ContactPhone,
            x.Status
        )).ToListAsync(ct);

        return Result<List<BeneficiaryPortfolioItemDto>>.Success(list);
    }

    public async Task<Result<BeneficiaryPortfolioItemDto>> UpdateBeneficiaryCreditTermsAsync(
        UpdateBeneficiaryCreditTermsRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.BeneficiaryId <= 0)
            return Result<BeneficiaryPortfolioItemDto>.Failure("Datos de beneficiario inválidos.");

        var entity = await _context.BeneficiaryCustomerPortfolioRecords
            .FirstOrDefaultAsync(x => x.Id == request.BeneficiaryId && x.CompanyId == request.CompanyId, ct);

        if (entity == null)
            return Result<BeneficiaryPortfolioItemDto>.Failure("El beneficiario no existe.");

        entity.CreditLimit = request.CreditLimit;
        entity.CreditDays = request.CreditDays;
        if (!string.IsNullOrWhiteSpace(request.PaymentTerms))
        {
            entity.PaymentTerms = request.PaymentTerms.Trim();
        }

        await _context.SaveChangesAsync(ct);

        return Result<BeneficiaryPortfolioItemDto>.Success(new BeneficiaryPortfolioItemDto(
            entity.Id, entity.CompanyId, entity.BeneficiaryCode, entity.BeneficiaryName, entity.TaxId,
            entity.BeneficiaryType, entity.CreditLimit, entity.CreditDays, entity.CurrentBalance,
            entity.OverdueBalance, entity.PaymentTerms, entity.BankName, entity.BankAccount,
            entity.Clabe, entity.ContactEmail, entity.ContactPhone, entity.Status
        ));
    }

    public async Task<Result<List<BeneficiaryAttachmentItemDto>>> GetBeneficiaryAttachmentsAsync(
        BeneficiaryAttachmentFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<BeneficiaryAttachmentItemDto>>.Failure("Empresa inválida.");

        var query = _context.BeneficiaryAttachmentRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (request.BeneficiaryId.HasValue)
            query = query.Where(x => x.BeneficiaryId == request.BeneficiaryId.Value);

        if (!string.IsNullOrWhiteSpace(request.DocumentType))
            query = query.Where(x => x.DocumentType == request.DocumentType.Trim());

        if (request.IsVerified.HasValue)
            query = query.Where(x => x.IsVerified == request.IsVerified.Value);

        var list = await query.OrderByDescending(x => x.UploadedAtUtc).Select(x => new BeneficiaryAttachmentItemDto(
            x.Id,
            x.CompanyId,
            x.BeneficiaryId,
            x.DocumentType,
            x.DocumentName,
            x.FileName,
            x.FileExtension,
            x.FileSizeBytes,
            x.StoragePath,
            x.UploadedAtUtc,
            x.UploadedBy,
            x.IsVerified,
            x.VerifiedAtUtc,
            x.VerifiedBy,
            x.VerificationNotes,
            x.ExpirationDate,
            x.Status
        )).ToListAsync(ct);

        return Result<List<BeneficiaryAttachmentItemDto>>.Success(list);
    }

    public async Task<Result<BeneficiaryAttachmentItemDto>> UploadBeneficiaryAttachmentAsync(
        UploadBeneficiaryAttachmentRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.BeneficiaryId <= 0)
            return Result<BeneficiaryAttachmentItemDto>.Failure("Datos de carga de adjunto inválidos.");

        var entity = new BeneficiaryAttachmentRecord
        {
            CompanyId = request.CompanyId,
            BeneficiaryId = request.BeneficiaryId,
            DocumentType = request.DocumentType.Trim(),
            DocumentName = request.DocumentName.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = request.FileExtension.Trim().ToLower(),
            FileSizeBytes = request.FileSizeBytes,
            StoragePath = request.StoragePath.Trim(),
            UploadedBy = request.UploadedBy.Trim(),
            UploadedAtUtc = DateTime.UtcNow,
            ExpirationDate = request.ExpirationDate,
            IsVerified = false,
            Status = "ACTIVO"
        };

        _context.BeneficiaryAttachmentRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<BeneficiaryAttachmentItemDto>.Success(new BeneficiaryAttachmentItemDto(
            entity.Id, entity.CompanyId, entity.BeneficiaryId, entity.DocumentType, entity.DocumentName,
            entity.FileName, entity.FileExtension, entity.FileSizeBytes, entity.StoragePath,
            entity.UploadedAtUtc, entity.UploadedBy, entity.IsVerified, entity.VerifiedAtUtc,
            entity.VerifiedBy, entity.VerificationNotes, entity.ExpirationDate, entity.Status
        ));
    }

    public async Task<Result<bool>> VerifyBeneficiaryAttachmentAsync(
        VerifyBeneficiaryAttachmentRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.AttachmentId <= 0)
            return Result<bool>.Failure("Datos de verificación inválidos.");

        var entity = await _context.BeneficiaryAttachmentRecords
            .FirstOrDefaultAsync(x => x.Id == request.AttachmentId && x.CompanyId == request.CompanyId, ct);

        if (entity == null)
            return Result<bool>.Failure("El documento adjunto no existe.");

        entity.IsVerified = request.IsApproved;
        entity.VerifiedAtUtc = DateTime.UtcNow;
        entity.VerifiedBy = request.VerifiedBy.Trim();
        entity.VerificationNotes = request.VerificationNotes?.Trim();
        entity.Status = request.IsApproved ? "VERIFICADO" : "RECHAZADO";

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
