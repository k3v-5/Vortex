using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01195LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01195_{Guid.NewGuid():N}")
            .Options);

    private static FleetMasterService CreateFleetService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        NullLogger<FleetMasterService>.Instance,
        Mock.Of<IValidator<CreateUnitRequest>>(),
        Mock.Of<IValidator<UpdateUnitRequest>>(),
        Mock.Of<IValidator<CreateCompanyRequest>>(),
        Mock.Of<IValidator<UpdateCompanyRequest>>());

    private static CustomerPaymentApplicationService CreatePaymentService(VortexDbContext ctx) => new(
        ctx,
        NullLogger<CustomerPaymentApplicationService>.Instance,
        Mock.Of<IValidator<RegisterCustomerBankDepositRequest>>(),
        Mock.Of<IValidator<ReconcileDepositSpeiRequest>>(),
        Mock.Of<IValidator<CreateCustomerPaymentApplicationRequest>>(),
        Mock.Of<IValidator<GeneratePaymentComplementRepRequest>>());

    [Fact]
    public async Task L1052_TripCostCedulaReport_ShouldSumCostFooterColumnsCorrectly()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.TripProfitabilities.AddRange(
            new TripProfitabilityAnalysis
            {
                CompanyId = CompanyOne,
                TripFolio = "BIT-195-A",
                CustomerName = "Cliente Cedula A",
                Origin = "MTY",
                Destination = "CDMX",
                TractorUnitCode = "TR-195",
                DriverFullName = "Operador Cedula A",
                TotalDistanceKm = 900m,
                FreightRevenue = 25000m,
                DriverPayrollCost = 3500m,
                DieselFuelCost = 7200m,
                TollCost = 1800m,
                AdministrativeExpensesCost = 650m,
                MaintenanceProjectedCost = 900m,
                TotalOperatingCost = 14050m,
                ContributionMargin = 10950m,
                CreatedAtUtc = nowUtc
            },
            new TripProfitabilityAnalysis
            {
                CompanyId = CompanyOne,
                TripFolio = "BIT-195-B",
                CustomerName = "Cliente Cedula B",
                Origin = "GDL",
                Destination = "QRO",
                TractorUnitCode = "TR-196",
                DriverFullName = "Operador Cedula B",
                TotalDistanceKm = 400m,
                FreightRevenue = 12000m,
                DriverPayrollCost = 1500m,
                DieselFuelCost = 2800m,
                TollCost = 700m,
                AdministrativeExpensesCost = 350m,
                MaintenanceProjectedCost = 400m,
                TotalOperatingCost = 5750m,
                ContributionMargin = 6250m,
                CreatedAtUtc = nowUtc
            });
        await ctx.SaveChangesAsync();

        var svc = CreateFleetService(ctx);
        var res = await svc.QueryTripCostCedulaReportLegacyAsync(CompanyOne, nowUtc.AddDays(-1), nowUtc.AddDays(1));
        res.IsSuccess.Should().BeTrue();
        res.Value!.RowCount.Should().Be(2);
        res.Value.TotalSubTotal.Should().Be(37000m);
        res.Value.TotalCostoBase.Should().Be(5000m);
        res.Value.TotalCostoDiesel.Should().Be(10000m);
        res.Value.TotalCostoCasetas.Should().Be(2500m);
        res.Value.TotalCostoStops.Should().Be(1000m);
    }

    [Fact]
    public async Task L1053_StampedCfdisReport_ShouldFilterBySerieTipoUuidAndRfcReceptor()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var doc1 = new CfdiBillingDocument
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "1053-1",
            TipoComprobante = "I",
            UuidSat = "UUID-STAMPED-1053",
            RfcReceptor = "AAA010101AAA",
            RazonSocialReceptor = "Cliente Timbrado Alpha",
            RfcEmisor = "VTX010101VTX",
            RazonSocialEmisor = "Vortex Logistics",
            FechaEmision = nowUtc,
            FechaTimbrado = nowUtc,
            EstadoTimbrado = "TimbradoSAT",
            Subtotal = 1000m,
            Total = 1160m
        };
        var doc2 = new CfdiBillingDocument
        {
            CompanyId = CompanyOne,
            Serie = "NC",
            Folio = "1053-2",
            TipoComprobante = "E",
            UuidSat = "UUID-CANC-1053",
            RfcReceptor = "BBB020202BBB",
            RazonSocialReceptor = "Cliente Cancelado Beta",
            RfcEmisor = "VTX010101VTX",
            RazonSocialEmisor = "Vortex Logistics",
            FechaEmision = nowUtc,
            FechaTimbrado = nowUtc,
            EstadoTimbrado = "CanceladoSAT",
            Subtotal = 500m,
            Total = 580m
        };
        ctx.CfdiBillingDocuments.AddRange(doc1, doc2);
        await ctx.SaveChangesAsync();

        var svc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance);

        var all = await svc.QueryStampedCfdisReportLegacyAsync(CompanyOne, nowUtc.AddDays(-1), nowUtc.AddDays(1));
        all.IsSuccess.Should().BeTrue();
        all.Value!.TotalCount.Should().Be(2);
        all.Value.StampedCount.Should().Be(2);
        all.Value.CancelledCount.Should().Be(1);

        var filtered = await svc.QueryStampedCfdisReportLegacyAsync(
            CompanyOne,
            nowUtc.AddDays(-1),
            nowUtc.AddDays(1),
            serie: "F",
            tipoComprobante: "I",
            uuid: "STAMPED",
            rfcReceptor: "AAA010101");
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value!.TotalCount.Should().Be(1);
        filtered.Value.TotalAmount.Should().Be(1160m);
    }

    [Fact]
    public async Task L1054_And_L1055_CollectionCutoffs_ShouldComputeMonthlyWeekBucketsAndWeeklyCutoff()
    {
        await using var ctx = CreateDbContext();
        var refDay = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 10, 12, 0, 0, DateTimeKind.Utc);

        var deposit = new CustomerBankDepositRecord
        {
            CompanyId = CompanyOne,
            Folio = "DEP-195-01",
            BeneficiarioId = 801,
            ClienteNombre = "Cliente Corte 195",
            BancoNombre = "Santander",
            FechaDeposito = refDay,
            ImporteTotal = 10000m,
            ImporteAplicado = 6000m,
            SaldoDisponible = 4000m,
            Estatus = "Parcial",
            CreatedBy = "seed"
        };
        ctx.CustomerBankDepositRecords.Add(deposit);
        await ctx.SaveChangesAsync();

        ctx.CustomerPaymentApplicationRecords.Add(new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            DepositoId = deposit.Id,
            Folio = "PAG-195-01",
            BeneficiarioId = 801,
            ClienteNombre = "Cliente Corte 195",
            FechaAplicacion = refDay,
            MontoTotalAplicado = 6000m,
            SaldoRestanteDeposito = 4000m,
            Estatus = "Aplicado",
            CreatedBy = "seed"
        });
        await ctx.SaveChangesAsync();

        var svc = CreatePaymentService(ctx);

        var monthly = await svc.QueryCollectionMonthlyCutoffReportLegacyAsync(
            CompanyOne,
            refDay.AddDays(-1),
            refDay.AddDays(1),
            bankName: "Santander");
        monthly.IsSuccess.Should().BeTrue();
        monthly.Value!.ClientRowsCount.Should().Be(1);
        monthly.Value.TotalWeek2.Should().Be(6000m);
        monthly.Value.AccumulatedDepositedTotal.Should().Be(10000m);
        monthly.Value.PendingBalanceTotal.Should().Be(4000m);

        var weekly = await svc.QueryCollectionWeeklyCutoffReportLegacyAsync(
            CompanyOne,
            refDay.AddDays(-3),
            refDay.AddDays(1),
            clientId: 801);
        weekly.IsSuccess.Should().BeTrue();
        weekly.Value!.RowCount.Should().Be(1);
        weekly.Value.TotalCollected.Should().Be(6000m);
    }

    [Fact]
    public async Task L1056_EquipmentPlacementsReport_ShouldDispatchAndAggregateSummary()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var placement = new FleetEquipmentPlacement
        {
            CompanyId = CompanyOne,
            PlacementFolio = "COL-195-01",
            CustomerId = 901,
            CustomerName = "Armadora Norte SA",
            OriginLocationName = "Silao Gto",
            DestinationLocationName = "Laredo TX",
            UnitCode = "UN-195",
            TrailerCode = "CAJ-53",
            PlacementDateUtc = nowUtc,
            TargetLoadingDateUtc = nowUtc.AddHours(6),
            Status = "PROGRAMADO",
            TariffAmount = 18500m,
            CreatedBy = "seed"
        };
        ctx.FleetEquipmentPlacements.Add(placement);
        await ctx.SaveChangesAsync();

        var svc = CreateFleetService(ctx);

        var origins = await svc.GetEquipmentPlacementOriginOptionsLegacyAsync(CompanyOne);
        origins.IsSuccess.Should().BeTrue();
        origins.Value.Should().Contain("Silao Gto");

        var dispatch = await svc.DispatchEquipmentPlacementLegacyAsync(CompanyOne, placement.Id, "despachador");
        dispatch.IsSuccess.Should().BeTrue();
        dispatch.Value!.NewStatus.Should().Be("DESPACHADO");
        dispatch.Value.Message.Should().Be("El registro fue despachado correctamente");

        var report = await svc.QueryEquipmentPlacementsReportLegacyAsync(
            CompanyOne,
            nowUtc.AddDays(-1),
            nowUtc.AddDays(1),
            originLocation: "Silao");
        report.IsSuccess.Should().BeTrue();
        report.Value!.DispatchedCount.Should().Be(1);
        report.Value.Summary.Should().ContainSingle(s => s.DispatchedCount == 1 && s.TotalTariffAmount == 18500m);
    }

    [Fact]
    public async Task L1057_CommissionAgentReport_ShouldValidateFiltersRejectMixedCurrencyAndCreateCxp()
    {
        await using var ctx = CreateDbContext();
        var agent = new ExternalCommissionAgentRecord
        {
            CompanyId = CompanyOne,
            AgentCode = "COM-195",
            AgentFullName = "Comisionista Bajio SA",
            TaxIdRfc = "COM1950101AAA",
            BankClabe = "012180001234567890",
            TotalSalesAttributedMxn = 100000m,
            CommissionAccruedMxn = 8000m,
            CommissionPaidMxn = 0m,
            BalanceOutstandingMxn = 8000m,
            CreatedBy = "seed"
        };
        ctx.ExternalCommissionAgentRecords.Add(agent);
        await ctx.SaveChangesAsync();

        var svc = new CommercialChannelsExecutiveService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>());

        var missingFilters = await svc.QueryCommissionAgentReportLegacyAsync(CompanyOne, null, null);
        missingFilters.IsSuccess.Should().BeFalse();
        missingFilters.Error.Should().Be("Es obligatorio seleccionar a un comisionista y el tipo de moneda para ver los registros");

        var report = await svc.QueryCommissionAgentReportLegacyAsync(CompanyOne, agent.Id, "DOLA");
        report.IsSuccess.Should().BeTrue();
        report.Value!.NormalizedCurrency.Should().Be("USD");
        report.Value.TotalPendingAmount.Should().Be(8000m);

        var mixedCurrency = await svc.GenerateCommissionAgentPayableLegacyAsync(
            new GenerateCommissionPayableLegacyRequest(
                CompanyOne,
                17.50m,
                new[]
                {
                    new CommissionAgentPayableSelectionItemLegacyRequest(agent.Id, "DOLA", 1000m),
                    new CommissionAgentPayableSelectionItemLegacyRequest(agent.Id, "MXN", 1000m)
                },
                "finanzas"));
        mixedCurrency.IsSuccess.Should().BeFalse();
        mixedCurrency.ErrorCode.Should().Be("MIXED_CURRENCY");

        var cxp = await svc.GenerateCommissionAgentPayableLegacyAsync(
            new GenerateCommissionPayableLegacyRequest(
                CompanyOne,
                17.50m,
                new[]
                {
                    new CommissionAgentPayableSelectionItemLegacyRequest(agent.Id, "DOLA", 5000m)
                },
                "finanzas"));
        cxp.IsSuccess.Should().BeTrue();
        cxp.Value!.Currency.Should().Be("USD");
        cxp.Value.TotalAmount.Should().Be(5000m);
        cxp.Value.Message.Should().StartWith("Se creó la CXP correctamente con el ID: ");

        var reloadedAgent = await ctx.ExternalCommissionAgentRecords.AsNoTracking().FirstAsync(x => x.Id == agent.Id);
        reloadedAgent.CommissionPaidMxn.Should().Be(5000m);
        reloadedAgent.BalanceOutstandingMxn.Should().Be(3000m);
    }
}
