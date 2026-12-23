using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BankingAndReconciliationService
{
    public async Task<Result<BankingInstitutionDto>> GetBankingInstitutionByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {

        var b = await _context.BankingInstitutions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (b == null)
            return Result<BankingInstitutionDto>.Failure($"Institución bancaria con ID {id} no encontrada.");

        var dto = new BankingInstitutionDto(
            b.Id,
            b.CompanyId,
            b.BankCode,
            b.Name,
            b.BusinessName,
            b.Rfc,
            b.TaxName,
            b.FiscalCodeXml,
            b.Status,
            b.ShowInCatalogList,
            b.Comments);

        return Result<BankingInstitutionDto>.Success(dto);
    }

    public async Task<Result<bool>> DeleteBankingInstitutionAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {

        var existing = await _context.BankingInstitutions
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id && !b.IsDeleted, ct);

        if (existing == null)
            return Result<bool>.Failure($"Institución bancaria con ID {id} no encontrada.");

        bool hasAccounts = await _context.CompanyBankAccounts
            .AnyAsync(a => a.CompanyId == companyId && a.BankId == id && !a.IsDeleted, ct);

        if (hasAccounts)
        {
            return Result<bool>.Failure("No tiene permisos para modificar este registro.");
        }

        bool hasBeneficiaryAccounts = await _context.BeneficiaryBankAccounts
            .AnyAsync(a => a.CompanyId == companyId && a.BankId == id && !a.IsDeleted, ct);

        if (hasBeneficiaryAccounts)
        {
            return Result<bool>.Failure("No tiene permisos para modificar este registro.");
        }

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
