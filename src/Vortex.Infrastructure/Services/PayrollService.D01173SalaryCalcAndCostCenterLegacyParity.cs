using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<List<PayrollSalarySimulationLegacyDto>>> QueryPayrollSalarySimulationsLegacyAsync(
        int companyId,
        string? workerName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PayrollSalarySimulationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollSalarySimulationLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(workerName))
            query = query.Where(x => x.WorkerName.Contains(workerName.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PayrollSalarySimulationLegacyDto>>.Success(rows.Select(MapSalarySimDto).ToList());
    }

    public async Task<Result<PayrollSalarySimulationLegacyDto>> CalculatePayrollSalarySimulationLegacyAsync(
        CalculatePayrollSalarySimulationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CalculatePayrollSalarySimulationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollSalarySimulationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        // Legacy brwNominaCalculadoraSueldos.aspx.cs Integration Factor formula.
        var factorBase = Math.Round(
            (request.AguinaldoDays / 365m) + ((request.VacationDays * (request.VacationDays / 100m)) / 365m),
            2,
            MidpointRounding.AwayFromZero);
        var integrationFactor = 1m + factorBase;
        var effectiveIsrRate = request.WithheldIsrRatePercent >= 0m ? request.WithheldIsrRatePercent / 100m : 0m;

        var gross = request.GrossPeriodIncome.HasValue && request.GrossPeriodIncome.Value > 0m
            ? request.GrossPeriodIncome.Value
            : SolveGrossForTargetNet(request.TargetNetPeriodIncome!.Value, request.PeriodDays, request.UmaValue, integrationFactor, effectiveIsrRate);

        var (sd, sdi, isr, imss, net) = ComputeNetBreakdown(gross, request.PeriodDays, request.UmaValue, integrationFactor, effectiveIsrRate);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var entity = new PayrollSalarySimulationLegacyRecord
        {
            CompanyId = request.CompanyId,
            WorkerName = request.WorkerName.Trim(),
            PeriodType = string.IsNullOrWhiteSpace(request.PeriodType) ? "MENSUAL" : request.PeriodType.Trim().ToUpperInvariant(),
            PeriodDays = request.PeriodDays,
            UmaValue = request.UmaValue,
            AguinaldoDays = request.AguinaldoDays,
            VacationDays = request.VacationDays,
            VacationBonusPercent = request.VacationBonusPercent,
            DailySalary = sd,
            IntegrationFactor = integrationFactor,
            IntegratedDailySalary = sdi,
            GrossPeriodIncome = Math.Round(gross, 2, MidpointRounding.AwayFromZero),
            WithheldIsrAmount = isr,
            ImssWorkerQuota = imss,
            NetPeriodIncome = net,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.PayrollSalarySimulationLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollSalarySimulationLegacyDto>.Success(MapSalarySimDto(entity));
    }

    public async Task<Result<List<PayrollReceiptCostCenterLegacyDto>>> QueryPayrollReceiptCostCentersLegacyAsync(
        int companyId,
        string? operatorName = null,
        string? payrollNumber = null,
        int? receiptId = null,
        int? payrollCatalogId = null,
        int? periodId = null,
        bool? onlyUnassigned = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PayrollReceiptCostCenterLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollReceiptCostCenterAssignmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(payrollNumber))
            query = query.Where(x => x.PayrollNumber.Contains(payrollNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        if (receiptId.HasValue && receiptId.Value > 0)
            query = query.Where(x => x.ReceiptId == receiptId.Value);
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);
        if (periodId.HasValue && periodId.Value > 0)
            query = query.Where(x => x.PeriodId == periodId.Value);
        if (onlyUnassigned == true)
            query = query.Where(x => x.CostCenterId == 0);

        var rows = await query.OrderBy(x => x.PayrollNumber).ThenBy(x => x.ReceiptId).ToListAsync(ct);
        return Result<List<PayrollReceiptCostCenterLegacyDto>>.Success(rows.Select(MapReceiptCcDto).ToList());
    }

    public async Task<Result<PayrollReceiptCostCenterLegacyDto>> SavePayrollReceiptCostCenterLegacyAsync(
        SavePayrollReceiptCostCenterLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollReceiptCostCenterLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollReceiptCostCenterLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.PayrollReceiptCostCenterAssignmentRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ReceiptId == request.ReceiptId, ct);

        if (entity == null)
        {
            entity = new PayrollReceiptCostCenterAssignmentRecord
            {
                CompanyId = request.CompanyId,
                ReceiptId = request.ReceiptId,
                PayrollNumber = request.PayrollNumber.Trim().ToUpperInvariant(),
                PayrollCatalogId = request.PayrollCatalogId,
                PeriodId = request.PeriodId,
                OperatorName = request.OperatorName.Trim(),
                ReceiptNetAmount = request.ReceiptNetAmount,
                CostCenterId = request.CostCenterId,
                CostCenterCode = request.CostCenterCode.Trim().ToUpperInvariant(),
                CostCenterName = request.CostCenterName.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollReceiptCostCenterAssignmentRecords.Add(entity);
        }
        else
        {
            entity.PayrollNumber = request.PayrollNumber.Trim().ToUpperInvariant();
            entity.PayrollCatalogId = request.PayrollCatalogId;
            entity.PeriodId = request.PeriodId;
            entity.OperatorName = request.OperatorName.Trim();
            entity.ReceiptNetAmount = request.ReceiptNetAmount;
            entity.CostCenterId = request.CostCenterId;
            entity.CostCenterCode = request.CostCenterCode.Trim().ToUpperInvariant();
            entity.CostCenterName = request.CostCenterName.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollReceiptCostCenterLegacyDto>.Success(MapReceiptCcDto(entity));
    }

    public async Task<Result<List<PayrollReceiptCostCenterLegacyDto>>> BatchAssignReceiptCostCenterLegacyAsync(
        BatchAssignReceiptCostCenterLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new BatchAssignReceiptCostCenterLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<PayrollReceiptCostCenterLegacyDto>>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.RecordIds.Distinct().ToList();
        var records = await _dbContext.PayrollReceiptCostCenterAssignmentRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);
        if (records.Count == 0)
            return Result<List<PayrollReceiptCostCenterLegacyDto>>.Failure("No se encontraron recibos seleccionados.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var ccCode = request.CostCenterCode.Trim().ToUpperInvariant();
        var ccName = request.CostCenterName.Trim();

        foreach (var rec in records)
        {
            rec.CostCenterId = request.CostCenterId;
            rec.CostCenterCode = ccCode;
            rec.CostCenterName = ccName;
            rec.UpdatedAtUtc = now;
            rec.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<PayrollReceiptCostCenterLegacyDto>>.Success(records.Select(MapReceiptCcDto).ToList());
    }

    public async Task<Result<PayrollReceiptCostCenterLegacyDto>> ClearPayrollReceiptCostCenterLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PayrollReceiptCostCenterLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.PayrollReceiptCostCenterAssignmentRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PayrollReceiptCostCenterLegacyDto>.Failure("No se encontró el recibo de nómina.", "NOT_FOUND");

        entity.CostCenterId = 0;
        entity.CostCenterCode = string.Empty;
        entity.CostCenterName = string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollReceiptCostCenterLegacyDto>.Success(MapReceiptCcDto(entity));
    }

    private static (decimal Sd, decimal Sdi, decimal Isr, decimal Imss, decimal Net) ComputeNetBreakdown(
        decimal gross,
        int periodDays,
        decimal umaValue,
        decimal integrationFactor,
        decimal isrRate)
    {
        var sd = Math.Round(gross / periodDays, 2, MidpointRounding.AwayFromZero);
        var sdi = Math.Round(sd * integrationFactor, 2, MidpointRounding.AwayFromZero);
        var isr = Math.Round(gross * isrRate, 2, MidpointRounding.AwayFromZero);
        decimal imss = 0m;
        if (sdi > umaValue)
        {
            var imss1 = Math.Round(sdi * periodDays * 0.02375m, 2, MidpointRounding.AwayFromZero);
            var imss2 = sdi > (umaValue * 3m) ? Math.Round((sdi - (umaValue * 3m)) * periodDays * 0.004m, 2, MidpointRounding.AwayFromZero) : 0m;
            imss = imss1 + imss2;
        }
        return (sd, sdi, isr, imss, gross - isr - imss);
    }

    private static decimal SolveGrossForTargetNet(decimal targetNet, int periodDays, decimal umaValue, decimal integrationFactor, decimal isrRate)
    {
        var low = targetNet;
        var high = targetNet * 2.5m;
        for (var i = 0; i < 40; i++)
        {
            var mid = Math.Round((low + high) / 2m, 4, MidpointRounding.AwayFromZero);
            var (_, _, _, _, net) = ComputeNetBreakdown(mid, periodDays, umaValue, integrationFactor, isrRate);
            if (Math.Abs(net - targetNet) <= 0.01m)
                return mid;
            if (net < targetNet) low = mid;
            else high = mid;
        }
        return Math.Round((low + high) / 2m, 2, MidpointRounding.AwayFromZero);
    }

    private static PayrollSalarySimulationLegacyDto MapSalarySimDto(PayrollSalarySimulationLegacyRecord e) =>
        new(
            e.Id, e.CompanyId, e.WorkerName, e.PeriodType, e.PeriodDays, e.UmaValue,
            e.AguinaldoDays, e.VacationDays, e.VacationBonusPercent,
            e.DailySalary, e.IntegrationFactor, e.IntegratedDailySalary,
            e.GrossPeriodIncome, e.WithheldIsrAmount, e.ImssWorkerQuota, e.NetPeriodIncome);

    private static PayrollReceiptCostCenterLegacyDto MapReceiptCcDto(PayrollReceiptCostCenterAssignmentRecord e) =>
        new(
            e.Id, e.CompanyId, e.ReceiptId, e.PayrollNumber, e.PayrollCatalogId, e.PeriodId,
            e.OperatorName, e.ReceiptNetAmount, e.CostCenterId, e.CostCenterCode, e.CostCenterName);
}
