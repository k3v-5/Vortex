using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class OperatorTripSettlementService
    {
        public async Task<List<OperatorTripSettlementPeriodDto>> GetSettlementPeriodsAsync(int companyId, int? fiscalYear, CancellationToken cancellationToken = default)
        {

            var query = _dbContext.OperatorTripSettlementPeriods
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted);

            if (fiscalYear.HasValue && fiscalYear.Value > 0)
                query = query.Where(p => p.FiscalYear == fiscalYear.Value);

            var list = await query
                .OrderByDescending(p => p.FiscalYear)
                .ThenByDescending(p => p.PeriodNumber)
                .ToListAsync(cancellationToken);

            return list.Select(p => new OperatorTripSettlementPeriodDto
            {
                Id = p.Id,
                CompanyId = p.CompanyId,
                FiscalYear = p.FiscalYear,
                Month = p.Month,
                PeriodNumber = p.PeriodNumber,
                PeriodType = p.PeriodType,
                PeriodName = p.PeriodName,
                StartDateUtc = p.StartDateUtc,
                EndDateUtc = p.EndDateUtc,
                CutoffDateUtc = p.CutoffDateUtc,
                IsClosed = p.IsClosed,
                ClosedDateUtc = p.ClosedDateUtc,
                ClosedBy = p.ClosedBy,
                DigitalClosureStamp = p.DigitalClosureStamp,
                TotalSettlementsCount = p.TotalSettlementsCount,
                TotalDispersedAmount = p.TotalDispersedAmount
            }).ToList();
        }

        public async Task<Result<OperatorTripSettlementPeriodDto>> CreateSettlementPeriodAsync(CreateSettlementPeriodRequest request, CancellationToken cancellationToken = default)
        {
            var exists = await _dbContext.OperatorTripSettlementPeriods.AnyAsync(p =>
                p.CompanyId == request.CompanyId &&
                p.FiscalYear == request.FiscalYear &&
                p.PeriodNumber == request.PeriodNumber &&
                !p.IsDeleted, cancellationToken);

            if (exists)
            {
                return Result<OperatorTripSettlementPeriodDto>.Failure($"Ya existe el periodo #{request.PeriodNumber} para el ejercicio fiscal {request.FiscalYear}.");
            }

            var period = new OperatorTripSettlementPeriod
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                Month = request.Month,
                PeriodNumber = request.PeriodNumber,
                PeriodType = request.PeriodType,
                PeriodName = request.PeriodName,
                StartDateUtc = request.StartDateUtc,
                EndDateUtc = request.EndDateUtc,
                CutoffDateUtc = request.CutoffDateUtc,
                IsClosed = false,
                TotalSettlementsCount = 0,
                TotalDispersedAmount = 0m,
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.OperatorTripSettlementPeriods.Add(period);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<OperatorTripSettlementPeriodDto>.Success(new OperatorTripSettlementPeriodDto
            {
                Id = period.Id,
                CompanyId = period.CompanyId,
                FiscalYear = period.FiscalYear,
                Month = period.Month,
                PeriodNumber = period.PeriodNumber,
                PeriodType = period.PeriodType,
                PeriodName = period.PeriodName,
                StartDateUtc = period.StartDateUtc,
                EndDateUtc = period.EndDateUtc,
                CutoffDateUtc = period.CutoffDateUtc,
                IsClosed = false
            });
        }

        public async Task<Result<bool>> CloseSettlementPeriodAsync(int periodId, string closedBy, CancellationToken cancellationToken = default)
        {
            var period = await _dbContext.OperatorTripSettlementPeriods
                .FirstOrDefaultAsync(p => p.Id == periodId && !p.IsDeleted, cancellationToken);

            if (period == null)
            {
                return Result<bool>.Failure("El periodo solicitado no existe.");
            }

            if (period.IsClosed)
            {
                return Result<bool>.Failure("El periodo ya se encuentra formalmente cerrado y congelado.");
            }

            var settlements = await _dbContext.OperatorTripSettlements
                .Where(s => s.SettlementPeriodId == periodId && !s.IsDeleted)
                .ToListAsync(cancellationToken);

            var rawData = $"{period.CompanyId}|{period.FiscalYear}|{period.PeriodNumber}|{settlements.Count}|{closedBy}|CLOSE-SETTLEMENT-PERIOD";
                        var stamp = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawData);

            period.IsClosed = true;
            period.ClosedBy = closedBy;
            period.ClosedDateUtc = DateTime.UtcNow;
            period.DigitalClosureStamp = stamp;
            period.TotalSettlementsCount = settlements.Count;
            period.TotalDispersedAmount = settlements.Sum(s => s.NetPayableAmount);
            period.UpdatedAtUtc = DateTime.UtcNow;
            period.UpdatedBy = closedBy;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }

        public async Task<List<CreateSettlementLineItem>> GetUnsettledTripsAsync(int companyId, int? operatorId, CancellationToken cancellationToken = default)
        {
            var list = new List<CreateSettlementLineItem>
            {
                new CreateSettlementLineItem
                {
                    TripAssignmentOrderId = 10541,
                    TripFolio = "OA-2026-10541",
                    WaybillNumber = "CP-2026-08412",
                    OriginLocation = "Monterrey Central",
                    DestinationLocation = "Querétaro Parque Ind.",
                    ClientName = "Acero Prime de México",
                    TripStartDateUtc = DateTime.UtcNow.AddDays(-4),
                    TripEndDateUtc = DateTime.UtcNow.AddDays(-2),
                    LoadedKm = 720m,
                    EmptyKm = 45m,
                    BaseFreightAmount = 38500.00m,
                    IsB1CrossBorder = false,
                    TrailerPlate = "44-RT-89",
                    ActualFuelLiters = 295m,
                    StandardFuelLiters = 300m
                },
                new CreateSettlementLineItem
                {
                    TripAssignmentOrderId = 10542,
                    TripFolio = "OA-2026-10542",
                    WaybillNumber = "CP-2026-08413",
                    OriginLocation = "Nuevo Laredo Puente III",
                    DestinationLocation = "Laredo Texas Yard (B1)",
                    ClientName = "Texas CrossBorder Logistics",
                    TripStartDateUtc = DateTime.UtcNow.AddDays(-2),
                    TripEndDateUtc = DateTime.UtcNow.AddDays(-1),
                    LoadedKm = 35m,
                    EmptyKm = 10m,
                    BaseFreightAmount = 9800.00m,
                    IsB1CrossBorder = true,
                    TrailerPlate = "USA-TX-9901",
                    ActualFuelLiters = 22m,
                    StandardFuelLiters = 20m
                },
                new CreateSettlementLineItem
                {
                    TripAssignmentOrderId = 10543,
                    TripFolio = "OA-2026-10543",
                    WaybillNumber = "CP-2026-08414",
                    OriginLocation = "Guadalajara Periférico",
                    DestinationLocation = "Manzanillo Puerto",
                    ClientName = "Cervecería Modelo del Bajío",
                    TripStartDateUtc = DateTime.UtcNow.AddDays(-5),
                    TripEndDateUtc = DateTime.UtcNow.AddDays(-3),
                    LoadedKm = 310m,
                    EmptyKm = 20m,
                    BaseFreightAmount = 21000.00m,
                    IsB1CrossBorder = false,
                    TrailerPlate = "55-MN-11",
                    ActualFuelLiters = 135m,
                    StandardFuelLiters = 130m
                }
            };

            return await Task.FromResult(list);
        }

        public async Task<List<OperatorTripSettlementDocumentHoldDto>> GetDocumentHoldsAsync(int companyId, int? settlementId, bool? onlyPending, CancellationToken cancellationToken = default)
        {

            var query = _dbContext.OperatorTripSettlementDocumentHolds
                .AsNoTracking()
                .Where(h => h.CompanyId == companyId && !h.IsDeleted);

            if (settlementId.HasValue && settlementId.Value > 0)
                query = query.Where(h => h.OperatorTripSettlementId == settlementId.Value);

            if (onlyPending.HasValue && onlyPending.Value)
                query = query.Where(h => !h.IsReleased);

            var list = await query
                .OrderByDescending(h => h.CreatedAtUtc)
                .ToListAsync(cancellationToken);

            return list.Select(h => new OperatorTripSettlementDocumentHoldDto
            {
                Id = h.Id,
                OperatorTripSettlementId = h.OperatorTripSettlementId,
                TripAssignmentOrderId = h.TripAssignmentOrderId,
                TripFolio = h.TripFolio,
                DocumentType = h.DocumentType,
                DocumentDescription = h.DocumentDescription,
                IsDelivered = h.IsDelivered,
                DeliveredDateUtc = h.DeliveredDateUtc,
                ReceivedBy = h.ReceivedBy,
                RetentionAmount = h.RetentionAmount,
                IsReleased = h.IsReleased,
                ReleaseDateUtc = h.ReleaseDateUtc,
                ReleasedBy = h.ReleasedBy,
                ReasonOrNotes = h.ReasonOrNotes
            }).ToList();
        }

        public async Task<Result<bool>> ReleaseDocumentHoldAsync(ReleaseDocumentHoldRequest request, CancellationToken cancellationToken = default)
        {
            var hold = await _dbContext.OperatorTripSettlementDocumentHolds
                .FirstOrDefaultAsync(h => h.Id == request.DocumentHoldId && !h.IsDeleted, cancellationToken);

            if (hold == null)
            {
                return Result<bool>.Failure("El registro de retención documental no existe.");
            }

            if (hold.IsReleased)
            {
                return Result<bool>.Failure("La retención ya fue liberada previamente.");
            }

            hold.IsDelivered = true;
            hold.DeliveredDateUtc = DateTime.UtcNow;
            hold.ReceivedBy = request.ReceivedBy ?? request.ReleasedBy;
            hold.IsReleased = true;
            hold.ReleaseDateUtc = DateTime.UtcNow;
            hold.ReleasedBy = request.ReleasedBy;
            hold.ReasonOrNotes = string.IsNullOrWhiteSpace(request.Notes) ? hold.ReasonOrNotes : $"{hold.ReasonOrNotes} | Liberado: {request.Notes}";
            hold.UpdatedAtUtc = DateTime.UtcNow;
            hold.UpdatedBy = request.ReleasedBy;

            var settlement = await _dbContext.OperatorTripSettlements
                .Include(s => s.DocumentHolds)
                .FirstOrDefaultAsync(s => s.Id == hold.OperatorTripSettlementId, cancellationToken);

            if (settlement != null)
            {
                var remaining = settlement.DocumentHolds.Count(h => !h.IsReleased && h.Id != hold.Id);
                settlement.PendingDocumentHoldCount = remaining;
                settlement.HasDocumentHold = remaining > 0;
                settlement.TotalOtherDeductions = settlement.DocumentHolds.Where(h => !h.IsReleased && h.Id != hold.Id).Sum(h => h.RetentionAmount);
                settlement.NetPayableAmount += hold.RetentionAmount;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }

        public async Task<List<OperatorTripSettlementAuditCommentDto>> GetSettlementCommentsAsync(int settlementId, CancellationToken cancellationToken = default)
        {
            var comments = await _dbContext.OperatorTripSettlementAuditComments
                .AsNoTracking()
                .Where(c => c.OperatorTripSettlementId == settlementId && !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAtUtc)
                .ToListAsync(cancellationToken);

            return comments.Select(c => new OperatorTripSettlementAuditCommentDto
            {
                Id = c.Id,
                OperatorTripSettlementId = c.OperatorTripSettlementId,
                CommentType = c.CommentType,
                CommentText = c.CommentText,
                StatusBefore = c.StatusBefore,
                StatusAfter = c.StatusAfter,
                AuthorUserName = c.AuthorUserName,
                AuthorRole = c.AuthorRole,
                CreatedAtUtc = c.CreatedAtUtc
            }).ToList();
        }

        public async Task<Result<OperatorTripSettlementAuditCommentDto>> CreateSettlementCommentAsync(AddSettlementCommentRequest request, CancellationToken cancellationToken = default)
        {
            var settlement = await _dbContext.OperatorTripSettlements
                .FirstOrDefaultAsync(s => s.Id == request.SettlementId && !s.IsDeleted, cancellationToken);

            if (settlement == null)
            {
                return Result<OperatorTripSettlementAuditCommentDto>.Failure("La liquidación solicitada no existe.");
            }

            var comment = new OperatorTripSettlementAuditComment
            {
                CompanyId = settlement.CompanyId,
                OperatorTripSettlementId = settlement.Id,
                CommentType = request.CommentType,
                CommentText = request.CommentText,
                StatusBefore = settlement.Status,
                StatusAfter = settlement.Status,
                AuthorUserName = request.AuthorUserName,
                AuthorRole = request.AuthorRole ?? "Auditor",
                CreatedBy = request.AuthorUserName,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.OperatorTripSettlementAuditComments.Add(comment);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<OperatorTripSettlementAuditCommentDto>.Success(new OperatorTripSettlementAuditCommentDto
            {
                Id = comment.Id,
                OperatorTripSettlementId = comment.OperatorTripSettlementId,
                CommentType = comment.CommentType,
                CommentText = comment.CommentText,
                StatusBefore = comment.StatusBefore,
                StatusAfter = comment.StatusAfter,
                AuthorUserName = comment.AuthorUserName,
                AuthorRole = comment.AuthorRole,
                CreatedAtUtc = comment.CreatedAtUtc
            });
        }
    }
}
