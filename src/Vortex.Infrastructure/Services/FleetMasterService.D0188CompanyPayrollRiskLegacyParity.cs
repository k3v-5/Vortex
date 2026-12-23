using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<WorkRiskClassOptionDto>>> ListWorkRiskClassesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<WorkRiskClassOptionDto>>.Failure("Empresa requerida.");
        }

        await EnsureDefaultWorkRiskCatalogSeededAsync(ct);

        var items = await _context.WorkRiskClassCatalogs
            .AsNoTracking()
            .Where(r => r.IsActive && !r.IsDeleted && (r.CompanyId == 0 || r.CompanyId == companyId))
            .OrderBy(r => r.Code)
            .Select(r => new WorkRiskClassOptionDto(r.Id, r.Code, r.Name, r.DefaultPrimeFactor))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkRiskClassOptionDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<CompanyPayrollRiskParametersLegacyDto>>> ListCompanyPayrollRiskParametersLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<CompanyPayrollRiskParametersLegacyDto>>.Failure("Empresa requerida.");
        }

        var company = await _context.Companies
            .AsNoTracking()
            .Include(c => c.TaxProfile)
            .FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);

        if (company == null)
        {
            return Result<IReadOnlyList<CompanyPayrollRiskParametersLegacyDto>>.Failure($"Empresa {companyId} no encontrada.");
        }

        var riskProfile = await _context.CompanyPayrollRiskProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && !r.IsDeleted, ct);

        var dto = BuildPayrollRiskDto(company, riskProfile);
        return Result<IReadOnlyList<CompanyPayrollRiskParametersLegacyDto>>.Success(new[] { dto });
    }

    public async Task<Result<(string Message, CompanyPayrollRiskParametersLegacyDto Data)>> SaveCompanyPayrollRiskParametersLegacyAsync(
        SaveCompanyPayrollRiskParametersLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<(string, CompanyPayrollRiskParametersLegacyDto)>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.RegistroPatronal) ||
            request.DiasCalculoFinQuincena < 0m ||
            request.FactorRiesgoTrabajo < 0m)
        {
            return Result<(string, CompanyPayrollRiskParametersLegacyDto)>.Failure(
                "No se pudo actualizar el registro, por favor contacte a soporte.");
        }

        var company = await _context.Companies
            .Include(c => c.TaxProfile)
            .FirstOrDefaultAsync(c => c.Id == request.CompanyId && !c.IsDeleted, ct);

        if (company == null)
        {
            return Result<(string, CompanyPayrollRiskParametersLegacyDto)>.Failure(
                "No se pudo actualizar el registro, por favor contacte a soporte.");
        }

        string resolvedRiskName = request.RiesgoTrabajoNombre?.Trim() ?? string.Empty;
        if (request.RiesgoTrabajoId is > 0)
        {
            var catalog = await _context.WorkRiskClassCatalogs
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == request.RiesgoTrabajoId.Value && !r.IsDeleted, ct);
            if (catalog != null)
            {
                resolvedRiskName = catalog.Name;
            }
        }

        var actor = string.IsNullOrWhiteSpace(request.User)
            ? (_tenantContext.CurrentUser ?? "SYSTEM")
            : request.User.Trim();
        var registration = request.RegistroPatronal.Trim().ToUpperInvariant();

        var profile = await _context.CompanyPayrollRiskProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

        if (profile == null)
        {
            profile = new CompanyPayrollRiskProfile
            {
                CompanyId = request.CompanyId,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.CompanyPayrollRiskProfiles.Add(profile);
        }
        else
        {
            profile.UpdatedBy = actor;
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        profile.ImssEmployerRegistration = registration;
        profile.WorkRiskClassId = request.RiesgoTrabajoId;
        profile.WorkRiskClassName = resolvedRiskName;
        profile.FortnightEndCalculationDays = request.DiasCalculoFinQuincena;
        profile.WorkRiskFactor = request.FactorRiesgoTrabajo;

        if (company.TaxProfile != null)
        {
            company.TaxProfile.ImssEmployerRegistration = registration;
        }

        await _context.SaveChangesAsync(ct);

        return Result<(string, CompanyPayrollRiskParametersLegacyDto)>.Success(
            ("Se ha Actualizado el registro.", BuildPayrollRiskDto(company, profile)));
    }

    private async Task EnsureDefaultWorkRiskCatalogSeededAsync(CancellationToken ct)
    {
        if (await _context.WorkRiskClassCatalogs.AnyAsync(r => r.CompanyId == 0 && !r.IsDeleted, ct))
        {
            return;
        }

        var defaults = new[]
        {
            new WorkRiskClassCatalog { CompanyId = 0, Code = "CLASE_I", Name = "Clase I - Riesgo Ordinario de Vida", DefaultPrimeFactor = 0.54355m, CreatedBy = "SYSTEM" },
            new WorkRiskClassCatalog { CompanyId = 0, Code = "CLASE_II", Name = "Clase II - Riesgo Bajo", DefaultPrimeFactor = 1.13065m, CreatedBy = "SYSTEM" },
            new WorkRiskClassCatalog { CompanyId = 0, Code = "CLASE_III", Name = "Clase III - Riesgo Medio", DefaultPrimeFactor = 2.59840m, CreatedBy = "SYSTEM" },
            new WorkRiskClassCatalog { CompanyId = 0, Code = "CLASE_IV", Name = "Clase IV - Riesgo Alto", DefaultPrimeFactor = 4.65325m, CreatedBy = "SYSTEM" },
            new WorkRiskClassCatalog { CompanyId = 0, Code = "CLASE_V", Name = "Clase V - Riesgo Máximo Autotransporte", DefaultPrimeFactor = 7.58875m, CreatedBy = "SYSTEM" }
        };

        _context.WorkRiskClassCatalogs.AddRange(defaults);
        await _context.SaveChangesAsync(ct);
    }

    private static CompanyPayrollRiskParametersLegacyDto BuildPayrollRiskDto(
        Company company,
        CompanyPayrollRiskProfile? profile) => new(
        company.Id,
        company.TradeName,
        profile?.ImssEmployerRegistration ?? company.TaxProfile?.ImssEmployerRegistration ?? string.Empty,
        profile?.WorkRiskClassId,
        profile?.WorkRiskClassName ?? string.Empty,
        profile?.FortnightEndCalculationDays ?? 0m,
        profile?.WorkRiskFactor ?? 0m,
        profile?.UpdatedAtUtc ?? profile?.CreatedAtUtc,
        profile?.UpdatedBy ?? profile?.CreatedBy);
}
