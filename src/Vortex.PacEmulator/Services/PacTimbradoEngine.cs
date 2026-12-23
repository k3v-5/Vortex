using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Security;
using Vortex.PacEmulator.Validation;

namespace Vortex.PacEmulator.Services;

public partial class PacTimbradoEngine
{
    private static readonly XNamespace CfdiNs = "http://www.sat.gob.mx/cfd/4";
    private static readonly XNamespace XsiNs = "http://www.w3.org/2001/XMLSchema-instance";
    private static readonly XNamespace TfdNs = "http://www.sat.gob.mx/TimbreFiscalDigital";
    private static readonly XNamespace Cp31Ns = "http://www.sat.gob.mx/CartaPorte31";
    private static readonly XNamespace Pago20Ns = "http://www.sat.gob.mx/Pagos20";

    public static ConcurrentDictionary<string, PacStatusResult> SharedStatusRegistry { get; } =
        new(StringComparer.OrdinalIgnoreCase);

    public static ConcurrentDictionary<string, (int? CompanyId, string RfcEmisor)> SharedOwnershipRegistry { get; } =
        new(StringComparer.OrdinalIgnoreCase);

    public static void RegisterTenantOwnership(string uuid, int? companyId, string rfcEmisor)
    {
        if (string.IsNullOrWhiteSpace(uuid))
            return;

        string normalizedUuid = uuid.Trim().ToUpperInvariant();
        string normalizedRfc = (rfcEmisor ?? string.Empty).Trim().ToUpperInvariant();
        SharedOwnershipRegistry[normalizedUuid] = (companyId, normalizedRfc);
    }

    private readonly PacCsdSigner _signer;

    public PacTimbradoEngine(PacCsdOptions? csdOptions = null)
    {
        _signer = new PacCsdSigner(csdOptions);
    }

    public PacTimbradoResult Timbrar(PacTimbradoRequest request, bool validateXml = true)
        => Timbrar(request, validateXml, companyId: null);

