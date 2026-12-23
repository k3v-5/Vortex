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
    public async Task<Result<List<ImssConfrontaBatchDto>>> GetBatchesAsync(int companyId)
    {

        var items = await _context.ImssConfrontaBatches
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.FiscalYear)
            .ThenByDescending(x => x.FiscalMonth)
            .Select(x => new ImssConfrontaBatchDto(
                x.Id,
                x.CompanyId,
                x.BatchFolio,
                x.FiscalYear,
                x.FiscalMonth,
                x.BatchType,
                x.SourceFileName,
                x.TotalRecordsProcessed,
                x.DiscrepanciesCount,
                x.TotalErpSbcSumMxn,
                x.TotalImssSbcSumMxn,
                x.TotalVarianceMxn,
                x.Status,
                x.ProcessedBy,
                x.ProcessedDateUtc,
                x.SummaryNotes))
            .ToListAsync();

        return Result<List<ImssConfrontaBatchDto>>.Success(items);
    }

    public async Task<Result<ImssConfrontaBatchDto>> CreateBatchAsync(CreateImssConfrontaBatchRequest request, int companyId)
    {
        var policy = _policyProvider.GetPolicy<IImssFiscalAuditPolicy>(companyId);

        var variance = Math.Abs(request.TotalErpSbcSumMxn - request.TotalImssSbcSumMxn);
        var status = variance > policy.SbcVarianceThresholdMxn ? "HAS_DISCREPANCIES" : "PROCESSED";

        var count = await _context.ImssConfrontaBatches.CountAsync(x => x.CompanyId == companyId) + 1;
        var folio = $"CONF-{request.FiscalYear}-{request.FiscalMonth:D2}-{count:D4}";

        var batch = new ImssConfrontaBatch
        {
            CompanyId = companyId,
            BatchFolio = folio,
            FiscalYear = request.FiscalYear,
            FiscalMonth = request.FiscalMonth,
            BatchType = request.BatchType,
            SourceFileName = request.SourceFileName,
            TotalRecordsProcessed = request.TotalRecordsProcessed,
            DiscrepanciesCount = request.DiscrepanciesCount,
            TotalErpSbcSumMxn = request.TotalErpSbcSumMxn,
            TotalImssSbcSumMxn = request.TotalImssSbcSumMxn,
            TotalVarianceMxn = variance,
            Status = status,
            ProcessedBy = request.ProcessedBy,
            ProcessedDateUtc = DateTime.UtcNow,
            SummaryNotes = request.SummaryNotes
        };

        _context.ImssConfrontaBatches.Add(batch);
        await _context.SaveChangesAsync();

        return Result<ImssConfrontaBatchDto>.Success(new ImssConfrontaBatchDto(
            batch.Id,
            batch.CompanyId,
            batch.BatchFolio,
            batch.FiscalYear,
            batch.FiscalMonth,
            batch.BatchType,
            batch.SourceFileName,
            batch.TotalRecordsProcessed,
            batch.DiscrepanciesCount,
            batch.TotalErpSbcSumMxn,
            batch.TotalImssSbcSumMxn,
            batch.TotalVarianceMxn,
            batch.Status,
            batch.ProcessedBy,
            batch.ProcessedDateUtc,
            batch.SummaryNotes));
    }

    public async Task<Result<List<ImssConfrontaDiscrepancyDto>>> GetDiscrepanciesAsync(int companyId, int? batchId = null)
    {

        var query = _context.ImssConfrontaDiscrepancies.Where(x => x.CompanyId == companyId);
        if (batchId.HasValue && batchId.Value > 0)
        {
            query = query.Where(x => x.BatchId == batchId.Value);
        }

        var items = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new ImssConfrontaDiscrepancyDto(
                x.Id,
                x.CompanyId,
                x.BatchId,
                x.DiscrepancyFolio,
                x.EmployeeNumber,
                x.SocialSecurityNumber,
                x.Curp,
                x.EmployeeFullName,
                x.DiscrepancyType,
                x.ErpValue,
                x.ImssValue,
                x.VarianceAmount,
                x.Severity,
                x.Status,
                x.ResolutionNotes,
                x.ResolvedBy,
                x.ResolvedAtUtc))
            .ToListAsync();

        return Result<List<ImssConfrontaDiscrepancyDto>>.Success(items);
    }

    public async Task<Result<ImssConfrontaDiscrepancyDto>> ResolveDiscrepancyAsync(ResolveDiscrepancyRequest request, int companyId)
    {
        var item = await _context.ImssConfrontaDiscrepancies.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId);
        if (item == null)
            return Result<ImssConfrontaDiscrepancyDto>.Failure("DISCREPANCY_NOT_FOUND", "La inconsistencia no fue encontrada.");

        item.Status = "RESOLVED";
        item.ResolutionNotes = request.ResolutionNotes;
        item.ResolvedBy = request.ResolvedBy;
        item.ResolvedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Result<ImssConfrontaDiscrepancyDto>.Success(new ImssConfrontaDiscrepancyDto(
            item.Id,
            item.CompanyId,
            item.BatchId,
            item.DiscrepancyFolio,
            item.EmployeeNumber,
            item.SocialSecurityNumber,
            item.Curp,
            item.EmployeeFullName,
            item.DiscrepancyType,
            item.ErpValue,
            item.ImssValue,
            item.VarianceAmount,
            item.Severity,
            item.Status,
            item.ResolutionNotes,
            item.ResolvedBy,
            item.ResolvedAtUtc));
    }
}
