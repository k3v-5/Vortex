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

public partial class OperatorTripSettlementService
{
    public Task<Result<BeneficiaryOperatorInfoDto>> GetSalaryMatrixBeneficiaryInfoLegacyAsync(
        int companyId,
        int beneficiaryId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Result<BeneficiaryOperatorInfoDto>.Success(
            new BeneficiaryOperatorInfoDto(beneficiaryId, $"OPERADOR BENEFICIARIO {beneficiaryId}")));
    }

    public async Task<Result<IReadOnlyList<OperatorSalaryMatrixRuleDto>>> ListSalaryMatrixRulesLegacyAsync(
        int companyId,
        int beneficiaryId,
        CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.OperatorSalaryMatrixRuleRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.BeneficiaryId == beneficiaryId)
            .OrderBy(r => r.InitialKm)
            .Select(r => MapToSalaryMatrixRuleDto(r))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OperatorSalaryMatrixRuleDto>>.Success(list);
    }

    public async Task<Result<OperatorSalaryMatrixRuleDto>> SaveSalaryMatrixRuleLegacyAsync(
        int companyId,
        SaveOperatorSalaryMatrixRuleRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.BeneficiaryId <= 0)
        {
            return Result<OperatorSalaryMatrixRuleDto>.Failure("El beneficiario es obligatorio.");
        }

        if (request.Id is null or 0)
        {
            var newRecord = new OperatorSalaryMatrixRuleRecord
            {
                CompanyId = companyId,
                BeneficiaryId = request.BeneficiaryId,
                BeneficiaryName = $"OPERADOR BENEFICIARIO {request.BeneficiaryId}",
                EffectiveFromDate = request.EffectiveFromDate,
                InitialKm = request.InitialKm,
                FinalKm = request.FinalKm,
                LoadedGuaranteedSalary = request.LoadedGuaranteedSalary,
                EmptyGuaranteedSalary = request.EmptyGuaranteedSalary,
                AssistantGuaranteedSalary = request.AssistantGuaranteedSalary,
                AssistantEmptyGuaranteedSalary = request.AssistantEmptyGuaranteedSalary,
                LeadOperatorPercentage = request.LeadOperatorPercentage,
                AssistantOperatorPercentage = request.AssistantOperatorPercentage,
                LeadOperatorLoadedKmRate = request.LeadOperatorLoadedKmRate,
                LeadOperatorEmptyKmRate = request.LeadOperatorEmptyKmRate,
                AssistantLoadedKmRate = request.AssistantLoadedKmRate,
                AssistantEmptyKmRate = request.AssistantEmptyKmRate,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.OperatorSalaryMatrixRuleRecords.AddAsync(newRecord, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<OperatorSalaryMatrixRuleDto>.Success(MapToSalaryMatrixRuleDto(newRecord));
        }
        else
        {
            var existing = await _dbContext.OperatorSalaryMatrixRuleRecords
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == request.Id.Value, cancellationToken);

            if (existing == null)
            {
                return Result<OperatorSalaryMatrixRuleDto>.Failure("Regla no encontrada para actualizar.");
            }

            existing.BeneficiaryId = request.BeneficiaryId;
            existing.EffectiveFromDate = request.EffectiveFromDate;
            existing.InitialKm = request.InitialKm;
            existing.FinalKm = request.FinalKm;
            existing.LoadedGuaranteedSalary = request.LoadedGuaranteedSalary;
            existing.EmptyGuaranteedSalary = request.EmptyGuaranteedSalary;
            existing.AssistantGuaranteedSalary = request.AssistantGuaranteedSalary;
            existing.AssistantEmptyGuaranteedSalary = request.AssistantEmptyGuaranteedSalary;
            existing.LeadOperatorPercentage = request.LeadOperatorPercentage;
            existing.AssistantOperatorPercentage = request.AssistantOperatorPercentage;
            existing.LeadOperatorLoadedKmRate = request.LeadOperatorLoadedKmRate;
            existing.LeadOperatorEmptyKmRate = request.LeadOperatorEmptyKmRate;
            existing.AssistantLoadedKmRate = request.AssistantLoadedKmRate;
            existing.AssistantEmptyKmRate = request.AssistantEmptyKmRate;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<OperatorSalaryMatrixRuleDto>.Success(MapToSalaryMatrixRuleDto(existing));
        }
    }

    public async Task<Result<string>> DeleteSalaryMatrixRuleLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.OperatorSalaryMatrixRuleRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == id, cancellationToken);

        if (record == null)
        {
            return Result<string>.Failure("Regla no encontrada.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Registro Eliminado Exitosamente");
    }

    private static OperatorSalaryMatrixRuleDto MapToSalaryMatrixRuleDto(OperatorSalaryMatrixRuleRecord r)
    {
        return new OperatorSalaryMatrixRuleDto(
            r.Id,
            r.CompanyId,
            r.BeneficiaryId,
            r.BeneficiaryName,
            r.EffectiveFromDate,
            r.InitialKm,
            r.FinalKm,
            r.LoadedGuaranteedSalary,
            r.EmptyGuaranteedSalary,
            r.AssistantGuaranteedSalary,
            r.AssistantEmptyGuaranteedSalary,
            r.LeadOperatorPercentage,
            r.AssistantOperatorPercentage,
            r.LeadOperatorLoadedKmRate,
            r.LeadOperatorEmptyKmRate,
            r.AssistantLoadedKmRate,
            r.AssistantEmptyKmRate);
    }
}
