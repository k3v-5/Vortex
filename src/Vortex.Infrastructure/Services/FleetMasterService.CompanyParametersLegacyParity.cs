using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    private static readonly Regex LegacyBackupEmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly string[] CanonicalDepartmentRoles =
        ["LEGAL", "COBRO", "VENTA", "TECNICO"];

    public async Task<Result<CompanyParametersLegacyDto>> GetCompanyParametersLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CompanyParametersLegacyDto>.Failure("Empresa requerida.");

        var company = await _context.Companies
            .Include(c => c.TaxProfile)
            .Include(c => c.DigitalCertificate)
            .Include(c => c.BillingConfig)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);

        if (company == null)
            return Result<CompanyParametersLegacyDto>.Failure("La empresa solicitada no existe.");

        var profile = await _context.CompanyOperationalParameterProfiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && !p.IsDeleted, ct);

        var contacts = await _context.CompanyDepartmentContactRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .ToListAsync(ct);

        return Result<CompanyParametersLegacyDto>.Success(
            MapCompanyParametersLegacyDto(company, profile, contacts));
    }

    public async Task<Result<(string Message, CompanyParametersLegacyDto Data)>> SaveCompanyParametersLegacyAsync(
        SaveCompanyParametersLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<(string Message, CompanyParametersLegacyDto Data)>.Failure("Empresa requerida.");

        if (!string.IsNullOrWhiteSpace(request.BackupEmail) &&
            !LegacyBackupEmailRegex.IsMatch(request.BackupEmail.Trim()))
        {
            return Result<(string Message, CompanyParametersLegacyDto Data)>.Failure(
                "El correo de respaldo no tiene un formato válido.");
        }

        var company = await _context.Companies
            .Include(c => c.TaxProfile)
            .Include(c => c.DigitalCertificate)
            .Include(c => c.BillingConfig)
            .FirstOrDefaultAsync(c => c.Id == request.CompanyId && !c.IsDeleted, ct);

        if (company == null)
            return Result<(string Message, CompanyParametersLegacyDto Data)>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        if (string.IsNullOrWhiteSpace(request.BusinessName) || string.IsNullOrWhiteSpace(request.Rfc))
            return Result<(string Message, CompanyParametersLegacyDto Data)>.Failure(
                "La razón social y RFC son requeridos.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        company.BusinessName = request.BusinessName.Trim();
        company.TradeName = string.IsNullOrWhiteSpace(request.TradeName) ? company.BusinessName : request.TradeName.Trim();
        company.Rfc = request.Rfc.Trim().ToUpperInvariant();
        company.UpdatedBy = actor;
        company.UpdatedAtUtc = now;

        UpsertCompanyTaxProfileLegacy(company, request);
        UpsertCompanyBillingConfigLegacy(company, request);
        var profile = await UpsertCompanyParameterProfileLegacyAsync(request, actor, now, ct);
        var contacts = await UpsertCompanyContactsLegacyAsync(request, actor, now, ct);

        await _context.SaveChangesAsync(ct);

        var dto = MapCompanyParametersLegacyDto(company, profile, contacts);
        return Result<(string Message, CompanyParametersLegacyDto Data)>.Success(
            ($"El registro {request.CompanyId} fue actualizado!.", dto));
    }

    public async Task<Result<CompanyCertificateValidationLegacyDto>> ValidateAndSaveCompanyCertificateLegacyAsync(
        ValidateCompanyCertificateLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<CompanyCertificateValidationLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.CerBase64) || string.IsNullOrWhiteSpace(request.KeyBase64))
            return Result<CompanyCertificateValidationLegacyDto>.Failure(
                "Debe seleccionar un archivo para poder procesar, por favor seleccione un archivo e intentelo de nuevo.");

        byte[] cerBytes;
        byte[] keyBytes;
        try
        {
            cerBytes = Convert.FromBase64String(request.CerBase64.Trim());
            keyBytes = Convert.FromBase64String(request.KeyBase64.Trim());
        }
        catch (FormatException)
        {
            return Result<CompanyCertificateValidationLegacyDto>.Failure(
                "El formato codificado del certificado (.cer/.key) es inválido.");
        }

        if (cerBytes.Length == 0 || keyBytes.Length == 0)
            return Result<CompanyCertificateValidationLegacyDto>.Failure(
                "Debe seleccionar un archivo para poder procesar, por favor seleccione un archivo e intentelo de nuevo.");

        X509Certificate2 cert;
        try
        {
#pragma warning disable SYSLIB0057
            cert = new X509Certificate2(cerBytes);
#pragma warning restore SYSLIB0057
        }
        catch (CryptographicException ex)
        {
            return Result<CompanyCertificateValidationLegacyDto>.Failure(
                $"No fue posible leer el certificado (.cer): {ex.Message}");
        }

        using (cert)
        {
            var company = await _context.Companies
                .Include(c => c.DigitalCertificate)
                .FirstOrDefaultAsync(c => c.Id == request.CompanyId && !c.IsDeleted, ct);

            if (company == null)
                return Result<CompanyCertificateValidationLegacyDto>.Failure(
                    "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            var serial = cert.SerialNumber;
            var validFromUtc = cert.NotBefore.ToUniversalTime();
            var validToUtc = cert.NotAfter.ToUniversalTime();
            var isValid = validToUtc > DateTime.UtcNow;

            if (company.DigitalCertificate == null)
            {
                company.DigitalCertificate = new CompanyDigitalCertificate
                {
                    CompanyId = company.Id
                };
            }

            company.DigitalCertificate.CertificateNumber = serial;
            company.DigitalCertificate.CertificateExpirationDateUtc = validToUtc;
            company.DigitalCertificate.HasCsdInstalled = true;
            company.DigitalCertificate.CsdPasswordEncrypted = !string.IsNullOrWhiteSpace(request.KeyPassword)
                ? Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(request.KeyPassword)))
                : company.DigitalCertificate.CsdPasswordEncrypted;

            company.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
            company.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            return Result<CompanyCertificateValidationLegacyDto>.Success(
                new CompanyCertificateValidationLegacyDto(
                    company.Id,
                    serial,
                    cert.Subject,
                    validFromUtc,
                    validToUtc,
                    isValid,
                    $"Certificado {serial} validado y registrado correctamente."));
        }
    }

    private static void UpsertCompanyTaxProfileLegacy(Company company, SaveCompanyParametersLegacyRequest req)
    {
        company.TaxProfile ??= new CompanyTaxProfile { CompanyId = company.Id };
        company.TaxProfile.FiscalStreet = req.FiscalStreet?.Trim() ?? string.Empty;
        company.TaxProfile.ExteriorNumber = req.ExteriorNumber?.Trim() ?? string.Empty;
        company.TaxProfile.InteriorNumber = req.InteriorNumber?.Trim();
        company.TaxProfile.Colony = req.Colony?.Trim() ?? string.Empty;
        company.TaxProfile.Municipality = req.Municipality?.Trim() ?? string.Empty;
        company.TaxProfile.State = req.State?.Trim() ?? string.Empty;
        company.TaxProfile.Country = string.IsNullOrWhiteSpace(req.Country) ? "MEX" : req.Country.Trim();
        company.TaxProfile.PostalCode = string.IsNullOrWhiteSpace(req.PostalCode) ? "64000" : req.PostalCode.Trim();
        company.TaxProfile.TaxRegime = string.IsNullOrWhiteSpace(req.TaxRegime) ? "601" : req.TaxRegime.Trim();
    }

    private static void UpsertCompanyBillingConfigLegacy(Company company, SaveCompanyParametersLegacyRequest req)
    {
        company.BillingConfig ??= new CompanyBillingConfig { CompanyId = company.Id };
        company.BillingConfig.PrimaryContactPhone = req.PrimaryPhone?.Trim() ?? string.Empty;
        company.BillingConfig.PrimaryContactEmail = req.PrimaryEmail?.Trim() ?? string.Empty;
        company.BillingConfig.DefaultCurrency = string.IsNullOrWhiteSpace(req.DefaultCurrency)
            ? "MXN"
            : req.DefaultCurrency.Trim().ToUpperInvariant();
    }

    private async Task<CompanyOperationalParameterProfile> UpsertCompanyParameterProfileLegacyAsync(
        SaveCompanyParametersLegacyRequest req,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        var profile = await _context.CompanyOperationalParameterProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == req.CompanyId && !p.IsDeleted, ct);

        if (profile == null)
        {
            profile = new CompanyOperationalParameterProfile
            {
                CompanyId = req.CompanyId,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            await _context.CompanyOperationalParameterProfiles.AddAsync(profile, ct);
        }

        profile.LegalRepresentative = req.LegalRepresentative?.Trim() ?? string.Empty;
        profile.WebsiteUrl = req.WebsiteUrl?.Trim() ?? string.Empty;
        profile.BackupEmail = req.BackupEmail?.Trim() ?? string.Empty;
        profile.Slogan = req.Slogan?.Trim() ?? string.Empty;
        profile.SettlementPolicyNote = req.SettlementPolicyNote?.Trim() ?? string.Empty;
        profile.EnableNotifications = req.EnableNotifications;
        profile.NotificationContact1 = req.NotificationContact1?.Trim() ?? string.Empty;
        profile.NotificationContact2 = req.NotificationContact2?.Trim() ?? string.Empty;
        profile.NotificationContact3 = req.NotificationContact3?.Trim() ?? string.Empty;
        profile.StampOnePesoMode = req.StampOnePesoMode;
        profile.TaxPercentage = req.TaxPercentage;
        profile.InternalAccountCode = req.InternalAccountCode?.Trim() ?? string.Empty;
        profile.IsSuspended = req.IsSuspended;
        profile.DefaultCurrency = string.IsNullOrWhiteSpace(req.DefaultCurrency)
            ? "MXN"
            : req.DefaultCurrency.Trim().ToUpperInvariant();
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = now;

        return profile;
    }

    private async Task<List<CompanyDepartmentContactRecord>> UpsertCompanyContactsLegacyAsync(
        SaveCompanyParametersLegacyRequest req,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        var existing = await _context.CompanyDepartmentContactRecords
            .IgnoreQueryFilters()
            .Where(c => c.CompanyId == req.CompanyId && !c.IsDeleted)
            .ToListAsync(ct);

        foreach (var item in req.DepartmentContacts ?? [])
        {
            var role = (item.ContactRole ?? string.Empty).Trim().ToUpperInvariant();
            if (!CanonicalDepartmentRoles.Contains(role))
                continue;

            var row = existing.FirstOrDefault(e => e.ContactRole == role);
            if (row == null)
            {
                row = new CompanyDepartmentContactRecord
                {
                    CompanyId = req.CompanyId,
                    ContactRole = role,
                    CreatedBy = actor,
                    CreatedAtUtc = now
                };
                await _context.CompanyDepartmentContactRecords.AddAsync(row, ct);
                existing.Add(row);
            }

            row.ContactName = item.ContactName?.Trim() ?? string.Empty;
            row.Email1 = item.Email1?.Trim() ?? string.Empty;
            row.Email2 = item.Email2?.Trim() ?? string.Empty;
            row.Phone1 = item.Phone1?.Trim() ?? string.Empty;
            row.Phone2 = item.Phone2?.Trim() ?? string.Empty;
            row.Nextel = item.Nextel?.Trim() ?? string.Empty;
            row.UpdatedBy = actor;
            row.UpdatedAtUtc = now;
        }

        return existing;
    }

    private static CompanyParametersLegacyDto MapCompanyParametersLegacyDto(
        Company company,
        CompanyOperationalParameterProfile? profile,
        IReadOnlyCollection<CompanyDepartmentContactRecord> contacts)
    {
        var contactDtos = CanonicalDepartmentRoles
            .Select(role =>
            {
                var found = contacts.FirstOrDefault(c => c.ContactRole == role);
                return new CompanyDepartmentContactLegacyDto(
                    role,
                    found?.ContactName ?? string.Empty,
                    found?.Email1 ?? string.Empty,
                    found?.Email2 ?? string.Empty,
                    found?.Phone1 ?? string.Empty,
                    found?.Phone2 ?? string.Empty,
                    found?.Nextel ?? string.Empty);
            })
            .ToList();

        return new CompanyParametersLegacyDto(
            company.Id,
            company.BusinessName,
            company.TradeName,
            company.Rfc,
            company.CompanyCode,
            company.IsActive,
            profile?.LegalRepresentative ?? string.Empty,
            company.TaxProfile?.FiscalStreet ?? string.Empty,
            company.TaxProfile?.ExteriorNumber ?? string.Empty,
            company.TaxProfile?.InteriorNumber ?? string.Empty,
            company.TaxProfile?.Colony ?? string.Empty,
            company.TaxProfile?.Municipality ?? string.Empty,
            company.TaxProfile?.State ?? string.Empty,
            company.TaxProfile?.Country ?? "MEX",
            company.TaxProfile?.PostalCode ?? "64000",
            company.TaxProfile?.TaxRegime ?? "601",
            company.BillingConfig?.PrimaryContactPhone ?? string.Empty,
            company.BillingConfig?.PrimaryContactEmail ?? string.Empty,
            profile?.WebsiteUrl ?? string.Empty,
            profile?.BackupEmail ?? string.Empty,
            profile?.Slogan ?? string.Empty,
            profile?.SettlementPolicyNote ?? string.Empty,
            profile?.EnableNotifications ?? false,
            profile?.NotificationContact1 ?? string.Empty,
            profile?.NotificationContact2 ?? string.Empty,
            profile?.NotificationContact3 ?? string.Empty,
            profile?.StampOnePesoMode ?? false,
            profile?.TaxPercentage ?? 16m,
            profile?.InternalAccountCode ?? string.Empty,
            profile?.IsSuspended ?? false,
            profile?.DefaultCurrency ?? company.BillingConfig?.DefaultCurrency ?? "MXN",
            company.DigitalCertificate?.HasCsdInstalled ?? false,
            company.DigitalCertificate?.CertificateNumber,
            company.DigitalCertificate?.CertificateExpirationDateUtc,
            contactDtos);
    }
}
