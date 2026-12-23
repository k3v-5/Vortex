using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class BankingTreasuryService
{
    public async Task<Result<List<BankBeneficiaryAccountDto>>> GetBeneficiaryAccountsAsync(string? beneficiaryType = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BankBeneficiaryAccounts
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(beneficiaryType))
        {
            query = query.Where(b => b.BeneficiaryType == beneficiaryType);
        }

        var list = await query
            .OrderBy(b => b.BeneficiaryName)
            .Select(b => new BankBeneficiaryAccountDto(
                b.Id,
                b.CompanyId,
                b.BeneficiaryId,
                b.BeneficiaryType,
                b.BeneficiaryName,
                b.BeneficiaryRfc,
                b.InstitutionCodeSat,
                b.InstitutionName,
                b.AccountNumber,
                b.Clabe18Digits,
                b.Currency,
                b.BranchOffice,
                b.AccountAlias,
                b.IsDefault,
                b.IsActive,
                b.IsValidatedWithBanxicoCep,
                b.ContactEmail,
                b.ContactPhone,
                b.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<List<BankBeneficiaryAccountDto>>.Success(list);
    }

    public async Task<Result<BankBeneficiaryAccountDto>> CreateBeneficiaryAccountAsync(RegisterBankBeneficiaryAccountRequest request, CancellationToken cancellationToken = default)
    {
        var valResult = await _beneficiaryValidator.ValidateAsync(request, cancellationToken);
        if (!valResult.IsValid)
        {
            return Result<BankBeneficiaryAccountDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IBankingTreasuryPolicy>(request.CompanyId);
        var clabeCheck = policy.ValidateBeneficiaryClabe(request.Clabe18Digits, request.InstitutionCodeSat);
        if (!clabeCheck.IsSuccess)
        {
            return Result<BankBeneficiaryAccountDto>.Failure(clabeCheck.Error);
        }

        var account = new BankBeneficiaryAccount
        {
            CompanyId = request.CompanyId,
            BeneficiaryId = request.BeneficiaryId,
            BeneficiaryType = request.BeneficiaryType,
            BeneficiaryName = request.BeneficiaryName,
            BeneficiaryRfc = request.BeneficiaryRfc.ToUpperInvariant(),
            InstitutionCodeSat = request.InstitutionCodeSat,
            InstitutionName = request.InstitutionName,
            AccountNumber = request.AccountNumber,
            Clabe18Digits = request.Clabe18Digits,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency,
            BranchOffice = request.BranchOffice ?? string.Empty,
            AccountAlias = string.IsNullOrWhiteSpace(request.AccountAlias) ? $"{request.InstitutionName} - {request.BeneficiaryName}" : request.AccountAlias,
            IsDefault = true,
            IsActive = true,
            IsValidatedWithBanxicoCep = policy.RequiresStrictBanxicoCepValidation,
            ValidatedAtUtc = policy.RequiresStrictBanxicoCepValidation ? DateTime.UtcNow : null,
            ContactEmail = request.ContactEmail,
            ContactPhone = request.ContactPhone,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "tesoreria"
        };

        _dbContext.BankBeneficiaryAccounts.Add(account);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new BankBeneficiaryAccountDto(
            account.Id,
            account.CompanyId,
            account.BeneficiaryId,
            account.BeneficiaryType,
            account.BeneficiaryName,
            account.BeneficiaryRfc,
            account.InstitutionCodeSat,
            account.InstitutionName,
            account.AccountNumber,
            account.Clabe18Digits,
            account.Currency,
            account.BranchOffice,
            account.AccountAlias,
            account.IsDefault,
            account.IsActive,
            account.IsValidatedWithBanxicoCep,
            account.ContactEmail,
            account.ContactPhone,
            account.Notes
        );

        return Result<BankBeneficiaryAccountDto>.Success(dto);
    }

    public async Task<Result<BankDisbursementLayoutDto>> GenerateDisbursementLayoutAsync(GenerateDisbursementLayoutRequest request, CancellationToken cancellationToken = default)
    {
        var valResult = await _layoutValidator.ValidateAsync(request, cancellationToken);
        if (!valResult.IsValid)
        {
            return Result<BankDisbursementLayoutDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var sourceAccount = await _dbContext.BankAccounts.FirstOrDefaultAsync(a => a.Id == request.SourceBankAccountId, cancellationToken);
        if (sourceAccount == null)
        {
            return Result<BankDisbursementLayoutDto>.Failure($"La cuenta bancaria con ID {request.SourceBankAccountId} no existe.");
        }

        var nextId = (await _dbContext.BankDisbursementLayouts.CountAsync(cancellationToken)) + 1;
        var layoutFolio = $"LAY-{sourceAccount.BankName}-{DateTime.UtcNow:yyyyMMdd}-{nextId:D4}";

        var totalAmount = request.OperationAmounts.Sum();

        var sb = new StringBuilder();
        sb.AppendLine($"HDR|{layoutFolio}|{sourceAccount.AccountNumber}|{request.ExecutionDateUtc:yyyyMMdd}|{request.BeneficiaryAccountIds.Count}|{totalAmount:F2}|{sourceAccount.Currency}");

        for (int i = 0; i < request.BeneficiaryAccountIds.Count; i++)
        {
            var benId = request.BeneficiaryAccountIds[i];
            var amt = i < request.OperationAmounts.Count ? request.OperationAmounts[i] : 0m;
            var concept = i < request.ConceptReferences.Count ? request.ConceptReferences[i] : "PAGO-PROV";
            sb.AppendLine($"DET|{i + 1:D4}|BEN-{benId}|{amt:F2}|{concept}|03");
        }
        sb.AppendLine($"TRL|{request.BeneficiaryAccountIds.Count}|{totalAmount:F2}");

        var layout = new BankDisbursementLayout
        {
            CompanyId = request.CompanyId,
            LayoutFolio = layoutFolio,
            SourceBankAccountId = sourceAccount.Id,
            SourceAccountNumber = sourceAccount.AccountNumber,
            BankFormatCode = request.BankFormatCode,
            TargetPurpose = request.TargetPurpose,
            ExecutionDateUtc = request.ExecutionDateUtc,
            TotalOperationsCount = request.BeneficiaryAccountIds.Count,
            TotalAmount = totalAmount,
            Currency = sourceAccount.Currency,
            GeneratedFilePayload = sb.ToString(),
            Status = "GENERADO",
            BankAckTrackingFolio = $"ACK-{sourceAccount.BankName}-{DateTime.UtcNow:yyyyMMdd}-{nextId:D4}",
            Notes = $"Dispersión bancaria masiva generada para {request.BeneficiaryAccountIds.Count} beneficiarios.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "tesorero_dispersor"
        };

        _dbContext.BankDisbursementLayouts.Add(layout);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new BankDisbursementLayoutDto(
            layout.Id,
            layout.CompanyId,
            layout.LayoutFolio,
            layout.SourceBankAccountId,
            layout.SourceAccountNumber,
            layout.BankFormatCode,
            layout.TargetPurpose,
            layout.ExecutionDateUtc,
            layout.TotalOperationsCount,
            layout.TotalAmount,
            layout.Currency,
            layout.Status,
            layout.BankAckTrackingFolio,
            layout.Notes,
            layout.CreatedAtUtc
        );

        return Result<BankDisbursementLayoutDto>.Success(dto);
    }
}
