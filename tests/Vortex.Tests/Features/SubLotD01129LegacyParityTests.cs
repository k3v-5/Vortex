using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01129LegacyParityTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: "SubLotD01129_" + Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    private static (PayrollService Service, VortexDbContext Context) CreatePayrollService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);

        var v1 = new Mock<IValidator<CreatePayrollEnginePeriodRequest>>();
        var v2 = new Mock<IValidator<AuthorizePayrollEnginePeriodRequest>>();
        var v3 = new Mock<IValidator<CalculatePayrollEngineReceiptRequest>>();
        var v4 = new Mock<IValidator<CreatePayrollEnginePerceptionRequest>>();
        var v5 = new Mock<IValidator<CreatePayrollEngineDeductionRequest>>();
        var v6 = new Mock<IValidator<PayrollEngineGrossNetSimulationRequest>>();

        var service = new PayrollService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object,
            v5.Object,
            v6.Object);

        return (service, context);
    }

    private static (TreasuryService Service, VortexDbContext Context) CreateTreasuryService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var pacService = new Mock<IPacTimbradoService>();
        var logger = new Mock<ILogger<TreasuryService>>();

        var v1 = new Mock<IValidator<CreateBankAccountRequest>>();
        var v2 = new Mock<IValidator<CreateBankMovementRequest>>();
        var v3 = new Mock<IValidator<ReconcileBankMovementRequest>>();
        var v4 = new Mock<IValidator<CreatePaymentComplementRequest>>();

        var service = new TreasuryService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            pacService.Object,
            logger.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object);

        return (service, context);
    }

    private static (FuelDieselService Service, VortexDbContext Context) CreateFuelDieselService()
    {
        var context = CreateInMemoryDbContext();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var policyProvider = new Mock<ITenantPolicyProvider>();

        var service = new FuelDieselService(
            context,
            tenantContext.Object,
            policyProvider.Object);

        return (service, context);
    }

    private static (CommercialAgreementsPricingService Service, VortexDbContext Context) CreateCommercialService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var logger = new Mock<ILogger<CommercialAgreementsPricingService>>();

        var service = new CommercialAgreementsPricingService(
            context,
            policyProvider.Object,
            logger.Object);

        return (service, context);
    }

    [Fact]
    public async Task PensionAlimony_DetailAuthorizationAndCancellation_FollowsLegacyRules()
    {
        var (service, context) = CreatePayrollService();

        var rec = new PensionAlimonyAuthorizationRecord
        {
            Id = 101,
            CompanyId = 1,
            PeriodId = 202601,
            EmployeeCode = "EMP001",
            EmployeeName = "Juan Perez",
            AuthorizedAmount = 1500m,
            Status = "PENDIENTE",
            CreatedBy = "admin"
        };
        context.PensionAlimonyAuthorizationRecords.Add(rec);
        await context.SaveChangesAsync();

        var authReq = new AuthorizePensionAlimonyRequest(101, 202601, "auditor_user", "DETALLE");
        var authRes = await service.AuthorizePensionAlimonyAsync(authReq);
        authRes.IsSuccess.Should().BeTrue();

        var dupRes = await service.AuthorizePensionAlimonyAsync(authReq);
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Contain("El recibo de pensión ya fue autorizado");

        var cancelReq = new CancelPensionAlimonyRequest(101, 202601, "auditor_user", "DETALLE");
        var cancelRes = await service.CancelPensionAlimonyAuthorizationAsync(cancelReq);
        cancelRes.IsSuccess.Should().BeTrue();

        var updated = await context.PensionAlimonyAuthorizationRecords.FindAsync(101);
        updated!.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task ChristmasBonus_BatchAuthorizationAndSummary_AppliesBonusAmounts()
    {
        var (service, context) = CreatePayrollService();

        context.ChristmasBonusAuthorizationRecords.AddRange(
            new ChristmasBonusAuthorizationRecord
            {
                Id = 201,
                CompanyId = 1,
                PeriodId = 202612,
                EmployeeCode = "EMP101",
                EmployeeName = "Carlos Gomez",
                CalculatedBonusAmount = 8500m,
                Status = "PENDIENTE",
                CreatedBy = "admin"
            },
            new ChristmasBonusAuthorizationRecord
            {
                Id = 202,
                CompanyId = 1,
                PeriodId = 202612,
                EmployeeCode = "EMP102",
                EmployeeName = "Maria Lopez",
                CalculatedBonusAmount = 9200m,
                Status = "PENDIENTE",
                CreatedBy = "admin"
            }
        );
        await context.SaveChangesAsync();

        var authRes = await service.AuthorizeChristmasBonusAsync(new AuthorizeChristmasBonusRequest(null, 202612, "payroll_boss", "RESUMEN"));
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Should().Be(2);

        var summaryRes = await service.GetChristmasBonusSummaryAsync(1, 202612);
        summaryRes.IsSuccess.Should().BeTrue();
        summaryRes.Value.Should().ContainSingle(x => x.Status == "AUTORIZADO" && x.TotalEmployees == 2);
    }

    [Fact]
    public async Task SavingsBankContribution_AuthorizeAndReject_TransitionsStatusCorrectly()
    {
        var (service, context) = CreateTreasuryService();

        var req1 = new SavingsBankContributionAuthorizationRecord
        {
            Id = 301,
            CompanyId = 1,
            EmployeeId = 55,
            EmployeeName = "Roberto Diaz",
            RequestFolio = "SOL-AHORRO-001",
            FixedDeductionAmount = 500m,
            RequestedDeductionAmount = 1000m,
            Status = "PENDIENTE",
            RequestedBy = "rdiaz",
            RequestedAtUtc = DateTime.UtcNow,
            CreatedBy = "rdiaz"
        };
        var req2 = new SavingsBankContributionAuthorizationRecord
        {
            Id = 302,
            CompanyId = 1,
            EmployeeId = 56,
            EmployeeName = "Sofia Castro",
            RequestFolio = "SOL-AHORRO-002",
            FixedDeductionAmount = 400m,
            RequestedDeductionAmount = 800m,
            Status = "PENDIENTE",
            RequestedBy = "scastro",
            RequestedAtUtc = DateTime.UtcNow,
            CreatedBy = "scastro"
        };
        context.SavingsBankContributionAuthorizationRecords.AddRange(req1, req2);
        await context.SaveChangesAsync();

        var authRes = await service.AuthorizeSavingsBankContributionAsync(new AuthorizeSavingsBankContributionRequest(301, "treasury_mgr"));
        authRes.IsSuccess.Should().BeTrue();

        var rejRes = await service.RejectSavingsBankContributionAsync(new RejectSavingsBankContributionRequest(302, "treasury_mgr", "Tope de deduccion excedido"));
        rejRes.IsSuccess.Should().BeTrue();

        var updated1 = await context.SavingsBankContributionAuthorizationRecords.FindAsync(301);
        updated1!.Status.Should().Be("AUTORIZADA");

        var updated2 = await context.SavingsBankContributionAuthorizationRecords.FindAsync(302);
        updated2!.Status.Should().Be("RECHAZADA");
        updated2.RejectionReason.Should().Be("Tope de deduccion excedido");
    }

    [Fact]
    public async Task YardFuelSelfConsumption_BatchAuthorizeDeauthorizeAndDelete_EnforcesDomainGuards()
    {
        var (service, context) = CreateFuelDieselService();

        var charge = new YardFuelSelfConsumptionAuthorizationRecord
        {
            Id = 401,
            CompanyId = 1,
            FuelChargeId = 9001,
            UnitEconomicNumber = "TRK-01",
            OperatorName = "Pedro Ortiz",
            ChargeDateUtc = DateTime.UtcNow,
            LitersLoaded = 450m,
            Status = "PENDIENTE",
            CreatedBy = "yard_operator"
        };
        context.YardFuelSelfConsumptionAuthorizationRecords.Add(charge);
        await context.SaveChangesAsync();

        var batchRes = await service.BatchAuthorizeYardFuelSelfConsumptionAsync(
            new BatchAuthorizeYardFuelSelfConsumptionRequest(new List<int> { 401 }, "yard_supervisor"));
        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value.Should().Be(1);

        var deauthRes = await service.DeauthorizeYardFuelSelfConsumptionAsync(
            new DeauthorizeYardFuelSelfConsumptionRequest(401, "yard_supervisor"));
        deauthRes.IsSuccess.Should().BeTrue();

        var delRes = await service.DeleteYardFuelSelfConsumptionAsync(
            new DeleteYardFuelSelfConsumptionRequest(401, "yard_supervisor"));
        delRes.IsSuccess.Should().BeTrue();

        var updated = await context.YardFuelSelfConsumptionAuthorizationRecords.FindAsync(401);
        updated!.IsDeleted.Should().BeTrue();
        updated.Status.Should().Be("ELIMINADA");
    }

    [Fact]
    public async Task CommercialFreightAgreement_WithoutAssignedLegs_FailsAuthorizationWithLegacyError()
    {
        var (service, context) = CreateCommercialService();

        var agWithoutLegs = new CommercialFreightAgreementAuthorizationRecord
        {
            Id = 501,
            CompanyId = 1,
            AgreementCode = "AGR-NO-LEGS",
            CustomerName = "Cliente Prueba",
            FreightCost = 25000m,
            AssignedLegsCount = 0,
            Status = "PENDIENTE",
            CreatedBy = "pricing_exec"
        };
        var agWithLegs = new CommercialFreightAgreementAuthorizationRecord
        {
            Id = 502,
            CompanyId = 1,
            AgreementCode = "AGR-WITH-LEGS",
            CustomerName = "Cliente Valido",
            FreightCost = 35000m,
            AssignedLegsCount = 2,
            Status = "PENDIENTE",
            CreatedBy = "pricing_exec"
        };
        context.CommercialFreightAgreementAuthorizationRecords.AddRange(agWithoutLegs, agWithLegs);
        await context.SaveChangesAsync();

        var failRes = await service.AuthorizeCommercialFreightAgreementAsync(
            new AuthorizeCommercialFreightAgreementRequest(501, "pricing_director"));
        failRes.IsSuccess.Should().BeFalse();
        failRes.Error.Should().Be("El convenio no tiene tramos asignados.");

        var okRes = await service.AuthorizeCommercialFreightAgreementAsync(
            new AuthorizeCommercialFreightAgreementRequest(502, "pricing_director"));
        okRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task CommercialSalesAgreementRateChange_Authorize_TransitionsStatusCorrectly()
    {
        var (service, context) = CreateCommercialService();

        var rc = new CommercialSalesAgreementRateChangeAuthorizationRecord
        {
            Id = 601,
            CompanyId = 1,
            AgreementName = "Convenio Ruta Monterrey - Laredo",
            ModifiedByUser = "exec_mty",
            PreviousRateAmount = 18000m,
            CurrentRateAmount = 21500m,
            Status = "PENDIENTE",
            CreatedBy = "exec_mty"
        };
        context.CommercialSalesAgreementRateChangeAuthorizationRecords.Add(rc);
        await context.SaveChangesAsync();

        var authRes = await service.AuthorizeSalesAgreementRateChangeAsync(
            new AuthorizeSalesAgreementRateChangeRequest(601, "pricing_director"));
        authRes.IsSuccess.Should().BeTrue();

        var updated = await context.CommercialSalesAgreementRateChangeAuthorizationRecords.FindAsync(601);
        updated!.Status.Should().Be("AUTORIZADO");
        updated.AuthorizedBy.Should().Be("pricing_director");
        updated.AuthorizedAtUtc.Should().NotBeNull();
    }
}
