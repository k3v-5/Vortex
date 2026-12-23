using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Vortex.Common.Results;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Security;

namespace Vortex.PacEmulator.Validation;

/// <summary>
/// Validador estricto SAT CFDI 4.0, Carta Porte 3.1, Pagos 2.0 (REP) y Timbre Fiscal Digital 1.1.
/// Ejecuta validación estructural/fiscal de solicitudes y validación XSD + sellos sobre XML timbrados.
/// </summary>
public static class SatCfdiValidator
{
    private static readonly Regex RfcRegex = new(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled);
    private static readonly Regex PostalCodeRegex = new(@"^\d{5}$", RegexOptions.Compiled);
    private static readonly Regex RegimenRegex = new(@"^\d{3}$", RegexOptions.Compiled);
    private static readonly Regex UsoCfdiRegex = new(@"^[A-Z]{1,2}\d{2}$", RegexOptions.Compiled);
    private static readonly Regex TwoDigitCodeRegex = new(@"^\d{2}$", RegexOptions.Compiled);
    private static readonly Regex CurrencyRegex = new(@"^[A-Z]{3}$", RegexOptions.Compiled);
    private static readonly Regex IdCcpRegex = new(@"^CCC[0-9A-Fa-f]{5}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$", RegexOptions.Compiled);

    private static readonly HashSet<string> ValidComprobanteTypes = new(StringComparer.Ordinal) { "I", "E", "T", "N", "P" };
    private static readonly HashSet<string> ValidObjetoImp = new(StringComparer.Ordinal) { "01", "02", "03", "04", "05" };

    private static readonly Lazy<XmlSchemaSet> EmbeddedSchemas = new(LoadEmbeddedSchemas);

