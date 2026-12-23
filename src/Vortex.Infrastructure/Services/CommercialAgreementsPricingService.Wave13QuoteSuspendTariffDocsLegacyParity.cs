using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<QuoteRouteResultWave13Dto>> ManageQuoteRouteWave13Async(
        int companyId, ManageQuoteRouteWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DELETE" && request.RouteId.HasValue)
        {
            var existing = await _dbContext.FreightSalesQuotationRoutes
                .FirstOrDefaultAsync(x => x.Id == request.RouteId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<QuoteRouteResultWave13Dto>.Failure("Ruta de cotizacion no encontrada.", "QUOTE_ROUTE_NOT_FOUND");

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = user;
            existing.Status = "CANCELADO";
            await _dbContext.SaveChangesAsync(ct);
            return Result<QuoteRouteResultWave13Dto>.Success(new QuoteRouteResultWave13Dto(
                existing.Id, existing.Subtotal, existing.DiscountAmount, existing.Total, existing.Status));
        }

        var discountAmount = decimal.Round(request.Subtotal * (request.DiscountPercent / 100m), 2);
        var total = decimal.Round(request.Subtotal - discountAmount, 2);

        var route = new FreightSalesQuotationRoute
        {
            CompanyId = companyId,
            FreightPricingQuoteId = request.FreightPricingQuoteId,
            FreightSalesQuotationProfileId = request.FreightSalesQuotationProfileId,
            OriginName = request.OriginName.Trim(),
            DestinationName = request.DestinationName.Trim(),
            Subtotal = request.Subtotal,
            DiscountPercent = request.DiscountPercent,
            DiscountAmount = discountAmount,
            Total = total,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            Notes = request.Notes?.Trim() ?? string.Empty,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.FreightSalesQuotationRoutes.Add(route);
        await _dbContext.SaveChangesAsync(ct);

        return Result<QuoteRouteResultWave13Dto>.Success(new QuoteRouteResultWave13Dto(
            route.Id, route.Subtotal, route.DiscountAmount, route.Total, route.Status));
    }

    public async Task<Result<string>> SuspendOrReactivateAgreementWave13Async(
        int companyId, SuspendOrReactivateAgreementWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var agreement = await _dbContext.CommercialAgreements
            .FirstOrDefaultAsync(x => x.Id == request.AgreementId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (agreement == null)
            return Result<string>.Failure("Convenio comercial no encontrado.", "AGREEMENT_NOT_FOUND");

        agreement.Status = request.Suspend ? "SUSPENDIDO" : "ACTIVO";
        agreement.Notes = $"[{(request.Suspend ? "SUSPENSION" : "REACTIVACION")}] {request.Reason.Trim()}";
        agreement.UpdatedAtUtc = DateTime.UtcNow;
        agreement.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Convenio {agreement.AgreementFolio} actualizado a estado {agreement.Status}.");
    }

    public async Task<Result<AgreementTariffResultWave13Dto>> ManageAgreementTariffWave13Async(
        int companyId, ManageAgreementTariffWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var agreement = await _dbContext.CommercialAgreements
            .FirstOrDefaultAsync(x => x.Id == request.AgreementId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (agreement == null)
            return Result<AgreementTariffResultWave13Dto>.Failure("Convenio comercial no encontrado.", "AGREEMENT_NOT_FOUND");

        var vatAmount = decimal.Round(request.BaseFreightRate * (request.VatPercentage / 100m), 2);
        var retAmount = decimal.Round(request.BaseFreightRate * (request.VatRetentionPercentage / 100m), 2);
        var netTotal = decimal.Round(request.BaseFreightRate + vatAmount - retAmount, 2);

        var item = new RouteRateItem
        {
            CompanyId = companyId,
            CommercialAgreementId = agreement.Id,
            RouteCode = request.RouteCode.Trim(),
            OriginCity = request.OriginCity.Trim(),
            DestinationCity = request.DestinationCity.Trim(),
            VehicleConfiguration = request.VehicleConfiguration.Trim(),
            BaseFreightRate = request.BaseFreightRate,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? agreement.Currency : request.Currency.Trim().ToUpperInvariant(),
            RouteDescription = request.IsExpenseTariff
                ? $"GASTO {request.RouteCode.Trim()}"
                : $"{request.OriginCity.Trim()}-{request.DestinationCity.Trim()}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.RouteRateItems.Add(item);
        await _dbContext.SaveChangesAsync(ct);

        return Result<AgreementTariffResultWave13Dto>.Success(new AgreementTariffResultWave13Dto(
            item.Id, item.BaseFreightRate, vatAmount, retAmount, netTotal, item.Currency));
    }

    public async Task<Result<int>> AttachAgreementDocumentWave13Async(
        int companyId, RegisterTypedAttachmentWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var agreement = await _dbContext.CommercialAgreements
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.EntityId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (agreement == null)
            return Result<int>.Failure("Convenio comercial no encontrado.", "AGREEMENT_NOT_FOUND");

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "CONVENIO",
            EntityId = agreement.Id.ToString(),
            Folio = request.Folio?.Trim() ?? agreement.AgreementFolio,
            DocumentCategory = "ConvenioComercial",
            DocumentTypeName = request.DocumentTypeName.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName.Trim()),
            FilePath = $"/attachments/agreements/{agreement.Id}/{request.FileName.Trim()}",
            ExpirationDate = request.ExpirationDateUtc,
            Notes = request.Notes?.Trim() ?? string.Empty,
            ValidationStatus = "Validado",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
