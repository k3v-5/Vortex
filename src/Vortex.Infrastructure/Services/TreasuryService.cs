using Vortex.Application.Common.Fiscal;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.PacEmulator.Contracts;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService : ITreasuryService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IPacTimbradoService _pacService;
    private readonly IPacProviderInfoService? _pacProviderInfo;
    private readonly ILogger<TreasuryService> _logger;
    private readonly IValidator<CreateBankAccountRequest> _createAccountValidator;
    private readonly IValidator<CreateBankMovementRequest> _createMovementValidator;
    private readonly IValidator<ReconcileBankMovementRequest> _reconcileMovementValidator;
    private readonly IValidator<CreatePaymentComplementRequest> _createComplementValidator;

    public TreasuryService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IPacTimbradoService pacService,
        ILogger<TreasuryService> logger,
        IValidator<CreateBankAccountRequest> createAccountValidator,
        IValidator<CreateBankMovementRequest> createMovementValidator,
        IValidator<ReconcileBankMovementRequest> reconcileMovementValidator,
        IValidator<CreatePaymentComplementRequest> createComplementValidator,
        IPacProviderInfoService? pacProviderInfo = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _pacService = pacService ?? throw new ArgumentNullException(nameof(pacService));
        _pacProviderInfo = pacProviderInfo;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createAccountValidator = createAccountValidator ?? throw new ArgumentNullException(nameof(createAccountValidator));
        _createMovementValidator = createMovementValidator ?? throw new ArgumentNullException(nameof(createMovementValidator));
        _reconcileMovementValidator = reconcileMovementValidator ?? throw new ArgumentNullException(nameof(reconcileMovementValidator));
        _createComplementValidator = createComplementValidator ?? throw new ArgumentNullException(nameof(createComplementValidator));
    }

    public async Task<Result<IReadOnlyList<BankAccountSummaryDto>>> GetBankAccountsAsync(
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.BankAccounts
                .Include(a => a.Accounting)
                .AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
            {
                query = query.Where(a => a.CompanyId == companyId.Value);
            }

            var accounts = await query
                .OrderBy(a => a.BankName)
                .ThenBy(a => a.Alias)
                .ToListAsync(cancellationToken);

            var dtos = accounts.Select(MapToAccountSummaryDto).ToList();
            return Result<IReadOnlyList<BankAccountSummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cuentas bancarias.");
            return Result<IReadOnlyList<BankAccountSummaryDto>>.Failure("No fue posible consultar las cuentas bancarias.");
        }
    }

    public async Task<Result<BankAccountDetailDto>> GetBankAccountByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var account = await _context.BankAccounts
                .Include(a => a.Accounting)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

            if (account == null)
            {
                return Result<BankAccountDetailDto>.Failure($"Cuenta bancaria con ID {id} no encontrada.");
            }

            return Result<BankAccountDetailDto>.Success(MapToAccountDetailDto(account));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la cuenta bancaria {Id}.", id);
            return Result<BankAccountDetailDto>.Failure("Error al consultar el detalle de la cuenta bancaria.");
        }
    }

    public async Task<Result<BankAccountDetailDto>> CreateBankAccountAsync(
        CreateBankAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createAccountValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<BankAccountDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var account = new BankAccount(
                id: 0,
                companyId: request.CompanyId,
                bankName: request.BankName.Trim().ToUpperInvariant(),
                accountNumber: request.AccountNumber.Trim(),
                clabe: request.Clabe.Trim(),
                alias: request.Alias.Trim(),
                accountType: request.AccountType.Trim().ToUpperInvariant(),
                currency: request.Currency.Trim().ToUpperInvariant(),
                initialBalance: request.InitialBalance)
            {
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow,
                Accounting = new BankAccountAccounting
                {
                    AccountingAccountCode = request.AccountingAccountCode.Trim(),
                    AllowDirectPayments = true,
                    AllowDriverAdvances = true,
                    AllowSettlementPayments = true
                }
            };

            _context.BankAccounts.Add(account);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Cuenta bancaria {Alias} ({Clabe}) creada con éxito.", account.Alias, account.Clabe);
            return Result<BankAccountDetailDto>.Success(MapToAccountDetailDto(account));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear cuenta bancaria {Alias}.", request.Alias);
            return Result<BankAccountDetailDto>.Failure("No fue posible registrar la cuenta bancaria.");
        }
    }

    public async Task<Result<TreasuryHealthDto>> GetAccountHealthAsync(
        int accountId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var account = await _context.BankAccounts
                .Include(a => a.Movements)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == accountId, cancellationToken);

            if (account == null)
            {
                return Result<TreasuryHealthDto>.Failure($"Cuenta bancaria con ID {accountId} no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<ITreasuryPolicy>(account.CompanyId);
            var health = policy.EvaluateAccountHealth(account, account.Movements);

            var dto = new TreasuryHealthDto(
                IsHealthy: health.IsHealthy,
                UnreconciledAmount: health.UnreconciledAmount,
                PendingMovementsCount: health.PendingMovementsCount,
                Status: health.Status,
                Message: health.Message);

            return Result<TreasuryHealthDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al evaluar salud de tesorería para cuenta {Id}.", accountId);
            return Result<TreasuryHealthDto>.Failure("No fue posible evaluar la salud de la cuenta bancaria.");
        }
    }

    private static BankAccountSummaryDto MapToAccountSummaryDto(BankAccount a) =>
        new(
            Id: a.Id,
            CompanyId: a.CompanyId,
            BankName: a.BankName,
            AccountNumber: a.AccountNumber,
            Clabe: a.Clabe,
            Currency: a.Currency,
            Alias: a.Alias,
            AccountType: a.AccountType,
            CurrentBalance: a.CurrentBalance,
            IsActive: a.IsActive,
            AccountingAccountCode: a.Accounting?.AccountingAccountCode,
            CreatedAtUtc: a.CreatedAtUtc);

    private static BankAccountDetailDto MapToAccountDetailDto(BankAccount a) =>
        new(
            Id: a.Id,
            CompanyId: a.CompanyId,
            BankName: a.BankName,
            AccountNumber: a.AccountNumber,
            Clabe: a.Clabe,
            Currency: a.Currency,
            Alias: a.Alias,
            AccountType: a.AccountType,
            CurrentBalance: a.CurrentBalance,
            IsActive: a.IsActive,
            AccountingAccountCode: a.Accounting?.AccountingAccountCode,
            ComplementaryAccountCode: a.Accounting?.ComplementaryAccountCode,
            FormatCheckNumber: a.Accounting?.FormatCheckNumber ?? "FORMATO-STD",
            AllowDirectPayments: a.Accounting?.AllowDirectPayments ?? true,
            CreatedAtUtc: a.CreatedAtUtc,
            CreatedBy: a.CreatedBy);
}
