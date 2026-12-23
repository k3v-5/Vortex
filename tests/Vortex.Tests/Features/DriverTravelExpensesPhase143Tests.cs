using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Application.Features.DriverTravelExpenses.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class DriverTravelExpensesPhase143Tests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public void DefaultPolicy_StandardTolerance_ShouldValidateLimits()
    {
        var policy = new DefaultDriverTravelExpensePolicy();
        policy.MaxDailyFoodAllowance.Should().Be(500.00m);
        policy.MaxDailyLodgingAllowance.Should().Be(1000.00m);
        policy.AllowSimplifiedTicketsWithoutRfc.Should().BeTrue();
        policy.BlockNewAdvanceIfUnsettledExist.Should().BeFalse();

        var advance = new DriverTravelAdvance
        {
            RequestedAmount = 3000m,
            DepartureDateUtc = DateTime.UtcNow,
            EstimatedReturnDateUtc = DateTime.UtcNow.AddDays(2)
        };

        var (isValid, _) = policy.ValidateAdvanceRequest(advance, existingUnsettledCount: 1);
        isValid.Should().BeTrue();

        var (blocked, blockMsg) = policy.ValidateAdvanceRequest(advance, existingUnsettledCount: 3);
        blocked.Should().BeFalse();
        blockMsg.Should().Contain("pendientes de comprobar");
    }

    [Fact]
    public void SpecializedPolicy_StrictAudit_ShouldBlockWhenUnsettledExist()
    {
        var policy = new StrictProfileDriverTravelExpensePolicy();
        policy.MaxDailyFoodAllowance.Should().Be(400.00m);
        policy.MaxDailyLodgingAllowance.Should().Be(850.00m);
        policy.AllowSimplifiedTicketsWithoutRfc.Should().BeFalse();
        policy.BlockNewAdvanceIfUnsettledExist.Should().BeTrue();

        var advance = new DriverTravelAdvance
        {
            RequestedAmount = 2500m,
            DepartureDateUtc = DateTime.UtcNow,
            EstimatedReturnDateUtc = DateTime.UtcNow.AddDays(2)
        };

        var (blocked, blockMsg) = policy.ValidateAdvanceRequest(advance, existingUnsettledCount: 1);
        blocked.Should().BeFalse();
        blockMsg.Should().Contain("Política estricta");

        var proofWithoutUuid = new TravelExpenseProof
        {
            TotalAmount = 500m,
            DocumentType = "CFDI_FACTURA",
            FiscalUuid = null
        };
        var (invalidProof, proofMsg) = policy.ValidateExpenseProof(proofWithoutUuid, advance);
        invalidProof.Should().BeFalse();
        proofMsg.Should().Contain("UUID fiscal");
    }

    [Fact]
    public async Task CreateAdvanceAsync_ValidPayload_ShouldPersistAdvanceWithSolicitadoStatus()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IDriverTravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverTravelExpensePolicy());

        var service = new DriverTravelExpenseService(
            context,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var payload = new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 101,
            OperatorName: "Carlos Mendoza",
            UnitId: 55,
            UnitEconomicNumber: "TR-108",
            AssignmentOrderId: null,
            RouteName: "MTY-NLD",
            OriginCity: "Monterrey, N.L.",
            DestinationCity: "Nuevo Laredo, Tamps.",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(2),
            RequestedAmount: 4500.00m,
            Comments: "Viáticos ruta internacional transfer"
        );

        var result = await service.CreateAdvanceAsync(payload, companyId: 1);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.Folio.Should().StartWith("VIAT-");
        result.Status.Should().Be(DriverAdvanceStatus.SOLICITADO.ToString());
        result.RequestedAmount.Should().Be(4500.00m);
        result.DisbursedAmount.Should().Be(0m);
    }

    [Fact]
    public async Task AuthorizeAndDisburseAdvance_ShouldUpdateAmountsAndBankDetails()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IDriverTravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverTravelExpensePolicy());

        var service = new DriverTravelExpenseService(
            context,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var createPayload = new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 102,
            OperatorName: "Juan Pérez",
            UnitId: 12,
            UnitEconomicNumber: "TR-202",
            AssignmentOrderId: null,
            RouteName: "MTY-QRO",
            OriginCity: "Monterrey",
            DestinationCity: "Querétaro",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(1),
            RequestedAmount: 3000.00m,
            Comments: null
        );
        var advance = await service.CreateAdvanceAsync(createPayload, companyId: 1);

        var authPayload = new AuthorizeDriverAdvancePayload(
            AuthorizedAmount: 2800.00m,
            User: "jefe.trafico"
        );
        var authorized = await service.AuthorizeAdvanceAsync(advance.Id, authPayload, companyId: 1);
        authorized.Status.Should().Be(DriverAdvanceStatus.AUTORIZADO.ToString());
        authorized.AuthorizedAmount.Should().Be(2800.00m);

        var disbursePayload = new DisburseDriverAdvancePayload(
            DisbursedAmount: 2800.00m,
            BankDepositReference: "SPEI-BBVA-78912345",
            DisbursementBankLayoutId: "LAYOUT-2026-01",
            User: "tesoreria.viajes"
        );
        var disbursed = await service.DisburseAdvanceAsync(advance.Id, disbursePayload, companyId: 1);
        disbursed.Status.Should().Be(DriverAdvanceStatus.DISPERSADO.ToString());
        disbursed.DisbursedAmount.Should().Be(2800.00m);
        disbursed.BankDepositReference.Should().Be("SPEI-BBVA-78912345");
    }

    [Fact]
    public async Task RegisterAndAuditExpenseProof_ShouldCalculateAuthorizedTotals()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IDriverTravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverTravelExpensePolicy());

        var service = new DriverTravelExpenseService(
            context,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var createPayload = new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 103,
            OperatorName: "Roberto Garza",
            UnitId: 15,
            UnitEconomicNumber: "TR-303",
            AssignmentOrderId: null,
            RouteName: "MTY-CDMX",
            OriginCity: "Monterrey",
            DestinationCity: "CDMX",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(3),
            RequestedAmount: 5000.00m,
            Comments: null
        );
        var advance = await service.CreateAdvanceAsync(createPayload, companyId: 1);
        await service.AuthorizeAdvanceAsync(advance.Id, new AuthorizeDriverAdvancePayload(5000m, "gerente"), companyId: 1);
        await service.DisburseAdvanceAsync(advance.Id, new DisburseDriverAdvancePayload(5000m, "REF-9988", null, "tesoreria"), companyId: 1);

        var proofPayload1 = new RegisterExpenseProofPayload(
            Category: "COMBUSTIBLE_DIESEL",
            DocumentType: "CFDI_FACTURA",
            DocumentFolio: "F-90210",
            DocumentDateUtc: DateTime.UtcNow,
            SupplierRfc: "GAS980101XYZ",
            SupplierName: "Servicios Gasolineros del Norte SA de CV",
            Subtotal: 2155.17m,
            IvaAmount: 344.83m,
            IvaRetentionAmount: 0m,
            OtherTaxesAmount: 0m,
            TotalAmount: 2500.00m,
            FiscalUuid: "4B752000-85A1-4F23-9D11-A5BC4B892111",
            Observations: "Carga diésel paradero San Roberto",
            User: "operador.mendoza"
        );
        var proof1 = await service.RegisterExpenseProofAsync(advance.Id, proofPayload1, companyId: 1);
        proof1.Status.Should().Be(ExpenseProofStatus.REGISTRADO.ToString());
        proof1.TotalAmount.Should().Be(2500.00m);

        var auditPayload = new AuditExpenseProofPayload(
            AuthorizedAmount: 2500.00m,
            ApproveAccounting: true,
            RejectionReason: null,
            User: "auditor.fiscal"
        );
        var auditedProof1 = await service.AuditExpenseProofAsync(proof1.Id, auditPayload, companyId: 1);
        auditedProof1.Status.Should().Be(ExpenseProofStatus.AUTORIZADO_CONTABILIDAD.ToString());
        auditedProof1.AuthorizedAmount.Should().Be(2500.00m);

        var detail = await service.GetAdvanceDetailAsync(advance.Id, companyId: 1);
        detail.Should().NotBeNull();
        detail!.Advance.VerifiedAmount.Should().Be(2500.00m);
        detail.Advance.BalanceAmount.Should().Be(2500.00m);
    }
}
