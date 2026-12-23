using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features
{
    public class BillingAndCfdiCartaPorteSupplementTests : BillingAndCfdiTestBase
    {
        [Fact]
        public async Task StampCfdiDocumentAsync_StrictPolicy_FailsWhenTrasladoMissingCartaPorte()
        {
            using var db = CreateInMemoryDbContext();
            long companyId = 2;
            var tenantPolicyProviderMock = new Mock<ITenantPolicyProvider>();
            tenantPolicyProviderMock
                .Setup(p => p.GetPolicy<IBillingAndCartaPortePolicy>((int)companyId))
                .Returns(new StrictProfileBillingAndCartaPortePolicy());

            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance, tenantPolicyProviderMock.Object);

            var doc = new CfdiBillingDocument
            {
                CompanyId = companyId,
                Serie = "T",
                Folio = "888",
                TipoComprobante = "T",
                RfcEmisor = "VTX990101XYZ",
                RazonSocialEmisor = "VORTEX LOGISTICS OPERATIONS SA DE CV",
                RfcReceptor = "VTX990101XYZ",
                RazonSocialReceptor = "VORTEX LOGISTICS OPERATIONS SA DE CV",
                DomicilioFiscalReceptorCp = "66260",
                Total = 0m,
                EstadoTimbrado = "Borrador"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var result = await service.StampCfdiDocumentAsync(doc.Id, "SupervisorFiscal");

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Contain("exige que un CFDI de Traslado contenga su Complemento Carta Porte 3.1");
        }

        [Fact]
        public async Task CreateCartaPorteAsync_Generates36CharIdCcpWithCccPrefix()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "CP",
                Folio = "200",
                Total = 12000m,
                EstadoTimbrado = "Borrador"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var req = new CreateCartaPorteRequest(
                CompanyId: 1,
                CfdiBillingDocumentId: doc.Id,
                TranspInternac: "No",
                TotalDistRecKm: 450.5m,
                OrigenRfc: "VTX850101XYZ",
                OrigenNombre: "PATIO MONTERREY",
                OrigenLatitud: 25.6866142m,
                OrigenLongitud: -100.3161126m,
                OrigenDireccion: "Av. Industrial 100, Monterrey NL",
                OrigenFechaSalidaEstimada: DateTime.UtcNow,
                DestinoRfc: "CLI901201ABC",
                DestinoNombre: "PLANTA QUERETARO",
                DestinoLatitud: 20.5887932m,
                DestinoLongitud: -100.3898881m,
                DestinoDireccion: "Parque Industrial Qro",
                DestinoFechaLlegadaEstimada: DateTime.UtcNow.AddHours(8),
                PermisoSct: "TPAF01",
                NumPermisoSct: "SCT-NL-2024-8841",
                ConfigVehicular: "T3S2",
                PlacaTracto: "72-AA-9K",
                AnioModeloTracto: 2024,
                PlacaRemolque1: "99-TY-1A",
                SubtipoRemolque1: "CTR001",
                AseguradoraRespCivil: "QUALITAS COMPAÑIA DE SEGUROS",
                PolizaRespCivil: "POL-RC-998822",
                AseguradoraMedAmbiente: null,
                PolizaMedAmbiente: null,
                OperadorRfc: "GOML800101H12",
                OperadorCurp: "GOML800101HMCLRR09",
                OperadorNombre: "LUIS GOMEZ MARTINEZ",
                OperadorNumLicencia: "LIC-FED-998234",
                NumTotalMercancias: 1,
                PesoBrutoTotalKg: 24500m,
                ContieneMaterialPeligroso: false,
                MercanciasPayloadJson: "[{\"ClaveProdServ\":\"24101600\",\"Descripcion\":\"Bebidas\",\"Cantidad\":24500}]"
            );

            var result = await service.CreateCartaPorteAsync(req);

            result.IsSuccess.Should().BeTrue();
            var cp = result.Value;
            cp.IdCcp.Should().StartWith("CCC");
            cp.IdCcp.Length.Should().Be(36);
            cp.VersionCartaPorte.Should().Be("3.1");
            cp.PlacaTracto.Should().Be("72-AA-9K");
            cp.TotalDistRecKm.Should().Be(450.5m);
        }

        [Fact]
        public async Task CreateCartaPorteAsync_StrictPolicy_FailsWhenHazMatMissingEnvironmentalInsurance()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);
            long companyId = 2;

            var doc = new CfdiBillingDocument
            {
                CompanyId = companyId,
                Serie = "CP",
                Folio = "300",
                Total = 50000m,
                EstadoTimbrado = "Borrador"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var req = new CreateCartaPorteRequest(
                CompanyId: companyId,
                CfdiBillingDocumentId: doc.Id,
                TranspInternac: "No",
                TotalDistRecKm: 300m,
                OrigenRfc: "VTX990101XYZ",
                OrigenNombre: "PATIO QUERETARO",
                OrigenLatitud: 20.5m,
                OrigenLongitud: -100.3m,
                OrigenDireccion: "Carretera 57 km 200",
                OrigenFechaSalidaEstimada: DateTime.UtcNow,
                DestinoRfc: "QUI800101ABC",
                DestinoNombre: "QUIMICOS DEL CENTRO",
                DestinoLatitud: 19.4m,
                DestinoLongitud: -99.1m,
                DestinoDireccion: "Tlalnepantla Edo Mex",
                DestinoFechaLlegadaEstimada: DateTime.UtcNow.AddHours(5),
                PermisoSct: "TPAF01",
                NumPermisoSct: "SCT-HAZ-2024",
                ConfigVehicular: "T3S2",
                PlacaTracto: "11-BB-2K",
                AnioModeloTracto: 2025,
                PlacaRemolque1: "33-CC-4L",
                SubtipoRemolque1: "CTR002",
                AseguradoraRespCivil: "AXA SEGUROS",
                PolizaRespCivil: "POL-AXA-001",
                AseguradoraMedAmbiente: null,
                PolizaMedAmbiente: null,
                OperadorRfc: "PERJ750101H12",
                OperadorCurp: "PERJ750101HMCLRR01",
                OperadorNombre: "JUAN PEREZ",
                OperadorNumLicencia: "LIC-FED-112233",
                NumTotalMercancias: 1,
                PesoBrutoTotalKg: 20000m,
                ContieneMaterialPeligroso: true,
                MercanciasPayloadJson: "[]"
            );

            var result = await service.CreateCartaPorteAsync(req);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Contain("póliza de seguro de protección ambiental y mitigación ecológica");
        }

        [Fact]
        public async Task StampCartaPorteAsync_StampsAssociatedBillingDocument()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "CP",
                Folio = "400",
                Total = 15000m,
                EstadoTimbrado = "Borrador"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var cp = new CfdiCartaPorteSupplement
            {
                CompanyId = 1,
                CfdiBillingDocumentId = doc.Id,
                IdCcp = "CCC99999999-9999-9999-9999-999999999999",
                PlacaTracto = "55-EE-1K",
                OperadorNombre = "OPERADOR EJEMPLO"
            };
            db.CfdiCartaPorteSupplements.Add(cp);
            await db.SaveChangesAsync();

            var result = await service.StampCartaPorteAsync(cp.Id, "JefeDeTrafico");

            result.IsSuccess.Should().BeTrue();
            var updatedDoc = await db.CfdiBillingDocuments.FindAsync(doc.Id);
            updatedDoc.Should().NotBeNull();
            updatedDoc!.EstadoTimbrado.Should().Be("TimbradoSAT");
            updatedDoc.UuidSat.Should().NotBeNullOrWhiteSpace();
        }
    }
}
