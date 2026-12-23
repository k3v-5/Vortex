using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.TripSettlements.DTOs;
using Vortex.Application.Features.TripSettlements.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TripSettlementService : ITripSettlementService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext? _tenantContext;

    public TripSettlementService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider, ITenantContext? tenantContext = null)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        EnsureSeedData();
    }

    public async Task<Result<List<PartnerTripSettlementDto>>> GetSettlementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.PartnerTripSettlements
            .AsNoTracking()
            .Include(s => s.Details)
            .Include(s => s.Deductions)
            .Include(s => s.AuthorizationLogs)
            .Where(s => companyId == 0 || s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(s => s.Status == status);
        }

        var list = await query.OrderByDescending(s => s.Id).ToListAsync(cancellationToken);
        return Result<List<PartnerTripSettlementDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<PartnerTripSettlementDto>> GetSettlementByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.PartnerTripSettlements
            .AsNoTracking()
            .Include(s => s.Details)
            .Include(s => s.Deductions)
            .Include(s => s.AuthorizationLogs)
            .FirstOrDefaultAsync(s => s.Id == id && (companyId == 0 || s.CompanyId == companyId), cancellationToken);

        if (item == null)
            return Result<PartnerTripSettlementDto>.Failure($"No se encontró la liquidación con ID {id}.");

        return Result<PartnerTripSettlementDto>.Success(MapToDto(item));
    }

    public async Task<Result<PartnerTripSettlementDto>> CreateSettlementAsync(CreatePartnerTripSettlementRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IPartnerTripTreasurySettlementPolicy>(request.CompanyId);

        decimal totalFreight = request.Trips.Sum(t => t.FreightAmount + t.ManeuverCharges);
        decimal totalPerceptions = request.Trips.Sum(t => Math.Round(t.FreightAmount * t.PartnerCommissionRate, 2));
        decimal operatorDeductions = request.Trips.Sum(t => t.OperatorSalaryDeduction);
        decimal expensesDeductions = request.Deductions.Sum(d => d.Amount);
        decimal totalDeductions = operatorDeductions + expensesDeductions;
        decimal netPayable = totalPerceptions - totalDeductions;

        var nextCount = await _dbContext.PartnerTripSettlements.CountAsync(cancellationToken) + 1;
        var folio = $"LIQ-{DateTime.UtcNow:yyyy}-{nextCount:D4}";

        var entity = new PartnerTripSettlement
        {
            Folio = folio,
            SettlementDate = DateTime.UtcNow,
            PartnerId = request.PartnerId,
            PartnerName = request.PartnerName,
            PartnerTaxId = request.PartnerTaxId,
            SettlementType = request.SettlementType,
            Status = "BORRADOR",
            TotalFreightRevenue = totalFreight,
            TotalPerceptions = totalPerceptions,
            TotalDeductions = totalDeductions,
            NetPayableAmount = netPayable,
            BankAccountClabe = request.BankAccountClabe,
            Remarks = request.Remarks,
            CompanyId = request.CompanyId,
            Details = request.Trips.Select(t => new PartnerTripSettlementDetail
            {
                TripId = t.TripId,
                AssignmentOrderFolio = t.AssignmentOrderFolio,
                WaybillFolio = t.WaybillFolio,
                TripDate = t.TripDate == default ? DateTime.UtcNow : t.TripDate,
                EconomicNumber = t.EconomicNumber,
                OperatorName = t.OperatorName,
                RouteOrigin = t.RouteOrigin,
                RouteDestination = t.RouteDestination,
                FreightAmount = t.FreightAmount,
                ManeuverCharges = t.ManeuverCharges,
                OperatorSalaryDeduction = t.OperatorSalaryDeduction,
                PartnerCommissionRate = t.PartnerCommissionRate,
                PartnerGrossEarnings = Math.Round(t.FreightAmount * t.PartnerCommissionRate, 2)
            }).ToList(),
            Deductions = request.Deductions.Select(d => new PartnerSettlementDeductionExpense
            {
                ExpenseConceptId = d.ExpenseConceptId,
                ExpenseConceptName = d.ExpenseConceptName,
                ExpenseCategory = d.ExpenseCategory,
                VoucherFolio = d.VoucherFolio,
                ExpenseDate = DateTime.UtcNow,
                Amount = d.Amount,
                IsDeductible = d.IsDeductible,
                TaxVoucherUuid = d.TaxVoucherUuid,
                SupplierTaxId = d.SupplierTaxId,
                SupplierName = d.SupplierName
            }).ToList()
        };

        _dbContext.PartnerTripSettlements.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PartnerTripSettlementDto>.Success(MapToDto(entity));
    }

    public async Task<Result<PartnerTripSettlementDto>> AuthorizeSettlementAsync(AuthorizePartnerTripSettlementRequest request, CancellationToken cancellationToken = default)
    {
        var settlement = await _dbContext.PartnerTripSettlements
            .Include(s => s.Details)
            .Include(s => s.Deductions)
            .Include(s => s.AuthorizationLogs)
            .FirstOrDefaultAsync(s => s.Id == request.SettlementId && (request.CompanyId == 0 || s.CompanyId == request.CompanyId), cancellationToken);

        if (settlement == null)
            return Result<PartnerTripSettlementDto>.Failure($"No se encontró la liquidación con ID {request.SettlementId}.");

        var policy = _policyProvider.GetPolicy<IPartnerTripTreasurySettlementPolicy>(settlement.CompanyId);

        if (request.Decision == "AUTORIZADA")
        {
            var policyValidation = policy.ValidateSettlementAuthorization(settlement, settlement.NetPayableAmount, request.UserId, request.UserRole);
            if (!policyValidation.IsSuccess)
                return Result<PartnerTripSettlementDto>.Failure(policyValidation.Error);

            settlement.Status = "AUTORIZADA";
        }
        else if (request.Decision == "DESAUTORIZADA")
        {
            settlement.Status = "BORRADOR";
        }
        else
        {
            settlement.Status = "RECHAZADA";
        }

        settlement.AuthorizationLogs.Add(new PartnerSettlementAuthorizationLog
        {
            AuthorizedByUserId = request.UserId,
            AuthorizedByUserName = request.UserName,
            AuthorizationLevel = request.UserRole,
            AuthorizationDateUtc = DateTime.UtcNow,
            Decision = request.Decision,
            AuthorizedAmount = settlement.NetPayableAmount,
            PreviousStatus = settlement.Status,
            NewStatus = settlement.Status,
            Reason = request.Reason
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<PartnerTripSettlementDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<bool>> CancelSettlementAsync(int id, string reason, int companyId, CancellationToken cancellationToken = default)
    {
        var settlement = await _dbContext.PartnerTripSettlements
            .FirstOrDefaultAsync(s => s.Id == id && (companyId == 0 || s.CompanyId == companyId), cancellationToken);

        if (settlement == null)
            return Result<bool>.Failure($"No se encontró la liquidación con ID {id}.");

        if (settlement.Status == "PAGADA")
            return Result<bool>.Failure("No se puede cancelar una liquidación con estatus PAGADA.");

        settlement.Status = "CANCELADA";
        settlement.Remarks = $"{settlement.Remarks} [Cancelada: {reason}]";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
