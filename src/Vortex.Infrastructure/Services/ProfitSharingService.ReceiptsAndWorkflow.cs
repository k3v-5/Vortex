using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.ProfitSharing.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProfitSharingService
{
    public async Task<Result<ProfitSharingReceiptDto>> CreateReceiptAsync(CreateProfitSharingReceiptRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IProfitSharingPolicy>(request.CompanyId);

        var ptuDays = Math.Round(request.DaysWorkedInYear * request.PtuByDaysFactor, 2);
        var ptuSalaries = Math.Round(request.SalariesEarnedInYear * request.PtuBySalariesFactor, 2);
        var rawPtu = ptuDays + ptuSalaries;

        var threeMonthsCap = request.DailyWage * 90m;
        var legalCap = policy.CalculateLegalPtuCap(request.DailyWage, request.ThreeYearsAveragePtu);
        var capApplied = rawPtu > legalCap;
        var grossPayable = capApplied ? legalCap : rawPtu;

        var exempt = policy.CalculateTaxExemption(grossPayable, request.UmaValue);
        var taxable = Math.Max(0m, grossPayable - exempt);
        var isr = policy.CalculateEstimatedIncomeTax(taxable, request.DailyWage * 30m);
        var net = grossPayable - isr;

        var nextFolio = (await _dbContext.ProfitSharingReceipts
            .Where(r => r.CompanyId == request.CompanyId && r.FiscalYear == request.FiscalYear)
            .MaxAsync(r => (int?)r.Folio, cancellationToken) ?? 0) + 1;

        var receipt = new ProfitSharingReceipt
        {
            CompanyId = request.CompanyId,
            FiscalYear = request.FiscalYear,
            Series = "PTU",
            Folio = nextFolio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            DepartmentName = request.DepartmentName,
            JobPosition = request.JobPosition,
            HireDate = request.HireDate,
            DailyWage = request.DailyWage,
            MonthlyWage = request.DailyWage * 30m,
            DaysWorkedInYear = request.DaysWorkedInYear,
            SalariesEarnedInYear = request.SalariesEarnedInYear,
            PtuByDaysFactor = request.PtuByDaysFactor,
            PtuBySalariesFactor = request.PtuBySalariesFactor,
            PtuAmountByDays = ptuDays,
            PtuAmountBySalaries = ptuSalaries,
            ThreeMonthsSalaryCap = threeMonthsCap,
            ThreeYearsAveragePtuCap = request.ThreeYearsAveragePtu,
            AppliedPtuCap = legalCap,
            WasCapApplied = capApplied,
            GrossPtuPayable = grossPayable,
            UmaValueApplied = request.UmaValue,
            ExemptAmount = exempt,
            TaxableAmount = taxable,
            WithheldIncomeTax = isr,
            NetPtuToPay = net,
            FiscalPaymentAmount = net,
            NonFiscalPaymentAmount = 0m,
            Status = "CALCULATED",
            SubStatus = "PENDIENTE_AUTORIZACION",
            CreatedBy = "API_USER"
        };

        receipt.Items.Add(new ProfitSharingReceiptItem
        {
            ConceptCode = "PERC_PTU_GRAVADA",
            ConceptDescription = "Participación de los Trabajadores en las Utilidades (Gravado)",
            ItemType = "PERCEPTION",
            Amount = taxable,
            TaxableAmount = taxable,
            ExemptAmount = 0m,
            SatConceptCode = "003",
            CreatedBy = "API_USER"
        });

        receipt.Items.Add(new ProfitSharingReceiptItem
        {
            ConceptCode = "PERC_PTU_EXENTA",
            ConceptDescription = "Participación de los Trabajadores en las Utilidades (Exento 15 UMAs)",
            ItemType = "PERCEPTION",
            Amount = exempt,
            TaxableAmount = 0m,
            ExemptAmount = exempt,
            SatConceptCode = "003",
            CreatedBy = "API_USER"
        });

        receipt.Items.Add(new ProfitSharingReceiptItem
        {
            ConceptCode = "DED_ISR_PTU",
            ConceptDescription = "Retención de Impuesto Sobre la Renta (ISR Art. 174 RISR)",
            ItemType = "DEDUCTION",
            Amount = isr,
            TaxableAmount = 0m,
            ExemptAmount = 0m,
            SatConceptCode = "002",
            CreatedBy = "API_USER"
        });

        _dbContext.ProfitSharingReceipts.Add(receipt);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ProfitSharingReceiptDto>.Success(MapReceiptToDto(receipt));
    }

    public async Task<Result<ProfitSharingReceiptDto>> AuthorizeReceiptAsync(AuthorizePtuReceiptRequest request, CancellationToken cancellationToken = default)
    {
        var receipt = await _dbContext.ProfitSharingReceipts
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == request.ReceiptId, cancellationToken);

        if (receipt == null)
            return Result<ProfitSharingReceiptDto>.Failure($"No se encontró el recibo con ID {request.ReceiptId}.");

        var policy = _policyProvider.GetPolicy<IProfitSharingPolicy>(receipt.CompanyId);

        if (policy.RequiresMixedCommissionApproval && string.IsNullOrEmpty(request.MixedCommissionActFolio))
            return Result<ProfitSharingReceiptDto>.Failure("La política corporativa Control Interno exige registrar el folio del Acta de Comisión Mixta de PTU.");

        receipt.Status = "AUTHORIZED";
        receipt.SubStatus = "AUTORIZADO_SPEI";
        receipt.AuthorizedBy = request.AuthorizedBy;
        receipt.AuthorizedAtUtc = DateTime.UtcNow;

        if (policy.RequiresHmacSha256Authorization)
        {
            var payload = $"{receipt.CompanyId}:{receipt.FiscalYear}:{receipt.EmployeeNumber}:{receipt.NetPtuToPay}:{request.AuthorizedBy}";
            receipt.AuthorizationTokenHmac = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(payload);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ProfitSharingReceiptDto>.Success(MapReceiptToDto(receipt));
    }

    public async Task<Result<ProfitSharingReceiptDto>> EditReceiptConceptAsync(EditPtuConceptRequest request, CancellationToken cancellationToken = default)
    {
        var receipt = await _dbContext.ProfitSharingReceipts
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == request.ReceiptId, cancellationToken);

        if (receipt == null)
            return Result<ProfitSharingReceiptDto>.Failure($"No se encontró el recibo {request.ReceiptId}.");

        if (receipt.Status is "DISPERSED" or "STAMPED")
            return Result<ProfitSharingReceiptDto>.Failure("No se pueden realizar ajustes a un recibo ya dispersado o timbrado.");

        var existingItem = receipt.Items.FirstOrDefault(i => i.ConceptCode == request.ConceptCode);
        if (existingItem != null)
        {
            existingItem.Amount = request.Amount;
            existingItem.IsManualAdjustment = true;
            existingItem.AdjustmentReason = request.AdjustmentReason;
        }
        else
        {
            receipt.Items.Add(new ProfitSharingReceiptItem
            {
                ConceptCode = request.ConceptCode,
                ConceptDescription = request.ConceptDescription,
                ItemType = request.ItemType,
                Amount = request.Amount,
                TaxableAmount = request.ItemType == "PERCEPTION" ? request.Amount : 0m,
                ExemptAmount = 0m,
                SatConceptCode = request.ItemType == "PERCEPTION" ? "038" : "004",
                IsManualAdjustment = true,
                AdjustmentReason = request.AdjustmentReason,
                CreatedBy = "API_USER"
            });
        }

        var totalPerc = receipt.Items.Where(i => i.ItemType == "PERCEPTION").Sum(i => i.Amount);
        var totalDed = receipt.Items.Where(i => i.ItemType == "DEDUCTION").Sum(i => i.Amount);
        receipt.GrossPtuPayable = totalPerc;
        receipt.OtherDeductions = totalDed - receipt.WithheldIncomeTax;
        receipt.NetPtuToPay = totalPerc - totalDed;
        receipt.FiscalPaymentAmount = receipt.NetPtuToPay;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ProfitSharingReceiptDto>.Success(MapReceiptToDto(receipt));
    }

    public async Task<Result<ProfitSharingReceiptDto>> CancelReceiptAsync(int receiptId, string cancelledBy, string cancelReason, CancellationToken cancellationToken = default)
    {
        var receipt = await _dbContext.ProfitSharingReceipts
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == receiptId, cancellationToken);

        if (receipt == null)
            return Result<ProfitSharingReceiptDto>.Failure($"No se encontró el recibo {receiptId}.");

        receipt.Status = "CANCELLED";
        receipt.SubStatus = $"CANCELADO: {cancelReason}";
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ProfitSharingReceiptDto>.Success(MapReceiptToDto(receipt));
    }

    public async Task<Result<ProfitSharingReceiptDto>> StampFiscalReceiptAsync(int receiptId, CancellationToken cancellationToken = default)
    {
        var receipt = await _dbContext.ProfitSharingReceipts
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == receiptId, cancellationToken);

        if (receipt == null)
            return Result<ProfitSharingReceiptDto>.Failure($"No se encontró el recibo {receiptId}.");

        if (receipt.Status is "CALCULATED" or "CANCELLED")
            return Result<ProfitSharingReceiptDto>.Failure("El recibo debe estar al menos AUTORIZADO o DISPERSADO antes de timbrarse ante el SAT.");

        receipt.Status = "STAMPED";
        receipt.SubStatus = "TIMBRADO_SAT_NOMINA_1_2";
        receipt.FiscalUuid = Guid.NewGuid().ToString().ToUpper();
        receipt.StampedAtUtc = DateTime.UtcNow;
        receipt.SatCertificateNumber = "00001000000504465028";
        receipt.SatSign = "SAT_SEAL_" + Guid.NewGuid().ToString("N");
        receipt.SatStatus = "VIGENTE";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ProfitSharingReceiptDto>.Success(MapReceiptToDto(receipt));
    }
}
