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

public partial class SavingsAndLoansService
{
    public async Task<Result<IReadOnlyList<PrestamoTypeCatalogLegacyDto>>> GetLoanAgreementTypesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PrestamoTypeCatalogLegacyDto>>.Failure("Empresa requerida.");

        var types = await _dbContext.LoanAgreementTypes
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.IsActive && !t.IsDeleted)
            .OrderBy(t => t.ConceptName)
            .Select(t => new PrestamoTypeCatalogLegacyDto(
                t.Id,
                t.Code,
                t.ConceptName,
                t.Description,
                t.MaxAmount,
                t.MaxInstallments,
                t.DeductionFrequency.ToString().ToUpperInvariant()))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PrestamoTypeCatalogLegacyDto>>.Success(types);
    }

    public async Task<Result<PrestamoLegacyDto>> GetPrestamoLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PrestamoLegacyDto>.Failure("Empresa requerida.");

        var item = await _dbContext.OperatorLoanAgreements
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (item == null)
            return Result<PrestamoLegacyDto>.Failure("Préstamo no encontrado.");

        return Result<PrestamoLegacyDto>.Success(MapPrestamoLegacyDto(item));
    }

    public async Task<Result<PrestamoLegacyOperationResultDto>> SavePrestamoLegacyAsync(
        int companyId,
        SavePrestamoLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PrestamoLegacyOperationResultDto>.Failure("Empresa requerida.");

        if (request.OperatorId <= 0 || request.ConceptTypeId <= 0 || request.TotalAmount <= 0 || request.InstallmentsCount <= 0)
            return Result<PrestamoLegacyOperationResultDto>.Failure("No se pudo guardar, por favor contacte a soporte");

        var loanType = await _dbContext.LoanAgreementTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.ConceptTypeId && t.CompanyId == companyId && t.IsActive && !t.IsDeleted, ct);

        if (loanType == null)
            return Result<PrestamoLegacyOperationResultDto>.Failure("No se pudo guardar, por favor contacte a soporte");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var freq = string.IsNullOrWhiteSpace(request.Frequency) ? "SEMANAL" : request.Frequency.Trim().ToUpperInvariant();
        OperatorLoanAgreement? agreement;

        if (request.Id > 0)
        {
            agreement = await _dbContext.OperatorLoanAgreements
                .Include(a => a.PromissoryNotes)
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (agreement == null)
                return Result<PrestamoLegacyOperationResultDto>.Failure("No se pudo guardar, por favor contacte a soporte");

            agreement.OperatorId = request.OperatorId;
            agreement.OperatorName = request.OperatorName.Trim();
            agreement.ConceptTypeId = loanType.Id;
            agreement.ConceptTypeName = loanType.ConceptName;
            agreement.UnitId = request.UnitId;
            agreement.UnitEconomicNumber = request.UnitEconomicNumber?.Trim() ?? string.Empty;
            agreement.AgreementDateUtc = request.AgreementDateUtc;
            agreement.TotalAmount = Math.Round(request.TotalAmount, 2, MidpointRounding.AwayFromZero);
            agreement.InstallmentsCount = request.InstallmentsCount;
            agreement.Frequency = freq;
            agreement.StartDateUtc = request.StartDateUtc;
            agreement.Comments = request.Comments?.Trim() ?? string.Empty;
            agreement.UpdatedAtUtc = now;
            agreement.UpdatedBy = actor;

            foreach (var oldNote in agreement.PromissoryNotes.Where(n => !n.IsDeleted))
            {
                oldNote.IsDeleted = true;
                oldNote.DeletedAtUtc = now;
                oldNote.DeletedBy = actor;
            }
        }
        else
        {
            var nextFolio = (await _dbContext.OperatorLoanAgreements
                .Where(a => a.CompanyId == companyId)
                .Select(a => (int?)a.AgreementFolio)
                .MaxAsync(ct) ?? 0) + 1;

            agreement = new OperatorLoanAgreement
            {
                CompanyId = companyId,
                AgreementFolio = nextFolio,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName.Trim(),
                ConceptTypeId = loanType.Id,
                ConceptTypeName = loanType.ConceptName,
                UnitId = request.UnitId,
                UnitEconomicNumber = request.UnitEconomicNumber?.Trim() ?? string.Empty,
                AgreementDateUtc = request.AgreementDateUtc,
                TotalAmount = Math.Round(request.TotalAmount, 2, MidpointRounding.AwayFromZero),
                PaidOrBackedAmount = 0m,
                InstallmentsCount = request.InstallmentsCount,
                Frequency = freq,
                StartDateUtc = request.StartDateUtc,
                Comments = request.Comments?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.OperatorLoanAgreements.Add(agreement);
        }

        BuildLoanInstallmentNotes(agreement, actor, now);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PrestamoLegacyOperationResultDto>.Success(
            new PrestamoLegacyOperationResultDto(agreement.Id, "Guardado Correctamente", MapPrestamoLegacyDto(agreement)));
    }

    public async Task<Result<string>> DeletePrestamoLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var agreement = await _dbContext.OperatorLoanAgreements
            .Include(a => a.PromissoryNotes)
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (agreement == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        agreement.Status = "CANCELADO";
        agreement.IsDeleted = true;
        agreement.DeletedAtUtc = now;
        agreement.DeletedBy = actor;
        agreement.UpdatedAtUtc = now;
        agreement.UpdatedBy = actor;

        foreach (var note in agreement.PromissoryNotes.Where(n => !n.IsDeleted))
        {
            note.Status = "CANCELADO";
            note.IsDeleted = true;
            note.DeletedAtUtc = now;
            note.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado Correctamente");
    }

    private static void BuildLoanInstallmentNotes(OperatorLoanAgreement agreement, string actor, DateTime now)
    {
        var baseInstallment = Math.Round(agreement.TotalAmount / agreement.InstallmentsCount, 2, MidpointRounding.AwayFromZero);
        decimal accumulated = 0m;

        for (int i = 1; i <= agreement.InstallmentsCount; i++)
        {
            var amount = i == agreement.InstallmentsCount
                ? Math.Round(agreement.TotalAmount - accumulated, 2, MidpointRounding.AwayFromZero)
                : baseInstallment;
            if (amount < 0m) amount = 0m;
            accumulated += amount;

            var dueDate = agreement.Frequency switch
            {
                "MENSUAL" => agreement.StartDateUtc.AddMonths(i - 1),
                "QUINCENAL" => agreement.StartDateUtc.AddDays((i - 1) * 15),
                _ => agreement.StartDateUtc.AddDays((i - 1) * 7)
            };

            agreement.PromissoryNotes.Add(new OperatorAgreementPromissoryNote
            {
                CompanyId = agreement.CompanyId,
                PromissoryNumber = i,
                NoteType = agreement.Frequency,
                DueDateUtc = dueDate,
                Amount = amount,
                Balance = amount,
                Status = "PENDIENTE",
                CreatedAtUtc = now,
                CreatedBy = actor
            });
        }
    }

    private static PrestamoLegacyDto MapPrestamoLegacyDto(OperatorLoanAgreement a) =>
        new(
            a.Id,
            a.CompanyId,
            a.AgreementFolio,
            a.ConceptTypeId,
            a.ConceptTypeName,
            a.OperatorId,
            a.OperatorName,
            a.UnitId,
            a.UnitEconomicNumber,
            a.AgreementDateUtc,
            a.TotalAmount,
            a.PaidOrBackedAmount,
            a.InstallmentsCount,
            a.Frequency,
            a.StartDateUtc,
            a.Comments,
            a.Status);
}
