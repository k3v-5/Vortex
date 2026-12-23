using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;
using FluentAssertions;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Services;
using Xunit;

namespace Vortex.Tests.PacEmulator;

public class PacTimbradoEmulatorTests
{
    private readonly PacTimbradoEmulatorService _service = new();

    [Fact]
    public async Task TimbrarCfdiAsync_WithValidRequest_ShouldReturnSuccessfulTimbradoWithSatXml()
    {

        var request = new PacTimbradoRequest(
            Folio: "FACT-1001",
            Serie: "A",
            FechaEmisionUtc: DateTime.UtcNow,
            RfcEmisor: "TIE120401ABC",
            NombreEmisor: "TRANSPORTES INTERNACIONALES VORTEX SA DE CV",
            RegimenFiscalEmisor: "601",
            LugarExpedicion: "64000",
            RfcReceptor: "APM920310XYZ",
            NombreReceptor: "ACEROS Y PERFILES MONTERREY SA DE CV",
            DomicilioFiscalReceptor: "64000",
            RegimenFiscalReceptor: "601",
            UsoCFDI: "G03",
            FormaPago: "03",
            MetodoPago: "PPD",
            Moneda: "MXN",
            TipoDeComprobante: "I",
            SubTotal: 50000m,
            Total: 56000m,
            TotalImpuestosTrasladados: 8000m,
            TotalImpuestosRetenidos: 2000m,
            Conceptos: new List<PacConcepto>
            {
                new(
                    ClaveProdServ: "78101802",
                    NoIdentificacion: "SRV-01",
                    Cantidad: 1m,
                    ClaveUnidad: "E48",
                    Unidad: "Servicio",
                    Descripcion: "Flete de carga pesada Monterrey - México DF",
                    ValorUnitario: 50000m,
                    Importe: 50000m,
                    ObjetoImp: "02",
                    TrasladoIvaImporte: 8000m,
                    RetencionIvaImporte: 2000m
                )
            }
        );

        var result = await _service.TimbrarCfdiAsync(request);

        result.IsSuccess.Should().BeTrue();
        var data = result.Value;
        data.Success.Should().BeTrue();
        data.Uuid.Should().NotBeNullOrWhiteSpace();
        Guid.TryParse(data.Uuid, out _).Should().BeTrue();
        data.SelloCFD.Should().NotBeNullOrWhiteSpace();
        data.SelloSAT.Should().NotBeNullOrWhiteSpace();
        data.CadenaOriginalSAT.Should().Contain(data.Uuid);
        data.QrCodeString.Should().Contain(data.Uuid);
        data.NoCertificadoSAT.Should().Be("30001000000400002434");
        data.CodigoRespuestaSat.Should().Be("200");

        data.XmlTimbrado.Should().NotBeNullOrWhiteSpace();
        var xDoc = XDocument.Parse(data.XmlTimbrado);
        var root = xDoc.Root;
        root.Should().NotBeNull();
        root!.Name.LocalName.Should().Be("Comprobante");
        root.Attribute("Version")!.Value.Should().Be("4.0");
        root.Attribute("Total")!.Value.Should().Be("56000.00");

        var tfd = root.Descendants().FirstOrDefault(e => e.Name.LocalName == "TimbreFiscalDigital");
        tfd.Should().NotBeNull();
        tfd!.Attribute("Version")!.Value.Should().Be("1.1");
        tfd.Attribute("UUID")!.Value.Should().Be(data.Uuid);
    }

