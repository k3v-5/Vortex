using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementPayrollService
{
    public async Task<Result<DriverSettlementBonusDetailDto>> CreateBonusAsync(AddSettlementBonusDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _bonusValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DriverSettlementBonusDetailDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var settlement = await _context.DriverPayrollSettlements
            .FirstOrDefaultAsync(s => s.Id == dto.DriverPayrollSettlementId && !s.IsDeleted, cancellationToken);

        if (settlement == null)
            return Result<DriverSettlementBonusDetailDto>.Failure($"No se encontró la liquidación {dto.DriverPayrollSettlementId}.");

        if (settlement.Status == DriverPayrollSettlementStatus.Authorized || settlement.Status == DriverPayrollSettlementStatus.DisbursedSpei)
            return Result<DriverSettlementBonusDetailDto>.Failure("No se pueden agregar bonos a una liquidación ya autorizada o pagada.");

        var bonus = new DriverSettlementBonusDetail
        {
            CompanyId = dto.CompanyId,
            DriverPayrollSettlementId = dto.DriverPayrollSettlementId,
            BonusType = dto.BonusType,
            BonusDescription = dto.BonusDescription,
            TargetMetricValue = dto.TargetMetricValue,
            ActualMetricValue = dto.ActualMetricValue,
            BonusAmount = dto.BonusAmount,
            ApprovedByUser = dto.ApprovedByUser,
            IsFiscalExempt = dto.IsFiscalExempt,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = dto.ApprovedByUser
        };

        _context.DriverSettlementBonusDetails.Add(bonus);

        settlement.PerformanceBonuses += dto.BonusAmount;
        settlement.TotalPerceptions += dto.BonusAmount;
        settlement.NetPayableAmount += dto.BonusAmount;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = dto.ApprovedByUser;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<DriverSettlementBonusDetailDto>.Success(MapBonusToDto(bonus));
    }

    public async Task<Result<DriverSettlementExpenseLineDto>> CreateExpenseAsync(AddSettlementExpenseDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _expenseValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DriverSettlementExpenseLineDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var settlement = await _context.DriverPayrollSettlements
            .FirstOrDefaultAsync(s => s.Id == dto.DriverPayrollSettlementId && !s.IsDeleted, cancellationToken);

        if (settlement == null)
            return Result<DriverSettlementExpenseLineDto>.Failure($"No se encontró la liquidación {dto.DriverPayrollSettlementId}.");

        if (settlement.Status == DriverPayrollSettlementStatus.Authorized || settlement.Status == DriverPayrollSettlementStatus.DisbursedSpei)
            return Result<DriverSettlementExpenseLineDto>.Failure("No se pueden agregar gastos a una liquidación autorizada.");

        var expense = new DriverSettlementExpenseLine
        {
            CompanyId = dto.CompanyId,
            DriverPayrollSettlementId = dto.DriverPayrollSettlementId,
            ExpenseCategory = dto.ExpenseCategory,
            TicketInvoiceNumber = dto.TicketInvoiceNumber,
            StationOrVendorName = dto.StationOrVendorName,
            ExpenseAmount = dto.ExpenseAmount,
            IsReimbursable = dto.IsReimbursable,
            VoucherFolio = dto.VoucherFolio,
            ApprovedByUser = dto.ApprovedByUser,
            Justification = dto.Justification,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = dto.ApprovedByUser
        };

        _context.DriverSettlementExpenseLines.Add(expense);

        if (dto.IsReimbursable)
        {
            settlement.ExtraordinaryReimbursements += dto.ExpenseAmount;
            settlement.TotalPerceptions += dto.ExpenseAmount;
            settlement.NetPayableAmount += dto.ExpenseAmount;
        }
        else
        {
            settlement.TotalDeductions += dto.ExpenseAmount;
            settlement.NetPayableAmount -= dto.ExpenseAmount;
        }

        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = dto.ApprovedByUser;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<DriverSettlementExpenseLineDto>.Success(MapExpenseToDto(expense));
    }

    public async Task<Result<DriverSettlementDocumentAuditDto>> AuditDocumentAsync(AuditSettlementDocumentDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _auditValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DriverSettlementDocumentAuditDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var audit = new DriverSettlementDocumentAudit
        {
            CompanyId = dto.CompanyId,
            DriverPayrollSettlementId = dto.DriverPayrollSettlementId,
            TripFolio = dto.TripFolio,
            DocumentType = dto.DocumentType,
            IsPhysicallyReceived = dto.IsPhysicallyReceived,
            DigitalFileHash = dto.DigitalFileHash ?? ComputeSha256Hash($"{dto.TripFolio}|{dto.DocumentType}|{DateTime.UtcNow:O}"),
            AuditedByUser = dto.AuditedByUser,
            AuditedAtUtc = DateTime.UtcNow,
            IsApprovedForSettlement = dto.IsApprovedForSettlement,
            Observations = dto.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = dto.AuditedByUser
        };

        _context.DriverSettlementDocumentAudits.Add(audit);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<DriverSettlementDocumentAuditDto>.Success(MapAuditToDto(audit));
    }

    public async Task<List<DriverSettlementBankBatchDto>> GetBankBatchesAsync(int? companyId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.DriverSettlementBankBatches.AsNoTracking().Where(b => !b.IsDeleted);
        if (companyId.HasValue && companyId.Value > 0)
        {
            query = query.Where(b => b.CompanyId == companyId.Value);
        }

        var list = await query.OrderByDescending(b => b.Id).ToListAsync(cancellationToken);
        return list.Select(MapBatchToDto).ToList();
    }

    public async Task<Result<DriverSettlementBankBatchDto>> GenerateBankBatchAsync(GenerateBankBatchDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _batchValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DriverSettlementBankBatchDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var settlements = await _context.DriverPayrollSettlements
            .Where(s => dto.SettlementIds.Contains(s.Id) && s.CompanyId == dto.CompanyId && !s.IsDeleted)
            .ToListAsync(cancellationToken);

        if (settlements.Count == 0)
            return Result<DriverSettlementBankBatchDto>.Failure("No se encontraron liquidaciones válidas para el lote bancario.");

        var nonAuthorized = settlements.Where(s => s.Status != DriverPayrollSettlementStatus.Authorized).ToList();
        if (nonAuthorized.Count > 0)
            return Result<DriverSettlementBankBatchDto>.Failure($"Existen {nonAuthorized.Count} liquidaciones no autorizadas en la selección.");

        var count = await _context.DriverSettlementBankBatches.CountAsync(cancellationToken);
        var batchFolio = $"SPEI-{DateTime.UtcNow.Year}-{(count + 1):D6}";
        var totalAmount = settlements.Sum(s => s.NetPayableAmount);
        var token = Guid.NewGuid().ToString("N");
        var fileName = $"{dto.BankCode}_LIQ_{DateTime.UtcNow:yyyyMMdd_HHmmss}.txt";

        var batch = new DriverSettlementBankBatch
        {
            CompanyId = dto.CompanyId,
            BatchFolio = batchFolio,
            BankCode = dto.BankCode,
            SourceAccount = dto.SourceAccount,
            SettlementsCount = settlements.Count,
            TotalAmountDisbursed = totalAmount,
            LayoutFileName = fileName,
            LayoutContentToken = token,
            DispersedByUser = dto.DispersedByUser,
            DispersedAtUtc = DateTime.UtcNow,
            Status = "GENERADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = dto.DispersedByUser
        };

        foreach (var s in settlements)
        {
            s.Status = DriverPayrollSettlementStatus.DisbursedSpei;
            s.BankLayoutToken = token;
            s.SpeiTrackingKey = $"SPEI-{s.Id}-{DateTime.UtcNow:yyyyMMddHHmmss}";
            s.DisbursedAtUtc = DateTime.UtcNow;
            s.UpdatedAtUtc = DateTime.UtcNow;
            s.UpdatedBy = dto.DispersedByUser;
        }

        _context.DriverSettlementBankBatches.Add(batch);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<DriverSettlementBankBatchDto>.Success(MapBatchToDto(batch));
    }

    private static DriverPayrollSettlementDto MapToDto(DriverPayrollSettlement s) =>
        new(
            s.Id,
            s.CompanyId,
            s.SettlementFolio,
            s.PeriodNumber,
            s.PeriodStartDateUtc,
            s.PeriodEndDateUtc,
            s.DriverEmployeeId,
            s.DriverFullName,
            s.DriverRfc,
            s.TractorUnitCode,
            s.SettlementDateUtc,
            s.TripsCount,
            s.TotalLoadedKm,
            s.TotalEmptyKm,
            s.TotalDistanceKm,
            s.InitialOdometer,
            s.FinalOdometer,
            s.ActualDieselLiters,
            s.ExpectedDieselLiters,
            s.DieselYieldKmPerLiter,
            s.TargetYieldKmPerLiter,
            s.FreightTotalBilled,
            s.TripBaseSalary,
            s.MileageCommissions,
            s.PerformanceBonuses,
            s.ExtraordinaryReimbursements,
            s.TotalPerceptions,
            s.AdvanceAmortizations,
            s.DieselExcessDeductions,
            s.TollDiscrepancyDeductions,
            s.YardAndDamageDeductions,
            s.PersonalLoanDeductions,
            s.SavingsFundDeductions,
            s.TaxWithholdings,
            s.TotalDeductions,
            s.NetPayableAmount,
            s.NetFiscalAmount,
            s.NetNonFiscalAmount,
            s.Currency,
            s.Status,
            s.AuthorizedByUser,
            s.AuthorizedAtUtc,
            s.SecondAuthorizedByUser,
            s.SecondAuthorizedAtUtc,
            s.RevokedByUser,
            s.RevokedAtUtc,
            s.RevocationReason,
            s.CancellationReason,
            s.Notes,
            s.BankLayoutToken,
            s.SpeiTrackingKey,
            s.DisbursedAtUtc,
            s.CfdiFiscalUuid,
            s.CfdiStampedAtUtc,
            s.EmailNotificationSent,
            s.EmailSentAtUtc,
            s.DigitalSecurityHashSha256,
            s.CreatedAtUtc,
            s.Bonuses?.Select(MapBonusToDto).ToList(),
            s.Expenses?.Select(MapExpenseToDto).ToList(),
            s.DocumentAudits?.Select(MapAuditToDto).ToList()
        );

    private static DriverSettlementBonusDetailDto MapBonusToDto(DriverSettlementBonusDetail b) =>
        new(
            b.Id,
            b.CompanyId,
            b.DriverPayrollSettlementId,
            b.BonusType,
            b.BonusDescription,
            b.TargetMetricValue,
            b.ActualMetricValue,
            b.BonusAmount,
            b.ApprovedByUser,
            b.IsFiscalExempt,
            b.Notes,
            b.CreatedAtUtc
        );

    private static DriverSettlementExpenseLineDto MapExpenseToDto(DriverSettlementExpenseLine e) =>
        new(
            e.Id,
            e.CompanyId,
            e.DriverPayrollSettlementId,
            e.ExpenseCategory,
            e.TicketInvoiceNumber,
            e.StationOrVendorName,
            e.ExpenseAmount,
            e.IsReimbursable,
            e.VoucherFolio,
            e.ApprovedByUser,
            e.Justification,
            e.CreatedAtUtc
        );

    private static DriverSettlementDocumentAuditDto MapAuditToDto(DriverSettlementDocumentAudit d) =>
        new(
            d.Id,
            d.CompanyId,
            d.DriverPayrollSettlementId,
            d.TripFolio,
            d.DocumentType,
            d.IsPhysicallyReceived,
            d.DigitalFileHash,
            d.AuditedByUser,
            d.AuditedAtUtc,
            d.IsApprovedForSettlement,
            d.Observations
        );

    private static DriverSettlementBankBatchDto MapBatchToDto(DriverSettlementBankBatch b) =>
        new(
            b.Id,
            b.CompanyId,
            b.BatchFolio,
            b.BankCode,
            b.SourceAccount,
            b.SettlementsCount,
            b.TotalAmountDisbursed,
            b.LayoutFileName,
            b.LayoutContentToken,
            b.DispersedByUser,
            b.DispersedAtUtc,
            b.Status,
            b.ErrorSummary
        );

    private static string ComputeSha256Hash(string rawData)
    {
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(rawData);
    }
}
