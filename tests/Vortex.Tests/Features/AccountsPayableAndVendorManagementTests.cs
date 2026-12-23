using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.AccountsPayable.DTOs;
using Vortex.Application.Features.AccountsPayable.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class AccountsPayableAndVendorManagementTests
{
    private static (VortexDbContext Context, IAccountsPayableService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultAccountsPayablePolicy>();
        services.AddTransient<StrictProfileAccountsPayablePolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IAccountsPayableService, AccountsPayableService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IAccountsPayableService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task CreateVendorInvoiceAsync_PersistsInvoiceAndAppliesCalculations()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateVendorInvoiceRequest
        {
            VendorId = 201,
            VendorRfc = "LOG990101AA1",
            VendorLegalName = "Logística y Transporte del Centro SA de CV",
            Series = "TR",
            Folio = "8899",
            Uuid = "11223344-5566-7788-9900-AABBCCDDEEFF",
            IssueDateUtc = DateTime.UtcNow,
            Subtotal = 40_000.0m,
            IsFreightService = true,
            IsResicoVendor = false,
            PurchaseOrderId = 10,
            PurchaseOrderFolio = "OC-10",
            PurchaseOrderTotal = 44_800.0m,
            ReceivedQuantity = 1.0m,
            OrderedQuantity = 1.0m,
            CreditDays = 30,
            ExpenseCategory = "FLETE_SUBARRENDADO"
        };

        var result = await service.CreateVendorInvoiceAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.VendorLegalName.Should().Be("Logística y Transporte del Centro SA de CV");
        result.Value.VatRetentionAmount.Should().Be(1_600.0m);
        result.Value.TotalAmount.Should().Be(44_800.0m);
        result.Value.IsThreeWayMatched.Should().BeTrue();

        var persisted = await context.VendorInvoices.FirstOrDefaultAsync(x => x.Uuid == request.Uuid);
        persisted.Should().NotBeNull();
        persisted!.Status.Should().Be("VALIDADA_SAT");
    }

    [Fact]
    public async Task CreateContraReciboAsync_GroupsInvoicesAndUpdatesStatus()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var inv = new VendorInvoice
        {
            Id = 10,
            CompanyId = 1,
            VendorId = 301,
            VendorRfc = "REF990101XYZ",
            VendorLegalName = "Refacciones Industriales del Bajío SA de CV",
            Series = "A",
            Folio = "5500",
            Uuid = "AAAABBBB-CCCC-DDDD-EEEE-FFFF00001111",
            IssueDateUtc = DateTime.UtcNow.AddDays(-5),
            Subtotal = 10_000.0m,
            VatAmount = 1_600.0m,
            TotalAmount = 11_600.0m,
            CurrentBalance = 11_600.0m,
            Status = "VALIDADA_SAT"
        };
        context.VendorInvoices.Add(inv);
        await context.SaveChangesAsync();

        var request = new CreateVendorContraReciboRequest
        {
            VendorId = 301,
            VendorLegalName = "Refacciones Industriales del Bajío SA de CV",
            VendorRfc = "REF990101XYZ",
            InvoiceIds = new List<int> { 10 },
            ReceivedBy = "CP. Mariana Garza",
            Notes = "Recepción de factura mensual de lubricantes."
        };

        var result = await service.CreateContraReciboAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("CR-");
        result.Value.TotalAmount.Should().Be(11_600.0m);
        result.Value.TotalInvoicesCount.Should().Be(1);

        var updatedInvoice = await context.VendorInvoices.FindAsync(10);
        updatedInvoice!.Status.Should().Be("EN_CONTRARECIBO");
        updatedInvoice.ContraReciboFolio.Should().Be(result.Value.Folio);
    }

    [Fact]
    public async Task AuthorizeContraReciboAsync_ChangesStatusToAuthorized()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var cr = new VendorContraRecibo
        {
            Id = 1,
            CompanyId = 1,
            Folio = "CR-2026-0001",
            VendorId = 101,
            VendorLegalName = "Tracto Partes del Norte",
            VendorRfc = "TPN800101AA1",
            ReceptionDateUtc = DateTime.UtcNow,
            ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(15),
            TotalInvoicesCount = 1,
            TotalAmount = 25_000.0m,
            OutstandingAmount = 25_000.0m,
            Status = "EMITIDO"
        };
        context.VendorContraRecibos.Add(cr);
        await context.SaveChangesAsync();

        var request = new AuthorizeContraReciboRequest
        {
            AuthorizedBy = "Lic. Roberto González",
            PaymentReference = "AUT-TESORERIA-88"
        };

        var result = await service.AuthorizeContraReciboAsync(1, 1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("AUTORIZADO_PAGO");
        result.Value.AuthorizedBy.Should().Be("Lic. Roberto González");
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ReturnsAggregatedMetrics()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        context.VendorInvoices.AddRange(
            new VendorInvoice
            {
                Id = 100,
                CompanyId = 1,
                VendorLegalName = "Prov 1",
                VendorRfc = "P1",
                Folio = "F1",
                TotalAmount = 50_000.0m,
                CurrentBalance = 50_000.0m,
                VatRetentionAmount = 2_000.0m,
                IncomeTaxRetentionAmount = 0m,
                Status = "VALIDADA_SAT"
            },
            new VendorInvoice
            {
                Id = 101,
                CompanyId = 1,
                VendorLegalName = "Prov 2",
                VendorRfc = "P2",
                Folio = "F2",
                TotalAmount = 30_000.0m,
                CurrentBalance = 30_000.0m,
                VatRetentionAmount = 0m,
                IncomeTaxRetentionAmount = 375.0m,
                Status = "EN_CONTRARECIBO"
            }
        );
        await context.SaveChangesAsync();

        var result = await service.GetDashboardSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalPendingInvoicesCount.Should().Be(2);
        result.Value.TotalAccountsPayableBalanceMxn.Should().Be(80_000.0m);
        result.Value.ActiveContraRecibosCount.Should().Be(0);
    }
}
