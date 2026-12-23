using Vortex.Application.Features.Credit.DTOs;
using Vortex.Application.Features.Credit.Services;
using Vortex.Application.Features.Credit.Validators;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CustomerCreditService : ICustomerCreditService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly CreateCustomerValidator _createCustomerValidator;
    private readonly UpdateCreditProfileValidator _updateCreditProfileValidator;
    private readonly ApplyCustomerPaymentValidator _applyCustomerPaymentValidator;

    public CustomerCreditService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _createCustomerValidator = new CreateCustomerValidator();
        _updateCreditProfileValidator = new UpdateCreditProfileValidator();
        _applyCustomerPaymentValidator = new ApplyCustomerPaymentValidator();
    }

    public async Task<Result<IReadOnlyList<CustomerDto>>> GetCustomersAsync(
        int companyId,
        string? search = null,
        bool? onlyBlocked = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Customers
            .Include(c => c.CreditProfile)
            .Include(c => c.TaxProfile)
            .Where(c => c.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(c =>
                c.CustomerCode.ToLower().Contains(s) ||
                c.LegalName.ToLower().Contains(s) ||
                c.TradeName.ToLower().Contains(s) ||
                (c.TaxProfile != null && c.TaxProfile.Rfc.ToLower().Contains(s)));
        }

        if (onlyBlocked == true)
        {
            query = query.Where(c => c.CreditProfile != null && c.CreditProfile.IsCreditBlocked);
        }

        var customers = await query
            .OrderBy(c => c.LegalName)
            .ToListAsync(cancellationToken);

        var dtos = customers.Select(MapToDto).ToList();
        return Result<IReadOnlyList<CustomerDto>>.Success(dtos);
    }

    public async Task<Result<CustomerDto>> GetCustomerByIdAsync(
        int companyId,
        int customerId,
        CancellationToken cancellationToken = default)
    {
        var customer = await _dbContext.Customers
            .Include(c => c.CreditProfile)
            .Include(c => c.TaxProfile)
            .FirstOrDefaultAsync(c => c.Id == customerId && c.CompanyId == companyId, cancellationToken);

        if (customer == null)
        {
            return Result<CustomerDto>.Failure($"No se encontró el cliente con ID {customerId} para la empresa {companyId}.");
        }

        return Result<CustomerDto>.Success(MapToDto(customer));
    }

    public async Task<Result<CustomerDto>> CreateCustomerAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createCustomerValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CustomerDto>.Failure(errors);
        }

        var exists = await _dbContext.Customers
            .AnyAsync(c => c.CompanyId == request.CompanyId && c.CustomerCode == request.CustomerCode, cancellationToken);

        if (exists)
        {
            return Result<CustomerDto>.Failure($"Ya existe un cliente con el código {request.CustomerCode} en esta empresa.");
        }

        var customer = new Customer(
            0,
            request.CompanyId,
            request.CustomerCode,
            request.LegalName,
            request.TradeName,
            request.ContactEmail,
            request.ContactPhone,
            request.CustomerType);

        var creditProfile = new CustomerCreditProfile(
            0,
            0,
            request.CreditLimit,
            request.CreditDays);

        var taxProfile = new CustomerTaxProfile(
            0,
            0,
            request.Rfc,
            request.FiscalRegime,
            request.FiscalPostalCode,
            request.DefaultCfdiUsage,
            request.StreetAddress,
            request.City,
            request.State,
            request.Country);

        customer.CreditProfile = creditProfile;
        customer.TaxProfile = taxProfile;

        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CustomerDto>.Success(MapToDto(customer));
    }

    public async Task<Result<CustomerCreditProfileDto>> UpdateCreditProfileAsync(
        int customerId,
        UpdateCreditProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _updateCreditProfileValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CustomerCreditProfileDto>.Failure(errors);
        }

        var profile = await _dbContext.CustomerCreditProfiles
            .FirstOrDefaultAsync(p => p.CustomerId == customerId, cancellationToken);

        if (profile == null)
        {
            return Result<CustomerCreditProfileDto>.Failure($"No se encontró perfil de crédito para el cliente con ID {customerId}.");
        }

        profile.CreditLimit = request.CreditLimit;
        profile.CreditDays = request.CreditDays;
        profile.AllowGraceDays = request.AllowGraceDays;
        profile.RequiresCollectionReceipt = request.RequiresCollectionReceipt;
        profile.Notes = request.Notes;
        profile.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CustomerCreditProfileDto>.Success(MapToCreditDto(profile));
    }

    public async Task<Result<CustomerCreditProfileDto>> ToggleCreditBlockAsync(
        int customerId,
        ToggleCreditBlockRequest request,
        CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.CustomerCreditProfiles
            .FirstOrDefaultAsync(p => p.CustomerId == customerId, cancellationToken);

        if (profile == null)
        {
            return Result<CustomerCreditProfileDto>.Failure($"No se encontró perfil de crédito para el cliente con ID {customerId}.");
        }

        profile.IsCreditBlocked = request.IsBlocked;
        profile.CreditBlockReason = request.IsBlocked ? request.Reason : null;
        profile.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CustomerCreditProfileDto>.Success(MapToCreditDto(profile));
    }

    public async Task<Result<CreditAvailabilityCheck>> ValidateCreditForOrderAsync(
        int companyId,
        int customerId,
        decimal orderAmount,
        CancellationToken cancellationToken = default)
    {
        var customer = await _dbContext.Customers
            .Include(c => c.CreditProfile)
            .Include(c => c.TaxProfile)
            .FirstOrDefaultAsync(c => c.Id == customerId && c.CompanyId == companyId, cancellationToken);

        if (customer == null)
        {
            return Result<CreditAvailabilityCheck>.Failure($"No se encontró el cliente con ID {customerId}.");
        }

        var invoices = await _dbContext.Invoices
            .Include(i => i.Totals)
            .Where(i => i.CompanyId == companyId && i.ClientId == customerId && i.Status == "TIMBRADO")
            .ToListAsync(cancellationToken);

        var policy = _policyProvider.GetPolicy<ICustomerCreditPolicy>(companyId);
        var check = policy.ValidateCreditAvailability(customer, orderAmount, invoices);

        return Result<CreditAvailabilityCheck>.Success(check);
    }

    private static CustomerDto MapToDto(Customer c)
    {
        var creditDto = c.CreditProfile != null ? MapToCreditDto(c.CreditProfile) : null;
        var taxDto = c.TaxProfile != null ? new CustomerTaxProfileDto(
            c.TaxProfile.Id,
            c.TaxProfile.CustomerId,
            c.TaxProfile.Rfc,
            c.TaxProfile.FiscalRegime,
            c.TaxProfile.FiscalPostalCode,
            c.TaxProfile.DefaultCfdiUsage,
            c.TaxProfile.StreetAddress,
            c.TaxProfile.City,
            c.TaxProfile.State,
            c.TaxProfile.Country) : null;

        return new CustomerDto(
            c.Id,
            c.CompanyId,
            c.CustomerCode,
            c.LegalName,
            c.TradeName,
            c.ContactEmail,
            c.ContactPhone,
            c.CustomerType,
            c.IsActive,
            creditDto,
            taxDto);
    }

    private static CustomerCreditProfileDto MapToCreditDto(CustomerCreditProfile cp)
    {
        return new CustomerCreditProfileDto(
            cp.Id,
            cp.CustomerId,
            cp.CreditLimit,
            cp.CreditDays,
            cp.CurrentBalance,
            cp.AvailableCredit,
            cp.IsCreditBlocked,
            cp.CreditBlockReason,
            cp.AllowGraceDays,
            cp.RequiresCollectionReceipt,
            cp.Notes);
    }
}
