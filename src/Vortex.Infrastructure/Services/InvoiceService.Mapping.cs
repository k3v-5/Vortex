using System.Linq;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    private static InvoiceDetailsDto MapToDetailsDto(Invoice i)
    {
        var totalsDto = i.Totals != null
            ? new InvoiceTotalsDto(
                i.Totals.Subtotal,
                i.Totals.Discount,
                i.Totals.TaxIvaRate,
                i.Totals.TaxIvaAmount,
                i.Totals.RetentionIvaRate,
                i.Totals.RetentionIvaAmount,
                i.Totals.Total
            )
            : new InvoiceTotalsDto(0, 0, 0, 0, 0, 0, 0);

        var itemsDto = i.Items.Select(item => new InvoiceItemDto(
            item.Id,
            item.ProductServiceCode,
            item.ItemCode,
            item.Description,
            item.UnitCode,
            item.Unit,
            item.Quantity,
            item.UnitPrice,
            item.Subtotal,
            item.TaxRate,
            item.TaxAmount,
            item.RetentionRate,
            item.RetentionAmount,
            item.Total
        )).ToList();

        InvoiceCartaPorteDto? cpDto = null;
        if (i.CartaPorte != null)
        {
            var cp = i.CartaPorte;
            cpDto = new InvoiceCartaPorteDto(
                cp.Version,
                cp.IdCcp,
                cp.TotalDistanceKm,
                cp.OriginLocation,
                cp.OriginRfc,
                cp.OriginPostalCode,
                cp.DepartureDateUtc,
                cp.DestinationLocation,
                cp.DestinationRfc,
                cp.DestinationPostalCode,
                cp.ArrivalDateUtc,
                cp.VehiclePlate,
                cp.VehicleConfig,
                cp.VehicleModelYear,
                cp.SctPermitType,
                cp.SctPermitNumber,
                cp.InsuranceCompany,
                cp.InsurancePolicy,
                cp.OperatorName,
                cp.OperatorRfc,
                cp.OperatorLicense,
                cp.GoodsDescription,
                cp.WeightInKg
            );
        }

        InvoiceTimbreDto? timbreDto = null;
        if (i.Timbre != null)
        {
            var t = i.Timbre;
            timbreDto = new InvoiceTimbreDto(
                t.Uuid,
                t.StampedAtUtc,
                t.SatCertificateNumber,
                t.CfdiDigitalStamp,
                t.SatDigitalStamp,
                t.SatOriginalString,
                t.QrCode,
                t.CancellationMotive,
                t.CancellationStatus,
                t.CancelledAtUtc
            );
        }

        return new InvoiceDetailsDto(
            i.Id,
            i.Folio,
            i.Serie,
            i.CompanyId,
            i.InvoiceType,
            i.Status,
            i.IssueDateUtc,
            i.PaymentForm,
            i.PaymentMethod,
            i.Currency,
            i.ExchangeRate,
            i.ExpeditionPlace,
            i.ClientId,
            i.ClientRfc,
            i.ClientBusinessName,
            i.ClientTaxRegime,
            i.ClientPostalCode,
            i.CfdiUse,
            i.AssignmentOrderId,
            totalsDto,
            itemsDto,
            cpDto,
            timbreDto,
            i.CreatedAtUtc,
            i.CreatedBy
        );
    }
}
