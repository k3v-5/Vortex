using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TripCashAdvanceService
{
    public async Task<Result<VendorSubcontractorAdvanceDto>> RequestVendorAdvanceAsync(
        CreateVendorSubcontractorAdvanceRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new CreateVendorSubcontractorAdvanceRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<VendorSubcontractorAdvanceDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var policy = _tenantPolicyProvider.GetPolicy<ITripCashAdvanceDisbursementPolicy>(request.CompanyId);

        var advance = new VendorSubcontractorAdvance
        {
            CompanyId = request.CompanyId,
            AdvanceNumber = $"VADV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            VendorId = request.VendorId,
            VendorBusinessName = request.VendorBusinessName,
            AssignmentOrderId = request.AssignmentOrderId,
            TripFolio = request.TripFolio,
            BankName = request.BankName,
            BankAccountNumber = request.BankAccountNumber,
            Clabe = request.Clabe,
            Amount = request.Amount,
            Currency = request.Currency,
            ExchangeRate = request.ExchangeRate <= 0 ? 1.0m : request.ExchangeRate,
            AuthorizationStatus = "PENDIENTE",
            AuthorizationToken = Guid.NewGuid().ToString("N")[..12].ToUpper(),
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "FLEET_LOGISTICS"
        };

        var policyValidation = policy.ValidateVendorAdvanceRequest(advance);
        if (!policyValidation.IsValid)
        {
            return Result<VendorSubcontractorAdvanceDto>.Failure(policyValidation.ErrorMessage ?? "Anticipo a proveedor rechazado por política.");
        }

        _dbContext.VendorSubcontractorAdvances.Add(advance);

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = request.CompanyId,
            EntityName = nameof(VendorSubcontractorAdvance),
            EntityId = 0,
            Action = "SOLICITUD_ANTICIPO_PROVEEDOR",
            Details = $"Solicitud de anticipo proveedor {advance.AdvanceNumber} por ${advance.Amount:N2} {advance.Currency} para {advance.VendorBusinessName}",
            PerformedBy = advance.CreatedBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<VendorSubcontractorAdvanceDto>.Success(MapVendorAdvanceToDto(advance));
    }

    public async Task<Result<VendorSubcontractorAdvanceDto>> AuthorizeVendorAdvanceAsync(
        AuthorizeVendorAdvanceRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new AuthorizeVendorAdvanceRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<VendorSubcontractorAdvanceDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var advance = await _dbContext.VendorSubcontractorAdvances
            .FirstOrDefaultAsync(x => x.Id == request.AdvanceId, cancellationToken);

        if (advance == null)
            return Result<VendorSubcontractorAdvanceDto>.Failure($"Anticipo de proveedor {request.AdvanceId} no encontrado.");

        if (request.Approve)
        {
            advance.AuthorizationStatus = "AUTORIZADO";
            advance.AuthorizedBy = request.AuthorizedBy;
            advance.AuthorizedAtUtc = DateTime.UtcNow;
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = request.AuthorizedBy;
        }
        else
        {
            advance.AuthorizationStatus = "RECHAZADO";
            advance.RejectionReason = request.RejectionReason;
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = request.AuthorizedBy;
        }

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = advance.CompanyId,
            EntityName = nameof(VendorSubcontractorAdvance),
            EntityId = advance.Id,
            Action = request.Approve ? "AUTORIZACION_ANTICIPO_PROVEEDOR" : "RECHAZO_ANTICIPO_PROVEEDOR",
            Details = request.Approve ? $"Anticipo proveedor {advance.AdvanceNumber} autorizado por {request.AuthorizedBy}" : $"Anticipo proveedor {advance.AdvanceNumber} rechazado: {request.RejectionReason}",
            PerformedBy = request.AuthorizedBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<VendorSubcontractorAdvanceDto>.Success(MapVendorAdvanceToDto(advance));
    }

    public async Task<Result<List<VendorSubcontractorAdvanceDto>>> GetVendorAdvancesAsync(
        int companyId,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.VendorSubcontractorAdvances
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.AuthorizationStatus == status);
        }

        var items = await query.OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);
        return Result<List<VendorSubcontractorAdvanceDto>>.Success(items.Select(MapVendorAdvanceToDto).ToList());
    }

    public async Task<Result<TeamDriverAdvanceSettlementDto>> CreateTeamDriverSettlementAsync(
        CreateTeamDriverAdvanceSettlementRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new CreateTeamDriverAdvanceSettlementRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TeamDriverAdvanceSettlementDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var policy = _tenantPolicyProvider.GetPolicy<ITripCashAdvanceDisbursementPolicy>(request.CompanyId);
        var (primaryAmt, secondaryAmt) = policy.CalculateTeamDriverSplit(
            request.TotalAdvanceAmount,
            request.PrimaryDriverSplitPercentage,
            request.SecondaryDriverSplitPercentage);

        var settlement = new TeamDriverAdvanceSettlement
        {
            CompanyId = request.CompanyId,
            SettlementNumber = $"TEAM-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100, 999)}",
            AssignmentOrderId = request.AssignmentOrderId,
            TripFolio = request.TripFolio,
            ConceptId = request.ConceptId,
            ConceptName = string.IsNullOrWhiteSpace(request.ConceptName) ? "ANTICIPO_TEAM" : request.ConceptName,
            PrimaryDriverId = request.PrimaryDriverId,
            PrimaryDriverName = request.PrimaryDriverName,
            SecondaryDriverId = request.SecondaryDriverId,
            SecondaryDriverName = request.SecondaryDriverName,
            TotalAdvanceAmount = request.TotalAdvanceAmount,
            PrimaryDriverSplitPercentage = request.PrimaryDriverSplitPercentage,
            SecondaryDriverSplitPercentage = request.SecondaryDriverSplitPercentage,
            PrimaryDriverDeductionAmount = primaryAmt,
            SecondaryDriverDeductionAmount = secondaryAmt,
            Status = "PENDIENTE",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SETTLEMENT_OFFICE"
        };

        _dbContext.TeamDriverAdvanceSettlements.Add(settlement);

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = request.CompanyId,
            EntityName = nameof(TeamDriverAdvanceSettlement),
            EntityId = 0,
            Action = "CREACION_COBRO_TEAM",
            Details = $"Deducción Team {settlement.SettlementNumber} creada: {settlement.PrimaryDriverName} (${primaryAmt:N2}) / {settlement.SecondaryDriverName} (${secondaryAmt:N2})",
            PerformedBy = settlement.CreatedBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TeamDriverAdvanceSettlementDto>.Success(MapTeamSettlementToDto(settlement));
    }

    public async Task<Result<TeamDriverAdvanceSettlementDto>> ApplyTeamDriverSettlementAsync(
        int settlementId,
        string settledBy,
        CancellationToken cancellationToken = default)
    {
        var settlement = await _dbContext.TeamDriverAdvanceSettlements
            .FirstOrDefaultAsync(x => x.Id == settlementId, cancellationToken);

        if (settlement == null)
            return Result<TeamDriverAdvanceSettlementDto>.Failure($"Registro de cobro Team {settlementId} no encontrado.");

        settlement.Status = "APLICADO";
        settlement.SettledAtUtc = DateTime.UtcNow;
        settlement.SettledBy = settledBy;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = settledBy;

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = settlement.CompanyId,
            EntityName = nameof(TeamDriverAdvanceSettlement),
            EntityId = settlement.Id,
            Action = "APLICACION_COBRO_TEAM",
            Details = $"Cobro Team {settlement.SettlementNumber} aplicado por {settledBy}",
            PerformedBy = settledBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TeamDriverAdvanceSettlementDto>.Success(MapTeamSettlementToDto(settlement));
    }

    public async Task<Result<List<TeamDriverAdvanceSettlementDto>>> GetTeamDriverSettlementsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.TeamDriverAdvanceSettlements
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Result<List<TeamDriverAdvanceSettlementDto>>.Success(items.Select(MapTeamSettlementToDto).ToList());
    }

    public async Task<Result<RouteFixedCashAdvancePolicyDto>> UpdateFixedPolicyAsync(
        UpsertRouteFixedCashAdvancePolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new UpsertRouteFixedCashAdvancePolicyRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<RouteFixedCashAdvancePolicyDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        RouteFixedCashAdvancePolicy policyEntity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.RouteFixedCashAdvancePolicies
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, cancellationToken);

            if (existing == null)
                return Result<RouteFixedCashAdvancePolicyDto>.Failure($"Política con ID {request.Id.Value} no encontrada.");

            policyEntity = existing;
            policyEntity.PolicyCode = request.PolicyCode;
            policyEntity.RouteId = request.RouteId;
            policyEntity.RouteName = request.RouteName;
            policyEntity.OriginCity = request.OriginCity;
            policyEntity.DestinationCity = request.DestinationCity;
            policyEntity.VehicleTypeId = request.VehicleTypeId;
            policyEntity.VehicleTypeName = request.VehicleTypeName;
            policyEntity.CargoType = request.CargoType;
            policyEntity.FixedAdvanceAmount = request.FixedAdvanceAmount;
            policyEntity.MaxAdvanceAllowed = request.MaxAdvanceAllowed;
            policyEntity.Currency = request.Currency;
            policyEntity.IsActive = request.IsActive;
            policyEntity.Notes = request.Notes;
            policyEntity.ExpenseConceptId = request.ExpenseConceptId;
            policyEntity.LoadedCondition = request.LoadedCondition;
            policyEntity.EmptyCondition = request.EmptyCondition;
            policyEntity.AppliesTo = request.AppliesTo;
            policyEntity.CalculationBasis = request.CalculationBasis;
            policyEntity.DistributorId = request.DistributorId;
            policyEntity.RequesterId = request.RequesterId;
            policyEntity.LocationId = request.LocationId;
            policyEntity.IsAuthorized = request.IsAuthorized;
            policyEntity.AuthorizerUserId = request.AuthorizerUserId;
            policyEntity.UpdatedAtUtc = DateTime.UtcNow;
            policyEntity.UpdatedBy = "SYSTEM";
        }
        else
        {
            policyEntity = new RouteFixedCashAdvancePolicy
            {
                CompanyId = request.CompanyId,
                PolicyCode = request.PolicyCode,
                RouteId = request.RouteId,
                RouteName = request.RouteName,
                OriginCity = request.OriginCity,
                DestinationCity = request.DestinationCity,
                VehicleTypeId = request.VehicleTypeId,
                VehicleTypeName = request.VehicleTypeName,
                CargoType = request.CargoType,
                FixedAdvanceAmount = request.FixedAdvanceAmount,
                MaxAdvanceAllowed = request.MaxAdvanceAllowed,
                Currency = request.Currency,
                IsActive = request.IsActive,
                Notes = request.Notes,
                ExpenseConceptId = request.ExpenseConceptId,
                LoadedCondition = request.LoadedCondition,
                EmptyCondition = request.EmptyCondition,
                AppliesTo = request.AppliesTo,
                CalculationBasis = request.CalculationBasis,
                DistributorId = request.DistributorId,
                RequesterId = request.RequesterId,
                LocationId = request.LocationId,
                IsAuthorized = request.IsAuthorized,
                AuthorizerUserId = request.AuthorizerUserId,
                EffectiveStartDate = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "ADMIN"
            };
            _dbContext.RouteFixedCashAdvancePolicies.Add(policyEntity);
        }

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = request.CompanyId,
            EntityName = nameof(RouteFixedCashAdvancePolicy),
            EntityId = policyEntity.Id,
            Action = request.Id.HasValue ? "ACTUALIZACION_POLITICA_FIJA" : "CREACION_POLITICA_FIJA",
            Details = $"Política de ruta {policyEntity.PolicyCode} ({policyEntity.RouteName}): Anticipo Fijo ${policyEntity.FixedAdvanceAmount:N2}, Máximo ${policyEntity.MaxAdvanceAllowed:N2}",
            PerformedBy = "ADMIN",
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<RouteFixedCashAdvancePolicyDto>.Success(MapFixedPolicyToDto(policyEntity));
    }

    public async Task<Result<List<RouteFixedCashAdvancePolicyDto>>> GetFixedPoliciesAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.RouteFixedCashAdvancePolicies
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.RouteName)
            .ToListAsync(cancellationToken);

        return Result<List<RouteFixedCashAdvancePolicyDto>>.Success(items.Select(MapFixedPolicyToDto).ToList());
    }

    private static TripCashAdvanceDisbursementDto MapDisbursementToDto(TripCashAdvanceDisbursement x) =>
        new(x.Id, x.CompanyId, x.AdvanceNumber, x.AssignmentOrderId, x.TripReference, x.OperatorId, x.OperatorName,
            x.SecondaryOperatorId, x.SecondaryOperatorName, x.ConceptId, x.ConceptName, x.Amount, x.Currency,
            x.ExchangeRate, x.DisbursementMethod, x.RecipientAccount, x.RecipientBank, x.Status, x.AuthorizedBy,
            x.AuthorizedAtUtc, x.TreasuryDisbursementBatchId, x.BankReference, x.BankDisbursedAtUtc, x.VoucherToken,
            x.Notes, x.CreatedAtUtc, x.CreatedBy);

    private static TreasuryDisbursementBatchDto MapBatchToDto(TreasuryDisbursementBatch x) =>
        new(x.Id, x.CompanyId, x.BatchFolio, x.BankCode, x.OriginAccountNumber, x.TotalAmount, x.ItemCount, x.Status,
            x.GenerationToken, x.GeneratedBy, x.GeneratedAtUtc, x.ProcessedAtUtc, x.BankResponseFolio, x.LayoutPayload, x.Notes);

    private static VendorSubcontractorAdvanceDto MapVendorAdvanceToDto(VendorSubcontractorAdvance x) =>
        new(x.Id, x.CompanyId, x.AdvanceNumber, x.VendorId, x.VendorBusinessName, x.AssignmentOrderId, x.TripFolio,
            x.BankName, x.BankAccountNumber, x.Clabe, x.Amount, x.Currency, x.ExchangeRate, x.AuthorizationStatus,
            x.AuthorizedBy, x.AuthorizedAtUtc, x.AuthorizationToken, x.RejectionReason, x.BankDisbursementReference,
            x.Notes, x.CreatedAtUtc, x.CreatedBy);

    private static TeamDriverAdvanceSettlementDto MapTeamSettlementToDto(TeamDriverAdvanceSettlement x) =>
        new(x.Id, x.CompanyId, x.SettlementNumber, x.AssignmentOrderId, x.TripFolio, x.ConceptId, x.ConceptName,
            x.PrimaryDriverId, x.PrimaryDriverName, x.SecondaryDriverId, x.SecondaryDriverName, x.TotalAdvanceAmount,
            x.PrimaryDriverSplitPercentage, x.SecondaryDriverSplitPercentage, x.PrimaryDriverDeductionAmount,
            x.SecondaryDriverDeductionAmount, x.Status, x.SettledAtUtc, x.SettledBy, x.Notes, x.CreatedAtUtc);

    private static RouteFixedCashAdvancePolicyDto MapFixedPolicyToDto(RouteFixedCashAdvancePolicy x) =>
        new(x.Id, x.CompanyId, x.PolicyCode, x.RouteId, x.RouteName, x.OriginCity, x.DestinationCity,
            x.VehicleTypeId, x.VehicleTypeName, x.CargoType, x.FixedAdvanceAmount, x.MaxAdvanceAllowed,
            x.Currency, x.IsActive, x.EffectiveStartDate, x.EffectiveEndDate, x.Notes,
            x.ExpenseConceptId, x.LoadedCondition, x.EmptyCondition, x.AppliesTo, x.CalculationBasis,
            x.DistributorId, x.RequesterId, x.LocationId, x.IsAuthorized, x.AuthorizerUserId);
}
