using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services
{
    public partial class TollAndManeuverService
    {
        public async Task<Result<IReadOnlyList<TollCrossingTransactionDto>>> GetTollCrossingTransactionsAsync(int? unitId = null, string? auditStatus = null)
        {
            var query = _context.TollCrossingTransactions.AsNoTracking();

            if (unitId.HasValue && unitId.Value > 0)
                query = query.Where(t => t.UnitId == unitId.Value);

            if (!string.IsNullOrWhiteSpace(auditStatus))
                query = query.Where(t => t.AuditStatus == auditStatus);

            var list = await query
                .OrderByDescending(t => t.CrossingTimestampUtc)
                .Select(t => MapCrossingToDto(t))
                .ToListAsync();

            return Result<IReadOnlyList<TollCrossingTransactionDto>>.Success(list);
        }

        public async Task<Result<TollCrossingTransactionDto>> CreateTollCrossingAsync(RecordTollCrossingRequest request)
        {
            var validation = await _recordCrossingValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<TollCrossingTransactionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var (auditStatus, _, isDeduction, remarks) = Policy.EvaluateTollCrossing(
                request.IsAuthorizedRoute,
                request.ExpectedAmount,
                request.ChargedAmount,
                expectedAxles: 6,
                billedAxles: request.BilledAxlesCount
            );

            var folio = $"TX-TOLL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            var entity = new TollCrossingTransaction
            {
                CompanyId = CurrentCompanyId,
                TransactionFolio = folio,
                VehicleTollTagId = request.VehicleTollTagId,
                TagCardNumber = request.TagCardNumber,
                UnitId = request.UnitId,
                EconomicNumber = request.EconomicNumber,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                TripAssignmentId = request.TripAssignmentId,
                TripAssignmentFolio = request.TripAssignmentFolio,
                TollBoothId = request.TollBoothId,
                BoothCode = request.BoothCode,
                BoothName = request.BoothName,
                LaneNumber = request.LaneNumber,
                CrossingTimestampUtc = request.CrossingTimestampUtc,
                BilledAxlesCount = request.BilledAxlesCount,
                ExpectedAmount = request.ExpectedAmount,
                ChargedAmount = request.ChargedAmount,
                PaymentMethod = request.PaymentMethod,
                AuthorizationFolio = request.AuthorizationFolio,
                TagProvider = request.TagProvider,
                AuditStatus = auditStatus,
                AuditRemarks = remarks,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.TollCrossingTransactions.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<TollCrossingTransactionDto>.Success(MapCrossingToDto(entity));
        }

        public async Task<Result<IReadOnlyList<TollInvoiceReconciliationDto>>> GetTollReconciliationsAsync()
        {
            var list = await _context.TollInvoiceReconciliations
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => MapReconciliationToDto(r))
                .ToListAsync();

            return Result<IReadOnlyList<TollInvoiceReconciliationDto>>.Success(list);
        }

        public async Task<Result<TollInvoiceReconciliationDto>> ProcessTollInvoiceReconciliationAsync(RunTollInvoiceReconciliationRequest request)
        {
            var validation = await _runReconciliationValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<TollInvoiceReconciliationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var crossings = await _context.TollCrossingTransactions
                .Where(c => c.TagProvider == request.TagProvider &&
                            c.CrossingTimestampUtc >= request.PeriodStartDateUtc &&
                            c.CrossingTimestampUtc <= request.PeriodEndDateUtc)
                .ToListAsync();

            var totalExpected = crossings.Sum(c => c.ExpectedAmount);

            var (status, diff, _, notes) = Policy.EvaluateTollInvoiceReconciliation(totalExpected, request.TotalInvoiceAmount);

            var folio = $"CONC-TOLL-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

            var entity = new TollInvoiceReconciliation
            {
                CompanyId = CurrentCompanyId,
                ReconciliationFolio = folio,
                TagProvider = request.TagProvider,
                SupplierInvoiceFolio = request.SupplierInvoiceFolio,
                SupplierInvoiceUuid = request.SupplierInvoiceUuid,
                InvoiceDateUtc = request.InvoiceDateUtc,
                PeriodStartDateUtc = request.PeriodStartDateUtc,
                PeriodEndDateUtc = request.PeriodEndDateUtc,
                TotalCrossingsCount = crossings.Count,
                TotalExpectedAmount = totalExpected,
                TotalInvoiceAmount = request.TotalInvoiceAmount,
                Status = status,
                ResolutionNotes = $"{request.ResolutionNotes} | {notes}",
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.TollInvoiceReconciliations.AddAsync(entity);
            await _context.SaveChangesAsync();

            foreach (var c in crossings)
            {
                c.TollInvoiceReconciliationId = entity.Id;
                c.UpdatedAtUtc = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();

            return Result<TollInvoiceReconciliationDto>.Success(MapReconciliationToDto(entity));
        }
    }
}
