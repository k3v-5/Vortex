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

public partial class PartnerSettlementService
{
    public async Task<Result<List<AllyCarrierSettlementDto>>> GetAllyCarrierSettlementsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var list = await _dbContext.AllyCarrierSettlements
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted)
                .OrderByDescending(a => a.Id)
                .ToListAsync(cancellationToken);

            var dtos = list.Select(a => new AllyCarrierSettlementDto(
                a.Id,
                a.CompanyId,
                a.Folio,
                a.AllyCarrierId,
                a.CarrierName,
                a.CarrierRfc,
                a.PeriodStartUtc,
                a.PeriodEndUtc,
                a.TotalTripsCompleted,
                a.TotalAgreedFreight,
                a.RetentionTaxPercentage,
                a.RetentionTaxAmount,
                a.AdvanceDeductionsAmount,
                a.ManeuverExpensesAmount,
                a.NetDisbursementAmount,
                a.SettlementStatus,
                a.IsAuthorized,
                a.AuthorizedBy,
                a.AuthorizedAtUtc,
                a.ApprovalToken,
                a.BankBatchDispersed
            )).ToList();

            return Result<List<AllyCarrierSettlementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<AllyCarrierSettlementDto>>.Failure($"Error al listar liquidaciones de aliados: {ex.Message}");
        }
    }

    public async Task<Result<AllyCarrierSettlementDto>> CreateAllyCarrierSettlementAsync(CreateAllyCarrierSettlementRequest request, string createdBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var count = await _dbContext.AllyCarrierSettlements.CountAsync(a => a.CompanyId == request.CompanyId, cancellationToken);
            var folio = $"LIQ-ALI-{request.CompanyId:D2}-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

            var retentionPct = 4.0m;
            var retentionTax = Math.Round(request.TotalAgreedFreight * (retentionPct / 100m), 2);
            var netDisbursement = request.TotalAgreedFreight - (retentionTax + request.AdvanceDeductionsAmount + request.ManeuverExpensesAmount);

            var entity = new AllyCarrierSettlement
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                AllyCarrierId = request.AllyCarrierId,
                CarrierName = request.CarrierName,
                CarrierRfc = request.CarrierRfc,
                PeriodStartUtc = request.PeriodStartUtc,
                PeriodEndUtc = request.PeriodEndUtc,
                TotalTripsCompleted = request.TotalTripsCompleted,
                TotalAgreedFreight = request.TotalAgreedFreight,
                RetentionTaxPercentage = retentionPct,
                RetentionTaxAmount = retentionTax,
                AdvanceDeductionsAmount = request.AdvanceDeductionsAmount,
                ManeuverExpensesAmount = request.ManeuverExpensesAmount,
                NetDisbursementAmount = netDisbursement,
                SettlementStatus = "AUTORIZADA",
                IsAuthorized = true,
                AuthorizedBy = createdBy,
                AuthorizedAtUtc = DateTime.UtcNow,
                ApprovalToken = Guid.NewGuid().ToString("N")[..16].ToUpperInvariant(),
                BankBatchDispersed = false,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.AllyCarrierSettlements.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new AllyCarrierSettlementDto(
                entity.Id,
                entity.CompanyId,
                entity.Folio,
                entity.AllyCarrierId,
                entity.CarrierName,
                entity.CarrierRfc,
                entity.PeriodStartUtc,
                entity.PeriodEndUtc,
                entity.TotalTripsCompleted,
                entity.TotalAgreedFreight,
                entity.RetentionTaxPercentage,
                entity.RetentionTaxAmount,
                entity.AdvanceDeductionsAmount,
                entity.ManeuverExpensesAmount,
                entity.NetDisbursementAmount,
                entity.SettlementStatus,
                entity.IsAuthorized,
                entity.AuthorizedBy,
                entity.AuthorizedAtUtc,
                entity.ApprovalToken,
                entity.BankBatchDispersed
            );

            return Result<AllyCarrierSettlementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<AllyCarrierSettlementDto>.Failure($"Error al crear liquidación de transportista aliado: {ex.Message}");
        }
    }

    public async Task<Result<List<YardMovementSettlementDto>>> GetYardMovementSettlementsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var list = await _dbContext.YardMovementSettlements
                .AsNoTracking()
                .Where(y => y.CompanyId == companyId && !y.IsDeleted)
                .OrderByDescending(y => y.Id)
                .ToListAsync(cancellationToken);

            var dtos = list.Select(y => new YardMovementSettlementDto(
                y.Id,
                y.CompanyId,
                y.Folio,
                y.YardFacilityId,
                y.YardFacilityName,
                y.MovementDateUtc,
                y.TractorCode,
                y.TrailerCode,
                y.MovementTypeCode,
                y.ShunterOperatorId,
                y.ShunterOperatorName,
                y.RatePerMovement,
                y.MovementsCount,
                y.TotalAmountPayable,
                y.ReceiptNumber,
                y.SettlementStatus
            )).ToList();

            return Result<List<YardMovementSettlementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<YardMovementSettlementDto>>.Failure($"Error al listar liquidaciones de patio: {ex.Message}");
        }
    }

    public async Task<Result<YardMovementSettlementDto>> CreateYardMovementSettlementAsync(CreateYardMovementSettlementRequest request, string createdBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var count = await _dbContext.YardMovementSettlements.CountAsync(y => y.CompanyId == request.CompanyId, cancellationToken);
            var folio = $"MOV-PAT-{request.CompanyId:D2}-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";
            var total = Math.Round(request.RatePerMovement * request.MovementsCount, 2);

            var entity = new YardMovementSettlement
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                YardFacilityId = request.YardFacilityId,
                YardFacilityName = request.YardFacilityName,
                MovementDateUtc = request.MovementDateUtc,
                TractorCode = request.TractorCode,
                TrailerCode = request.TrailerCode,
                MovementTypeCode = request.MovementTypeCode,
                ShunterOperatorId = request.ShunterOperatorId,
                ShunterOperatorName = request.ShunterOperatorName,
                RatePerMovement = request.RatePerMovement,
                MovementsCount = request.MovementsCount,
                TotalAmountPayable = total,
                ReceiptNumber = request.ReceiptNumber,
                SettlementStatus = "PAGADO",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.YardMovementSettlements.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new YardMovementSettlementDto(
                entity.Id,
                entity.CompanyId,
                entity.Folio,
                entity.YardFacilityId,
                entity.YardFacilityName,
                entity.MovementDateUtc,
                entity.TractorCode,
                entity.TrailerCode,
                entity.MovementTypeCode,
                entity.ShunterOperatorId,
                entity.ShunterOperatorName,
                entity.RatePerMovement,
                entity.MovementsCount,
                entity.TotalAmountPayable,
                entity.ReceiptNumber,
                entity.SettlementStatus
            );

            return Result<YardMovementSettlementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<YardMovementSettlementDto>.Failure($"Error al liquidar movimiento de patio: {ex.Message}");
        }
    }

    public async Task<Result<List<TieDownCrewSettlementDto>>> GetTieDownCrewSettlementsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var list = await _dbContext.TieDownCrewSettlements
                .AsNoTracking()
                .Where(t => t.CompanyId == companyId && !t.IsDeleted)
                .OrderByDescending(t => t.Id)
                .ToListAsync(cancellationToken);

            var dtos = list.Select(t => new TieDownCrewSettlementDto(
                t.Id,
                t.CompanyId,
                t.Folio,
                t.CrewLeaderId,
                t.CrewLeaderName,
                t.ServiceDateUtc,
                t.TractorCode,
                t.TrailerCode,
                t.WaybillNumber,
                t.TieDownType,
                t.RateAmount,
                t.ReceiptNumber,
                t.SettlementStatus
            )).ToList();

            return Result<List<TieDownCrewSettlementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<TieDownCrewSettlementDto>>.Failure($"Error al listar liquidaciones de amarradores: {ex.Message}");
        }
    }

    public async Task<Result<TieDownCrewSettlementDto>> CreateTieDownCrewSettlementAsync(CreateTieDownCrewSettlementRequest request, string createdBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var count = await _dbContext.TieDownCrewSettlements.CountAsync(t => t.CompanyId == request.CompanyId, cancellationToken);
            var folio = $"REC-AMARR-{request.CompanyId:D2}-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

            var entity = new TieDownCrewSettlement
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                CrewLeaderId = request.CrewLeaderId,
                CrewLeaderName = request.CrewLeaderName,
                ServiceDateUtc = request.ServiceDateUtc,
                TractorCode = request.TractorCode,
                TrailerCode = request.TrailerCode,
                WaybillNumber = request.WaybillNumber,
                TieDownType = request.TieDownType,
                RateAmount = request.RateAmount,
                ReceiptNumber = request.ReceiptNumber,
                SettlementStatus = "PAGADO",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.TieDownCrewSettlements.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TieDownCrewSettlementDto(
                entity.Id,
                entity.CompanyId,
                entity.Folio,
                entity.CrewLeaderId,
                entity.CrewLeaderName,
                entity.ServiceDateUtc,
                entity.TractorCode,
                entity.TrailerCode,
                entity.WaybillNumber,
                entity.TieDownType,
                entity.RateAmount,
                entity.ReceiptNumber,
                entity.SettlementStatus
            );

            return Result<TieDownCrewSettlementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<TieDownCrewSettlementDto>.Failure($"Error al registrar liquidación de amarrador: {ex.Message}");
        }
    }
}