    public static Result<bool> ValidateRequest(PacTimbradoRequest? request)
    {
        if (request == null)
            return Fail("La solicitud de timbrado PAC es obligatoria.", "VALIDATION_ERROR");

        string tipo = (request.TipoDeComprobante ?? string.Empty).Trim().ToUpperInvariant();
        if (!ValidComprobanteTypes.Contains(tipo))
            return Fail($"TipoDeComprobante '{request.TipoDeComprobante}' no es válido para CFDI 4.0 (I/E/T/N/P).", "CFDI40100");

        string rfcEmisor = (request.RfcEmisor ?? string.Empty).Trim().ToUpperInvariant();
        string rfcReceptor = (request.RfcReceptor ?? string.Empty).Trim().ToUpperInvariant();
        if (!RfcRegex.IsMatch(rfcEmisor))
            return Fail($"El RFC emisor '{rfcEmisor}' no cumple el patrón SAT.", "CFDI40138");
        if (!RfcRegex.IsMatch(rfcReceptor))
            return Fail($"El RFC receptor '{rfcReceptor}' no cumple el patrón SAT.", "CFDI40145");
        if (string.IsNullOrWhiteSpace(request.NombreEmisor) || string.IsNullOrWhiteSpace(request.NombreReceptor))
            return Fail("NombreEmisor y NombreReceptor son obligatorios en CFDI 4.0.", "CFDI40139");

        if (!PostalCodeRegex.IsMatch((request.LugarExpedicion ?? string.Empty).Trim()))
            return Fail($"LugarExpedicion '{request.LugarExpedicion}' debe ser un código postal de 5 dígitos.", "CFDI40120");
        if (!PostalCodeRegex.IsMatch((request.DomicilioFiscalReceptor ?? string.Empty).Trim()))
            return Fail($"DomicilioFiscalReceptor '{request.DomicilioFiscalReceptor}' debe ser un código postal de 5 dígitos.", "CFDI40147");

        if (!RegimenRegex.IsMatch((request.RegimenFiscalEmisor ?? string.Empty).Trim()))
            return Fail($"RegimenFiscalEmisor '{request.RegimenFiscalEmisor}' es inválido.", "CFDI40141");
        if (!RegimenRegex.IsMatch((request.RegimenFiscalReceptor ?? string.Empty).Trim()))
            return Fail($"RegimenFiscalReceptor '{request.RegimenFiscalReceptor}' es inválido.", "CFDI40158");
        if (!UsoCfdiRegex.IsMatch((request.UsoCFDI ?? string.Empty).Trim().ToUpperInvariant()))
            return Fail($"UsoCFDI '{request.UsoCFDI}' es inválido.", "CFDI40161");

        if (request.Conceptos == null || request.Conceptos.Count == 0)
            return Fail("El comprobante debe contener al menos un concepto.", "CFDI40164");

        foreach (var c in request.Conceptos)
        {
            if (string.IsNullOrWhiteSpace(c.ClaveProdServ) || string.IsNullOrWhiteSpace(c.ClaveUnidad) || string.IsNullOrWhiteSpace(c.Descripcion))
                return Fail("Cada concepto requiere ClaveProdServ, ClaveUnidad y Descripcion.", "CFDI40165");
            if (c.Cantidad <= 0m || c.ValorUnitario < 0m || c.Importe < 0m)
                return Fail($"Concepto '{c.Descripcion}' tiene cantidades o importes inválidos.", "CFDI40166");
            if (!ValidObjetoImp.Contains((c.ObjetoImp ?? string.Empty).Trim()))
                return Fail($"Concepto '{c.Descripcion}' tiene ObjetoImp inválido '{c.ObjetoImp}'.", "CFDI40171");
        }

        string moneda = (request.Moneda ?? string.Empty).Trim().ToUpperInvariant();
        if (!CurrencyRegex.IsMatch(moneda))
            return Fail($"Moneda '{request.Moneda}' debe tener código ISO de 3 letras.", "CFDI40113");

        if (tipo is "I" or "E" or "N")
        {
            if (moneda == "XXX")
                return Fail($"Los comprobantes tipo '{tipo}' no pueden usar moneda 'XXX'.", "CFDI40114");
            if (request.SubTotal < 0m || request.Total <= 0m)
                return Fail($"El comprobante tipo '{tipo}' debe tener Total mayor a cero.", "CFDI40119");
            if (!TwoDigitCodeRegex.IsMatch((request.FormaPago ?? string.Empty).Trim()))
                return Fail($"FormaPago '{request.FormaPago}' es obligatoria para comprobantes tipo '{tipo}'.", "CFDI40103");
            string metodo = (request.MetodoPago ?? string.Empty).Trim().ToUpperInvariant();
            if (metodo is not ("PUE" or "PPD"))
                return Fail($"MetodoPago '{request.MetodoPago}' debe ser PUE o PPD para comprobantes tipo '{tipo}'.", "CFDI40123");
        }
        else if (tipo == "T")
        {
            if (!string.IsNullOrWhiteSpace(request.FormaPago) || !string.IsNullOrWhiteSpace(request.MetodoPago))
                return Fail("El CFDI de Traslado (T) no debe incluir FormaPago ni MetodoPago.", "CFDI40104");
            if (moneda != "XXX" || request.SubTotal != 0m || request.Total != 0m || request.TotalImpuestosTrasladados != 0m || request.TotalImpuestosRetenidos != 0m)
                return Fail("El CFDI de Traslado (T) requiere Moneda='XXX', SubTotal=0, Total=0 y cero impuestos.", "CFDI40108");
        }
        else if (tipo == "P")
        {
            if (!string.IsNullOrWhiteSpace(request.FormaPago) || !string.IsNullOrWhiteSpace(request.MetodoPago))
                return Fail("El CFDI de Pago (P) no debe incluir FormaPago ni MetodoPago en el nodo Comprobante.", "CFDI40169");
            if (moneda != "XXX" || request.SubTotal != 0m || request.Total != 0m || request.TotalImpuestosTrasladados != 0m || request.TotalImpuestosRetenidos != 0m)
                return Fail("El CFDI de Pago (P) requiere Moneda='XXX', SubTotal=0, Total=0 y cero impuestos en Comprobante.", "CRP20102");
            if (!string.Equals(request.UsoCFDI?.Trim(), "CP01", StringComparison.OrdinalIgnoreCase))
                return Fail("El CFDI de Pago (P) requiere UsoCFDI='CP01'.", "CRP20105");
            if (request.Conceptos.Count != 1 || request.Conceptos[0].ClaveProdServ != "84111506" || request.Conceptos[0].ClaveUnidad != "ACT" || request.Conceptos[0].ObjetoImp != "01" || request.Conceptos[0].Importe != 0m)
                return Fail("El CFDI de Pago (P) requiere exactamente un concepto 84111506 / ACT / ObjetoImp='01' con Importe=0.", "CRP20110");

            var pagosRes = ValidatePagos20(request.Pagos);
            if (pagosRes.IsFailure) return pagosRes;
        }

        if (request.CartaPorte != null)
        {
            var cpRes = ValidateCartaPorte31(request.CartaPorte);
            if (cpRes.IsFailure) return cpRes;
        }

        return Result<bool>.Success(true);
    }

