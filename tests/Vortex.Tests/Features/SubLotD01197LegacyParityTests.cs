using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01197LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01197_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1064_L1066_And_L1068_DomainConfrontas_ShouldSegmentNamesNssSalariesAndDiscounts()
    {
        await using var ctx = CreateDbContext();

        ctx.ImssConfrontaDiscrepancies.AddRange(
            new ImssConfrontaDiscrepancy
            {
                CompanyId = CompanyOne,
                BatchId = 1,
                DiscrepancyFolio = "NOM-197",
                EmployeeNumber = "E-197-1",
                EmployeeFullName = "Pedro Nombre Distinto",
                SocialSecurityNumber = "11223344551",
                DiscrepancyType = "NAME_MISMATCH",
                VarianceAmount = 0m
            },
            new ImssConfrontaDiscrepancy
            {
                CompanyId = CompanyOne,
                BatchId = 1,
                DiscrepancyFolio = "NSS-197",
                EmployeeNumber = "E-197-2",
                EmployeeFullName = "Luisa Nss Error",
                SocialSecurityNumber = "99887766552",
                DiscrepancyType = "NSS_MISMATCH",
                VarianceAmount = 0m
            },
            new ImssConfrontaDiscrepancy
            {
                CompanyId = CompanyOne,
                BatchId = 1,
                DiscrepancyFolio = "SBC-197",
                EmployeeNumber = "E-197-3",
                EmployeeFullName = "Mario Salario SBC",
                SocialSecurityNumber = "55443322113",
                DiscrepancyType = "SBC_MISMATCH",
                ErpValue = 500m,
                ImssValue = 540m,
                VarianceAmount = 40m
            },
            new ImssConfrontaDiscrepancy
            {
                CompanyId = CompanyOne,
                BatchId = 1,
                DiscrepancyFolio = "DESC-197",
                EmployeeNumber = "E-197-4",
                EmployeeFullName = "Sofia Valor Descuento",
                SocialSecurityNumber = "66554433224",
                DiscrepancyType = "VALOR_DESCUENTO_MISMATCH",
                ErpValue = 1200m,
                ImssValue = 1350m,
                VarianceAmount = 150m
            });

        ctx.PayrollSuaInfonavitConfrontas.Add(new PayrollSuaInfonavitConfronta
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            MonthNumber = 11,
            EmployeeNumber = "E-197-3",
            EmployeeName = "Mario Salario SBC",
            Nss = "55443322113",
            InternalPayrollAmount = 500m,
            SuaEmittedAmount = 540m,
            NetDifferenceAmount = 40m,
            DifferenceType = ConfrontaDifferenceType.DiferenciaSbc
        });

        await ctx.SaveChangesAsync();

        var svc = new ImssFiscalConfrontaService(ctx, Mock.Of<ITenantPolicyProvider>());

        (await svc.QueryDomainConfrontaReportLegacyAsync(CompanyOne, "NOMBRES")).Value!.ImssRows.Should().ContainSingle(r => r.DiscrepancyFolio == "NOM-197");
        (await svc.QueryDomainConfrontaReportLegacyAsync(CompanyOne, "NSS")).Value!.ImssRows.Should().ContainSingle(r => r.DiscrepancyFolio == "NSS-197");

        var salaries = await svc.QueryDomainConfrontaReportLegacyAsync(CompanyOne, "SALARIOS");
        salaries.IsSuccess.Should().BeTrue();
        salaries.Value!.TotalImssVariance.Should().Be(40m);
        salaries.Value.TotalSuaVariance.Should().Be(40m);

        var discounts = await svc.QueryDomainConfrontaReportLegacyAsync(CompanyOne, "VALOR_DESCUENTO");
        discounts.IsSuccess.Should().BeTrue();
        discounts.Value!.TotalImssVariance.Should().Be(150m);
    }

    [Fact]
    public async Task L1067_FonacotConfronta_ShouldAggregateActiveCreditsAndDiscrepancies()
    {
        await using var ctx = CreateDbContext();

        ctx.FonacotRetentionCredits.Add(new FonacotRetentionCredit
        {
            CompanyId = CompanyOne,
            CreditNumber = "FNC-197-01",
            EmployeeId = 41,
            EmployeeNumber = "EMP-F41",
            EmployeeName = "Jorge Fonacot",
            Rfc = "JFO900101AAA",
            MonthlyRetentionAmount = 850m,
            TotalCreditAmount = 10200m,
            TotalRetainedSoFar = 3400m,
            OutstandingBalance = 6800m,
            ConfrontaDiscrepancyNotes = "Descuento aplicado en quincena"
        });

        ctx.ImssConfrontaDiscrepancies.Add(new ImssConfrontaDiscrepancy
        {
            CompanyId = CompanyOne,
            BatchId = 2,
            DiscrepancyFolio = "DISC-FNC-197",
            EmployeeNumber = "EMP-F41",
            EmployeeFullName = "Jorge Fonacot",
            DiscrepancyType = "FONACOT_RETENTION_DIFF",
            ErpValue = 850m,
            ImssValue = 900m,
            VarianceAmount = 50m,
            Status = "OPEN"
        });

        await ctx.SaveChangesAsync();

        var svc = new ImssFiscalConfrontaService(ctx, Mock.Of<ITenantPolicyProvider>());
        var res = await svc.QueryFonacotConfrontaReportLegacyAsync(CompanyOne, "Jorge");
        res.IsSuccess.Should().BeTrue();
        res.Value!.ImssRowsCount.Should().Be(1);
        res.Value.ExcelRowsCount.Should().Be(2);
        res.Value.TotalOutstandingBalance.Should().Be(6800m);
        res.Value.TotalVarianceAmount.Should().Be(50m);
    }

    [Fact]
    public async Task L1069_CustomerContraReceiptReport_ShouldQueryExportAndSoftDelete()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var cr = new CustomerContraReceipt
        {
            CompanyId = CompanyOne,
            ContraReceiptFolio = "CR-197-01",
            CustomerId = 310,
            CustomerName = "Logistica Cliente CR SA",
            ReceiptDateUtc = nowUtc,
            ReceivedByName = "Recepcion CR",
            Status = "ACTIVO"
        };
        cr.Invoices.Add(new CustomerContraReceiptInvoice
        {
            CompanyId = CompanyOne,
            FreightInvoiceId = 777,
            InvoiceSeries = "FA",
            InvoiceFolio = "777",
            Subtotal = 10000m,
            VatAmount = 1600m,
            RetentionVatAmount = 400m,
            TotalAmount = 11200m,
            Status = "ACTIVO"
        });
        ctx.CustomerContraReceipts.Add(cr);
        await ctx.SaveChangesAsync();

        var svc = new FreightBillingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<FreightBillingService>.Instance);

        var customers = await svc.GetCustomerContraReceiptCustomerOptionsLegacyAsync(CompanyOne);
        customers.IsSuccess.Should().BeTrue();
        customers.Value.Should().ContainSingle(c => c.CustomerId == 310);

        var rep = await svc.QueryCustomerContraReceiptsReportLegacyAsync(CompanyOne, customerId: 310, totalContraReceipt: 11200m);
        rep.IsSuccess.Should().BeTrue();
        rep.Value!.RowCount.Should().Be(1);
        rep.Value.GrandTotalAmount.Should().Be(11200m);
        rep.Value.ExcelRows.Should().ContainSingle(e => e.Factura == "FA777" && e.Total == 11200m);

        var del = await svc.DeleteCustomerContraReceiptReportLegacyAsync(CompanyOne, cr.Id, "auditor");
        del.IsSuccess.Should().BeTrue();
        del.Value!.Message.Should().Be("Contra-Recibo eliminado exitosamente.");

        var delMissing = await svc.DeleteCustomerContraReceiptReportLegacyAsync(CompanyOne, cr.Id, "auditor");
        delMissing.IsSuccess.Should().BeFalse();
        delMissing.Error.Should().Be("Contra-Recibo: error al eliminar.");
    }
}
