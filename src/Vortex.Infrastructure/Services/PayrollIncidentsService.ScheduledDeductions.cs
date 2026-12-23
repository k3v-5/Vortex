using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PayrollIncidentsService
{
    public async Task<Result<List<IndividualScheduledBonusDeductionDto>>> GetScheduledBonusDeductionsAsync(int companyId, int? employeeId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _context.IndividualScheduledBonusDeductions.Where(x => x.CompanyId == companyId);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(x => x.EmployeeId == employeeId.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(x => x.Status == status);

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new IndividualScheduledBonusDeductionDto(
                x.Id, x.CompanyId, x.EmployeeId, x.EmployeeCode, x.EmployeeFullName,
                x.ConceptId, x.ConceptName, x.ConceptType, x.TotalOriginalAmount,
                x.CurrentBalance, x.InstallmentAmount, x.InstallmentsTotal,
                x.InstallmentsApplied, x.Frequency, x.StartDate, x.EndDate,
                x.Status, x.Comments
            ))
            .ToListAsync(ct);

        return Result<List<IndividualScheduledBonusDeductionDto>>.Success(list);
    }

    public async Task<Result<IndividualScheduledBonusDeductionDto>> GetScheduledBonusDeductionByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var item = await _context.IndividualScheduledBonusDeductions
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (item == null)
            return Result<IndividualScheduledBonusDeductionDto>.Failure("Concepto programado no encontrado.");

        return Result<IndividualScheduledBonusDeductionDto>.Success(new IndividualScheduledBonusDeductionDto(
            item.Id, item.CompanyId, item.EmployeeId, item.EmployeeCode, item.EmployeeFullName,
            item.ConceptId, item.ConceptName, item.ConceptType, item.TotalOriginalAmount,
            item.CurrentBalance, item.InstallmentAmount, item.InstallmentsTotal,
            item.InstallmentsApplied, item.Frequency, item.StartDate, item.EndDate,
            item.Status, item.Comments
        ));
    }

    public async Task<Result<IndividualScheduledBonusDeductionDto>> CreateScheduledBonusDeductionAsync(int companyId, CreateIndividualScheduledBonusDeductionRequest request, string user, CancellationToken ct = default)
    {
        var entity = new IndividualScheduledBonusDeduction
        {
            CompanyId = companyId,
            EmployeeId = request.EmployeeId,
            EmployeeCode = request.EmployeeCode.Trim(),
            EmployeeFullName = request.EmployeeFullName.Trim(),
            ConceptId = request.ConceptId,
            ConceptName = request.ConceptName.Trim(),
            ConceptType = request.ConceptType,
            TotalOriginalAmount = request.TotalOriginalAmount,
            CurrentBalance = request.TotalOriginalAmount,
            InstallmentAmount = request.InstallmentAmount,
            InstallmentsTotal = request.InstallmentsTotal,
            InstallmentsApplied = 0,
            Frequency = request.Frequency,
            StartDate = request.StartDate,
            Status = "Active",
            Comments = request.Comments,
            CreatedBy = user,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _context.IndividualScheduledBonusDeductions.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);

        return Result<IndividualScheduledBonusDeductionDto>.Success(new IndividualScheduledBonusDeductionDto(
            entity.Id, entity.CompanyId, entity.EmployeeId, entity.EmployeeCode, entity.EmployeeFullName,
            entity.ConceptId, entity.ConceptName, entity.ConceptType, entity.TotalOriginalAmount,
            entity.CurrentBalance, entity.InstallmentAmount, entity.InstallmentsTotal,
            entity.InstallmentsApplied, entity.Frequency, entity.StartDate, entity.EndDate,
            entity.Status, entity.Comments
        ));
    }

    public async Task<Result<List<IndividualBonusDeductionAdjustmentDto>>> GetAdjustmentsByScheduledIdAsync(int scheduledId, int companyId, CancellationToken ct = default)
    {
        var list = await _context.IndividualBonusDeductionAdjustments
            .Where(x => x.CompanyId == companyId && x.ScheduledBonusDeductionId == scheduledId)
            .OrderByDescending(x => x.AuthorizedAtUtc)
            .Select(x => new IndividualBonusDeductionAdjustmentDto(
                x.Id, x.CompanyId, x.ScheduledBonusDeductionId, x.EmployeeId,
                x.EmployeeCode, x.EmployeeFullName, x.AdjustmentType,
                x.AdjustmentAmount, x.PreviousBalance, x.NewBalance,
                x.PayrollPeriodId, x.PeriodCode, x.Reason, x.AuthorizedBy,
                x.AuthorizedAtUtc, x.Status
            ))
            .ToListAsync(ct);

        return Result<List<IndividualBonusDeductionAdjustmentDto>>.Success(list);
    }

    public async Task<Result<IndividualBonusDeductionAdjustmentDto>> ApplyIndividualAdjustmentAsync(int companyId, ApplyIndividualAdjustmentRequest request, CancellationToken ct = default)
    {
        var scheduled = await _context.IndividualScheduledBonusDeductions
            .FirstOrDefaultAsync(x => x.Id == request.ScheduledBonusDeductionId && x.CompanyId == companyId, ct);

        if (scheduled == null)
            return Result<IndividualBonusDeductionAdjustmentDto>.Failure("El concepto programado especificado no existe.");

        var policy = GetPolicy(companyId);

        if (request.AdjustmentAmount <= 0)
            return Result<IndividualBonusDeductionAdjustmentDto>.Failure("Debe ingresar un abono mayor a 0 para poder continuar.");

        if (request.AdjustmentType is "Credit" or "Pardon" && request.AdjustmentAmount > scheduled.CurrentBalance)
            return Result<IndividualBonusDeductionAdjustmentDto>.Failure("El abono no puede ser mayor al saldo pendiente por aplicar");

        if (request.AdjustmentAmount >= policy.RequireHmacAdjustmentAmountThreshold)
        {
            if (string.IsNullOrWhiteSpace(request.HmacToken))
                return Result<IndividualBonusDeductionAdjustmentDto>.Failure($"La política de la empresa requiere token de autorización gerencial para ajustes superiores a ${policy.RequireHmacAdjustmentAmountThreshold:N2} MXN.");
        }

        if (!policy.ValidateManualAdjustment(scheduled.CurrentBalance, request.AdjustmentAmount, request.AdjustmentType, out var valError))
            return Result<IndividualBonusDeductionAdjustmentDto>.Failure(valError);

        var prevBalance = scheduled.CurrentBalance;
        var newBalance = request.AdjustmentType switch
        {
            "Credit" or "Pardon" => Math.Max(0, prevBalance - request.AdjustmentAmount),
            "Debit" => prevBalance + request.AdjustmentAmount,
            "ManualOverride" => request.AdjustmentAmount,
            _ => prevBalance
        };

        scheduled.CurrentBalance = newBalance;
        if (newBalance == 0)
        {
            scheduled.Status = "Completed";
            scheduled.EndDate = DateTime.UtcNow;
        }

        var adj = new IndividualBonusDeductionAdjustmentRecord
        {
            CompanyId = companyId,
            ScheduledBonusDeductionId = scheduled.Id,
            EmployeeId = scheduled.EmployeeId,
            EmployeeCode = scheduled.EmployeeCode,
            EmployeeFullName = scheduled.EmployeeFullName,
            AdjustmentType = request.AdjustmentType,
            AdjustmentAmount = request.AdjustmentAmount,
            PreviousBalance = prevBalance,
            NewBalance = newBalance,
            PayrollPeriodId = request.PayrollPeriodId,
            PeriodCode = request.PeriodCode,
            Reason = request.Reason.Trim(),
            AuthorizedBy = request.AuthorizedBy.Trim(),
            AuthorizedAtUtc = DateTime.UtcNow,
            Status = "APPLIED"
        };

        await _context.IndividualBonusDeductionAdjustments.AddAsync(adj, ct);
        await _context.PayrollIncidentsAuditLogs.AddAsync(new PayrollIncidentsAuditLog
        {
            CompanyId = companyId,
            ActionType = "APPLY_INDIVIDUAL_ADJUSTMENT",
            EntityName = "IndividualScheduledBonusDeduction",
            EntityId = scheduled.Id,
            OldValuesJson = JsonSerializer.Serialize(new { Balance = prevBalance }),
            NewValuesJson = JsonSerializer.Serialize(new { Balance = newBalance, Request = request }),
            PerformedBy = request.AuthorizedBy,
            AuditTimestampUtc = DateTime.UtcNow,
            HmacSignature = request.HmacToken
        }, ct);

        await _context.SaveChangesAsync(ct);

        return Result<IndividualBonusDeductionAdjustmentDto>.Success(new IndividualBonusDeductionAdjustmentDto(
            adj.Id, adj.CompanyId, adj.ScheduledBonusDeductionId, adj.EmployeeId,
            adj.EmployeeCode, adj.EmployeeFullName, adj.AdjustmentType,
            adj.AdjustmentAmount, adj.PreviousBalance, adj.NewBalance,
            adj.PayrollPeriodId, adj.PeriodCode, adj.Reason, adj.AuthorizedBy,
            adj.AuthorizedAtUtc, adj.Status
        ));
    }

    public async Task<Result<IndividualBonusDeductionAdjustmentDto>> GetAdjustmentByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var adj = await _context.IndividualBonusDeductionAdjustments
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (adj == null)
            return Result<IndividualBonusDeductionAdjustmentDto>.Failure("Ajuste individual no encontrado.");

        return Result<IndividualBonusDeductionAdjustmentDto>.Success(new IndividualBonusDeductionAdjustmentDto(
            adj.Id, adj.CompanyId, adj.ScheduledBonusDeductionId, adj.EmployeeId,
            adj.EmployeeCode, adj.EmployeeFullName, adj.AdjustmentType,
            adj.AdjustmentAmount, adj.PreviousBalance, adj.NewBalance,
            adj.PayrollPeriodId, adj.PeriodCode, adj.Reason, adj.AuthorizedBy,
            adj.AuthorizedAtUtc, adj.Status
        ));
    }

    public async Task<Result<bool>> DeleteAdjustmentAsync(int id, int companyId, string user, CancellationToken ct = default)
    {
        var adj = await _context.IndividualBonusDeductionAdjustments
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (adj == null)
            return Result<bool>.Failure("Ajuste individual no encontrado.");

        var scheduled = await _context.IndividualScheduledBonusDeductions
            .FirstOrDefaultAsync(x => x.Id == adj.ScheduledBonusDeductionId && x.CompanyId == companyId, ct);

        if (scheduled != null)
        {
            if (adj.AdjustmentType is "Credit" or "Pardon")
            {
                scheduled.CurrentBalance += adj.AdjustmentAmount;
                if (scheduled.CurrentBalance > 0 && scheduled.Status == "Completed")
                {
                    scheduled.Status = "Active";
                    scheduled.EndDate = null;
                }
            }
            else if (adj.AdjustmentType is "Debit")
            {
                scheduled.CurrentBalance = Math.Max(0, scheduled.CurrentBalance - adj.AdjustmentAmount);
            }
            scheduled.UpdatedAtUtc = DateTime.UtcNow;
            scheduled.UpdatedBy = user;
        }

        adj.IsDeleted = true;
        adj.DeletedAtUtc = DateTime.UtcNow;
        adj.DeletedBy = user;

        await _context.PayrollIncidentsAuditLogs.AddAsync(new PayrollIncidentsAuditLog
        {
            CompanyId = companyId,
            ActionType = "DELETE_INDIVIDUAL_ADJUSTMENT",
            EntityName = "IndividualBonusDeductionAdjustmentRecord",
            EntityId = adj.Id,
            OldValuesJson = JsonSerializer.Serialize(new { adj.Id, adj.AdjustmentAmount, adj.AdjustmentType }),
            NewValuesJson = JsonSerializer.Serialize(new { IsDeleted = true, DeletedBy = user }),
            PerformedBy = user,
            AuditTimestampUtc = DateTime.UtcNow
        }, ct);

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
