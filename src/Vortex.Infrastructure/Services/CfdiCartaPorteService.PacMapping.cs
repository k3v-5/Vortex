using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.PacEmulator.Models;

namespace Vortex.Infrastructure.Services;

public partial class CfdiCartaPorteService
{
    private async Task<Result<PacTimbradoRequest>> BuildPacCartaPorteRequestAsync(
        CfdiCartaPorteDocument document,
        CancellationToken ct)
    {
        var company = await _context.Companies
            .AsNoTracking()
            .Include(c => c.TaxProfile)
            .FirstOrDefaultAsync(c => c.Id == document.CompanyId, ct);

        var emisorRfc = company?.Rfc?.Trim();
        var emisorNombre = company?.BusinessName?.Trim();
        var emisorRegimen = company?.TaxProfile?.TaxRegime?.Trim();
        var emisorCp = company?.TaxProfile?.PostalCode?.Trim();

        if (string.IsNullOrWhiteSpace(emisorRfc) || string.IsNullOrWhiteSpace(emisorNombre))
            return Result<PacTimbradoRequest>.Failure("La empresa emisora debe tener RFC y razón social configurados.", "COMPANY_TAX_DATA_REQUIRED");

        if (string.IsNullOrWhiteSpace(emisorRegimen) || string.IsNullOrWhiteSpace(emisorCp))
            return Result<PacTimbradoRequest>.Failure("La empresa emisora debe tener régimen fiscal y código postal configurados.", "COMPANY_TAX_PROFILE_REQUIRED");

        bool isTraslado = string.Equals(document.DocumentType, "Traslado", StringComparison.OrdinalIgnoreCase);
        var originLoc = document.Locations.OrderBy(l => l.SequenceOrder).FirstOrDefault();
        var destLoc = document.Locations.OrderBy(l => l.SequenceOrder).LastOrDefault();
        var receptorCp = !string.IsNullOrWhiteSpace(destLoc?.PostalCode) ? destLoc.PostalCode : emisorCp;

        var cpData = new PacCartaPorteData(
            Version: string.IsNullOrWhiteSpace(document.CcpVersion) ? "3.1" : document.CcpVersion,
            IdCCP: $"CCC{Guid.NewGuid().ToString("D")[3..]}".ToUpperInvariant(),
            TranspInternac: "No",
            TotalDistRec: Math.Max(1m, document.TotalDistanceKm),
            Ubicaciones: document.Locations.OrderBy(l => l.SequenceOrder).Select(l => new PacUbicacion(
                TipoUbicacion: string.Equals(l.LocationType, "ORIGEN", StringComparison.OrdinalIgnoreCase) ? "Origen" : "Destino",
                RfcRemitenteDestinatario: l.TaxIdRfc,
                NombreRemitenteDestinatario: l.NameOrBusinessName,
                FechaHoraSalidaLlegadaUtc: l.EstimatedDateTimeUtc,
                DistanciaRecorrida: l.DistanceTraveledKm,
                CodigoPostal: l.PostalCode,
                Estado: l.StateCode,
                Municipio: l.MunicipalityName,
                Calle: l.Street,
                Pais: string.IsNullOrWhiteSpace(l.CountryCode) ? "MEX" : l.CountryCode)).ToList(),
            Mercancias: document.Merchandises.Select(m => new PacMercancia(
                BienesTransp: m.SatProductCode,
                Descripcion: m.Description,
                Cantidad: Math.Max(0.01m, m.Quantity),
                ClaveUnidad: m.SatUnitCode,
                PesoEnKg: m.WeightInKg,
                ValorMercancia: m.DeclaredValueAmount,
                Moneda: string.IsNullOrWhiteSpace(m.CurrencyCode) ? "MXN" : m.CurrencyCode)).ToList(),
            Autotransporte: document.FederalTransport == null
                ? new PacAutotransporte("TPAF01", "PENDIENTE", "T3S2", document.VehiclePlates, DateTime.UtcNow.Year)
                : new PacAutotransporte(
                    document.FederalTransport.SctPermitType,
                    document.FederalTransport.SctPermitNumber,
                    document.FederalTransport.VehicleConfigurationSat,
                    document.FederalTransport.LicensePlates,
                    document.FederalTransport.ModelYear),
            Seguros: document.Insurance == null
                ? new PacSeguros("NO_ESPECIFICADO", "NO_ESPECIFICADO")
                : new PacSeguros(
                    document.Insurance.CivilLiabilityInsurer,
                    document.Insurance.CivilLiabilityPolicyNumber),
            FiguraTransporte:
            [
                new PacFiguraTransporte("01", document.OperatorTaxId, "LIC-VIGENTE", document.OperatorName)
            ]);

        return Result<PacTimbradoRequest>.Success(new PacTimbradoRequest(
            Folio: document.Folio,
            Serie: string.IsNullOrWhiteSpace(document.Series) ? "CP" : document.Series,
            FechaEmisionUtc: DateTime.UtcNow,
            RfcEmisor: emisorRfc,
            NombreEmisor: emisorNombre,
            RegimenFiscalEmisor: emisorRegimen,
            LugarExpedicion: emisorCp,
            RfcReceptor: document.ClientTaxId,
            NombreReceptor: document.ClientName,
            DomicilioFiscalReceptor: isTraslado ? emisorCp : receptorCp,
            RegimenFiscalReceptor: "601",
            UsoCFDI: isTraslado ? "S01" : "G03",
            FormaPago: isTraslado ? null : "99",
            MetodoPago: isTraslado ? null : "PPD",
            Moneda: isTraslado ? "XXX" : "MXN",
            TipoDeComprobante: isTraslado ? "T" : "I",
            SubTotal: isTraslado ? 0m : document.SubtotalAmount,
            Total: isTraslado ? 0m : document.TotalAmount,
            TotalImpuestosTrasladados: isTraslado ? 0m : document.TaxIvaAmount,
            TotalImpuestosRetenidos: isTraslado ? 0m : document.TaxRetainedAmount,
            Conceptos:
            [
                new PacConcepto(
                    ClaveProdServ: "78101802",
                    NoIdentificacion: document.TripReferenceFolio,
                    Cantidad: 1m,
                    ClaveUnidad: "E48",
                    Unidad: "Servicio",
                    Descripcion: $"Servicio de transporte de carga {document.Folio}",
                    ValorUnitario: isTraslado ? 0m : document.SubtotalAmount,
                    Importe: isTraslado ? 0m : document.SubtotalAmount,
                    ObjetoImp: isTraslado ? "01" : "02",
                    TrasladoIvaImporte: isTraslado ? 0m : document.TaxIvaAmount,
                    RetencionIvaImporte: isTraslado ? 0m : document.TaxRetainedAmount)
            ],
            CartaPorte: cpData));
    }
}
