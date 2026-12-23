using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    public async Task<Result<BeneficiaryBankAccountDto>> CreateBankAccountAsync(CreateBeneficiaryBankAccountRequest request, CancellationToken cancellationToken = default)
    {
        var beneficiary = await _dbContext.BeneficiaryMasters
            .Include(b => b.BankAccounts)
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && (request.CompanyId == 0 || b.CompanyId == request.CompanyId), cancellationToken);

        if (beneficiary == null)
            return Result<BeneficiaryBankAccountDto>.Failure($"No se encontró el beneficiario con ID {request.BeneficiaryId}.");

        var policy = _policyProvider.GetPolicy<IBeneficiaryMasterPolicy>(request.CompanyId);
        var clabeValidation = policy.ValidateBankAccountClabe(request.ClabeNumber, request.BankCodeSat);
        if (!clabeValidation.IsSuccess)
            return Result<BeneficiaryBankAccountDto>.Failure(clabeValidation.Error);

        var initialStatus = policy.RequiresDualApprovalForBankChange() ? "PENDIENTE_AUTORIZACION" : "VERIFICADA";

        if (request.IsDefault)
        {
            foreach (var acc in beneficiary.BankAccounts)
            {
                acc.IsDefault = false;
            }
        }

        var account = new BeneficiaryDisbursementAccount
        {
            BeneficiaryId = request.BeneficiaryId,
            BranchId = request.BranchId,
            BankName = request.BankName,
            BankCodeSat = request.BankCodeSat,
            ClabeNumber = request.ClabeNumber.Trim(),
            AccountNumber = request.AccountNumber,
            CardNumber = request.CardNumber,
            Currency = request.Currency,
            IsDefault = request.IsDefault,
            AccountHolderName = request.AccountHolderName,
            VerificationStatus = initialStatus,
            AuthorizedByUserId = request.AuthorizedByUserId,
            AuthorizedDateUtc = initialStatus == "VERIFICADA" ? DateTime.UtcNow : null,
            CompanyId = request.CompanyId,
        };

        _dbContext.BeneficiaryDisbursementAccounts.Add(account);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BeneficiaryBankAccountDto>.Success(MapToAccountDto(account));
    }

    public async Task<Result<BeneficiaryBankAccountDto>> VerifyBankAccountAsync(VerifyBeneficiaryBankAccountRequest request, CancellationToken cancellationToken = default)
    {
        var account = await _dbContext.BeneficiaryDisbursementAccounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId && (request.CompanyId == 0 || a.CompanyId == request.CompanyId), cancellationToken);

        if (account == null)
            return Result<BeneficiaryBankAccountDto>.Failure($"No se encontró la cuenta bancaria con ID {request.AccountId}.");

        account.VerificationStatus = request.Decision;
        account.RejectionReason = request.RejectionReason;
        account.AuthorizedByUserId = request.AuthorizedByUserId;
        account.AuthorizedDateUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<BeneficiaryBankAccountDto>.Success(MapToAccountDto(account));
    }

    public async Task<Result<BeneficiaryContactDto>> CreateContactAsync(CreateBeneficiaryContactRequest request, CancellationToken cancellationToken = default)
    {
        var beneficiary = await _dbContext.BeneficiaryMasters
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && (request.CompanyId == 0 || b.CompanyId == request.CompanyId), cancellationToken);

        if (beneficiary == null)
            return Result<BeneficiaryContactDto>.Failure($"No se encontró el beneficiario con ID {request.BeneficiaryId}.");

        var contact = new BeneficiaryContact
        {
            BeneficiaryId = request.BeneficiaryId,
            FullName = request.FullName,
            JobTitle = request.JobTitle,
            Email = request.Email,
            Phone = request.Phone,
            MobilePhone = request.MobilePhone,
            Department = request.Department,
            IsLegalRepresentative = request.IsLegalRepresentative,
            ReceivesPaymentNotifications = request.ReceivesPaymentNotifications,
            CompanyId = request.CompanyId,
        };

        _dbContext.BeneficiaryContacts.Add(contact);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BeneficiaryContactDto>.Success(new BeneficiaryContactDto
        {
            Id = contact.Id,
            BeneficiaryId = contact.BeneficiaryId,
            FullName = contact.FullName,
            JobTitle = contact.JobTitle,
            Email = contact.Email,
            Phone = contact.Phone,
            MobilePhone = contact.MobilePhone,
            Department = contact.Department,
            IsLegalRepresentative = contact.IsLegalRepresentative,
            ReceivesPaymentNotifications = contact.ReceivesPaymentNotifications,
        });
    }

    public async Task<Result<BeneficiaryDocumentAttachmentDto>> CreateDocumentAsync(CreateBeneficiaryDocumentRequest request, CancellationToken cancellationToken = default)
    {
        var beneficiary = await _dbContext.BeneficiaryMasters
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && (request.CompanyId == 0 || b.CompanyId == request.CompanyId), cancellationToken);

        if (beneficiary == null)
            return Result<BeneficiaryDocumentAttachmentDto>.Failure($"No se encontró el beneficiario con ID {request.BeneficiaryId}.");

        var sha256 = ComputeSha256(request.FileName + DateTime.UtcNow.Ticks);

        var doc = new BeneficiaryDocumentAttachment
        {
            BeneficiaryId = request.BeneficiaryId,
            DocumentType = request.DocumentType,
            DocumentFolio = request.DocumentFolio,
            FileName = request.FileName,
            FilePath = request.FilePath,
            FileHashSha256 = sha256,
            ValidUntilUtc = request.ValidUntilUtc,
            VerificationStatus = "VIGENTE",
            Remarks = request.Remarks,
            CompanyId = request.CompanyId,
        };

        _dbContext.BeneficiaryDocumentAttachments.Add(doc);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BeneficiaryDocumentAttachmentDto>.Success(new BeneficiaryDocumentAttachmentDto
        {
            Id = doc.Id,
            BeneficiaryId = doc.BeneficiaryId,
            DocumentType = doc.DocumentType,
            DocumentFolio = doc.DocumentFolio,
            FileName = doc.FileName,
            FilePath = doc.FilePath,
            FileHashSha256 = doc.FileHashSha256,
            ValidUntilUtc = doc.ValidUntilUtc,
            VerificationStatus = doc.VerificationStatus,
            Remarks = doc.Remarks,
        });
    }

    public async Task<Result<BeneficiaryTaxAndFiscalProfileDto>> ValidateTaxStatusAsync(ValidateBeneficiaryTaxStatusRequest request, CancellationToken cancellationToken = default)
    {
        var beneficiary = await _dbContext.BeneficiaryMasters
            .Include(b => b.FiscalProfile)
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && (request.CompanyId == 0 || b.CompanyId == request.CompanyId), cancellationToken);

        if (beneficiary == null || beneficiary.FiscalProfile == null)
            return Result<BeneficiaryTaxAndFiscalProfileDto>.Failure($"No se encontró el perfil fiscal para el beneficiario con ID {request.BeneficiaryId}.");

        beneficiary.FiscalProfile.HasPositiveOpinion32D = request.HasPositiveOpinion32D;
        beneficiary.FiscalProfile.Opinion32DExpirationUtc = request.Opinion32DExpirationUtc;
        if (!string.IsNullOrWhiteSpace(request.ConstanciaSatUuid))
            beneficiary.FiscalProfile.ConstanciaSatUuid = request.ConstanciaSatUuid;

        beneficiary.FiscalProfile.LastSatValidationDateUtc = DateTime.UtcNow;
        beneficiary.FiscalProfile.TaxValidationStatus = request.HasPositiveOpinion32D ? "VALIDADO" : "OBSERVADO";

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BeneficiaryTaxAndFiscalProfileDto>.Success(new BeneficiaryTaxAndFiscalProfileDto
        {
            Id = beneficiary.FiscalProfile.Id,
            BeneficiaryId = beneficiary.FiscalProfile.BeneficiaryId,
            FiscalRegimeSat = beneficiary.FiscalProfile.FiscalRegimeSat,
            CfdiUsageDefault = beneficiary.FiscalProfile.CfdiUsageDefault,
            PostalCode = beneficiary.FiscalProfile.PostalCode,
            State = beneficiary.FiscalProfile.State,
            Municipality = beneficiary.FiscalProfile.Municipality,
            Neighborhood = beneficiary.FiscalProfile.Neighborhood,
            Street = beneficiary.FiscalProfile.Street,
            ExternalNumber = beneficiary.FiscalProfile.ExternalNumber,
            InternalNumber = beneficiary.FiscalProfile.InternalNumber,
            TaxValidationStatus = beneficiary.FiscalProfile.TaxValidationStatus,
            LastSatValidationDateUtc = beneficiary.FiscalProfile.LastSatValidationDateUtc,
            ConstanciaSatUuid = beneficiary.FiscalProfile.ConstanciaSatUuid,
            HasPositiveOpinion32D = beneficiary.FiscalProfile.HasPositiveOpinion32D,
            Opinion32DExpirationUtc = beneficiary.FiscalProfile.Opinion32DExpirationUtc,
        });
    }

    private static string ComputeSha256(string input)
    {
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(input);
    }
}