    private static Result<bool> ValidatePagos20(PacPagosData? pagos)
    {
        if (pagos == null)
            return Fail("El CFDI tipo 'P' requiere el complemento Pagos 2.0.", "CRP20101");
        if (!string.Equals(pagos.Version?.Trim(), "2.0", StringComparison.Ordinal))
            return Fail($"La versión del complemento Pagos debe ser '2.0' (recibida '{pagos.Version}').", "CRP20103");
        if (pagos.Totales == null || pagos.Totales.MontoTotalPagos <= 0m)
            return Fail("Pagos 2.0 requiere Totales.MontoTotalPagos mayor a cero.", "CRP20120");
        if (pagos.Pagos == null || pagos.Pagos.Count == 0)
            return Fail("Pagos 2.0 debe incluir al menos un nodo Pago.", "CRP20121");

        decimal sumMxn = 0m;
        foreach (var p in pagos.Pagos)
        {
            if (p.Monto <= 0m)
                return Fail("Cada Pago en REP 2.0 debe tener Monto mayor a cero.", "CRP20202");
            string fp = (p.FormaDePagoP ?? string.Empty).Trim();
            if (!TwoDigitCodeRegex.IsMatch(fp) || fp == "99")
                return Fail($"FormaDePagoP '{p.FormaDePagoP}' es inválida en Pagos 2.0 (no se permite '99').", "CRP20201");
            string monP = (p.MonedaP ?? string.Empty).Trim().ToUpperInvariant();
            if (!CurrencyRegex.IsMatch(monP) || monP == "XXX")
                return Fail($"MonedaP '{p.MonedaP}' es inválida en Pagos 2.0.", "CRP20203");
            if (p.DoctosRelacionados == null || p.DoctosRelacionados.Count == 0)
                return Fail("Cada Pago en REP 2.0 requiere al menos un DoctoRelacionado.", "CRP20205");

            decimal tc = monP == "MXN" ? 1m : (p.TipoCambioP > 0m ? p.TipoCambioP : 1m);
            sumMxn += Math.Round(p.Monto * tc, 2, MidpointRounding.AwayFromZero);

            foreach (var doc in p.DoctosRelacionados)
            {
                if (!Guid.TryParse(doc.IdDocumento?.Trim(), out _))
                    return Fail($"DoctoRelacionado.IdDocumento '{doc.IdDocumento}' no es un UUID válido.", "CRP20210");
                if (doc.NumParcialidad < 1 || doc.ImpSaldoAnt <= 0m || doc.ImpPagado <= 0m || doc.ImpSaldoInsoluto < 0m)
                    return Fail($"DoctoRelacionado '{doc.IdDocumento}' tiene importes o parcialidad inválidos.", "CRP20212");
                if (Math.Abs((doc.ImpSaldoAnt - doc.ImpPagado) - doc.ImpSaldoInsoluto) > 0.02m)
                    return Fail($"DoctoRelacionado '{doc.IdDocumento}' incumple ImpSaldoInsoluto = ImpSaldoAnt - ImpPagado.", "CRP20215");
                string monDr = (doc.MonedaDR ?? string.Empty).Trim().ToUpperInvariant();
                if (!CurrencyRegex.IsMatch(monDr) || monDr == "XXX")
                    return Fail($"MonedaDR '{doc.MonedaDR}' es inválida.", "CRP20213");
                if (!ValidObjetoImp.Contains((doc.ObjetoImpDR ?? string.Empty).Trim()))
                    return Fail($"ObjetoImpDR '{doc.ObjetoImpDR}' es inválido.", "CRP20216");
            }
        }

        if (Math.Abs(sumMxn - pagos.Totales.MontoTotalPagos) > 0.05m)
            return Fail($"MontoTotalPagos ({pagos.Totales.MontoTotalPagos:F2}) no coincide con la suma de pagos ({sumMxn:F2}).", "CRP20125");

        return Result<bool>.Success(true);
    }

