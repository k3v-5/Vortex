using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features
{
    public class BillingAndCfdiPhase107Tests : BillingAndCfdiTestBase
    {
        [Fact]
        public async Task GetBillingKpisAsync_CalculatesMonthlyMetricsCorrectly()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);
            long companyId = 1;

            db.CfdiBillingDocuments.AddRange(
                new CfdiBillingDocument
                {
                    CompanyId = companyId,
                    Serie = "FAC",
                    Folio = "1001",
                    Total = 15000m,
                    Moneda = "MXN",
                    EstadoTimbrado = "TimbradoSAT",
                    FechaEmision = DateTime.UtcNow
                },
                new CfdiBillingDocument
                {
                    CompanyId = companyId,
                    Serie = "FAC",
                    Folio = "1002",
                    Total = 1000m,
                    Moneda = "USD",
                    TipoCambio = 20.0m,
                    EstadoTimbrado = "TimbradoSAT",
                    FechaEmision = DateTime.UtcNow
                },
                new CfdiBillingDocument
                {
                    CompanyId = companyId,
                    Serie = "FAC",
                    Folio = "1003",
                    Total = 5000m,
                    Moneda = "MXN",
                    EstadoTimbrado = "Borrador",
                    FechaEmision = DateTime.UtcNow
                }
            );

            db.CfdiCartaPorteSupplements.Add(new CfdiCartaPorteSupplement
            {
                CompanyId = companyId,
                CfdiBillingDocumentId = 1,
                IdCcp = "CCC12345678-1234-1234-1234-1234567890AB"
            });

            db.CfdiRetentionPayments.Add(new CfdiRetentionPayment
            {
                CompanyId = companyId,
                FolioInt = "RET-01",
                MontoTotRet = 600m,
                FechaExpedicion = DateTime.UtcNow
            });

            await db.SaveChangesAsync();

            var result = await service.GetBillingKpisAsync(companyId);

            result.IsSuccess.Should().BeTrue();
            var kpis = result.Value;
            kpis.TotalCfdisCurrentMonth.Should().Be(3);
            kpis.TotalInvoicedCurrentMonthMxn.Should().Be(35000m);
            kpis.TimbradasCartaPorteCount.Should().Be(1);
            kpis.RetencionesTimbradasCount.Should().Be(1);
            kpis.TotalRetainedTaxCurrentMonthMxn.Should().Be(600m);
        }

        [Fact]
        public async Task CreateCfdiDocumentAsync_CalculatesTotalAndPersistsDraft()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var req = new CreateCfdiDocumentRequest(
                CompanyId: 1,
                Serie: "TR",
                Folio: "500",
                TipoComprobante: "I",
                RfcEmisor: "VTX850101XYZ",
                RazonSocialEmisor: "TRANSPORTES CUAUHTEMOC",
                RegimenFiscalEmisor: "601",
                RfcReceptor: "CLI901201ABC",
                RazonSocialReceptor: "CLIENTE INDUSTRIAL SA",
                DomicilioFiscalReceptorCp: "64000",
                RegimenFiscalReceptor: "601",
                UsoCfdi: "G03",
                Subtotal: 20000m,
                Descuento: 2000m,
                ImpuestosTrasladados: 2880m,
                ImpuestosRetenidos: 720m,
                Moneda: "MXN",
                TipoCambio: 1.0m,
                FormaPago: "03",
                MetodoPago: "PPD",
                Exportacion: "01"
            );

            var result = await service.CreateCfdiDocumentAsync(req);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.Total.Should().Be(20160m);
            result.Value.EstadoTimbrado.Should().Be("Borrador");
            result.Value.Serie.Should().Be("TR");
            result.Value.Folio.Should().Be("500");

            var persisted = await db.CfdiBillingDocuments.FirstOrDefaultAsync(x => x.Folio == "500");
            persisted.Should().NotBeNull();
            persisted!.Total.Should().Be(20160m);
        }

        [Fact]
        public async Task StampCfdiDocumentAsync_SimulatesPacAndGeneratesSatUuidAndSignatures()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var doc = new CfdiBillingDocument
            {
                CompanyId = 1,
                Serie = "A",
                Folio = "101",
                TipoComprobante = "I",
                RfcEmisor = "VTX850101XYZ",
                RazonSocialEmisor = "TRANSPORTES CUAUHTEMOC",
                RfcReceptor = "CLI901201ABC",
                RazonSocialReceptor = "CLIENTE INDUSTRIAL SA",
                DomicilioFiscalReceptorCp = "64000",
                Total = 10000m,
                EstadoTimbrado = "Borrador"
            };
            db.CfdiBillingDocuments.Add(doc);
            await db.SaveChangesAsync();

            var result = await service.StampCfdiDocumentAsync(doc.Id, "OperadorFiscal1");

            result.IsSuccess.Should().BeTrue();
            result.Value.EstadoTimbrado.Should().Be("TimbradoSAT");
            result.Value.UuidSat.Should().NotBeNullOrWhiteSpace();
            result.Value.FechaTimbrado.Should().NotBeNull();
            result.Value.SelloDigitalCfd.Should().NotBeNullOrWhiteSpace();
            result.Value.SelloSat.Should().NotBeNullOrWhiteSpace();

            var audit = await db.CfdiAuditLogs.FirstOrDefaultAsync(x => x.DocumentFolioOrUuid == result.Value.UuidSat);
            audit.Should().NotBeNull();
            audit!.ActionTaken.Should().Be("TimbradoSAT");
            audit.PerformedBy.Should().Be("OperadorFiscal1");
        }

        [Fact]
        public async Task CreateRetentionPaymentAsync_RegistersRetentionWith4PercentIva()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var req = new CreateRetentionPaymentRequest(
                CompanyId: 1,
                FolioInt: "RET-2026-001",
                CveRetenc: "18",
                DescRetenc: "Retención del 4% IVA Transporte Federal Art 1-A LIVA",
                MesIni: 10,
                MesFin: 10,
                Ejercicio: 2026,
                RfcReceptor: "PERE800101XYZ",
                NombreReceptor: "TRANSPORTISTA HOMBRE CAMION SA",
                DomicilioFiscalReceptorCp: "64000",
                MontoTotOperacion: 100000m,
                MontoTotGrav: 100000m,
                MontoTotExent: 0m,
                MontoTotRet: 4000m,
                BaseRetencionIva: 100000m,
                PorcentajeRetencionIva: 4.0m
            );

            var result = await service.CreateRetentionPaymentAsync(req);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.FolioInt.Should().Be("RET-2026-001");
            result.Value.MontoTotRet.Should().Be(4000m);
            result.Value.EstadoTimbrado.Should().Be("Borrador");
        }

        [Fact]
        public async Task StampRetentionPaymentAsync_GeneratesSatUuid()
        {
            using var db = CreateInMemoryDbContext();
            var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

            var ret = new CfdiRetentionPayment
            {
                CompanyId = 1,
                FolioInt = "RET-005",
                MontoTotRet = 2500m,
                EstadoTimbrado = "Borrador"
            };
            db.CfdiRetentionPayments.Add(ret);
            await db.SaveChangesAsync();

            var result = await service.StampRetentionPaymentAsync(ret.Id, "AuditorFiscal");

            result.IsSuccess.Should().BeTrue();
            result.Value.EstadoTimbrado.Should().Be("TimbradoSAT");
            result.Value.UuidSat.Should().NotBeNullOrWhiteSpace();
        }
    }
}
