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

public partial class PayrollCompensationService
{
    public async Task<Result<TraineeSchoolPayrollConceptLegacyDto>> SaveTraineeSchoolPayrollConceptLegacyAsync(
        SaveTraineeSchoolPayrollConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<TraineeSchoolPayrollConceptLegacyDto>.Failure("La solicitud de concepto de escuela no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<TraineeSchoolPayrollConceptLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<TraineeSchoolPayrollConceptLegacyDto>.Failure("El nombre del concepto de escuelita es obligatorio.");

        TraineeSchoolPayrollConceptRecord? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.TraineeSchoolPayrollConceptRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<TraineeSchoolPayrollConceptLegacyDto>.Failure($"No se encontró el concepto con ID {request.Id.Value}.");

            entity.ConceptName = request.ConceptName.Trim();
            entity.IsPerception = request.IsPerception;
            entity.IsExpense = request.IsExpense;
            entity.IsAdvance = request.IsAdvance;
            entity.IsDeduction = request.IsDeduction;
            entity.IsPromissoryNoteRelated = request.IsPromissoryNoteRelated;
            entity.RequiresVoucher = request.RequiresVoucher;
            entity.BreakdownTax = request.BreakdownTax;
            entity.Diot = request.Diot;
            entity.IvaExempt = request.IvaExempt;
            entity.IvaZero = request.IvaZero;
            entity.Iva11 = request.Iva11;
            entity.Iva16 = request.Iva16;
            entity.IsrPercentage = request.IsrPercentage;
            entity.RetIvaPercentage = request.RetIvaPercentage;
            entity.Ieps = request.Ieps;
            entity.Bitacora = request.Bitacora;
            entity.Viaje = request.Viaje;
            entity.Liquidacion = request.Liquidacion;
            entity.GastoExt = request.GastoExt;
            entity.ClaveReporteCfdi = request.ClaveReporteCfdi?.Trim();
            entity.IsTaxable = request.IsTaxable;
            entity.IsIncome = request.IsIncome;
            entity.RelatedAccountId = request.RelatedAccountId;
            entity.AccountNumber = request.AccountNumber?.Trim();
            entity.AccountName = request.AccountName?.Trim();
            entity.Code = request.Code?.Trim();
            entity.AnnualDeductionId = request.AnnualDeductionId;
            entity.GroupDeductionId = request.GroupDeductionId;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new TraineeSchoolPayrollConceptRecord
            {
                CompanyId = request.CompanyId,
                ConceptName = request.ConceptName.Trim(),
                IsPerception = request.IsPerception,
                IsExpense = request.IsExpense,
                IsAdvance = request.IsAdvance,
                IsDeduction = request.IsDeduction,
                IsPromissoryNoteRelated = request.IsPromissoryNoteRelated,
                RequiresVoucher = request.RequiresVoucher,
                BreakdownTax = request.BreakdownTax,
                Diot = request.Diot,
                IvaExempt = request.IvaExempt,
                IvaZero = request.IvaZero,
                Iva11 = request.Iva11,
                Iva16 = request.Iva16,
                IsrPercentage = request.IsrPercentage,
                RetIvaPercentage = request.RetIvaPercentage,
                Ieps = request.Ieps,
                Bitacora = request.Bitacora,
                Viaje = request.Viaje,
                Liquidacion = request.Liquidacion,
                GastoExt = request.GastoExt,
                ClaveReporteCfdi = request.ClaveReporteCfdi?.Trim(),
                IsTaxable = request.IsTaxable,
                IsIncome = request.IsIncome,
                RelatedAccountId = request.RelatedAccountId,
                AccountNumber = request.AccountNumber?.Trim(),
                AccountName = request.AccountName?.Trim(),
                Code = request.Code?.Trim(),
                AnnualDeductionId = request.AnnualDeductionId,
                GroupDeductionId = request.GroupDeductionId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _context.TraineeSchoolPayrollConceptRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        var dto = new TraineeSchoolPayrollConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ConceptName,
            entity.IsPerception,
            entity.IsExpense,
            entity.IsAdvance,
            entity.IsDeduction,
            entity.IsPromissoryNoteRelated,
            entity.RequiresVoucher,
            entity.BreakdownTax,
            entity.Diot,
            entity.IvaExempt,
            entity.IvaZero,
            entity.Iva11,
            entity.Iva16,
            entity.IsrPercentage,
            entity.RetIvaPercentage,
            entity.Ieps,
            entity.Bitacora,
            entity.Viaje,
            entity.Liquidacion,
            entity.GastoExt,
            entity.ClaveReporteCfdi,
            entity.IsTaxable,
            entity.IsIncome,
            entity.RelatedAccountId,
            entity.AccountNumber,
            entity.AccountName,
            entity.Code,
            entity.AnnualDeductionId,
            entity.GroupDeductionId,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<TraineeSchoolPayrollConceptLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteTraineeSchoolPayrollConceptLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _context.TraineeSchoolPayrollConceptRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró el concepto de escuela con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {id} fue Eliminado!.");
    }

    public async Task<Result<TraineeSchoolPayrollConceptLegacyDto>> GetTraineeSchoolPayrollConceptByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<TraineeSchoolPayrollConceptLegacyDto>.Failure("Identificadores inválidos.");

        var entity = await _context.TraineeSchoolPayrollConceptRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<TraineeSchoolPayrollConceptLegacyDto>.Failure($"No se encontró el concepto con ID {id}.");

        var dto = new TraineeSchoolPayrollConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ConceptName,
            entity.IsPerception,
            entity.IsExpense,
            entity.IsAdvance,
            entity.IsDeduction,
            entity.IsPromissoryNoteRelated,
            entity.RequiresVoucher,
            entity.BreakdownTax,
            entity.Diot,
            entity.IvaExempt,
            entity.IvaZero,
            entity.Iva11,
            entity.Iva16,
            entity.IsrPercentage,
            entity.RetIvaPercentage,
            entity.Ieps,
            entity.Bitacora,
            entity.Viaje,
            entity.Liquidacion,
            entity.GastoExt,
            entity.ClaveReporteCfdi,
            entity.IsTaxable,
            entity.IsIncome,
            entity.RelatedAccountId,
            entity.AccountNumber,
            entity.AccountName,
            entity.Code,
            entity.AnnualDeductionId,
            entity.GroupDeductionId,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<TraineeSchoolPayrollConceptLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TraineeSchoolPayrollConceptLegacyDto>>> GetTraineeSchoolPayrollConceptsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TraineeSchoolPayrollConceptLegacyDto>>.Failure("El identificador de empresa debe ser mayor a 0.");

        var list = await _context.TraineeSchoolPayrollConceptRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.ConceptName)
            .Select(x => new TraineeSchoolPayrollConceptLegacyDto(
                x.Id,
                x.CompanyId,
                x.ConceptName,
                x.IsPerception,
                x.IsExpense,
                x.IsAdvance,
                x.IsDeduction,
                x.IsPromissoryNoteRelated,
                x.RequiresVoucher,
                x.BreakdownTax,
                x.Diot,
                x.IvaExempt,
                x.IvaZero,
                x.Iva11,
                x.Iva16,
                x.IsrPercentage,
                x.RetIvaPercentage,
                x.Ieps,
                x.Bitacora,
                x.Viaje,
                x.Liquidacion,
                x.GastoExt,
                x.ClaveReporteCfdi,
                x.IsTaxable,
                x.IsIncome,
                x.RelatedAccountId,
                x.AccountNumber,
                x.AccountName,
                x.Code,
                x.AnnualDeductionId,
                x.GroupDeductionId,
                x.CreatedAtUtc,
                x.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TraineeSchoolPayrollConceptLegacyDto>>.Success(list);
    }
}