    private static Result<bool> ValidateCartaPorte31(PacCartaPorteData cp)
    {
        if (!string.Equals(cp.Version?.Trim(), "3.1", StringComparison.Ordinal))
            return Fail($"La versión de Carta Porte debe ser '3.1' (recibida '{cp.Version}').", "CP31101");
        if (string.IsNullOrWhiteSpace(cp.IdCCP) || !IdCcpRegex.IsMatch(cp.IdCCP.Trim()))
            return Fail($"IdCCP '{cp.IdCCP}' debe iniciar con 'CCC' seguido de formato UUID (36 caracteres).", "CP31102");
        if (cp.TranspInternac is not ("Sí" or "Si" or "No"))
            return Fail($"TranspInternac '{cp.TranspInternac}' debe ser 'Sí' o 'No'.", "CP31103");
        if (cp.TotalDistRec <= 0m)
            return Fail("CartaPorte.TotalDistRec debe ser mayor a cero.", "CP31104");
        if (cp.Ubicaciones == null || cp.Ubicaciones.Count < 2)
            return Fail("Carta Porte 3.1 requiere al menos dos ubicaciones (Origen y Destino).", "CP31110");

        bool hasOrigin = cp.Ubicaciones.Any(u => string.Equals(u.TipoUbicacion, "Origen", StringComparison.OrdinalIgnoreCase));
        bool hasDest = cp.Ubicaciones.Any(u => string.Equals(u.TipoUbicacion, "Destino", StringComparison.OrdinalIgnoreCase));
        if (!hasOrigin || !hasDest)
            return Fail("Carta Porte 3.1 requiere al menos una ubicación Origen y una Destino.", "CP31111");

        foreach (var u in cp.Ubicaciones)
        {
            if (!RfcRegex.IsMatch((u.RfcRemitenteDestinatario ?? string.Empty).Trim().ToUpperInvariant()))
                return Fail($"RFCRemitenteDestinatario '{u.RfcRemitenteDestinatario}' inválido en ubicación '{u.TipoUbicacion}'.", "CP31112");
            string pais = (u.Pais ?? string.Empty).Trim().ToUpperInvariant();
            if (!CurrencyRegex.IsMatch(pais))
                return Fail($"Domicilio.Pais '{u.Pais}' debe ser código de país de 3 letras (ej. MEX).", "CP31113");
            if (string.IsNullOrWhiteSpace(u.Estado) || string.IsNullOrWhiteSpace(u.CodigoPostal))
                return Fail($"Ubicación '{u.TipoUbicacion}' requiere Estado y CodigoPostal.", "CP31114");
            if (pais == "MEX" && !PostalCodeRegex.IsMatch(u.CodigoPostal.Trim()))
                return Fail($"CodigoPostal '{u.CodigoPostal}' inválido para México en ubicación '{u.TipoUbicacion}'.", "CP31115");
        }

        if (cp.Mercancias == null || cp.Mercancias.Count == 0 || cp.Mercancias.Any(m => m.PesoEnKg <= 0m || m.Cantidad <= 0m || string.IsNullOrWhiteSpace(m.BienesTransp)))
            return Fail("Carta Porte 3.1 requiere al menos una mercancía con BienesTransp, Cantidad > 0 y PesoEnKg > 0.", "CP31120");
        if (cp.Autotransporte == null || string.IsNullOrWhiteSpace(cp.Autotransporte.PermSCT) || string.IsNullOrWhiteSpace(cp.Autotransporte.NumPermisoSCT) ||
            string.IsNullOrWhiteSpace(cp.Autotransporte.ConfigVehicular) || string.IsNullOrWhiteSpace(cp.Autotransporte.PlacaVM) || cp.Autotransporte.AnioModeloVM < 1950)
            return Fail("Carta Porte 3.1 requiere Autotransporte completo (PermSCT, NumPermisoSCT, ConfigVehicular, PlacaVM, AnioModeloVM).", "CP31130");
        if (cp.Seguros == null || string.IsNullOrWhiteSpace(cp.Seguros.AseguraRespCivil) || string.IsNullOrWhiteSpace(cp.Seguros.PolizaRespCivil))
            return Fail("Carta Porte 3.1 requiere póliza y aseguradora de responsabilidad civil.", "CP31135");
        if (cp.FiguraTransporte == null || cp.FiguraTransporte.Count == 0)
            return Fail("Carta Porte 3.1 requiere al menos una FiguraTransporte.", "CP31140");

        foreach (var fig in cp.FiguraTransporte)
        {
            if (!RfcRegex.IsMatch((fig.RfcFigura ?? string.Empty).Trim().ToUpperInvariant()) || string.IsNullOrWhiteSpace(fig.NombreFigura))
                return Fail($"FiguraTransporte '{fig.NombreFigura}' requiere RFCFigura y NombreFigura válidos.", "CP31141");
            if (fig.TipoFigura == "01" && string.IsNullOrWhiteSpace(fig.NumLicencia))
                return Fail("La figura operador ('01') requiere NumLicencia.", "CP31142");
        }

        return Result<bool>.Success(true);
    }

