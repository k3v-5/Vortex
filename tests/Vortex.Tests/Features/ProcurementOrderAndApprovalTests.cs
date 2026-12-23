using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Application.Features.Procurement;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class ProcurementOrderAndApprovalTests
{
    [Fact]
    public async Task CreatePurchaseOrder_Company1_UnderThreshold_RequiresSingleApproval()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var orderRequest = new CreateProcurementOrderRequest(
            CompanyId: 1,
            PurchaseRequisitionId: null,
            VendorQuotationId: null,
            VendorId: 12,
            VendorName: "Llantas del Centro SA",
            VendorRfc: "LCE050505XX1",
            VendorEmail: "contacto@llantas.com",
            VendorPhone: "555-987-6543",
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(5),
            DestinationType: PurchaseDestinationType.Almacen,
            TargetUnitNumber: "",
            CostCenterCode: "CC-LLANTAS",
            Currency: "MXN",
            ExchangeRate: 1m,
            PaymentTerms: "Crédito 45 días",
            Observations: "Juego de neumáticos",
            Items: new List<CreateProcurementOrderItemRequest>
            {
                new(null, "LLANTA-11R22.5", "Llanta Direccional Michelin 11R22.5", "MICH-XZE", 4m, "PZA", 8000m, 0m, 16m, 1, "")
            }
        );

        var result = await service.CreatePurchaseOrderAsync(orderRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAmount.Should().Be(37120m);
        result.Value.RequiresDualApproval.Should().BeFalse();
    }

    [Fact]
    public async Task ApprovePurchaseOrder_SingleApproval_ShouldAuthorizeAndSealSha256()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var orderRequest = new CreateProcurementOrderRequest(
            1, null, null, 12, "Llantas del Centro SA", "LCE050505XX1", "c@ll.com", "555-1",
            DateTime.UtcNow.AddDays(5), PurchaseDestinationType.Almacen, "", "CC-01",
            "MXN", 1m, "Crédito", "Nota",
            new List<CreateProcurementOrderItemRequest>
            {
                new(null, "ITEM-01", "Item Normal", "P-01", 1m, "PZA", 5000m, 0m, 16m, 1, "")
            }
        );
        var created = await service.CreatePurchaseOrderAsync(orderRequest);

        var approveResult = await service.ApprovePurchaseOrderAsync(new ApproveProcurementOrderRequest(
            created.Value.Id,
            ApprovedByUser: "DirectorCompras",
            IsSecondApproval: false,
            Notes: "Aprobado por presupuesto ordinario"
        ));

        approveResult.IsSuccess.Should().BeTrue();
        approveResult.Value.Status.Should().Be(PurchaseOrderStatus.Autorizada);
        approveResult.Value.FirstApprovedByUser.Should().Be("DirectorCompras");
        approveResult.Value.ApprovalDigestSha256.Should().NotBeNullOrWhiteSpace();
        approveResult.Value.ApprovalDigestSha256!.Length.Should().Be(64);
    }

    [Fact]
    public async Task CreatePurchaseOrder_Company2_Over50k_RequiresDualApproval()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 2);

        var orderRequest = new CreateProcurementOrderRequest(
            CompanyId: 2,
            PurchaseRequisitionId: null,
            VendorQuotationId: null,
            VendorId: 55,
            VendorName: "Motores Pesados de México",
            VendorRfc: "MPM880808AA1",
            VendorEmail: "motores@mpm.com",
            VendorPhone: "555-333-2211",
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(10),
            DestinationType: PurchaseDestinationType.Taller,
            TargetUnitNumber: "ECO-900",
            CostCenterCode: "CC-MTO-02",
            Currency: "MXN",
            ExchangeRate: 1m,
            PaymentTerms: "Crédito 30 días",
            Observations: "Reparación mayor de motor",
            Items: new List<CreateProcurementOrderItemRequest>
            {
                new(null, "KIT-OVERHAUL", "Kit Overhaul Cummins ISX 450", "KIT-ISX-01", 1m, "JGO", 65000m, 0m, 16m, 1, "")
            }
        );

        var result = await service.CreatePurchaseOrderAsync(orderRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAmount.Should().Be(75400m);
        result.Value.RequiresDualApproval.Should().BeTrue();
    }

    [Fact]
    public async Task ApprovePurchaseOrder_Company2_FirstApproval_RemainsPendingSecondApproval()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 2);

        var orderRequest = new CreateProcurementOrderRequest(
            2, null, null, 55, "Motores Pesados de México", "MPM880808AA1", "m@mpm.com", "555",
            DateTime.UtcNow.AddDays(10), PurchaseDestinationType.Taller, "ECO-900", "CC-02",
            "MXN", 1m, "Crédito", "Kit",
            new List<CreateProcurementOrderItemRequest>
            {
                new(null, "KIT", "Kit", "K1", 1m, "JGO", 60000m, 0m, 16m, 1, "")
            }
        );
        var created = await service.CreatePurchaseOrderAsync(orderRequest);

        var firstApproval = await service.ApprovePurchaseOrderAsync(new ApproveProcurementOrderRequest(
            created.Value.Id,
            ApprovedByUser: "GerenteMantenimiento",
            IsSecondApproval: false,
            Notes: "Visto bueno técnico"
        ));

        firstApproval.IsSuccess.Should().BeTrue();
        firstApproval.Value.FirstApprovedByUser.Should().Be("GerenteMantenimiento");
        firstApproval.Value.Status.Should().Be(PurchaseOrderStatus.PorAutorizar);
        firstApproval.Value.ApprovalDigestSha256.Should().BeNull();
    }

    [Fact]
    public async Task ApprovePurchaseOrder_Company2_SecondApproval_SameUser_ShouldFail()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 2);

        var orderRequest = new CreateProcurementOrderRequest(
            2, null, null, 55, "Motores", "MPM880808AA1", "m@mpm.com", "555",
            DateTime.UtcNow.AddDays(10), PurchaseDestinationType.Taller, "ECO-900", "CC-02",
            "MXN", 1m, "Crédito", "Kit",
            new List<CreateProcurementOrderItemRequest>
            {
                new(null, "KIT", "Kit", "K1", 1m, "JGO", 60000m, 0m, 16m, 1, "")
            }
        );
        var created = await service.CreatePurchaseOrderAsync(orderRequest);
        await service.ApprovePurchaseOrderAsync(new ApproveProcurementOrderRequest(created.Value.Id, "GerenteMantenimiento", false, ""));

        var secondApproval = await service.ApprovePurchaseOrderAsync(new ApproveProcurementOrderRequest(
            created.Value.Id,
            ApprovedByUser: "GerenteMantenimiento",
            IsSecondApproval: true,
            Notes: "Intento de segunda aprobación por la misma persona"
        ));

        secondApproval.IsSuccess.Should().BeFalse();
        secondApproval.Error.Should().Contain("distinto al primer autorizador");
    }

    [Fact]
    public async Task ApprovePurchaseOrder_Company2_SecondApproval_DifferentUser_ShouldAuthorizeAndSealSha256()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 2);

        var orderRequest = new CreateProcurementOrderRequest(
            2, null, null, 55, "Motores", "MPM880808AA1", "m@mpm.com", "555",
            DateTime.UtcNow.AddDays(10), PurchaseDestinationType.Taller, "ECO-900", "CC-02",
            "MXN", 1m, "Crédito", "Kit",
            new List<CreateProcurementOrderItemRequest>
            {
                new(null, "KIT", "Kit", "K1", 1m, "JGO", 60000m, 0m, 16m, 1, "")
            }
        );
        var created = await service.CreatePurchaseOrderAsync(orderRequest);
        await service.ApprovePurchaseOrderAsync(new ApproveProcurementOrderRequest(created.Value.Id, "GerenteMantenimiento", false, ""));

        var secondApproval = await service.ApprovePurchaseOrderAsync(new ApproveProcurementOrderRequest(
            created.Value.Id,
            ApprovedByUser: "DirectorGeneral",
            IsSecondApproval: true,
            Notes: "Autorización ejecutiva concedida"
        ));

        secondApproval.IsSuccess.Should().BeTrue();
        secondApproval.Value.Status.Should().Be(PurchaseOrderStatus.Autorizada);
        secondApproval.Value.SecondApprovedByUser.Should().Be("DirectorGeneral");
        secondApproval.Value.ApprovalDigestSha256.Should().NotBeNullOrWhiteSpace();
        secondApproval.Value.ApprovalDigestSha256!.Length.Should().Be(64);
    }

    [Fact]
    public async Task GetDashboardSummary_ShouldReturnAggregatedMetrics()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        await service.CreateRequisitionAsync(new CreatePurchaseRequisitionRequest(
            1, 1, "User", "Dept", PurchaseDestinationType.Taller, "ECO-1", "CC-1",
            DateTime.UtcNow.AddDays(1), "Justificación",
            new List<CreatePurchaseRequisitionItemRequest> { new("IT1", "Desc", "P1", 1m, "PZA", 100m, "") }
        ));

        await service.CreatePurchaseOrderAsync(new CreateProcurementOrderRequest(
            1, null, null, 99, "Proveedor Demo", "PRD010101AA1", "p@demo.com", "123",
            DateTime.UtcNow.AddDays(2), PurchaseDestinationType.Almacen, "", "CC-1",
            "MXN", 1m, "Contado", "Observaciones",
            new List<CreateProcurementOrderItemRequest> { new(null, "IT1", "Desc", "P1", 2m, "PZA", 500m, 0m, 16m, 1, "") }
        ));

        var summary = await service.GetDashboardSummaryAsync(1);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.OpenRequisitionsCount.Should().BeGreaterThanOrEqualTo(1);
        summary.Value.OrdersAwaitingApprovalCount.Should().BeGreaterThanOrEqualTo(1);
        summary.Value.ActiveSuppliersCount.Should().BeGreaterThanOrEqualTo(1);
    }
}
