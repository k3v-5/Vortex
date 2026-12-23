using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;
using Vortex.Application.Features.AdvancedFreightOrders.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public partial class AdvancedFreightOrdersPhase164Tests
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly AdvancedFreightOrderService _service;

    public AdvancedFreightOrdersPhase164Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"AdvancedFreightOrdersDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 1);

        var services = new ServiceCollection();
        services.AddTransient<DefaultAdvancedFreightOrderPolicy>();
        services.AddTransient<StrictProfileAdvancedFreightOrderPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new AdvancedFreightOrderService(_context, _policyProvider, NullLogger<AdvancedFreightOrderService>.Instance);
    }

    [Fact]
    public void DefaultPolicy_StandardValues_ShouldReturnExpectedDefaults()
    {
        var policy = new DefaultAdvancedFreightOrderPolicy();

        policy.AdditionalChargeManagerApprovalThreshold.Should().Be(3000.00m);
        policy.RequiresPurchaseOrderToAuthorizeDispatch.Should().BeFalse();
        policy.RequiresStrictEdiHashValidation.Should().BeTrue();
        policy.MaximumAllowedEdiErrorThresholdPercentage.Should().Be(10);

        policy.EvaluateAdditionalChargeApprovalRequirement(2500m, "DEMORAS", out var reqDirector1).Should().BeFalse();
        reqDirector1.Should().BeFalse();

        policy.EvaluateAdditionalChargeApprovalRequirement(5000m, "DEMORAS", out var reqDirector2).Should().BeTrue();
        reqDirector2.Should().BeFalse();

        policy.EvaluateAdditionalChargeApprovalRequirement(20000m, "DEMORAS", out var reqDirector3).Should().BeTrue();
        reqDirector3.Should().BeTrue();
    }

    [Fact]
    public void StrictProfilePolicy_StrictRules_ShouldEnforceAutomotiveCtpat()
    {
        var policy = new StrictProfileAdvancedFreightOrderPolicy();

        policy.AdditionalChargeManagerApprovalThreshold.Should().Be(1000.00m);
        policy.RequiresPurchaseOrderToAuthorizeDispatch.Should().BeTrue();
        policy.MaximumAllowedEdiErrorThresholdPercentage.Should().Be(0);

        var validWithoutPo = policy.ValidateDispatchPurchaseOrder(null, 15000m, out var rejection);
        validWithoutPo.Should().BeFalse();
        rejection.Should().Contain("Seguridad");

        var validWithPo = policy.ValidateDispatchPurchaseOrder("PO-AUTO-9988", 15000m, out var rejectionOk);
        validWithPo.Should().BeTrue();
        rejectionOk.Should().BeEmpty();
    }

    [Fact]
    public async Task UploadEdiBatch_WithValidChecksum_ShouldSucceedAndCalculateErrorStatus()
    {
        var request = new UploadEdiBatchRequest(
            TradingPartnerCode: "GM-MEXICO",
            TradingPartnerName: "GENERAL MOTORS DE MEXICO S DE RL DE CV",
            TransactionType: EdiTransactionType.Edi204MotorCarrierLoadTender,
            OriginalFileName: "GM_204_20261017_001.edi",
            StorageUrl: "https://blob.vortex.com/edi/GM_204_001.edi",
            FileSha256Checksum: "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
            TotalRecordsCount: 25,
            SuccessfulOrdersGeneratedCount: 25,
            ErrorRecordsCount: 0,
            ProcessingSummary: "Lote de 25 tenders procesado exitosamente.",
            ErrorRecords: null
        );

        var result = await _service.UploadEdiBatchAsync(request, 1, "EdiWorker");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.BatchFolio.Should().StartWith("EDI-");
        result.Value.TradingPartnerCode.Should().Be("GM-MEXICO");
        result.Value.Status.Should().Be(EdiBatchStatus.ProcessedOk);
        result.Value.SuccessfulOrdersGeneratedCount.Should().Be(25);
    }

    [Fact]
    public async Task UploadEdiBatch_WithErrors_ShouldRecordErrorEntries()
    {
        var errorItems = new List<CreateEdiErrorRequest>
        {
            new(RecordLineNumber: 4, SegmentIdentifier: "N1*ST", ErrorCode: "ERR_ZIP_INVALID", ErrorDescription: "Código postal de destino no coincide con catálogo SAT.", RawSegmentContent: "N1*ST*DESTINO*92*00000"),
            new(RecordLineNumber: 12, SegmentIdentifier: "G62*68", ErrorCode: "ERR_APPT_PAST", ErrorDescription: "Cita requerida en fecha anterior a la transmisión.", RawSegmentContent: "G62*68*20261010")
        };

        var request = new UploadEdiBatchRequest(
            TradingPartnerCode: "FORD-HERMOSILLO",
            TradingPartnerName: "FORD MOTOR COMPANY MEXICO",
            TransactionType: EdiTransactionType.Edi204MotorCarrierLoadTender,
            OriginalFileName: "FORD_204_ERRORS.edi",
            StorageUrl: "https://blob.vortex.com/edi/ford_err.edi",
            FileSha256Checksum: "d41d8cd98f00b204e9800998ecf8427e00000000000000000000000000000000",
            TotalRecordsCount: 10,
            SuccessfulOrdersGeneratedCount: 8,
            ErrorRecordsCount: 2,
            ProcessingSummary: "Lote con 2 observaciones de sintaxis.",
            ErrorRecords: errorItems
        );

        var result = await _service.UploadEdiBatchAsync(request, 1, "EdiWorker");

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(EdiBatchStatus.ProcessedWithErrors);
        result.Value.ErrorRecordsCount.Should().Be(2);

        var errorsResult = await _service.GetEdiErrorsAsync(batchId: result.Value.Id, isResolved: false, companyId: 1);
        errorsResult.IsSuccess.Should().BeTrue();
        errorsResult.Value.Should().HaveCount(2);
        errorsResult.Value.First().ErrorCode.Should().Be("ERR_ZIP_INVALID");
    }

    [Fact]
    public async Task ResolveEdiError_ShouldUpdateStatusAndMarkBatchOkWhenAllResolved()
    {
        var errorItems = new List<CreateEdiErrorRequest>
        {
            new(RecordLineNumber: 1, SegmentIdentifier: "S5", ErrorCode: "ERR_REF", ErrorDescription: "Referencia de parada inválida", RawSegmentContent: "S5*1*CL")
        };

        var batchReq = new UploadEdiBatchRequest(
            TradingPartnerCode: "STELLANTIS",
            TradingPartnerName: "STELLANTIS MEXICO",
            TransactionType: EdiTransactionType.Edi204MotorCarrierLoadTender,
            OriginalFileName: "STELLANTIS_204.edi",
            StorageUrl: "https://blob.vortex.com/edi/st.edi",
            FileSha256Checksum: "ffffffffffffffffffffffffffffffffffffffffffffffffffffffffffffffff",
            TotalRecordsCount: 5,
            SuccessfulOrdersGeneratedCount: 4,
            ErrorRecordsCount: 1,
            ProcessingSummary: "1 error pendiente.",
            ErrorRecords: errorItems
        );

        var batchRes = await _service.UploadEdiBatchAsync(batchReq, 1, "EdiWorker");
        var errors = await _service.GetEdiErrorsAsync(batchId: batchRes.Value.Id, companyId: 1);
        var errId = errors.Value.First().Id;

        var resolveResult = await _service.ResolveEdiErrorAsync(errId, new ResolveEdiErrorRequest("Se corrigió el catálogo de paradas en el cliente.", "TrafficSupervisor"), 1);

        resolveResult.IsSuccess.Should().BeTrue();
        resolveResult.Value.IsResolved.Should().BeTrue();

        var batches = await _service.GetEdiBatchesAsync(companyId: 1);
        var updatedBatch = batches.Value.First(b => b.Id == batchRes.Value.Id);
        updatedBatch.Status.Should().Be(EdiBatchStatus.ProcessedOk);
    }

    [Fact]
    public async Task CreateFreightOrderPlan_WithItems_ShouldComputeWeightRevenueAndGeneratePlanFolio()
    {
        var items = new List<CreateFreightOrderPlanItemRequest>
        {
            new(SequenceOrder: 1, ProductDescription: "MOTORES AUTOMOTRICES V6", ProductSkuCode: "ENG-V6-001", CargoWeightKg: 12500m, PackageCount: 10, PackagingType: "RACK_METALICO", RequiredDeliveryAppointmentUtc: DateTime.UtcNow.AddDays(2), CustomerPurchaseOrderNumber: "PO-GM-1122"),
            new(SequenceOrder: 2, ProductDescription: "TRANSMISIONES AUTOMATICAS 8-SPEED", ProductSkuCode: "TRN-08-002", CargoWeightKg: 14000m, PackageCount: 12, PackagingType: "RACK_METALICO", RequiredDeliveryAppointmentUtc: DateTime.UtcNow.AddDays(3), CustomerPurchaseOrderNumber: "PO-GM-1123")
        };

        var request = new CreateFreightOrderPlanRequest(
            PlanName: "PLAN SEMANAL SILAO - RAMOS ARIZPE OCT 2026",
            CommercialAccountId: 10,
            CommercialAccountName: "GENERAL MOTORS SILAO",
            OriginHubName: "HUB SILAO GUANAJUATO",
            DestinationHubName: "PLANTA RAMOS ARIZPE COAHUILA",
            ProgrammedStartDateUtc: DateTime.UtcNow.AddDays(1),
            ProgrammedEndDateUtc: DateTime.UtcNow.AddDays(7),
            SpecialOperatingInstructions: "Unidades con custodia satelital activa y operador con certificación Seguridad.",
            Items: items
        );

        var result = await _service.CreateFreightOrderPlanAsync(request, 1, "PlannerAgent");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.PlanFolio.Should().StartWith("PLAN-");
        result.Value.TotalTargetShipments.Should().Be(2);
        result.Value.EstimatedTotalWeightTons.Should().Be(26.5m); 
        result.Value.EstimatedTotalFreightRevenue.Should().Be(33125.00m); 
        result.Value.Status.Should().Be(FreightOrderPlanStatus.Draft);
        result.Value.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task ExecuteFreightOrderPlan_ShouldGenerateOrdersAndCompletePlan()
    {
        var items = new List<CreateFreightOrderPlanItemRequest>
        {
            new(SequenceOrder: 1, ProductDescription: "ACERO EN ROLLO", ProductSkuCode: "STEEL-ROLL-01", CargoWeightKg: 22000m, PackageCount: 2, PackagingType: "BOBINA", RequiredDeliveryAppointmentUtc: DateTime.UtcNow.AddDays(2), CustomerPurchaseOrderNumber: "PO-TERMIUM-501")
        };

        var planReq = new CreateFreightOrderPlanRequest(
            PlanName: "PLAN MOVIMIENTO MONTERREY - PUEBLA",
            CommercialAccountId: 20,
            CommercialAccountName: "TERNA STEEL MEXICO",
            OriginHubName: "CEDIS MONTERREY",
            DestinationHubName: "PLANTA PUEBLA",
            ProgrammedStartDateUtc: DateTime.UtcNow.AddDays(1),
            ProgrammedEndDateUtc: DateTime.UtcNow.AddDays(3),
            SpecialOperatingInstructions: "Plataforma 48ft con bandas de sujeción reforzadas.",
            Items: items
        );

        var planResult = await _service.CreateFreightOrderPlanAsync(planReq, 1, "PlannerAgent");

        var execReq = new ExecuteFreightOrderPlanRequest(planResult.Value.Id, "TrafficManager");
        var execResult = await _service.ProcessFreightOrderPlanAsync(execReq, 1);

        execResult.IsSuccess.Should().BeTrue();
        execResult.Value.Status.Should().Be(FreightOrderPlanStatus.Completed);
        execResult.Value.GeneratedOrdersCount.Should().Be(1);
        execResult.Value.Items.First().IsOrderGenerated.Should().BeTrue();
        execResult.Value.Items.First().GeneratedFreightOrderFolio.Should().StartWith("PED-PLAN-");
    }

    [Fact]
    public async Task CreateAdditionalChargeRequest_ShouldRecordRequestedState()
    {
        var request = new CreateAdditionalChargeRequest(
            FreightOrderFolio: "PED-2026-09912",
            CommercialAccountId: 15,
            CommercialAccountName: "WALMART LOGISTICA MEXICO",
            ChargeConceptCode: "DEMORAS_CARGA",
            ChargeConceptName: "ESTADIA Y DEMORAS EN ANDEN EXCESO 6 HORAS",
            RequestedAmount: 4500.00m,
            Currency: "MXN",
            JustificationReason: "Tiempo de espera en rampa de recibo superó las 8 horas documentadas en bitácora.",
            RequestedBy: "Operador Juan Perez"
        );

        var result = await _service.CreateAdditionalChargeRequestAsync(request, 1, "Dispatcher1");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("CHG-");
        result.Value.Status.Should().Be(AdditionalChargeStatus.Requested);
        result.Value.RequestedAmount.Should().Be(4500.00m);
    }

    [Fact]
    public async Task EvaluateAdditionalCharge_Approval_ShouldAuthorizeAndTransitionToApprovedOrInvoiced()
    {
        var chargeReq = new CreateAdditionalChargeRequest(
            FreightOrderFolio: "PED-2026-09913",
            CommercialAccountId: 15,
            CommercialAccountName: "WALMART LOGISTICA MEXICO",
            ChargeConceptCode: "CUSTODIA_ARMADA",
            ChargeConceptName: "SERVICIO DE ESCOLTA ARMADA TRAMO CRITICO",
            RequestedAmount: 8500.00m,
            Currency: "MXN",
            JustificationReason: "Requisito de seguro por valor de carga.",
            RequestedBy: "Dispatcher1"
        );

        var createResult = await _service.CreateAdditionalChargeRequestAsync(chargeReq, 1, "Dispatcher1");

        var evalReq = new EvaluateAdditionalChargeDecisionRequest(
            Approved: true,
            DecisionBy: "GerenteOperaciones",
            Comments: "Autorizado conforme a tarifa pactada en convenio anexo C.",
            GeneratedInvoiceFolio: "FAC-ACC-2026-0044"
        );

        var evalResult = await _service.EvaluateAdditionalChargeAsync(createResult.Value.Id, evalReq, 1);

        evalResult.IsSuccess.Should().BeTrue();
        evalResult.Value.Status.Should().Be(AdditionalChargeStatus.Invoiced);
        evalResult.Value.AuthorizedBy.Should().Be("GerenteOperaciones");
        evalResult.Value.GeneratedInvoiceFolio.Should().Be("FAC-ACC-2026-0044");
    }

    private class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
