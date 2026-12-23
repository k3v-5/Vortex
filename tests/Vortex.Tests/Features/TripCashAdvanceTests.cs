using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class TripCashAdvanceTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TripCashAdvanceTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private static TripCashAdvanceService CreateService(VortexDbContext context)
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<ITripCashAdvanceDisbursementPolicy>(1))
            .Returns(new DefaultTripCashAdvanceDisbursementPolicy());
        mock.Setup(p => p.GetPolicy<ITripCashAdvanceDisbursementPolicy>(2))
            .Returns(new StrictProfileTripCashAdvanceDisbursementPolicy());

        var logger = NullLogger<TripCashAdvanceService>.Instance;
        return new TripCashAdvanceService(context, mock.Object, logger);
    }

    [Fact]
    public async Task RequestOperatorAdvance_ShouldSucceed_ForValidDomesticRequest_Company1()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateTripCashAdvanceDisbursementRequest(
            CompanyId: 1,
            AssignmentOrderId: 101,
            TripReference: "VIAJE-2026-001",
            OperatorId: 45,
            OperatorName: "Juan Pérez Sánchez",
            SecondaryOperatorId: null,
            SecondaryOperatorName: null,
            ConceptId: 1,
            ConceptName: "ANTICIPO_GASTOS_VIAJE",
            Amount: 3500.0m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            DisbursementMethod: "SPEI",
            RecipientAccount: "012180015487965412",
            RecipientBank: "BBVA",
            Notes: "Anticipo de ruta MTY-CDMX",
            EstimatedFreightAmount: 10000.0m
        );

        var result = await service.RequestOperatorAdvanceAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.AdvanceNumber.Should().StartWith("ADV-");
        result.Value.Status.Should().Be("PENDIENTE");
        result.Value.Amount.Should().Be(3500.0m);
        result.Value.VoucherToken.Should().NotBeNullOrEmpty();

        var saved = await context.TripCashAdvanceDisbursements.FirstOrDefaultAsync();
        saved.Should().NotBeNull();
        saved!.OperatorName.Should().Be("Juan Pérez Sánchez");

        var audit = await context.CashAdvanceAuditLogs.FirstOrDefaultAsync();
        audit.Should().NotBeNull();
        audit!.Action.Should().Be("SOLICITUD_ANTICIPO");
    }

    [Fact]
    public async Task RequestOperatorAdvance_ShouldReject_WhenExceedingMaxFreightPercentage_Company1()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateTripCashAdvanceDisbursementRequest(
            CompanyId: 1,
            AssignmentOrderId: 102,
            TripReference: "VIAJE-2026-002",
            OperatorId: 46,
            OperatorName: "Roberto Gómez",
            SecondaryOperatorId: null,
            SecondaryOperatorName: null,
            ConceptId: 1,
            ConceptName: "ANTICIPO_GASTOS_VIAJE",
            Amount: 8000.0m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            DisbursementMethod: "SPEI",
            RecipientAccount: "012180015487965412",
            RecipientBank: "BBVA",
            Notes: "Excede el porcentaje",
            EstimatedFreightAmount: 10000.0m
        );

        var result = await service.RequestOperatorAdvanceAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el 70%");
    }

    [Fact]
    public async Task RequestOperatorAdvance_ShouldEnforceCtpatStrictRules_Company2()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var cashRequest = new CreateTripCashAdvanceDisbursementRequest(
            CompanyId: 2,
            AssignmentOrderId: 201,
            TripReference: "VIAJE-VTXSEC-001",
            OperatorId: 88,
            OperatorName: "Carlos Méndez (Fast Driver)",
            SecondaryOperatorId: null,
            SecondaryOperatorName: null,
            ConceptId: 1,
            ConceptName: "ANTICIPO_GASTOS_VIAJE",
            Amount: 2000.0m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            DisbursementMethod: "CASH",
            RecipientAccount: "1234567890",
            RecipientBank: "CAJA_PATIO",
            Notes: "Anticipo en efectivo",
            EstimatedFreightAmount: 10000.0m
        );

        var cashResult = await service.RequestOperatorAdvanceAsync(cashRequest, CancellationToken.None);
        cashResult.IsSuccess.Should().BeFalse();
        cashResult.Error.Should().Contain("prohíbe la dispersión de anticipos en efectivo");

        var overCapRequest = new CreateTripCashAdvanceDisbursementRequest(
            CompanyId: 2,
            AssignmentOrderId: 202,
            TripReference: "VIAJE-VTXSEC-002",
            OperatorId: 88,
            OperatorName: "Carlos Méndez",
            SecondaryOperatorId: null,
            SecondaryOperatorName: null,
            ConceptId: 1,
            ConceptName: "ANTICIPO_GASTOS_VIAJE",
            Amount: 6000.0m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            DisbursementMethod: "SPEI",
            RecipientAccount: "012180015487965412",
            RecipientBank: "BBVA",
            Notes: "Anticipo bancario excedido",
            EstimatedFreightAmount: 10000.0m
        );

        var overCapResult = await service.RequestOperatorAdvanceAsync(overCapRequest, CancellationToken.None);
        overCapResult.IsSuccess.Should().BeFalse();
        overCapResult.Error.Should().Contain("restringe el anticipo al 50%");
    }

    [Fact]
    public async Task AuthorizeOperatorAdvance_ShouldApproveAndRecordAudit()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var advance = new TripCashAdvanceDisbursement
        {
            CompanyId = 1,
            AdvanceNumber = "ADV-20261015-1111",
            AssignmentOrderId = 301,
            TripReference = "VIAJE-301",
            OperatorId = 12,
            OperatorName = "Miguel Torres",
            Amount = 4000.0m,
            Currency = "MXN",
            DisbursementMethod = "SPEI",
            Status = "PENDIENTE"
        };
        context.TripCashAdvanceDisbursements.Add(advance);
        await context.SaveChangesAsync();

        var authRequest = new AuthorizeCashAdvanceRequest(
            AdvanceId: advance.Id,
            Approve: true,
            RejectionReason: null,
            AuthorizedBy: "GERENCIA_OPERACIONES"
        );

        var result = await service.AuthorizeOperatorAdvanceAsync(authRequest, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("AUTORIZADO");
        result.Value.AuthorizedBy.Should().Be("GERENCIA_OPERACIONES");
        result.Value.AuthorizedAtUtc.Should().NotBeNull();

        var audit = await context.CashAdvanceAuditLogs.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
        audit.Should().NotBeNull();
        audit!.Action.Should().Be("AUTORIZACION_ANTICIPO");
    }

    [Fact]
    public async Task AuthorizeOperatorAdvance_ShouldRejectWithReason()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var advance = new TripCashAdvanceDisbursement
        {
            CompanyId = 1,
            AdvanceNumber = "ADV-20261015-2222",
            AssignmentOrderId = 302,
            TripReference = "VIAJE-302",
            OperatorId = 15,
            OperatorName = "Pedro Páramo",
            Amount = 5000.0m,
            Currency = "MXN",
            DisbursementMethod = "SPEI",
            Status = "PENDIENTE"
        };
        context.TripCashAdvanceDisbursements.Add(advance);
        await context.SaveChangesAsync();

        var rejectRequest = new AuthorizeCashAdvanceRequest(
            AdvanceId: advance.Id,
            Approve: false,
            RejectionReason: "Saldo anterior de comprobaciones no finiquitado",
            AuthorizedBy: "AUDITORIA_VIATICOS"
        );

        var result = await service.AuthorizeOperatorAdvanceAsync(rejectRequest, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("RECHAZADO");
        result.Value.Notes.Should().Contain("Saldo anterior de comprobaciones no finiquitado");
    }
}
