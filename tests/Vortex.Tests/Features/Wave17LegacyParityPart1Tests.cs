using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave17LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave17Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1345ToL1367_JournalVouchersArAgingSeveranceGpsTripsAndTreasury_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        ctx.AccountsReceivableInvoices.Add(new AccountsReceivableInvoice { CompanyId = CompanyOne, InvoiceFolio = "FAC-17", FiscalUuid = "UUID-17", CustomerId = 1, CustomerName = "Cliente 17", TotalAmount = 5000m, OutstandingBalance = 2500m, OverdueDays = 15, CreatedBy = "seed" });
        var sev = new EmploymentSeveranceSettlement { CompanyId = CompanyOne, SettlementFolio = "FIN-17", EmployeeId = 1, EmployeeNumber = "E-17", EmployeeName = "Carlos", Department = "OP", JobTitle = "Operador", ProportionalBonusAmount = 3000m, TotalGrossAmount = 3000m, NetPayableAmount = 3000m, CreatedBy = "seed" };
        ctx.EmploymentSeveranceSettlements.Add(sev);
        var unit = new Unit(0, "MAD-17", "1VIN1700000000001", "P-17", "VOLVO", 2025, "MADRINA", CompanyOne);
        ctx.Units.Add(unit);
        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-1701", "FULL", "MTY", "GDL");
        ctx.AssignmentOrders.Add(order);
        var adv = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = "VIA-17", EmployeeId = 1, EmployeeFullName = "Carlos", RequestedAmount = 1800m, CreatedBy = "seed" };
        ctx.TravelExpenseAdvances.Add(adv);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. GeneralLedger balanced/unbalanced journal voucher import
        var glSvc = new GeneralLedgerService(ctx, policy,
            Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
            Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
            Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
        (await glSvc.ImportOrVerifyJournalVoucherWave17Async(CompanyOne, new JournalVoucherImportWave17Request(CompanyOne, "POL-BAD", "IMP", "Descuadre", 100m, 90m))).Error.Should().Be("Error: Al llenar datos de la poliza");
        (await glSvc.ImportOrVerifyJournalVoucherWave17Async(CompanyOne, new JournalVoucherImportWave17Request(CompanyOne, "POL-17", "IMP", "Poliza 17", 1000m, 1000m))).IsSuccess.Should().BeTrue();

        // 2. Invoices AR aging report & EmployeeSeverance concept add/deduct
        var invSvc = new InvoiceService(ctx, policy, Mock.Of<IPacTimbradoService>());
        (await invSvc.GetArAgingAndCfdiReportWave17Async(CompanyOne, "Cliente 17")).Value.Should().ContainSingle(x => x.OverdueDays == 15);

        var sevSvc = new EmployeeSeveranceService(ctx, policy,
            Mock.Of<IValidator<CalculateSeveranceSettlementDto>>(), Mock.Of<IValidator<ApproveSeveranceSettlementDto>>(),
            Mock.Of<IValidator<DisburseSeveranceSettlementDto>>(), Mock.Of<IValidator<AddSeveranceDeductionDto>>(),
            Mock.Of<IValidator<ScheduleCfcrlAgreementDto>>(), Mock.Of<IValidator<UpdateCfcrlAgreementStatusDto>>());
        (await sevSvc.ManageSeveranceConceptWave17Async(CompanyOne, new ManageSeveranceConceptWave17Request(CompanyOne, sev.Id, "ADD", 1000m, "Bono"))).Value.Should().Be(4000m);
        (await sevSvc.ManageSeveranceConceptWave17Async(CompanyOne, new ManageSeveranceConceptWave17Request(CompanyOne, sev.Id, "DEDUCT", 500m, "Prestamo"))).Value.Should().Be(3500m);

        // 3. Fleet GPS, AssignmentOrder liquidation readiness, TripAdvance GastosComprobar, Treasury income/expense
        var flSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.CreateUnitRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.UpdateUnitRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.CreateCompanyRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.UpdateCompanyRequest>>());
        (await flSvc.GetGpsAndCarCarrierInventoryWave17Async(CompanyOne)).Value.Should().ContainSingle(u => u.EconomicNumber == "MAD-17");

        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.SetTripLiquidationReadinessWave17Async(CompanyOne, new TripLiquidationFlagWave17Request(CompanyOne, order.Id, true, "MTY", "GDL"))).IsSuccess.Should().BeTrue();
        (await ctx.AssignmentOrders.FirstAsync(x => x.Id == order.Id)).Status.Should().Be("LISTA_LIQUIDAR");

        var taSvc = new TripAdvanceService(ctx, policy, NullLogger<TripAdvanceService>.Instance);
        (await taSvc.ManageExpenseToCheckOperationWave17Async(CompanyOne, new ExpenseToCheckManageWave17Request(CompanyOne, adv.Id, "DEAUTHORIZE", "Ajuste"))).IsSuccess.Should().BeTrue();

        var trSvc = new TreasuryService(ctx, policy, tenant, Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.CreateIncomeOrExpenseMovementWave17Async(CompanyOne, new TreasuryIncomeExpenseWave17Request(CompanyOne, 1, true, 3200m, "Deposito", "REF-17"))).IsSuccess.Should().BeTrue();
    }
}
