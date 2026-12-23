using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    private const string MsgMissingHireDate = "El trabajador no contiene Fecha de ingreso, favor de actualizar la información";
    private const string MsgActiveFiniquitoExists = "Ya existe un recibo de Finiquito generado para este trabajador, favor de eliminarlo para poder continuar";
    private const string MsgActivePayrollExists = "Ya existe un recibo de Nomina generado para este trabajador, favor de eliminarlo para poder continuar";

    public async Task<Result<FiniquitoReceiptLegacyDto>> GetFiniquitoReceiptLegacyAsync(
        int companyId,
        int receiptId,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, companyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoReceiptLegacyDto>.Failure(loaded.Error!);

        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(loaded.Value.Settlement, loaded.Value.Extension, "OK"));
    }

    public Task<Result<FiniquitoReceiptLegacyDto>> SaveFiniquitoReceiptLegacyAsync(
        SaveFiniquitoReceiptLegacyRequest request,
        CancellationToken cancellationToken = default) =>
        SaveFiniquitoInternalAsync(request, isFiscal: true, cancellationToken);

    private async Task<Result<FiniquitoReceiptLegacyDto>> SaveFiniquitoInternalAsync(
        SaveFiniquitoReceiptLegacyRequest request,
        bool isFiscal,
        CancellationToken cancellationToken)
    {
        if (request.EmployeeId <= 0)
            return Result<FiniquitoReceiptLegacyDto>.Failure("El trabajador es requerido.");

        var employee = await _context.Employees
            .Include(e => e.Employment)
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && !e.IsDeleted
                && (request.CompanyId <= 0 || e.CompanyId == request.CompanyId), cancellationToken);
        if (employee is null)
            return Result<FiniquitoReceiptLegacyDto>.Failure("Trabajador no encontrado.");

        if (employee.Employment is null || employee.Employment.HireDate <= new DateTime(1900, 1, 2))
            return Result<FiniquitoReceiptLegacyDto>.Failure(MsgMissingHireDate);

        var companyId = request.CompanyId > 0 ? request.CompanyId : employee.CompanyId;
        var actor = ResolveActor(request.User);
        var termDate = request.TerminationDateUtc ?? request.SettlementDateUtc;

        if (request.Id > 0)
            return await UpdateExistingFiniquitoAsync(request, employee, companyId, termDate, actor, isFiscal, cancellationToken);

        return await CreateNewFiniquitoAsync(request, employee, companyId, termDate, actor, isFiscal, cancellationToken);
    }

    private async Task<Result<FiniquitoReceiptLegacyDto>> CreateNewFiniquitoAsync(
        SaveFiniquitoReceiptLegacyRequest request,
        Employee employee,
        int companyId,
        DateTime termDate,
        string actor,
        bool isFiscal,
        CancellationToken cancellationToken)
    {
        var hasActiveFiniquito = await _context.EmployeeSeveranceSettlements.AnyAsync(
            s => !s.IsDeleted
                && s.CompanyId == companyId
                && s.EmployeeId == employee.Id
                && s.Status != SeveranceSettlementStatus.Cancelado
                && s.Status != SeveranceSettlementStatus.Rechazado,
            cancellationToken);
        if (hasActiveFiniquito)
            return Result<FiniquitoReceiptLegacyDto>.Failure(MsgActiveFiniquitoExists);

        var hasActivePayroll = await _context.PayrollReceipts.AnyAsync(
            r => !r.IsDeleted
                && r.CompanyId == companyId
                && r.EmployeeId == employee.Id
                && r.Status != "CANCELADO"
                && r.Status != "ELIMINADO",
            cancellationToken);
        if (hasActivePayroll)
            return Result<FiniquitoReceiptLegacyDto>.Failure(MsgActivePayrollExists);

        var dailySalary = Math.Max(0m, employee.Employment!.DailySalary);
        var sdi = Math.Round(dailySalary * 1.0493m, 2);
        var pendingAmount = Math.Round(request.PendingPaymentDays * dailySalary, 2);

        var calcDto = new CalculateSeveranceSettlementDto(
            CompanyId: companyId,
            EmployeeId: employee.Id,
            EmployeeNumber: employee.EmployeeNumber,
            EmployeeFullName: employee.FullName,
            Department: employee.Employment.Department ?? string.Empty,
            JobPosition: employee.JobTitle,
            HireDateUtc: employee.Employment.HireDate,
            TerminationDateUtc: termDate,
            TerminationType: request.IsLiquidacion
                ? (int)TerminationType.DespidoInjustificadoArt48
                : (int)TerminationType.RenunciaVoluntaria,
            DailyBaseSalary: dailySalary,
            IntegratedDailySalarySdi: sdi,
            WorkedDaysPendingAmount: pendingAmount,
            Notes: request.Comments);

        var policy = _policyProvider.GetPolicy<ISeverancePolicy>(companyId);
        var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_context, companyId, termDate.Year, cancellationToken);
        var minDailyWage = await StatutoryReferenceResolver.ResolveMinimumWageGeneralAsync(_context, companyId, termDate.Year, cancellationToken);
        var settlement = CalculateSettlementInternal(calcDto, policy, umaDaily, minDailyWage);
        var count = await _context.EmployeeSeveranceSettlements.CountAsync(s => s.CompanyId == companyId, cancellationToken);
        settlement.SettlementFolio = $"FIN-{DateTime.UtcNow.Year}-{companyId:D2}-{(count + 1):D4}";
        settlement.CreatedBy = actor;
        foreach (var p in settlement.Perceptions)
            p.CreatedBy = actor;

        if (!isFiscal)
            RecomputeFiniquitoTotals(settlement, actor, isFiscal: false);

        _context.EmployeeSeveranceSettlements.Add(settlement);
        await _context.SaveChangesAsync(cancellationToken);

        var ext = new SeveranceReceiptLegacyExtension
        {
            CompanyId = companyId,
            EmployeeSeveranceSettlementId = settlement.Id,
            SubStatus = "PENDIENTE",
            YearsOfService = request.YearsOfService,
            VacationYearsOfService = request.VacationYearsOfService,
            FiscalYearDays = request.FiscalYearDays,
            DaysSinceLastAnniversary = request.DaysSinceLastAnniversary,
            IsLiquidacion = request.IsLiquidacion,
            IsFiscal = isFiscal,
            PendingPaymentDays = request.PendingPaymentDays,
            IsrCalculationType = string.IsNullOrWhiteSpace(request.IsrCalculationType)
                ? "TABLA"
                : request.IsrCalculationType.Trim().ToUpperInvariant(),
            Comments = request.Comments,
            CreatedBy = actor
        };

        _context.SeveranceReceiptLegacyExtensions.Add(ext);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(settlement, ext, "Recibo de finiquito guardado."));
    }

    private async Task<Result<FiniquitoReceiptLegacyDto>> UpdateExistingFiniquitoAsync(
        SaveFiniquitoReceiptLegacyRequest request,
        Employee employee,
        int companyId,
        DateTime termDate,
        string actor,
        bool isFiscal,
        CancellationToken cancellationToken)
    {
        var loaded = await LoadFiniquitoAsync(request.Id, companyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (string.Equals(ext.SubStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<FiniquitoReceiptLegacyDto>.Failure("El recibo ya se encuentra autorizado, desautorizar para modificar.");

        ext.YearsOfService = request.YearsOfService;
        ext.VacationYearsOfService = request.VacationYearsOfService;
        ext.FiscalYearDays = request.FiscalYearDays;
        ext.DaysSinceLastAnniversary = request.DaysSinceLastAnniversary;
        ext.IsLiquidacion = request.IsLiquidacion;
        ext.IsFiscal = isFiscal;
        ext.PendingPaymentDays = request.PendingPaymentDays;
        ext.IsrCalculationType = string.IsNullOrWhiteSpace(request.IsrCalculationType)
            ? ext.IsrCalculationType
            : request.IsrCalculationType.Trim().ToUpperInvariant();
        ext.Comments = request.Comments;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;

        var dailySalary = settlement.DailyBaseSalary > 0m ? settlement.DailyBaseSalary : Math.Max(0m, employee.Employment!.DailySalary);
        settlement.TerminationDateUtc = termDate;
        settlement.TerminationType = request.IsLiquidacion
            ? TerminationType.DespidoInjustificadoArt48
            : TerminationType.RenunciaVoluntaria;
        settlement.WorkedDaysPendingAmount = Math.Round(request.PendingPaymentDays * dailySalary, 2);
        settlement.Notes = request.Comments ?? settlement.Notes;

        var pendingPerception = settlement.Perceptions.FirstOrDefault(p => !p.IsDeleted && p.PerceptionConceptCode == "P-001");
        if (pendingPerception is not null)
        {
            pendingPerception.FactorDays = request.PendingPaymentDays;
            pendingPerception.GrossAmount = settlement.WorkedDaysPendingAmount;
            pendingPerception.TaxableAmount = settlement.WorkedDaysPendingAmount;
        }

        RecomputeFiniquitoTotals(settlement, actor, ext.IsFiscal);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(settlement, ext, "Recibo de finiquito actualizado."));
    }

    private async Task<Result<(EmployeeSeveranceSettlement Settlement, SeveranceReceiptLegacyExtension Extension)>> LoadFiniquitoAsync(
        int receiptId,
        int companyId,
        CancellationToken cancellationToken)
    {
        var settlement = await _context.EmployeeSeveranceSettlements
            .Include(s => s.Perceptions)
            .Include(s => s.Deductions)
            .FirstOrDefaultAsync(s => s.Id == receiptId && !s.IsDeleted
                && (companyId <= 0 || s.CompanyId == companyId), cancellationToken);
        if (settlement is null)
            return Result<(EmployeeSeveranceSettlement, SeveranceReceiptLegacyExtension)>.Failure("Recibo de finiquito no encontrado.");

        var ext = await _context.SeveranceReceiptLegacyExtensions
            .FirstOrDefaultAsync(x => x.EmployeeSeveranceSettlementId == settlement.Id && !x.IsDeleted, cancellationToken);
        if (ext is null)
        {
            ext = new SeveranceReceiptLegacyExtension
            {
                CompanyId = settlement.CompanyId,
                EmployeeSeveranceSettlementId = settlement.Id,
                SubStatus = settlement.Status >= SeveranceSettlementStatus.AprobadoRRHH ? "AUTORIZADO" : "PENDIENTE",
                IsLiquidacion = settlement.ConstitutionalIndemnityAmount > 0m,
                IsrCalculationType = "TABLA",
                CreatedBy = "SYSTEM"
            };
            _context.SeveranceReceiptLegacyExtensions.Add(ext);
        }

        return Result<(EmployeeSeveranceSettlement, SeveranceReceiptLegacyExtension)>.Success((settlement, ext));
    }

    private static FiniquitoReceiptLegacyDto MapFiniquitoLegacyDto(
        EmployeeSeveranceSettlement settlement,
        SeveranceReceiptLegacyExtension ext,
        string message)
    {
        var perceptions = settlement.Perceptions
            .Where(p => !p.IsDeleted)
            .Select(p => new FiniquitoConceptLineDto(p.Id, "P", p.PerceptionConceptCode, p.ConceptDescription, p.GrossAmount))
            .ToList();

        var deductions = settlement.Deductions
            .Where(d => !d.IsDeleted)
            .Select(d => new FiniquitoConceptLineDto(d.Id, "D", d.DeductionConceptCode, d.ConceptDescription, d.Amount))
            .ToList();

        return new FiniquitoReceiptLegacyDto(
            settlement.Id,
            settlement.CompanyId,
            settlement.EmployeeId,
            settlement.EmployeeFullName,
            ext.SubStatus,
            settlement.HireDateUtc,
            settlement.TerminationDateUtc,
            settlement.DailyBaseSalary,
            ext.PendingPaymentDays,
            ext.IsLiquidacion,
            ext.IsrCalculationType,
            settlement.GrossSeveranceAmount,
            settlement.IsrWithholdingAmount,
            settlement.TotalDeductionsAmount,
            settlement.NetSeveranceAmountToPay,
            ext.AuthorizationPolicyFolio,
            perceptions,
            deductions,
            message);
    }

    private static string ResolveActor(string? user) =>
        string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
}
