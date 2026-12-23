using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services;
using Moq;

namespace Vortex.Tests.Features
{
    public class BillingAndCfdiCancellationAndCatalogTests : BillingAndCfdiTestBase
    {
        [Fact]
        public async Task CreateCancellationRequest_Motivo01_RequiresFolioSustitucion()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "A",
                Folio = "999",
                UuidSat = "11111111-2222-3333-4444-555555555555",
                EstadoTimbrado = "TimbradoSAT"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var req = new CreateCancellationRequest(
                CompanyId: 1,
                CfdiBillingDocumentId: doc.Id,
                MotivoCancelacion: "01",
                FolioSustitucionUuid: null,
                JustificacionCancelacion: "Error en RFC del receptor",
                SolicitadoPor: "ContadorGeneral"
            );

            var result = await service.CreateCancellationRequestAsync(req);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Contain("UUID sustituto es obligatorio");
        }

        [Fact]
        public async Task CreateCancellationRequest_Motivo01_SucceedsWithFolioSustitucion()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "A",
                Folio = "1000",
                UuidSat = "AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEE",
                EstadoTimbrado = "TimbradoSAT"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var req = new CreateCancellationRequest(
                CompanyId: 1,
                CfdiBillingDocumentId: doc.Id,
                MotivoCancelacion: "01",
                FolioSustitucionUuid: "FFFFFFFF-GGGG-HHHH-IIII-JJJJJJJJJJJJ",
                JustificacionCancelacion: "Error en método de pago se sustituye con nueva factura",
                SolicitadoPor: "ContadorGeneral"
            );

            var result = await service.CreateCancellationRequestAsync(req);

            result.IsSuccess.Should().BeTrue();
            result.Value.EstatusCancelacion.Should().Be("EnProceso");
            result.Value.FolioSustitucionUuid.Should().Be("FFFFFFFF-GGGG-HHHH-IIII-JJJJJJJJJJJJ");

