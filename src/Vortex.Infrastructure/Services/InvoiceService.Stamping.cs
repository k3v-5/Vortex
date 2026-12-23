using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.PacEmulator.Models;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<InvoiceDetailsDto>> StampAsync(int invoiceId, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Totals)
            .Include(i => i.Items)
            .Include(i => i.CartaPorte)
            .Include(i => i.Timbre)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, ct);

        if (invoice == null)
        {
            return Result<InvoiceDetailsDto>.Failure($"No se encontró la factura con ID {invoiceId}.", "INVOICE_NOT_FOUND");
        }

        if (invoice.Status == "TIMBRADO")
        {
            return Result<InvoiceDetailsDto>.Failure("La factura ya se encuentra timbrada formalmente ante el SAT.", "ALREADY_STAMPED");
        }

        var policy = _policyProvider.GetPolicy<IBillingPolicy>(invoice.CompanyId);
        var validationResult = policy.ValidateForStamping(invoice);
        if (validationResult.IsFailure)
        {
            return Result<InvoiceDetailsDto>.Failure(validationResult.Error, validationResult.ErrorCode);
        }

        var company = await _context.Companies
            .AsNoTracking()
            .Include(c => c.TaxProfile)
            .FirstOrDefaultAsync(c => c.Id == invoice.CompanyId, ct);

        var emisorNombre = company?.BusinessName?.Trim();
        var emisorRfc = company?.Rfc?.Trim();
        if (string.IsNullOrWhiteSpace(emisorRfc) || string.IsNullOrWhiteSpace(emisorNombre))
        {
            return Result<InvoiceDetailsDto>.Failure(
                "La empresa emisora debe tener RFC y razón social configurados antes de timbrar.",
                "COMPANY_TAX_DATA_REQUIRED");
        }
        var emisorRegimen = company?.TaxProfile?.TaxRegime ?? "601";

        var pacConceptos = invoice.Items.Select(item => new PacConcepto(
            ClaveProdServ: item.ProductServiceCode,
            NoIdentificacion: item.ItemCode,
            Cantidad: item.Quantity,
            ClaveUnidad: item.UnitCode,
            Unidad: item.Unit,
            Descripcion: item.Description,
            ValorUnitario: item.UnitPrice,
            Importe: item.Subtotal,
            ObjetoImp: "02",
            TrasladoIvaImporte: item.TaxAmount,
            RetencionIvaImporte: item.RetentionAmount
        )).ToList();

        PacCartaPorteData? pacCpData = BuildPacCartaPorteData(invoice);

        var pacRequest = new PacTimbradoRequest(
            Folio: invoice.Folio,
            Serie: invoice.Serie,
            FechaEmisionUtc: invoice.IssueDateUtc,
            RfcEmisor: emisorRfc,
            NombreEmisor: emisorNombre,
            RegimenFiscalEmisor: emisorRegimen,
            LugarExpedicion: invoice.ExpeditionPlace,
            RfcReceptor: invoice.ClientRfc,
            NombreReceptor: invoice.ClientBusinessName,
            DomicilioFiscalReceptor: invoice.ClientPostalCode,
            RegimenFiscalReceptor: invoice.ClientTaxRegime,
            UsoCFDI: invoice.CfdiUse,
            FormaPago: invoice.PaymentForm,
            MetodoPago: invoice.PaymentMethod,
            Moneda: invoice.Currency,
            TipoDeComprobante: invoice.InvoiceType == "TRASLADO" ? "T" : "I",
            SubTotal: invoice.Totals.Subtotal,
            Total: invoice.Totals.Total,
            TotalImpuestosTrasladados: invoice.Totals.TaxIvaAmount,
            TotalImpuestosRetenidos: invoice.Totals.RetentionIvaAmount,
            Conceptos: pacConceptos,
            CartaPorte: pacCpData
        );

        var timbradoResult = await _pacService.TimbrarCfdiAsync(pacRequest, ct);
        if (timbradoResult.IsFailure)
        {
            return Result<InvoiceDetailsDto>.Failure(timbradoResult.Error, timbradoResult.ErrorCode);
        }

        var res = timbradoResult.Value;

        invoice.MarkAsStamped(
            uuid: res.Uuid,
            stampedAtUtc: res.FechaTimbradoUtc,
            satCertNumber: res.NoCertificadoSAT,
            cfdiStamp: res.SelloCFD,
            satStamp: res.SelloSAT,
            originalString: res.CadenaOriginalSAT,
            qrCode: res.QrCodeString,
            xmlPayload: res.XmlTimbrado
        );

        await _context.SaveChangesAsync(ct);

        return Result<InvoiceDetailsDto>.Success(MapToDetailsDto(invoice));
    }

    public async Task<Result<InvoiceDetailsDto>> CancelAsync(int invoiceId, CancelInvoiceRequestDto dto, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Totals)
            .Include(i => i.Items)
            .Include(i => i.CartaPorte)
            .Include(i => i.Timbre)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, ct);

        if (invoice == null)
        {
            return Result<InvoiceDetailsDto>.Failure($"No se encontró la factura con ID {invoiceId}.", "INVOICE_NOT_FOUND");
        }

        if (invoice.Status != "TIMBRADO" || invoice.Timbre == null)
        {
            return Result<InvoiceDetailsDto>.Failure("Solo se pueden cancelar comprobantes fiscales que ya estén timbrados.", "CANNOT_CANCEL");
        }

        var company = await _context.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == invoice.CompanyId, ct);

        var emisorRfc = company?.Rfc?.Trim();
        if (string.IsNullOrWhiteSpace(emisorRfc))
        {
            return Result<InvoiceDetailsDto>.Failure(
                "La empresa emisora no tiene RFC configurado para cancelar el comprobante.",
                "COMPANY_TAX_DATA_REQUIRED");
        }

        var pacCancelRequest = new PacCancelacionRequest(
            Uuid: invoice.Timbre.Uuid,
            RfcEmisor: emisorRfc,
            RfcReceptor: invoice.ClientRfc,
            Total: invoice.Totals.Total,
            MotivoCancelacion: dto.MotivoCancelacion,
            FolioSustitucion: dto.FolioSustitucion
        );

        var cancelResult = await _pacService.CancelarCfdiAsync(pacCancelRequest, ct);
        if (cancelResult.IsFailure)
        {
            return Result<InvoiceDetailsDto>.Failure(cancelResult.Error, cancelResult.ErrorCode);
        }

        invoice.MarkAsCancelled(
            motivo: dto.MotivoCancelacion,
            acuseXml: cancelResult.Value.AcuseCancelacionXml,
            statusCancelled: cancelResult.Value.EstatusCancelacion
        );

        await _context.SaveChangesAsync(ct);

        return Result<InvoiceDetailsDto>.Success(MapToDetailsDto(invoice));
    }

    private static PacCartaPorteData? BuildPacCartaPorteData(Invoice invoice)
    {
        if (invoice.CartaPorte == null) return null;

        var cp = invoice.CartaPorte;
        return new PacCartaPorteData(
            Version: cp.Version,
            IdCCP: cp.IdCcp,
            TranspInternac: "No",
            TotalDistRec: cp.TotalDistanceKm,
            Ubicaciones:
            [
                new PacUbicacion(
                    TipoUbicacion: "Origen",
                    RfcRemitenteDestinatario: cp.OriginRfc,
                    NombreRemitenteDestinatario: cp.OriginLocation,
                    FechaHoraSalidaLlegadaUtc: cp.DepartureDateUtc,
                    DistanciaRecorrida: 0m,
                    CodigoPostal: cp.OriginPostalCode,
                    Estado: cp.OriginLocation,
                    Municipio: cp.OriginLocation,
                    Calle: cp.OriginLocation
                ),
                new PacUbicacion(
                    TipoUbicacion: "Destino",
                    RfcRemitenteDestinatario: cp.DestinationRfc,
                    NombreRemitenteDestinatario: cp.DestinationLocation,
                    FechaHoraSalidaLlegadaUtc: cp.ArrivalDateUtc,
                    DistanciaRecorrida: cp.TotalDistanceKm,
                    CodigoPostal: cp.DestinationPostalCode,
                    Estado: cp.DestinationLocation,
                    Municipio: cp.DestinationLocation,
                    Calle: cp.DestinationLocation
                )
            ],
            Mercancias:
            [
                new PacMercancia(
                    BienesTransp: "78101802",
                    Descripcion: cp.GoodsDescription,
                    Cantidad: 1m,
                    ClaveUnidad: "XUN",
                    PesoEnKg: cp.WeightInKg,
                    ValorMercancia: invoice.Totals.Subtotal,
                    Moneda: invoice.Currency
                )
            ],
            Autotransporte: new PacAutotransporte(
                PermSCT: cp.SctPermitType,
                NumPermisoSCT: cp.SctPermitNumber,
                ConfigVehicular: cp.VehicleConfig,
                PlacaVM: cp.VehiclePlate,
                AnioModeloVM: cp.VehicleModelYear
            ),
            Seguros: new PacSeguros(
                AseguraRespCivil: cp.InsuranceCompany,
                PolizaRespCivil: cp.InsurancePolicy
            ),
            FiguraTransporte:
            [
                new PacFiguraTransporte(
                    TipoFigura: "01",
                    RfcFigura: cp.OperatorRfc,
                    NumLicencia: cp.OperatorLicense,
                    NombreFigura: cp.OperatorName
                )
            ]
        );
    }
}