    public static Result<bool> ValidateStampedXml(string xmlTimbrado)
    {
        if (string.IsNullOrWhiteSpace(xmlTimbrado))
            return Fail("El XML timbrado está vacío.", "SAT_EMPTY_XML");

        XDocument doc;
        try
        {
            doc = XDocument.Parse(xmlTimbrado);
        }
        catch (XmlException ex)
        {
            return Fail($"XML mal formado: {ex.Message}", "SAT_INVALID_XML");
        }

        var xsdErrors = new List<string>();
        doc.Validate(EmbeddedSchemas.Value, (_, e) =>
        {
            if (e.Severity == XmlSeverityType.Error)
                xsdErrors.Add(e.Message);
        });

        if (xsdErrors.Count > 0)
            return Fail($"XML no cumple esquemas XSD SAT: {string.Join(" | ", xsdErrors.Take(3))}", "SAT_XSD_VALIDATION_FAILED");

        XNamespace cfdiNs = "http://www.sat.gob.mx/cfd/4";
        XNamespace tfdNs = "http://www.sat.gob.mx/TimbreFiscalDigital";
        XNamespace pago20Ns = "http://www.sat.gob.mx/Pagos20";

        var root = doc.Root;
        if (root == null || root.Name != cfdiNs + "Comprobante")
            return Fail("El nodo raíz debe ser cfdi:Comprobante.", "SAT_INVALID_ROOT");

        string tipo = root.Attribute("TipoDeComprobante")?.Value ?? string.Empty;
        if (tipo is "T" or "P")
        {
            if (root.Attribute("FormaPago") != null || root.Attribute("MetodoPago") != null)
                return Fail($"Comprobante tipo '{tipo}' no debe incluir FormaPago ni MetodoPago.", "CFDI40169");
        }

        if (tipo == "P" && !root.Descendants(pago20Ns + "Pagos").Any())
            return Fail("El CFDI tipo 'P' debe contener el nodo pago20:Pagos.", "CRP20101");

        string certBase64 = root.Attribute("Certificado")?.Value ?? string.Empty;
        if (!PacCsdSigner.TryParseCertificate(certBase64, out var cert))
            return Fail("Comprobante/@Certificado no contiene un certificado X.509 válido.", "CFDI40_INVALID_CERT");
        cert?.Dispose();

        string selloCfd = root.Attribute("Sello")?.Value ?? string.Empty;
        if (!PacCsdSigner.IsValidRsaSignatureFormat(selloCfd))
            return Fail("Comprobante/@Sello no tiene formato de firma RSA válida.", "CFDI40_INVALID_SEAL");

        var tfd = root.Descendants(tfdNs + "TimbreFiscalDigital").FirstOrDefault();
        if (tfd == null)
            return Fail("El XML carece del nodo tfd:TimbreFiscalDigital.", "TFD_MISSING");

        string? uuid = tfd.Attribute("UUID")?.Value;
        string? tfdSelloCfd = tfd.Attribute("SelloCFD")?.Value;
        string? tfdSelloSat = tfd.Attribute("SelloSAT")?.Value;

        if (!Guid.TryParse(uuid, out _))
            return Fail("TimbreFiscalDigital/@UUID no es un GUID válido.", "TFD_INVALID_UUID");
        if (!string.Equals(selloCfd, tfdSelloCfd, StringComparison.Ordinal))
            return Fail("Comprobante/@Sello no coincide con TimbreFiscalDigital/@SelloCFD.", "TFD_SEAL_MISMATCH");
        if (!PacCsdSigner.IsValidRsaSignatureFormat(tfdSelloSat))
            return Fail("TimbreFiscalDigital/@SelloSAT no tiene formato de firma RSA válida.", "TFD_INVALID_SEAL");

        return Result<bool>.Success(true);
    }

