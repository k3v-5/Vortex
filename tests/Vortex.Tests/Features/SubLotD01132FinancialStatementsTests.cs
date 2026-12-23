using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01132FinancialStatementsTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_SubLotD01132_FS_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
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

    [Fact]
    public async Task L674_GeneralBalanceSheet_ReportCalculatesAssetsLiabilitiesAndEquityProperly()
    {
        var (service, context) = CreateTreasuryService();

        context.GeneralBalanceSheetAccountRecords.AddRange(
            new GeneralBalanceSheetAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                AccountNumber = "101-01",
                AccountName = "Caja General",
                Group1 = "ACTIVO",
                CurrentMonthBalance = 150000m,
                PreviousMonthBalance = 100000m,
                DifferenceAmount = 50000m,
                Order = 1
            },
            new GeneralBalanceSheetAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                AccountNumber = "102-01",
                AccountName = "Bancos Nacionales",
                Group1 = "ACTIVO",
                CurrentMonthBalance = 850000m,
                PreviousMonthBalance = 800000m,
                DifferenceAmount = 50000m,
                Order = 2
            },
            new GeneralBalanceSheetAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                AccountNumber = "201-01",
                AccountName = "Proveedores",
                Group1 = "PASIVO",
                CurrentMonthBalance = 400000m,
                PreviousMonthBalance = 450000m,
                DifferenceAmount = -50000m,
                Order = 3
            },
            new GeneralBalanceSheetAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                AccountNumber = "301-01",
                AccountName = "Capital Social",
                Group1 = "CAPITAL",
                CurrentMonthBalance = 600000m,
                PreviousMonthBalance = 600000m,
                DifferenceAmount = 0m,
                Order = 4
            }
        );
        await context.SaveChangesAsync();

        var request = new GeneralBalanceSheetFilterRequest(1, 2026, 11);
        var result = await service.GetGeneralBalanceSheetReportAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAssets.Should().Be(1000000m);
        result.Value.TotalLiabilities.Should().Be(400000m);
        result.Value.TotalEquity.Should().Be(600000m);
        result.Value.NetDifference.Should().Be(0m);
        result.Value.Items.Should().HaveCount(4);
    }

    [Fact]
    public async Task L675_GeneralBalanceSheetPeriods_ClosePeriodFreezesTotalsAndStatus()
    {
        var (service, context) = CreateTreasuryService();

        var period = new GeneralBalanceSheetPeriodRecord
        {
            CompanyId = 1,
            FiscalYear = 2026,
            PeriodNumber = 10,
            PeriodName = "Octubre 2026",
            StartDate = new DateTime(2026, 10, 1),
            EndDate = new DateTime(2026, 10, 31),
            Status = "ABIERTO",
            IsClosed = false
        };
        context.GeneralBalanceSheetPeriodRecords.Add(period);

        context.GeneralBalanceSheetAccountRecords.AddRange(
            new GeneralBalanceSheetAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                AccountNumber = "101-01",
                AccountName = "Caja",
                Group1 = "ACTIVO",
                CurrentMonthBalance = 250000m
            },
            new GeneralBalanceSheetAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                AccountNumber = "201-01",
                AccountName = "Proveedores",
                Group1 = "PASIVO",
                CurrentMonthBalance = 100000m
            },
            new GeneralBalanceSheetAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                AccountNumber = "301-01",
                AccountName = "Capital",
                Group1 = "CAPITAL",
                CurrentMonthBalance = 150000m
            }
        );
        await context.SaveChangesAsync();

        var closeReq = new CloseBalanceSheetPeriodRequest(1, period.Id, "AdminUser");
        var closeResult = await service.CloseBalanceSheetPeriodAsync(closeReq);

        closeResult.IsSuccess.Should().BeTrue();
        closeResult.Value.IsClosed.Should().BeTrue();
        closeResult.Value.Status.Should().Be("CERRADO");
        closeResult.Value.TotalAssets.Should().Be(250000m);
        closeResult.Value.TotalLiabilities.Should().Be(100000m);
        closeResult.Value.TotalEquity.Should().Be(150000m);
        closeResult.Value.CalculatedResult.Should().Be(0m);
        closeResult.Value.ClosedBy.Should().Be("AdminUser");

        // Candado: intentar cerrar de nuevo debe fallar
        var secondClose = await service.CloseBalanceSheetPeriodAsync(closeReq);
        secondClose.IsSuccess.Should().BeFalse();
        secondClose.Error.Should().Contain("ya se encuentra cerrado");
    }

    [Fact]
    public async Task L676_SatTrialBalance_CalculatesDebitsCreditsAndValidatesEquilibrium()
    {
        var (service, context) = CreateTreasuryService();

        context.SatTrialBalanceAccountRecords.AddRange(
            new SatTrialBalanceAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                MonthNumber = 11,
                SatGroupingCode = "101.01",
                AccountName = "Caja General",
                AccountType = "ACTIVO",
                InitialBalance = 50000m,
                DebitAmount = 20000m,
                CreditAmount = 10000m,
                FinalBalance = 60000m
            },
            new SatTrialBalanceAccountRecord
            {
                CompanyId = 1,
                FiscalYear = 2026,
                MonthNumber = 11,
                SatGroupingCode = "201.01",
                AccountName = "Proveedores Nacionales",
                AccountType = "PASIVO",
                InitialBalance = 50000m,
                DebitAmount = 10000m,
                CreditAmount = 20000m,
                FinalBalance = 60000m
            }
        );
        await context.SaveChangesAsync();

        var req = new SatTrialBalanceFilterRequest(1, 2026, 11);
        var res = await service.GetSatTrialBalanceReportAsync(req);

        res.IsSuccess.Should().BeTrue();
        res.Value.TotalInitialBalance.Should().Be(100000m);
        res.Value.TotalDebits.Should().Be(30000m);
        res.Value.TotalCredits.Should().Be(30000m);
        res.Value.IsBalanced.Should().BeTrue();
        res.Value.Accounts.Should().HaveCount(2);
    }
}
