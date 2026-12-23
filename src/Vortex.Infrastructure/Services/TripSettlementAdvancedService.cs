using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripSettlementAdvancedService : ITripSettlementAdvancedService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateTripSettlementMasterRequest> _tripSettlementValidator;
    private readonly IValidator<CreatePartnerSettlementRequest> _partnerSettlementValidator;
    private readonly IValidator<AuthorizeTripSettlementRequest> _authorizeTripValidator;
    private readonly IValidator<RequestSettlementReopeningRequest> _reopeningValidator;

    public TripSettlementAdvancedService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateTripSettlementMasterRequest> tripSettlementValidator,
        IValidator<CreatePartnerSettlementRequest> partnerSettlementValidator,
        IValidator<AuthorizeTripSettlementRequest> authorizeTripValidator,
        IValidator<RequestSettlementReopeningRequest> reopeningValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tripSettlementValidator = tripSettlementValidator;
        _partnerSettlementValidator = partnerSettlementValidator;
        _authorizeTripValidator = authorizeTripValidator;
        _reopeningValidator = reopeningValidator;
    }

    private int GetCurrentCompanyId() => _context.CurrentCompanyId == 0 ? 1 : _context.CurrentCompanyId;

    public async Task<Result<TripSettlementMasterDto>> CreateTripSettlementAsync(CreateTripSettlementMasterRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _tripSettlementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripSettlementMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        int companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<ITripSettlementAdvancedPolicy>(companyId);

        decimal commissionRate = request.CommissionPercentage > 0 ? request.CommissionPercentage : policy.DefaultCommissionRate;
        decimal commissionAmount = request.GrossFreightBilledAmount * commissionRate;
        decimal emptyKmEarnings = request.EmptyDistanceKm * policy.EmptyKilometerRate;
        decimal totalDistance = request.LoadedDistanceKm + request.EmptyDistanceKm;

        var bonusItems = new List<TripSettlementBonusItem>();
        if (request.Bonuses != null)
        {
            foreach (var b in request.Bonuses)
            {
                bonusItems.Add(new TripSettlementBonusItem
                {
                    CompanyId = companyId,
                    BonusType = b.BonusType,
                    Description = b.Description.Trim(),
                    CalculatedKpiValue = b.CalculatedKpiValue,
                    TargetKpiValue = b.TargetKpiValue,
                    BonusAmount = b.BonusAmount,
                    IsApproved = true
                });
            }
        }

        if (request.FuelEfficiencyKmPerLiter > 0)
        {
            var fuelEval = policy.EvaluateFuelBonus(request.FuelEfficiencyKmPerLiter, totalDistance);
            if (fuelEval.IsEligible)
            {
                bonusItems.Add(new TripSettlementBonusItem
                {
                    CompanyId = companyId,
                    BonusType = PerformanceBonusType.RendimientoDiesel,
                    Description = $"Bono Eficiencia Combustible ({request.FuelEfficiencyKmPerLiter:F2} km/lt)",
                    CalculatedKpiValue = request.FuelEfficiencyKmPerLiter,
                    TargetKpiValue = policy.DieselBonusTargetKmPerLiter,
                    BonusAmount = fuelEval.BonusAmount,
                    IsApproved = true
                });
            }
        }

        decimal totalBonuses = bonusItems.Sum(b => b.BonusAmount);
        decimal totalPerceptions = commissionAmount + emptyKmEarnings + totalBonuses;

        var expenseItems = new List<TripSettlementExpenseDetail>();
        decimal advancesDeducted = 0m;
        decimal otherExpensesDeducted = 0m;
        decimal fuelExcessDeducted = 0m;

        if (request.Expenses != null)
        {
            foreach (var exp in request.Expenses)
            {
                expenseItems.Add(new TripSettlementExpenseDetail
                {
                    CompanyId = companyId,
                    Category = exp.Category,
                    Description = exp.Description.Trim(),
                    Amount = exp.Amount,
                    ReferenceDocument = exp.ReferenceDocument.Trim(),
                    IsDeductibleFromPayroll = exp.IsDeductibleFromPayroll,
                    Justification = exp.Justification.Trim()
                });

                if (exp.Category == SettlementExpenseCategory.AnticipoViaticosAmortizacion)
                    advancesDeducted += exp.Amount;
                else if (exp.Category == SettlementExpenseCategory.ExcesoCombustible)
                    fuelExcessDeducted += exp.Amount;
                else
                    otherExpensesDeducted += exp.Amount;
            }
        }

        decimal totalDeductions = advancesDeducted + otherExpensesDeducted + fuelExcessDeducted;
        decimal netPayable = totalPerceptions - totalDeductions;

        int count = await _context.TripSettlementMasters.CountAsync(cancellationToken) + 1;
        string folio = $"LIQ-{DateTime.UtcNow:yyyyMM}-{count:D5}";

        var dualAuthEval = policy.EvaluateSettlementAuthorization(netPayable);

        var settlement = new TripSettlementMaster
        {
            CompanyId = companyId,
            Folio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber.Trim(),
            EmployeeFullName = request.EmployeeFullName.Trim(),
            VehiclePlate = request.VehiclePlate.Trim(),
            VehicleEconomicNumber = request.VehicleEconomicNumber.Trim(),
            AssignmentOrderId = request.AssignmentOrderId,
            AssignmentOrderFolio = request.AssignmentOrderFolio.Trim(),
            SettlementDateUtc = DateTime.UtcNow,
            TripStartDateUtc = request.TripStartDateUtc,
            TripEndDateUtc = request.TripEndDateUtc,
            LoadedDistanceKm = request.LoadedDistanceKm,
            EmptyDistanceKm = request.EmptyDistanceKm,
            TotalDistanceKm = totalDistance,
            GrossFreightBilledAmount = request.GrossFreightBilledAmount,
            CommissionPercentage = commissionRate,
            CommissionAmount = commissionAmount,
            EmptyKmEarningsAmount = emptyKmEarnings,
            TotalBonusesAmount = totalBonuses,
            TotalPerceptionsAmount = totalPerceptions,
            TotalAdvancesDeductedAmount = advancesDeducted,
            TotalExpensesDeductedAmount = otherExpensesDeducted,
            FuelExcessDeductionAmount = fuelExcessDeducted,
            TotalDeductionsAmount = totalDeductions,
            NetPayableAmount = netPayable,
            Status = TripSettlementStatus.PendienteAutorizacion,
            RequiresDualAuthorization = dualAuthEval.RequiresDualAuth,
            Observations = request.Observations.Trim(),
            Bonuses = bonusItems,
            Expenses = expenseItems
        };

        _context.TripSettlementMasters.Add(settlement);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TripSettlementMasterDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<TripSettlementMasterDto>> AuthorizeTripSettlementAsync(int settlementId, AuthorizeTripSettlementRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _authorizeTripValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripSettlementMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        int companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<ITripSettlementAdvancedPolicy>(companyId);

        var settlement = await _context.TripSettlementMasters
            .Include(s => s.Bonuses)
            .Include(s => s.Expenses)
            .FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);

        if (settlement == null)
            return Result<TripSettlementMasterDto>.Failure("La liquidación de viaje no existe.");

        if (settlement.Status == TripSettlementStatus.Autorizada || settlement.Status == TripSettlementStatus.Dispersada)
            return Result<TripSettlementMasterDto>.Failure("La liquidación ya se encuentra autorizada o dispersada.");

        var dualAuth = policy.EvaluateSettlementAuthorization(settlement.NetPayableAmount);
        if (dualAuth.RequiresDualAuth && string.IsNullOrWhiteSpace(request.SecondAuthorizerName))
        {
            return Result<TripSettlementMasterDto>.Failure(
                $"[{dualAuth.ErrorCode}] La liquidación por ${settlement.NetPayableAmount:N2} MXN supera el umbral de ${policy.DualAuthorizationThreshold:N2} MXN y requiere obligatoriamente doble firma ejecutiva (Jefe de Tráfico + Dirección de Finanzas).");
        }

        settlement.FirstAuthorizerName = request.FirstAuthorizerName.Trim();
        settlement.SecondAuthorizerName = request.SecondAuthorizerName?.Trim() ?? string.Empty;
        settlement.AuthorizedAtUtc = DateTime.UtcNow;
        settlement.Status = TripSettlementStatus.Autorizada;
        if (!string.IsNullOrWhiteSpace(request.Observations))
            settlement.Observations = request.Observations.Trim();

        string rawSignature = $"{settlement.Folio}|{settlement.EmployeeNumber}|{settlement.NetPayableAmount:F2}|{settlement.FirstAuthorizerName}|{settlement.SecondAuthorizerName}|{settlement.AuthorizedAtUtc:O}";
                settlement.DigitalSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSignature);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TripSettlementMasterDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<TripSettlementMasterDto>> RequestSettlementReopeningAsync(int settlementId, RequestSettlementReopeningRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _reopeningValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripSettlementMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        int companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<ITripSettlementAdvancedPolicy>(companyId);

        var settlement = await _context.TripSettlementMasters
            .Include(s => s.Bonuses)
            .Include(s => s.Expenses)
            .FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);

        if (settlement == null)
            return Result<TripSettlementMasterDto>.Failure("La liquidación especificada no existe.");

        bool isDirectorApproved = !string.IsNullOrWhiteSpace(request.DirectorApprovalSignature);
        var reopeningCheck = policy.ValidateReopening(request.RequestedByUsername, isDirectorApproved);
        if (!reopeningCheck.IsAllowed)
        {
            return Result<TripSettlementMasterDto>.Failure($"[{reopeningCheck.ErrorCode}] {reopeningCheck.ErrorMessage}");
        }

        _context.TripSettlementAuditModifications.Add(new TripSettlementAuditModification
        {
            CompanyId = companyId,
            TripSettlementMasterId = settlement.Id,
            ReasonForChange = request.ReasonForChange.Trim(),
            PreviousNetPayable = settlement.NetPayableAmount,
            NewNetPayable = request.ProposedNewNetPayable,
            RequestedByUsername = request.RequestedByUsername.Trim(),
            ApprovedByDirectorName = request.DirectorApprovalSignature.Trim(),
            ApprovedAtUtc = DateTime.UtcNow,
            IsApproved = true
        });

        settlement.NetPayableAmount = request.ProposedNewNetPayable;
        settlement.Status = TripSettlementStatus.EnRevision;
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TripSettlementMasterDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<TripSettlementMasterDto>> GetTripSettlementByIdAsync(int settlementId, CancellationToken cancellationToken = default)
    {
        var settlement = await _context.TripSettlementMasters
            .Include(s => s.Bonuses)
            .Include(s => s.Expenses)
            .FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);

        if (settlement == null)
            return Result<TripSettlementMasterDto>.Failure("La liquidación solicitada no existe.");

        return Result<TripSettlementMasterDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<IReadOnlyList<TripSettlementMasterDto>>> GetTripSettlementsAsync(int? employeeId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TripSettlementMasters
            .Include(s => s.Bonuses)
            .Include(s => s.Expenses)
            .AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(s => s.EmployeeId == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TripSettlementStatus>(status, true, out var stEnum))
            query = query.Where(s => s.Status == stEnum);

        var list = await query
            .OrderByDescending(s => s.Id)
            .ToListAsync(cancellationToken);

        var dtos = list.Select(MapToDto).ToList();
        return Result<IReadOnlyList<TripSettlementMasterDto>>.Success(dtos);
    }
}
