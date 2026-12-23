using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class CustomerPaymentRepComplementAndKpiTests : CustomerPaymentRepTestBase
{
    [Fact]
    public async Task Service_GeneratePaymentComplementRep_TimbraCfdi40_AndGeneratesUuid()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_GeneratePaymentComplementRep_TimbraCfdi40_AndGeneratesUuid));
        var service = CreateService(context);

        var deposit = new CustomerBankDepositRecord
        {
            Folio = "DEP-202610-0040",
            CompanyId = 1,
            BeneficiarioId = 500,
            ClienteNombre = "Nemak Global",
            FechaDeposito = DateTime.UtcNow,
            ImporteTotal = 112000m,
            ImporteAplicado = 112000m,
            SaldoDisponible = 0m
        };
        context.CustomerBankDepositRecords.Add(deposit);

        var app = new CustomerPaymentApplicationRecord
        {
            Folio = "APP-202610-0040",
            CompanyId = 1,
            DepositoId = deposit.Id,
            BeneficiarioId = 500,
            ClienteNombre = "Nemak Global",
            MontoTotalAplicado = 112000m,
            Estatus = "Aplicado",
            Partidas = new List<CustomerPaymentApplicationItemRecord>
            {
                new()
                {
                    FacturaId = 3001,
                    SerieDR = "FLET",
                    FolioDR = "8001",
                    UuidFactura = Guid.NewGuid().ToString().ToUpper(),
                    NumParcialidad = 1,
                    ImpSaldoAnt = 112000m,
                    ImpPagado = 112000m,
                    ImpSaldoInsoluto = 0m,
                    BaseIva16 = 100000m,
                    ImporteIva16 = 16000m,
                    RetencionIva4 = 4000m
                }
            }
        };
        context.CustomerPaymentApplicationRecords.Add(app);
        await context.SaveChangesAsync();

        var req = new GeneratePaymentComplementRepRequest(
            DepositoId: deposit.Id,
            AplicacionId: app.Id,
            Serie: "PAG",
            FormaPagoSat: "03",
            MonedaPago: "MXN",
            TipoCambioPago: 1.0m,
            CtaOrdenanteRfc: "BBA830831LJ2",
            CtaOrdenanteBanco: "BBVA",
            CtaOrdenanteCuenta: "0123456789",
            CtaBeneficiarioRfc: "VTX850101XYZ",
            CtaBeneficiarioCuenta: "9876543210",
            ClaveRastreoSpei: "20261015SPEI999"
        );

        var res = await service.GeneratePaymentComplementAsync(req, companyId: 1, user: "TIMBRADOR");

        res.IsSuccess.Should().BeTrue();
        res.Value.Should().NotBeNull();
        res.Value!.EstatusTimbrado.Should().Be("Timbrado");
        res.Value.UuidSat.Should().NotBeNullOrEmpty();
        res.Value.TotalTrasladosBaseIva16.Should().Be(100000m);
        res.Value.TotalTrasladosIva16.Should().Be(16000m);
        res.Value.TotalRetencionesIva.Should().Be(4000m);
        res.Value.DocumentosRelacionados.Should().HaveCount(1);
    }

    [Fact]
    public async Task Service_CancelPaymentComplement_RequiresFolioSustitucionWhen01()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_CancelPaymentComplement_RequiresFolioSustitucionWhen01));
        var service = CreateService(context);

        var rep = new CfdiPaymentComplementRep
        {
            CompanyId = 1,
            Folio = "PAG-202610-0001",
            UuidSat = Guid.NewGuid().ToString().ToUpper(),
            EstatusTimbrado = "Timbrado",
            MontoTotal = 50000m
        };
        context.CfdiPaymentComplementReps.Add(rep);
        await context.SaveChangesAsync();

        var cancelReqInvalid = new CancelPaymentComplementRepRequest(rep.Id, "01", null);
        var resInvalid = await service.CancelPaymentComplementAsync(cancelReqInvalid, companyId: 1, user: "FISCAL");
        resInvalid.IsSuccess.Should().BeFalse();
        resInvalid.Error.Should().Contain("mandatorio el UUID de sustitución");

        var cancelReqValid = new CancelPaymentComplementRepRequest(rep.Id, "01", Guid.NewGuid().ToString().ToUpper());
        var resValid = await service.CancelPaymentComplementAsync(cancelReqValid, companyId: 1, user: "FISCAL");
        resValid.IsSuccess.Should().BeTrue();

        var updated = await context.CfdiPaymentComplementReps.FindAsync(rep.Id);
        updated!.EstatusTimbrado.Should().Be("CanceladoSat");
        updated.AcuseCancelacion.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Service_AttachDepositDocument_ComputesHashAndSavesAttachment()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_AttachDepositDocument_ComputesHashAndSavesAttachment));
        var service = CreateService(context);

        var deposit = new CustomerBankDepositRecord
        {
            Folio = "DEP-202610-0050",
            CompanyId = 1,
            BeneficiarioId = 600,
            ClienteNombre = "Heineken México",
            ImporteTotal = 40000m
        };
        context.CustomerBankDepositRecords.Add(deposit);
        await context.SaveChangesAsync();

        var req = new AttachDepositAttachmentRequest(
            deposit.Id,
            "ComprobanteSPEI",
            "comprobante_spei_40000.pdf",
            "application/pdf",
            204800,
            "/storage/deposits/2026/10/comprobante_spei_40000.pdf",
            "Validado contra Banxico CEP"
        );

        var res = await service.AttachDepositDocumentAsync(req, companyId: 1, user: "DOC_AUDITOR");

        res.IsSuccess.Should().BeTrue();
        res.Value!.NombreArchivo.Should().Be("comprobante_spei_40000.pdf");
        res.Value.HashSha256.Should().NotBeNullOrEmpty();

        var docs = await service.GetDepositDocumentsAsync(deposit.Id, companyId: 1);
        docs.IsSuccess.Should().BeTrue();
        docs.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task Service_GetKpis_AggregatesDepositsAndApplications()
    {
        using var context = CreateInMemoryDbContext(nameof(Service_GetKpis_AggregatesDepositsAndApplications));
        var service = CreateService(context);

        context.CustomerBankDepositRecords.Add(new CustomerBankDepositRecord
        {
            CompanyId = 1,
            Folio = "DEP-1",
            ImporteTotal = 100000m,
            SaldoDisponible = 20000m,
            ClienteNombre = "C1"
        });

        context.CustomerPaymentApplicationRecords.Add(new CustomerPaymentApplicationRecord
        {
            CompanyId = 1,
            Folio = "APP-1",
            MontoTotalAplicado = 80000m,
            Estatus = "Aplicado",
            ClienteNombre = "C1"
        });

        context.CfdiPaymentComplementReps.Add(new CfdiPaymentComplementRep
        {
            CompanyId = 1,
            Folio = "PAG-1",
            MontoTotal = 80000m,
            EstatusTimbrado = "Timbrado"
        });

        await context.SaveChangesAsync();

        var res = await service.GetKpisAsync(companyId: 1);

        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalDepositosMes.Should().Be(1);
        res.Value.MontoTotalDepositos.Should().Be(100000m);
        res.Value.SaldoPendientePorAplicar.Should().Be(20000m);
        res.Value.MontoTotalAplicado.Should().Be(80000m);
        res.Value.ComplementosRepTimbrados.Should().Be(1);
        res.Value.IndiceEficaciaCobranza.Should().Be(80m);
    }
}
