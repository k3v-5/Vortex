using System;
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
    // =========================================================================
    // abcempresas.aspx
    // =========================================================================
    public async Task<Result<EnterpriseCompanyLegacyDto>> SaveCompanyLegacyAsync(SaveEnterpriseCompanyLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RazonSocial))
        {
            return Result<EnterpriseCompanyLegacyDto>.Failure("La razón social es requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Rfc))
        {
            return Result<EnterpriseCompanyLegacyDto>.Failure("El RFC de la empresa es requerido.");
        }

        var rfcNorm = request.Rfc.Trim().ToUpperInvariant();

        Company? company;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == request.Id.Value, ct);

            if (company == null)
            {
                return Result<EnterpriseCompanyLegacyDto>.Failure($"Empresa con ID {request.Id.Value} no encontrada.");
            }

            company.CompanyCode = !string.IsNullOrWhiteSpace(request.Codigo) ? request.Codigo.Trim().ToUpperInvariant() : company.CompanyCode;
            company.BusinessName = request.RazonSocial.Trim().ToUpperInvariant();
            company.TradeName = !string.IsNullOrWhiteSpace(request.NombreComercial) ? request.NombreComercial.Trim().ToUpperInvariant() : request.RazonSocial.Trim().ToUpperInvariant();
            company.Rfc = rfcNorm;
            company.UpdatedAtUtc = DateTime.UtcNow;
            company.UpdatedBy = request.User ?? (!string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM");
        }
        else
        {
            var exists = await _context.Companies.AnyAsync(c => c.Rfc == rfcNorm, ct);
            if (exists)
            {
                return Result<EnterpriseCompanyLegacyDto>.Failure($"El RFC '{rfcNorm}' ya se encuentra registrado.");
            }

            company = new Company
            {
                CompanyCode = !string.IsNullOrWhiteSpace(request.Codigo) ? request.Codigo.Trim().ToUpperInvariant() : $"EMP-{DateTime.UtcNow:yyyyMMddHHmmss}",
                BusinessName = request.RazonSocial.Trim().ToUpperInvariant(),
                TradeName = !string.IsNullOrWhiteSpace(request.NombreComercial) ? request.NombreComercial.Trim().ToUpperInvariant() : request.RazonSocial.Trim().ToUpperInvariant(),
                Rfc = rfcNorm,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? (!string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM")
            };
            _context.Companies.Add(company);
        }

        await _context.SaveChangesAsync(ct);

        var dto = new EnterpriseCompanyLegacyDto(
            company.Id,
            company.CompanyCode,
            company.BusinessName,
            company.TradeName,
            company.Rfc,
            company.IsActive ? "ACTIVO" : "INACTIVO",
            company.CreatedAtUtc,
            company.CreatedBy
        );

        return Result<EnterpriseCompanyLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteCompanyLegacyAsync(int id, string user, CancellationToken ct = default)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (company == null)
        {
            return Result<string>.Failure($"Empresa {id} no encontrada.");
        }

        company.IsDeleted = true;
        company.DeletedAtUtc = DateTime.UtcNow;
        company.DeletedBy = user;
        company.IsActive = false;

        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Empresa eliminada correctamente.");
    }
}
