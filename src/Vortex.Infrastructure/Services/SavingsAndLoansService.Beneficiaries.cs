using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    public async Task<Result<List<SavingsBeneficiaryDto>>> GetBeneficiariesAsync(
        int companyId,
        int savingsAccountId,
        CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.SavingsBeneficiaries.AsNoTracking()
                .Where(b => b.SavingsAccountId == savingsAccountId && b.CompanyId == companyId && !b.IsDeleted)
                .OrderBy(b => b.FullName)
                .Select(b => new SavingsBeneficiaryDto(
                    b.Id,
                    b.CompanyId,
                    b.SavingsAccountId,
                    b.FullName,
                    b.Relationship,
                    b.Age,
                    b.AllocationPercentage,
                    b.ContactPhone,
                    b.Status))
                .ToListAsync(ct);

            return Result<List<SavingsBeneficiaryDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar beneficiarios de cuenta {AccountId}", savingsAccountId);
            return Result<List<SavingsBeneficiaryDto>>.Failure($"Error al consultar beneficiarios: {ex.Message}");
        }
    }

    public async Task<Result<SavingsBeneficiaryDto>> SaveBeneficiaryAsync(
        SaveSavingsBeneficiaryRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var account = await _dbContext.EmployeeSavingsAccounts
                .FirstOrDefaultAsync(a => a.Id == request.SavingsAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
                return Result<SavingsBeneficiaryDto>.Failure("La cuenta de caja de ahorro del trabajador no existe.");

            if (account.Status == "AUTORIZADO")
                return Result<SavingsBeneficiaryDto>.Failure("El registro ya se encuentra autorizado y no permite modificaciones.");

            if (request.AllocationPercentage <= 0m || request.AllocationPercentage > 100m)
                return Result<SavingsBeneficiaryDto>.Failure("El porcentaje asignado debe ser mayor a 0 y menor o igual al 100%.");

            if (string.IsNullOrWhiteSpace(request.FullName))
                return Result<SavingsBeneficiaryDto>.Failure("Debe capturar el nombre completo del beneficiario.");

            var currentActiveBeneficiaries = await _dbContext.SavingsBeneficiaries
                .Where(b => b.SavingsAccountId == request.SavingsAccountId && b.CompanyId == companyId && !b.IsDeleted && (request.Id == null || b.Id != request.Id.Value))
                .ToListAsync(ct);

            var totalAccumulated = currentActiveBeneficiaries.Sum(b => b.AllocationPercentage);
            if (totalAccumulated + request.AllocationPercentage > 100m)
                return Result<SavingsBeneficiaryDto>.Failure("El porcentaje acumulado de beneficiarios no puede exceder el 100%.");

            SavingsBeneficiary? beneficiary;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                beneficiary = await _dbContext.SavingsBeneficiaries
                    .FirstOrDefaultAsync(b => b.Id == request.Id.Value && b.SavingsAccountId == request.SavingsAccountId && b.CompanyId == companyId && !b.IsDeleted, ct);

                if (beneficiary == null)
                    return Result<SavingsBeneficiaryDto>.Failure("El beneficiario especificado no existe.");

                beneficiary.FullName = request.FullName.Trim();
                beneficiary.Relationship = request.Relationship.Trim();
                beneficiary.Age = request.Age;
                beneficiary.AllocationPercentage = request.AllocationPercentage;
                beneficiary.ContactPhone = request.ContactPhone?.Trim();
                beneficiary.UpdatedAtUtc = DateTime.UtcNow;
                beneficiary.UpdatedBy = user;
            }
            else
            {
                beneficiary = new SavingsBeneficiary
                {
                    CompanyId = companyId,
                    SavingsAccountId = request.SavingsAccountId,
                    FullName = request.FullName.Trim(),
                    Relationship = request.Relationship.Trim(),
                    Age = request.Age,
                    AllocationPercentage = request.AllocationPercentage,
                    ContactPhone = request.ContactPhone?.Trim(),
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.SavingsBeneficiaries.Add(beneficiary);
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<SavingsBeneficiaryDto>.Success(new SavingsBeneficiaryDto(
                beneficiary.Id,
                beneficiary.CompanyId,
                beneficiary.SavingsAccountId,
                beneficiary.FullName,
                beneficiary.Relationship,
                beneficiary.Age,
                beneficiary.AllocationPercentage,
                beneficiary.ContactPhone,
                beneficiary.Status));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar beneficiario para cuenta {AccountId}", request.SavingsAccountId);
            return Result<SavingsBeneficiaryDto>.Failure($"Error al guardar beneficiario: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteBeneficiaryAsync(
        int beneficiaryId,
        int savingsAccountId,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var account = await _dbContext.EmployeeSavingsAccounts
                .FirstOrDefaultAsync(a => a.Id == savingsAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
                return Result<bool>.Failure("La cuenta de caja de ahorro del trabajador no existe.");

            if (account.Status == "AUTORIZADO")
                return Result<bool>.Failure("El registro ya se encuentra autorizado y no permite modificaciones.");

            var beneficiary = await _dbContext.SavingsBeneficiaries
                .FirstOrDefaultAsync(b => b.Id == beneficiaryId && b.SavingsAccountId == savingsAccountId && b.CompanyId == companyId && !b.IsDeleted, ct);

            if (beneficiary == null)
                return Result<bool>.Failure("El beneficiario especificado no existe.");

            beneficiary.IsDeleted = true;
            beneficiary.Status = "BAJA";
            beneficiary.DeletedAtUtc = DateTime.UtcNow;
            beneficiary.DeletedBy = user;

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar beneficiario {BeneficiaryId}", beneficiaryId);
            return Result<bool>.Failure($"Error al eliminar beneficiario: {ex.Message}");
        }
    }
}
