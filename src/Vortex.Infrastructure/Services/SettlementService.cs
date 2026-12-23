using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Application.Features.Settlement.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class SettlementService : ISettlementService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<SettlementService> _logger;
    private readonly IValidator<CreateTripSettlementRequest> _createSettlementValidator;
    private readonly IValidator<AddSettlementExpenseRequest> _addExpenseValidator;
    private readonly IValidator<AddSettlementAdvanceRequest> _addAdvanceValidator;
    private readonly IValidator<CreateFuelLoadRequest> _createFuelLoadValidator;

    public SettlementService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<SettlementService> logger,
        IValidator<CreateTripSettlementRequest> createSettlementValidator,
        IValidator<AddSettlementExpenseRequest> addExpenseValidator,
        IValidator<AddSettlementAdvanceRequest> addAdvanceValidator,
        IValidator<CreateFuelLoadRequest> createFuelLoadValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createSettlementValidator = createSettlementValidator ?? throw new ArgumentNullException(nameof(createSettlementValidator));
        _addExpenseValidator = addExpenseValidator ?? throw new ArgumentNullException(nameof(addExpenseValidator));
        _addAdvanceValidator = addAdvanceValidator ?? throw new ArgumentNullException(nameof(addAdvanceValidator));
        _createFuelLoadValidator = createFuelLoadValidator ?? throw new ArgumentNullException(nameof(createFuelLoadValidator));
    }

    public async Task<Result<IReadOnlyList<TripSettlementSummaryDto>>> GetSettlementsAsync(
        int? companyId = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.TripSettlements
                .Include(s => s.FuelSummary)
                .Include(s => s.Expenses)
                .Include(s => s.Advances)
                .AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
            {
                query = query.Where(s => s.CompanyId == companyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(s => s.Status.ToUpper() == upperStatus);
            }

            var settlements = await query
                .OrderByDescending(s => s.SettlementDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = settlements.Select(MapToSummaryDto).ToList();
            return Result<IReadOnlyList<TripSettlementSummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar liquidaciones de viaje.");
            return Result<IReadOnlyList<TripSettlementSummaryDto>>.Failure("No fue posible consultar las liquidaciones de viaje.");
        }
    }

    public async Task<Result<TripSettlementDetailDto>> GetSettlementByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var settlement = await _context.TripSettlements
                .Include(s => s.FuelSummary)
                .Include(s => s.Expenses)
                .Include(s => s.Advances)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (settlement == null)
            {
                return Result<TripSettlementDetailDto>.Failure($"Liquidación con ID {id} no encontrada.");
            }

            return Result<TripSettlementDetailDto>.Success(MapToDetailDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la liquidación {Id}.", id);
            return Result<TripSettlementDetailDto>.Failure("Error al consultar el detalle de la liquidación.");
        }
    }

    public async Task<Result<TripSettlementDetailDto>> CreateSettlementAsync(
        CreateTripSettlementRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createSettlementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripSettlementDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var unit = await _context.Units.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.UnitId, cancellationToken);
            var unitEconomic = unit?.EconomicNumber ?? $"ECO-{request.UnitId:D3}";

            var operatorName = $"Operador #{request.OperatorId}";
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == request.OperatorId, cancellationToken);
            if (employee != null)
            {
                operatorName = $"{employee.FirstName} {employee.LastName}".Trim();
            }

            var assignmentFolio = $"OA-{request.AssignmentOrderId:D4}";
            var assignment = await _context.AssignmentOrders.AsNoTracking().FirstOrDefaultAsync(a => a.Id == request.AssignmentOrderId, cancellationToken);
            if (assignment != null && !string.IsNullOrWhiteSpace(assignment.Folio))
            {
                assignmentFolio = assignment.Folio;
            }

            var count = await _context.TripSettlements.CountAsync(cancellationToken);
            var folio = $"LIQ-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var settlement = new TripSettlement(
                id: 0,
                companyId: request.CompanyId,
                folio: folio,
                assignmentOrderId: request.AssignmentOrderId,
                assignmentOrderFolio: assignmentFolio,
                operatorId: request.OperatorId,
                operatorName: operatorName,
                unitId: request.UnitId,
                unitEconomicNumber: unitEconomic,
                initialOdometerKm: request.InitialOdometerKm,
                finalOdometerKm: request.FinalOdometerKm,
                routeDescription: request.RouteDescription)
            {
                BaseFreightAmount = request.BaseFreightAmount,
                TotalBonusesAmount = request.TotalBonusesAmount,
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            var policy = _policyProvider.GetPolicy<ITripSettlementPolicy>(request.CompanyId);
            var fuelAudit = policy.AuditFuelEfficiency(settlement.TotalKmTraveled, 0m, 24.50m);

            settlement.FuelSummary = new TripSettlementFuelSummary
            {
                TotalLitersLoaded = 0m,
                TotalFuelCost = 0m,
                ExpectedLiters = fuelAudit.ExpectedLiters,
                ActualEfficiencyKmPerLiter = 0m,
                TargetEfficiencyKmPerLiter = fuelAudit.TargetEfficiencyKmPerLiter,
                AuditStatus = "PENDIENTE_CARGAS",
                FuelDeductionAmount = 0m,
                FuelBonusAmount = 0m
            };

            settlement.RecalculateTotals();

            _context.TripSettlements.Add(settlement);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Liquidación {Folio} creada con éxito para OA {AssignmentOrderFolio}.", settlement.Folio, settlement.AssignmentOrderFolio);
            return Result<TripSettlementDetailDto>.Success(MapToDetailDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear liquidación para OA {AssignmentOrderId}.", request.AssignmentOrderId);
            return Result<TripSettlementDetailDto>.Failure("No fue posible crear la liquidación.");
        }
    }
}
