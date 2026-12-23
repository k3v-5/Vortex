using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PartnerSettlementService : IPartnerSettlementService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public PartnerSettlementService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<PartnerSettlementSummaryKpisDto>> GetSummaryKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var settlements = await _dbContext.SpecializedPartnerSettlements
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .ToListAsync(cancellationToken);

            var allySettlements = await _dbContext.AllyCarrierSettlements
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .ToListAsync(cancellationToken);

            var yardSettlements = await _dbContext.YardMovementSettlements
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .ToListAsync(cancellationToken);

            var tieDownSettlements = await _dbContext.TieDownCrewSettlements
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .ToListAsync(cancellationToken);

            var totalFreight = settlements.Sum(s => s.TotalFreightRevenue);
            var totalDeductions = settlements.Sum(s => s.FuelDeductionsAmount + s.TollDeductionsAmount + s.MaintenanceDeductionsAmount + s.OtherExpensesAmount + s.ManagementFeeAmount);
            var totalNet = settlements.Sum(s => s.NetPayableAmount);

            var kpis = new PartnerSettlementSummaryKpisDto(
                TotalSettlementsCount: settlements.Count,
                PendingApprovalCount: settlements.Count(s => !s.IsAuthorized && s.SettlementStatus != "CANCELADA"),
                AuthorizedCount: settlements.Count(s => s.IsAuthorized),
                TotalFreightRevenueMxn: totalFreight,
                TotalDeductionsMxn: totalDeductions,
                TotalNetDisbursedMxn: totalNet,
                AllySettlementsCount: allySettlements.Count,
                TotalAllyDisbursementMxn: allySettlements.Sum(a => a.NetDisbursementAmount),
                YardMovementsCount: yardSettlements.Count,
                TotalYardMovementsAmountMxn: yardSettlements.Sum(y => y.TotalAmountPayable),
                TieDownServicesCount: tieDownSettlements.Count,
                TotalTieDownAmountMxn: tieDownSettlements.Sum(t => t.RateAmount)
            );

            return Result<PartnerSettlementSummaryKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            return Result<PartnerSettlementSummaryKpisDto>.Failure($"Error al obtener KPIs de liquidación de socios: {ex.Message}");
        }
    }

    public async Task<Result<List<SpecializedPartnerSettlementDto>>> GetPartnerSettlementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.SpecializedPartnerSettlements
                .AsNoTracking()
                .Include(s => s.TripDetails.Where(t => !t.IsDeleted))
                .Include(s => s.DeductibleExpenses.Where(d => !d.IsDeleted))
                .Where(s => s.CompanyId == companyId && !s.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(s => s.SettlementStatus == status.ToUpperInvariant());
            }

            var entities = await query.OrderByDescending(s => s.Id).ToListAsync(cancellationToken);
            var dtos = entities.Select(MapToSettlementDto).ToList();

            return Result<List<SpecializedPartnerSettlementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<SpecializedPartnerSettlementDto>>.Failure($"Error al listar liquidaciones de socios: {ex.Message}");
        }
    }

    public async Task<Result<SpecializedPartnerSettlementDto>> GetPartnerSettlementByIdAsync(int settlementId, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.SpecializedPartnerSettlements
                .AsNoTracking()
                .Include(s => s.TripDetails.Where(t => !t.IsDeleted))
                .Include(s => s.DeductibleExpenses.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == settlementId && !s.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<SpecializedPartnerSettlementDto>.Failure($"Liquidación con ID #{settlementId} no encontrada.");

            return Result<SpecializedPartnerSettlementDto>.Success(MapToSettlementDto(entity));
        }
        catch (Exception ex)
        {
            return Result<SpecializedPartnerSettlementDto>.Failure($"Error al buscar liquidación: {ex.Message}");
        }
    }

    public async Task<Result<SpecializedPartnerSettlementDto>> CreatePartnerSettlementAsync(CreateSpecializedPartnerSettlementRequest request, string createdBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IPartnerSettlementPolicy>(request.CompanyId);
            var count = await _dbContext.SpecializedPartnerSettlements.CountAsync(s => s.CompanyId == request.CompanyId, cancellationToken);
            var folio = $"LIQ-SOC-{request.CompanyId:D2}-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

            var feePct = policy.DefaultManagementFeePercentage;
            var feeAmt = policy.CalculateManagementFee(request.TotalFreightRevenue);

            var totalDeductions = request.FuelDeductionsAmount +
                                  request.TollDeductionsAmount +
                                  request.MaintenanceDeductionsAmount +
                                  request.OtherExpensesAmount +
                                  feeAmt;

            var netPayable = request.TotalFreightRevenue - totalDeductions;

            if (netPayable < 0 && !policy.AllowNegativeSettlementBalance)
            {
                return Result<SpecializedPartnerSettlementDto>.Failure($"Rechazado: La política {policy.PolicyCode} prohíbe liquidaciones con saldo neto negativo (Déficit: ${Math.Abs(netPayable):N2} MXN).");
            }

            var voucherToken = Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();

            var entity = new SpecializedPartnerSettlement
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                PartnerId = request.PartnerId,
                PartnerName = request.PartnerName,
                PartnerRfc = request.PartnerRfc,
                TractorId = request.TractorId,
                TractorEconomicNumber = request.TractorEconomicNumber,
                PeriodStartUtc = request.PeriodStartUtc,
                PeriodEndUtc = request.PeriodEndUtc,
                TotalFreightRevenue = request.TotalFreightRevenue,
                FuelDeductionsAmount = request.FuelDeductionsAmount,
                TollDeductionsAmount = request.TollDeductionsAmount,
                MaintenanceDeductionsAmount = request.MaintenanceDeductionsAmount,
                OtherExpensesAmount = request.OtherExpensesAmount,
                ManagementFeePercentage = feePct,
                ManagementFeeAmount = feeAmt,
                NetPayableAmount = netPayable,
                SettlementStatus = "PENDIENTE_AUTORIZAR",
                IsAuthorized = false,
                AuditDigestSha256 = ComputeAuditDigest(folio, request.PartnerName, netPayable),
                VoucherToken = voucherToken,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (request.Trips != null && request.Trips.Count > 0)
            {
                foreach (var trip in request.Trips)
                {
                    entity.TripDetails.Add(new SpecializedPartnerTripItem
                    {
                        CompanyId = request.CompanyId,
                        TripAssignmentId = trip.TripAssignmentId,
                        WaybillNumber = trip.WaybillNumber,
                        RouteName = trip.RouteName,
                        TripCompletedDateUtc = trip.TripCompletedDateUtc,
                        TotalDistanceKm = trip.TotalDistanceKm,
                        FreightAmount = trip.FreightAmount,
                        FuelExpenseAmount = trip.FuelExpenseAmount,
                        TollExpenseAmount = trip.TollExpenseAmount,
                        OperatorWageAmount = trip.OperatorWageAmount,
                        NetContributionAmount = trip.FreightAmount - (trip.FuelExpenseAmount + trip.TollExpenseAmount + trip.OperatorWageAmount),
                        IsExcludedFromSettlement = false,
                        CreatedBy = createdBy,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            if (request.Expenses != null && request.Expenses.Count > 0)
            {
                foreach (var exp in request.Expenses)
                {
                    entity.DeductibleExpenses.Add(new SpecializedPartnerExpenseItem
                    {
                        CompanyId = request.CompanyId,
                        ExpenseConceptCode = exp.ExpenseConceptCode,
                        ConceptDescription = exp.ConceptDescription,
                        ExpenseAmount = exp.ExpenseAmount,
                        DeductionType = exp.DeductionType,
                        ReceiptFolio = exp.ReceiptFolio,
                        InvoiceUuid = exp.InvoiceUuid,
                        IsAuthorized = true,
                        Notes = exp.Notes,
                        CreatedBy = createdBy,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            _dbContext.SpecializedPartnerSettlements.Add(entity);

            _dbContext.PartnerSettlementAuditLogs.Add(new PartnerSettlementAuditLog
            {
                CompanyId = request.CompanyId,
                SpecializedPartnerSettlementId = 0,
                Folio = folio,
                ActionType = "GENERADA",
                PerformedBy = createdBy,
                Comments = $"Liquidación generada para socio {request.PartnerName} con {request.Trips?.Count ?? 0} viajes y neto ${netPayable:N2} MXN.",
                IntegrityHash = entity.AuditDigestSha256,
                DigitalSeal = policy.GenerateSettlementDigitalSeal(entity),
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<SpecializedPartnerSettlementDto>.Success(MapToSettlementDto(entity));
        }
        catch (Exception ex)
        {
            return Result<SpecializedPartnerSettlementDto>.Failure($"Error al crear liquidación de socio: {ex.Message}");
        }
    }

    public async Task<Result<SpecializedPartnerSettlementDto>> AuthorizePartnerSettlementAsync(AuthorizeSpecializedPartnerSettlementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.SpecializedPartnerSettlements
                .Include(s => s.TripDetails.Where(t => !t.IsDeleted))
                .Include(s => s.DeductibleExpenses.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == request.SettlementId && !s.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<SpecializedPartnerSettlementDto>.Failure($"Liquidación #{request.SettlementId} no encontrada.");

            var policy = _policyProvider.GetPolicy<IPartnerSettlementPolicy>(entity.CompanyId);

            if (request.Approve)
            {
                var policyResult = policy.ValidateSettlementAuthorization(entity);
                if (!policyResult.IsAllowed)
                {
                    return Result<SpecializedPartnerSettlementDto>.Failure(policyResult.Message);
                }

                entity.IsAuthorized = true;
                entity.SettlementStatus = "AUTORIZADA";
                entity.AuthorizedBy = request.PerformedBy;
                entity.AuthorizedAtUtc = DateTime.UtcNow;
                entity.RejectionReason = null;
                entity.AuditDigestSha256 = policyResult.DigitalSealSha256;
            }
            else
            {
                entity.IsAuthorized = false;
                entity.SettlementStatus = "RECHAZADA";
                entity.RejectionReason = request.RejectionReason ?? "Rechazada por mesa de control de liquidaciones.";
            }

            entity.UpdatedBy = request.PerformedBy;
            entity.UpdatedAtUtc = DateTime.UtcNow;

            _dbContext.PartnerSettlementAuditLogs.Add(new PartnerSettlementAuditLog
            {
                CompanyId = entity.CompanyId,
                SpecializedPartnerSettlementId = entity.Id,
                Folio = entity.Folio,
                ActionType = request.Approve ? "AUTORIZADA" : "RECHAZADA",
                PerformedBy = request.PerformedBy,
                Comments = request.Approve
                    ? $"Liquidación autorizada formalmente por {request.PerformedBy}."
                    : $"Liquidación rechazada: {entity.RejectionReason}",
                IntegrityHash = entity.AuditDigestSha256,
                DigitalSeal = policy.GenerateSettlementDigitalSeal(entity),
                CreatedBy = request.PerformedBy,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<SpecializedPartnerSettlementDto>.Success(MapToSettlementDto(entity));
        }
        catch (Exception ex)
        {
            return Result<SpecializedPartnerSettlementDto>.Failure($"Error al autorizar liquidación: {ex.Message}");
        }
    }

    public async Task<Result<SpecializedPartnerSettlementDto>> DeauthorizePartnerSettlementAsync(DeauthorizePartnerSettlementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.SpecializedPartnerSettlements
                .Include(s => s.TripDetails.Where(t => !t.IsDeleted))
                .Include(s => s.DeductibleExpenses.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == request.SettlementId && !s.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<SpecializedPartnerSettlementDto>.Failure($"Liquidación #{request.SettlementId} no encontrada.");

            if (entity.SettlementStatus == "DISPERSADA")
                return Result<SpecializedPartnerSettlementDto>.Failure("No se puede desautorizar una liquidación que ya ha sido dispersada en lote bancario.");

            entity.IsAuthorized = false;
            entity.SettlementStatus = "PENDIENTE_AUTORIZAR";
            entity.DeauthorizedBy = request.PerformedBy;
            entity.DeauthorizedAtUtc = DateTime.UtcNow;
            entity.DeauthorizationReason = request.DeauthorizationReason;
            entity.UpdatedBy = request.PerformedBy;
            entity.UpdatedAtUtc = DateTime.UtcNow;

            var policy = _policyProvider.GetPolicy<IPartnerSettlementPolicy>(entity.CompanyId);

            _dbContext.PartnerSettlementAuditLogs.Add(new PartnerSettlementAuditLog
            {
                CompanyId = entity.CompanyId,
                SpecializedPartnerSettlementId = entity.Id,
                Folio = entity.Folio,
                ActionType = "DESAUTORIZADA",
                PerformedBy = request.PerformedBy,
                Comments = $"Desautorización de liquidación: {request.DeauthorizationReason}",
                IntegrityHash = entity.AuditDigestSha256,
                DigitalSeal = policy.GenerateSettlementDigitalSeal(entity),
                CreatedBy = request.PerformedBy,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<SpecializedPartnerSettlementDto>.Success(MapToSettlementDto(entity));
        }
        catch (Exception ex)
        {
            return Result<SpecializedPartnerSettlementDto>.Failure($"Error al desautorizar liquidación: {ex.Message}");
        }
    }
}
