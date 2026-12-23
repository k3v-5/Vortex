using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.FleetMaster;

public sealed class FleetCompaniesService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger _logger;
    private readonly IValidator<CreateCompanyRequest> _createCompanyValidator;
    private readonly IValidator<UpdateCompanyRequest> _updateCompanyValidator;

    public FleetCompaniesService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger logger,
        IValidator<CreateCompanyRequest> createCompanyValidator,
        IValidator<UpdateCompanyRequest> updateCompanyValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createCompanyValidator = createCompanyValidator ?? throw new ArgumentNullException(nameof(createCompanyValidator));
        _updateCompanyValidator = updateCompanyValidator ?? throw new ArgumentNullException(nameof(updateCompanyValidator));
    }

    public async Task<Result<IReadOnlyList<CompanySummaryDto>>> GetCompaniesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var companies = await _context.Companies.Include(c => c.TaxProfile).Include(c => c.DigitalCertificate)
                .AsNoTracking().OrderBy(c => c.Id).ToListAsync(cancellationToken);
            var dtos = companies.Select(c => new CompanySummaryDto(
                c.Id, c.BusinessName, c.TradeName, c.Rfc, c.CompanyCode,
                c.TaxProfile?.TaxRegime ?? "601", c.DigitalCertificate?.HasCsdInstalled ?? false,
                c.DigitalCertificate?.DaysUntilCertificateExpiry ?? 0, c.IsActive, c.CreatedAtUtc,
                c.IsDemo, c.EnvironmentType)).ToList();
            return Result<IReadOnlyList<CompanySummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar catálogo de empresas.");
            return Result<IReadOnlyList<CompanySummaryDto>>.Failure($"Error al consultar empresas: {ex.Message}");
        }
    }

    public async Task<Result<CompanyDetailDto>> GetCompanyByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var company = await _context.Companies.Include(c => c.TaxProfile)
                .Include(c => c.DigitalCertificate).Include(c => c.BillingConfig)
                .AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            return company == null
                ? Result<CompanyDetailDto>.Failure($"Empresa con ID {id} no encontrada.")
                : Result<CompanyDetailDto>.Success(MapToCompanyDetailDto(company));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener empresa {CompanyId}.", id);
            return Result<CompanyDetailDto>.Failure($"Error al obtener empresa: {ex.Message}");
        }
    }

    public async Task<Result<CompanyDetailDto>> CreateCompanyAsync(CreateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createCompanyValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<CompanyDetailDto>.Failure($"Validación fallida: {string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))}");

        try
        {
            var existsRfc = await _context.Companies.AnyAsync(c => c.Rfc == request.Rfc.Trim().ToUpperInvariant(), cancellationToken);
            if (existsRfc)
                return Result<CompanyDetailDto>.Failure($"El RFC '{request.Rfc}' ya se encuentra registrado para otra empresa.");

            string envType = NormalizeEnvironmentType(request.EnvironmentType, request.IsDemo);
            var company = new Company
            {
                BusinessName = request.BusinessName.Trim(),
                TradeName = request.TradeName.Trim(),
                Rfc = request.Rfc.Trim().ToUpperInvariant(),
                CompanyCode = request.CompanyCode.Trim().ToUpperInvariant(),
                IsActive = true,
                IsDemo = request.IsDemo || envType.Equals("Demo", StringComparison.OrdinalIgnoreCase),
                EnvironmentType = envType,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM",
                TaxProfile = new CompanyTaxProfile
                {
                    TaxRegime = request.TaxRegime, FiscalStreet = request.FiscalStreet,
                    ExteriorNumber = request.ExteriorNumber, PostalCode = request.PostalCode,
                    Municipality = request.Municipality, State = request.State, Country = "MEX",
                    SctGeneralPermitNumber = request.SctGeneralPermitNumber
                },
                DigitalCertificate = new CompanyDigitalCertificate
                {
                    CertificateNumber = string.Empty,
                    CertificateExpirationDateUtc = request.CertificateExpirationDate,
                    HasCsdInstalled = false
                },
                BillingConfig = new CompanyBillingConfig
                {
                    InvoiceSeries = request.InvoiceSeries, CartaPorteSeries = request.CartaPorteSeries,
                    NextInvoiceFolio = 1, NextCartaPorteFolio = 1,
                    PrimaryContactEmail = request.PrimaryContactEmail,
                    PrimaryContactPhone = request.PrimaryContactPhone
                }
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Empresa {BusinessName} registrada con ID {CompanyId}.", company.BusinessName, company.Id);
            return Result<CompanyDetailDto>.Success(MapToCompanyDetailDto(company));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la empresa {BusinessName}.", request.BusinessName);
            return Result<CompanyDetailDto>.Failure($"Error al registrar empresa: {ex.Message}");
        }
    }

    public async Task<Result<CompanyDetailDto>> UpdateCompanyAsync(int id, UpdateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _updateCompanyValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<CompanyDetailDto>.Failure($"Validación fallida: {string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))}");

        try
        {
            var company = await _context.Companies.Include(c => c.TaxProfile)
                .Include(c => c.DigitalCertificate).Include(c => c.BillingConfig)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (company == null)
                return Result<CompanyDetailDto>.Failure($"Empresa con ID {id} no encontrada.");

            company.BusinessName = request.BusinessName.Trim();
            company.TradeName = request.TradeName.Trim();
            company.IsActive = request.IsActive;
            string envType = NormalizeEnvironmentType(request.EnvironmentType, request.IsDemo);
            company.IsDemo = request.IsDemo || envType.Equals("Demo", StringComparison.OrdinalIgnoreCase);
            company.EnvironmentType = envType;
            company.UpdatedAtUtc = DateTime.UtcNow;
            company.UpdatedBy = !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM";
            if (company.BillingConfig != null)
            {
                company.BillingConfig.PrimaryContactEmail = request.PrimaryContactEmail;
                company.BillingConfig.PrimaryContactPhone = request.PrimaryContactPhone;
            }
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Empresa {BusinessName} (ID {CompanyId}) actualizada.", company.BusinessName, company.Id);
            return Result<CompanyDetailDto>.Success(MapToCompanyDetailDto(company));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la empresa {CompanyId}.", id);
            return Result<CompanyDetailDto>.Failure($"Error al actualizar empresa: {ex.Message}");
        }
    }

    public async Task<Result<CompanyComplianceDto>> ValidateCompanyComplianceAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var company = await _context.Companies.Include(c => c.TaxProfile).Include(c => c.DigitalCertificate)
                .AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId, cancellationToken);
            if (company == null)
                return Result<CompanyComplianceDto>.Failure($"Empresa con ID {companyId} no encontrada.");

            var policy = _policyProvider.GetPolicy<IFleetEnterprisePolicy>(company.Id);
            var res = policy.ValidateCompanyCompliance(company);
            return Result<CompanyComplianceDto>.Success(new CompanyComplianceDto(
                company.Id, company.BusinessName, res.IsCompliant, res.Message, res.Issues));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al evaluar cumplimiento fiscal para empresa {CompanyId}.", companyId);
            return Result<CompanyComplianceDto>.Failure($"Error al evaluar cumplimiento fiscal: {ex.Message}");
        }
    }

    public static CompanyDetailDto MapToCompanyDetailDto(Company company) => new(
        company.Id, company.BusinessName, company.TradeName, company.Rfc, company.CompanyCode, company.IsActive,
        company.TaxProfile != null ? new CompanyTaxProfileDto(
            company.TaxProfile.TaxRegime, company.TaxProfile.FiscalStreet, company.TaxProfile.ExteriorNumber,
            company.TaxProfile.InteriorNumber, company.TaxProfile.Colony, company.TaxProfile.Municipality,
            company.TaxProfile.State, company.TaxProfile.PostalCode, company.TaxProfile.Country,
            company.TaxProfile.ImssEmployerRegistration, company.TaxProfile.CanacarRegistrationNumber,
            company.TaxProfile.SctGeneralPermitNumber) : null,
        company.DigitalCertificate != null ? new CompanyDigitalCertificateDto(
            company.DigitalCertificate.CertificateNumber, company.DigitalCertificate.CertificateExpirationDateUtc,
            company.DigitalCertificate.HasCsdInstalled, company.DigitalCertificate.DaysUntilCertificateExpiry,
            company.DigitalCertificate.IsCertificateValid) : null,
        company.BillingConfig != null ? new CompanyBillingConfigDto(
            company.BillingConfig.InvoiceSeries, company.BillingConfig.CartaPorteSeries,
            company.BillingConfig.NextInvoiceFolio, company.BillingConfig.NextCartaPorteFolio,
            company.BillingConfig.DefaultCurrency, company.BillingConfig.CfdiVersion,
            company.BillingConfig.CartaPorteVersion, company.BillingConfig.PrimaryContactEmail,
            company.BillingConfig.PrimaryContactPhone, company.BillingConfig.TollSystemProvider) : null,
        company.CreatedAtUtc, company.CreatedBy, company.IsDemo, company.EnvironmentType);

    public static string NormalizeEnvironmentType(string? environmentType, bool isDemo)
    {
        if (isDemo || string.Equals(environmentType?.Trim(), "Demo", StringComparison.OrdinalIgnoreCase)) return "Demo";
        if (string.Equals(environmentType?.Trim(), "Sandbox", StringComparison.OrdinalIgnoreCase)) return "Sandbox";
        return "Production";
    }
}