    [Fact]
    public async Task TimbrarCfdiAsync_WithComplementoCartaPorte31_ShouldIncludeCartaPorteNodeInXml()
    {

        var cartaPorte = new PacCartaPorteData(
            Version: "3.1",
            IdCCP: "CCC12345-6789-ABCD-EF01-23456789ABCD",
            TranspInternac: "No",
            TotalDistRec: 450.5m,
            Ubicaciones: new List<PacUbicacion>
            {
                new("Origen", "TIE120401ABC", "Patio Monterrey", DateTime.UtcNow, 0m, "64000", "Nuevo Leon", "Monterrey", "Av. Felix U. Gomez"),
                new("Destino", "APM920310XYZ", "Planta Saltillo", DateTime.UtcNow.AddHours(4), 450.5m, "25000", "Coahuila", "Saltillo", "Parque Ramos Arizpe")
            },
            Mercancias: new List<PacMercancia>
            {
                new("78101802", "Rollos de Acero Galvanizado", 10m, "H87", 22500m, 50000m, "MXN")
            },
            Autotransporte: new PacAutotransporte("TPAF01", "SCT-998877", "T3S2", "55-AA-99", 2024),
            Seguros: new PacSeguros("Qualitas", "POL-98765"),
            FiguraTransporte: new List<PacFiguraTransporte>
            {
                new("01", "HEGR850101XYZ", "FED-123456", "Hector Gonzalez Ramos")
            }
        );

        var request = new PacTimbradoRequest(
            Folio: "CP-3001",
            Serie: "CP",
            FechaEmisionUtc: DateTime.UtcNow,
            RfcEmisor: "TIE120401ABC",
            NombreEmisor: "TRANSPORTES INTERNACIONALES VORTEX SA DE CV",
            RegimenFiscalEmisor: "601",
            LugarExpedicion: "64000",
            RfcReceptor: "APM920310XYZ",
            NombreReceptor: "ACEROS Y PERFILES MONTERREY SA DE CV",
            DomicilioFiscalReceptor: "64000",
            RegimenFiscalReceptor: "601",
            UsoCFDI: "G03",
            FormaPago: "03",
            MetodoPago: "PPD",
            Moneda: "MXN",
            TipoDeComprobante: "I",
            SubTotal: 30000m,
            Total: 33600m,
            TotalImpuestosTrasladados: 4800m,
            TotalImpuestosRetenidos: 1200m,
            Conceptos: new List<PacConcepto>
            {
                new("78101802", "SRV-CP", 1m, "E48", "Servicio", "Transporte de acero", 30000m, 30000m, "02", 4800m, 1200m)
            },
            CartaPorte: cartaPorte
        );

        var result = await _service.TimbrarCfdiAsync(request);

        result.IsSuccess.Should().BeTrue();
        var xDoc = XDocument.Parse(result.Value.XmlTimbrado);

        var cpNode = xDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "CartaPorte");
        cpNode.Should().NotBeNull();
        cpNode!.Attribute("Version")!.Value.Should().Be("3.1");
        cpNode.Attribute("IdCCP")!.Value.Should().Be("CCC12345-6789-ABCD-EF01-23456789ABCD");

        var autoNode = xDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Autotransporte");
        autoNode.Should().NotBeNull();
        autoNode!.Attribute("PermSCT")!.Value.Should().Be("TPAF01");

        var mercNode = xDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Mercancia");
        mercNode.Should().NotBeNull();
        mercNode!.Attribute("BienesTransp")!.Value.Should().Be("78101802");
    }

    [Fact]
    public async Task CancelarCfdiAsync_WithValidRequest_ShouldReturnCancellationAcuseXml()
    {

        var cancelReq = new PacCancelacionRequest(
            Uuid: "E1F2A3B4-C5D6-4E7F-8A9B-0C1D2E3F4A5B",
            RfcEmisor: "TIE120401ABC",
            RfcReceptor: "APM920310XYZ",
            Total: 50400m,
            MotivoCancelacion: "02"
        );

        var result = await _service.CancelarCfdiAsync(cancelReq);

        result.IsSuccess.Should().BeTrue();
        var data = result.Value;
        data.Success.Should().BeTrue();
        data.Uuid.Should().Be("E1F2A3B4-C5D6-4E7F-8A9B-0C1D2E3F4A5B");
        data.CodigoResultadoSat.Should().Be("201");
        data.EstatusCancelacion.Should().Be("Cancelado sin aceptación");
        data.AcuseCancelacionXml.Should().Contain("Acuse");
        data.AcuseCancelacionXml.Should().Contain("E1F2A3B4-C5D6-4E7F-8A9B-0C1D2E3F4A5B");
    }

    [Fact]
    public async Task TimbrarCfdiAsync_WithMissingRfc_ShouldReturnFailure()
    {

        var request = new PacTimbradoRequest(
            Folio: "ERR-01",
            Serie: "A",
            FechaEmisionUtc: DateTime.UtcNow,
            RfcEmisor: "", 
            NombreEmisor: "EMISOR",
            RegimenFiscalEmisor: "601",
            LugarExpedicion: "64000",
            RfcReceptor: "APM920310XYZ",
            NombreReceptor: "RECEPTOR",
            DomicilioFiscalReceptor: "64000",
            RegimenFiscalReceptor: "601",
            UsoCFDI: "G03",
            FormaPago: "01",
            MetodoPago: "PUE",
            Moneda: "MXN",
            TipoDeComprobante: "I",
            SubTotal: 100m,
            Total: 116m,
            TotalImpuestosTrasladados: 16m,
            TotalImpuestosRetenidos: 0m,
            Conceptos: new List<PacConcepto>
            {
                new("84111506", "SRV", 1m, "E48", "Servicio", "Servicios de facturación", 100m, 100m, "02", 16m, 0m)
            }
        );

        var result = await _service.TimbrarCfdiAsync(request);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("RFC_EMISOR_REQUIRED");
    }
}
