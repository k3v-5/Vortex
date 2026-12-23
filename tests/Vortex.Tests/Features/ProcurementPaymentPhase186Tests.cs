using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Procurement.Dtos;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Features.Procurement.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class ProcurementPaymentPhase186Tests
{
    private static (VortexDbContext Context, IProcurementPaymentService Service, IServiceProvider Provider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultProcurementPaymentPolicy>();
        services.AddTransient<StrictProfileProcurementPaymentPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreatePurchaseOrderAuthorizationRequest>, CreatePurchaseOrderAuthorizationRequestValidator>();
        services.AddScoped<IValidator<DecidePurchaseOrderAuthorizationRequest>, DecidePurchaseOrderAuthorizationRequestValidator>();
        services.AddScoped<IValidator<CreatePurchaseOrderLineItemRequest>, CreatePurchaseOrderLineItemRequestValidator>();
        services.AddScoped<IValidator<LinkInvoicePurchaseOrderRequest>, LinkInvoicePurchaseOrderRequestValidator>();
        services.AddScoped<IValidator<CreatePaymentSchedulingBatchRequest>, CreatePaymentSchedulingBatchRequestValidator>();
        services.AddScoped<IValidator<AddPaymentSchedulingItemRequest>, AddPaymentSchedulingItemRequestValidator>();
        services.AddScoped<IValidator<ExecuteMassivePaymentDisbursementRequest>, ExecuteMassivePaymentDisbursementRequestValidator>();
        services.AddScoped<IValidator<CreateWarehousePurchaseRequisitionRequest>, CreateWarehousePurchaseRequisitionRequestValidator>();
        services.AddScoped<IValidator<CreateGoodsReceiptConfirmationRequest>, CreateGoodsReceiptConfirmationRequestValidator>();

        services.AddScoped<IProcurementPaymentService, ProcurementPaymentService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IProcurementPaymentService>();

        ProcurementPaymentCatalogSeeder.SeedAsync(context, companyId).GetAwaiter().GetResult();
        return (context, service, provider);
    }

    [Fact]
    public async Task GetKpisAsync_ShouldReturnValidKpisAndTriggerSeeding()
    {

        var (_, service, _) = CreateTestEnvironment(1);

        var kpis = await service.GetKpisAsync(1);

        kpis.Should().NotBeNull();
        kpis.LinkedInvoicesCount.Should().BeGreaterOrEqualTo(1);
        kpis.ScheduledBatchesCount.Should().BeGreaterOrEqualTo(1);
        kpis.TotalScheduledAmountMxn.Should().BeGreaterThan(0);
        kpis.CompletedGoodsReceiptsCount.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task CreateAuthorization_ShouldDetermineTieredFlagByPolicy()
    {

        var (_, service, _) = CreateTestEnvironment(1);

        var smallReq = new CreatePurchaseOrderAuthorizationRequest(
            2001, "OC-2026-2001", 101, "Proveedor Pequeño S.A.", 3500.00m, "BASE-CENTRAL");
        var smallAuth = await service.CreateAuthorizationAsync(smallReq, 1);

        var largeReq = new CreatePurchaseOrderAuthorizationRequest(
            2002, "OC-2026-2002", 102, "Proveedor Mayorista S.A.", 45000.00m, "BASE-CENTRAL");
        var largeAuth = await service.CreateAuthorizationAsync(largeReq, 1);

        smallAuth.RequiresTieredAuthorization.Should().BeFalse();
        largeAuth.RequiresTieredAuthorization.Should().BeTrue();
    }

    [Fact]
    public async Task DecideAuthorization_ShouldUpdateStatusAndReason()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var req = new CreatePurchaseOrderAuthorizationRequest(
            3001, "OC-2026-3001", 103, "Refacciones Rápidas S.A.", 8000.00m, "BASE-MTY");
        var auth = await service.CreateAuthorizationAsync(req, 1);

        var decideReq = new DecidePurchaseOrderAuthorizationRequest(
            auth.Id, true, "Ing. Juan Pérez", string.Empty);
        var decided = await service.DecideAuthorizationAsync(decideReq, 1);

        decided.AuthorizationStatus.Should().Be("AUTORIZADA");
        decided.AuthorizedBy.Should().Be("Ing. Juan Pérez");
        decided.AuthorizationDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateLineItem_ShouldCalculateSubtotalVatAndTotal()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var req = new CreatePurchaseOrderLineItemRequest(
            1001, "OC-2026-1001", 3, "PROD-ACEITE-15W40", "Cubeta Aceite Mobil Delvac 15W40",
            4, 1500.00m, 16.0m, "CUB", "LUBRICANTES");

        var item = await service.CreateLineItemAsync(req, 1);

        item.SubtotalMxn.Should().Be(6000.00m);
        item.VatAmountMxn.Should().Be(960.00m);
        item.TotalMxn.Should().Be(6960.00m);
    }

    [Fact]
    public async Task LinkInvoice_ShouldCalculatePendingBalance_WhenValid()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var req = new LinkInvoicePurchaseOrderRequest(
            901, "FAC-PRV-9901", "12345678-1234-1234-1234-123456789012",
            1001, "OC-2026-1001", 10000.00m, 10000.50m, "Vinculación parcial");

        var link = await service.LinkInvoiceAsync(req, 1);

        link.Should().NotBeNull();
        link.LinkedAmountMxn.Should().Be(10000.00m);
        link.PendingBalanceMxn.Should().Be(0.50m);
    }

    [Fact]
    public async Task LinkInvoice_ShouldThrowValidationException_WhenToleranceExceeded()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var req = new LinkInvoicePurchaseOrderRequest(
            902, "FAC-PRV-9902", "12345678-1234-1234-1234-123456789012",
            1001, "OC-2026-1001", 10000.00m, 10050.00m, "Exceso de tolerancia");

        var act = async () => await service.LinkInvoiceAsync(req, 1);
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task CreatePaymentBatchAndAddItem_ShouldUpdateBatchTotals()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var batchReq = new CreatePaymentSchedulingBatchRequest(
            "LOTE-TEST-001", DateTime.UtcNow.AddDays(2), 1, "0123456789", "MXN", "Tesorero A", "Lote prueba");
        var batch = await service.CreatePaymentBatchAsync(batchReq, 1);

        var itemReq = new AddPaymentSchedulingItemRequest(
            batch.Id, 801, "FAC-DDR-4421", 501, "Proveedor Uno", 5000.00m, 5000.00m, 2.0m, "03");

        var item = await service.AddPaymentItemAsync(itemReq, 1);
        var batches = await service.GetPaymentBatchesAsync(1);
        var updatedBatch = batches.First(b => b.Id == batch.Id);

        item.CommissionAmountMxn.Should().Be(100.00m);
        updatedBatch.TotalBatchAmountMxn.Should().Be(5000.00m);
        updatedBatch.TotalItemsCount.Should().Be(1);
    }

    [Fact]
    public async Task ExecuteDisbursement_ShouldUpdateBatchAndItemStatuses()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var batchReq = new CreatePaymentSchedulingBatchRequest(
            "LOTE-DISP-001", DateTime.UtcNow.AddDays(1), 1, "0123456789", "MXN", "Tesorero B", "Lote para dispersión");
        var batch = await service.CreatePaymentBatchAsync(batchReq, 1);
        await service.AddPaymentItemAsync(
            new AddPaymentSchedulingItemRequest(batch.Id, 801, "FAC-001", 501, "Proveedor Uno", 3000.00m, 3000.00m, 0m, "03"), 1);

        var disbReq = new ExecuteMassivePaymentDisbursementRequest(
            batch.Id, "DISP-2026-001", 5001, "SPEI-778899", 3000.00m, "Lic. Sofia Garza", "COMP-SPEI-001.pdf", "Dispersión ejecutada");

        var disb = await service.ExecuteDisbursementAsync(disbReq, 1);
        var batches = await service.GetPaymentBatchesAsync(1);
        var batchStatus = batches.First(b => b.Id == batch.Id).BatchStatus;
        var items = await service.GetPaymentItemsAsync(batch.Id, 1);

        disb.Should().NotBeNull();
        batchStatus.Should().Be("DISPERSADO");
        items.All(i => i.PaymentStatus == "PAGADO").Should().BeTrue();
    }

    [Fact]
    public async Task Policy_SpecializedTenant_ShouldRequireGoodsReceiptForScheduling()
    {

        var (context, service, provider) = CreateTestEnvironment(2);
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();
        var policy = policyProvider.GetPolicy<IProcurementPaymentPolicy>(2);

        policy.CanSchedulePayment(1000m, 1000m, hasGoodsReceipt: false).Should().BeFalse();
        policy.CanSchedulePayment(1000m, 1000m, hasGoodsReceipt: true).Should().BeTrue();
        policy.GetDirectAuthorizationThresholdMxn().Should().Be(1000.00m);
    }
}
