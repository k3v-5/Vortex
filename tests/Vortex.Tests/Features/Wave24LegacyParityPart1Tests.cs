using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave24LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave24Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L209ToL382_BillingFactoringUsaBillingCxpPeriodAndDuplicateCfdiGuards_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        ctx.AccountingPeriods.Add(new AccountingPeriod
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            PeriodNumber = 1,
            StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Utc),
            Status = "CERRADO",
            CreatedBy = "seed"
        });
        await ctx.SaveChangesAsync();

        var invSvc = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());

        (await invSvc.SaveInvoiceFactoringOrCxpDocumentWave24Async(new InvoiceFactoringNettingCxpCreditNoteWave24Request(
            CompanyOne, "FACTURA_ACTIVO", "FAC-24", "", 1000m, new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc))))
            .Error.Should().Be("Seleccione un Método de Pago del catálogo es Requerido");

        (await invSvc.SaveInvoiceFactoringOrCxpDocumentWave24Async(new InvoiceFactoringNettingCxpCreditNoteWave24Request(
            CompanyOne, "FACTURA_USA", "USA-24", "PPD", 1000m, new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), IsUsaInvoice: true, AllowsUsaBilling: false)))
            .Error.Should().Be("La empresa actual no está configurada para emitir facturas americanas");

        (await invSvc.SaveInvoiceFactoringOrCxpDocumentWave24Async(new InvoiceFactoringNettingCxpCreditNoteWave24Request(
            CompanyOne, "CXP", "CXP-24", "PPD", 5000m, new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), IsPayableCxp: true, CfdiUuid: "")))
            .Error.Should().Be("La CxP requiere de un CFDI .");

        (await invSvc.SaveInvoiceFactoringOrCxpDocumentWave24Async(new InvoiceFactoringNettingCxpCreditNoteWave24Request(
            CompanyOne, "CXP", "CXP-24", "PPD", 5000m, new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), IsPayableCxp: true, CfdiUuid: "UUID-CXP-24")))
            .Error.Should().Be("El periodo de la poliza de la CxP no esta abierto, se va a impedir Guardar la CxP");

        (await invSvc.SaveInvoiceFactoringOrCxpDocumentWave24Async(new InvoiceFactoringNettingCxpCreditNoteWave24Request(
            CompanyOne, "CXP", "CXP-24", "PPD", 5000m, new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc), IsPayableCxp: true, CfdiUuid: "UUID-CXP-24")))
            .IsSuccess.Should().BeTrue();

        (await invSvc.SaveInvoiceFactoringOrCxpDocumentWave24Async(new InvoiceFactoringNettingCxpCreditNoteWave24Request(
            CompanyOne, "CXP", "CXP-24-DUP", "PPD", 5000m, new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc), IsPayableCxp: true, CfdiUuid: "UUID-CXP-24")))
            .Error.Should().Be("Existe otra CxP que hace referencia a la misma factura.");

        new InvoiceFactoringNettingCxpCreditNoteWave24RequestValidator()
            .Validate(new InvoiceFactoringNettingCxpCreditNoteWave24Request(CompanyOne, "CXP", "F", "", 10m, DateTime.UtcNow))
            .IsValid.Should().BeFalse();
    }
}