    public PacTimbradoResult Timbrar(PacTimbradoRequest request, bool validateXml, int? companyId)
    {
        var uuid = Guid.NewGuid().ToString("D").ToUpperInvariant();
        var fechaTimbradoUtc = DateTime.UtcNow;
        var fechaTimbradoStr = fechaTimbradoUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        var fechaEmisionStr = request.FechaEmisionUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

        string tipo = (request.TipoDeComprobante ?? "I").Trim().ToUpperInvariant();
        string rfcEmisor = request.RfcEmisor.Trim().ToUpperInvariant();
        string rfcReceptor = request.RfcReceptor.Trim().ToUpperInvariant();
        string moneda = (request.Moneda ?? "MXN").Trim().ToUpperInvariant();
        string usoCfdi = (request.UsoCFDI ?? "G03").Trim().ToUpperInvariant();

        string cadenaOriginalCfd = BuildCadenaOriginalCfd(request, tipo, rfcEmisor, rfcReceptor, moneda, usoCfdi, fechaEmisionStr);
        string selloCfd = _signer.SignCfd(cadenaOriginalCfd);

        string cadenaOriginalSat = $"||1.1|{uuid}|{fechaTimbradoStr}|{_signer.RfcProvCertif}|{selloCfd}|{_signer.SatNoCertificado}||";
        string selloSat = _signer.SignSat(cadenaOriginalSat);

        var schemaLocations = new List<string>
        {
            "http://www.sat.gob.mx/cfd/4 http://www.sat.gob.mx/sitio_internet/cfd/4/cfdv40.xsd",
            "http://www.sat.gob.mx/TimbreFiscalDigital http://www.sat.gob.mx/sitio_internet/cfd/TimbreFiscalDigital/TimbreFiscalDigitalv11.xsd"
        };

        var comprobanteXml = new XElement(CfdiNs + "Comprobante",
            new XAttribute(XNamespace.Xmlns + "cfdi", CfdiNs.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", XsiNs.NamespaceName),
            new XAttribute("Version", "4.0"),
            new XAttribute("Serie", string.IsNullOrWhiteSpace(request.Serie) ? "A" : request.Serie.Trim()),
            new XAttribute("Folio", string.IsNullOrWhiteSpace(request.Folio) ? "1" : request.Folio.Trim()),
            new XAttribute("Fecha", fechaEmisionStr),
            new XAttribute("Sello", selloCfd),
            new XAttribute("NoCertificado", _signer.EmisorNoCertificado),
            new XAttribute("Certificado", _signer.EmisorCertBase64),
            new XAttribute("SubTotal", request.SubTotal.ToString("F2", CultureInfo.InvariantCulture)),
            new XAttribute("Moneda", moneda),
            new XAttribute("Total", request.Total.ToString("F2", CultureInfo.InvariantCulture)),
            new XAttribute("TipoDeComprobante", tipo),
            new XAttribute("Exportacion", "01"),
            new XAttribute("LugarExpedicion", request.LugarExpedicion.Trim())
        );

        if (tipo != "T" && tipo != "P")
        {
            comprobanteXml.Add(new XAttribute("FormaPago", string.IsNullOrWhiteSpace(request.FormaPago) ? "99" : request.FormaPago.Trim()));
            comprobanteXml.Add(new XAttribute("MetodoPago", string.IsNullOrWhiteSpace(request.MetodoPago) ? "PPD" : request.MetodoPago.Trim().ToUpperInvariant()));
        }

        comprobanteXml.Add(new XElement(CfdiNs + "Emisor",
            new XAttribute("Rfc", rfcEmisor),
            new XAttribute("Nombre", request.NombreEmisor.Trim()),
            new XAttribute("RegimenFiscal", request.RegimenFiscalEmisor.Trim())
        ));

        comprobanteXml.Add(new XElement(CfdiNs + "Receptor",
            new XAttribute("Rfc", rfcReceptor),
            new XAttribute("Nombre", request.NombreReceptor.Trim()),
            new XAttribute("DomicilioFiscalReceptor", request.DomicilioFiscalReceptor.Trim()),
            new XAttribute("RegimenFiscalReceptor", request.RegimenFiscalReceptor.Trim()),
            new XAttribute("UsoCFDI", usoCfdi)
        ));

        comprobanteXml.Add(BuildConceptosElement(request.Conceptos));

        if (tipo != "T" && tipo != "P" && (request.TotalImpuestosTrasladados > 0m || request.TotalImpuestosRetenidos > 0m))
        {
            comprobanteXml.Add(BuildComprobanteImpuestosElement(request));
        }

        var complementoXml = new XElement(CfdiNs + "Complemento");

        if (request.CartaPorte != null)
        {
            comprobanteXml.Add(new XAttribute(XNamespace.Xmlns + "cartaporte31", Cp31Ns.NamespaceName));
            schemaLocations.Add("http://www.sat.gob.mx/CartaPorte31 http://www.sat.gob.mx/sitio_internet/cfd/CartaPorte/CartaPorte31.xsd");
            complementoXml.Add(BuildCartaPorteElement(request.CartaPorte));
        }

        if (request.Pagos != null)
        {
            comprobanteXml.Add(new XAttribute(XNamespace.Xmlns + "pago20", Pago20Ns.NamespaceName));
            schemaLocations.Add("http://www.sat.gob.mx/Pagos20 http://www.sat.gob.mx/sitio_internet/cfd/Pagos/Pagos20.xsd");
            complementoXml.Add(BuildPagos20Element(request.Pagos));
        }

        comprobanteXml.Add(new XAttribute(XNamespace.Xmlns + "tfd", TfdNs.NamespaceName));
        comprobanteXml.Add(new XAttribute(XsiNs + "schemaLocation", string.Join(" ", schemaLocations)));

        complementoXml.Add(new XElement(TfdNs + "TimbreFiscalDigital",
            new XAttribute("Version", "1.1"),
            new XAttribute("UUID", uuid),
            new XAttribute("FechaTimbrado", fechaTimbradoStr),
            new XAttribute("RfcProvCertif", _signer.RfcProvCertif),
            new XAttribute("SelloCFD", selloCfd),
            new XAttribute("NoCertificadoSAT", _signer.SatNoCertificado),
            new XAttribute("SelloSAT", selloSat)
        ));
        comprobanteXml.Add(complementoXml);

        var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), comprobanteXml);
        string xmlString = doc.ToString();

        if (validateXml)
        {
            var xmlValidation = SatCfdiValidator.ValidateStampedXml(xmlString);
            if (xmlValidation.IsFailure)
            {
                throw new InvalidOperationException($"El XML generado por el emulador PAC incumple las reglas SAT/XSD: {xmlValidation.Error}");
            }
        }