    public static Result<bool> ValidateResult(PacTimbradoResult? result)
    {
        if (result == null || !result.Success)
            return Fail("El resultado del PAC indica fallo en el timbrado.", "PAC_INVALID_RESPONSE");
        if (!Guid.TryParse(result.Uuid, out _))
            return Fail("El UUID devuelto por el PAC no es un GUID válido.", "PAC_INVALID_UUID");
        if (!PacCsdSigner.IsValidRsaSignatureFormat(result.SelloCFD) || !PacCsdSigner.IsValidRsaSignatureFormat(result.SelloSAT))
            return Fail("Los sellos digitales devueltos por el PAC no son firmas RSA válidas.", "PAC_INVALID_SEAL");

        var xmlRes = ValidateStampedXml(result.XmlTimbrado);
        if (xmlRes.IsFailure)
            return xmlRes;

        var doc = XDocument.Parse(result.XmlTimbrado);
        XNamespace tfdNs = "http://www.sat.gob.mx/TimbreFiscalDigital";
        var tfd = doc.Descendants(tfdNs + "TimbreFiscalDigital").First();
        if (!string.Equals(tfd.Attribute("UUID")?.Value, result.Uuid, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(tfd.Attribute("SelloSAT")?.Value, result.SelloSAT, StringComparison.Ordinal))
        {
            return Fail("Los metadatos del resultado PAC no coinciden con TimbreFiscalDigital del XML.", "PAC_TFD_MISMATCH");
        }

        return Result<bool>.Success(true);
    }

    private static XmlSchemaSet LoadEmbeddedSchemas()
    {
        var schemaSet = new XmlSchemaSet();
        var assembly = Assembly.GetExecutingAssembly();
        foreach (var resourceName in assembly.GetManifestResourceNames().Where(n => n.EndsWith(".xsd", StringComparison.OrdinalIgnoreCase)))
        {
            using Stream? stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null) continue;
            using var reader = XmlReader.Create(stream);
            schemaSet.Add(null, reader);
        }

        schemaSet.Compile();
        return schemaSet;
    }

    private static Result<bool> Fail(string message, string code) =>
        Result<bool>.Failure(message, code);
}
