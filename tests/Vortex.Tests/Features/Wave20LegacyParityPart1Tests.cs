using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave20LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave20Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2557ToL2578_LogisticsThermosCxpSplitYardServicesReplenishmentAndDeductions_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var trip = new TripLog
        {
            CompanyId = CompanyOne,
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "BIT-20",
            Origin = "MTY",
            Destination = "LAREDO",
            ScheduledDepartureUtc = DateTime.UtcNow.Date,
            ScheduledArrivalUtc = DateTime.UtcNow.Date.AddDays(1),
            CurrentStatus = OperationalTripStatus.EN_TRANSITO
        };
        ctx.TripLogs.Add(trip);
        var inv = new AccountsReceivableInvoice
        {
            CompanyId = CompanyOne,
            InvoiceFolio = "FAC-20",
            FiscalUuid = "UUID-20",
            CustomerId = 1,
            CustomerName = "Cliente 20",
            TotalAmount = 10000m,
            OutstandingBalance = 10000m,
            CreatedBy = "seed"
        };
        ctx.AccountsReceivableInvoices.Add(inv);
        var yExec = new YardServiceExecution
        {
            CompanyId = CompanyOne,
            TerminalId = 1,
            ServiceCatalogId = 1,
            ServiceCode = "WASH",
            ServiceName = "Lavado VIN",
            TargetVehicleEconomicNumber = "VIN-20",
            ExecutionDateUtc = DateTime.UtcNow.Date,
            Status = "PENDIENTE",
            CreatedBy = "seed"
        };
        ctx.YardServiceExecutions.Add(yExec);
        var fund = new PettyCashFund
        {
            CompanyId = CompanyOne,
            FundCode = "CC-20",
            FundName = "Caja 20",
            AssignedLimitAmount = 15000m,
            CurrentBalance = 2000m,
            CreatedBy = "seed"
        };
        ctx.PettyCashFunds.Add(fund);
        await ctx.SaveChangesAsync();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.ManageLogisticsTrackingOrCutoverWave20Async(new TrackingLogisticsCutoverTariffWave20Request(CompanyOne, trip.Id, "THERMO_READING", -18.5m)))
            .Value.Should().Contain("THERMO_READING");
        (await aoSvc.ManageLogisticsTrackingOrCutoverWave20Async(new TrackingLogisticsCutoverTariffWave20Request(CompanyOne, trip.Id, "REOPEN_LOGISTICS")))
            .IsSuccess.Should().BeTrue();

        var invSvc = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        (await invSvc.SplitCxpOrReadCfdiXmlWave20Async(new SplitCxpOrReadCfdiXmlWave20Request(CompanyOne, inv.Id, "SEPARA_CXP", 4500m, "PPD")))
            .Value.Should().Contain("SEPARA_CXP");

        var yardSvc = new YardManagementService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<YardManagementService>.Instance);
        (await yardSvc.UpdateYardVinServiceScheduleWave20Async(new YardVinServiceScheduleWave20Request(CompanyOne, yExec.Id, 2, DateTime.UtcNow.Date.AddDays(1), 9)))
            .IsSuccess.Should().BeTrue();

        var pcSvc = new PettyCashService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await pcSvc.RequestPettyCashReplenishmentWave20Async(new PettyCashReplenishmentWave20Request(CompanyOne, fund.Id, 3500m, "Reposicion semanal")))
            .Value.Should().Contain("Reposicion solicitada");

        var paySvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        var dedId = await paySvc.SaveOrDeleteWorkerDeductionWave20Async(new WorkerDeductionSaveWave20Request(CompanyOne, 8, "E-08", "Pedro", "PREST-01", 400m));
        dedId.IsSuccess.Should().BeTrue();
        (await paySvc.SaveOrDeleteWorkerDeductionWave20Async(new WorkerDeductionSaveWave20Request(CompanyOne, 8, "E-08", "Pedro", "PREST-01", 400m, true)))
            .IsSuccess.Should().BeTrue();

        new PettyCashReplenishmentWave20RequestValidator()
            .Validate(new PettyCashReplenishmentWave20Request(CompanyOne, 0, 0m)).IsValid.Should().BeFalse();
    }
}
