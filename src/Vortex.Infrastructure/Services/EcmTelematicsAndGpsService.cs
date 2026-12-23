using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class EcmTelematicsAndGpsService : IEcmTelematicsAndGpsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly IEnumerable<IEcmTelematicsAndGpsPolicy> _policies;
    private readonly ITenantPolicyProvider? _policyProvider;
    private readonly IValidator<RegisterEcmDownloadRequest> _registerDownloadValidator;
    private readonly IValidator<ReviewEcmAuditRequest> _reviewAuditValidator;
    private readonly IValidator<AuthorizeExtractionCostRequest> _authorizeCostValidator;
    private readonly IValidator<LogCriticalEngineEventRequest> _logEventValidator;
    private readonly IValidator<RegisterExternalGpsHardwareRequest> _registerHardwareValidator;
    private readonly IValidator<RequestHardwareReplacementRequest> _replacementValidator;
    private readonly IValidator<ConfirmHardwareInstallationRequest> _confirmInstallationValidator;
    private readonly IValidator<UploadEcmAttachmentRequest> _uploadAttachmentValidator;
    private readonly ILogger<EcmTelematicsAndGpsService> _logger;

    public EcmTelematicsAndGpsService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        IEnumerable<IEcmTelematicsAndGpsPolicy> policies,
        IValidator<RegisterEcmDownloadRequest> registerDownloadValidator,
        IValidator<ReviewEcmAuditRequest> reviewAuditValidator,
        IValidator<AuthorizeExtractionCostRequest> authorizeCostValidator,
        IValidator<LogCriticalEngineEventRequest> logEventValidator,
        IValidator<RegisterExternalGpsHardwareRequest> registerHardwareValidator,
        IValidator<RequestHardwareReplacementRequest> replacementValidator,
        IValidator<ConfirmHardwareInstallationRequest> confirmInstallationValidator,
        IValidator<UploadEcmAttachmentRequest> uploadAttachmentValidator,
        ILogger<EcmTelematicsAndGpsService> logger,
        ITenantPolicyProvider? policyProvider = null)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policies = policies;
        _policyProvider = policyProvider;
        _registerDownloadValidator = registerDownloadValidator;
        _reviewAuditValidator = reviewAuditValidator;
        _authorizeCostValidator = authorizeCostValidator;
        _logEventValidator = logEventValidator;
        _registerHardwareValidator = registerHardwareValidator;
        _replacementValidator = replacementValidator;
        _confirmInstallationValidator = confirmInstallationValidator;
        _uploadAttachmentValidator = uploadAttachmentValidator;
        _logger = logger;
    }

    private IEcmTelematicsAndGpsPolicy GetCurrentPolicy()
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var resolved = _policyProvider?.GetPolicy<IEcmTelematicsAndGpsPolicy>(companyId);
        if (resolved != null) return resolved;

        bool isSpecialized = TenantPolicyProvider.ResolveIsStrictFromDb<IEcmTelematicsAndGpsPolicy>(_dbContext, companyId);
        return TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecialized)
               ?? new EcmTelematicsAndGpsDefaultPolicy();
    }

    public async Task<Result<EcmDownloadAuditRecordDto>> CreateEcmDownloadAsync(RegisterEcmDownloadRequest request, CancellationToken ct = default)
    {
        var validation = await _registerDownloadValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<EcmDownloadAuditRecordDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = _tenantContext.CurrentCompanyId;
        var policy = GetCurrentPolicy();

        var unit = await _dbContext.Units.FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId, ct);
        if (unit == null)
            return Result<EcmDownloadAuditRecordDto>.Failure($"La unidad con ID {request.UnitId} no existe.");

        var employee = await _dbContext.Employees.FirstOrDefaultAsync(e => e.Id == request.DriverId && e.CompanyId == companyId, ct);
        if (employee == null)
            return Result<EcmDownloadAuditRecordDto>.Failure($"El operador con ID {request.DriverId} no existe.");

        var auditCalc = policy.CalculateEcmAuditMetrics(
            request.EcmOdometrosKm,
            request.GpsOdometrosKm,
            request.TotalFuelConsumedLiters,
            request.FuelPumpDispensedLiters,
            request.UnitCostPerLiter,
            request.DriverResponsible
        );

        var count = await _dbContext.EcmDownloadAuditRecords.CountAsync(ct) + 1;
        var folio = $"ECM-{DateTime.UtcNow.Year}-{count:D5}";

        var record = new EcmDownloadAuditRecord
        {
            CompanyId = companyId,
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            DriverId = employee.Id,
            DriverFullName = employee.FullName,
            DownloadFolio = folio,
            DownloadDateUtc = DateTime.UtcNow,
            EngineBrand = request.EngineBrand,
            EcmOdometrosKm = request.EcmOdometrosKm,
            GpsOdometrosKm = request.GpsOdometrosKm,
            EngineTotalHours = request.EngineTotalHours,
            IdleHours = request.IdleHours,
            TotalFuelConsumedLiters = request.TotalFuelConsumedLiters,
            IdleFuelConsumedLiters = request.IdleFuelConsumedLiters,
            FuelPumpDispensedLiters = request.FuelPumpDispensedLiters,
            OdometerDeviationPercentage = auditCalc.OdometerDeviationPercentage,
            FuelEfficiencyKmPerLiter = auditCalc.FuelEfficiencyKmPerLiter,
            AllowedTolerancePercentage = policy.MaxAllowedOdometerDeviationPercentage,
            ExcessFuelConsumedLiters = auditCalc.ExcessFuelConsumedLiters,
            UnitCostPerLiter = request.UnitCostPerLiter,
            DeductionAmountToDriver = auditCalc.CalculatedDeductionAmount,
            AuditStatus = auditCalc.RecommendedAuditStatus,
            ExtractionCost = request.ExtractionCost,
            ExtractionCostStatus = request.ExtractionCost > 0 ? "PendingAuth" : "Paid",
            Notes = request.Notes,
            CreatedBy = _tenantContext.CurrentUser
        };

        _dbContext.EcmDownloadAuditRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("EcmDownloadAuditRecord", record.Id, "REGISTER", JsonSerializer.Serialize(new
        {
            record.DownloadFolio,
            record.UnitEconomicNumber,
            record.EcmOdometrosKm,
            record.GpsOdometrosKm,
            record.OdometerDeviationPercentage,
            record.DeductionAmountToDriver,
            record.AuditStatus
        }), ct);

        return Result<EcmDownloadAuditRecordDto>.Success(MapToDto(record));
    }

    public async Task<Result<EcmDownloadAuditRecordDto>> ReviewEcmAuditAsync(ReviewEcmAuditRequest request, CancellationToken ct = default)
    {
        var validation = await _reviewAuditValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<EcmDownloadAuditRecordDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var record = await _dbContext.EcmDownloadAuditRecords
            .Include(r => r.Events)
            .Include(r => r.Attachments)
            .FirstOrDefaultAsync(r => r.Id == request.RecordId, ct);

        if (record == null)
            return Result<EcmDownloadAuditRecordDto>.Failure($"Descarga ECM con ID {request.RecordId} no encontrada.");

        record.AuditStatus = request.DecisionStatus;
        record.DeductionAmountToDriver = request.FinalDeductionAmount;
        record.ReviewedBy = _tenantContext.CurrentUser;
        record.ReviewedAtUtc = DateTime.UtcNow;
        record.Notes = $"{record.Notes} | Dictamen: {request.ReviewNotes}".Trim(' ', '|');
        record.UpdatedBy = _tenantContext.CurrentUser;
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("EcmDownloadAuditRecord", record.Id, "REVIEW", JsonSerializer.Serialize(new
        {
            record.DownloadFolio,
            Decision = request.DecisionStatus,
            Deduction = request.FinalDeductionAmount,
            Notes = request.ReviewNotes
        }), ct);

        return Result<EcmDownloadAuditRecordDto>.Success(MapToDto(record));
    }

    public async Task<Result<EcmDownloadAuditRecordDto>> AuthorizeExtractionCostAsync(AuthorizeExtractionCostRequest request, CancellationToken ct = default)
    {
        var validation = await _authorizeCostValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<EcmDownloadAuditRecordDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var record = await _dbContext.EcmDownloadAuditRecords.FirstOrDefaultAsync(r => r.Id == request.RecordId, ct);
        if (record == null)
            return Result<EcmDownloadAuditRecordDto>.Failure($"Descarga ECM con ID {request.RecordId} no encontrada.");

        record.ExtractionCostStatus = request.IsAuthorized ? "Authorized" : "Rejected";
        record.Notes = $"{record.Notes} | CostoExtraccion: {record.ExtractionCostStatus} ({request.AuthorizationNotes})";
        record.UpdatedBy = _tenantContext.CurrentUser;
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("EcmDownloadAuditRecord", record.Id, "AUTH_COST", $"Costo {record.ExtractionCostStatus}: {request.AuthorizationNotes}", ct);

        return Result<EcmDownloadAuditRecordDto>.Success(MapToDto(record));
    }

    public async Task<PagedResult<EcmDownloadAuditRecordDto>> GetEcmDownloadsAsync(int? unitId, string? status, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbContext.EcmDownloadAuditRecords
            .Include(r => r.Events)
            .Include(r => r.Attachments)
            .AsNoTracking();

        if (unitId.HasValue)
            query = query.Where(r => r.UnitId == unitId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.AuditStatus == status);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(r => r.DownloadDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return PagedResult<EcmDownloadAuditRecordDto>.Create(items.Select(MapToDto).ToList(), total, page, pageSize);
    }

    public async Task<Result<EcmDownloadAuditRecordDto>> GetEcmDownloadByIdAsync(int id, CancellationToken ct = default)
    {
        var record = await _dbContext.EcmDownloadAuditRecords
            .Include(r => r.Events)
            .Include(r => r.Attachments)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (record == null)
            return Result<EcmDownloadAuditRecordDto>.Failure($"Descarga ECM {id} no encontrada.");

        return Result<EcmDownloadAuditRecordDto>.Success(MapToDto(record));
    }
}
