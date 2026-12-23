using System;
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
    public async Task<Result<PayrollRegularListaRayaSummaryLegacyDto>> QueryPayrollRegularListaRayaLegacyAsync(
        int companyId,
        int? periodId = null,
        string? payrollNumber = null,
        string? employeeName = null,
        string? rfc = null,
        int? payrollCatalogId = null,
        int? fiscalScheme = null,
        int? departmentId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollRegularListaRayaSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollRegularListaRayaLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (periodId.HasValue && periodId.Value > 0)
            query = query.Where(x => x.PeriodId == periodId.Value);
        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var p = payrollNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.PayrollNumber.ToUpper().Contains(p));
        }
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }
        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var r = rfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.Rfc.ToUpper().Contains(r));
        }
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);
        if (fiscalScheme is 1 or 2)
            query = query.Where(x => x.FiscalScheme == fiscalScheme.Value);
        if (departmentId.HasValue && departmentId.Value > 0)
            query = query.Where(x => x.DepartmentId == departmentId.Value);

        var rows = await query.OrderBy(x => x.DepartmentName).ThenBy(x => x.PayrollNumber).ThenBy(x => x.EmployeeName).ToListAsync(ct);
        var items = rows.Select(MapRegularListaRayaDto).ToList();
        var descriptor = $"Recibo_Lista_Raya.rpt|P={periodId ?? 0}|OP={employeeName ?? ""}|C={companyId}|NN={payrollNumber ?? ""}|N={payrollCatalogId ?? 0}|F={fiscalScheme ?? 3}";

        return Result<PayrollRegularListaRayaSummaryLegacyDto>.Success(new PayrollRegularListaRayaSummaryLegacyDto(
            items.Count,
            Math.Round(items.Sum(i => i.RegularSalaryPerceptions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.OtherPerceptions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.TotalPerceptions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.WithheldIsrAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.ImssEmployeeAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.TotalDeductions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.NetPayAmount), 2, MidpointRounding.AwayFromZero),
            descriptor,
            items));
    }

    public async Task<Result<PayrollRegularListaRayaLineLegacyDto>> SavePayrollRegularListaRayaLineLegacyAsync(
        SavePayrollRegularListaRayaLineLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollRegularListaRayaLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollRegularListaRayaLineLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var num = request.PayrollNumber.Trim().ToUpperInvariant();
        var rfc = request.Rfc.Trim().ToUpperInvariant();
        var totalPerceptions = Math.Round(request.RegularSalaryPerceptions + request.OtherPerceptions, 2, MidpointRounding.AwayFromZero);
        var totalDeductions = Math.Round(request.WithheldIsrAmount + request.ImssEmployeeAmount, 2, MidpointRounding.AwayFromZero);
        var netPay = Math.Round(totalPerceptions - totalDeductions, 2, MidpointRounding.AwayFromZero);

        var entity = await _dbContext.PayrollRegularListaRayaLineRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PeriodId == request.PeriodId && x.PayrollNumber == num && x.Rfc == rfc, ct);

        if (entity == null)
        {
            entity = new PayrollRegularListaRayaLineRecord
            {
                CompanyId = request.CompanyId,
                PeriodId = request.PeriodId,
                PayrollNumber = num,
                PayrollCatalogId = request.PayrollCatalogId,
                CategoryName = request.CategoryName.Trim(),
                WorkAreaId = request.WorkAreaId,
                DepartmentId = request.DepartmentId,
                DepartmentName = request.DepartmentName.Trim(),
                CompanyName = request.CompanyName.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Rfc = rfc,
                FiscalScheme = request.FiscalScheme,
                RegularSalaryPerceptions = request.RegularSalaryPerceptions,
                OtherPerceptions = request.OtherPerceptions,
                TotalPerceptions = totalPerceptions,
                WithheldIsrAmount = request.WithheldIsrAmount,
                ImssEmployeeAmount = request.ImssEmployeeAmount,
                TotalDeductions = totalDeductions,
                NetPayAmount = netPay,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollRegularListaRayaLineRecords.Add(entity);
        }
        else
        {
            entity.CategoryName = request.CategoryName.Trim();
            entity.DepartmentId = request.DepartmentId;
            entity.DepartmentName = request.DepartmentName.Trim();
            entity.EmployeeName = request.EmployeeName.Trim();
            entity.FiscalScheme = request.FiscalScheme;
            entity.RegularSalaryPerceptions = request.RegularSalaryPerceptions;
            entity.OtherPerceptions = request.OtherPerceptions;
            entity.TotalPerceptions = totalPerceptions;
            entity.WithheldIsrAmount = request.WithheldIsrAmount;
            entity.ImssEmployeeAmount = request.ImssEmployeeAmount;
            entity.TotalDeductions = totalDeductions;
            entity.NetPayAmount = netPay;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollRegularListaRayaLineLegacyDto>.Success(MapRegularListaRayaDto(entity));
    }

    public async Task<Result<PayrollProvisionReportSummaryLegacyDto>> QueryPayrollProvisionsReportLegacyAsync(
        int companyId,
        int? periodId = null,
        string? payrollNumber = null,
        string? employeeName = null,
        string? rfc = null,
        int? payrollCatalogId = null,
        int? fiscalScheme = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollProvisionReportSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollProvisionReportLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (periodId.HasValue && periodId.Value > 0)
            query = query.Where(x => x.PeriodId == periodId.Value);
        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var p = payrollNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.PayrollNumber.ToUpper().Contains(p));
        }
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }
        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var r = rfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.Rfc.ToUpper().Contains(r));
        }
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);
        if (fiscalScheme is 1 or 2)
            query = query.Where(x => x.FiscalScheme == fiscalScheme.Value);

        var rows = await query.OrderBy(x => x.PayrollNumber).ThenBy(x => x.EmployeeName).ToListAsync(ct);
        var items = rows.Select(MapProvisionReportDto).ToList();

        return Result<PayrollProvisionReportSummaryLegacyDto>.Success(new PayrollProvisionReportSummaryLegacyDto(
            items.Count,
            Math.Round(items.Sum(i => i.ChristmasBonusProvision), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.VacationProvision), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.VacationBonusProvision), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.SeniorityPremiumProvision), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.EmployerImssProvision), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.InfonavitAndIsnProvision), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.TotalProvisionAmount), 2, MidpointRounding.AwayFromZero),
            items));
    }

    public async Task<Result<PayrollProvisionReportLineLegacyDto>> SavePayrollProvisionReportLineLegacyAsync(
        SavePayrollProvisionReportLineLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollProvisionReportLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollProvisionReportLineLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var num = request.PayrollNumber.Trim().ToUpperInvariant();
        var rfc = request.Rfc.Trim().ToUpperInvariant();
        var totalProv = Math.Round(
            request.ChristmasBonusProvision + request.VacationProvision + request.VacationBonusProvision
            + request.SeniorityPremiumProvision + request.EmployerImssProvision + request.InfonavitAndIsnProvision,
            2, MidpointRounding.AwayFromZero);

        var entity = await _dbContext.PayrollProvisionReportLineRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PeriodId == request.PeriodId && x.PayrollNumber == num && x.Rfc == rfc, ct);

        if (entity == null)
        {
            entity = new PayrollProvisionReportLineRecord
            {
                CompanyId = request.CompanyId,
                PeriodId = request.PeriodId,
                PayrollNumber = num,
                PayrollCatalogId = request.PayrollCatalogId,
                CategoryName = request.CategoryName.Trim(),
                CompanyName = request.CompanyName.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Rfc = rfc,
                FiscalScheme = request.FiscalScheme,
                ChristmasBonusProvision = request.ChristmasBonusProvision,
                VacationProvision = request.VacationProvision,
                VacationBonusProvision = request.VacationBonusProvision,
                SeniorityPremiumProvision = request.SeniorityPremiumProvision,
                EmployerImssProvision = request.EmployerImssProvision,
                InfonavitAndIsnProvision = request.InfonavitAndIsnProvision,
                TotalProvisionAmount = totalProv,
                ProvisionStatus = string.IsNullOrWhiteSpace(request.ProvisionStatus) ? "PROVISIONADO" : request.ProvisionStatus.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollProvisionReportLineRecords.Add(entity);
        }
        else
        {
            entity.ChristmasBonusProvision = request.ChristmasBonusProvision;
            entity.VacationProvision = request.VacationProvision;
            entity.VacationBonusProvision = request.VacationBonusProvision;
            entity.SeniorityPremiumProvision = request.SeniorityPremiumProvision;
            entity.EmployerImssProvision = request.EmployerImssProvision;
            entity.InfonavitAndIsnProvision = request.InfonavitAndIsnProvision;
            entity.TotalProvisionAmount = totalProv;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollProvisionReportLineLegacyDto>.Success(MapProvisionReportDto(entity));
    }

    private static PayrollRegularListaRayaLineLegacyDto MapRegularListaRayaDto(PayrollRegularListaRayaLineRecord e) =>
        new(e.Id, e.CompanyId, e.PeriodId, e.PayrollNumber, e.PayrollCatalogId, e.CategoryName, e.WorkAreaId,
            e.DepartmentId, e.DepartmentName, e.CompanyName, e.EmployeeName, e.Rfc, e.FiscalScheme,
            e.RegularSalaryPerceptions, e.OtherPerceptions, e.TotalPerceptions, e.WithheldIsrAmount,
            e.ImssEmployeeAmount, e.TotalDeductions, e.NetPayAmount);

    private static PayrollProvisionReportLineLegacyDto MapProvisionReportDto(PayrollProvisionReportLineRecord e) =>
        new(e.Id, e.CompanyId, e.PeriodId, e.PayrollNumber, e.PayrollCatalogId, e.CategoryName, e.CompanyName,
            e.EmployeeName, e.Rfc, e.FiscalScheme, e.ChristmasBonusProvision, e.VacationProvision,
            e.VacationBonusProvision, e.SeniorityPremiumProvision, e.EmployerImssProvision,
            e.InfonavitAndIsnProvision, e.TotalProvisionAmount, e.ProvisionStatus);
}
