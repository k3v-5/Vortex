using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Payroll;

public sealed class PayrollReceiptsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CalculatePayrollEngineReceiptRequest> _calculateReceiptValidator;

    public PayrollReceiptsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CalculatePayrollEngineReceiptRequest> calculateReceiptValidator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _calculateReceiptValidator = calculateReceiptValidator ?? throw new ArgumentNullException(nameof(calculateReceiptValidator));
    }

    private int ResolveCompanyId(int? companyId) =>
        companyId ?? (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);

    public async Task<Result<PayrollEngineReceiptDto>> CalculateAndSaveReceiptAsync(CalculatePayrollEngineReceiptRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _calculateReceiptValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<PayrollEngineReceiptDto>.Failure($"Validación fallida en cálculo de recibo: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        var period = await _dbContext.PayrollEnginePeriods
            .FirstOrDefaultAsync(p => p.Id == request.PayrollPeriodId && p.CompanyId == targetCompanyId, ct);

        if (period == null)
            return Result<PayrollEngineReceiptDto>.Failure($"El periodo de nómina con id {request.PayrollPeriodId} no existe.");

        var policy = _policyProvider.GetPolicy<IPayrollEnginePolicy>(targetCompanyId);

        decimal baseSalary = Math.Round(request.DailySalary * request.DaysWorked, 2);
        decimal sbc = policy.CalculateSbc(request.DailySalary, request.YearsSeniority);
        decimal totalGross = baseSalary + request.AdditionalBonuses + request.OvertimePay;

        decimal taxablePerceptions = totalGross;
        decimal exemptPerceptions = 0m;

        decimal calculatedIsr = policy.CalculateProgressiveIsr(taxablePerceptions, period.PeriodType);
        decimal subsidy = policy.CalculateEmploymentSubsidy(taxablePerceptions, period.PeriodType);
        decimal netIsr = Math.Max(0m, calculatedIsr - subsidy);

        decimal employeeImss = policy.CalculateEmployeeImss(sbc, (int)request.DaysWorked);
        decimal employerImss = policy.CalculateEmployerImss(sbc, (int)request.DaysWorked);
        decimal infonavitContribution = Math.Round(sbc * request.DaysWorked * 0.05m, 2);
        decimal stateTax = policy.CalculateStatePayrollTax(totalGross);

        decimal totalDeductions = netIsr + employeeImss + request.AdditionalDeductions;
        decimal netSalary = Math.Round(totalGross - totalDeductions, 2);
        decimal totalCompanyCost = totalGross + employerImss + infonavitContribution + stateTax;

        string folio = $"REC-{period.FiscalYear}-{DateTime.UtcNow.Ticks % 1000000:D6}";
        var receipt = new PayrollEngineReceipt
        {
            CompanyId = targetCompanyId,
            PayrollPeriodId = period.Id,
            ReceiptFolio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeName = request.EmployeeName,
            EmployeeRfc = request.EmployeeRfc.ToUpperInvariant(),
            EmployeeCurp = request.EmployeeCurp.ToUpperInvariant(),
            EmployeeNss = request.EmployeeNss,
            JobPosition = request.JobPosition,
            Department = request.Department,
            DailySalary = request.DailySalary,
            IntegratedDailySalarySbc = sbc,
            DaysWorked = request.DaysWorked,
            DaysIncurredAbsence = 0,
            TotalGrossPerceptions = totalGross,
            TotalTaxablePerceptions = taxablePerceptions,
            TotalExemptPerceptions = exemptPerceptions,
            TotalDeductions = totalDeductions,
            TotalTaxWithheldIsr = netIsr,
            EmploymentSubsidyApplied = subsidy,
            SocialSecurityEmployeeWithheldImss = employeeImss,
            NetSalaryToPay = netSalary,
            SocialSecurityEmployerContributionImss = employerImss,
            InfonavitEmployerContribution = infonavitContribution,
            StatePayrollTaxAmount = stateTax,
            TotalCompanyLaborCost = totalCompanyCost,
            BankName = request.BankName,
            BankClabe = request.BankClabe,
            DispersionReference = $"NOM-{request.EmployeeNumber}-{period.PeriodNumber}",
            Status = PayrollReceiptStatus.Calculado,
            CreatedBy = "SYSTEM"
        };

        receipt.Perceptions.Add(new PayrollEngineReceiptPerceptionItem
        {
            CompanyId = targetCompanyId,
            PerceptionCode = "P001",
            SatPerceptionKey = "001",
            Description = "Sueldo Base Ordinario",
            TotalAmount = baseSalary,
            TaxableAmount = baseSalary,
            ExemptAmount = 0m,
            AccountingAccountCode = "5101-001-001"
        });

        if (request.AdditionalBonuses > 0)
        {
            receipt.Perceptions.Add(new PayrollEngineReceiptPerceptionItem
            {
                CompanyId = targetCompanyId,
                PerceptionCode = "P038",
                SatPerceptionKey = "038",
                Description = "Bono de Desempeño y Puntualidad",
                TotalAmount = request.AdditionalBonuses,
                TaxableAmount = request.AdditionalBonuses,
                ExemptAmount = 0m,
                AccountingAccountCode = "5101-001-005"
            });
        }

        if (request.OvertimePay > 0)
        {
            receipt.Perceptions.Add(new PayrollEngineReceiptPerceptionItem
            {
                CompanyId = targetCompanyId,
                PerceptionCode = "P019",
                SatPerceptionKey = "019",
                Description = "Horas Extraordinarias",
                TotalAmount = request.OvertimePay,
                TaxableAmount = request.OvertimePay,
                ExemptAmount = 0m,
                AccountingAccountCode = "5101-001-003"
            });
        }

        if (netIsr > 0)
        {
            receipt.Deductions.Add(new PayrollEngineReceiptDeductionItem
            {
                CompanyId = targetCompanyId,
                DeductionCode = "D002",
                SatDeductionKey = "002",
                Description = "Retención de ISR Art. 96",
                Amount = netIsr,
                AccountingAccountCode = "2105-001-001"
            });
        }

        if (employeeImss > 0)
        {
            receipt.Deductions.Add(new PayrollEngineReceiptDeductionItem
            {
                CompanyId = targetCompanyId,
                DeductionCode = "D001",
                SatDeductionKey = "001",
                Description = "Cuota Obrero IMSS",
                Amount = employeeImss,
                AccountingAccountCode = "2105-001-002"
            });
        }

        if (request.AdditionalDeductions > 0)
        {
            receipt.Deductions.Add(new PayrollEngineReceiptDeductionItem
            {
                CompanyId = targetCompanyId,
                DeductionCode = "D012",
                SatDeductionKey = "012",
                Description = "Anticipo de Sueldo / Préstamo Personal",
                Amount = request.AdditionalDeductions,
                AccountingAccountCode = "1105-001-003"
            });
        }

        _dbContext.PayrollEngineReceipts.Add(receipt);

        period.TotalGrossPerceptions += totalGross;
        period.TotalDeductions += totalDeductions;
        period.TotalNetDisbursed += netSalary;
        period.TotalEmployeesCount += 1;
        period.Status = PayrollPeriodStatus.Calculado;

        await _dbContext.SaveChangesAsync(ct);

        return Result<PayrollEngineReceiptDto>.Success(PayrollDtoMappers.MapToReceiptDto(receipt));
    }

    public async Task<Result<IReadOnlyList<PayrollEngineReceiptDto>>> GetReceiptsByPeriodAsync(int periodId, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var receipts = await _dbContext.PayrollEngineReceipts
            .AsNoTracking()
            .Include(r => r.Perceptions)
            .Include(r => r.Deductions)
            .Where(r => r.PayrollPeriodId == periodId && r.CompanyId == targetCompanyId)
            .OrderBy(r => r.EmployeeNumber)
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollEngineReceiptDto>>.Success(receipts.Select(PayrollDtoMappers.MapToReceiptDto).ToList());
    }

    public async Task<Result<PayrollEngineReceiptDto>> GetReceiptByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var receipt = await _dbContext.PayrollEngineReceipts
            .AsNoTracking()
            .Include(r => r.Perceptions)
            .Include(r => r.Deductions)
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId, ct);

        if (receipt == null)
            return Result<PayrollEngineReceiptDto>.Failure($"El recibo de nómina con id {id} no existe.");

        return Result<PayrollEngineReceiptDto>.Success(PayrollDtoMappers.MapToReceiptDto(receipt));
    }

    public async Task<Result<StampPayrollEngineReceiptResponse>> StampReceiptAsync(int receiptId, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var receipt = await _dbContext.PayrollEngineReceipts
            .Include(r => r.PayrollPeriod)
            .FirstOrDefaultAsync(r => r.Id == receiptId && r.CompanyId == targetCompanyId, ct);

        if (receipt == null)
            return Result<StampPayrollEngineReceiptResponse>.Failure($"El recibo con id {receiptId} no existe.");

        if (receipt.Status == PayrollReceiptStatus.Timbrado)
            return Result<StampPayrollEngineReceiptResponse>.Failure($"El recibo {receipt.ReceiptFolio} ya se encuentra timbrado con UUID {receipt.FiscalUuid}.");

        string uuid = Guid.NewGuid().ToString().ToUpperInvariant();
        DateTime stampDate = DateTime.UtcNow;
        string pac = "EDICOM-PAC-SAT";

        string rawChain = $"{receipt.CompanyId}|{receipt.ReceiptFolio}|{receipt.EmployeeRfc}|{receipt.NetSalaryToPay}|{uuid}|{stampDate:yyyy-MM-ddTHH:mm:ss}";
        string cfdHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawChain);
        string satHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(cfdHash + uuid);

        receipt.Status = PayrollReceiptStatus.Timbrado;
        receipt.FiscalUuid = uuid;
        receipt.StampedDateTimeUtc = stampDate;
        receipt.PacProviderName = pac;
        receipt.DigitalSealCfd = cfdHash;
        receipt.DigitalSealSat = satHash;
        receipt.OriginalChainSha256 = cfdHash;

        await _dbContext.SaveChangesAsync(ct);

        return Result<StampPayrollEngineReceiptResponse>.Success(new StampPayrollEngineReceiptResponse(
            receipt.Id,
            receipt.ReceiptFolio,
            uuid,
            stampDate,
            pac,
            cfdHash,
            satHash,
            cfdHash
        ));
    }

    public async Task<Result<int>> StampAllReceiptsInPeriodAsync(int periodId, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var period = await _dbContext.PayrollEnginePeriods
            .Include(p => p.Receipts)
            .FirstOrDefaultAsync(p => p.Id == periodId && p.CompanyId == targetCompanyId, ct);

        if (period == null)
            return Result<int>.Failure($"El periodo con id {periodId} no existe.");

        int stampedCount = 0;
        using var sha256 = SHA256.Create();

        foreach (var receipt in period.Receipts)
        {
            if (receipt.Status != PayrollReceiptStatus.Timbrado)
            {
                string uuid = Guid.NewGuid().ToString().ToUpperInvariant();
                DateTime stampDate = DateTime.UtcNow;
                string rawChain = $"{receipt.CompanyId}|{receipt.ReceiptFolio}|{receipt.EmployeeRfc}|{receipt.NetSalaryToPay}|{uuid}|{stampDate:yyyy-MM-ddTHH:mm:ss}";
                string cfdHash = Convert.ToHexString(sha256.ComputeHash(Encoding.UTF8.GetBytes(rawChain)));
                string satHash = Convert.ToHexString(sha256.ComputeHash(Encoding.UTF8.GetBytes(cfdHash + uuid)));

                receipt.Status = PayrollReceiptStatus.Timbrado;
                receipt.FiscalUuid = uuid;
                receipt.StampedDateTimeUtc = stampDate;
                receipt.PacProviderName = "EDICOM-PAC-SAT";
                receipt.DigitalSealCfd = cfdHash;
                receipt.DigitalSealSat = satHash;
                receipt.OriginalChainSha256 = cfdHash;

                stampedCount++;
            }
        }

        if (period.Receipts.All(r => r.Status == PayrollReceiptStatus.Timbrado))
        {
            period.Status = PayrollPeriodStatus.TimbradoCompleto;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(stampedCount);
    }
}
