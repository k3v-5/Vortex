using System.Linq;
using Vortex.Application.Features.BillingCartaPorte.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CfdiCartaPorteService
{
    private static CfdiCartaPorteDocumentDto MapToDto(CfdiCartaPorteDocument d)
    {
        return new CfdiCartaPorteDocumentDto(
            d.Id,
            d.CompanyId,
            d.Folio,
            d.Series,
            d.CcpVersion,
            d.DocumentType,
            d.RelatedTripOrderId,
            d.TripReferenceFolio,
            d.EconomicNumber,
            d.VehiclePlates,
            d.OperatorName,
            d.OperatorTaxId,
            d.ClientName,
            d.ClientTaxId,
            d.TotalDistanceKm,
            d.TotalGrossWeightKg,
            d.SubtotalAmount,
            d.TaxIvaAmount,
            d.TaxRetainedAmount,
            d.TotalAmount,
            d.StampingStatus,
            d.SatFiscalUuid,
            d.StampedAtUtc,
            d.DigitalStampSat,
            d.DigitalStampEmisor,
            d.OriginalString,
            d.QrCodeUrl,
            d.PacProviderName,
            d.Notes,
            d.CreatedAtUtc,
            d.Locations.Select(l => new CartaPorteLocationDto(
                l.Id,
                l.CartaPorteDocumentId,
                l.LocationType,
                l.SequenceOrder,
                l.LocationCodeIdSat,
                l.TaxIdRfc,
                l.NameOrBusinessName,
                l.EstimatedDateTimeUtc,
                l.DistanceTraveledKm,
                l.Street,
                l.ExteriorNumber,
                l.InteriorNumber,
                l.ColonyName,
                l.MunicipalityName,
                l.StateCode,
                l.CountryCode,
                l.PostalCode
            )).ToList(),
            d.Merchandises.Select(m => new CartaPorteMerchandiseDto(
                m.Id,
                m.CartaPorteDocumentId,
                m.SatProductCode,
                m.Description,
                m.Quantity,
                m.SatUnitCode,
                m.WeightInKg,
                m.DeclaredValueAmount,
                m.CurrencyCode,
                m.IsHazardousMaterial,
                m.HazardousMaterialCode,
                m.PackagingCode,
                m.TariffFractionCode,
                m.ForeignTradeUuid
            )).ToList(),
            d.FederalTransport != null ? new CartaPorteFederalTransportDto(
                d.FederalTransport.Id,
                d.FederalTransport.CartaPorteDocumentId,
                d.FederalTransport.SctPermitType,
                d.FederalTransport.SctPermitNumber,
                d.FederalTransport.VehicleConfigurationSat,
                d.FederalTransport.LicensePlates,
                d.FederalTransport.ModelYear,
                d.FederalTransport.GrossVehicleWeightTons,
                d.FederalTransport.Trailer1SubtypeSat,
                d.FederalTransport.Trailer1Plates,
                d.FederalTransport.Trailer2SubtypeSat,
                d.FederalTransport.Trailer2Plates
            ) : null,
            d.Insurance != null ? new CartaPorteInsuranceDto(
                d.Insurance.Id,
                d.Insurance.CartaPorteDocumentId,
                d.Insurance.CivilLiabilityInsurer,
                d.Insurance.CivilLiabilityPolicyNumber,
                d.Insurance.EnvironmentalInsurer,
                d.Insurance.EnvironmentalPolicyNumber,
                d.Insurance.CargoInsurer,
                d.Insurance.CargoPolicyNumber,
                d.Insurance.InsuranceCoverageAmount
            ) : null
        );
    }
}
