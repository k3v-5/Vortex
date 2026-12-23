using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Application.Features.ImssAffiliation.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ImssAffiliationService : IImssAffiliationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateImssAffiliationMovementRequest> _movementValidator;
    private readonly IValidator<CreateMedicalDisabilityRequest> _disabilityValidator;
    private readonly IValidator<CreateOperatorSalaryCategoryRequest> _salaryCategoryValidator;
    private readonly IValidator<CreatePayrollDeductionConceptRequest> _deductionConceptValidator;
    private readonly IValidator<CreateGroupDeductionRuleRequest> _groupDeductionValidator;
    private readonly IValidator<CreateMinimumWageRateRequest> _minimumWageValidator;
    private readonly IValidator<CreateAlimonyPensionOrderRequest> _alimonyValidator;

    public ImssAffiliationService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateImssAffiliationMovementRequest> movementValidator,
        IValidator<CreateMedicalDisabilityRequest> disabilityValidator,
        IValidator<CreateOperatorSalaryCategoryRequest> salaryCategoryValidator,
        IValidator<CreatePayrollDeductionConceptRequest> deductionConceptValidator,
        IValidator<CreateGroupDeductionRuleRequest> groupDeductionValidator,
        IValidator<CreateMinimumWageRateRequest> minimumWageValidator,
        IValidator<CreateAlimonyPensionOrderRequest> alimonyValidator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _movementValidator = movementValidator ?? throw new ArgumentNullException(nameof(movementValidator));
        _disabilityValidator = disabilityValidator ?? throw new ArgumentNullException(nameof(disabilityValidator));
        _salaryCategoryValidator = salaryCategoryValidator ?? throw new ArgumentNullException(nameof(salaryCategoryValidator));
        _deductionConceptValidator = deductionConceptValidator ?? throw new ArgumentNullException(nameof(deductionConceptValidator));
        _groupDeductionValidator = groupDeductionValidator ?? throw new ArgumentNullException(nameof(groupDeductionValidator));
        _minimumWageValidator = minimumWageValidator ?? throw new ArgumentNullException(nameof(minimumWageValidator));
        _alimonyValidator = alimonyValidator ?? throw new ArgumentNullException(nameof(alimonyValidator));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId <= 0 ? 1 : _tenantContext.CurrentCompanyId;

    #region Movimientos Afiliatorios IMSS
    public async Task<Result<IReadOnlyList<ImssAffiliationMovementDto>>> GetMovementsAsync(string? movementType = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ImssAffiliationMovements.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(movementType))
            query = query.Where(x => x.MovementType == movementType);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        var list = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => MapToDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ImssAffiliationMovementDto>>.Success(list);
    }

    public async Task<Result<ImssAffiliationMovementDto>> GetMovementByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ImssAffiliationMovements.FindAsync(new object[] { id }, cancellationToken);
        if (entity == null)
            return Result<ImssAffiliationMovementDto>.Failure($"Movimiento afiliatorio con ID {id} no encontrado.");

        return Result<ImssAffiliationMovementDto>.Success(MapToDto(entity));
    }

    public async Task<Result<ImssAffiliationMovementDto>> CreateMovementAsync(CreateImssAffiliationMovementRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _movementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<ImssAffiliationMovementDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IImssAffiliationPolicy>(CurrentCompanyId);

        var currentRate = await _dbContext.MinimumWageRates
            .AsNoTracking()
            .OrderByDescending(r => r.EffectiveYear)
            .FirstOrDefaultAsync(cancellationToken);

        decimal minWage = currentRate?.DailyWage ?? 248.93m;
        decimal maxCap = currentRate?.ImssUpperCapSalary ?? 2714.25m;

        if (!policy.ValidateAffiliationSalaryLimits(request.DailyIntegratedSalary, minWage, maxCap, out var policyError))
            return Result<ImssAffiliationMovementDto>.Failure(policyError);

        var entity = new ImssAffiliationMovement
        {
            CompanyId = CurrentCompanyId,
            EmployeeId = request.EmployeeId,
            EmployeeCode = request.EmployeeCode,
            EmployeeFullName = request.EmployeeFullName,
            Nss = request.Nss,
            Curp = request.Curp,
            Rfc = request.Rfc,
            MovementType = request.MovementType.ToUpperInvariant(),
            MovementDate = request.MovementDate == default ? DateTime.UtcNow.Date : request.MovementDate,
            DailyIntegratedSalary = request.DailyIntegratedSalary,
            BaseSalary = request.BaseSalary,
            EmployerRegistration = request.EmployerRegistration,
            IdseBatchFolio = request.IdseBatchFolio,
            SeparationReason = request.SeparationReason,
            Status = "PENDIENTE",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.ImssAffiliationMovements.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ImssAffiliationMovementDto>.Success(MapToDto(entity));
    }

    public async Task<Result<ImssAffiliationMovementDto>> UpdateMovementStatusAsync(int id, UpdateImssMovementStatusRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ImssAffiliationMovements.FindAsync(new object[] { id }, cancellationToken);
        if (entity == null)
            return Result<ImssAffiliationMovementDto>.Failure($"Movimiento afiliatorio con ID {id} no encontrado.");

        entity.Status = request.NewStatus;
        if (!string.IsNullOrWhiteSpace(request.AcknowledgmentNumber))
            entity.AcknowledgmentNumber = request.AcknowledgmentNumber;

        if (!string.IsNullOrWhiteSpace(request.Notes))
            entity.Notes = request.Notes;

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ImssAffiliationMovementDto>.Success(MapToDto(entity));
    }

    public async Task<Result<string>> GenerateIdseBatchAsync(List<int> movementIds, CancellationToken cancellationToken = default)
    {
        if (movementIds == null || movementIds.Count == 0)
            return Result<string>.Failure("Debe seleccionar al menos un movimiento para generar el lote IDSE.");

        var movements = await _dbContext.ImssAffiliationMovements
            .Where(x => movementIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (movements.Count == 0)
            return Result<string>.Failure("No se encontraron movimientos válidos para los IDs especificados.");

        var batchFolio = $"IDSE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        foreach (var mov in movements)
        {
            mov.IdseBatchFolio = batchFolio;
            mov.Status = "ENVIADO_IDSE";
            mov.UpdatedAtUtc = DateTime.UtcNow;
            mov.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(batchFolio);
    }
    #endregion

    #region Resumen y KPIs de Control
    public async Task<Result<ImssAffiliationSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalMovements = await _dbContext.ImssAffiliationMovements.CountAsync(cancellationToken);
        var pendingMovements = await _dbContext.ImssAffiliationMovements.CountAsync(x => x.Status == "PENDIENTE", cancellationToken);
        var activeDisabilities = await _dbContext.ImssDisabilityCertificates.CountAsync(x => x.Status == "REGISTRADA" || x.Status == "AUDITADA", cancellationToken);
        var totalCategories = await _dbContext.OperatorSalaryCategories.CountAsync(x => x.IsActive, cancellationToken);
        var activeAlimony = await _dbContext.AlimonyPensionOrders.CountAsync(x => x.Status == "ACTIVA", cancellationToken);
        var totalDeductionRules = await _dbContext.GroupDeductionRules.CountAsync(x => x.IsActive, cancellationToken);

        var generalWage = await _dbContext.MinimumWageRates
            .Where(x => x.ZoneType == "GENERAL" && x.IsActive)
            .OrderByDescending(x => x.EffectiveYear)
            .Select(x => x.DailyWage)
            .FirstOrDefaultAsync(cancellationToken);

        var borderWage = await _dbContext.MinimumWageRates
            .Where(x => x.ZoneType == "FRONTERA_NORTE" && x.IsActive)
            .OrderByDescending(x => x.EffectiveYear)
            .Select(x => x.DailyWage)
            .FirstOrDefaultAsync(cancellationToken);

        var summary = new ImssAffiliationSummaryDto(
            totalMovements,
            pendingMovements,
            activeDisabilities,
            totalCategories,
            activeAlimony,
            totalDeductionRules,
            generalWage == 0 ? 248.93m : generalWage,
            borderWage == 0 ? 374.89m : borderWage
        );

        return Result<ImssAffiliationSummaryDto>.Success(summary);
    }
    #endregion
}
