using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class TollBoothAndIaveTests
{
    private static VortexDbContext CreateInMemoryDbContext() => TollBoothAndIaveTestHelper.CreateInMemoryDbContext();
    private static TollBoothAndIaveService CreateService(VortexDbContext context, int companyId = 1) => TollBoothAndIaveTestHelper.CreateService(context, companyId);

    [Fact]
    public async Task CreateTollBooth_Succeeds_AndLogsAudit()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var dto = new CreateTollBoothMasterDto(
            BoothCode: "CAS-TEPOZ-01",
            Name: "Tepotzotlán Principal",
            Concessionaire: "CAPUFE",
            HighwaySection: "México - Querétaro",
            State: "Estado de México",
            Municipality: "Tepotzotlán",
            Latitude: 19.7123m,
            Longitude: -99.2234m,
            Rate2Axles: 95.00m,
            Rate3Axles: 140.00m,
            Rate4Axles: 180.00m,
            Rate5Axles: 245.00m,
            Rate6Axles: 290.00m,
            Rate7Axles: 330.00m,
            Rate8Axles: 370.00m,
            Rate9Axles: 420.00m,
            IaveCode: "TEP-01",
            RequiresCfdi: true
        );

        var result = await service.CreateTollBoothAsync(dto, 1, "test.user");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.BoothCode.Should().Be("CAS-TEPOZ-01");
        result.Value.Rate5Axles.Should().Be(245.00m);

        var audit = await context.TollReconciliationAuditLogs.FirstOrDefaultAsync(a => a.EntityType == nameof(TollBoothMaster));
        audit.Should().NotBeNull();
        audit!.Action.Should().Be("CREATE");
        audit.SecurityHash.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task CreateTollBooth_Fails_OnDuplicateBoothCode()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var dto = new CreateTollBoothMasterDto(
            BoothCode: "CAS-PALMILLAS",
            Name: "Palmillas",
            Concessionaire: "CAPUFE",
            HighwaySection: "México - Querétaro",
            State: "Querétaro",
            Municipality: "San Juan del Río",
            Latitude: null,
            Longitude: null,
            Rate2Axles: 90m, Rate3Axles: 130m, Rate4Axles: 170m, Rate5Axles: 220m, Rate6Axles: 270m, Rate7Axles: 310m, Rate8Axles: 350m, Rate9Axles: 400m,
            IaveCode: "PAL-01",
            RequiresCfdi: true
        );

        var first = await service.CreateTollBoothAsync(dto, 1, "user1");
        first.IsSuccess.Should().BeTrue();

        var duplicate = await service.CreateTollBoothAsync(dto, 1, "user2");
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Contain("Ya existe una caseta");
    }

    [Fact]
    public async Task UpdateTollBooth_UpdatesRatesAndStatus()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var createDto = new CreateTollBoothMasterDto(
            BoothCode: "CAS-QUERETARO",
            Name: "Querétaro Chichimequillas",
            Concessionaire: "PINFRA",
            HighwaySection: "Macrolibramiento Querétaro",
            State: "Querétaro",
            Municipality: "El Marqués",
            Latitude: null, Longitude: null,
            Rate2Axles: 100m, Rate3Axles: 150m, Rate4Axles: 200m, Rate5Axles: 280m, Rate6Axles: 320m, Rate7Axles: 360m, Rate8Axles: 400m, Rate9Axles: 450m,
            IaveCode: "CHICHI-01",
            RequiresCfdi: true
        );
        var created = await service.CreateTollBoothAsync(createDto, 1, "user1");

        var updateDto = new UpdateTollBoothMasterDto(
            Name: "Chichimequillas Actualizado",
            Concessionaire: "PINFRA",
            HighwaySection: "Macrolibramiento Querétaro",
            State: "Querétaro",
            Municipality: "El Marqués",
            Latitude: null, Longitude: null,
            Rate2Axles: 110m, Rate3Axles: 160m, Rate4Axles: 210m, Rate5Axles: 300m, Rate6Axles: 340m, Rate7Axles: 380m, Rate8Axles: 420m, Rate9Axles: 480m,
            IaveCode: "CHICHI-01",
            RequiresCfdi: true,
            Status: "Active"
        );

        var updated = await service.UpdateTollBoothAsync(created.Value.Id, updateDto, 1, "user1");

        updated.IsSuccess.Should().BeTrue();
        updated.Value.Name.Should().Be("Chichimequillas Actualizado");
        updated.Value.Rate5Axles.Should().Be(300.00m);
    }

    [Fact]
    public async Task ImportTagTransactionsBatch_ImportsAndAutoReconcilesMatchingRates()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var boothDto = new CreateTollBoothMasterDto(
            BoothCode: "CAS-TEPOZ",
            Name: "Tepotzotlán",
            Concessionaire: "CAPUFE",
            HighwaySection: "México - Querétaro",
            State: "Estado de México",
            Municipality: "Tepotzotlán",
            Latitude: null, Longitude: null,
            Rate2Axles: 100m, Rate3Axles: 150m, Rate4Axles: 200m, Rate5Axles: 250m, Rate6Axles: 300m, Rate7Axles: 350m, Rate8Axles: 400m, Rate9Axles: 450m,
            IaveCode: "TEP-01",
            RequiresCfdi: true
        );
        await service.CreateTollBoothAsync(boothDto, 1, "user1");

        var batch = new List<ImportIaveTagTransactionDto>
        {
            new("IAVE-1001", "ECO-101", 501, null, "Tepotzotlán", "04", DateTime.UtcNow, 250.00m, 5, "IAVE", "Juan Pérez"),
            new("IAVE-1002", "ECO-102", 502, null, "Tepotzotlán", "05", DateTime.UtcNow, 250.00m, 5, "IAVE", "Pedro Gómez")
        };

        var result = await service.ImportTagTransactionsBatchAsync(batch, 1, "test.user");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(2);

        var transactions = await service.GetTagTransactionsAsync(1, null, null, null, null, null);
        transactions.Value.Should().HaveCount(2);
        transactions.Value.All(t => t.ReconciliationStatus == "AutoReconciled").Should().BeTrue();
        transactions.Value.All(t => t.IsAuthorized).Should().BeTrue();
    }

    [Fact]
    public async Task AuthorizeTransaction_ApprovesPendingCrossing()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var batch = new List<ImportIaveTagTransactionDto>
        {
            new("PASE-5001", "ECO-201", 601, null, "Caseta Desconocida", "01", DateTime.UtcNow, 320.00m, 5, "PASE", "Mario López")
        };
        await service.ImportTagTransactionsBatchAsync(batch, 1, "user1");

        var txList = await service.GetTagTransactionsAsync(1, null, null, null, null, null);
        var txId = txList.Value.First().Id;

        var authDto = new AuthorizeTollTransactionDto(true, "Aprobado desvío por bloqueo en autopista federal 57.");
        var authResult = await service.AuthorizeTransactionAsync(txId, authDto, 1, "supervisor.trafico");

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.IsAuthorized.Should().BeTrue();
        authResult.Value.AuthorizedBy.Should().Be("supervisor.trafico");
        authResult.Value.ReconciliationStatus.Should().Be("ManuallyReconciled");
    }

    [Fact]
    public async Task ReconcileWithCfdi_CreatesReconciliationAndUpdatesTransaction()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var batch = new List<ImportIaveTagTransactionDto>
        {
            new("IAVE-777", "ECO-301", 701, null, "Palmillas", "02", DateTime.UtcNow, 250.00m, 5, "IAVE", "Carlos Ortiz")
        };
        await service.ImportTagTransactionsBatchAsync(batch, 1, "user1");
        var tx = (await service.GetTagTransactionsAsync(1, null, null, null, null, null)).Value.First();

        var cfdiDto = new ReconcileTollWithCfdiDto(
            IaveTagTransactionId: tx.Id,
            TollBoothMasterId: null,
            ConcessionaireRfc: "CPF6307036N8",
            ConcessionaireName: "Caminos y Puentes Federales",
            CfdiUuid: "E3B0C442-98FC-1C14-9AFB-F4C8996FB924",
            InvoiceSeriesFolio: "CAP-2026-9901",
            InvoiceDate: DateTime.UtcNow,
            InvoicedAmount: 250.00m,
            TaxAmount: 40.00m,
            Notes: "Conciliación exacta 100% contra XML SAT"
        );

        var recon = await service.ReconcileWithCfdiAsync(cfdiDto, 1, "contador.fiscal");

        recon.IsSuccess.Should().BeTrue();
        recon.Value.ReconciliationStatus.Should().Be("AutoReconciled");
        recon.Value.CfdiUuid.Should().Be("E3B0C442-98FC-1C14-9AFB-F4C8996FB924");
        recon.Value.DifferenceAmount.Should().Be(0m);

        var recons = await service.GetCfdiReconciliationsAsync(1, null);
        recons.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task RegisterAndResolveDispute_FollowsLifecycleCorrectly()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var batch = new List<ImportIaveTagTransactionDto>
        {
            new("IAVE-888", "ECO-401", 801, null, "Tula", "01", DateTime.UtcNow, 380.00m, 5, "IAVE", "Esteban Cruz")
        };
        await service.ImportTagTransactionsBatchAsync(batch, 1, "user1");
        var tx = (await service.GetTagTransactionsAsync(1, null, null, null, null, null)).Value.First();

        var disputeDto = new RegisterTollDisputeDto(
            IaveTagTransactionId: tx.Id,
            DisputeType: "DuplicateCharge",
            ClaimedAmount: 380.00m,
            ConcessionaireTicketNumber: "TICKET-CAPUFE-9876",
            Notes: "Cruce doble debitado en menos de 10 segundos en la misma caseta."
        );

        var dispute = await service.CreateDisputeAsync(disputeDto, 1, "aclaraciones.user");

        dispute.IsSuccess.Should().BeTrue();
        dispute.Value.DisputeFolio.Should().StartWith("DISP-");
        dispute.Value.Status.Should().Be("Registered");

        var resolveDto = new ResolveTollDisputeDto(
            Status: "ApprovedRefund",
            RefundedAmount: 380.00m,
            ResolutionNotes: "CAPUFE acreditó reembolso en estado de cuenta de tag IAVE."
        );
        var resolved = await service.ResolveDisputeAsync(dispute.Value.Id, resolveDto, 1, "aclaraciones.user");

        resolved.IsSuccess.Should().BeTrue();
        resolved.Value.Status.Should().Be("ApprovedRefund");
        resolved.Value.RefundedAmount.Should().Be(380.00m);
    }

    [Fact]
    public async Task AssignToTripLiquidation_BindsCrossingToTrip()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var batch = new List<ImportIaveTagTransactionDto>
        {
            new("IAVE-999", "ECO-501", null, null, "Salamanca", "03", DateTime.UtcNow, 175.00m, 5, "IAVE", "David Morales")
        };
        await service.ImportTagTransactionsBatchAsync(batch, 1, "user1");
        var tx = (await service.GetTagTransactionsAsync(1, null, null, null, null, null)).Value.First();

        var assignDto = new AssignTollToTripLiquidationDto(
            TripAssignmentId: 9001,
            IaveTagTransactionId: tx.Id,
            AssignmentType: "ElectronicTag",
            AmountApplied: 175.00m,
            IsDeductibleInLiquidation: true,
            SettlementNotes: "Cruce verificado con telemetría de ruta."
        );

        var assignment = await service.AssignToTripLiquidationAsync(assignDto, 1, "liquidador.viaje");

        assignment.IsSuccess.Should().BeTrue();
        assignment.Value.TripAssignmentId.Should().Be(9001);
        assignment.Value.LiquidationStatus.Should().Be("Assigned");

        var tripAssignments = await service.GetTripLiquidationAssignmentsAsync(9001, 1);
        tripAssignments.Value.Should().HaveCount(1);
        tripAssignments.Value.First().AmountApplied.Should().Be(175.00m);
    }

    [Fact]
    public async Task GetDashboardMetrics_AggregatesCorrectValues()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, 1);

        var boothDto = new CreateTollBoothMasterDto(
            BoothCode: "CAS-01", Name: "Caseta Uno", Concessionaire: "CAPUFE", HighwaySection: "Tramo Uno",
            State: "Edomex", Municipality: "Mun", Latitude: null, Longitude: null,
            Rate2Axles: 50m, Rate3Axles: 75m, Rate4Axles: 100m, Rate5Axles: 150m, Rate6Axles: 200m, Rate7Axles: 250m, Rate8Axles: 300m, Rate9Axles: 350m,
            IaveCode: "C01", RequiresCfdi: true
        );
        await service.CreateTollBoothAsync(boothDto, 1, "user1");

        var batch = new List<ImportIaveTagTransactionDto>
        {
            new("IAVE-1", "ECO-1", 101, null, "Caseta Uno", "01", DateTime.UtcNow, 150.00m, 5, "IAVE", "Op 1"),
            new("IAVE-2", "ECO-2", 102, null, "Caseta Uno", "02", DateTime.UtcNow, 150.00m, 5, "IAVE", "Op 2")
        };
        await service.ImportTagTransactionsBatchAsync(batch, 1, "user1");

        var metrics = await service.GetDashboardMetricsAsync(1);

        metrics.IsSuccess.Should().BeTrue();
        metrics.Value.TotalRegisteredBooths.Should().Be(1);
        metrics.Value.TotalMonthlyCrossings.Should().Be(2);
        metrics.Value.TotalTollDebitedAmount.Should().Be(300.00m);
    }

    [Fact]
    public void DynamicLookupService_RegistersAllPhase104Lookups()
    {
        var mockExecutor = new Mock<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(mockExecutor.Object);

        var availableKeys = lookupService.GetAvailableLookupKeys();

        availableKeys.Should().Contain("pick-casetas");
        availableKeys.Should().Contain("pick-casetas-gasto");
        availableKeys.Should().Contain("pick-aclaracion-casetas");
        availableKeys.Should().Contain("pick-facturas-proveedor-casetas");
        availableKeys.Should().Contain("pick-facturas-proveedor-casetas-iave");
        availableKeys.Should().Contain("pick-agrega-casetas-liquidacion");
        availableKeys.Should().Contain("pick-casetas-conciliadas-liquidacion");
        availableKeys.Should().Contain("pick-casetas-gasto-agregar-directo");
    }

    [Fact]
    public void DynamicBrowserService_RegistersAllPhase104Browsers()
    {
        var mockExecutor = new Mock<ISqlProcedureExecutor>();
        var browserService = new DynamicBrowserService(mockExecutor.Object);

        var availableKeys = browserService.GetAvailableBrowserKeys();

        availableKeys.Should().Contain("brw-casetas");
        availableKeys.Should().Contain("brw-conciliacion-casetas-iave");
        availableKeys.Should().Contain("brw-conciliar-casetas-factura");
        availableKeys.Should().Contain("brw-autoriza-casetas");
        availableKeys.Should().Contain("brw-casetas-cfdi");
    }
}
