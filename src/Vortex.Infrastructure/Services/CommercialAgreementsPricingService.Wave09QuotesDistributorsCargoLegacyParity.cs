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
    public async Task<Result<IReadOnlyList<AgreementCargoItemWave09Dto>>> GetAgreementCargoItemsWave09Async(
        int companyId, int cartaPorteDocumentId, CancellationToken ct = default)
    {
        var items = await _dbContext.CartaPorteCargoItems
            .AsNoTracking()
            .Where(c => c.CartaPorteDocumentId == cartaPorteDocumentId && !c.IsDeleted)
            .OrderBy(c => c.Id)
            .Select(c => new AgreementCargoItemWave09Dto(
                c.Id, c.CartaPorteDocumentId, c.SatProductServiceCode, c.Description,
                c.Quantity, c.WeightInKg, c.StccCode, c.CustomsTariffFraction, c.ForeignTradeUuid))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AgreementCargoItemWave09Dto>>.Success(items);
    }

    public async Task<Result<AgreementCargoItemWave09Dto>> UpsertOrDeleteAgreementCargoItemWave09Async(
        int companyId, UpsertAgreementCargoItemWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete && request.CargoItemId.HasValue)
        {
            var existing = await _dbContext.CartaPorteCargoItems
                .FirstOrDefaultAsync(c => c.Id == request.CargoItemId.Value && !c.IsDeleted, ct);
            if (existing == null)
                return Result<AgreementCargoItemWave09Dto>.Failure("Producto Carta Porte no encontrado.", "CARGO_NOT_FOUND");

            existing.IsDeleted = true;
            existing.DeletedAtUtc = now;
            existing.DeletedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<AgreementCargoItemWave09Dto>.Success(new AgreementCargoItemWave09Dto(
                existing.Id, existing.CartaPorteDocumentId, existing.SatProductServiceCode, existing.Description,
                existing.Quantity, existing.WeightInKg, existing.StccCode, existing.CustomsTariffFraction, existing.ForeignTradeUuid));
        }

        CartaPorteCargoItem entity;
        if (request.CargoItemId.HasValue && request.CargoItemId.Value > 0)
        {
            entity = await _dbContext.CartaPorteCargoItems
                .FirstOrDefaultAsync(c => c.Id == request.CargoItemId.Value && !c.IsDeleted, ct)
                ?? new CartaPorteCargoItem();
        }
        else
        {
            entity = new CartaPorteCargoItem { CreatedAtUtc = now, CreatedBy = user };
            _dbContext.CartaPorteCargoItems.Add(entity);
        }

        entity.CartaPorteDocumentId = request.CartaPorteDocumentId;
        entity.SatProductServiceCode = request.SatProductServiceCode.Trim();
        entity.Description = request.Description.Trim();
        entity.Quantity = request.Quantity;
        entity.WeightInKg = request.WeightInKg;
        entity.StccCode = request.StccCode;
        entity.IsHazardousMaterial = !string.IsNullOrWhiteSpace(request.HazardousMaterialKey);
        entity.HazardousMaterialKey = request.HazardousMaterialKey;
        entity.CustomsTariffFraction = request.CustomsTariffFraction;
        entity.ForeignTradeUuid = request.ForeignTradeUuid;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AgreementCargoItemWave09Dto>.Success(new AgreementCargoItemWave09Dto(
            entity.Id, entity.CartaPorteDocumentId, entity.SatProductServiceCode, entity.Description,
            entity.Quantity, entity.WeightInKg, entity.StccCode, entity.CustomsTariffFraction, entity.ForeignTradeUuid));
    }

    public async Task<Result<ConvertQuoteToAgreementWave09Response>> ConvertQuoteRouteToAgreementWave09Async(
        int companyId, ConvertQuoteToAgreementWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var quote = await _dbContext.CommercialQuoteAuthorizationRecords
            .FirstOrDefaultAsync(q => q.Id == request.QuoteId && q.CompanyId == companyId && !q.IsDeleted, ct);
        if (quote == null)
            return Result<ConvertQuoteToAgreementWave09Response>.Failure("Cotizacion de ruta no encontrada.", "QUOTE_NOT_FOUND");

        var now = DateTime.UtcNow;
        var agr = new CommercialCustomerAgreement
        {
            CompanyId = companyId,
            Folio = $"CONV-{quote.QuoteFolio}-{now:HHmmss}",
            CustomerId = (int)quote.CustomerId,
            CustomerName = quote.CustomerName,
            AgreementCategory = request.AgreementCategory,
            EffectiveFrom = now.Date,
            EffectiveTo = now.Date.AddYears(1),
            PaymentCreditDays = request.PaymentCreditDays,
            BaseTariffAmount = quote.NetFreightRate > 0m ? quote.NetFreightRate : quote.TotalFreightRate,
            Status = "ACTIVO",
            ApprovedBy = user,
            CreatedAtUtc = now,
            CreatedBy = user
        };

        _dbContext.CommercialCustomerAgreements.Add(agr);
        quote.AuthorizationStatus = "CONVERTIDA_CONVENIO";
        quote.UpdatedAtUtc = now;
        quote.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ConvertQuoteToAgreementWave09Response>.Success(
            new ConvertQuoteToAgreementWave09Response(agr.Id, agr.Folio, agr.BaseTariffAmount, agr.Status));
    }

    public async Task<Result<string>> AddThirdPartyDepositChargeWave09Async(
        int companyId, ThirdPartyDepositChargeWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var agr = await _dbContext.CommercialCustomerAgreements
            .FirstOrDefaultAsync(a => a.Id == request.AgreementId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (agr == null)
            return Result<string>.Failure("Convenio comercial no encontrado.", "AGREEMENT_NOT_FOUND");

        var finalCharge = request.IncludeVat16 ? decimal.Round(request.ChargeAmount * 1.16m, 2) : request.ChargeAmount;
        agr.BaseTariffAmount += finalCharge;
        agr.Notes = $"{agr.Notes} | DEP_TERCEROS:{finalCharge:F2}".Trim();
        agr.UpdatedAtUtc = DateTime.UtcNow;
        agr.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Deposito de terceros ({finalCharge:F2}) agregado a convenio {agr.Folio}.");
    }

    public async Task<Result<IReadOnlyList<DistributorSearchWave09Dto>>> SearchDistributorsWave09Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var q = _dbContext.BeneficiaryDistributorRelations
            .Include(d => d.Beneficiary)
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(d => d.DistributorCode.Contains(search) || (d.Beneficiary != null && d.Beneficiary.LegalName.Contains(search)));

        var items = await q
            .OrderBy(d => d.DistributorCode)
            .Take(100)
            .Select(d => new DistributorSearchWave09Dto(
                d.BeneficiaryId,
                d.Beneficiary != null ? d.Beneficiary.LegalName : d.DistributorCode,
                d.Beneficiary != null ? d.Beneficiary.TaxId : "",
                d.DistributorCode, d.CommercialZone, d.ExclusiveDealerAgreement))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DistributorSearchWave09Dto>>.Success(items);
    }

    public async Task<Result<DistributorSearchWave09Dto>> LinkClientDistributorWave09Async(
        int companyId, LinkClientDistributorWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var ben = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && b.CompanyId == companyId && !b.IsDeleted, ct);
        if (ben == null)
            return Result<DistributorSearchWave09Dto>.Failure("Beneficiario distribuidor no encontrado.", "BENEFICIARY_NOT_FOUND");

        var now = DateTime.UtcNow;
        var rel = new BeneficiaryDistributorRelation
        {
            CompanyId = companyId,
            BeneficiaryId = ben.Id,
            DistributorCode = request.DistributorCode.Trim().ToUpperInvariant(),
            CommercialZone = request.CommercialZone.Trim(),
            CommissionRatePercent = request.CommissionRatePercent,
            ExclusiveDealerAgreement = request.ExclusiveDealerAgreement,
            ActiveSinceUtc = now,
            CreatedAtUtc = now,
            CreatedBy = user
        };

        _dbContext.BeneficiaryDistributorRelations.Add(rel);
        await _dbContext.SaveChangesAsync(ct);

        return Result<DistributorSearchWave09Dto>.Success(new DistributorSearchWave09Dto(
            ben.Id, ben.LegalName, ben.TaxId, rel.DistributorCode, rel.CommercialZone, rel.ExclusiveDealerAgreement));
    }
}
