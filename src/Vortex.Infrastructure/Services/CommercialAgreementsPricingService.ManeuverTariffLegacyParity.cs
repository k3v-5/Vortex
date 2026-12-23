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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<ManeuverTariffCatalogsDto>> GetManeuverTariffCatalogsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ManeuverTariffCatalogsDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var serviceTypes = await _dbContext.BillingConceptCatalogItems
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.ConceptName)
            .Select(c => new ManeuverTariffServiceOptionDto(c.Id, c.ConceptCode, c.ConceptName))
            .ToListAsync(cancellationToken);

        var providers = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status != "ELIMINADO")
            .OrderBy(b => b.LegalName)
            .Select(b => new ManeuverTariffProviderOptionDto(b.Id, b.BeneficiaryCode, b.LegalName, b.TaxId))
            .ToListAsync(cancellationToken);

        var taxes = await _dbContext.TaxCatalogLegacyRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.Status != "ELIMINADO")
            .OrderBy(t => t.Percentage)
            .ToListAsync(cancellationToken);

        var vatRates = taxes
            .Where(t => t.TaxDirection == 1)
            .Select(t => new ManeuverTariffTaxOptionDto(t.Id, t.TaxKey, t.LongName, t.Percentage))
            .ToList();

        var retentionRates = taxes
            .Where(t => t.TaxDirection == 2)
            .Select(t => new ManeuverTariffTaxOptionDto(t.Id, t.TaxKey, t.LongName, t.Percentage))
            .ToList();

        return Result<ManeuverTariffCatalogsDto>.Success(new ManeuverTariffCatalogsDto(
            serviceTypes,
            providers,
            vatRates,
            retentionRates,
            new[] { "PESOS", "DOLARES" }));
    }

    public async Task<Result<IReadOnlyList<ManeuverTariffLegacyDto>>> ListManeuverTariffsLegacyAsync(
        int companyId,
        int? providerId = null,
        int? serviceTypeId = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ManeuverTariffLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = from m in _dbContext.ManeuverTariffLegacySchedules.AsNoTracking()
                    join p in _dbContext.BeneficiaryMasters.AsNoTracking()
                        on m.ProviderId equals p.Id into pJoin
                    from p in pJoin.DefaultIfEmpty()
                    join s in _dbContext.BillingConceptCatalogItems.AsNoTracking()
                        on m.ServiceTypeId equals s.Id into sJoin
                    from s in sJoin.DefaultIfEmpty()
                    where m.CompanyId == companyId && !m.IsDeleted && m.Status != "ELIMINADO"
                    select new ManeuverTariffLegacyDto(
                        m.Id,
                        m.CompanyId,
                        m.ProviderId,
                        p != null ? p.LegalName : string.Empty,
                        m.ServiceTypeId,
                        s != null ? s.ConceptName : string.Empty,
                        m.Amount,
                        m.VatPercentage,
                        m.VatAmount,
                        m.VatRetentionPercentage,
                        m.VatRetentionAmount,
                        m.Currency,
                        m.TotalAmount,
                        m.ChargeToCustomer,
                        m.PrintVoucher,
                        m.OnCredit,
                        m.Status);

        if (providerId is > 0)
            query = query.Where(x => x.ProviderId == providerId.Value);

        if (serviceTypeId is > 0)
            query = query.Where(x => x.ServiceTypeId == serviceTypeId.Value);

        var items = await query.OrderBy(x => x.ProviderName).ThenBy(x => x.ServiceTypeName).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<ManeuverTariffLegacyDto>>.Success(items);
    }

    public async Task<Result<ManeuverTariffLegacyDto>> GetManeuverTariffByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ManeuverTariffLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await (from m in _dbContext.ManeuverTariffLegacySchedules.AsNoTracking()
                          join p in _dbContext.BeneficiaryMasters.AsNoTracking()
                              on m.ProviderId equals p.Id into pJoin
                          from p in pJoin.DefaultIfEmpty()
                          join s in _dbContext.BillingConceptCatalogItems.AsNoTracking()
                              on m.ServiceTypeId equals s.Id into sJoin
                          from s in sJoin.DefaultIfEmpty()
                          where m.CompanyId == companyId && m.Id == id && !m.IsDeleted
                          select new ManeuverTariffLegacyDto(
                              m.Id,
                              m.CompanyId,
                              m.ProviderId,
                              p != null ? p.LegalName : string.Empty,
                              m.ServiceTypeId,
                              s != null ? s.ConceptName : string.Empty,
                              m.Amount,
                              m.VatPercentage,
                              m.VatAmount,
                              m.VatRetentionPercentage,
                              m.VatRetentionAmount,
                              m.Currency,
                              m.TotalAmount,
                              m.ChargeToCustomer,
                              m.PrintVoucher,
                              m.OnCredit,
                              m.Status))
            .FirstOrDefaultAsync(cancellationToken);

        if (item == null)
            return Result<ManeuverTariffLegacyDto>.Failure("Tarifa de maniobra no encontrada.", "NOT_FOUND");

        return Result<ManeuverTariffLegacyDto>.Success(item);
    }

    public async Task<Result<ManeuverTariffLegacyDto>> SaveManeuverTariffLegacyAsync(
        int companyId,
        SaveManeuverTariffLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ManeuverTariffLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.ProviderId <= 0)
            return Result<ManeuverTariffLegacyDto>.Failure("Proveedor requerido.", "VALIDATION_ERROR");

        if (request.ServiceTypeId <= 0)
            return Result<ManeuverTariffLegacyDto>.Failure("Tipo de servicio requerido.", "VALIDATION_ERROR");

        if (request.Amount <= 0m)
            return Result<ManeuverTariffLegacyDto>.Failure("Importe debe ser mayor a cero.", "VALIDATION_ERROR");

        if (request.VatPercentage < 0 || request.VatPercentage > 100 || request.VatRetentionPercentage < 0 || request.VatRetentionPercentage > 100)
            return Result<ManeuverTariffLegacyDto>.Failure("Porcentajes de IVA inválidos.", "VALIDATION_ERROR");

        var currency = NormalizeManeuverCurrency(request.Currency);
        if (currency == null)
            return Result<ManeuverTariffLegacyDto>.Failure("Moneda debe ser PESOS o DOLARES.", "VALIDATION_ERROR");

        var provider = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.ProviderId && b.CompanyId == companyId && !b.IsDeleted && b.Status != "ELIMINADO", cancellationToken);

        if (provider == null)
            return Result<ManeuverTariffLegacyDto>.Failure("Proveedor no encontrado para la empresa.", "NOT_FOUND");

        var serviceType = await _dbContext.BillingConceptCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ServiceTypeId && c.CompanyId == companyId && !c.IsDeleted && c.IsActive, cancellationToken);

        if (serviceType == null)
            return Result<ManeuverTariffLegacyDto>.Failure("Concepto de servicio no encontrado para la empresa.", "NOT_FOUND");

        var duplicate = await _dbContext.ManeuverTariffLegacySchedules
            .AsNoTracking()
            .AnyAsync(m => m.CompanyId == companyId
                && !m.IsDeleted
                && m.Status != "ELIMINADO"
                && (!request.Id.HasValue || m.Id != request.Id.Value)
                && m.ProviderId == request.ProviderId
                && m.ServiceTypeId == request.ServiceTypeId
                && m.Currency == currency, cancellationToken);

        if (duplicate)
            return Result<ManeuverTariffLegacyDto>.Failure("Ya existe una tarifa activa para el proveedor, concepto y moneda seleccionados.", "CONFLICT");

        var amount = Math.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
        var vatAmount = Math.Round(amount * request.VatPercentage / 100m, 2, MidpointRounding.AwayFromZero);
        var vatRetentionAmount = Math.Round(amount * request.VatRetentionPercentage / 100m, 2, MidpointRounding.AwayFromZero);
        var totalAmount = Math.Round(amount + vatAmount - vatRetentionAmount, 2, MidpointRounding.AwayFromZero);
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        ManeuverTariffLegacySchedule entity;
        if (request.Id is > 0)
        {
            var existing = await _dbContext.ManeuverTariffLegacySchedules
                .FirstOrDefaultAsync(m => m.Id == request.Id.Value && m.CompanyId == companyId && !m.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<ManeuverTariffLegacyDto>.Failure("Tarifa de maniobra no encontrada.", "NOT_FOUND");

            existing.ProviderId = request.ProviderId;
            existing.ServiceTypeId = request.ServiceTypeId;
            existing.Amount = amount;
            existing.VatPercentage = request.VatPercentage;
            existing.VatAmount = vatAmount;
            existing.VatRetentionPercentage = request.VatRetentionPercentage;
            existing.VatRetentionAmount = vatRetentionAmount;
            existing.Currency = currency;
            existing.TotalAmount = totalAmount;
            existing.ChargeToCustomer = request.ChargeToCustomer;
            existing.PrintVoucher = request.PrintVoucher;
            existing.OnCredit = request.OnCredit;
            existing.Status = "ACTIVO";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new ManeuverTariffLegacySchedule
            {
                CompanyId = companyId,
                ProviderId = request.ProviderId,
                ServiceTypeId = request.ServiceTypeId,
                Amount = amount,
                VatPercentage = request.VatPercentage,
                VatAmount = vatAmount,
                VatRetentionPercentage = request.VatRetentionPercentage,
                VatRetentionAmount = vatRetentionAmount,
                Currency = currency,
                TotalAmount = totalAmount,
                ChargeToCustomer = request.ChargeToCustomer,
                PrintVoucher = request.PrintVoucher,
                OnCredit = request.OnCredit,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.ManeuverTariffLegacySchedules.AddAsync(entity, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ManeuverTariffLegacyDto>.Success(new ManeuverTariffLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ProviderId,
            provider.LegalName,
            entity.ServiceTypeId,
            serviceType.ConceptName,
            entity.Amount,
            entity.VatPercentage,
            entity.VatAmount,
            entity.VatRetentionPercentage,
            entity.VatRetentionAmount,
            entity.Currency,
            entity.TotalAmount,
            entity.ChargeToCustomer,
            entity.PrintVoucher,
            entity.OnCredit,
            entity.Status));
    }

    public async Task<Result<string>> DeleteManeuverTariffLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.ManeuverTariffLegacySchedules
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Tarifa de maniobra no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Registro eliminado correctamente.");
    }

    private static string? NormalizeManeuverCurrency(string? currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            return null;

        return currency.Trim().ToUpperInvariant() switch
        {
            "PESOS" or "MXN" => "PESOS",
            "DOLARES" or "DÓLARES" or "USD" => "DOLARES",
            _ => null
        };
    }
}
