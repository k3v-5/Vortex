// —————————————————————————————————————————————————————————————————————————————
// <copyright file="PayrollService.D01131ProfitSharingLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class PayrollService
    {
        public async Task<Result<PagedResult<ProfitSharingReceiptItemDto>>> GetProfitSharingReceiptsAsync(
            ProfitSharingFilterRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<PagedResult<ProfitSharingReceiptItemDto>>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var query = _dbContext.ProfitSharingAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted);

            if (request.PeriodId.HasValue && request.PeriodId.Value > 0)
            {
                query = query.Where(r => r.PeriodId == request.PeriodId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(r => r.Status == request.Status);
            }

            if (!string.IsNullOrWhiteSpace(request.EmployeeSearch))
            {
                query = query.Where(r => r.EmployeeNumber.Contains(request.EmployeeSearch) || r.EmployeeName.Contains(request.EmployeeSearch));
            }

            if (request.ReceiptId.HasValue && request.ReceiptId.Value > 0)
            {
                query = query.Where(r => r.Id == request.ReceiptId.Value);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(r => r.EmployeeNumber)
                .Select(r => new ProfitSharingReceiptItemDto(
                    r.Id,
                    r.CompanyId,
                    r.PeriodId,
                    r.EmployeeNumber,
                    r.EmployeeName,
                    r.TaxableProfitAmount,
                    r.ExemptProfitAmount,
                    r.WithholdingTaxAmount,
                    r.NetProfitSharingAmount,
                    r.TotalWorkedDays,
                    r.AccruedSalary,
                    r.Status,
                    r.AuthorizationType,
                    r.AuthorizedBy,
                    r.AuthorizedAtUtc
                ))
                .ToListAsync(ct);

            return Result<PagedResult<ProfitSharingReceiptItemDto>>.Success(
                new PagedResult<ProfitSharingReceiptItemDto>(items, totalCount, 1, Math.Max(1, totalCount)));
        }

        public async Task<Result<List<ProfitSharingSummaryItemDto>>> GetProfitSharingSummaryAsync(
            ProfitSharingFilterRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<List<ProfitSharingSummaryItemDto>>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var query = _dbContext.ProfitSharingAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted);

            if (request.PeriodId.HasValue && request.PeriodId.Value > 0)
            {
                query = query.Where(r => r.PeriodId == request.PeriodId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(r => r.Status == request.Status);
            }

            var summary = await query
                .GroupBy(r => new { r.CompanyId, r.PeriodId, r.Status })
                .Select(g => new ProfitSharingSummaryItemDto(
                    g.Key.CompanyId,
                    g.Key.PeriodId,
                    "Periodo " + g.Key.PeriodId,
                    g.Count(),
                    g.Sum(x => x.TaxableProfitAmount),
                    g.Sum(x => x.ExemptProfitAmount),
                    g.Sum(x => x.WithholdingTaxAmount),
                    g.Sum(x => x.NetProfitSharingAmount),
                    g.Key.Status
                ))
                .ToListAsync(ct);

            return Result<List<ProfitSharingSummaryItemDto>>.Success(summary);
        }

        public async Task<Result<int>> AuthorizeProfitSharingAsync(
            AuthorizeProfitSharingRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<int>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var query = _dbContext.ProfitSharingAuthorizationRecords
                .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && r.Status == "PENDIENTE");

            if (request.SelectedPeriodIds != null && request.SelectedPeriodIds.Count > 0)
            {
                query = query.Where(r => request.SelectedPeriodIds.Contains(r.PeriodId));
            }
            else if (request.PeriodId > 0)
            {
                query = query.Where(r => r.PeriodId == request.PeriodId);
            }

            var records = await query.ToListAsync(ct);
            if (records.Count == 0)
            {
                return Result<int>.Failure("No se encontró ningún recibo de PTU en estatus PENDIENTE para autorizar.");
            }

            var now = DateTime.UtcNow;
            foreach (var record in records)
            {
                record.Status = "AUTORIZADO";
                record.AuthorizationType = request.AuthorizationType;
                record.AuthorizedBy = request.AuthorizerUser;
                record.AuthorizedAtUtc = now;
                record.UpdatedAtUtc = now;
                record.UpdatedBy = request.AuthorizerUser;
            }

            var affected = await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(records.Count);
        }

        public async Task<Result<int>> CancelProfitSharingAuthorizationAsync(
            CancelProfitSharingAuthorizationRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<int>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var query = _dbContext.ProfitSharingAuthorizationRecords
                .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && r.Status == "AUTORIZADO");

            if (request.SelectedPeriodIds != null && request.SelectedPeriodIds.Count > 0)
            {
                query = query.Where(r => request.SelectedPeriodIds.Contains(r.PeriodId));
            }
            else if (request.PeriodId > 0)
            {
                query = query.Where(r => r.PeriodId == request.PeriodId);
            }

            var records = await query.ToListAsync(ct);
            if (records.Count == 0)
            {
                return Result<int>.Failure("No se encontró ningún recibo de PTU en estatus AUTORIZADO para cancelar.");
            }

            var now = DateTime.UtcNow;
            foreach (var record in records)
            {
                record.Status = "PENDIENTE";
                record.AuthorizedBy = null;
                record.AuthorizedAtUtc = null;
                record.CancelledBy = request.CancelledByUser;
                record.CancelledAtUtc = now;
                record.UpdatedAtUtc = now;
                record.UpdatedBy = request.CancelledByUser;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(records.Count);
        }
    }
}
