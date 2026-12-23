using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CargoInsuranceService : ICargoInsuranceService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<CargoInsuranceService> _logger;

    public CargoInsuranceService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<CargoInsuranceService> logger)
    {
        _context = context;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<CargoInsuranceDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var activePolicies = await _context.VehicleCargoInsurancePolicies
                .CountAsync(p => p.CompanyId == companyId && p.PolicyStatus == "VIGENTE", ct);

            var activeSiniestros = await _context.AccidentSiniestroRecords
                .CountAsync(s => s.CompanyId == companyId && s.SiniestroStatus != "CERRADO", ct);

            var pendingClaims = await _context.CargoDamageClaimRecords
                .CountAsync(c => c.CompanyId == companyId && (c.ClaimStatus == "ABIERTO" || c.ClaimStatus == "EN_REVISION"), ct);

            var totalClaimed = await _context.CargoDamageClaimRecords
                .Where(c => c.CompanyId == companyId)
                .SumAsync(c => (decimal?)c.ClaimedDamageAmount, ct) ?? 0m;

            var totalIndemnified = await _context.InsuranceIndemnificationRecoveries
                .Where(r => r.CompanyId == companyId && r.RecoveryStatus == "RECUPERADO")
                .SumAsync(r => (decimal?)r.NetSettlementPaidAmount, ct) ?? 0m;

            var totalOperatorDeductions = await _context.CargoDamageClaimRecords
                .Where(c => c.CompanyId == companyId)
                .SumAsync(c => (decimal?)c.OperatorLiabilityAmount, ct) ?? 0m;

            var totalCompanyAbsorbed = await _context.CargoDamageClaimRecords
                .Where(c => c.CompanyId == companyId)
                .SumAsync(c => (decimal?)c.CompanyAbsorbedAmount, ct) ?? 0m;

            var totalAnnualPremiums = await _context.VehicleCargoInsurancePolicies
                .Where(p => p.CompanyId == companyId && p.PolicyStatus == "VIGENTE")
                .SumAsync(p => (decimal?)p.AnnualPremiumAmount, ct) ?? 0m;

            var lossRatioPercent = totalAnnualPremiums > 0
                ? Math.Round(totalIndemnified / totalAnnualPremiums * 100m, 2)
                : 0m;

            var summary = new CargoInsuranceDashboardSummaryDto(
                ActivePoliciesCount: activePolicies,
                ActiveSiniestrosCount: activeSiniestros,
                PendingClaimsCount: pendingClaims,
                TotalClaimedAmount: totalClaimed,
                TotalIndemnifiedRecoveredAmount: totalIndemnified,
                TotalOperatorDeductionsAmount: totalOperatorDeductions,
                TotalCompanyAbsorbedAmount: totalCompanyAbsorbed,
                FleetLossRatioPercent: lossRatioPercent
            );

            return Result<CargoInsuranceDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de seguros y siniestros para empresa {CompanyId}", companyId);
            return Result<CargoInsuranceDashboardSummaryDto>.Failure($"Error al obtener métricas directivas de seguros: {ex.Message}");
        }
    }

    public async Task<PagedResult<VehicleCargoInsurancePolicyDto>> GetPoliciesAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, CancellationToken ct = default)
    {
        var query = _context.VehicleCargoInsurancePolicies
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(p => p.PolicyStatus == status);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new VehicleCargoInsurancePolicyDto(
                p.Id,
                p.CompanyId,
                p.PolicyFolio,
                p.InsuranceCarrierName,
                p.PolicyType,
                p.UnitId,
                p.UnitEconomicNumber,
                p.TrailerId,
                p.TrailerEconomicNumber,
                p.PolicyStartUtc,
                p.PolicyExpirationUtc,
                p.InsuredSumAmount,
                p.DeductiveMaterialDamagePercent,
                p.DeductiveTotalTheftPercent,
                p.DeductiveCargoPercent,
                p.AnnualPremiumAmount,
                p.Currency,
                p.PolicyStatus,
                p.ContactPhoneEmergency,
                p.AgentBrokerName,
                p.Notes,
                p.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return new PagedResult<VehicleCargoInsurancePolicyDto>(items, total, page, pageSize);
    }

    public async Task<Result<VehicleCargoInsurancePolicyDto>> GetPolicyByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var p = await _context.VehicleCargoInsurancePolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (p == null)
            return Result<VehicleCargoInsurancePolicyDto>.Failure($"No se encontró la póliza con ID {id}.");

        var dto = new VehicleCargoInsurancePolicyDto(
            p.Id,
            p.CompanyId,
            p.PolicyFolio,
            p.InsuranceCarrierName,
            p.PolicyType,
            p.UnitId,
            p.UnitEconomicNumber,
            p.TrailerId,
            p.TrailerEconomicNumber,
            p.PolicyStartUtc,
            p.PolicyExpirationUtc,
            p.InsuredSumAmount,
            p.DeductiveMaterialDamagePercent,
            p.DeductiveTotalTheftPercent,
            p.DeductiveCargoPercent,
            p.AnnualPremiumAmount,
            p.Currency,
            p.PolicyStatus,
            p.ContactPhoneEmergency,
            p.AgentBrokerName,
            p.Notes,
            p.CreatedAtUtc
        );

        return Result<VehicleCargoInsurancePolicyDto>.Success(dto);
    }

    public async Task<Result<VehicleCargoInsurancePolicyDto>> CreatePolicyAsync(CreateVehicleCargoInsurancePolicyDto dto, int companyId, string user, CancellationToken ct = default)
    {
        var validator = new CreateVehicleCargoInsurancePolicyValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<VehicleCargoInsurancePolicyDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = new VehicleCargoInsurancePolicy
        {
            CompanyId = companyId,
            PolicyFolio = dto.PolicyFolio.Trim(),
            InsuranceCarrierName = dto.InsuranceCarrierName.Trim(),
            PolicyType = dto.PolicyType.Trim(),
            UnitId = dto.UnitId,
            UnitEconomicNumber = dto.UnitEconomicNumber?.Trim(),
            TrailerId = dto.TrailerId,
            TrailerEconomicNumber = dto.TrailerEconomicNumber?.Trim(),
            PolicyStartUtc = dto.PolicyStartUtc,
            PolicyExpirationUtc = dto.PolicyExpirationUtc,
            InsuredSumAmount = dto.InsuredSumAmount,
            DeductiveMaterialDamagePercent = dto.DeductiveMaterialDamagePercent,
            DeductiveTotalTheftPercent = dto.DeductiveTotalTheftPercent,
            DeductiveCargoPercent = dto.DeductiveCargoPercent,
            AnnualPremiumAmount = dto.AnnualPremiumAmount,
            Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "MXN" : dto.Currency.ToUpper(),
            PolicyStatus = "VIGENTE",
            ContactPhoneEmergency = dto.ContactPhoneEmergency,
            AgentBrokerName = dto.AgentBrokerName,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.VehicleCargoInsurancePolicies.Add(policy);
        await _context.SaveChangesAsync(ct);

        return await GetPolicyByIdAsync(policy.Id, companyId, ct);
    }
}
