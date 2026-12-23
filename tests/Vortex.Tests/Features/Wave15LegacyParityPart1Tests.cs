using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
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

public class Wave15LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave15Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1251ToL1289_PayrollCommercialGovernanceFuelTreasuryGlExecutive_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        ctx.PayrollReceipts.Add(new PayrollReceipt { CompanyId = CompanyOne, PayrollPeriodId = 1, EmployeeId = 1, EmployeeNumber = "E-15", EmployeeName = "Jorge", Folio = "REC-15", TotalPerceptions = 8000m, TotalDeductions = 900m, NetPay = 7100m, CreatedBy = "seed" });
        var ar = new AccountsReceivableInvoice { CompanyId = CompanyOne, InvoiceFolio = "FAC-15", CustomerId = 1, CustomerName = "Cli 15", TotalAmount = 1000m, OutstandingBalance = 1000m, CreatedBy = "seed" };
        ctx.AccountsReceivableInvoices.Add(ar);
        var ally = new AllyCarrierCommercialAgreementRecord { CompanyId = CompanyOne, AgreementCode = "CP-15", AllyCarrierName = "Prov 15", OriginName = "MTY", DestinationName = "GDL", Status = "PENDIENTE", CreatedBy = "seed" };
        ctx.AllyCarrierCommercialAgreementRecords.Add(ally);
        var tag = new ElectronicTollTag { CompanyId = CompanyOne, TagNumber = "IAVE-15", TagProvider = "IAVE", BalanceAmount = 2000m, CreatedBy = "seed" };
        ctx.ElectronicTollTags.Add(tag);
        var adv = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = "VIA-150", EmployeeId = 1, EmployeeFullName = "Jorge", RequestedAmount = 1000m, CreatedBy = "seed" };
        ctx.TravelExpenseAdvances.Add(adv);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Payroll tax report & Commercial customer balance cancel + ally authorize
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.GetWorkerTaxesReportWave15Async(CompanyOne, null, "Jorge")).Value.Should().ContainSingle(r => r.IsrWithheld == 900m);

        var comSvc = new CommercialAgreementsPricingService(ctx, policy, NullLogger<CommercialAgreementsPricingService>.Instance);
        (await comSvc.CancelOrUncancelCustomerBalanceWave15Async(CompanyOne, new CancelCustomerBalanceWave15Request(CompanyOne, ar.Id, false, 400m, "Ajuste"))).IsSuccess.Should().BeTrue();
        (await ctx.AccountsReceivableInvoices.FirstAsync(x => x.Id == ar.Id)).OutstandingBalance.Should().Be(600m);
        (await comSvc.ManageOrAuthorizeAgreementWave15Async(CompanyOne, new AuthorizeAgreementWave15Request(CompanyOne, ally.Id, "PROVEEDOR", "AUTHORIZE"))).IsSuccess.Should().BeTrue();

        // 2. CorporateGovernance SOIS upload & FuelDiesel station layout math
        var govSvc = new CorporateGovernanceService(ctx, policy, tenant, NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.ProcessGenericOrSoisUploadWave15Async(CompanyOne, new GenericFileOrSoisUploadWave15Request(CompanyOne, "ORDEN_SERVICIO", 1, "sois.csv", "SOIS-15"))).IsSuccess.Should().BeTrue();

        var fuelSvc = new FuelDieselService(ctx, tenant, policy);
        var fl = await fuelSvc.RegisterFuelStationLayoutOrLoadWave15Async(CompanyOne, new FuelStationLayoutOrLoadWave15Request(CompanyOne, "LAYOUT", 1, "U-15", "Estacion Norte", 100m, 20m, 18.5m));
        fl.Value!.Subtotal.Should().Be(2000m);
        fl.Value.IvaAmount.Should().Be(320m);
        fl.Value.TotalAmount.Should().Be(2320m);

        // 3. Treasury IAVE null guard + reconcile + clearance auth; GL Account; ExecutiveBi password policy
        var trSvc = new TreasuryService(ctx, policy, tenant, Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.ReconcileIaveTollTagWave15Async(CompanyOne, new ReconcileIaveTollWave15Request(CompanyOne, null, "IAVE", 10m))).Error.Should().Be("Debe seleccionar un registro a Conciliar");
        (await trSvc.ReconcileIaveTollTagWave15Async(CompanyOne, new ReconcileIaveTollWave15Request(CompanyOne, tag.Id, "IAVE-15", 300m))).IsSuccess.Should().BeTrue();
        (await trSvc.AuthorizeOrCancelExpenseClearanceWave15Async(CompanyOne, new AuthorizeExpenseClearanceWave15Request(CompanyOne, adv.Id, "AUTHORIZE"))).Value.Should().Be("Se envió correctamente el correo");

        var glSvc = new GeneralLedgerService(ctx, policy,
            Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
            Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
            Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
        (await glSvc.ManageChartAccountWave15Async(CompanyOne, new ChartAccountManageWave15Request(CompanyOne, null, "ADD", "1105-15", "Caja 15", "D", true))).IsSuccess.Should().BeTrue();

        var exSvc = new ExecutiveBiService(ctx, policy, Mock.Of<IValidator<CreateKpiTargetRequest>>(), Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(), NullLogger<ExecutiveBiService>.Instance);
        (await exSvc.ManageCompanyPortalConfigWave15Async(CompanyOne, new CompanyPortalConfigWave15Request(CompanyOne, "CONFIRM_PASSWORD", "Admin", null, "Abcdefgh"))).IsSuccess.Should().BeFalse();
        (await exSvc.ManageCompanyPortalConfigWave15Async(CompanyOne, new CompanyPortalConfigWave15Request(CompanyOne, "CONFIRM_PASSWORD", "Admin", null, "Abcdefg1"))).IsSuccess.Should().BeTrue();
    }
}
