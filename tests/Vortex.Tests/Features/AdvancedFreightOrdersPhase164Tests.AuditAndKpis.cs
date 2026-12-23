using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public partial class AdvancedFreightOrdersPhase164Tests
{
    [Fact]
    public async Task RegisterDispatchAuditItem_ShouldEnforcePolicyAndRiskLevel()
    {
        var request = new RegisterDispatchAuditItemRequest(
            FreightOrderFolio: "PED-2026-00881",
            AuditCategory: "SIN_ORDEN_COMPRA",
            CommercialAccountId: 12,
            CommercialAccountName: "CERVECERIA MODELO DE MEXICO",
            DispatchTractorUnitNumber: "ECO-1044",
            OperatorFullName: "CARLOS MARQUEZ DOMINGUEZ",
            FreightTotalAmount: 75000.00m,
            Currency: "MXN",
            DispatchTimestampUtc: DateTime.UtcNow,
            RiskLevel: "ALTO",
            DetectionFindings: "Unidad despachada en patio sin número de PO oficial en sistema."
        );

        var result = await _service.CreateDispatchAuditItemAsync(request, 1, "AuditAuditor");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.RiskLevel.Should().Be("ALTO");
        result.Value.DetectionFindings.Should().Contain("Aviso Normativo");
        result.Value.IsRegularized.Should().BeFalse();
    }

    [Fact]
    public async Task RegularizeDispatchAuditItem_ShouldMarkRegularized()
    {
        var request = new RegisterDispatchAuditItemRequest(
            FreightOrderFolio: "PED-2026-00882",
            AuditCategory: "SIN_ORDEN_COMPRA",
            CommercialAccountId: 12,
            CommercialAccountName: "CERVECERIA MODELO DE MEXICO",
            DispatchTractorUnitNumber: "ECO-1045",
            OperatorFullName: "ESTEBAN QUITO LARA",
            FreightTotalAmount: 32000.00m,
            Currency: "MXN",
            DispatchTimestampUtc: DateTime.UtcNow,
            RiskLevel: "MEDIO",
            DetectionFindings: "Falta PO pero cliente envió correo de confirmación de despacho."
        );

        var auditItem = await _service.CreateDispatchAuditItemAsync(request, 1, "AuditAuditor");

        var regReq = new RegularizeDispatchAuditItemRequest(
            RegularizationNotes: "Cliente envió PO formal PO-MOD-2026-9901; regularizado en cobranza.",
            RegularizedBy: "AuditorSenior"
        );

        var regResult = await _service.RegularizeDispatchAuditItemAsync(auditItem.Value.Id, regReq, 1);

        regResult.IsSuccess.Should().BeTrue();
        regResult.Value.IsRegularized.Should().BeTrue();
        regResult.Value.RegularizationNotes.Should().Contain("PO-MOD-2026-9901");
    }

    [Fact]
    public async Task GetKpis_ShouldReturnAccurateAggregatedMetrics()
    {
        var ediReq = new UploadEdiBatchRequest("AUDI", "AUDI MEXICO", EdiTransactionType.Edi204MotorCarrierLoadTender, "audi.edi", "url", "0000000000000000000000000000000000000000000000000000000000000000", 1, 1, 0, null, null);
        await _service.UploadEdiBatchAsync(ediReq, 1, "User");

        var items = new List<CreateFreightOrderPlanItemRequest> { new(1, "Prod", "SKU", 1000m, 1, "TARIMA", DateTime.UtcNow, "PO1") };
        await _service.CreateFreightOrderPlanAsync(new CreateFreightOrderPlanRequest("Plan Test", 1, "Client", "H1", "H2", DateTime.UtcNow, DateTime.UtcNow.AddDays(1), null, items), 1, "User");

        await _service.CreateAdditionalChargeRequestAsync(new CreateAdditionalChargeRequest("PED-001", 1, "Client", "DEM", "Demoras", 3500m, "MXN", "Justif", "User"), 1, "User");

        await _service.CreateDispatchAuditItemAsync(new RegisterDispatchAuditItemRequest("PED-001", "SIN_OC", 1, "Client", "ECO-1", "Operador", 10000m, "MXN", DateTime.UtcNow, "ALTO", "Hallazgo"), 1, "User");

        var kpisResult = await _service.GetKpisAsync(companyId: 1);

        kpisResult.IsSuccess.Should().BeTrue();
        kpisResult.Value.TotalEdiBatchesReceived.Should().Be(1);
        kpisResult.Value.TotalPendingLoadPlans.Should().Be(1);
        kpisResult.Value.PendingAdditionalChargesCount.Should().Be(1);
        kpisResult.Value.TotalAdditionalChargesAmount.Should().Be(3500m);
        kpisResult.Value.HighRiskUnbilledDispatchesCount.Should().Be(1);
    }
}
