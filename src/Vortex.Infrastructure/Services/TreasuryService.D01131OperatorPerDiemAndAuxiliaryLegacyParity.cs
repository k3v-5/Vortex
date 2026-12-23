// —————————————————————————————————————————————————————————————————————————————
// <copyright file="TreasuryService.D01131OperatorPerDiemAndAuxiliaryLegacyParity.cs" company="Vortex">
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
    public partial class TreasuryService
    {
        public async Task<Result<PagedResult<OperatorPerDiemItemDto>>> GetOperatorPerDiemsAsync(
            OperatorPerDiemFilterRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<PagedResult<OperatorPerDiemItemDto>>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var query = _context.OperatorPerDiemTravelExpenseAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted);

            if (request.VoucherFolio.HasValue && request.VoucherFolio.Value > 0)
            {
                query = query.Where(r => r.VoucherFolio == request.VoucherFolio.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.OperatorSearch))
            {
                query = query.Where(r => r.OperatorName.Contains(request.OperatorSearch) || r.EmployeeNumber.Contains(request.OperatorSearch));
            }

            if (!string.IsNullOrWhiteSpace(request.Concept))
            {
                query = query.Where(r => r.ExpenseConcept.Contains(request.Concept));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(r => r.Status == request.Status);
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(r => r.RequestDate >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(r => r.RequestDate <= request.EndDate.Value);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new OperatorPerDiemItemDto(
                    r.Id,
                    r.CompanyId,
                    r.VoucherFolio,
                    r.AdditionalDepositRequestId,
                    r.EmployeeNumber,
                    r.OperatorName,
                    r.RequestDate,
                    r.AuthorizedDate,
                    r.ExpenseConcept,
                    r.RequestedAmount,
                    r.AuthorizedAmount,
                    r.Status,
                    r.AuthorizedBy
                ))
                .ToListAsync(ct);

            return Result<PagedResult<OperatorPerDiemItemDto>>.Success(
                new PagedResult<OperatorPerDiemItemDto>(items, totalCount, 1, Math.Max(1, totalCount)));
        }

        public async Task<Result<int>> AuthorizeOperatorPerDiemBatchAsync(
            AuthorizeOperatorPerDiemBatchRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<int>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            if (request.Items == null || request.Items.Count == 0)
            {
                return Result<int>.Failure("No se enviaron viáticos para autorizar.");
            }

            var folios = request.Items.Select(i => i.VoucherFolio).ToList();
            var records = await _context.OperatorPerDiemTravelExpenseAuthorizationRecords
                .Where(r => r.CompanyId == request.CompanyId && folios.Contains(r.VoucherFolio) && !r.IsDeleted)
                .ToListAsync(ct);

            if (records.Count == 0)
            {
                return Result<int>.Failure("No se encontró ningún registro de viáticos coincidente.");
            }

            var now = DateTime.UtcNow;
            foreach (var record in records)
            {
                var inputItem = request.Items.FirstOrDefault(i => i.VoucherFolio == record.VoucherFolio);
                if (inputItem != null && inputItem.AuthorizedAmount > 0)
                {
                    record.AuthorizedAmount = inputItem.AuthorizedAmount;
                }
                else
                {
                    record.AuthorizedAmount = record.RequestedAmount;
                }

                record.Status = "AUTORIZADA";
                record.AuthorizedBy = request.AuthorizerUser;
                record.AuthorizedDate = now;
                record.UpdatedAtUtc = now;
                record.UpdatedBy = request.AuthorizerUser;
            }

            await _context.SaveChangesAsync(ct);
            return Result<int>.Success(records.Count);
        }

        public async Task<Result<int>> CancelOperatorPerDiemBatchAsync(
            CancelOperatorPerDiemBatchRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<int>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            if (request.Items == null || request.Items.Count == 0)
            {
                return Result<int>.Failure("No se enviaron viáticos para cancelar.");
            }

            var folios = request.Items.Select(i => i.VoucherFolio).ToList();
            var records = await _context.OperatorPerDiemTravelExpenseAuthorizationRecords
                .Where(r => r.CompanyId == request.CompanyId && folios.Contains(r.VoucherFolio) && !r.IsDeleted)
                .ToListAsync(ct);

            if (records.Count == 0)
            {
                return Result<int>.Failure("No se encontró ningún registro de viáticos para cancelar.");
            }

            var now = DateTime.UtcNow;
            foreach (var record in records)
            {
                record.Status = "CANCELADA";
                record.CancelledBy = request.CancelledByUser;
                record.UpdatedAtUtc = now;
                record.UpdatedBy = request.CancelledByUser;
            }

            await _context.SaveChangesAsync(ct);
            return Result<int>.Success(records.Count);
        }

        public async Task<Result<bool>> RevertOperatorPerDiemToRegisteredAsync(
            RevertOperatorPerDiemToRegisteredRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<bool>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var record = await _context.OperatorPerDiemTravelExpenseAuthorizationRecords
                .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.VoucherFolio == request.VoucherFolio && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<bool>.Failure("No se encontró el vale de viático para regresar a registrada.");
            }

            record.Status = "REGISTRADA";
            record.AuthorizedBy = null;
            record.AuthorizedDate = null;
            record.CancelledBy = null;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = request.User;

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }

        public async Task<Result<PagedResult<GeneralLedgerAuxiliaryItemDto>>> GetGeneralLedgerAuxiliaryAsync(
            GeneralLedgerAuxiliaryFilterRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<PagedResult<GeneralLedgerAuxiliaryItemDto>>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var query = _context.GeneralLedgerAuxiliaryInquiryRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.AccountStart))
            {
                query = query.Where(r => string.Compare(r.AccountNumber, request.AccountStart) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(request.AccountEnd))
            {
                query = query.Where(r => string.Compare(r.AccountNumber, request.AccountEnd) <= 0);
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(r => r.VoucherDate >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(r => r.VoucherDate <= request.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Beneficiary))
            {
                query = query.Where(r => r.BeneficiaryName.Contains(request.Beneficiary));
            }

            if (!string.IsNullOrWhiteSpace(request.Reference))
            {
                query = query.Where(r => r.Reference.Contains(request.Reference));
            }

            if (!string.IsNullOrWhiteSpace(request.Concept))
            {
                query = query.Where(r => r.Concept.Contains(request.Concept));
            }

            if (!string.IsNullOrWhiteSpace(request.PolicyNumber))
            {
                query = query.Where(r => r.VoucherNumber == request.PolicyNumber);
            }

            if (!string.IsNullOrWhiteSpace(request.PolicyType))
            {
                query = query.Where(r => r.VoucherType == request.PolicyType);
            }

            if (!string.IsNullOrWhiteSpace(request.PolicyStatus))
            {
                query = query.Where(r => r.PolicyStatus == request.PolicyStatus);
            }

            if (!string.IsNullOrWhiteSpace(request.PolicyOrigin))
            {
                query = query.Where(r => r.PolicyOrigin == request.PolicyOrigin);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(r => r.AccountNumber)
                .ThenBy(r => r.VoucherDate)
                .Select(r => new GeneralLedgerAuxiliaryItemDto(
                    r.Id,
                    r.CompanyId,
                    r.AccountNumber,
                    r.AccountName,
                    r.VoucherDate,
                    r.VoucherNumber,
                    r.VoucherType,
                    r.PolicyOrigin,
                    r.Reference,
                    r.Concept,
                    r.BeneficiaryName,
                    r.InitialBalance,
                    r.DebitAmount,
                    r.CreditAmount,
                    r.RunningBalance,
                    r.ReportToken,
                    r.HasDetail,
                    r.PolicyStatus
                ))
                .ToListAsync(ct);

            return Result<PagedResult<GeneralLedgerAuxiliaryItemDto>>.Success(
                new PagedResult<GeneralLedgerAuxiliaryItemDto>(items, totalCount, 1, Math.Max(1, totalCount)));
        }

        public async Task<Result<GeneralLedgerAuxiliaryTotalsDto>> GetGeneralLedgerAuxiliaryTotalsAsync(
            string reportToken,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(reportToken))
            {
                return Result<GeneralLedgerAuxiliaryTotalsDto>.Failure("El token de reporte es obligatorio.");
            }

            var records = await _context.GeneralLedgerAuxiliaryInquiryRecords
                .AsNoTracking()
                .Where(r => r.ReportToken == reportToken && !r.IsDeleted)
                .ToListAsync(ct);

            var totalDebits = records.Sum(r => r.DebitAmount);
            var totalCredits = records.Sum(r => r.CreditAmount);
            var netBalance = totalDebits - totalCredits;

            return Result<GeneralLedgerAuxiliaryTotalsDto>.Success(
                new GeneralLedgerAuxiliaryTotalsDto(reportToken, totalDebits, totalCredits, netBalance));
        }
    }
}