        SharedStatusRegistry[uuid] = new PacStatusResult(
            Uuid: uuid,
            EstadoSat: "Vigente",
            EsCancelable: "Cancelable sin aceptación",
            EstatusCancelacion: "No cancelado",
            FechaConsultaUtc: fechaTimbradoUtc);

        RegisterTenantOwnership(uuid, companyId, rfcEmisor);

        string selloLast8 = selloCfd.Length >= 8 ? selloCfd[^8..] : selloCfd;
        string qrCodeString = $"https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id={uuid}&re={rfcEmisor}&rr={rfcReceptor}&tt={request.Total.ToString("F2", CultureInfo.InvariantCulture)}&fe={selloLast8}";

        return new PacTimbradoResult(
            Success: true,
            Uuid: uuid,
            FechaTimbradoUtc: fechaTimbradoUtc,
            RfcProvCertif: _signer.RfcProvCertif,
            NoCertificadoSAT: _signer.SatNoCertificado,
            SelloCFD: selloCfd,
            SelloSAT: selloSat,
            CadenaOriginalSAT: cadenaOriginalSat,
            QrCodeString: qrCodeString,
            XmlTimbrado: xmlString,
            CodigoRespuestaSat: "200",
            MensajeRespuestaSat: "Comprobante timbrado exitosamente en Emulador PAC Vortex."
        );
    }

    public PacCancelacionResult Cancelar(PacCancelacionRequest request)
    {
        var fechaCancelacionUtc = DateTime.UtcNow;
        var fechaCancelacionStr = fechaCancelacionUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        string normalizedUuid = request.Uuid.Trim().ToUpperInvariant();
        string selloSat = _signer.SignSat($"||CANCEL|{normalizedUuid}|{request.RfcEmisor}|{request.MotivoCancelacion}|{fechaCancelacionStr}||");

        XNamespace satCanNs = "http://cancelacfd.sat.gob.mx";
        var acuseXml = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement(satCanNs + "Acuse",
                new XAttribute(XNamespace.Xmlns + "can", satCanNs.NamespaceName),
                new XAttribute("Fecha", fechaCancelacionStr),
                new XAttribute("RfcEmisor", request.RfcEmisor),
                new XAttribute("CodigoEstatus", "201"),
                new XElement(satCanNs + "Folios",
                    new XElement(satCanNs + "UUID", normalizedUuid),
                    new XElement(satCanNs + "EstatusUUID", "201"),
                    new XElement(satCanNs + "Motivo", request.MotivoCancelacion ?? "02"),
                    new XElement(satCanNs + "FolioSustitucion", request.FolioSustitucion ?? string.Empty),
                    new XElement(satCanNs + "Mensaje", "Cancelado sin aceptación ante SAT Emulado")
                ),
                new XElement(satCanNs + "SelloDigitalSAT", selloSat)
            )
        ).ToString();

        SharedStatusRegistry[normalizedUuid] = new PacStatusResult(
            Uuid: normalizedUuid,
            EstadoSat: "Cancelado",
            EsCancelable: "No cancelable",
            EstatusCancelacion: "Cancelado sin aceptación",
            FechaConsultaUtc: fechaCancelacionUtc);

        return new PacCancelacionResult(
            Success: true,
            Uuid: normalizedUuid,
            EstatusCancelacion: "Cancelado sin aceptación",
            CodigoResultadoSat: "201",
            FechaCancelacionUtc: fechaCancelacionUtc,
            AcuseCancelacionXml: acuseXml,
            Mensaje: "Cancelación procesada y certificada exitosamente en Emulador PAC SAT."
        );
    }

    private static XElement BuildConceptosElement(IReadOnlyList<PacConcepto> conceptos)
    {
        var conceptosXml = new XElement(CfdiNs + "Conceptos");
        foreach (var c in conceptos)
        {
            var conceptoElem = new XElement(CfdiNs + "Concepto",
                new XAttribute("ClaveProdServ", c.ClaveProdServ),
                new XAttribute("Cantidad", c.Cantidad.ToString("F2", CultureInfo.InvariantCulture)),
                new XAttribute("ClaveUnidad", c.ClaveUnidad),
                new XAttribute("Unidad", string.IsNullOrWhiteSpace(c.Unidad) ? "Servicio" : c.Unidad),
                new XAttribute("Descripcion", c.Descripcion),
                new XAttribute("ValorUnitario", c.ValorUnitario.ToString("F2", CultureInfo.InvariantCulture)),
                new XAttribute("Importe", c.Importe.ToString("F2", CultureInfo.InvariantCulture)),
                new XAttribute("ObjetoImp", string.IsNullOrWhiteSpace(c.ObjetoImp) ? "02" : c.ObjetoImp)
            );

            if (!string.IsNullOrWhiteSpace(c.NoIdentificacion))
                conceptoElem.Add(new XAttribute("NoIdentificacion", c.NoIdentificacion));

            if (c.TrasladoIvaImporte > 0m || c.RetencionIvaImporte > 0m)
            {
                var impConcepto = new XElement(CfdiNs + "Impuestos");
                if (c.TrasladoIvaImporte > 0m)
                {
                    impConcepto.Add(new XElement(CfdiNs + "Traslados",
                        new XElement(CfdiNs + "Traslado",
                            new XAttribute("Base", c.Importe.ToString("F2", CultureInfo.InvariantCulture)),
                            new XAttribute("Impuesto", "002"),
                            new XAttribute("TipoFactor", "Tasa"),
                            new XAttribute("TasaOCuota", "0.160000"),
                            new XAttribute("Importe", c.TrasladoIvaImporte.ToString("F2", CultureInfo.InvariantCulture))
                        )
                    ));
                }

                if (c.RetencionIvaImporte > 0m)
                {
                    impConcepto.Add(new XElement(CfdiNs + "Retenciones",
                        new XElement(CfdiNs + "Retencion",
                            new XAttribute("Base", c.Importe.ToString("F2", CultureInfo.InvariantCulture)),
                            new XAttribute("Impuesto", "002"),
                            new XAttribute("TipoFactor", "Tasa"),
                            new XAttribute("TasaOCuota", "0.040000"),
                            new XAttribute("Importe", c.RetencionIvaImporte.ToString("F2", CultureInfo.InvariantCulture))
                        )
                    ));
                }

                conceptoElem.Add(impConcepto);
            }

            conceptosXml.Add(conceptoElem);
        }

        return conceptosXml;
    }

    private static XElement BuildComprobanteImpuestosElement(PacTimbradoRequest request)
    {
        var impuestosXml = new XElement(CfdiNs + "Impuestos");
        if (request.TotalImpuestosRetenidos > 0m)
        {
            impuestosXml.Add(new XAttribute("TotalImpuestosRetenidos", request.TotalImpuestosRetenidos.ToString("F2", CultureInfo.InvariantCulture)));
            impuestosXml.Add(new XElement(CfdiNs + "Retenciones",
                new XElement(CfdiNs + "Retencion",
                    new XAttribute("Impuesto", "002"),
                    new XAttribute("Importe", request.TotalImpuestosRetenidos.ToString("F2", CultureInfo.InvariantCulture))
                )
            ));
        }

        if (request.TotalImpuestosTrasladados > 0m)
        {
            impuestosXml.Add(new XAttribute("TotalImpuestosTrasladados", request.TotalImpuestosTrasladados.ToString("F2", CultureInfo.InvariantCulture)));
            impuestosXml.Add(new XElement(CfdiNs + "Traslados",
                new XElement(CfdiNs + "Traslado",
                    new XAttribute("Base", request.SubTotal.ToString("F2", CultureInfo.InvariantCulture)),
                    new XAttribute("Impuesto", "002"),
                    new XAttribute("TipoFactor", "Tasa"),
                    new XAttribute("TasaOCuota", "0.160000"),
                    new XAttribute("Importe", request.TotalImpuestosTrasladados.ToString("F2", CultureInfo.InvariantCulture))
                )
            ));
        }

        return impuestosXml;
    }

    private string BuildCadenaOriginalCfd(
        PacTimbradoRequest request,
        string tipo,
        string rfcEmisor,
        string rfcReceptor,
        string moneda,
        string usoCfdi,
        string fechaEmisionStr) =>
        $"||4.0|{request.Serie}|{request.Folio}|{fechaEmisionStr}|{_signer.EmisorNoCertificado}|{request.SubTotal.ToString("F2", CultureInfo.InvariantCulture)}|{moneda}|{request.Total.ToString("F2", CultureInfo.InvariantCulture)}|{tipo}|01|{request.LugarExpedicion}|{rfcEmisor}|{request.RegimenFiscalEmisor}|{rfcReceptor}|{request.DomicilioFiscalReceptor}|{usoCfdi}||";
}
