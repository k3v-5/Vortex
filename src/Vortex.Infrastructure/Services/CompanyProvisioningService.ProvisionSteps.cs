using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data.Seeders;

namespace Vortex.Infrastructure.Services;

public sealed partial class CompanyProvisioningService
{
    private async Task<(int RulesCount, int? AdminUserId, string? AdminUsername, bool SmokeOk)> ExecutePostCompanyCreationStepsAsync(
        int companyId,
        ProvisionCompanyRequest request,
        string profile,
        SystemUser? existingAdmin,
        string actor,
        List<CompanyProvisioningStepSummaryDto> steps,
        CancellationToken ct)
    {
        int rulesCount = await SeedCompanyRulesAsync(companyId, profile, request.CustomRules, actor, ct);
        steps.Add(new("TENANT_RULES", "Perfil Operativo y Reglas", true,
            $"Perfil '{profile}' y {rulesCount} regla(s) registradas en Master.TenantBusinessRules."));

        if (request.SeedOperationalCatalogs)
        {
            await EnsureBaseStatusCatalogAsync(ct);
            await ServiceCatalogStartupSeeder.SeedAllAsync(_context, companyId, ct);
        }
        steps.Add(new("OPERATIONAL_CATALOGS", "Catálogos Operativos Base", request.SeedOperationalCatalogs,
            request.SeedOperationalCatalogs
                ? $"22 módulos de catálogos iniciales provisionados para empresa {companyId}."
                : "Sembrado inicial omitido por configuración del solicitante."));

        var (adminUserId, adminUsername) = await ProvisionInitialAdminAccessAsync(
            companyId, request.InitialAdmin, existingAdmin, actor, ct);
        steps.Add(new("RBAC_ADMIN", "Administrador y Permisos RBAC", adminUserId.HasValue,
            adminUserId.HasValue
                ? $"Usuario '{adminUsername}' vinculado con rol '{request.InitialAdmin!.RoleCode.Trim().ToUpperInvariant()}'."
                : "Sin usuario administrador inicial asignado en el alta."));

        bool smokeOk = await RunProvisioningSmokeTestAsync(companyId, request.SeedOperationalCatalogs, adminUserId, ct);
        return (rulesCount, adminUserId, adminUsername, smokeOk);
    }

    private async Task<Result<SystemUser?>> ValidateInitialAdminPreconditionsAsync(
        ProvisionCompanyAdminRequest? adminReq,
        CancellationToken ct)
    {
        if (adminReq == null)
            return Result<SystemUser?>.Success(null);

        if (adminReq.CreateNewUser)
        {
            string username = adminReq.Username!.Trim().ToLowerInvariant();
            string email = adminReq.Email!.Trim().ToLowerInvariant();
            bool userExists = await _context.SystemUsers.IgnoreQueryFilters()
                .AnyAsync(u => !u.IsDeleted && (u.Username.ToLower() == username || u.Email.ToLower() == email), ct);

            if (userExists)
            {
                return Result<SystemUser?>.Failure(
                    $"El usuario '{adminReq.Username}' o correo '{adminReq.Email}' ya existe en el sistema.",
                    "ADMIN_USER_EXISTS");
            }
            return Result<SystemUser?>.Success(null);
        }

        var existing = await _context.SystemUsers.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == adminReq.ExistingUserId && !u.IsDeleted && u.IsActive, ct);

