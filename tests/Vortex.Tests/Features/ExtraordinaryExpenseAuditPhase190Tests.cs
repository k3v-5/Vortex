using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class ExtraordinaryExpenseAuditPhase190Tests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new VortexDbContext(options);
    }

    private ITenantPolicyProvider CreateMockPolicyProvider()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new DefaultExtraordinaryExpenseAuditPolicy();
        var specializedPolicy = new StrictProfileExtraordinaryExpenseAuditPolicy();

        mock.Setup(p => p.GetPolicy<IExtraordinaryExpenseAuditPolicy>(1))
            .Returns(defaultPolicy);
        mock.Setup(p => p.GetPolicy<IExtraordinaryExpenseAuditPolicy>(2))
            .Returns(specializedPolicy);

        return mock.Object;
    }

    [Fact]
    public void MultiTenantPolicy_Company1_DefaultRules_ShouldEnforceStandardLimits()
    {

        var policy = new DefaultExtraordinaryExpenseAuditPolicy();

        policy.GetMaxUnapprovedExpenseReceiptThreshold(1).Should().Be(5000m);
        policy.RequiresSupervisorApprovalForCancellation(1, "FACTURA").Should().BeTrue();
        policy.RequiresSupervisorApprovalForCancellation(1, "LIQUIDACION").Should().BeTrue();
        policy.RequiresSupervisorApprovalForCancellation(1, "PRODUCTO").Should().BeFalse();
        policy.GetMaxCancellationDaysWindow(1).Should().Be(7);
        policy.RequiresTicketOrFiscalUuid(1, 1000m).Should().BeFalse();
        policy.RequiresTicketOrFiscalUuid(1, 2000m).Should().BeTrue();
    }

    [Fact]
    public void MultiTenantPolicy_Company2_SpecializedRules_ShouldEnforceStrictSecurity()
    {

        var policy = new StrictProfileExtraordinaryExpenseAuditPolicy();

        policy.GetMaxUnapprovedExpenseReceiptThreshold(2).Should().Be(2500m);
        policy.RequiresSupervisorApprovalForCancellation(2, "PRODUCTO").Should().BeTrue();
        policy.RequiresSupervisorApprovalForCancellation(2, "VIAJE").Should().BeTrue();
        policy.GetMaxCancellationDaysWindow(2).Should().Be(3);
        policy.RequiresTicketOrFiscalUuid(2, 600m).Should().BeTrue();
        policy.RequiresTicketOrFiscalUuid(2, 400m).Should().BeFalse();
    }

    [Fact]
    public async Task CreateReceipt_WhenBelowThreshold_ShouldAutoApproveWithDigitalSignature()
    {

        using var db = CreateInMemoryDbContext();
        var policyProvider = CreateMockPolicyProvider();
        var service = new ExtraordinaryExpenseAuditService(db, policyProvider);

        var request = new CreateExtraordinaryExpenseReceiptRequest(
            CompanyId: 1,
            DriverEmployeeId: 101,
            DriverFullName: "Juan Pérez Operador",
            TractorUnitCode: "T-101",
            TrailerCode: "R-501",
            TripAssignmentId: 5001,
            TripFolio: "VIA-2026-0001",
            Notes: "Gastos menores de báscula",
            Details: new List<CreateExtraordinaryExpenseReceiptDetailRequest>
            {
                new(
                    ExpenseConceptId: 1,
                    ConceptCode: "BASCULA",
                    ConceptName: "Pesaje de báscula carretera",
                    AmountMxn: 350m,
                    TaxAmountMxn: 56m,
                    TicketOrInvoiceRef: "TCK-9988",
                    FiscalUuid: null,
                    ProviderName: "Básculas del Norte",
                    Justification: "Pesaje obligatorio SCT"
                )
            }
        );

        var result = await service.CreateReceiptAsync(request);

        result.Should().NotBeNull();
        result.Status.Should().Be("AUTORIZADO");
        result.TotalAmountMxn.Should().Be(406m);
        result.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();
        result.ReceiptFolio.Should().StartWith("GER-");
        result.Details.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateReceipt_WhenExceedsThreshold_ShouldBePendingUntilAuthorized()
    {

        using var db = CreateInMemoryDbContext();
        var policyProvider = CreateMockPolicyProvider();
        var service = new ExtraordinaryExpenseAuditService(db, policyProvider);

        var request = new CreateExtraordinaryExpenseReceiptRequest(
            CompanyId: 1,
            DriverEmployeeId: 102,
            DriverFullName: "Carlos Gómez",
            TractorUnitCode: "T-202",
            TrailerCode: null,
            TripAssignmentId: 5002,
            TripFolio: "VIA-2026-0002",
            Notes: "Reparación emergente de radiador en carretera",
            Details: new List<CreateExtraordinaryExpenseReceiptDetailRequest>
            {
                new(
                    ExpenseConceptId: 2,
                    ConceptCode: "MANIOBRA_MEC",
                    ConceptName: "Auxilio mecánico carretero",
                    AmountMxn: 6500m,
                    TaxAmountMxn: 1040m,
                    TicketOrInvoiceRef: "FAC-887766",
                    FiscalUuid: "ABCD-1234-EFGH",
                    ProviderName: "Taller San Luis",
                    Justification: "Fuga de anticongelante severa"
                )
            }
        );

        var created = await service.CreateReceiptAsync(request);

        created.Status.Should().Be("PENDIENTE");
        created.DigitalSignatureSha256.Should().BeNull();

        var authResult = await service.AuthorizeReceiptAsync(new AuthorizeExpenseReceiptRequest(
            ReceiptId: created.Id,
            Approved: true,
            RejectionReason: null,
            AuthorizedByUser: "DIRECTOR_OPERACIONES"
        ));

        authResult.Status.Should().Be("AUTORIZADO");
        authResult.AuthorizedBy.Should().Be("DIRECTOR_OPERACIONES");
        authResult.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task CreateReceipt_WhenTicketMissingForHighAmount_ShouldThrowInvalidOperationException()
    {

        using var db = CreateInMemoryDbContext();
        var policyProvider = CreateMockPolicyProvider();
        var service = new ExtraordinaryExpenseAuditService(db, policyProvider);

        var request = new CreateExtraordinaryExpenseReceiptRequest(
            CompanyId: 2, 
            DriverEmployeeId: 103,
            DriverFullName: "Pedro Infante",
            TractorUnitCode: "T-303",
            TrailerCode: null,
            TripAssignmentId: null,
            TripFolio: null,
            Notes: "Sin ticket",
            Details: new List<CreateExtraordinaryExpenseReceiptDetailRequest>
            {
                new(
                    ExpenseConceptId: 3,
                    ConceptCode: "PENSION",
                    ConceptName: "Pensión nocturna de tracto",
                    AmountMxn: 800m,
                    TaxAmountMxn: 0m,
                    TicketOrInvoiceRef: null,
                    FiscalUuid: null,
                    ProviderName: null,
                    Justification: "Pensión de emergencia"
                )
            }
        );

        var act = async () => await service.CreateReceiptAsync(request);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*requiere ticket o UUID fiscal*");
    }

    [Fact]
    public async Task TripSettlementAudit_ShouldRecordAuditLogAndSha256Hash()
    {

        using var db = CreateInMemoryDbContext();
        var policyProvider = CreateMockPolicyProvider();
        var service = new ExtraordinaryExpenseAuditService(db, policyProvider);

        var request = new CreateTripSettlementAuditLogRequest(
            CompanyId: 1,
            TripAssignmentId: 9001,
            TripFolio: "VIA-2026-9001",
            DriverEmployeeId: 201,
            DriverFullName: "Manuel Rodríguez",
            EventType: "DESAUTORIZACION",
            PreviousStatus: "AUTORIZADA",
            NewStatus: "REABIERTA",
            NetSettlementAmountMxn: 12450.50m,
            PerformedByUser: "AUDITOR_FISCAL",
            JustificationReason: "Discrepancia en vales de diésel reportados"
        );

        var result = await service.CreateSettlementAuditLogAsync(request);

        result.Should().NotBeNull();
        result.AuditFolio.Should().StartWith("BIT-");
        result.HashValidationSha256.Should().NotBeNullOrWhiteSpace();
        result.PreviousStatus.Should().Be("AUTORIZADA");
        result.NewStatus.Should().Be("REABIERTA");
    }

    [Fact]
    public async Task AutomaticReplenishment_ShouldFollowLifecycle_Solicitada_Autorizada_Desautorizada()
    {

        using var db = CreateInMemoryDbContext();
        var policyProvider = CreateMockPolicyProvider();
        var service = new ExtraordinaryExpenseAuditService(db, policyProvider);

        var createReq = new CreateAutomaticReplenishmentMovementRequest(
            CompanyId: 1,
            CashFundId: 10,
            CashFundName: "Caja Chica Monterrey Patio Norte",
            CustodianEmployeeId: 50,
            CustodianFullName: "Laura Martínez",
            RequestedAmountMxn: 15000m,
            Notes: "Reposición quincenal de caja de gastos menores"
        );

        var rep = await service.CreateReplenishmentAsync(createReq);
        rep.Status.Should().Be("SOLICITADA");
        rep.ReplenishmentFolio.Should().StartWith("REP-");

        var authRep = await service.AuthorizeReplenishmentAsync(rep.Id, "TESORERO_CORP", 14500m);
        authRep.Status.Should().Be("AUTORIZADA");
        authRep.ApprovedAmountMxn.Should().Be(14500m);
        authRep.AuthorizedBy.Should().Be("TESORERO_CORP");

        var disReq = new DisapproveReplenishmentRequest(
            ReplenishmentId: rep.Id,
            DisapprovedByUser: "CONTRALOR_GENERAL",
            DisapprovalReason: "Falta comprobación de dos facturas de peajes"
        );
        var disRep = await service.DisapproveReplenishmentAsync(disReq);
        disRep.Status.Should().Be("DESAUTORIZADA");
        disRep.DisapprovedBy.Should().Be("CONTRALOR_GENERAL");
        disRep.DisapprovalReason.Should().Contain("peajes");
    }

    [Fact]
    public async Task StatusAuditAndComments_ShouldRecordAndRetrieveProperly()
    {

        using var db = CreateInMemoryDbContext();
        var policyProvider = CreateMockPolicyProvider();
        var service = new ExtraordinaryExpenseAuditService(db, policyProvider);

        var comment = await service.CreateSettlementCommentAsync(new CreateTripSettlementCommentRequest(
            CompanyId: 1,
            TripAssignmentId: 777,
            TripFolio: "VIA-777",
            AuthorUserName: "SUPERVISOR_TRAFICO",
            Category: "DISCREPANCIA_COMBUSTIBLE",
            CommentText: "Diferencia de 45 litros entre odómetro y telemetría",
            RequiresSupervisorResolution: true
        ));

        comment.Should().NotBeNull();
        comment.IsResolved.Should().BeFalse();

        var statusAudit = await service.CreateStatusAuditLogAsync(new CreateOperationalStatusAuditLogRequest(
            CompanyId: 1,
            EntityType: "ORDEN_SERVICIO",
            EntityId: 555,
            EntityFolio: "OS-555",
            PreviousStatus: "ASIGNADA",
            NewStatus: "CANCELADA",
            ChangedByUser: "JEFE_TRAFICO",
            CancellationReasonId: 1,
            ReasonDescription: "Cancelación solicitada por cliente por reprogramación de ventana de carga",
            IsAccidentOrCasualty: false,
            Notes: null
        ));

        statusAudit.Should().NotBeNull();
        statusAudit.NewStatus.Should().Be("CANCELADA");

        var kpis = await service.GetKpisAsync(1);
        kpis.Should().NotBeNull();
        kpis.CancellationsMonthCount.Should().Be(1);
    }

    [Fact]
    public void Validators_WhenInvalidInputs_ShouldFail()
    {
        var receiptValidator = new CreateExtraordinaryExpenseReceiptRequestValidator();
        var badReceipt = new CreateExtraordinaryExpenseReceiptRequest(
            CompanyId: 0,
            DriverEmployeeId: 0,
            DriverFullName: "",
            TractorUnitCode: "",
            TrailerCode: null,
            TripAssignmentId: null,
            TripFolio: null,
            Notes: null,
            Details: new List<CreateExtraordinaryExpenseReceiptDetailRequest>()
        );
        var receiptResult = receiptValidator.Validate(badReceipt);
        receiptResult.IsValid.Should().BeFalse();

        var cancelReasonValidator = new CreateOperationCancellationReasonRequestValidator();
        var badReason = new CreateOperationCancellationReasonRequest(
            CompanyId: 0,
            Code: "",
            Name: "",
            ModuleCategory: "",
            RequiresSupervisorAuthorization: false,
            Description: null
        );
        var reasonResult = cancelReasonValidator.Validate(badReason);
        reasonResult.IsValid.Should().BeFalse();
    }
}
