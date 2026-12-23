using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<List<ImssDeterminationCedulaDto>>> GetCedulasAsync(int companyId)
    {

        var items = await _context.ImssDeterminationCedulas
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.FiscalYear)
            .ThenByDescending(x => x.FiscalBimester)
            .Select(x => new ImssDeterminationCedulaDto(
                x.Id,
                x.CompanyId,
                x.CedulaFolio,
                x.FiscalYear,
                x.FiscalBimester,
                x.EmployerRegistrationNumber,
                x.ActiveWorkersCount,
                x.FixedPatronalQuotaMxn,
                x.ExcedentObreroQuotaMxn,
                x.CashBenefitsQuotaMxn,
                x.DisabilityAndLifeQuotaMxn,
                x.SeveranceAndOldAgeQuotaMxn,
                x.DaycareAndBenefitsQuotaMxn,
                x.OccupationalRiskQuotaMxn,
                x.InfonavitTotalAmortizationMxn,
                x.TotalAmountPayableMxn,
                x.PaymentStatus,
                x.PaymentDueDateUtc,
                x.ActualPaymentDateUtc,
                x.BankPaymentReference))
            .ToListAsync();

        return Result<List<ImssDeterminationCedulaDto>>.Success(items);
    }

    public async Task<Result<ImssDeterminationCedulaDto>> CreateCedulaAsync(CreateImssDeterminationCedulaRequest request, int companyId)
    {
        var count = await _context.ImssDeterminationCedulas.CountAsync(x => x.CompanyId == companyId) + 1;
        var folio = $"CED-IMSS-{request.FiscalYear}-B{request.FiscalBimester}-{count:D3}";

        var total = request.FixedPatronalQuotaMxn + request.ExcedentObreroQuotaMxn + request.CashBenefitsQuotaMxn +
                    request.DisabilityAndLifeQuotaMxn + request.SeveranceAndOldAgeQuotaMxn + request.DaycareAndBenefitsQuotaMxn +
                    request.OccupationalRiskQuotaMxn + request.InfonavitTotalAmortizationMxn;

        var cedula = new ImssDeterminationCedula
        {
            CompanyId = companyId,
            CedulaFolio = folio,
            FiscalYear = request.FiscalYear,
            FiscalBimester = request.FiscalBimester,
            EmployerRegistrationNumber = request.EmployerRegistrationNumber,
            ActiveWorkersCount = request.ActiveWorkersCount,
            FixedPatronalQuotaMxn = request.FixedPatronalQuotaMxn,
            ExcedentObreroQuotaMxn = request.ExcedentObreroQuotaMxn,
            CashBenefitsQuotaMxn = request.CashBenefitsQuotaMxn,
            DisabilityAndLifeQuotaMxn = request.DisabilityAndLifeQuotaMxn,
            SeveranceAndOldAgeQuotaMxn = request.SeveranceAndOldAgeQuotaMxn,
            DaycareAndBenefitsQuotaMxn = request.DaycareAndBenefitsQuotaMxn,
            OccupationalRiskQuotaMxn = request.OccupationalRiskQuotaMxn,
            InfonavitTotalAmortizationMxn = request.InfonavitTotalAmortizationMxn,
            TotalAmountPayableMxn = total,
            PaymentStatus = "PENDING",
            PaymentDueDateUtc = request.PaymentDueDateUtc ?? DateTime.UtcNow.AddDays(17)
        };

        _context.ImssDeterminationCedulas.Add(cedula);
        await _context.SaveChangesAsync();

        return Result<ImssDeterminationCedulaDto>.Success(new ImssDeterminationCedulaDto(
            cedula.Id,
            cedula.CompanyId,
            cedula.CedulaFolio,
            cedula.FiscalYear,
            cedula.FiscalBimester,
            cedula.EmployerRegistrationNumber,
            cedula.ActiveWorkersCount,
            cedula.FixedPatronalQuotaMxn,
            cedula.ExcedentObreroQuotaMxn,
            cedula.CashBenefitsQuotaMxn,
            cedula.DisabilityAndLifeQuotaMxn,
            cedula.SeveranceAndOldAgeQuotaMxn,
            cedula.DaycareAndBenefitsQuotaMxn,
            cedula.OccupationalRiskQuotaMxn,
            cedula.InfonavitTotalAmortizationMxn,
            cedula.TotalAmountPayableMxn,
            cedula.PaymentStatus,
            cedula.PaymentDueDateUtc,
            cedula.ActualPaymentDateUtc,
            cedula.BankPaymentReference));
    }

    public async Task<Result<ImssDeterminationCedulaDto>> CreateCedulaPaymentAsync(RegisterCedulaPaymentRequest request, int companyId)
    {
        var cedula = await _context.ImssDeterminationCedulas.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId);
        if (cedula == null)
            return Result<ImssDeterminationCedulaDto>.Failure("CEDULA_NOT_FOUND", "La cédula no fue encontrada.");

        cedula.PaymentStatus = "PAID";
        cedula.BankPaymentReference = request.BankPaymentReference;
        cedula.ActualPaymentDateUtc = request.ActualPaymentDateUtc;

        await _context.SaveChangesAsync();

        return Result<ImssDeterminationCedulaDto>.Success(new ImssDeterminationCedulaDto(
            cedula.Id,
            cedula.CompanyId,
            cedula.CedulaFolio,
            cedula.FiscalYear,
            cedula.FiscalBimester,
            cedula.EmployerRegistrationNumber,
            cedula.ActiveWorkersCount,
            cedula.FixedPatronalQuotaMxn,
            cedula.ExcedentObreroQuotaMxn,
            cedula.CashBenefitsQuotaMxn,
            cedula.DisabilityAndLifeQuotaMxn,
            cedula.SeveranceAndOldAgeQuotaMxn,
            cedula.DaycareAndBenefitsQuotaMxn,
            cedula.OccupationalRiskQuotaMxn,
            cedula.InfonavitTotalAmortizationMxn,
            cedula.TotalAmountPayableMxn,
            cedula.PaymentStatus,
            cedula.PaymentDueDateUtc,
            cedula.ActualPaymentDateUtc,
            cedula.BankPaymentReference));
    }

    public async Task<Result<List<AnnualTaxAdjustmentRecordDto>>> GetAnnualTaxAdjustmentsAsync(int companyId, int? fiscalYear = null)
    {

        var query = _context.AnnualTaxAdjustmentRecords.Where(x => x.CompanyId == companyId);
        if (fiscalYear.HasValue && fiscalYear.Value > 0)
        {
            query = query.Where(x => x.FiscalYear == fiscalYear.Value);
        }

        var items = await query
            .OrderBy(x => x.EmployeeNumber)
            .Select(x => new AnnualTaxAdjustmentRecordDto(
                x.Id,
                x.CompanyId,
                x.AdjustmentFolio,
                x.FiscalYear,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeFullName,
                x.Rfc,
                x.TotalTaxableEarningsMxn,
                x.TotalTaxExemptEarningsMxn,
                x.TotalIsrWithheldDuringYearMxn,
                x.CalculatedAnnualIsrMxn,
                x.BalanceInFavorMxn,
                x.BalancePayableMxn,
                x.EmployeePresentsOwnDeclaration,
                x.Status,
                x.AppliedInPayrollPeriod))
            .ToListAsync();

        return Result<List<AnnualTaxAdjustmentRecordDto>>.Success(items);
    }

    public async Task<Result<AnnualTaxAdjustmentRecordDto>> CreateAnnualTaxAdjustmentAsync(CreateAnnualTaxAdjustmentRequest request, int companyId)
    {
        var policy = _policyProvider.GetPolicy<IImssFiscalAuditPolicy>(companyId);

        if (policy.RequireStrictTaxIdValidation && (string.IsNullOrWhiteSpace(request.Rfc) || request.Rfc.Length < 12))
        {
            return Result<AnnualTaxAdjustmentRecordDto>.Failure("INVALID_RFC", "El RFC del trabajador no cumple con el formato obligatorio.");
        }

        var balanceFavor = 0m;
        var balancePayable = 0m;
        var diff = request.TotalIsrWithheldDuringYearMxn - request.CalculatedAnnualIsrMxn;
        if (diff > 0)
        {
            balanceFavor = diff;
        }
        else if (diff < 0)
        {
            balancePayable = Math.Abs(diff);
        }

        var count = await _context.AnnualTaxAdjustmentRecords.CountAsync(x => x.CompanyId == companyId && x.FiscalYear == request.FiscalYear) + 1;
        var folio = $"AJ-ISR-{request.FiscalYear}-{count:D4}";

        var status = request.EmployeePresentsOwnDeclaration ? "EXEMPT_BY_REQUEST" : "CALCULATED";

        var adj = new AnnualTaxAdjustmentRecord
        {
            CompanyId = companyId,
            AdjustmentFolio = folio,
            FiscalYear = request.FiscalYear,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            Rfc = request.Rfc,
            TotalTaxableEarningsMxn = request.TotalTaxableEarningsMxn,
            TotalTaxExemptEarningsMxn = request.TotalTaxExemptEarningsMxn,
            TotalIsrWithheldDuringYearMxn = request.TotalIsrWithheldDuringYearMxn,
            CalculatedAnnualIsrMxn = request.CalculatedAnnualIsrMxn,
            BalanceInFavorMxn = balanceFavor,
            BalancePayableMxn = balancePayable,
            EmployeePresentsOwnDeclaration = request.EmployeePresentsOwnDeclaration,
            Status = status,
            AppliedInPayrollPeriod = request.AppliedInPayrollPeriod
        };

        _context.AnnualTaxAdjustmentRecords.Add(adj);
        await _context.SaveChangesAsync();

        return Result<AnnualTaxAdjustmentRecordDto>.Success(new AnnualTaxAdjustmentRecordDto(
            adj.Id,
            adj.CompanyId,
            adj.AdjustmentFolio,
            adj.FiscalYear,
            adj.EmployeeId,
            adj.EmployeeNumber,
            adj.EmployeeFullName,
            adj.Rfc,
            adj.TotalTaxableEarningsMxn,
            adj.TotalTaxExemptEarningsMxn,
            adj.TotalIsrWithheldDuringYearMxn,
            adj.CalculatedAnnualIsrMxn,
            adj.BalanceInFavorMxn,
            adj.BalancePayableMxn,
            adj.EmployeePresentsOwnDeclaration,
            adj.Status,
            adj.AppliedInPayrollPeriod));
    }
}
