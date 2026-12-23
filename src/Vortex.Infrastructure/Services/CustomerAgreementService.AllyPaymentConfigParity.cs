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

public partial class CustomerAgreementService
{
    private int ResolveAllyConfigCompanyId(int? companyId) =>
        companyId is > 0 ? companyId.Value : _tenantContext.CurrentCompanyId;

    public async Task<Result<List<AllyAgreementPaymentConfigLegacyDto>>> SearchAllyPaymentConfigsLegacyAsync(
        int? companyId,
        string? nombreConvenio,
        string? aliado,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveAllyConfigCompanyId(companyId);
        if (resolvedCompanyId <= 0)
            return Result<List<AllyAgreementPaymentConfigLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.AllyAgreementPaymentConfigurations
            .AsNoTracking()
            .Where(x => x.CompanyId == resolvedCompanyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(nombreConvenio))
        {
            var convTerm = nombreConvenio.Trim().ToLower();
            query = query.Where(x => x.AgreementName.ToLower().Contains(convTerm));
        }

        if (!string.IsNullOrWhiteSpace(aliado))
        {
            var allyTerm = aliado.Trim().ToLower();
            query = query.Where(x => x.AllyName.ToLower().Contains(allyTerm));
        }

        var items = await query
            .OrderByDescending(x => x.EffectiveFromDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new AllyAgreementPaymentConfigLegacyDto(
                x.Id,
                x.CompanyId,
                x.AgreementId,
                x.AgreementName,
                x.AllyId,
                x.AllyName,
                x.PaymentAmount,
                x.DieselLiters,
                x.TollsAmount,
                x.PickupsCount,
                x.PricePerPickup,
                x.PickupsAmount,
                x.EffectiveFromDate,
                x.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<List<AllyAgreementPaymentConfigLegacyDto>>.Success(items);
    }

    public async Task<Result<AllyAgreementPaymentConfigLegacyDto>> SaveAllyPaymentConfigLegacyAsync(
        SaveAllyAgreementPaymentConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveAllyConfigCompanyId(request.CompanyId);
        if (resolvedCompanyId <= 0)
            return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("Empresa requerida.");

        if (request.IdAliado <= 0)
            return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("Es necesario seleccionar un Aliado.");

        if (request.IdConvenio <= 0)
            return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("Es necesario seleccionar un convenio.");

        var today = DateTime.UtcNow.Date;
        if (request.APartirDe.Date < today.AddMonths(-1) || request.APartirDe.Date > today.AddMonths(1))
            return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("La fecha seleccionada no es valida.");

        if (request.ImportePago <= 0)
            return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("El importe debe ser mayor a cero.");

        if (request.LitrosDiesel <= 0)
            return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("Los litros de diesel deben ser mayor a cero.");

        if (request.Casetas <= 0)
            return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("El campo caseta es obligatorio.");

        var performer = string.IsNullOrWhiteSpace(request.User)
            ? (string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? "SYSTEM" : _tenantContext.CurrentUser)
            : request.User.Trim();

        AllyAgreementPaymentConfiguration? entity = null;
        if (request.Id > 0)
        {
            entity = await _context.AllyAgreementPaymentConfigurations
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == resolvedCompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<AllyAgreementPaymentConfigLegacyDto>.Failure("El registro no se realizó, intente mas tarde o llame a soporte por favor.");
        }
        else
        {
            entity = new AllyAgreementPaymentConfiguration
            {
                CompanyId = resolvedCompanyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.AllyAgreementPaymentConfigurations.Add(entity);
        }

        entity.AllyId = request.IdAliado;
        entity.AllyName = string.IsNullOrWhiteSpace(request.Aliado) ? $"ALIADO-{request.IdAliado}" : request.Aliado.Trim();
        entity.AgreementId = request.IdConvenio;
        entity.AgreementName = string.IsNullOrWhiteSpace(request.Convenio) ? $"CONVENIO-{request.IdConvenio}" : request.Convenio.Trim();
        entity.PaymentAmount = request.ImportePago;
        entity.DieselLiters = request.LitrosDiesel;
        entity.TollsAmount = request.Casetas;
        entity.EffectiveFromDate = request.APartirDe.Date;
        entity.PickupsCount = request.Recolecciones;
        entity.PricePerPickup = request.PrecioXStop;
        entity.PickupsAmount = Math.Round(request.Recolecciones * request.PrecioXStop, 2);
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        await _context.SaveChangesAsync(ct);

        return Result<AllyAgreementPaymentConfigLegacyDto>.Success(new AllyAgreementPaymentConfigLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.AgreementId,
            entity.AgreementName,
            entity.AllyId,
            entity.AllyName,
            entity.PaymentAmount,
            entity.DieselLiters,
            entity.TollsAmount,
            entity.PickupsCount,
            entity.PricePerPickup,
            entity.PickupsAmount,
            entity.EffectiveFromDate,
            entity.Status,
            "El registro fué actualizado."));
    }

    public async Task<Result<string>> DeleteAllyPaymentConfigLegacyAsync(
        int id,
        int? companyId,
        string? user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveAllyConfigCompanyId(companyId);
        if (resolvedCompanyId <= 0 || id <= 0)
            return Result<string>.Failure("El registro no se eliminó, intente mas tarde o llame a soporte por favor.");

        var performer = string.IsNullOrWhiteSpace(user)
            ? (string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? "SYSTEM" : _tenantContext.CurrentUser)
            : user.Trim();

        var existing = await _context.AllyAgreementPaymentConfigurations
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == resolvedCompanyId && !x.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("El registro no se eliminó, intente mas tarde o llame a soporte por favor.");

        existing.IsDeleted = true;
        existing.Status = "CANCELADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fué eliminado.");
    }
}
