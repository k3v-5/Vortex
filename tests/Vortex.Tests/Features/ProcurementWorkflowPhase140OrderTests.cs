using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class ProcurementWorkflowPhase140OrderTests : ProcurementWorkflowPhase140TestBase
{
    [Fact]
    public void DefaultPolicy_ShouldValidateCompanyAndThresholds()
    {
        var policy = new DefaultProcurementApprovalPolicy();

        policy.CompanyId.Should().Be(1);
        policy.SingleLevelApprovalThreshold.Should().Be(25000.0m);
        policy.TwoLevelApprovalThreshold.Should().Be(100000.0m);
        policy.PriceVarianceTolerancePercent.Should().Be(5.0m);
        policy.RequiresFiscalUuidValidation.Should().BeTrue();
        policy.RequiresMandatoryWarrantyForCriticalParts.Should().BeFalse();
        policy.MaxPaymentTermsDaysAllowed.Should().Be(60);

        policy.CanAutoApprovePurchaseOrder(3000m).Should().BeTrue();
        policy.CanAutoApprovePurchaseOrder(8000m).Should().BeFalse();

        policy.CalculateRequiredApprovalLevels(20000m).Should().Be(1);
        policy.CalculateRequiredApprovalLevels(60000m).Should().Be(2);
        policy.CalculateRequiredApprovalLevels(150000m).Should().Be(3);

        policy.IsPriceVarianceAcceptable(100m, 104m).Should().BeTrue();
        policy.IsPriceVarianceAcceptable(100m, 106m).Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ShouldApplyStrictZeroToleranceAndBoardApproval()
    {
        var policy = new StrictProfileProcurementApprovalPolicy();

        policy.CompanyId.Should().Be(2);
        policy.SingleLevelApprovalThreshold.Should().Be(10000.0m);
        policy.TwoLevelApprovalThreshold.Should().Be(50000.0m);
        policy.PriceVarianceTolerancePercent.Should().Be(0.0m);
        policy.RequiresFiscalUuidValidation.Should().BeTrue();
        policy.RequiresMandatoryWarrantyForCriticalParts.Should().BeTrue();
        policy.MaxPaymentTermsDaysAllowed.Should().Be(30);

        policy.CanAutoApprovePurchaseOrder(500m).Should().BeFalse();

        policy.CalculateRequiredApprovalLevels(8000m).Should().Be(1);
        policy.CalculateRequiredApprovalLevels(35000m).Should().Be(2);
        policy.CalculateRequiredApprovalLevels(90000m).Should().Be(3);

        policy.IsPriceVarianceAcceptable(100m, 100m).Should().BeTrue();
        policy.IsPriceVarianceAcceptable(100m, 100.50m).Should().BeFalse();
    }

    [Fact]
    public async Task CreatePurchaseOrderAsync_ShouldCalculateTotalsAndInitialApprovalSteps()
    {
        using var dbContext = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IProcurementApprovalPolicy>(1))
            .Returns(new DefaultProcurementApprovalPolicy());

        var service = new ProcurementWorkflowService(
            dbContext,
            policyMock.Object,
            NullLogger<ProcurementWorkflowService>.Instance);

        var request = new CreateProcurementWorkflowOrderRequest(
            RequisitionId: 45,
            RequisitionFolio: "REQ-2026-00045",
            VendorId: 10,
            VendorName: "Refaccionaria Diesel del Norte SA de CV",
            VendorRfc: "RDN980512AB3",
            DestinationType: "WORKSHOP",
            DestinationId: 2,
            DestinationName: "Taller Monterrey Norte",
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(5),
            Currency: "MXN",
            PaymentTerms: "CREDIT_30_DAYS",
            Notes: "Compra urgente de balatas y tambores",
            Items: new List<CreateProcurementWorkflowOrderItemRequest>
            {
                new(
                    PartItemId: 101,
                    PartNumber: "BAL-4515-Q",
                    Description: "Juego de Balatas Delanteras Q-Plus",
                    WarehouseId: 1,
                    WarehouseName: "Almacén Refacciones Central",
                    Quantity: 4,
                    UnitOfMeasure: "JGO",
                    UnitPrice: 2500.00m,
                    VatRate: 0.16m,
                    RetentionRate: 0.00m
                ),
                new(
                    PartItemId: 102,
                    PartNumber: "TAM-1657-HD",
                    Description: "Tambor de Freno Heavy Duty 16.5x7",
                    WarehouseId: 1,
                    WarehouseName: "Almacén Refacciones Central",
                    Quantity: 2,
                    UnitOfMeasure: "PZA",
                    UnitPrice: 4000.00m,
                    VatRate: 0.16m,
                    RetentionRate: 0.00m
                )
            }
        );

        var result = await service.CreatePurchaseOrderAsync(request, 1);

        result.Should().NotBeNull();
        result.OrderFolio.Should().StartWith("OC-");

        result.Subtotal.Should().Be(18000.00m);
        result.TaxAmount.Should().Be(2880.00m);
        result.TotalAmount.Should().Be(20880.00m);
        result.ApprovalStatus.Should().Be("PENDING");
        result.Items.Should().HaveCount(2);

        result.RequiredApprovalLevels.Should().Be(1);
        result.ApprovalSteps.Should().HaveCount(1);
    }

    [Fact]
    public async Task AuthorizePurchaseOrderAsync_ShouldAdvanceStepsAndMarkAuthorized()
    {
        using var dbContext = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IProcurementApprovalPolicy>(1))
            .Returns(new DefaultProcurementApprovalPolicy());

        var service = new ProcurementWorkflowService(
            dbContext,
            policyMock.Object,
            NullLogger<ProcurementWorkflowService>.Instance);

        var request = new CreateProcurementWorkflowOrderRequest(
            RequisitionId: null,
            RequisitionFolio: null,
            VendorId: 12,
            VendorName: "Filtros y Lubricantes Industriales",
            VendorRfc: "FLI120304XY1",
            DestinationType: "WORKSHOP",
            DestinationId: 1,
            DestinationName: "Taller Matriz",
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(3),
            Currency: "MXN",
            PaymentTerms: "CONTADO",
            Notes: "Pedido de aceites sintéticos",
            Items: new List<CreateProcurementWorkflowOrderItemRequest>
            {
                new(
                    PartItemId: 201,
                    PartNumber: "OIL-15W40-DRUM",
                    Description: "Tambor 208L Aceite Sintético 15W40",
                    WarehouseId: 1,
                    WarehouseName: "Almacén Principal",
                    Quantity: 2,
                    UnitOfMeasure: "TAM",
                    UnitPrice: 20000.00m,
                    VatRate: 0.16m,
                    RetentionRate: 0.00m
                )
            }
        );

        var created = await service.CreatePurchaseOrderAsync(request, 1);
        created.ApprovalStatus.Should().Be("PENDING");
        created.RequiredApprovalLevels.Should().Be(2);

        var authStep1 = new AuthorizePurchaseOrderRequest(
            ApproverUserId: 101,
            ApproverUserName: "carlos.compras",
            ApproverRole: "PURCHASER",
            Decision: "APPROVED",
            Comments: "Cotización revisada con el proveedor, precio verificado");

        var afterStep1 = await service.AuthorizePurchaseOrderAsync(created.Id, authStep1, 1);
        afterStep1.ApprovalStatus.Should().Be("IN_REVIEW");
        afterStep1.CurrentApprovalLevel.Should().Be(2);

        var authStep2 = new AuthorizePurchaseOrderRequest(
            ApproverUserId: 102,
            ApproverUserName: "mario.supervisor",
            ApproverRole: "MAINTENANCE_SUPERVISOR",
            Decision: "APPROVED",
            Comments: "Autorizado para programa de mantenimiento preventivo");

        var afterStep2 = await service.AuthorizePurchaseOrderAsync(created.Id, authStep2, 1);

        afterStep2.ApprovalStatus.Should().Be("AUTHORIZED");
        afterStep2.ApprovalSteps.All(s => s.Decision == "APPROVED").Should().BeTrue();
    }
}
