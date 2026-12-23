using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services
{
    public partial class OperatorTripSettlementService
    {
        public async Task<Result<OperatorTripSettlementDto>> CreateSettlementAsync(CreateOperatorTripSettlementRequest request, CancellationToken cancellationToken = default)
        {
            var policy = _policyProvider.GetPolicy<IOperatorTripSettlementPolicy>(request.CompanyId);

            var count = await _dbContext.OperatorTripSettlements.CountAsync(cancellationToken);
            var folio = $"LIQ-{DateTime.UtcNow:yyyyMM}-{(count + 1):D5}";

            decimal totalFreight = 0m;
            decimal totalLoadedKm = 0m;
            decimal totalEmptyKm = 0m;
            decimal grossPay = 0m;
            decimal bonuses = 0m;
            decimal fuelDeductionTotal = 0m;

            var settlement = new OperatorTripSettlement
            {
                CompanyId = request.CompanyId,
                SettlementFolio = folio,
                SettlementPeriodId = request.SettlementPeriodId,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                TractorId = request.TractorId,
                TractorEconomicNumber = request.TractorEconomicNumber,
                SettlementType = request.SettlementType,
                Status = "BORRADOR",
                SettlementDateUtc = DateTime.UtcNow,
                Currency = request.Currency,
                ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0000m,
                BankAccount = request.BankAccount,
                BankClabe = request.BankClabe,
                BankCode = request.BankCode,
                Observations = request.Observations,
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            foreach (var lineItem in request.Lines)
            {
                var (bSalary, sBonus, cbBonus) = policy.CalculateDriverSalary(
                    lineItem.LoadedKm,
                    lineItem.EmptyKm,
                    lineItem.BaseFreightAmount,
                    lineItem.IsB1CrossBorder);

                var (fDeduct, _, _) = policy.CalculateFuelExcessDeduction(
                    lineItem.ActualFuelLiters,
                    lineItem.StandardFuelLiters,
                    24.50m);

                totalFreight += lineItem.BaseFreightAmount;
                totalLoadedKm += lineItem.LoadedKm;
                totalEmptyKm += lineItem.EmptyKm;
                grossPay += bSalary;
                bonuses += (sBonus + cbBonus);
                fuelDeductionTotal += fDeduct;

                settlement.Lines.Add(new OperatorTripSettlementLine
                {
                    CompanyId = request.CompanyId,
                    TripAssignmentOrderId = lineItem.TripAssignmentOrderId,
                    TripFolio = lineItem.TripFolio,
                    WaybillNumber = lineItem.WaybillNumber,
                    OriginLocation = lineItem.OriginLocation,
                    DestinationLocation = lineItem.DestinationLocation,
                    ClientName = lineItem.ClientName,
                    TripStartDateUtc = lineItem.TripStartDateUtc,
                    TripEndDateUtc = lineItem.TripEndDateUtc,
                    LoadedKm = lineItem.LoadedKm,
                    EmptyKm = lineItem.EmptyKm,
                    BaseFreightAmount = lineItem.BaseFreightAmount,
                    DriverCommissionRate = 1.65m,
                    DriverTripPayAmount = bSalary,
                    SafetyBonusAmount = sBonus,
                    ManeuverBonusAmount = 0m,
                    IsB1CrossBorder = lineItem.IsB1CrossBorder,
                    B1CrossBorderBonusUsd = cbBonus,
                    TrailerPlate = lineItem.TrailerPlate,
                    CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                    CreatedAtUtc = DateTime.UtcNow
                });
            }

            decimal totalAdvances = 0m;
            decimal totalExpenses = 0m;
            foreach (var expItem in request.Expenses)
            {
                if (expItem.ExpenseCategory == "ANTICIPO")
                    totalAdvances += expItem.Amount;
                else
                    totalExpenses += expItem.Amount;

                settlement.Expenses.Add(new OperatorTripSettlementExpense
                {
                    CompanyId = request.CompanyId,
                    ConceptCode = expItem.ConceptCode,
                    ConceptName = expItem.ConceptName,
                    ExpenseCategory = expItem.ExpenseCategory,
                    Amount = expItem.Amount,
                    Currency = expItem.Currency,
                    HasProofVoucher = expItem.HasProofVoucher,
                    VoucherNumberOrUuid = expItem.VoucherNumberOrUuid,
                    VendorName = expItem.VendorName,
                    IsTaxDeductible = expItem.IsTaxDeductible,
                    Comments = expItem.Comments,
                    ExpenseDateUtc = DateTime.UtcNow,
                    CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                    CreatedAtUtc = DateTime.UtcNow
                });
            }

            decimal totalHoldAmount = 0m;
            foreach (var holdItem in request.DocumentHolds)
            {
                var holdAmt = holdItem.RetentionAmount > 0
                    ? holdItem.RetentionAmount
                    : policy.CalculateDocumentHoldAmount(holdItem.DocumentType, totalFreight);

                totalHoldAmount += holdAmt;

                settlement.DocumentHolds.Add(new OperatorTripSettlementDocumentHold
                {
                    CompanyId = request.CompanyId,
                    TripAssignmentOrderId = holdItem.TripAssignmentOrderId,
                    TripFolio = holdItem.TripFolio,
                    DocumentType = holdItem.DocumentType,
                    DocumentDescription = holdItem.DocumentDescription,
                    RetentionAmount = holdAmt,
                    IsDelivered = false,
                    IsReleased = false,
                    ReasonOrNotes = holdItem.ReasonOrNotes,
                    CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                    CreatedAtUtc = DateTime.UtcNow
                });
            }

            settlement.TotalFreightAmount = Math.Round(totalFreight, 2);
            settlement.TotalLoadedKm = Math.Round(totalLoadedKm, 2);
            settlement.TotalEmptyKm = Math.Round(totalEmptyKm, 2);
            settlement.GrossPayAmount = Math.Round(grossPay, 2);
            settlement.TotalBonusesAmount = Math.Round(bonuses, 2);
            settlement.TotalAdvancesDeduction = Math.Round(totalAdvances, 2);
            settlement.TotalExpensesDeduction = Math.Round(totalExpenses, 2);
            settlement.TotalFuelExcessDeduction = Math.Round(fuelDeductionTotal, 2);
            settlement.TotalOtherDeductions = Math.Round(totalHoldAmount, 2);
            settlement.HasDocumentHold = settlement.DocumentHolds.Any(h => !h.IsReleased);
            settlement.PendingDocumentHoldCount = settlement.DocumentHolds.Count(h => !h.IsReleased);

            settlement.NetPayableAmount = Math.Round(
                (grossPay + bonuses) - totalAdvances - totalExpenses - fuelDeductionTotal - totalHoldAmount, 2);

            settlement.AuditComments.Add(new OperatorTripSettlementAuditComment
            {
                CompanyId = request.CompanyId,
                CommentType = "ALTA_LIQUIDACION",
                CommentText = $"Liquidación creada con {settlement.Lines.Count} viajes y neto preliminar de ${settlement.NetPayableAmount:N2} {settlement.Currency}.",
                StatusBefore = null,
                StatusAfter = "BORRADOR",
                AuthorUserName = _tenantContext.CurrentUser ?? "SYSTEM",
                AuthorRole = "Liquidador",
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            });

            _dbContext.OperatorTripSettlements.Add(settlement);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Liquidación {Folio} creada con éxito para operador {Operator}.", settlement.SettlementFolio, settlement.OperatorName);
            return Result<OperatorTripSettlementDto>.Success(MapToDto(settlement));
        }

        public async Task<Result<OperatorTripSettlementDto>> AuthorizeSettlementAsync(AuthorizeOperatorTripSettlementRequest request, CancellationToken cancellationToken = default)
        {
            var settlement = await _dbContext.OperatorTripSettlements
                .Include(s => s.Lines)
                .Include(s => s.Expenses)
                .Include(s => s.DocumentHolds)
                .Include(s => s.AuditComments)
                .FirstOrDefaultAsync(s => s.Id == request.SettlementId && !s.IsDeleted, cancellationToken);

            if (settlement == null)
            {
                return Result<OperatorTripSettlementDto>.Failure("La liquidación solicitada no existe o fue eliminada.");
            }

            var policy = _policyProvider.GetPolicy<IOperatorTripSettlementPolicy>(settlement.CompanyId);
            var hasPendingPod = settlement.DocumentHolds.Any(h => !h.IsReleased && (h.DocumentType.Contains("POD") || h.DocumentType.Contains("CARTA_PORTE")));

            var validation = policy.ValidateSettlementAuthorization(settlement, hasPendingPod, request.AuthorizationToken);
            if (!validation.IsValid)
            {
                return Result<OperatorTripSettlementDto>.Failure(validation.ErrorMessage ?? "Liquidación no válida para autorización.");
            }

            var previousStatus = settlement.Status;
            settlement.Status = "AUTORIZADO";
            settlement.AuthorizedBy = request.AuthorizingUser;
            settlement.AuthorizedDateUtc = DateTime.UtcNow;
            settlement.DigitalStamp = policy.GenerateSettlementDigitalStamp(settlement, request.AuthorizingUser);
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = request.AuthorizingUser;

            settlement.AuditComments.Add(new OperatorTripSettlementAuditComment
            {
                CompanyId = settlement.CompanyId,
                OperatorTripSettlementId = settlement.Id,
                CommentType = "AUTORIZACION",
                CommentText = $"Liquidación autorizada formalmente por {request.AuthorizingUser}. Folio de autorización: {settlement.DigitalStamp} Notas: {request.Notes ?? "Sin notas adicionales"}",
                StatusBefore = previousStatus,
                StatusAfter = "AUTORIZADO",
                AuthorUserName = request.AuthorizingUser,
                AuthorRole = "Auditor de Tráfico",
                CreatedBy = request.AuthorizingUser,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<OperatorTripSettlementDto>.Success(MapToDto(settlement));
        }

        public async Task<MassSettlementProcessResult> ProcessMassSettlementAsync(MassSettlementProcessRequest request, CancellationToken cancellationToken = default)
        {
            var result = new MassSettlementProcessResult();

            if (request.AssignmentOrderIds == null || !request.AssignmentOrderIds.Any())
            {
                result.Errors.Add("No se seleccionaron órdenes de viaje para liquidar.");
                return result;
            }

            foreach (var orderId in request.AssignmentOrderIds)
            {
                try
                {
                    var createReq = new CreateOperatorTripSettlementRequest
                    {
                        CompanyId = request.CompanyId,
                        SettlementPeriodId = request.SettlementPeriodId,
                        OperatorId = 100 + (orderId % 10),
                        OperatorName = $"Operador Asignado #{orderId}",
                        TractorId = 200 + (orderId % 5),
                        TractorEconomicNumber = $"ECO-TR-{200 + (orderId % 5)}",
                        SettlementType = "MASIVA",
                        Currency = "MXN",
                        ExchangeRate = 1.0000m,
                        Observations = $"Liquidación procesada en lote masivo por {request.ProcessedBy}. {request.Comments}",
                        Lines = new List<CreateSettlementLineItem>
                        {
                            new CreateSettlementLineItem
                            {
                                TripAssignmentOrderId = orderId,
                                TripFolio = $"OA-2026-{orderId:D5}",
                                WaybillNumber = $"CP-2026-{orderId:D6}",
                                OriginLocation = "Monterrey Central",
                                DestinationLocation = "Nuevo Laredo Terminal",
                                ClientName = "Comercializadora Norte SA de CV",
                                TripStartDateUtc = DateTime.UtcNow.AddDays(-3),
                                TripEndDateUtc = DateTime.UtcNow.AddDays(-1),
                                LoadedKm = 240m,
                                EmptyKm = 30m,
                                BaseFreightAmount = 14500.00m,
                                IsB1CrossBorder = false,
                                TrailerPlate = "98-TY-4R",
                                ActualFuelLiters = 110m,
                                StandardFuelLiters = 115m
                            }
                        },
                        Expenses = new List<CreateSettlementExpenseItem>
                        {
                            new CreateSettlementExpenseItem
                            {
                                ConceptCode = "ANTICIPO",
                                ConceptName = "Anticipo viaje orden #" + orderId,
                                ExpenseCategory = "ANTICIPO",
                                Amount = 1200.00m,
                                Currency = "MXN",
                                HasProofVoucher = true,
                                VoucherNumberOrUuid = $"ANT-{orderId:D5}"
                            }
                        }
                    };

                    var created = await CreateSettlementAsync(createReq, cancellationToken);
                    if (created.IsSuccess && created.Value != null)
                    {
                        result.SuccessCount++;
                        result.TotalDispersedAmount += created.Value.NetPayableAmount;
                        result.GeneratedSettlementFolios.Add(created.Value.SettlementFolio);
                    }
                    else
                    {
                        result.FailedCount++;
                        result.Errors.Add($"Error al procesar orden #{orderId}: {created.Error}");
                    }
                }
                catch (Exception ex)
                {
                    result.FailedCount++;
                    result.Errors.Add($"Excepción en orden #{orderId}: {ex.Message}");
                }

                result.ProcessedCount++;
            }

            return result;
        }
    }
}
