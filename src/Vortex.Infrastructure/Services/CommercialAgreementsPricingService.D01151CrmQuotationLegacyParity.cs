using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<CrmSalesQuotationLegacyDto>>> ListCrmSalesQuotationsLegacyAsync(
        int companyId,
        string? clientFilter = null,
        string? rfcFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CrmSalesQuotationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.CrmSalesQuotationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(clientFilter))
            query = query.Where(x => x.ClientName.Contains(clientFilter.Trim()));

        if (!string.IsNullOrWhiteSpace(rfcFilter))
            query = query.Where(x => x.ClientRfc.Contains(rfcFilter.Trim()));

        var headers = await query.OrderByDescending(x => x.QuoteDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var ids = headers.Select(h => h.Id).ToList();
        var lines = await _dbContext.CrmSalesQuotationLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && ids.Contains(x.QuotationId))
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        var result = headers.Select(h => MapCrmSalesQuotationDto(h, lines.Where(l => l.QuotationId == h.Id).ToList())).ToList();
        return Result<List<CrmSalesQuotationLegacyDto>>.Success(result);
    }

    public async Task<Result<CrmSalesQuotationLegacyDto>> GetCrmSalesQuotationByIdLegacyAsync(
        int companyId,
        int quotationId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || quotationId <= 0)
            return Result<CrmSalesQuotationLegacyDto>.Failure("CompanyId y QuotationId son obligatorios.", "VALIDATION_ERROR");

        var header = await _dbContext.CrmSalesQuotationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == quotationId, ct);

        if (header == null)
            return Result<CrmSalesQuotationLegacyDto>.Failure("Cotización CRM no encontrada.", "NOT_FOUND");

        var lines = await _dbContext.CrmSalesQuotationLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.QuotationId == quotationId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        return Result<CrmSalesQuotationLegacyDto>.Success(MapCrmSalesQuotationDto(header, lines));
    }

    public async Task<Result<CrmSalesQuotationLegacyDto>> SaveCrmSalesQuotationLegacyAsync(
        SaveCrmSalesQuotationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCrmSalesQuotationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmSalesQuotationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var currency = request.CurrencyCode.Trim().ToUpperInvariant();
        // Legacy parity (brwCotizadorCRM.js L163-171): PESOS locks exchange rate to 1.0000
        var exchangeRate = currency is "PESOS" or "MXN" ? 1.0000m : request.ExchangeRate;
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        CrmSalesQuotationRecord? entity = null;
        if (request.QuotationId is > 0)
        {
            entity = await _dbContext.CrmSalesQuotationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.QuotationId.Value, ct);
        }

        if (entity == null)
        {
            entity = new CrmSalesQuotationRecord
            {
                CompanyId = request.CompanyId,
                CrmClientId = request.CrmClientId,
                ClientName = request.ClientName.Trim(),
                ClientRfc = request.ClientRfc?.Trim().ToUpperInvariant() ?? string.Empty,
                QuoteDateUtc = request.QuoteDateUtc,
                CurrencyCode = currency,
                ExchangeRate = exchangeRate,
                Description = request.Description.Trim(),
                Status = "ACTIVO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CrmSalesQuotationRecords.Add(entity);
        }
        else
        {
            entity.CrmClientId = request.CrmClientId;
            entity.ClientName = request.ClientName.Trim();
            entity.ClientRfc = request.ClientRfc?.Trim().ToUpperInvariant() ?? string.Empty;
            entity.QuoteDateUtc = request.QuoteDateUtc;
            entity.CurrencyCode = currency;
            entity.ExchangeRate = exchangeRate;
            entity.Description = request.Description.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetCrmSalesQuotationByIdLegacyAsync(request.CompanyId, entity.Id, ct);
    }

    public async Task<Result<bool>> DeleteCrmSalesQuotationLegacyAsync(
        int companyId,
        int quotationId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.CrmSalesQuotationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == quotationId, ct);

        if (entity == null)
            return Result<bool>.Failure("Cotización CRM no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<CrmSalesQuotationLegacyDto>> AddCrmSalesQuotationLineLegacyAsync(
        AddCrmSalesQuotationLineLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddCrmSalesQuotationLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmSalesQuotationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var header = await _dbContext.CrmSalesQuotationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.QuotationId, ct);

        if (header == null)
            return Result<CrmSalesQuotationLegacyDto>.Failure("Cotización CRM no encontrada.", "NOT_FOUND");

        var ivaAmount = Math.Round(request.UnitPrice * (request.IvaRatePercent / 100m), 4);
        var retentionAmount = Math.Round(request.UnitPrice * (request.RetentionRatePercent / 100m), 4);
        var lineTotal = Math.Round(request.UnitPrice + ivaAmount - retentionAmount, 4);
        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();

        var line = new CrmSalesQuotationLineRecord
        {
            CompanyId = request.CompanyId,
            QuotationId = request.QuotationId,
            ConceptId = request.ConceptId,
            ConceptName = request.ConceptName.Trim(),
            UnitPrice = request.UnitPrice,
            IvaRatePercent = request.IvaRatePercent,
            IvaAmount = ivaAmount,
            RetentionRatePercent = request.RetentionRatePercent,
            RetentionAmount = retentionAmount,
            TotalAmount = lineTotal,
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _dbContext.CrmSalesQuotationLineRecords.Add(line);
        await _dbContext.SaveChangesAsync(ct);

        await RecalculateCrmQuotationHeaderTotalsAsync(header, actor, nowUtc, ct);
        return await GetCrmSalesQuotationByIdLegacyAsync(request.CompanyId, header.Id, ct);
    }

    public async Task<Result<CrmSalesQuotationLegacyDto>> DeleteCrmSalesQuotationLineLegacyAsync(
        int companyId,
        int lineId,
        string user,
        CancellationToken ct = default)
    {
        var line = await _dbContext.CrmSalesQuotationLineRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == lineId, ct);

        if (line == null)
            return Result<CrmSalesQuotationLegacyDto>.Failure("Concepto de cotización no encontrado.", "NOT_FOUND");

        var header = await _dbContext.CrmSalesQuotationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == line.QuotationId, ct);

        if (header == null)
            return Result<CrmSalesQuotationLegacyDto>.Failure("Cotización CRM no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        line.IsDeleted = true;
        line.DeletedAtUtc = nowUtc;
        line.DeletedBy = actor;
        line.UpdatedAtUtc = nowUtc;
        line.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        await RecalculateCrmQuotationHeaderTotalsAsync(header, actor, nowUtc, ct);
        return await GetCrmSalesQuotationByIdLegacyAsync(companyId, header.Id, ct);
    }

    private async Task RecalculateCrmQuotationHeaderTotalsAsync(
        CrmSalesQuotationRecord header,
        string actor,
        DateTime nowUtc,
        CancellationToken ct)
    {
        var activeLines = await _dbContext.CrmSalesQuotationLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == header.CompanyId && x.QuotationId == header.Id)
            .ToListAsync(ct);

        header.Subtotal = activeLines.Sum(x => x.UnitPrice);
        header.IvaAmount = activeLines.Sum(x => x.IvaAmount);
        header.RetentionAmount = activeLines.Sum(x => x.RetentionAmount);
        header.TotalAmount = activeLines.Sum(x => x.TotalAmount);
        header.UpdatedAtUtc = nowUtc;
        header.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
    }

    private static CrmSalesQuotationLegacyDto MapCrmSalesQuotationDto(
        CrmSalesQuotationRecord h,
        List<CrmSalesQuotationLineRecord> lines) =>
        new(
            h.Id, h.CompanyId, h.CrmClientId, h.ClientName, h.ClientRfc, h.QuoteDateUtc,
            h.CurrencyCode, h.ExchangeRate, h.Description, h.Subtotal, h.IvaAmount, h.RetentionAmount, h.TotalAmount, h.Status,
            lines.Select(l => new CrmSalesQuotationLineLegacyDto(
                l.Id, l.QuotationId, l.ConceptId, l.ConceptName, l.UnitPrice,
                l.IvaRatePercent, l.IvaAmount, l.RetentionRatePercent, l.RetentionAmount, l.TotalAmount)).ToList());
}
