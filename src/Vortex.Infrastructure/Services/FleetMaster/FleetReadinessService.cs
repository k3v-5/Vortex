using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.FleetMaster;

public sealed class FleetReadinessService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger _logger;

    public FleetReadinessService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<UnitTripReadinessDto>> ValidateUnitTripReadinessAsync(
        int unitId,
        DateTime? departureDate = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var unit = await _context.Units
                .Include(u => u.Insurance)
                .Include(u => u.SctInspection)
                .Include(u => u.Telemetry)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == unitId, cancellationToken);

            if (unit == null)
            {
                return Result<UnitTripReadinessDto>.Failure($"Unidad con ID {unitId} no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<IFleetEnterprisePolicy>(unit.CompanyId);
            var checkDate = departureDate ?? DateTime.UtcNow;
            var policyResult = policy.ValidateUnitForTrip(unit, checkDate);

            var dto = new UnitTripReadinessDto(
                unit.Id,
                unit.EconomicNumber,
                policyResult.IsReady,
                policyResult.Message,
                policyResult.Issues);

            return Result<UnitTripReadinessDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar aptitud de viaje para unidad {UnitId}.", unitId);
            return Result<UnitTripReadinessDto>.Failure("Error al validar unidad.");
        }
    }

    public async Task<Result<IReadOnlyList<InsuranceAlertDto>>> GetInsuranceAlertsAsync(
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.Units
                .Include(u => u.Insurance)
                .Include(u => u.SctInspection)
                .AsNoTracking();

            var targetCompanyId = companyId.HasValue && companyId.Value > 0
                ? companyId.Value
                : _tenantContext.CurrentCompanyId;

            if (targetCompanyId > 0)
            {
                query = query.Where(u => u.CompanyId == targetCompanyId);
            }

            var units = await query.ToListAsync(cancellationToken);
            var now = DateTime.UtcNow.Date;
            var alerts = new List<InsuranceAlertDto>();

            foreach (var unit in units)
            {
                if (unit.Insurance != null)
                {
                    if (unit.Insurance.CivilPolicyExpiryDate.HasValue)
                    {
                        var days = (int)(unit.Insurance.CivilPolicyExpiryDate.Value.Date - now).TotalDays;
                        alerts.Add(new InsuranceAlertDto(
                            unit.Id,
                            unit.EconomicNumber,
                            unit.Plate,
                            unit.UnitType,
                            "CIVIL",
                            unit.Insurance.CivilPolicyNumber,
                            unit.Insurance.CivilPolicyExpiryDate,
                            days,
                            GetSeverity(days)));
                    }

                    if (unit.Insurance.CargoPolicyExpiryDate.HasValue)
                    {
                        var days = (int)(unit.Insurance.CargoPolicyExpiryDate.Value.Date - now).TotalDays;
                        alerts.Add(new InsuranceAlertDto(
                            unit.Id,
                            unit.EconomicNumber,
                            unit.Plate,
                            unit.UnitType,
                            "CARGA",
                            unit.Insurance.CargoPolicyNumber,
                            unit.Insurance.CargoPolicyExpiryDate,
                            days,
                            GetSeverity(days)));
                    }

                    if (unit.Insurance.EnvironmentalPolicyExpiryDate.HasValue)
                    {
                        var days = (int)(unit.Insurance.EnvironmentalPolicyExpiryDate.Value.Date - now).TotalDays;
                        alerts.Add(new InsuranceAlertDto(
                            unit.Id,
                            unit.EconomicNumber,
                            unit.Plate,
                            unit.UnitType,
                            "MEDIO_AMBIENTE",
                            unit.Insurance.EnvironmentalPolicyNumber,
                            unit.Insurance.EnvironmentalPolicyExpiryDate,
                            days,
                            GetSeverity(days)));
                    }
                }

                if (unit.SctInspection != null && unit.SctInspection.MechanicalInspectionExpiryDate.HasValue)
                {
                    var days = (int)(unit.SctInspection.MechanicalInspectionExpiryDate.Value.Date - now).TotalDays;
                    alerts.Add(new InsuranceAlertDto(
                        unit.Id,
                        unit.EconomicNumber,
                        unit.Plate,
                        unit.UnitType,
                        "INSPECCION_SCT",
                        unit.SctInspection.SctPermitNumber,
                        unit.SctInspection.MechanicalInspectionExpiryDate,
                        days,
                        GetSeverity(days)));
                }
            }

            var ordered = alerts.OrderBy(a => a.DaysUntilExpiry).ToList();
            return Result<IReadOnlyList<InsuranceAlertDto>>.Success(ordered);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar alertas de seguros e inspecciones.");
            return Result<IReadOnlyList<InsuranceAlertDto>>.Failure("Error al consultar alertas.");
        }
    }

    private static string GetSeverity(int days) => days switch
    {
        < 0 => "CRITICO_VENCIDO",
        <= 15 => "ALERTA_15_DIAS",
        <= 30 => "PRECAUCION_30_DIAS",
        _ => "VIGENTE"
    };
}
