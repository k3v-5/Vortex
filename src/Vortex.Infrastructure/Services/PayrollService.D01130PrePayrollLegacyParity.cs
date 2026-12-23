using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService : IPayrollService
{
    // =========================================================================
    // L667: brwAutorizarPrenomina.aspx
    // =========================================================================

    public async Task<Result<List<PrePayrollDetailItemDto>>> GetPrePayrollDetailsAsync(
        PrePayrollFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.PrePayrollAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

            if (filter.PeriodNumber.HasValue && filter.PeriodNumber.Value > 0)
            {
                query = query.Where(x => x.PeriodNumber == filter.PeriodNumber.Value);
            }

            if (filter.PeriodType.HasValue && filter.PeriodType.Value > 0)
            {
                query = query.Where(x => x.PeriodType == filter.PeriodType.Value);
            }

            if (filter.PayrollCatalogId.HasValue && filter.PayrollCatalogId.Value > 0)
            {
                query = query.Where(x => x.PayrollCatalogId == filter.PayrollCatalogId.Value);
            }

            if (filter.PrePayrollId.HasValue && filter.PrePayrollId.Value > 0)
            {
                query = query.Where(x => x.Id == filter.PrePayrollId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.EmployeeSearch))
            {
                query = query.Where(x => x.EmployeeName.Contains(filter.EmployeeSearch) || x.EmployeeNumber.Contains(filter.EmployeeSearch));
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(x => x.Status == filter.Status);
            }

            var items = await query
                .OrderBy(x => x.EmployeeNumber)
                .Select(x => new PrePayrollDetailItemDto(
                    x.Id,
                    x.CompanyId,
                    x.PayrollCatalogId,
                    x.PeriodNumber,
                    x.PeriodType,
                    x.EmployeeNumber,
                    x.EmployeeName,
                    x.CategoryName,
                    x.GrossSalary,
                    x.TotalPerceptions,
                    x.TotalDeductions,
                    x.NetSalary,
                    x.Status,
                    x.AuthorizedBy,
                    x.AuthorizedAtUtc,
                    x.PdfGenerated
                ))
                .ToListAsync(ct);

            return Result<List<PrePayrollDetailItemDto>>.Success(items);
        }
        catch
        {
            return Result<List<PrePayrollDetailItemDto>>.Failure("Ocurrió un error al consultar el detalle de pre-nómina.");
        }
    }

    public async Task<Result<List<PrePayrollSummaryItemDto>>> GetPrePayrollSummaryAsync(
        PrePayrollFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.PrePayrollAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

            if (filter.PeriodNumber.HasValue && filter.PeriodNumber.Value > 0)
            {
                query = query.Where(x => x.PeriodNumber == filter.PeriodNumber.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(x => x.Status == filter.Status);
            }

            var summary = await query
                .GroupBy(x => new { x.CompanyId, x.PeriodNumber, x.PeriodType, x.Status })
                .Select(g => new PrePayrollSummaryItemDto(
                    g.Key.CompanyId,
                    g.Key.PeriodNumber,
                    g.Key.PeriodType,
                    g.Count(),
                    g.Sum(x => x.TotalPerceptions),
                    g.Sum(x => x.TotalDeductions),
                    g.Sum(x => x.NetSalary),
                    g.Key.Status
                ))
                .ToListAsync(ct);

            return Result<List<PrePayrollSummaryItemDto>>.Success(summary);
        }
        catch
        {
            return Result<List<PrePayrollSummaryItemDto>>.Failure("Ocurrió un error al consultar el resumen de pre-nómina.");
        }
    }

    public async Task<Result<AuthorizePrePayrollBatchResponse>> AuthorizePrePayrollBatchAsync(
        AuthorizePrePayrollBatchRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.PrePayrollAuthorizationRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PeriodNumber == request.PeriodNumber);

            if (request.ReceiptIds != null && request.ReceiptIds.Count > 0)
            {
                query = query.Where(x => request.ReceiptIds.Contains(x.Id));
            }

            var records = await query.ToListAsync(ct);

            if (records.Count == 0)
            {
                return Result<AuthorizePrePayrollBatchResponse>.Failure("No se encontraron recibos pendientes para autorizar en el periodo seleccionado.");
            }

            int count = 0;
            foreach (var rec in records)
            {
                rec.Status = "AUTORIZADO";
                rec.AuthorizedBy = request.UserName;
                rec.AuthorizedAtUtc = DateTime.UtcNow;
                rec.PdfGenerated = true;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = request.UserName;
                count++;
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<AuthorizePrePayrollBatchResponse>.Success(new AuthorizePrePayrollBatchResponse(
                request.PeriodNumber,
                count,
                $"Se autorizaron todos los recibos seleccionados ({count} recibos)."
            ));
        }
        catch
        {
            return Result<AuthorizePrePayrollBatchResponse>.Failure("Ocurrió un error al autorizar los recibos de pre-nómina.");
        }
    }

    public async Task<Result<CancelPrePayrollBatchResponse>> CancelPrePayrollBatchAsync(
        CancelPrePayrollBatchRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var records = await _dbContext.PrePayrollAuthorizationRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PeriodNumber == request.PeriodNumber)
                .ToListAsync(ct);

            if (records.Count == 0)
            {
                return Result<CancelPrePayrollBatchResponse>.Failure("No se encontraron recibos para cancelar en el periodo indicado.");
            }

            int count = 0;
            foreach (var rec in records)
            {
                rec.Status = "CANCELADO";
                rec.AuthorizedBy = null;
                rec.AuthorizedAtUtc = null;
                rec.PdfGenerated = false;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = request.UserName;
                count++;
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<CancelPrePayrollBatchResponse>.Success(new CancelPrePayrollBatchResponse(
                request.PeriodNumber,
                count,
                $"Se cancelaron todos los recibos ({count} recibos)."
            ));
        }
        catch
        {
            return Result<CancelPrePayrollBatchResponse>.Failure("Ocurrió un error al cancelar los recibos de pre-nómina.");
        }
    }

    public async Task<Result<RecalculatePrePayrollAmountsResponse>> RecalculatePrePayrollAmountsAsync(
        RecalculatePrePayrollAmountsRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var records = await _dbContext.PrePayrollAuthorizationRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PeriodNumber == request.PeriodNumber && x.Status != "AUTORIZADO")
                .ToListAsync(ct);

            int count = 0;
            foreach (var rec in records)
            {
                // Emulate recalculating perceptions, deductions, net salary
                rec.NetSalary = rec.GrossSalary + rec.TotalPerceptions - rec.TotalDeductions;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = request.UserName;
                count++;
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<RecalculatePrePayrollAmountsResponse>.Success(new RecalculatePrePayrollAmountsResponse(
                request.PeriodNumber,
                count,
                $"Se recalcularon los importes de {count} recibos de pre-nómina."
            ));
        }
        catch
        {
            return Result<RecalculatePrePayrollAmountsResponse>.Failure("Ocurrió un error al recalcular los importes de pre-nómina.");
        }
    }
}
