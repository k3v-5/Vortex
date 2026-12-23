using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class DirectDepositReimbursementTests : DirectDepositReimbursementTestBase
{
    [Fact]
    public void Policy_DefaultTCU_ShouldReflectDomesticFlexibleThresholds()
    {
        var policy = new DefaultDirectDepositReimbursementPolicy();

        policy.PolicyCode.Should().Be("VTX-DIRECT-DEPOSIT-STANDARD");
        policy.MaxDirectDepositWithoutExecutiveApproval.Should().Be(15000.00m);
        policy.MaxAdditionalViaticoLimit.Should().Be(8000.00m);
        policy.RequireValidCfdiForReimbursement.Should().BeFalse();
        policy.MaxReimbursementClaimDaysWindow.Should().Be(7);
        policy.BlockNewDepositsIfUnreconciledExpensesExist.Should().BeFalse();
        policy.DefaultDispersalLayoutFormat.Should().Be("BBVA_MULTIPAGOS");
        policy.RequireDualTokenAuthorizationForPettyCashLayout.Should().BeFalse();
    }

    [Fact]
    public void Policy_SpecializedRLO_ShouldEnforceStrictCtpatThresholds()
    {
        var policy = new StrictProfileDirectDepositReimbursementPolicy();

        policy.PolicyCode.Should().Be("VTX-DIRECT-DEPOSIT-SPECIALIZED");
        policy.MaxDirectDepositWithoutExecutiveApproval.Should().Be(5000.00m);
        policy.MaxAdditionalViaticoLimit.Should().Be(4000.00m);
        policy.RequireValidCfdiForReimbursement.Should().BeTrue();
        policy.MaxReimbursementClaimDaysWindow.Should().Be(3);
        policy.BlockNewDepositsIfUnreconciledExpensesExist.Should().BeTrue();
        policy.DefaultDispersalLayoutFormat.Should().Be("BANORTE_EMPRESARIAL");
        policy.RequireDualTokenAuthorizationForPettyCashLayout.Should().BeTrue();
    }

    [Fact]
    public void Policy_Specialized_ShouldRejectDirectDeposit_WhenOperatorHasUnreconciledExpenses()
    {
        var policy = new StrictProfileDirectDepositReimbursementPolicy();
        var request = new DirectDepositRequest
        {
            CompanyId = 2,
            BeneficiaryId = 101,
            BeneficiaryCategory = "OPERADOR",
            Amount = 3500.00m,
            BeneficiaryClabe = "123456789012345678",
            BeneficiaryName = "Juan Pérez Operador"
        };

        var result = policy.ValidateDirectDeposit(request, hasUnreconciledExpenses: true);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("gastos pendientes de comprobación");
    }

    [Fact]
    public void Policy_Specialized_ShouldRejectReimbursement_WithoutValidCfdiUuid()
    {
        var policy = new StrictProfileDirectDepositReimbursementPolicy();
        var reimbursement = new RouteExpenseReimbursement
        {
            CompanyId = 2,
            OperatorId = 102,
            ClaimedAmount = 1200.00m,
            ExpenseDateUtc = DateTime.UtcNow.AddDays(-1),
            HasFiscalInvoice = false,
            FiscalUuid = null
        };

        var result = policy.ValidateRouteExpenseClaim(reimbursement);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("CFDI 4.0 y Folio Fiscal UUID");
    }

    [Fact]
    public async Task Service_CreateDirectDepositRequest_Standard_ShouldSucceedWithAuditLog()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var requestDto = new CreateDirectDepositRequestDto(
            ApplicantUserId: 10,
            ApplicantName: "Despachador Monterrey",
            BeneficiaryId: 501,
            BeneficiaryName: "Carlos Méndez Chofer",
            BeneficiaryCategory: "OPERADOR",
            BeneficiaryBankName: "BBVA Bancomer",
            BeneficiaryAccountNumber: "0123456789",
            BeneficiaryClabe: "012180001234567890",
            BeneficiaryRfc: "MECC850101XYZ",
            BeneficiaryAccountingAccount: "1105-001-0501",
            Amount: 7500.00m,
            Currency: "MXN",
            Concept: "Anticipo de maniobra urgente patio Nuevo Laredo",
            PaymentType: "TRANSFERENCIA",
            ExpenseConceptId: 12,
            DirectPaymentConceptId: 3,
            TripAssignmentId: 44201,
            TractorUnitCode: "TR-108",
            BankAgreementId: 1
        );

        var result = await service.CreateDirectDepositRequestAsync(requestDto, companyId: 1, createdBy: "DispatcherUser");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("DEP-");
        result.Value.Status.Should().Be("SOLICITADO");
        result.Value.Amount.Should().Be(7500.00m);
        result.Value.SecurityHash.Should().NotBeEmpty();

        var stored = await context.DirectDepositRequests.FirstOrDefaultAsync(d => d.Id == result.Value.Id);
        stored.Should().NotBeNull();
        stored!.BeneficiaryName.Should().Be("Carlos Méndez Chofer");

        var audit = await context.DirectDepositAuditLogs.FirstOrDefaultAsync(a => a.EntityId == result.Value.Id && a.ActionType == "CREADO");
        audit.Should().NotBeNull();
        audit!.PerformedByUser.Should().Be("DispatcherUser");
    }

    [Fact]
    public async Task Service_CreateDirectDepositRequest_Specialized_ShouldBlockIfPendingReimbursements()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        context.RouteExpenseReimbursements.Add(new RouteExpenseReimbursement
        {
            CompanyId = 2,
            Folio = "REB-PREV-001",
            OperatorId = 502,
            OperatorName = "Mario Salgado",
            ClaimedAmount = 2500m,
            Status = "SOLICITADO",
            ExpenseDateUtc = DateTime.UtcNow.AddDays(-2),
            Description = "Gasto de autopista sin comprobar",
            CreatedBy = "AuditInit"
        });
        await context.SaveChangesAsync();

        var requestDto = new CreateDirectDepositRequestDto(
            ApplicantUserId: 15,
            ApplicantName: "Supervisor Laredo",
            BeneficiaryId: 502,
            BeneficiaryName: "Mario Salgado",
            BeneficiaryCategory: "OPERADOR",
            BeneficiaryBankName: "Banorte",
            BeneficiaryAccountNumber: "1234567890",
            BeneficiaryClabe: "072180001234567890",
            BeneficiaryRfc: "SAM800202ABC",
            BeneficiaryAccountingAccount: "1105-001-0502",
            Amount: 3000.00m,
            Currency: "MXN",
            Concept: "Depósito de emergencia en ruta",
            PaymentType: "TRANSFERENCIA",
            ExpenseConceptId: null,
            DirectPaymentConceptId: null,
            TripAssignmentId: 9901,
            TractorUnitCode: "TR-204",
            BankAgreementId: 2
        );

        var result = await service.CreateDirectDepositRequestAsync(requestDto, companyId: 2, createdBy: "SupervisorLaredo");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("gastos pendientes de comprobación");
    }

    [Fact]
    public async Task Service_AuthorizeAndDisperseDirectDeposit_ShouldCompleteLifecycle()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var requestDto = new CreateDirectDepositRequestDto(
            ApplicantUserId: 20,
            ApplicantName: "Logística",
            BeneficiaryId: 601,
            BeneficiaryName: "Proveedor Grúas del Norte",
            BeneficiaryCategory: "PROVEEDOR",
            BeneficiaryBankName: "Santander",
            BeneficiaryAccountNumber: "5544332211",
            BeneficiaryClabe: "014180554433221100",
            BeneficiaryRfc: "PGN900101XXX",
            BeneficiaryAccountingAccount: "2101-002-0601",
            Amount: 9200.00m,
            Currency: "MXN",
            Concept: "Arrastre de remolque averiado en autopista",
            PaymentType: "TRANSFERENCIA",
            ExpenseConceptId: null,
            DirectPaymentConceptId: null,
            TripAssignmentId: 50123,
            TractorUnitCode: "TR-102",
            BankAgreementId: 3
        );

        var createResult = await service.CreateDirectDepositRequestAsync(requestDto, companyId: 1, createdBy: "DispatcherUser");
        createResult.IsSuccess.Should().BeTrue();
        var depositId = createResult.Value.Id;

        var authResult = await service.AuthorizeDirectDepositRequestAsync(
            new AuthorizeDirectDepositRequestDto(depositId, true, "Aprobado por jefe de tráfico", "SIG-AUTH-999"),
            companyId: 1,
            authorizedBy: "TreasuryManager"
        );
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADO");
        authResult.Value.IsAuthorized.Should().BeTrue();
        authResult.Value.AuthorizedBy.Should().Be("TreasuryManager");

        var disperseResult = await service.DisperseDirectDepositRequestAsync(
            new DisperseDirectDepositRequestDto(depositId, "SPEI-BBVA-20261015-00123", "012180009988776655", "TOKEN-DISP-456"),
            companyId: 1,
            dispersedBy: "BankOperator"
        );
        disperseResult.IsSuccess.Should().BeTrue();
        disperseResult.Value.Status.Should().Be("DISPERSADO");
        disperseResult.Value.BankReference.Should().Be("SPEI-BBVA-20261015-00123");
        disperseResult.Value.DispersedByUser.Should().Be("BankOperator");
        disperseResult.Value.DispersalDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Service_CreateDepositReturnRecord_ShouldComputeRemainingBalance()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var returnDto = new CreateDepositReturnRecordDto(
            OriginalDepositId: 901,
            EntityType: "CLIENTE",
            BeneficiaryId: 301,
            BeneficiaryName: "Aceros Industriales del Norte",
            OriginalDepositAmount: 20000.00m,
            ReturnedAmount: 7500.00m,
            ReturnReason: "SALDO_A_FAVOR",
            ReturnMethod: "TRANSFERENCIA_ELECTRONICA",
            BankReference: "DEV-SPEI-7711",
            DestinationBankName: "Citibanamex",
            DestinationClabe: "002180004455667788"
        );

        var result = await service.CreateDepositReturnRecordAsync(returnDto, companyId: 1, createdBy: "TreasuryOfficer");

        result.IsSuccess.Should().BeTrue();
        result.Value.ReturnedAmount.Should().Be(7500.00m);
        result.Value.RemainingBalance.Should().Be(12500.00m);
        result.Value.Status.Should().Be("APLICADO");
    }
}
