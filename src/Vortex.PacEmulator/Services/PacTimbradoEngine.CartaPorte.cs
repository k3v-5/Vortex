using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Vortex.PacEmulator.Models;

namespace Vortex.PacEmulator.Services;

public partial class PacTimbradoEngine
{
    private static XElement BuildCartaPorteElement(PacCartaPorteData cp)
    {
        string idCcp = string.IsNullOrWhiteSpace(cp.IdCCP)
            ? $"CCC{Guid.NewGuid().ToString("D")[3..].ToUpperInvariant()}"
            : cp.IdCCP.Trim().ToUpperInvariant();

        var cartaPorteXml = new XElement(Cp31Ns + "CartaPorte",
            new XAttribute("Version", string.IsNullOrWhiteSpace(cp.Version) ? "3.1" : cp.Version.Trim()),
            new XAttribute("IdCCP", idCcp),
            new XAttribute("TranspInternac", string.IsNullOrWhiteSpace(cp.TranspInternac) ? "No" : cp.TranspInternac.Trim()),
            new XAttribute("TotalDistRec", cp.TotalDistRec.ToString("F2", CultureInfo.InvariantCulture))
        );

        var ubicacionesXml = new XElement(Cp31Ns + "Ubicaciones");
        foreach (var u in cp.Ubicaciones)
        {
            var ubElem = new XElement(Cp31Ns + "Ubicacion",
                new XAttribute("TipoUbicacion", u.TipoUbicacion),
                new XAttribute("RFCRemitenteDestinatario", u.RfcRemitenteDestinatario.Trim().ToUpperInvariant()),
                new XAttribute("NombreRemitenteDestinatario", u.NombreRemitenteDestinatario.Trim()),
                new XAttribute("FechaHoraSalidaLlegada", u.FechaHoraSalidaLlegadaUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))
            );
            if (u.DistanciaRecorrida > 0m)
            {
                ubElem.Add(new XAttribute("DistanciaRecorrida", u.DistanciaRecorrida.ToString("F2", CultureInfo.InvariantCulture)));
            }

            var domicilio = new XElement(Cp31Ns + "Domicilio",
                new XAttribute("Estado", u.Estado.Trim()),
                new XAttribute("Pais", string.IsNullOrWhiteSpace(u.Pais) ? "MEX" : u.Pais.Trim().ToUpperInvariant()),
                new XAttribute("CodigoPostal", u.CodigoPostal.Trim())
            );
            if (!string.IsNullOrWhiteSpace(u.Calle))
                domicilio.Add(new XAttribute("Calle", u.Calle.Trim()));
            if (!string.IsNullOrWhiteSpace(u.Municipio))
                domicilio.Add(new XAttribute("Municipio", u.Municipio.Trim()));

            ubElem.Add(domicilio);
            ubicacionesXml.Add(ubElem);
        }
        cartaPorteXml.Add(ubicacionesXml);

        decimal pesoBrutoTotal = cp.Mercancias.Sum(m => m.PesoEnKg);
        var mercanciasXml = new XElement(Cp31Ns + "Mercancias",
            new XAttribute("PesoBrutoTotal", pesoBrutoTotal.ToString("F2", CultureInfo.InvariantCulture)),
            new XAttribute("UnidadPeso", "KGM"),
            new XAttribute("NumTotalMercancias", cp.Mercancias.Count)
        );

        foreach (var m in cp.Mercancias)
        {
            var mercElem = new XElement(Cp31Ns + "Mercancia",
                new XAttribute("BienesTransp", m.BienesTransp.Trim()),
                new XAttribute("Descripcion", m.Descripcion.Trim()),
                new XAttribute("Cantidad", m.Cantidad.ToString("F2", CultureInfo.InvariantCulture)),
                new XAttribute("ClaveUnidad", m.ClaveUnidad.Trim()),
                new XAttribute("PesoEnKg", m.PesoEnKg.ToString("F2", CultureInfo.InvariantCulture))
            );
            if (m.ValorMercancia > 0m)
            {
                mercElem.Add(new XAttribute("ValorMercancia", m.ValorMercancia.ToString("F2", CultureInfo.InvariantCulture)));
                mercElem.Add(new XAttribute("Moneda", string.IsNullOrWhiteSpace(m.Moneda) ? "MXN" : m.Moneda.Trim().ToUpperInvariant()));
            }
            mercanciasXml.Add(mercElem);
        }

        var auto = cp.Autotransporte;
        decimal pesoBrutoVehicular = auto.PesoBrutoVehicular > 0m
            ? auto.PesoBrutoVehicular
            : Math.Max(1m, Math.Round(pesoBrutoTotal / 1000m, 2, MidpointRounding.AwayFromZero));

        var autotransporteXml = new XElement(Cp31Ns + "Autotransporte",
            new XAttribute("PermSCT", auto.PermSCT.Trim()),
            new XAttribute("NumPermisoSCT", auto.NumPermisoSCT.Trim()),
            new XElement(Cp31Ns + "IdentificacionVehicular",
                new XAttribute("ConfigVehicular", auto.ConfigVehicular.Trim()),
                new XAttribute("PesoBrutoVehicular", pesoBrutoVehicular.ToString("F2", CultureInfo.InvariantCulture)),
                new XAttribute("PlacaVM", auto.PlacaVM.Trim()),
                new XAttribute("AnioModeloVM", auto.AnioModeloVM)
            ),
            new XElement(Cp31Ns + "Seguros",
                new XAttribute("AseguraRespCivil", cp.Seguros.AseguraRespCivil.Trim()),
                new XAttribute("PolizaRespCivil", cp.Seguros.PolizaRespCivil.Trim())
            )
        );
        mercanciasXml.Add(autotransporteXml);
        cartaPorteXml.Add(mercanciasXml);

        var figuraXml = new XElement(Cp31Ns + "FiguraTransporte");
        foreach (var fig in cp.FiguraTransporte)
        {
            var tipoElem = new XElement(Cp31Ns + "TiposFigura",
                new XAttribute("TipoFigura", string.IsNullOrWhiteSpace(fig.TipoFigura) ? "01" : fig.TipoFigura.Trim()),
                new XAttribute("RFCFigura", fig.RfcFigura.Trim().ToUpperInvariant()),
                new XAttribute("NombreFigura", fig.NombreFigura.Trim())
            );
            if (!string.IsNullOrWhiteSpace(fig.NumLicencia))
                tipoElem.Add(new XAttribute("NumLicencia", fig.NumLicencia.Trim()));

            figuraXml.Add(tipoElem);
        }
        cartaPorteXml.Add(figuraXml);

        return cartaPorteXml;
    }
}
