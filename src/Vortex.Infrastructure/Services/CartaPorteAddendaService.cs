using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorteAddendaService : ICartaPorteAddendaService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public CartaPorteAddendaService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _policyProvider = policyProvider;
    }

    public async Task<Result<CartaPorteDocumentDto>> GetCartaPorteByIdAsync(int id, CancellationToken ct = default)
    {
        var document = await _context.CartaPorteDocuments
            .Include(d => d.CargoItems)
            .Include(d => d.LocationStops)
            .Include(d => d.CorporateAddenda)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (document == null)
            return Result<CartaPorteDocumentDto>.Failure("No se encontró el documento de Carta Porte especificado.");

        return Result<CartaPorteDocumentDto>.Success(MapToDto(document));
    }

    public async Task<PagedResult<CartaPorteDocumentDto>> GetCartaPorteDocumentsAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        string? search = null,
        CartaPorteStatus? status = null,
        CartaPorteCfdiType? cfdiType = null,
        CancellationToken ct = default)
    {
        var query = _context.CartaPorteDocuments
            .Include(d => d.CargoItems)
            .Include(d => d.LocationStops)
            .Include(d => d.CorporateAddenda)
            .Where(d => companyId == 0 || d.CompanyId == companyId);

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        if (cfdiType.HasValue)
            query = query.Where(d => d.CfdiType == cfdiType.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(d =>
                d.Folio.ToLower().Contains(s) ||
                d.Series.ToLower().Contains(s) ||
                d.IdCCP.ToLower().Contains(s) ||
                d.SatUuid.ToLower().Contains(s) ||
                d.CustomerBusinessName.ToLower().Contains(s) ||
                d.CustomerRfc.ToLower().Contains(s) ||
                d.DriverFullName.ToLower().Contains(s));
        }

        var totalRecords = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(d => d.IssuedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => MapToDto(d))
            .ToListAsync(ct);

        return new PagedResult<CartaPorteDocumentDto>(items, totalRecords, pageNumber, pageSize);
    }

    public async Task<Result<CartaPorteDashboardDto>> GetDashboardKpisAsync(int companyId, CancellationToken ct = default)
    {
        var docs = await _context.CartaPorteDocuments
            .Include(d => d.CargoItems)
            .Include(d => d.CorporateAddenda)
            .Where(d => companyId == 0 || d.CompanyId == companyId)
            .ToListAsync(ct);

        var thirdParty = await _context.ThirdPartyCartaPorteValidations
            .Where(v => companyId == 0 || v.CompanyId == companyId)
            .ToListAsync(ct);

        var totalIssued = docs.Count;
        var totalStamped = docs.Count(d => d.Status == CartaPorteStatus.Timbrada);
        var totalCancelled = docs.Count(d => d.Status == CartaPorteStatus.Cancelada);
        var totalDrafts = docs.Count(d => d.Status == CartaPorteStatus.Borrador);
        var totalFreight = docs.Where(d => d.Status == CartaPorteStatus.Timbrada).Sum(d => d.TotalFreightAmount);
        var totalTonnage = docs.Sum(d => d.GrossWeightTotalKg);
        var totalHazmat = docs.SelectMany(d => d.CargoItems).Count(i => i.IsHazardousMaterial);
        var totalAddendas = docs.Count(d => d.CorporateAddenda != null);
        var totalThirdParty = thirdParty.Count;
        var approvedThirdPartyAmount = thirdParty.Where(v => v.IsApprovedForPayment).Sum(v => v.TotalAmount);

        return Result<CartaPorteDashboardDto>.Success(new CartaPorteDashboardDto(
            totalIssued,
            totalStamped,
            totalCancelled,
            totalDrafts,
            totalFreight,
            totalTonnage,
            totalHazmat,
            totalAddendas,
            totalThirdParty,
            approvedThirdPartyAmount
        ));
    }

    private static string GenerateSampleAddendaXml(AttachCorporateAddendaDto dto, CartaPorteDocument doc)
    {
        return dto.AddendaType switch
        {
            CorporateAddendaType.WalmartAmece =>
                $"<wm:requestShippingNotice xmlns:wm=\"http://www.walmart.com/amece\"><wm:deliveryDate>{DateTime.UtcNow:yyyy-MM-dd}</wm:deliveryDate><wm:vendorNumber>{dto.VendorNumber}</wm:vendorNumber><wm:purchaseOrder>{dto.PurchaseOrderNumber}</wm:purchaseOrder><wm:cedisCode>{dto.DistributionCenterCedis}</wm:cedisCode></wm:requestShippingNotice>",
            CorporateAddendaType.SorianaCedis =>
                $"<soriana:Articulos xmlns:soriana=\"http://www.soriana.com/addenda\"><soriana:Proveedor>{dto.VendorNumber}</soriana:Proveedor><soriana:OrdenCompra>{dto.PurchaseOrderNumber}</soriana:OrdenCompra><soriana:Remision>{dto.DeliveryRemisionNumber}</soriana:Remision><soriana:Tienda>{dto.DistributionCenterCedis}</soriana:Tienda></soriana:Articulos>",
            CorporateAddendaType.TerniumSteel =>
                $"<ternium:recepcionMaterial xmlns:ternium=\"http://www.ternium.com/b2b\"><ternium:proveedorFlete>{dto.VendorNumber}</ternium:proveedorFlete><ternium:pedido>{dto.PurchaseOrderNumber}</ternium:pedido><ternium:pesoBascula>{doc.GrossWeightTotalKg}</ternium:pesoBascula></ternium:recepcionMaterial>",
            CorporateAddendaType.FordAutomotive =>
                $"<ford:asnShippingNotice xmlns:ford=\"http://www.ford.com/asn\"><ford:supplierCode>{dto.VendorNumber}</ford:supplierCode><ford:poNumber>{dto.PurchaseOrderNumber}</ford:poNumber><ford:dockCode>{dto.DistributionCenterCedis}</ford:dockCode></ford:asnShippingNotice>",
            _ =>
                $"<cfdi:Addenda><general:customData xmlns:general=\"http://Vortex.com/addenda\"><general:vendor>{dto.VendorNumber}</general:vendor><general:order>{dto.PurchaseOrderNumber}</general:order><general:remision>{dto.DeliveryRemisionNumber}</general:remision></general:customData></cfdi:Addenda>"
        };
    }

    private static CartaPorteDocumentDto MapToDto(CartaPorteDocument d)
    {
        return new CartaPorteDocumentDto(
            d.Id,
            d.CompanyId,
            d.AssignmentOrderId,
            d.Series,
            d.Folio,
            d.CfdiType,
            d.VersionCpp,
            d.IdCCP,
            d.IssuedAtUtc,
            d.StampedAtUtc,
            d.SatUuid,
            d.PacProvider,
            d.SatCertificateNumber,
            d.DigitalSeal,
            d.OriginalChain,
            d.IsInternationalTransport,
            d.CustomsPortCode,
            d.TotalDistanceCoveredKm,
            d.GrossWeightTotalKg,
            d.TotalCargoItemsCount,
            d.VehicleConfigurationCode,
            d.VehicleLicensePlate,
            d.TrailerLicensePlate,
            d.DriverFullName,
            d.DriverRfc,
            d.DriverLicenseNumber,
            d.Status,
            d.CancellationReasonCode,
            d.ReplacementUuid,
            d.CancelledAtUtc,
            d.CancellationUser,
            d.CustomerBusinessName,
            d.CustomerRfc,
            d.TotalFreightAmount,
            d.TotalVatAmount,
            d.TotalRetentionAmount,
            d.Notes,
            d.CargoItems.Select(i => new CartaPorteCargoItemDto(
                i.Id,
                i.CartaPorteDocumentId,
                i.SatProductServiceCode,
                i.StccCode,
                i.Description,
                i.Quantity,
                i.SatUnitCode,
                i.UnitMeasurementDescription,
                i.WeightInKg,
                i.IsHazardousMaterial,
                i.HazardousMaterialKey,
                i.PackagingTypeKey,
                i.CustomsTariffFraction,
                i.ForeignTradeUuid,
                i.Currency,
                i.EstimatedCommercialValue,
                i.DimensionsDimensionsCm,
                i.LogisticsBatchNumber
            )).ToList(),
            d.LocationStops.Select(l => new CartaPorteLocationStopDto(
                l.Id,
                l.CartaPorteDocumentId,
                l.LocationType,
                l.SequenceOrder,
                l.LocationIdSat,
                l.SenderReceiverRfc,
                l.SenderReceiverName,
                l.EstimatedDepartureArrivalUtc,
                l.DistanceCoveredKm,
                l.StreetAddress,
                l.ExteriorNumber,
                l.NeighborhoodColonia,
                l.PostalCode,
                l.MunicipalityCity,
                l.StateCodeSat,
                l.CountryCodeSat
            )).ToList(),
            d.CorporateAddenda != null ? MapAddendaDto(d.CorporateAddenda) : null
        );
    }

    private static CustomerCorporateAddendaDto MapAddendaDto(CustomerCorporateAddenda a)
    {
        return new CustomerCorporateAddendaDto(
            a.Id,
            a.CartaPorteDocumentId,
            a.CompanyId,
            a.AddendaType,
            a.CustomerIdentifier,
            a.VendorNumber,
            a.PurchaseOrderNumber,
            a.DeliveryRemisionNumber,
            a.DistributionCenterCedis,
            a.DestinationStoreCode,
            a.RawAddendaXml,
            a.IsValidatedAgainstSchema,
            a.ValidationMessage,
            a.CreatedAtUtc
        );
    }

    private static ThirdPartyCartaPorteValidationDto MapThirdPartyDto(ThirdPartyCartaPorteValidation v)
    {
        return new ThirdPartyCartaPorteValidationDto(
            v.Id,
            v.CompanyId,
            v.ThirdPartyCarrierId,
            v.ProviderRfc,
            v.ProviderBusinessName,
            v.SatUuid,
            v.IdCCP,
            v.StampedDate,
            v.SubtotalFreight,
            v.VatTransferred16,
            v.VatRetained4,
            v.TotalAmount,
            v.HasValidCartaPorteComplement,
            v.IsRetention4PercentCompliant,
            v.SatStatus,
            v.ValidationSummary,
            v.IsApprovedForPayment,
            v.ApprovedAtUtc,
            v.ApprovedBy
        );
    }
}