        return existing == null
            ? Result<SystemUser?>.Failure($"No se encontró el usuario activo con ID {adminReq.ExistingUserId}.", "ADMIN_USER_NOT_FOUND")
            : Result<SystemUser?>.Success(existing);
    }

    private static Company CreateCompanyEntity(
        ProvisionCompanyRequest request,
        string normalizedRfc,
        string normalizedCode,
        bool isDemo,
        string envType,
        string actor) => new()
    {
        BusinessName = request.BusinessName.Trim(),
        TradeName = request.TradeName.Trim(),
        Rfc = normalizedRfc,
        CompanyCode = normalizedCode,
        IsActive = true,
        IsDemo = isDemo,
        EnvironmentType = envType,
        CreatedAtUtc = DateTime.UtcNow,
        CreatedBy = actor,
        TaxProfile = new CompanyTaxProfile
        {
            TaxRegime = request.TaxRegime.Trim(),
            FiscalStreet = request.FiscalStreet.Trim(),
            ExteriorNumber = request.ExteriorNumber.Trim(),
            InteriorNumber = request.InteriorNumber?.Trim(),
            Colony = request.Colony.Trim(),
            Municipality = request.Municipality.Trim(),
            State = request.State.Trim(),
            PostalCode = string.IsNullOrWhiteSpace(request.PostalCode) ? "64000" : request.PostalCode.Trim(),
            Country = "MEX",
            SctGeneralPermitNumber = request.SctGeneralPermitNumber?.Trim()
        },
        DigitalCertificate = new CompanyDigitalCertificate
        {
            CertificateNumber = string.Empty,
            HasCsdInstalled = false
        },
        BillingConfig = new CompanyBillingConfig
        {
            InvoiceSeries = string.IsNullOrWhiteSpace(request.InvoiceSeries) ? "A" : request.InvoiceSeries.Trim().ToUpperInvariant(),
            CartaPorteSeries = string.IsNullOrWhiteSpace(request.CartaPorteSeries) ? "CP" : request.CartaPorteSeries.Trim().ToUpperInvariant(),
            NextInvoiceFolio = 1,
            NextCartaPorteFolio = 1,
            PrimaryContactEmail = request.PrimaryContactEmail.Trim(),
            PrimaryContactPhone = request.PrimaryContactPhone.Trim()
        }
    };

    private async Task InstallValidatedCsdAsync(
        Company company,
        ValidatedCsdBundle csd,
        string csdPassword,
        string actor,
        CancellationToken ct)
    {
        string serial = csd.Summary.SerialNumber;
        using (var cerStream = new MemoryStream(csd.CerBytes, writable: false))
        {
            await _fileStorage.UploadAsync(
                CsdStorageBucket,
                $"companies/{company.Id}/csd/{serial}.cer",
                cerStream,
                "application/pkix-cert",
                new Dictionary<string, string> { ["company-id"] = company.Id.ToString(), ["serial"] = serial },
                ct);
        }

        using (var keyStream = new MemoryStream(csd.KeyBytes, writable: false))
        {
            await _fileStorage.UploadAsync(
                CsdStorageBucket,
                $"companies/{company.Id}/csd/{serial}.key",
                keyStream,
                "application/pkcs8",
                new Dictionary<string, string> { ["company-id"] = company.Id.ToString(), ["serial"] = serial },
                ct);
        }

        string masterKey = _configuration["Security:CsdEncryptionKey"]
            ?? _configuration["Jwt:SecretKey"]
            ?? "vortex-local-csd-encryption-key";

        company.DigitalCertificate!.CertificateNumber = serial;
        company.DigitalCertificate.CertificateExpirationDateUtc = csd.Summary.ValidToUtc;
        company.DigitalCertificate.HasCsdInstalled = true;
        company.DigitalCertificate.CsdPasswordEncrypted = CsdCryptoHelper.EncryptSecret(csdPassword, masterKey);
        company.UpdatedAtUtc = DateTime.UtcNow;
        company.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);
    }

    private async Task<int> SeedCompanyRulesAsync(
        int companyId,
        string profile,
        IReadOnlyList<ProvisionCustomRuleDto>? customRules,
        string actor,
        CancellationToken ct)
    {
        var rulesToAdd = new List<TenantBusinessRule>
        {
            new(companyId, "Tenant.OperationalProfile", profile, true, actor)
        };

        if (customRules != null)
        {
            var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Tenant.OperationalProfile" };
            foreach (var r in customRules)
            {
                if (string.IsNullOrWhiteSpace(r.RuleKey) || !seenKeys.Add(r.RuleKey.Trim()))
                    continue;

                rulesToAdd.Add(new TenantBusinessRule(companyId, r.RuleKey.Trim(), r.RuleValue?.Trim(), r.IsActive, actor));
            }
        }

        _context.TenantBusinessRules.AddRange(rulesToAdd);
        await _context.SaveChangesAsync(ct);
        return rulesToAdd.Count;
    }

    private async Task EnsureBaseStatusCatalogAsync(CancellationToken ct)
    {
        if (!await _context.StatusCatalog.IgnoreQueryFilters().AnyAsync(ct))
        {
            _context.StatusCatalog.Add(new StatusCatalogEntry(
                (int)CanonicalStatus.Active,
                "ACTIVE",
                "Global",
                "Activo",
                "COMPANY_PROVISIONER"));
            await _context.SaveChangesAsync(ct);
        }
    }

    private async Task<(int? AdminUserId, string? AdminUsername)> ProvisionInitialAdminAccessAsync(
        int companyId,
        ProvisionCompanyAdminRequest? adminReq,
        SystemUser? existingUser,
        string actor,
        CancellationToken ct)
    {
        if (adminReq == null)
            return (null, null);

        SystemUser adminUser;
        if (adminReq.CreateNewUser)
        {
            string passwordHash = _passwordHasher.HashPassword(adminReq.Password!);
            adminUser = new SystemUser(
                0,
                adminReq.Username!.Trim(),
                adminReq.Email!.Trim(),
                adminReq.FullName!.Trim(),
                passwordHash,
                companyId,
                isSuperAdmin: false,
                isActive: true)
            {
                CreatedBy = actor
            };
            _context.SystemUsers.Add(adminUser);
            await _context.SaveChangesAsync(ct);
        }
        else
        {
            adminUser = existingUser!;
        }

        bool hasCompanyAccess = await _context.UserCompanyAccesses.IgnoreQueryFilters()
            .AnyAsync(a => a.UserId == adminUser.Id && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (!hasCompanyAccess)
        {
            _context.UserCompanyAccesses.Add(new UserCompanyAccess(0, adminUser.Id, companyId, true) { CreatedBy = actor });
        }

        string roleCode = string.IsNullOrWhiteSpace(adminReq.RoleCode)
            ? "SECURITY_ADMIN"
            : adminReq.RoleCode.Trim().ToUpperInvariant();

        var role = await _context.SecurityRoles.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Code == roleCode && !r.IsDeleted, ct);
        if (role == null)
        {
            role = new SecurityRole(0, roleCode, roleCode, roleCode, "Rol asignado en alta de empresa")
            {
                CreatedBy = actor
            };
            _context.SecurityRoles.Add(role);
            await _context.SaveChangesAsync(ct);
        }

        bool hasRoleAssignment = await _context.UserRoleAssignments.IgnoreQueryFilters()
            .AnyAsync(r => r.UserId == adminUser.Id && r.RoleId == role.Id && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (!hasRoleAssignment)
        {
            _context.UserRoleAssignments.Add(new UserRoleAssignment(0, adminUser.Id, role.Id, companyId) { CreatedBy = actor });
        }

        await _context.SaveChangesAsync(ct);
        return (adminUser.Id, adminUser.Username);
    }

    private async Task<bool> RunProvisioningSmokeTestAsync(
        int companyId,
        bool catalogsSeeded,
        int? adminUserId,
        CancellationToken ct)
    {
        bool companyExists = await _context.Companies.IgnoreQueryFilters()
            .AnyAsync(c => c.Id == companyId && !c.IsDeleted && c.IsActive, ct);

        bool ruleExists = await _context.TenantBusinessRules.IgnoreQueryFilters()
            .AnyAsync(r => r.CompanyId == companyId && r.RuleKey == "Tenant.OperationalProfile" && r.IsActive && !r.IsDeleted, ct);

        bool catalogsOk = !catalogsSeeded || await _context.BankingInstitutions.IgnoreQueryFilters()
            .AnyAsync(b => b.CompanyId == companyId && !b.IsDeleted, ct);

        bool rbacOk = !adminUserId.HasValue || await _context.UserCompanyAccesses.IgnoreQueryFilters()
            .AnyAsync(a => a.UserId == adminUserId.Value && a.CompanyId == companyId && a.IsActive && !a.IsDeleted, ct);

        return companyExists && ruleExists && catalogsOk && rbacOk;
    }

    private static string NormalizeOperationalProfile(string? profile)
    {
        string p = (profile ?? "STANDARD").Trim().ToUpperInvariant();
        return p is "STRICT" or "SPECIALIZED" or "CUSTOM" ? p : "STANDARD";
    }
}