            var updatedDoc = await db.CfdiBillingDocuments.FindAsync(doc.Id);
            updatedDoc!.EstadoTimbrado.Should().Be("CanceladoPendiente");
        }

        [Fact]
        public async Task ProcessSatCancellationResponseAsync_Aceptada_UpdatesDocumentToCanceladoSat()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "A",
                Folio = "1001",
                UuidSat = "UUID-TO-CANCEL-1234",
                EstadoTimbrado = "CanceladoPendiente"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var cancelReq = new CfdiCancellationRequest
            {
                CompanyId = 1,
                CfdiBillingDocumentId = doc.Id,
                UuidOriginal = doc.UuidSat,
                MotivoCancelacion = "02",
                JustificacionCancelacion = "Cancelacion sin relacion",
                EstatusCancelacion = "EnProceso",
                SolicitadoPor = "Contador"
            };
            db.CfdiCancellationRequests.Add(cancelReq);
            await db.SaveChangesAsync();

            var result = await service.ProcessSatCancellationResponseAsync(
                cancelReq.Id, "Aceptada", "<Acuse>Cancelado SAT</Acuse>", null);

            result.IsSuccess.Should().BeTrue();
            result.Value.EstatusCancelacion.Should().Be("Aceptada");

            var updatedDoc = await db.CfdiBillingDocuments.FindAsync(doc.Id);
            updatedDoc!.EstadoTimbrado.Should().Be("CanceladoSAT");
        }

        [Fact]
        public async Task ProcessSatCancellationResponseAsync_Aceptada_UnlinksCartaPorteSupplement_ParityTest()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "A",
                Folio = "1005",
                UuidSat = "UUID-TO-CANCEL-WITH-CP",
                EstadoTimbrado = "CanceladoPendiente"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var cp = new CfdiCartaPorteSupplement
            {
                CompanyId = 1,
                CfdiBillingDocumentId = doc.Id,
                IdCcp = "CCC11111-2222-3333-4444-555555555555",
                OrigenRfc = "VTX990101AAA",
                DestinoRfc = "CLI990101BBB"
            };
            db.CfdiCartaPorteSupplements.Add(cp);

            var cancelReq = new CfdiCancellationRequest
            {
                CompanyId = 1,
                CfdiBillingDocumentId = doc.Id,
                UuidOriginal = doc.UuidSat,
                MotivoCancelacion = "02",
                JustificacionCancelacion = "Cancelacion y recuperacion de carta porte para refacturacion",
                EstatusCancelacion = "EnProceso",
                SolicitadoPor = "FacturistaGeneral"
            };
            db.CfdiCancellationRequests.Add(cancelReq);
            await db.SaveChangesAsync();

            var result = await service.ProcessSatCancellationResponseAsync(
                cancelReq.Id, "Aceptada", "<Acuse>Cancelado SAT</Acuse>", null);

            result.IsSuccess.Should().BeTrue();

            var updatedCp = await db.CfdiCartaPorteSupplements.FindAsync(cp.Id);
            updatedCp.Should().NotBeNull();
            updatedCp!.IsDeleted.Should().BeTrue();
            updatedCp.DeletedBy.Should().Be("FacturistaGeneral");
        }

        [Fact]
        public async Task ProcessSatCancellationResponseAsync_RechazadaPorReceptor_ReactivatesDocument()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "A",
                Folio = "1002",
                UuidSat = "UUID-REJECTED-1234",
                EstadoTimbrado = "CanceladoPendiente"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var cancelReq = new CfdiCancellationRequest
            {
                CompanyId = 1,
                CfdiBillingDocumentId = doc.Id,
                UuidOriginal = doc.UuidSat,
                MotivoCancelacion = "02",
                JustificacionCancelacion = "Cancelacion",
                EstatusCancelacion = "EnProceso",
                SolicitadoPor = "Contador"
            };
            db.CfdiCancellationRequests.Add(cancelReq);
            await db.SaveChangesAsync();

            var result = await service.ProcessSatCancellationResponseAsync(
                cancelReq.Id, "RechazadaPorReceptor", "<Acuse>Rechazado</Acuse>", "Cliente no autoriza cancelacion");

            result.IsSuccess.Should().BeTrue();
            result.Value.EstatusCancelacion.Should().Be("RechazadaPorReceptor");

            var updatedDoc = await db.CfdiBillingDocuments.FindAsync(doc.Id);
            updatedDoc!.EstadoTimbrado.Should().Be("TimbradoSAT");
        }

        [Fact]
        public void DynamicLookups_Phase107_RegistersAllLookupsSuccessfully()
        {
            var executor = new Mock<ISqlProcedureExecutor>().Object;
            var lookupService = new DynamicLookupService(executor);

            var expectedKeys = new[]
            {
                "pick-retencion-informacion-pagos",
                "pick-uso-cfdi",
                "pick-uso-cfdi-comprobante-fiscal",
                "pick-uso-cfdi-comprobante-fiscal-proveedores",
                "pick-uso-cfdi-factura",
                "pick-cancelacion-cfdi01",
                "pick-cancelacion-cfdi02",
                "pick-cancelacion-cfdi-madrinas",
                "pick-complementos-carta-porte-clientes-externos"
            };

            var registeredKeys = lookupService.GetAvailableLookupKeys();

            foreach (var key in expectedKeys)
            {
                registeredKeys.Should().Contain(key, $"el lookup '{key}' debe estar registrado en DynamicLookupService");
            }
        }

        [Fact]
        public void DynamicBrowsers_Phase107_RegistersAllBrowsersSuccessfully()
        {
            var executor = new Mock<ISqlProcedureExecutor>().Object;
            var browserService = new DynamicBrowserService(executor);

            var expectedKeys = new[]
            {
                "brw-cfdi-emitidos",
                "brw-cancelacion-cfdi",
                "brw-cancelacion-cfdi-v2",
                "brw-monitoreo-cfdi-timbrado",
                "brw-reporte-cfdi-timbrado",
                "brw-reporte-cancelacion-cfdi-reiniciar",
                "brw-carta-porte-cancela",
                "brw-reporte-timbrado-carta-porte",
                "brw-reporte-timbrado-complemento-carta-porte"
            };

            var registeredKeys = browserService.GetAvailableBrowserKeys();

            foreach (var key in expectedKeys)
            {
                registeredKeys.Should().Contain(key, $"el browser '{key}' debe estar registrado en DynamicBrowserService");
            }
        }
    }
}
