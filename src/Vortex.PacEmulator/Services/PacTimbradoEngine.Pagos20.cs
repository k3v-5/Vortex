using System.Globalization;
using System.Xml.Linq;
using Vortex.PacEmulator.Models;

namespace Vortex.PacEmulator.Services;

public partial class PacTimbradoEngine
{
    private static XElement BuildPagos20Element(PacPagosData pagosData)
    {
        var t = pagosData.Totales;
        var totalesElem = new XElement(Pago20Ns + "Totales");
        AddOptionalAmount(totalesElem, "TotalRetencionesIVA", t.TotalRetencionesIVA);
        AddOptionalAmount(totalesElem, "TotalRetencionesISR", t.TotalRetencionesISR);
        AddOptionalAmount(totalesElem, "TotalRetencionesIEPS", t.TotalRetencionesIEPS);
        AddOptionalAmount(totalesElem, "TotalTrasladosBaseIVA16", t.TotalTrasladosBaseIVA16);
        AddOptionalAmount(totalesElem, "TotalTrasladosImpuestoIVA16", t.TotalTrasladosImpuestoIVA16);
        AddOptionalAmount(totalesElem, "TotalTrasladosBaseIVA8", t.TotalTrasladosBaseIVA8);
        AddOptionalAmount(totalesElem, "TotalTrasladosImpuestoIVA8", t.TotalTrasladosImpuestoIVA8);
        AddOptionalAmount(totalesElem, "TotalTrasladosBaseIVA0", t.TotalTrasladosBaseIVA0);
        AddOptionalAmount(totalesElem, "TotalTrasladosImpuestoIVA0", t.TotalTrasladosImpuestoIVA0);
        AddOptionalAmount(totalesElem, "TotalTrasladosBaseIVAExento", t.TotalTrasladosBaseIVAExento);
        totalesElem.Add(new XAttribute("MontoTotalPagos", t.MontoTotalPagos.ToString("F2", CultureInfo.InvariantCulture)));

        var pagosElem = new XElement(Pago20Ns + "Pagos",
            new XAttribute("Version", string.IsNullOrWhiteSpace(pagosData.Version) ? "2.0" : pagosData.Version.Trim()),
            totalesElem);

        foreach (var p in pagosData.Pagos)
        {
            string monP = p.MonedaP.Trim().ToUpperInvariant();
            var pagoElem = new XElement(Pago20Ns + "Pago",
                new XAttribute("FechaPago", p.FechaPagoUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)),
                new XAttribute("FormaDePagoP", p.FormaDePagoP.Trim()),
                new XAttribute("MonedaP", monP),
                new XAttribute("Monto", p.Monto.ToString("F2", CultureInfo.InvariantCulture))
            );

            if (p.TipoCambioP > 0m)
                pagoElem.Add(new XAttribute("TipoCambioP", p.TipoCambioP.ToString("F4", CultureInfo.InvariantCulture)));
            else if (monP == "MXN")
                pagoElem.Add(new XAttribute("TipoCambioP", "1"));

            AddOptionalString(pagoElem, "NumOperacion", p.NumOperacion);
            AddOptionalString(pagoElem, "RfcEmisorCtaOrd", p.RfcEmisorCtaOrd);
            AddOptionalString(pagoElem, "NomBancoOrdExt", p.NomBancoOrdExt);
            AddOptionalString(pagoElem, "CtaOrdenante", p.CtaOrdenante);
            AddOptionalString(pagoElem, "RfcEmisorCtaBen", p.RfcEmisorCtaBen);
            AddOptionalString(pagoElem, "CtaBeneficiario", p.CtaBeneficiario);

            foreach (var dr in p.DoctosRelacionados)
            {
                var drElem = new XElement(Pago20Ns + "DoctoRelacionado",
                    new XAttribute("IdDocumento", dr.IdDocumento.Trim().ToUpperInvariant()),
                    new XAttribute("MonedaDR", dr.MonedaDR.Trim().ToUpperInvariant()),
                    new XAttribute("EquivalenciaDR", (dr.EquivalenciaDR > 0m ? dr.EquivalenciaDR : 1m).ToString("F4", CultureInfo.InvariantCulture)),
                    new XAttribute("NumParcialidad", dr.NumParcialidad),
                    new XAttribute("ImpSaldoAnt", dr.ImpSaldoAnt.ToString("F2", CultureInfo.InvariantCulture)),
                    new XAttribute("ImpPagado", dr.ImpPagado.ToString("F2", CultureInfo.InvariantCulture)),
                    new XAttribute("ImpSaldoInsoluto", dr.ImpSaldoInsoluto.ToString("F2", CultureInfo.InvariantCulture)),
                    new XAttribute("ObjetoImpDR", dr.ObjetoImpDR.Trim())
                );
                AddOptionalString(drElem, "Serie", dr.Serie);
                AddOptionalString(drElem, "Folio", dr.Folio);

                if (dr.Impuestos != null)
                {
                    var impDr = BuildImpuestosDr(dr.Impuestos);
                    if (impDr != null) drElem.Add(impDr);
                }

                pagoElem.Add(drElem);
            }

            if (p.Impuestos != null)
            {
                var impP = BuildImpuestosP(p.Impuestos);
                if (impP != null) pagoElem.Add(impP);
            }

            pagosElem.Add(pagoElem);
        }

