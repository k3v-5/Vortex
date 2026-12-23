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
        public async Task<List<OperatorTripSettlementNonFiscalLayoutDto>> GetNonFiscalLayoutsAsync(int companyId, int? periodId, CancellationToken cancellationToken = default)
        {

            var query = _dbContext.OperatorTripSettlementNonFiscalLayouts
                .AsNoTracking()
                .Where(l => l.CompanyId == companyId && !l.IsDeleted);

            if (periodId.HasValue && periodId.Value > 0)
                query = query.Where(l => l.SettlementPeriodId == periodId.Value);

            var list = await query
                .OrderByDescending(l => l.GeneratedDateUtc)
                .ToListAsync(cancellationToken);

            return list.Select(l => new OperatorTripSettlementNonFiscalLayoutDto
            {
                Id = l.Id,
                CompanyId = l.CompanyId,
                BatchFolio = l.BatchFolio,
                SettlementPeriodId = l.SettlementPeriodId,
                BankName = l.BankName,
                LayoutFormat = l.LayoutFormat,
                TotalRecords = l.TotalRecords,
                TotalDispersedAmount = l.TotalDispersedAmount,
                Status = l.Status,
                GeneratedBy = l.GeneratedBy,
                GeneratedDateUtc = l.GeneratedDateUtc,
                FileChecksumSha256 = l.FileChecksumSha256,
                BankAckReference = l.BankAckReference
            }).ToList();
        }

        public async Task<Result<OperatorTripSettlementNonFiscalLayoutDto>> GenerateNonFiscalLayoutAsync(GenerateNonFiscalLayoutRequest request, CancellationToken cancellationToken = default)
        {
            var authorizedSettlements = await _dbContext.OperatorTripSettlements
                .Where(s => s.CompanyId == request.CompanyId &&
                            s.SettlementPeriodId == request.SettlementPeriodId &&
                            s.Status == "AUTORIZADO" &&
                            !s.IsDeleted)
                .ToListAsync(cancellationToken);

            if (!authorizedSettlements.Any())
            {
                return Result<OperatorTripSettlementNonFiscalLayoutDto>.Failure("No existen liquidaciones autorizadas pendientes de dispersión para este periodo.");
            }

            var count = await _dbContext.OperatorTripSettlementNonFiscalLayouts.CountAsync(cancellationToken);
            var batchFolio = $"LAY-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

            var totalAmount = authorizedSettlements.Sum(s => s.NetPayableAmount);

            var rawCheck = $"{request.CompanyId}|{batchFolio}|{request.BankName}|{authorizedSettlements.Count}|{totalAmount:F2}";
                        var checksum = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawCheck);

            var layout = new OperatorTripSettlementNonFiscalLayout
            {
                CompanyId = request.CompanyId,
                BatchFolio = batchFolio,
                SettlementPeriodId = request.SettlementPeriodId,
                BankName = request.BankName,
                LayoutFormat = request.LayoutFormat,
                TotalRecords = authorizedSettlements.Count,
                TotalDispersedAmount = Math.Round(totalAmount, 2),
                Status = "GENERADO",
                GeneratedBy = request.GeneratedBy,
                GeneratedDateUtc = DateTime.UtcNow,
                FileChecksumSha256 = checksum,
                BankAckReference = $"ACK-BANCO-{DateTime.UtcNow:yyyyMMddHHmmss}",
                CreatedBy = request.GeneratedBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            foreach (var s in authorizedSettlements)
            {
                s.Status = "PAGADO";
                s.UpdatedAtUtc = DateTime.UtcNow;
                s.UpdatedBy = request.GeneratedBy;
            }

            _dbContext.OperatorTripSettlementNonFiscalLayouts.Add(layout);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<OperatorTripSettlementNonFiscalLayoutDto>.Success(new OperatorTripSettlementNonFiscalLayoutDto
            {
                Id = layout.Id,
                CompanyId = layout.CompanyId,
                BatchFolio = layout.BatchFolio,
                SettlementPeriodId = layout.SettlementPeriodId,
                BankName = layout.BankName,
                LayoutFormat = layout.LayoutFormat,
                TotalRecords = layout.TotalRecords,
                TotalDispersedAmount = layout.TotalDispersedAmount,
                Status = layout.Status,
                GeneratedBy = layout.GeneratedBy,
                GeneratedDateUtc = layout.GeneratedDateUtc,
                FileChecksumSha256 = layout.FileChecksumSha256,
                BankAckReference = layout.BankAckReference
            });
        }

        private static OperatorTripSettlementDto MapToDto(OperatorTripSettlement s)
        {
            return new OperatorTripSettlementDto
            {
                Id = s.Id,
                CompanyId = s.CompanyId,
                SettlementFolio = s.SettlementFolio,
                SettlementPeriodId = s.SettlementPeriodId,
                PeriodName = $"Periodo #{s.SettlementPeriodId}",
                OperatorId = s.OperatorId,
                OperatorName = s.OperatorName,
                TractorId = s.TractorId,
                TractorEconomicNumber = s.TractorEconomicNumber,
                SettlementType = s.SettlementType,
                Status = s.Status,
                SettlementDateUtc = s.SettlementDateUtc,
                TotalFreightAmount = s.TotalFreightAmount,
                TotalLoadedKm = s.TotalLoadedKm,
                TotalEmptyKm = s.TotalEmptyKm,
                GrossPayAmount = s.GrossPayAmount,
                TotalBonusesAmount = s.TotalBonusesAmount,
                TotalAdvancesDeduction = s.TotalAdvancesDeduction,
                TotalExpensesDeduction = s.TotalExpensesDeduction,
                TotalFuelExcessDeduction = s.TotalFuelExcessDeduction,
                TotalOtherDeductions = s.TotalOtherDeductions,
                NetPayableAmount = s.NetPayableAmount,
                Currency = s.Currency,
                ExchangeRate = s.ExchangeRate,
                BankAccount = s.BankAccount,
                BankClabe = s.BankClabe,
                BankCode = s.BankCode,
                HasDocumentHold = s.HasDocumentHold,
                PendingDocumentHoldCount = s.PendingDocumentHoldCount,
                AuthorizedBy = s.AuthorizedBy,
                AuthorizedDateUtc = s.AuthorizedDateUtc,
                DigitalStamp = s.DigitalStamp,
                Observations = s.Observations,
                Lines = s.Lines?.Select(l => new OperatorTripSettlementLineDto
                {
                    Id = l.Id,
                    OperatorTripSettlementId = l.OperatorTripSettlementId,
                    TripAssignmentOrderId = l.TripAssignmentOrderId,
                    TripFolio = l.TripFolio,
                    WaybillNumber = l.WaybillNumber,
                    OriginLocation = l.OriginLocation,
                    DestinationLocation = l.DestinationLocation,
                    ClientName = l.ClientName,
                    TripStartDateUtc = l.TripStartDateUtc,
                    TripEndDateUtc = l.TripEndDateUtc,
                    LoadedKm = l.LoadedKm,
                    EmptyKm = l.EmptyKm,
                    BaseFreightAmount = l.BaseFreightAmount,
                    DriverCommissionRate = l.DriverCommissionRate,
                    DriverTripPayAmount = l.DriverTripPayAmount,
                    SafetyBonusAmount = l.SafetyBonusAmount,
                    ManeuverBonusAmount = l.ManeuverBonusAmount,
                    IsB1CrossBorder = l.IsB1CrossBorder,
                    B1CrossBorderBonusUsd = l.B1CrossBorderBonusUsd,
                    TrailerPlate = l.TrailerPlate
                }).ToList() ?? new List<OperatorTripSettlementLineDto>(),
                Expenses = s.Expenses?.Select(e => new OperatorTripSettlementExpenseDto
                {
                    Id = e.Id,
                    OperatorTripSettlementId = e.OperatorTripSettlementId,
                    ConceptCode = e.ConceptCode,
                    ConceptName = e.ConceptName,
                    ExpenseCategory = e.ExpenseCategory,
                    Amount = e.Amount,
                    Currency = e.Currency,
                    HasProofVoucher = e.HasProofVoucher,
                    VoucherNumberOrUuid = e.VoucherNumberOrUuid,
                    VendorName = e.VendorName,
                    IsTaxDeductible = e.IsTaxDeductible,
                    ExpenseDateUtc = e.ExpenseDateUtc,
                    Comments = e.Comments
                }).ToList() ?? new List<OperatorTripSettlementExpenseDto>(),
                DocumentHolds = s.DocumentHolds?.Select(h => new OperatorTripSettlementDocumentHoldDto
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
                }).ToList() ?? new List<OperatorTripSettlementDocumentHoldDto>(),
                Comments = s.AuditComments?.Select(c => new OperatorTripSettlementAuditCommentDto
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
                }).ToList() ?? new List<OperatorTripSettlementAuditCommentDto>()
            };
        }
    }
}
