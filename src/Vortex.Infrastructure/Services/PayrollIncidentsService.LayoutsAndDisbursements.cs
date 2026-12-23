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

public partial class PayrollIncidentsService
{
    public async Task<Result<List<PayrollConceptLayoutBatchDto>>> GetLayoutBatchesAsync(int companyId, int? periodId = null, CancellationToken ct = default)
    {
        var query = _context.PayrollConceptLayoutBatches.Where(x => x.CompanyId == companyId);
        if (periodId.HasValue && periodId.Value > 0)
            query = query.Where(x => x.PayrollPeriodId == periodId.Value);

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new PayrollConceptLayoutBatchDto(
                x.Id, x.CompanyId, x.BatchFolio, x.PayrollPeriodId, x.PeriodCode,
                x.FileName, x.LayoutType, x.TotalRows, x.ValidRows, x.ErrorRows,
                x.TotalAmountPerceptions, x.TotalAmountDeductions, x.Status,
                x.ValidationNotes, x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<List<PayrollConceptLayoutBatchDto>>.Success(list);
    }

    public async Task<Result<List<PayrollConceptLayoutItemDto>>> GetLayoutBatchItemsAsync(int batchId, int companyId, CancellationToken ct = default)
    {
        var list = await _context.PayrollConceptLayoutItems
            .Where(x => x.CompanyId == companyId && x.BatchId == batchId)
            .OrderBy(x => x.RowNumber)
            .Select(x => new PayrollConceptLayoutItemDto(
                x.Id, x.BatchId, x.RowNumber, x.EmployeeCode, x.EmployeeFullName,
                x.ConceptCode, x.ConceptName, x.ConceptType, x.Amount,
                x.HoursOrDays, x.Reference, x.IsValid, x.ErrorMessage
            ))
            .ToListAsync(ct);

        return Result<List<PayrollConceptLayoutItemDto>>.Success(list);
    }

    public async Task<Result<PayrollConceptLayoutBatchDto>> ProcessLayoutBatchAsync(int companyId, ProcessPayrollLayoutRequest request, string user, CancellationToken ct = default)
    {
        var batchFolio = $"LAY-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

        var totalPerceptions = 0m;
        var totalDeductions = 0m;
        var validCount = 0;
        var errorCount = 0;

        var items = new List<PayrollConceptLayoutItem>();

        foreach (var row in request.Rows)
        {
            var isValid = true;
            string? error = null;

            if (string.IsNullOrWhiteSpace(row.EmployeeCode))
            {
                isValid = false;
                error = "Código de empleado vacío.";
            }
            else if (row.Amount <= 0)
            {
                isValid = false;
                error = "El monto debe ser estrictamente positivo.";
            }

            if (isValid)
            {
                validCount++;
                if (row.ConceptType == "Percepcion")
                    totalPerceptions += row.Amount;
                else
                    totalDeductions += row.Amount;
            }
            else
            {
                errorCount++;
            }

            items.Add(new PayrollConceptLayoutItem
            {
                CompanyId = companyId,
                RowNumber = row.RowNumber,
                EmployeeCode = row.EmployeeCode.Trim(),
                EmployeeFullName = row.EmployeeFullName?.Trim() ?? string.Empty,
                ConceptCode = row.ConceptCode.Trim(),
                ConceptName = row.ConceptName?.Trim() ?? string.Empty,
                ConceptType = row.ConceptType,
                Amount = row.Amount,
                HoursOrDays = row.HoursOrDays,
                Reference = row.Reference,
                IsValid = isValid,
                ErrorMessage = error
            });
        }

        var batch = new PayrollConceptLayoutBatch
        {
            CompanyId = companyId,
            BatchFolio = batchFolio,
            PayrollPeriodId = request.PayrollPeriodId,
            PeriodCode = request.PeriodCode.Trim(),
            FileName = request.FileName.Trim(),
            LayoutType = request.LayoutType,
            TotalRows = request.Rows.Count,
            ValidRows = validCount,
            ErrorRows = errorCount,
            TotalAmountPerceptions = totalPerceptions,
            TotalAmountDeductions = totalDeductions,
            Status = errorCount == 0 ? "Validated" : "PartiallyValid",
            ValidationNotes = $"Procesadas {request.Rows.Count} filas. {validCount} válidas, {errorCount} con observaciones.",
            CreatedBy = user,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _context.PayrollConceptLayoutBatches.AddAsync(batch, ct);
        await _context.SaveChangesAsync(ct);

        foreach (var item in items)
        {
            item.BatchId = batch.Id;
        }
        await _context.PayrollConceptLayoutItems.AddRangeAsync(items, ct);
        await _context.SaveChangesAsync(ct);

        return Result<PayrollConceptLayoutBatchDto>.Success(new PayrollConceptLayoutBatchDto(
            batch.Id, batch.CompanyId, batch.BatchFolio, batch.PayrollPeriodId,
            batch.PeriodCode, batch.FileName, batch.LayoutType, batch.TotalRows,
            batch.ValidRows, batch.ErrorRows, batch.TotalAmountPerceptions,
            batch.TotalAmountDeductions, batch.Status, batch.ValidationNotes,
            batch.CreatedAtUtc
        ));
    }

    public async Task<Result<List<NonFiscalPayrollTreasuryDisbursementDto>>> GetNonFiscalDisbursementsAsync(int companyId, int? periodId = null, CancellationToken ct = default)
    {
        var query = _context.NonFiscalPayrollTreasuryDisbursements.Where(x => x.CompanyId == companyId);
        if (periodId.HasValue && periodId.Value > 0)
            query = query.Where(x => x.PayrollPeriodId == periodId.Value);

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new NonFiscalPayrollTreasuryDisbursementDto(
                x.Id, x.CompanyId, x.Folio, x.PayrollPeriodId, x.PeriodCode,
                x.DisbursementDate, x.TotalAmount, x.BankAccountId,
                x.BankAccountNumber, x.PaymentMethod, x.DisbursementStatus,
                x.DisbursedBy, x.DisbursedAtUtc, x.Comments
            ))
            .ToListAsync(ct);

        return Result<List<NonFiscalPayrollTreasuryDisbursementDto>>.Success(list);
    }

    public async Task<Result<NonFiscalPayrollTreasuryDisbursementDto>> CreateNonFiscalDisbursementAsync(int companyId, CreateNonFiscalTreasuryDisbursementRequest request, CancellationToken ct = default)
    {
        var folio = $"DISP-NF-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

        var entity = new NonFiscalPayrollTreasuryDisbursement
        {
            CompanyId = companyId,
            Folio = folio,
            PayrollPeriodId = request.PayrollPeriodId,
            PeriodCode = request.PeriodCode.Trim(),
            DisbursementDate = request.DisbursementDate,
            TotalAmount = request.TotalAmount,
            BankAccountId = request.BankAccountId,
            BankAccountNumber = request.BankAccountNumber.Trim(),
            PaymentMethod = request.PaymentMethod,
            DisbursementStatus = "Disbursed",
            DisbursedBy = request.DisbursedBy.Trim(),
            DisbursedAtUtc = DateTime.UtcNow,
            Comments = request.Comments,
            CreatedBy = request.DisbursedBy,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _context.NonFiscalPayrollTreasuryDisbursements.AddAsync(entity, ct);

        var ap = new NonFiscalPayrollAccountPayable
        {
            CompanyId = companyId,
            Folio = $"CXP-NF-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString()[..6].ToUpper()}",
            PayrollPeriodId = request.PayrollPeriodId,
            PeriodCode = request.PeriodCode,
            BeneficiaryName = $"Dispersión Tesorería - {request.PeriodCode}",
            AccountingAccountId = 2101,
            AccountingAccountCode = "210-01-001",
            Concept = $"Dispersión de Nómina No Fiscal {request.PeriodCode}",
            TotalAmount = request.TotalAmount,
            DueDate = DateTime.UtcNow.AddDays(7),
            Status = "Paid",
            HmacSignature = GenerateHmacToken($"{folio}|{request.TotalAmount}")
        };
        await _context.NonFiscalPayrollAccountsPayable.AddAsync(ap, ct);

        await _context.SaveChangesAsync(ct);

        return Result<NonFiscalPayrollTreasuryDisbursementDto>.Success(new NonFiscalPayrollTreasuryDisbursementDto(
            entity.Id, entity.CompanyId, entity.Folio, entity.PayrollPeriodId,
            entity.PeriodCode, entity.DisbursementDate, entity.TotalAmount,
            entity.BankAccountId, entity.BankAccountNumber, entity.PaymentMethod,
            entity.DisbursementStatus, entity.DisbursedBy, entity.DisbursedAtUtc,
            entity.Comments
        ));
    }

    public async Task<Result<List<NonFiscalPayrollAccountPayableDto>>> GetNonFiscalAccountsPayableAsync(int companyId, int? periodId = null, CancellationToken ct = default)
    {
        var query = _context.NonFiscalPayrollAccountsPayable.Where(x => x.CompanyId == companyId);
        if (periodId.HasValue && periodId.Value > 0)
            query = query.Where(x => x.PayrollPeriodId == periodId.Value);

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new NonFiscalPayrollAccountPayableDto(
                x.Id, x.CompanyId, x.Folio, x.PayrollPeriodId, x.PeriodCode,
                x.BeneficiaryName, x.AccountingAccountId, x.AccountingAccountCode,
                x.Concept, x.TotalAmount, x.DueDate, x.Status, x.HmacSignature
            ))
            .ToListAsync(ct);

        return Result<List<NonFiscalPayrollAccountPayableDto>>.Success(list);
    }
}
