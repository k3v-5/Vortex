using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01192LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01192_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1034_And_L1035_CollectionAndPaymentReports_ShouldRespectWindowsAndFilters()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var deposit = new CustomerBankDepositRecord
        {
            CompanyId = CompanyOne,
            Folio = "DEP-192-01",
            BeneficiarioId = 701,
            ClienteNombre = "Logistica del Bajio SA",
            BancoNombre = "BBVA",
            CuentaBancaria = "0192837465",
            FechaDeposito = nowUtc.AddDays(-2),
            ImporteTotal = 15000m,
            SaldoDisponible = 5000m,
            CreatedBy = "seed"
        };
        ctx.CustomerBankDepositRecords.Add(deposit);
        await ctx.SaveChangesAsync();

        var recentApp = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            DepositoId = deposit.Id,
            Folio = "PAG-192-REC",
            BeneficiarioId = 701,
            ClienteNombre = "Logistica del Bajio SA",
            FechaAplicacion = nowUtc.AddDays(-2),
            MontoTotalAplicado = 6000m,
            Estatus = "Aplicado",
            CreatedBy = "seed"
        };
        var olderApp = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            DepositoId = deposit.Id,
            Folio = "PAG-192-OLD",
            BeneficiarioId = 701,
            ClienteNombre = "Logistica del Bajio SA",
            FechaAplicacion = nowUtc.AddDays(-20),
            MontoTotalAplicado = 4000m,
            Estatus = "Aplicado",
            CreatedBy = "seed"
        };
        ctx.CustomerPaymentApplicationRecords.AddRange(recentApp, olderApp);
        await ctx.SaveChangesAsync();

        ctx.CfdiPaymentComplementReps.Add(new CfdiPaymentComplementRep
        {
            CompanyId = CompanyOne,
            DepositoId = deposit.Id,
            AplicacionId = recentApp.Id,
            Folio = "REP-192",
            BeneficiarioId = 701,
            NombreReceptor = "Logistica del Bajio SA",
            FechaPago = nowUtc.AddDays(-2),
            MontoTotal = 6000m,
            UuidSat = "UUID-COMP-192-ABC",
            CreatedBy = "seed"
        });

        ctx.CustomerPaymentApplicationItemRecords.AddRange(
            new CustomerPaymentApplicationItemRecord
            {
                AplicacionId = recentApp.Id,
                FacturaId = 10,
                SerieDR = "F",
                FolioDR = "1001",
                UuidFactura = "UUID-FAC-1001",
                ImpSaldoAnt = 8000m,
                ImpPagado = 6000m,
                ImpSaldoInsoluto = 2000m,
                BaseIva16 = 5172.41m,
                ImporteIva16 = 827.59m,
                CreatedBy = "seed"
            },
            new CustomerPaymentApplicationItemRecord
            {
                AplicacionId = olderApp.Id,
                FacturaId = 11,
                SerieDR = "F",
                FolioDR = "1002",
                UuidFactura = "UUID-FAC-1002",
                ImpSaldoAnt = 5000m,
                ImpPagado = 4000m,
                ImpSaldoInsoluto = 1000m,
                BaseIva16 = 3448.28m,
                ImporteIva16 = 551.72m,
                CreatedBy = "seed"
            });
        await ctx.SaveChangesAsync();

        var svc = new CustomerPaymentApplicationService(
            ctx,
            NullLogger<CustomerPaymentApplicationService>.Instance,
            Mock.Of<IValidator<RegisterCustomerBankDepositRequest>>(),
            Mock.Of<IValidator<ReconcileDepositSpeiRequest>>(),
            Mock.Of<IValidator<CreateCustomerPaymentApplicationRequest>>(),
            Mock.Of<IValidator<GeneratePaymentComplementRepRequest>>());

        // L1034 default 7-day window includes recentApp only
        var colDefault = await svc.QueryCollectionApplicationsReportLegacyAsync(CompanyOne, bankName: "BBVA", invoiceFolio: "1001");
        colDefault.IsSuccess.Should().BeTrue();
        colDefault.Value!.TotalCount.Should().Be(1);
        colDefault.Value.TotalPaidAmount.Should().Be(6000m);

        // L1035 default 30-day window includes both; fiscalUuid matches either invoice or REP complement UUID
        var payAll30 = await svc.QueryPaymentApplicationsReportLegacyAsync(CompanyOne, bankAccount: "0192837465");
        payAll30.IsSuccess.Should().BeTrue();
        payAll30.Value!.TotalCount.Should().Be(2);
        payAll30.Value.TotalPaidAmount.Should().Be(10000m);
        payAll30.Value.TotalRemainingBalance.Should().Be(3000m);

        var payByComplement = await svc.QueryPaymentApplicationsReportLegacyAsync(CompanyOne, fiscalUuid: "UUID-COMP-192");
        payByComplement.IsSuccess.Should().BeTrue();
        payByComplement.Value!.TotalCount.Should().Be(1);
        payByComplement.Value.Items[0].InvoiceFolio.Should().Be("1001");
    }

    [Fact]
    public async Task L1036_EconomicSupportsReport_ShouldFilterRecoveredAndScheduleDirectDeposits()
    {
        await using var ctx = CreateDbContext();
        var sWithRec = new OperatorEconomicSupport
        {
            CompanyId = CompanyOne,
            SupportCode = "APY-192-01",
            WorkerId = 41,
            WorkerFullName = "Operador Recaudado",
            SupportType = "MEDICO",
            TotalAmountApproved = 5000m,
            MonthlyRecoveryAmount = 500m,
            RecoveredAmount = 1500m,
            BalanceDue = 3500m,
            ApprovalDate = DateTime.UtcNow.AddDays(-3),
            Status = "ACTIVO"
        };
        var sZeroRec = new OperatorEconomicSupport
        {
            CompanyId = CompanyOne,
            SupportCode = "APY-192-02",
            WorkerId = 42,
            WorkerFullName = "Operador Sin Recaudar",
            SupportType = "DEFUNCION",
            TotalAmountApproved = 3000m,
            MonthlyRecoveryAmount = 0m,
            RecoveredAmount = 0m,
            BalanceDue = 3000m,
            ApprovalDate = DateTime.UtcNow.AddDays(-1),
            Status = "ACTIVO"
        };
        ctx.OperatorEconomicSupports.AddRange(sWithRec, sZeroRec);
        await ctx.SaveChangesAsync();

        var svc = new SavingsAndLoansService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

        var filtered = await svc.QueryEconomicSupportsReportLegacyAsync(CompanyOne, onlyWithRecoveredAmount: true);
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value!.TotalCount.Should().Be(1);
        filtered.Value.TotalRecovered.Should().Be(1500m);

        var emptyRes = await svc.GenerateEconomicSupportDirectDepositsLegacyAsync(
            new GenerateEconomicSupportDirectDepositsLegacyRequest(CompanyOne, Array.Empty<int>(), null, "tesoreria"));
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.ErrorCode.Should().Be("EMPTY_SELECTION");

        var zeroRecRes = await svc.GenerateEconomicSupportDirectDepositsLegacyAsync(
            new GenerateEconomicSupportDirectDepositsLegacyRequest(CompanyOne, new[] { sZeroRec.Id }, null, "tesoreria"));
        zeroRecRes.IsSuccess.Should().BeFalse();
        zeroRecRes.ErrorCode.Should().Be("NO_RECOVERED_AMOUNT");

        var schedRes = await svc.GenerateEconomicSupportDirectDepositsLegacyAsync(
            new GenerateEconomicSupportDirectDepositsLegacyRequest(CompanyOne, new[] { sWithRec.Id }, "CTA-EMP-01", "tesoreria"));
        schedRes.IsSuccess.Should().BeTrue();
        schedRes.Value!.Message.Should().Be("Programado Correctamente.");
        schedRes.Value.TotalScheduledAmount.Should().Be(1500m);
        (await ctx.TreasuryDirectDepositRequestRecords.CountAsync()).Should().Be(1);

        var dupRes = await svc.GenerateEconomicSupportDirectDepositsLegacyAsync(
            new GenerateEconomicSupportDirectDepositsLegacyRequest(CompanyOne, new[] { sWithRec.Id }, "CTA-EMP-01", "tesoreria"));
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.ErrorCode.Should().Be("ALREADY_SCHEDULED");
    }

    [Fact]
    public async Task L1037_VendorAdvanceAuthorizations_ShouldFilterTotalizeAndAuthorizePending()
    {
        await using var ctx = CreateDbContext();
        var pending = new VendorSubcontractorAdvance
        {
            CompanyId = CompanyOne,
            AdvanceNumber = "VADV-192-1",
            VendorId = 90,
            VendorBusinessName = "Fletes Norte",
            TripFolio = "VJ-192-A",
            BankName = "BANORTE",
            Clabe = "072580012345678901",
            Amount = 4200m,
            AuthorizationStatus = "PENDIENTE",
            CreatedBy = "seed"
        };
        var authorized = new VendorSubcontractorAdvance
        {
            CompanyId = CompanyOne,
            AdvanceNumber = "VADV-192-2",
            VendorId = 91,
            VendorBusinessName = "Transportes Sur",
            TripFolio = "VJ-192-B",
            BankName = "BBVA",
            Clabe = "012180012345678902",
            Amount = 2800m,
            AuthorizationStatus = "AUTORIZADO",
            AuthorizedBy = "admin",
            CreatedBy = "seed"
        };
        ctx.VendorSubcontractorAdvances.AddRange(pending, authorized);
        await ctx.SaveChangesAsync();

        var svc = new TripCashAdvanceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripCashAdvanceService>.Instance);

        var report = await svc.QueryVendorAdvanceAuthorizationsReportLegacyAsync(CompanyOne, vendorFilter: "Norte");
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalAmount.Should().Be(4200m);
        report.Value.PendingCount.Should().Be(1);

        var noPending = await svc.BatchAuthorizeVendorAdvancesLegacyAsync(
            new BatchAuthorizeVendorAdvancesLegacyRequest(CompanyOne, new[] { authorized.Id }, "auditor"));
        noPending.IsSuccess.Should().BeFalse();
        noPending.ErrorCode.Should().Be("UPDATE_FAILED");

        var okAuth = await svc.BatchAuthorizeVendorAdvancesLegacyAsync(
            new BatchAuthorizeVendorAdvancesLegacyRequest(CompanyOne, new[] { pending.Id, authorized.Id }, "auditor"));
        okAuth.IsSuccess.Should().BeTrue();
        okAuth.Value!.AuthorizedCount.Should().Be(1);
        okAuth.Value.TotalAuthorizedAmount.Should().Be(4200m);
    }

    [Fact]
    public async Task L1038_And_L1039_TrialBalanceReports_ShouldSupportExtraordinaryFiscalVoucherStatusAndAffectableTotals()
    {
        await using var ctx = CreateDbContext();
        var accParent = new AccountingAccount
        {
            CompanyId = CompanyOne,
            AccountNumber = "1100",
            AccountName = "BANCOS",
            AccountType = "ACTIVO",
            Level = 1,
            Nature = "DEUDORA",
            IsAffectable = false,
            SatGroupingCode = "102"
        };
        var accDetail = new AccountingAccount
        {
            CompanyId = CompanyOne,
            AccountNumber = "1100-001",
            AccountName = "BBVA MXN",
            AccountType = "ACTIVO",
            Level = 2,
            Nature = "DEUDORA",
            IsAffectable = true,
            SatGroupingCode = "102.01"
        };
        var accIncome = new AccountingAccount
        {
            CompanyId = CompanyOne,
            AccountNumber = "4100-001",
            AccountName = "FLETES",
            AccountType = "INGRESO",
            Level = 2,
            Nature = "ACREEDORA",
            IsAffectable = true,
            SatGroupingCode = "401.01"
        };
        ctx.AccountingAccounts.AddRange(accParent, accDetail, accIncome);
        await ctx.SaveChangesAsync();

        var vPrior = new JournalVoucher
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            PeriodNumber = 1,
            VoucherType = "DIARIO",
            Folio = 1,
            VoucherDateUtc = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "APLICADA",
            TotalDebits = 1000m,
            TotalCredits = 1000m,
            IsBalanced = true
        };
        var vDraft = new JournalVoucher
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            PeriodNumber = 2,
            VoucherType = "DIARIO",
            Folio = 2,
            VoucherDateUtc = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc),
            Status = "BORRADOR",
            TotalDebits = 500m,
            TotalCredits = 500m,
            IsBalanced = true
        };
        var vPeriod13 = new JournalVoucher
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            PeriodNumber = 13,
            VoucherType = "CIERRE",
            Folio = 3,
            VoucherDateUtc = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            Status = "APLICADA",
            TotalDebits = 250m,
            TotalCredits = 250m,
            IsBalanced = true
        };
        ctx.JournalVouchers.AddRange(vPrior, vDraft, vPeriod13);
        await ctx.SaveChangesAsync();

        ctx.JournalVoucherItems.AddRange(
            new JournalVoucherItem { JournalVoucherId = vPrior.Id, LineNumber = 1, AccountId = accDetail.Id, AccountNumber = accDetail.AccountNumber, DebitAmount = 1000m },
            new JournalVoucherItem { JournalVoucherId = vPrior.Id, LineNumber = 2, AccountId = accIncome.Id, AccountNumber = accIncome.AccountNumber, CreditAmount = 1000m },
            new JournalVoucherItem { JournalVoucherId = vDraft.Id, LineNumber = 1, AccountId = accDetail.Id, AccountNumber = accDetail.AccountNumber, DebitAmount = 500m },
            new JournalVoucherItem { JournalVoucherId = vDraft.Id, LineNumber = 2, AccountId = accIncome.Id, AccountNumber = accIncome.AccountNumber, CreditAmount = 500m },
            new JournalVoucherItem { JournalVoucherId = vPeriod13.Id, LineNumber = 1, AccountId = accDetail.Id, AccountNumber = accDetail.AccountNumber, DebitAmount = 250m },
            new JournalVoucherItem { JournalVoucherId = vPeriod13.Id, LineNumber = 2, AccountId = accIncome.Id, AccountNumber = accIncome.AccountNumber, CreditAmount = 250m });
        await ctx.SaveChangesAsync();

        var svc = new ElectronicAccountingService(ctx, Mock.Of<ITenantPolicyProvider>());

        var levels = await svc.ListElectronicAccountingAccountLevelsLegacyAsync(CompanyOne);
        levels.IsSuccess.Should().BeTrue();
        levels.Value.Should().BeEquivalentTo(new[] { 1, 2 });

        var missing = await svc.FindElectronicAccountingAccountLegacyAsync(CompanyOne, "9999-999");
        missing.IsSuccess.Should().BeFalse();
        missing.ErrorCode.Should().Be("NOT_FOUND");
        missing.Error.Should().Be("Cuenta no Existe!.");

        // L1038 extraordinary period 13 ignores BORRADOR and uses period 1 as initial balance
        var extra = await svc.GetComprobacionTrialBalanceReportLegacyAsync(
            CompanyOne, isExtraordinaryPeriod: true, fiscalYear: 2026, periodNumber: 13, includeInitialBalances: true);
        extra.IsSuccess.Should().BeTrue();
        extra.Value!.TotalPeriodDebit.Should().Be(250m);
        extra.Value.TotalPeriodCredit.Should().Be(250m);

        // L1039 fiscal allows filtering by BORRADOR explicitly
        var fiscalDraft = await svc.GetFiscalTrialBalanceReportLegacyAsync(
            CompanyOne,
            new DateTime(2026, 2, 1),
            new DateTime(2026, 2, 28),
            voucherStatus: "BORRADOR",
            onlyAccountsWithMovement: true,
            includeInitialBalances: false);
        fiscalDraft.IsSuccess.Should().BeTrue();
        fiscalDraft.Value!.TotalRows.Should().Be(2);
        fiscalDraft.Value.TotalPeriodDebit.Should().Be(500m);

        var xmlRes = await svc.GetComprobacionTrialBalanceSatXmlLegacyAsync(CompanyOne, 2026, 13, "N", "VTX010101AAA");
        xmlRes.IsSuccess.Should().BeTrue();
        xmlRes.Value!.FileName.Should().Be("VTX010101AAA202613BN.xml");
        xmlRes.Value.XmlContent.Should().Contain("Balanza");
    }
}
