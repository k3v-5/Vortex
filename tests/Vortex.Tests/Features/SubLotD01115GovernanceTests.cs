using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01115GovernanceTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        db.Companies.AddRange(
            new Company(CompanyOne, "Empresa 1 SA de CV", "Empresa 1", "E1010101AAA", "EMP1"),
            new Company(CompanyTwo, "Empresa 2 SA de CV", "Empresa 2", "E2020202BBB", "EMP2"));
        db.SaveChanges();
        return db;
    }

    private static SystemAdministrationService CreateSysAdminService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object);

    private static CustomerCreditService CreateCreditService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object);

    private static TravelExpenseService CreateTravelExpenseService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        return new(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new CreateTravelExpenseAdvanceRequestValidator(),
            new AuthorizeTravelExpenseAdvanceRequestValidator(),
            new CreateTravelExpenseDisbursementRequestValidator(),
            new RegisterTravelExpenseVoucherRequestValidator(),
            new VerifyVoucherOperationalRequestValidator(),
            new VerifyVoucherAccountingRequestValidator());
    }

    [Fact]
    public async Task L573_AbcValidacionesActiva_ShouldManageRulesFlagsParametersAndUserOverrides()
    {
        await using var db = CreateDb("D01115_Validaciones");
        var ruleVal = new WorkflowActiveValidationRule
        {
            CompanyId = CompanyOne,
            WorkflowArea = "FACTURACION",
            ValidationRuleCode = "NoValidarFacturaEnContrareciboAlCancelar",
            ValidationRuleName = "Valida factura en contrarecibo",
            ValidationBehavior = "BLOQUEANTE",
            IsActiveForCompany = true,
            ErrorMessageText = "Factura vinculada a contrarecibo"
        };
        var ruleWarn = new WorkflowActiveValidationRule
        {
            CompanyId = CompanyOne,
            WorkflowArea = "DESPACHO",
            ValidationRuleCode = "ADVERTENCIA_MARGEN",
            ValidationRuleName = "Advertencia margen minimo",
            ValidationBehavior = "ADVERTENCIA",
            IsActiveForCompany = false,
            ErrorMessageText = "Margen debajo del minimo"
        };
        db.WorkflowActiveValidationRules.AddRange(ruleVal, ruleWarn);
        await db.SaveChangesAsync();

        db.ValidationRuleMetadataExtensions.AddRange(
            new ValidationRuleMetadataExtension
            {
                CompanyId = CompanyOne,
                WorkflowActiveValidationRuleId = ruleVal.Id,
                RuleKind = "VALIDATION",
                IsCompanyParameter = true,
                CompanyParameterField = "MAX_DIAS_FACTURA",
                CompanyParameterDataType = "INT",
                CompanyParameterValue = "30",
                IsParameterized = true
            },
            new ValidationRuleMetadataExtension
            {
                CompanyId = CompanyOne,
                WorkflowActiveValidationRuleId = ruleWarn.Id,
                RuleKind = "WARNING"
            });
        await db.SaveChangesAsync();

        var service = CreateSysAdminService(db);

        var badInt = await service.UpdateCompanyParameterRuleValueLegacyAsync(
            new UpdateCompanyParameterRuleValueLegacyRequest(CompanyOne, ruleVal.Id, "NO_NUM", "admin"));
        badInt.IsSuccess.Should().BeFalse();

        var okInt = await service.UpdateCompanyParameterRuleValueLegacyAsync(
            new UpdateCompanyParameterRuleValueLegacyRequest(CompanyOne, ruleVal.Id, "45", "admin"));
        okInt.IsSuccess.Should().BeTrue();
        okInt.Value!.CompanyParameterValue.Should().Be("45");

        var toggleFlag = await service.ToggleCompanyConfigFlagLegacyAsync(
            new ToggleCompanyConfigFlagLegacyRequest(CompanyOne, "NoValidarFacturaEnContrareciboAlCancelar", false, "Omitir validar contrarecibo", "NoValidarFacturaEnContrareciboAlCancelar", "admin"));
        toggleFlag.IsSuccess.Should().BeTrue();
        toggleFlag.Value!.IsEnabled.Should().BeFalse();
        (await db.WorkflowActiveValidationRules.IgnoreQueryFilters().FirstAsync(r => r.Id == ruleVal.Id)).IsActiveForCompany.Should().BeFalse();

        var batchRes = await service.SaveValidationRuleBatchStatusLegacyAsync(
            new SaveValidationRuleBatchStatusLegacyRequest(CompanyOne, "WARNING", new[] { new ValidationRuleToggleItemDto("ADVERTENCIA_MARGEN", true) }, "admin"));
        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value.Should().Be(1);

        var customRes = await service.UpdateCustomScreenValidationLegacyAsync(
            new UpdateCustomScreenValidationLegacyRequest(CompanyOne, null, "OrdenPedido", "Comercial", "Tarifa", true, false, "admin"));
        customRes.IsSuccess.Should().BeTrue();
        customRes.Value!.CanModify.Should().BeFalse();

        await service.SetUserValidationOverrideLegacyAsync(
            new SetUserValidationOverrideLegacyRequest(CompanyOne, "jdoe", "ADVERTENCIA_MARGEN", "Excepcion operador", false, "admin"));

        var evalUserOff = await service.EvaluateValidationRuleLegacyAsync(
            new EvaluateValidationRuleLegacyRequest(CompanyOne, "ADVERTENCIA_MARGEN", "jdoe"));
        evalUserOff.IsSuccess.Should().BeTrue();
        evalUserOff.Value!.IsActive.Should().BeFalse();
        evalUserOff.Value.ResponseCode.Should().Be(200);

        var evalMissing = await service.EvaluateValidationRuleLegacyAsync(
            new EvaluateValidationRuleLegacyRequest(CompanyOne, "REGLA_INEXISTENTE"));
        evalMissing.Value!.ResponseCode.Should().Be(404);

        var panel = await service.GetActiveValidationsPanelLegacyAsync(CompanyOne, isAdminMode: true);
        panel.IsSuccess.Should().BeTrue();
        panel.Value!.ValidationRules.Should().ContainSingle();
        panel.Value.WarningRules.Should().ContainSingle();
        panel.Value.CompanyParameterizedRules.Should().ContainSingle();
        panel.Value.CompanyConfigFlags.Should().ContainSingle();
        panel.Value.CustomScreenRules.Should().ContainSingle();
    }

    [Fact]
    public async Task L574_AbcValidaCreditoCliente_ShouldValidateCreditLimitOverdueInvoicesAndDynamicBypass()
    {
        await using var db = CreateDb("D01115_Credito");
        var customer = new Customer(0, CompanyOne, "CLI-574", "Cliente Credito SA", "CliCred", "cxp@cred.mx", "8180000001");
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        db.CustomerCreditProfiles.Add(new CustomerCreditProfile(0, customer.Id, 100000m, 30, 40000m, allowGraceDays: 5));
        var agreement = new CustomerCommercialAgreement
        {
            CompanyId = CompanyOne,
            CustomerId = customer.Id,
            AgreementFolio = "CONV-574",
            CustomerName = customer.LegalName,
            CustomerRfc = "CCR010101AAA",
            EffectiveStartDate = DateTime.UtcNow.AddDays(-30),
            ExpirationDate = DateTime.UtcNow.AddDays(300),
            BillingCycleDays = 30,
            CreditLimitMxn = 100000m,
            Status = "AUTORIZADO"
        };
        db.CustomerCommercialAgreements.Add(agreement);
        await db.SaveChangesAsync();

        var creditService = CreateCreditService(db);
        var sysAdminService = CreateSysAdminService(db);

        var ruleRes = await creditService.SaveCustomerValidationRuleCatalogLegacyAsync(
            new SaveCustomerCreditValidationRuleRequest(0, CompanyOne, "VALIDA_CREDITO_VENCIDO", "Control de parada facturas vencidas", "fn_ValidaCredito", "OrdenPedido", "admin"));
        ruleRes.IsSuccess.Should().BeTrue();

        var dupRule = await creditService.SaveCustomerValidationRuleCatalogLegacyAsync(
            new SaveCustomerCreditValidationRuleRequest(0, CompanyOne, "VALIDA_CREDITO_VENCIDO", "Duplicada", "fn", "OrdenPedido", "admin"));
        dupRule.IsSuccess.Should().BeFalse();

        var assignRes = await creditService.AssignCustomerValidationRuleLegacyAsync(
            new AssignCustomerValidationRuleRequest(CompanyOne, customer.Id, ruleRes.Value!.Id, 1, "ACTIVO", "admin"));
        assignRes.IsSuccess.Should().BeTrue();

        var okCheck = await creditService.ValidateCustomerCreditControlLegacyAsync(
            new ValidateCustomerCreditControlLegacyRequest(CompanyOne, customer.Id, agreement.Id, OrderReplicationCount: 2, OrderAmountOverride: 25000m));
        okCheck.IsSuccess.Should().BeTrue();
        okCheck.Value!.IsAllowed.Should().BeTrue();
        okCheck.Value.ProjectedOrderAmount.Should().Be(50000m);

        var overLimitCheck = await creditService.ValidateCustomerCreditControlLegacyAsync(
            new ValidateCustomerCreditControlLegacyRequest(CompanyOne, customer.Id, agreement.Id, OrderReplicationCount: 3, OrderAmountOverride: 25000m));
        overLimitCheck.Value!.IsAllowed.Should().BeFalse();
        overLimitCheck.Value.ResultCode.Should().Be(-4);

        db.AccountsReceivableInvoices.Add(new AccountsReceivableInvoice
        {
            CompanyId = CompanyOne,
            CustomerId = customer.Id,
            InvoiceFolio = "FA-9001",
            IssuedAtUtc = DateTime.UtcNow.AddDays(-45),
            DueDateUtc = DateTime.UtcNow.AddDays(-10),
            TotalAmount = 15000m,
            OutstandingBalance = 15000m
        });
        await db.SaveChangesAsync();

        var overdueCheck = await creditService.ValidateCustomerCreditControlLegacyAsync(
            new ValidateCustomerCreditControlLegacyRequest(CompanyOne, customer.Id, agreement.Id, OrderReplicationCount: 1, OrderAmountOverride: 5000m));
        overdueCheck.Value!.IsAllowed.Should().BeFalse();
        overdueCheck.Value.ResultCode.Should().Be(-3);
        overdueCheck.Value.OverdueInvoicesCount.Should().Be(1);
        overdueCheck.Value.OverdueAmount.Should().Be(15000m);

        await sysAdminService.ToggleCompanyConfigFlagLegacyAsync(
            new ToggleCompanyConfigFlagLegacyRequest(CompanyOne, "VALIDA_IMPORTE_CREDITO_FACTURAS_VENCIDAD", false, "Bypass temporal", "VALIDA_IMPORTE_CREDITO_FACTURAS_VENCIDAD", "admin"));

        var bypassedCheck = await creditService.ValidateCustomerCreditControlLegacyAsync(
            new ValidateCustomerCreditControlLegacyRequest(CompanyOne, customer.Id, agreement.Id, OrderReplicationCount: 1, OrderAmountOverride: 5000m));
        bypassedCheck.Value!.IsAllowed.Should().BeTrue();
        bypassedCheck.Value.RuleBypassed.Should().BeTrue();
        bypassedCheck.Value.ResultCode.Should().Be(0);
    }

    [Fact]
    public async Task L577_AbcViaticos_ShouldEnforceRescateUnitReimbursementZeroReviewTransitionAndCompanions()
    {
        await using var db = CreateDb("D01115_Viaticos");
        var empReq = new Employee(0, CompanyOne, "EMP-701", "Carlos", null, "Ruiz", null, "RUC900101AA1", "RUC900101HDFRN01", "OPERADOR", "c@vortex.mx", "5500001122");
        var empComp = new Employee(0, CompanyOne, "EMP-702", "Mario", null, "Vega", null, "VEM910202AA2", "VEM910202HDFRN02", "AUXILIAR", "m@vortex.mx", "5500001133");
        db.Employees.AddRange(empReq, empComp);
        await db.SaveChangesAsync();

        var service = CreateTravelExpenseService(db);

        var rescateReason = await service.SaveReasonLegacyAsync(
            new SaveTravelExpenseReasonLegacyRequest(0, CompanyOne, "RESCATE", RequiresUnitSelection: false, "admin"));
        rescateReason.IsSuccess.Should().BeTrue();
        rescateReason.Value!.RequiresUnitSelection.Should().BeTrue();

        var normalReason = await service.SaveReasonLegacyAsync(
            new SaveTravelExpenseReasonLegacyRequest(0, CompanyOne, "CAPACITACION", RequiresUnitSelection: false, "admin"));
        normalReason.IsSuccess.Should().BeTrue();

        var missingUnit = await service.SaveLegacyRequestAsync(new SaveTravelExpenseLegacyRequest(
            0, CompanyOne, empReq.Id, DateTime.UtcNow, DateTime.UtcNow.AddDays(2),
            rescateReason.Value.Id, "Queretaro", null, "QRO", null, null, false, null, 0, false, 3500m, null, "Urgente", "admin"));
        missingUnit.IsSuccess.Should().BeFalse();

        var reimbRes = await service.SaveLegacyRequestAsync(new SaveTravelExpenseLegacyRequest(
            0, CompanyOne, empReq.Id, DateTime.UtcNow, DateTime.UtcNow.AddDays(2),
            normalReason.Value!.Id, "Guadalajara", null, "JAL", 10, "T-10", false, null, 0, IsReimbursement: true, 4800m, null, "Reembolso", "admin"));
        reimbRes.IsSuccess.Should().BeTrue();
        reimbRes.Value!.RequestedAmount.Should().Be(0m);
        reimbRes.Value.VehicleUnitCode.Should().BeEmpty();
        reimbRes.Value.Permissions.CanDelete.Should().BeTrue();

        var addComp = await service.AddCompanionLegacyAsync(
            new AddTravelExpenseCompanionLegacyRequest(CompanyOne, reimbRes.Value.AdvanceId, empComp.Id, "admin"));
        addComp.IsSuccess.Should().BeTrue();

        var selfComp = await service.AddCompanionLegacyAsync(
            new AddTravelExpenseCompanionLegacyRequest(CompanyOne, reimbRes.Value.AdvanceId, empReq.Id, "admin"));
        selfComp.IsSuccess.Should().BeFalse();

        var reviewRes = await service.SendLegacyRequestToReviewAsync(CompanyOne, reimbRes.Value.AdvanceId, "admin");
        reviewRes.IsSuccess.Should().BeTrue();
        reviewRes.Value!.NewStatus.Should().Be("REVISION");
        reviewRes.Value.NotificationSummary.Should().NotBeNullOrWhiteSpace();

        var loadedAfterReview = await service.GetLegacyRequestByIdAsync(CompanyOne, reimbRes.Value.AdvanceId);
        loadedAfterReview.Value!.Permissions.CanDelete.Should().BeFalse();
        loadedAfterReview.Value.Permissions.CanSendToReview.Should().BeFalse();

        var delLocked = await service.DeleteLegacyRequestAsync(CompanyOne, reimbRes.Value.AdvanceId, "admin");
        delLocked.IsSuccess.Should().BeTrue();

        var rescateWithUnit = await service.SaveLegacyRequestAsync(new SaveTravelExpenseLegacyRequest(
            0, CompanyOne, empReq.Id, DateTime.UtcNow, DateTime.UtcNow.AddDays(1),
            rescateReason.Value.Id, "Saltillo", null, "COAH", 22, "U-22", true, "TRACTO", 1, false, 2500m, null, "Rescate", "admin"));
        var adv = await db.TravelExpenseAdvances.IgnoreQueryFilters().FirstAsync(a => a.Id == rescateWithUnit.Value!.AdvanceId);
        adv.DisbursedAmount = 2500m;
        await db.SaveChangesAsync();

        var blockedDelete = await service.DeleteLegacyRequestAsync(CompanyOne, rescateWithUnit.Value!.AdvanceId, "admin");
        blockedDelete.IsSuccess.Should().BeFalse();
    }
}