        return pagosElem;
    }

    private static XElement? BuildImpuestosDr(PacImpuestosDR imp)
    {
        bool hasRet = imp.Retenciones is { Count: > 0 };
        bool hasTra = imp.Traslados is { Count: > 0 };
        if (!hasRet && !hasTra) return null;

        var elem = new XElement(Pago20Ns + "ImpuestosDR");
        if (hasRet)
        {
            var rets = new XElement(Pago20Ns + "RetencionesDR");
            foreach (var r in imp.Retenciones!)
            {
                rets.Add(new XElement(Pago20Ns + "RetencionDR",
                    new XAttribute("BaseDR", r.BaseDR.ToString("F2", CultureInfo.InvariantCulture)),
                    new XAttribute("ImpuestoDR", r.ImpuestoDR),
                    new XAttribute("TipoFactorDR", r.TipoFactorDR),
                    new XAttribute("TasaOCuotaDR", r.TasaOCuotaDR.ToString("F6", CultureInfo.InvariantCulture)),
                    new XAttribute("ImporteDR", r.ImporteDR.ToString("F2", CultureInfo.InvariantCulture))));
            }
            elem.Add(rets);
        }

        if (hasTra)
        {
            var tras = new XElement(Pago20Ns + "TrasladosDR");
            foreach (var tr in imp.Traslados!)
            {
                tras.Add(new XElement(Pago20Ns + "TrasladoDR",
                    new XAttribute("BaseDR", tr.BaseDR.ToString("F2", CultureInfo.InvariantCulture)),
                    new XAttribute("ImpuestoDR", tr.ImpuestoDR),
                    new XAttribute("TipoFactorDR", tr.TipoFactorDR),
                    new XAttribute("TasaOCuotaDR", tr.TasaOCuotaDR.ToString("F6", CultureInfo.InvariantCulture)),
                    new XAttribute("ImporteDR", tr.ImporteDR.ToString("F2", CultureInfo.InvariantCulture))));
            }
            elem.Add(tras);
        }

        return elem;
    }

    private static XElement? BuildImpuestosP(PacImpuestosP imp)
    {
        bool hasRet = imp.Retenciones is { Count: > 0 };
        bool hasTra = imp.Traslados is { Count: > 0 };
        if (!hasRet && !hasTra) return null;

        var elem = new XElement(Pago20Ns + "ImpuestosP");
        if (hasRet)
        {
            var rets = new XElement(Pago20Ns + "RetencionesP");
            foreach (var r in imp.Retenciones!)
            {
                rets.Add(new XElement(Pago20Ns + "RetencionP",
                    new XAttribute("ImpuestoP", r.ImpuestoP),
                    new XAttribute("ImporteP", r.ImporteP.ToString("F2", CultureInfo.InvariantCulture))));
            }
            elem.Add(rets);
        }

        if (hasTra)
        {
            var tras = new XElement(Pago20Ns + "TrasladosP");
            foreach (var tr in imp.Traslados!)
            {
                tras.Add(new XElement(Pago20Ns + "TrasladoP",
                    new XAttribute("BaseP", tr.BaseP.ToString("F2", CultureInfo.InvariantCulture)),
                    new XAttribute("ImpuestoP", tr.ImpuestoP),
                    new XAttribute("TipoFactorP", tr.TipoFactorP),
                    new XAttribute("TasaOCuotaP", tr.TasaOCuotaP.ToString("F6", CultureInfo.InvariantCulture)),
                    new XAttribute("ImporteP", tr.ImporteP.ToString("F2", CultureInfo.InvariantCulture))));
            }
            elem.Add(tras);
        }

        return elem;
    }

    private static void AddOptionalAmount(XElement element, string name, decimal amount)
    {
        if (amount > 0m)
            element.Add(new XAttribute(name, amount.ToString("F2", CultureInfo.InvariantCulture)));
    }

    private static void AddOptionalString(XElement element, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            element.Add(new XAttribute(name, value.Trim()));
    }
}
