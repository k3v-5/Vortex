using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Treasury;

public sealed class TreasuryBankMovementsService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger _logger;
    private readonly IValidator<CreateBankMovementRequest> _createMovementValidator;
    private readonly IValidator<ReconcileBankMovementRequest> _reconcileMovementValidator;

    public TreasuryBankMovementsService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger logger,
        IValidator<CreateBankMovementRequest> createMovementValidator,
        IValidator<ReconcileBankMovementRequest> reconcileMovementValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createMovementValidator = createMovementValidator ?? throw new ArgumentNullException(nameof(createMovementValidator));
        _reconcileMovementValidator = reconcileMovementValidator ?? throw new ArgumentNullException(nameof(reconcileMovementValidator));
    }

    public async Task<Result<IReadOnlyList<BankMovementSummaryDto>>> GetBankMovementsAsync(
        int? companyId = null, int? accountId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.BankMovements.Include(m => m.Reconciliation).AsNoTracking();
            if (companyId is > 0) query = query.Where(m => m.CompanyId == companyId.Value);
            if (accountId is > 0) query = query.Where(m => m.BankAccountId == accountId.Value);
            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(m => m.Status.ToUpper() == upperStatus);
            }
            var movements = await query.OrderByDescending(m => m.MovementDateUtc).ToListAsync(cancellationToken);
            return Result<IReadOnlyList<BankMovementSummaryDto>>.Success(movements.Select(MapToSummary).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar movimientos bancarios.");
            return Result<IReadOnlyList<BankMovementSummaryDto>>.Failure("No fue posible consultar los movimientos bancarios.");
        }
    }

    public async Task<Result<BankMovementDetailDto>> GetBankMovementByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var movement = await _context.BankMovements.Include(m => m.Reconciliation).AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
            return movement == null
                ? Result<BankMovementDetailDto>.Failure($"Movimiento bancario con ID {id} no encontrado.")
                : Result<BankMovementDetailDto>.Success(MapToDetail(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar movimiento bancario {Id}.", id);
            return Result<BankMovementDetailDto>.Failure("Error al consultar el movimiento bancario.");
        }
    }

    public async Task<Result<BankMovementDetailDto>> CreateBankMovementAsync(
        CreateBankMovementRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createMovementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<BankMovementDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var account = await _context.BankAccounts.FirstOrDefaultAsync(a => a.Id == request.BankAccountId, cancellationToken);
            if (account == null)
                return Result<BankMovementDetailDto>.Failure($"La cuenta bancaria con ID {request.BankAccountId} no existe.");

            var count = await _context.BankMovements.CountAsync(cancellationToken);
            var folio = $"MOV-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";
            var movement = new BankMovement(
                0, request.CompanyId, request.BankAccountId, folio,
                request.MovementType.ToUpperInvariant(), request.Category.ToUpperInvariant(),
                request.Amount, request.Concept.Trim(), request.ReferenceNumber.Trim(),
                request.BeneficiaryOrClientName?.Trim(), request.BeneficiaryRfc?.Trim())
            {
                MovementDateUtc = request.MovementDateUtc ?? DateTime.UtcNow,
                RelatedInvoiceId = request.RelatedInvoiceId,
                RelatedTripSettlementId = request.RelatedTripSettlementId,
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow,
                Reconciliation = new BankMovementReconciliation { IsReconciled = false }
            };

            if (movement.MovementType == "INGRESO") account.CurrentBalance += movement.Amount;
            else account.CurrentBalance -= movement.Amount;
            account.UpdatedAtUtc = DateTime.UtcNow;
            account.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

            _context.BankMovements.Add(movement);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Movimiento {Folio} registrado ({Type} por ${Amount}). Nuevo saldo cuenta {Account}: ${Balance}",
                movement.MovementFolio, movement.MovementType, movement.Amount, account.Alias, account.CurrentBalance);
            return Result<BankMovementDetailDto>.Success(MapToDetail(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar movimiento bancario para cuenta {AccountId}.", request.BankAccountId);
            return Result<BankMovementDetailDto>.Failure("No fue posible registrar el movimiento bancario.");
        }
    }

    public async Task<Result<BankMovementDetailDto>> ReconcileMovementAsync(
        int movementId, ReconcileBankMovementRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _reconcileMovementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<BankMovementDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var movement = await _context.BankMovements.Include(m => m.Reconciliation)
                .FirstOrDefaultAsync(m => m.Id == movementId, cancellationToken);
            if (movement == null)
                return Result<BankMovementDetailDto>.Failure($"Movimiento bancario con ID {movementId} no encontrado.");
            if (movement.Status == "CONCILIADO")
                return Result<BankMovementDetailDto>.Failure("El movimiento ya se encuentra conciliado.");

            var policy = _policyProvider.GetPolicy<ITreasuryPolicy>(movement.CompanyId);
            var recValidation = policy.ValidateMovementReconciliation(movement, request.BankStatementFolio, request.BankStatementDateUtc);
            if (!recValidation.IsValid)
                return Result<BankMovementDetailDto>.Failure(recValidation.Message);

            movement.Status = "CONCILIADO";
            movement.Reconciliation ??= new BankMovementReconciliation { BankMovementId = movementId };
            movement.Reconciliation.IsReconciled = true;
            movement.Reconciliation.ReconciledAtUtc = DateTime.UtcNow;
            movement.Reconciliation.ReconciledBy = _tenantContext.CurrentUser ?? "AUDITOR_TESORERIA";
            movement.Reconciliation.BankStatementFolio = request.BankStatementFolio;
            movement.Reconciliation.BankStatementDateUtc = request.BankStatementDateUtc;
            movement.Reconciliation.ReconciliationNotes = request.Notes;
            movement.UpdatedAtUtc = DateTime.UtcNow;
            movement.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Movimiento bancario {Folio} conciliado con éxito. Estado de cuenta: {Statement}.", movement.MovementFolio, request.BankStatementFolio);
            return Result<BankMovementDetailDto>.Success(MapToDetail(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conciliar movimiento bancario {Id}.", movementId);
            return Result<BankMovementDetailDto>.Failure("No fue posible conciliar el movimiento bancario.");
        }
    }

    private static BankMovementSummaryDto MapToSummary(BankMovement m) =>
        new(m.Id, m.CompanyId, m.BankAccountId, m.MovementFolio, m.MovementType, m.Category, m.Amount, m.Currency,
            m.MovementDateUtc, m.Status, m.Concept, m.ReferenceNumber, m.BeneficiaryOrClientName, m.BeneficiaryRfc,
            m.Reconciliation?.IsReconciled ?? false, m.CreatedAtUtc);

    private static BankMovementDetailDto MapToDetail(BankMovement m) =>
        new(m.Id, m.CompanyId, m.BankAccountId, m.MovementFolio, m.MovementType, m.Category, m.Amount, m.Currency,
            m.ExchangeRate, m.MovementDateUtc, m.Status, m.Concept, m.ReferenceNumber, m.BeneficiaryOrClientName,
            m.BeneficiaryRfc, m.RelatedInvoiceId, m.RelatedTripSettlementId, m.Reconciliation?.IsReconciled ?? false,
            m.Reconciliation?.ReconciledAtUtc, m.Reconciliation?.ReconciledBy, m.Reconciliation?.BankStatementFolio,
            m.Reconciliation?.ReconciliationNotes, m.CreatedAtUtc, m.CreatedBy);
}
