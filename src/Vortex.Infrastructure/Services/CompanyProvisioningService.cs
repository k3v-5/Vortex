using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Storage;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed partial class CompanyProvisioningService : ICompanyProvisioningService
{
    private const string CsdStorageBucket = "fiscal-csd";

    private readonly VortexDbContext _context;
    private readonly IValidator<ProvisionCompanyRequest> _validator;
    private readonly ITenantContext _tenantContext;
    private readonly IFileStorageService _fileStorage;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CompanyProvisioningService> _logger;

    public CompanyProvisioningService(
        VortexDbContext context,
        IValidator<ProvisionCompanyRequest> validator,
        ITenantContext tenantContext,
        IFileStorageService fileStorage,
        IPasswordHasher passwordHasher,
        IConfiguration configuration,
        ILogger<CompanyProvisioningService> logger)
    {
        _context = context;
        _validator = validator;
        _tenantContext = tenantContext;
        _fileStorage = fileStorage;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    public Task<Result<ValidateCompanyCsdResultDto>> ValidateCsdAsync(
        ValidateCompanyCsdRequest request,
        CancellationToken cancellationToken = default)
    {
        var bundleResult = CsdCryptoHelper.ValidateCsdBundle(
            request.Rfc,
            request.CerBase64,
            request.KeyBase64,
            request.Password);

        if (bundleResult.IsFailure)
        {
            return Task.FromResult(Result<ValidateCompanyCsdResultDto>.Failure(
                bundleResult.Error ?? "Error al validar el Certificado de Sello Digital.",
                "CSD_VALIDATION_FAILED"));
        }

        return Task.FromResult(Result<ValidateCompanyCsdResultDto>.Success(bundleResult.Value!.Summary));
    }

    public async Task<Result<CompanyProvisioningResultDto>> ProvisionCompanyAsync(
        ProvisionCompanyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            string errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CompanyProvisioningResultDto>.Failure($"Validación fallida: {errors}", "VALIDATION_ERROR");
        }

        string normalizedRfc = request.Rfc.Trim().ToUpperInvariant();
        string normalizedCode = request.CompanyCode.Trim().ToUpperInvariant();

        if (await _context.Companies.IgnoreQueryFilters().AnyAsync(c => !c.IsDeleted && c.Rfc == normalizedRfc, cancellationToken))
        {
            return Result<CompanyProvisioningResultDto>.Failure(
                $"El RFC '{normalizedRfc}' ya se encuentra registrado para otra empresa.",
                "DUPLICATE_RFC");
        }

        if (await _context.Companies.IgnoreQueryFilters().AnyAsync(c => !c.IsDeleted && c.CompanyCode == normalizedCode, cancellationToken))
        {
            return Result<CompanyProvisioningResultDto>.Failure(
                $"El código interno '{normalizedCode}' ya está asignado a otra empresa.",
                "DUPLICATE_COMPANY_CODE");
        }

        ValidatedCsdBundle? validatedCsd = null;
        if (!string.IsNullOrWhiteSpace(request.CerBase64))
        {
            var csdRes = CsdCryptoHelper.ValidateCsdBundle(
                normalizedRfc,
                request.CerBase64!,
                request.KeyBase64!,
                request.CsdPassword!);

            if (csdRes.IsFailure)
            {
                return Result<CompanyProvisioningResultDto>.Failure(
                    csdRes.Error ?? "Certificado CSD inválido.",
                    "CSD_VALIDATION_FAILED");
            }

            validatedCsd = csdRes.Value;
        }

        var adminCheck = await ValidateInitialAdminPreconditionsAsync(request.InitialAdmin, cancellationToken);
        if (adminCheck.IsFailure)
        {
            return Result<CompanyProvisioningResultDto>.Failure(adminCheck.Error!, adminCheck.ErrorCode ?? "ADMIN_INVALID");
        }

        string actor = !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM";
        string envType = FleetMasterService.NormalizeEnvironmentType(request.EnvironmentType, request.IsDemo);
        bool isDemo = request.IsDemo || envType.Equals("Demo", StringComparison.OrdinalIgnoreCase);
        string profile = NormalizeOperationalProfile(request.OperationalProfile);

        IDbContextTransaction? tx = !_context.Database.IsInMemory()
            ? await _context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        try
        {
            var company = CreateCompanyEntity(request, normalizedRfc, normalizedCode, isDemo, envType, actor);
            _context.Companies.Add(company);
            await _context.SaveChangesAsync(cancellationToken);

            var steps = new List<CompanyProvisioningStepSummaryDto>
            {
                new("FISCAL_IDENTITY", "Identidad Fiscal y Entorno", true,
                    $"Empresa ID {company.Id} ({company.CompanyCode} · {company.EnvironmentType}) creada.")
            };

            string? csdSerial = null;
            if (validatedCsd != null)
            {
                await InstallValidatedCsdAsync(company, validatedCsd, request.CsdPassword!, actor, cancellationToken);
                csdSerial = validatedCsd.Summary.SerialNumber;
                steps.Add(new("CSD_CERTIFICATE", "Certificado de Sello Digital (CSD)", true,
                    $"CSD {csdSerial} cargado en almacenamiento seguro y vigente hasta {validatedCsd.Summary.ValidToUtc:yyyy-MM-dd}."));
            }
            else
            {
                steps.Add(new("CSD_CERTIFICATE", "Certificado de Sello Digital (CSD)", false,
                    "Alta sin CSD instalado (HasCsdInstalled = false). Cargar .cer/.key antes de timbrar CFDI."));
            }

            var stepOutcome = await ExecutePostCompanyCreationStepsAsync(
                company.Id, request, profile, adminCheck.Value, actor, steps, cancellationToken);

            if (!stepOutcome.SmokeOk)
            {
                if (tx != null) await tx.RollbackAsync(cancellationToken);
                return Result<CompanyProvisioningResultDto>.Failure(
                    "Falló la verificación integral (smoke test) posterior al aprovisionamiento; transacción revertida.",
                    "PROVISIONING_SMOKE_TEST_FAILED");
            }

            if (tx != null) await tx.CommitAsync(cancellationToken);

            var resultDto = new CompanyProvisioningResultDto(
                Company: FleetMasterService.MapToCompanyDetailDto(company),
                CsdInstalled: csdSerial != null,
                CsdSerialNumber: csdSerial,
                OperationalProfile: profile,
                RulesCreatedCount: stepOutcome.RulesCount,
                CatalogsSeeded: request.SeedOperationalCatalogs,
                AdminUserId: stepOutcome.AdminUserId,
                AdminUsername: stepOutcome.AdminUsername,
                SmokeTestPassed: true,
                Steps: steps);

            _logger.LogInformation(
                "Empresa {CompanyId} ({Rfc}, {Env}) provisionada. CSD={HasCsd}, Perfil={Profile}, Admin={Admin}.",
                company.Id, company.Rfc, company.EnvironmentType, csdSerial != null, profile, stepOutcome.AdminUsername ?? "N/A");

            return Result<CompanyProvisioningResultDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            if (tx != null) await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error durante aprovisionamiento transaccional de empresa RFC {Rfc}.", normalizedRfc);
            return Result<CompanyProvisioningResultDto>.Failure($"Error al provisionar empresa: {ex.Message}", "PROVISIONING_ERROR");
        }
        finally
        {
            if (tx != null) await tx.DisposeAsync();
        }
    }
}
