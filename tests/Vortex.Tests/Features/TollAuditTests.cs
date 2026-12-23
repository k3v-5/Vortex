using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.TollAudit;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class TollAuditTests : IDisposable
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly TollAuditService _service;
    private readonly DefaultTollAuditPolicy _defaultPolicy;
    private readonly StrictProfileTollAuditPolicy _specializedPolicy;

    public TollAuditTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new VortexDbContext(options);
        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        _defaultPolicy = new DefaultTollAuditPolicy();
        _specializedPolicy = new StrictProfileTollAuditPolicy();

        _policyProviderMock
            .Setup(p => p.GetPolicy<ITollAuditPolicy>(1))
            .Returns(_defaultPolicy);

        _policyProviderMock
            .Setup(p => p.GetPolicy<ITollAuditPolicy>(2))
            .Returns(_specializedPolicy);

        _service = new TollAuditService(
            _context,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            NullLogger<TollAuditService>.Instance
        );
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task CreateBoothAsync_ShouldCreateElectronicTollBoothSuccessfully_WhenValid()
    {

        var command = new CreateTollBoothCommand(
            Code: "CAS-TEP-01",
            Name: "Caseta Tepotzotlán Carretera 57D",
            SctName: "TEPOTZOTLAN-CAPUFE",
            ConcessionaireProviderId: 10,
            ProviderName: "CAPUFE",
            RouteType: "Cruce",
            StandardAxleClass: "C5",
            Rate2Axles: 95.00m,
            Rate3Axles: 180.00m,
            Rate4Axles: 240.00m,
            Rate5Axles: 320.00m,
            Rate6Axles: 410.00m,
            Rate7Axles: 490.00m,
            Rate8Axles: 570.00m,
            Rate9Axles: 650.00m,
            TaxRate: 0.16m,
            Latitude: 19.7123m,
            Longitude: -99.2312m,
            Comments: "Plaza de cobro principal norte"
        );

        var result = await _service.CreateBoothAsync(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().BeGreaterThan(0);
        result.Value.Code.Should().Be("CAS-TEP-01");
        result.Value.Rate5Axles.Should().Be(320.00m);

        var saved = await _context.ElectronicTollBooths.FirstOrDefaultAsync(b => b.Code == "CAS-TEP-01");
        saved.Should().NotBeNull();
        saved!.Name.Should().Be("Caseta Tepotzotlán Carretera 57D");
    }

    [Fact]
    public async Task CreateBoothAsync_ShouldFail_WhenCodeAlreadyExists()
    {

        var command = new CreateTollBoothCommand(
            Code: "CAS-PAL-01",
            Name: "Caseta Palmillas",
            SctName: "PALMILLAS",
            ConcessionaireProviderId: 10,
            ProviderName: "CAPUFE",
            RouteType: "Cruce",
            StandardAxleClass: "C5",
            Rate2Axles: 95.00m,
            Rate3Axles: 180.00m,
            Rate4Axles: 240.00m,
            Rate5Axles: 320.00m,
            Rate6Axles: 410.00m,
            Rate7Axles: 490.00m,
            Rate8Axles: 570.00m,
            Rate9Axles: 650.00m,
            TaxRate: 0.16m,
            Latitude: 20.312m,
            Longitude: -99.912m,
            Comments: "Prueba duplicado"
        );
        await _service.CreateBoothAsync(command, CancellationToken.None);

        var result = await _service.CreateBoothAsync(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Ya existe una caseta registrada con el código 'CAS-PAL-01'");
    }

    [Fact]
    public async Task RegisterTagAsync_ShouldRegisterDeviceTag_WhenValid()
    {

        var command = new RegisterTollTagCommand(
            TagNumber: "IAVE-MEX-889900",
            Provider: "IAVE",
            SerialNumber: "SN-99887766",
            InitialBalance: 5000.00m,
            Comments: "TAG nuevo asignado para ruta Laredo"
        );

        var result = await _service.CreateTagAsync(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.TagNumber.Should().Be("IAVE-MEX-889900");
        result.Value.Balance.Should().Be(5000.00m);
        result.Value.Status.Should().Be(TollTagStatus.Active);
    }

    [Fact]
    public async Task AssignTagToVehicleAsync_ShouldDeactivatePreviousAssignments_AndAssignTag()
    {

        var firstAssignment = new AssignTagToVehicleCommand(
            VehicleId: 101,
            EconomicNumber: "T-101",
            VehiclePlate: "88-AA-1B",
            TagId: 1,
            TagNumber: "TAG-001",
            TagProvider: "IAVE",
            Comments: "Asignación inicial"
        );
        await _service.AssignTagToVehicleAsync(firstAssignment, CancellationToken.None);

        var secondAssignment = new AssignTagToVehicleCommand(
            VehicleId: 101,
            EconomicNumber: "T-101",
            VehiclePlate: "88-AA-1B",
            TagId: 2,
            TagNumber: "TAG-002",
            TagProvider: "PASE",
            Comments: "Reemplazo por cambio a PASE"
        );
        var result = await _service.AssignTagToVehicleAsync(secondAssignment, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.TagNumber.Should().Be("TAG-002");
        result.Value.IsActive.Should().BeTrue();

        var history = await _context.VehicleTagAssignments.Where(a => a.VehicleId == 101).ToListAsync();
        history.Should().HaveCount(2);
        history.First(a => a.TagNumber == "TAG-001").IsActive.Should().BeFalse();
        history.First(a => a.TagNumber == "TAG-002").IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task ImportCrossingsAsync_ShouldMatchBoothsAndDetectAxleMismatch_InCompany1()
    {

        var boothCmd = new CreateTollBoothCommand(
            Code: "CAS-QUER-01",
            Name: "Caseta Querétaro",
            SctName: "QUERETARO-CHICHIMECAS",
            ConcessionaireProviderId: 10,
            ProviderName: "CAPUFE",
            RouteType: "Cruce",
            StandardAxleClass: "C5",
            Rate2Axles: 95.00m,
            Rate3Axles: 180.00m,
            Rate4Axles: 240.00m,
            Rate5Axles: 320.00m,
            Rate6Axles: 410.00m,
            Rate7Axles: 490.00m,
            Rate8Axles: 570.00m,
            Rate9Axles: 650.00m,
            TaxRate: 0.16m,
            Latitude: 20.612m,
            Longitude: -100.412m,
            Comments: "Caseta libramiento"
        );
        await _service.CreateBoothAsync(boothCmd, CancellationToken.None);

        var importCmd = new ImportTollCrossingsCommand(
            VerificationSource: "IAVE",
            Crossings: new List<TollCrossingItemInput>
            {
                new(
                    TagNumber: "TAG-QUER-99",
                    EconomicNumber: "T-200",
                    CrossingDateTimeUtc: DateTime.UtcNow.AddHours(-2),
                    BoothCode: "CAS-QUER-01",
                    BoothName: "Caseta Querétaro",
                    LaneNumber: "04",
                    BilledAxleClass: "C6",
                    ChargedAmount: 410.00m,
                    VerificationSource: "IAVE"
                )
            }
        );

        var result = await _service.ImportCrossingsAsync(importCmd, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        var crossing = result.Value[0];
        crossing.Status.Should().Be(TollCrossingStatus.DiscrepancyAxles);
        crossing.ChargedAmount.Should().Be(410.00m);
        crossing.ExpectedAmount.Should().Be(320.00m);
        crossing.DifferenceAmount.Should().Be(90.00m);

        var discrepancies = await _context.TollDiscrepancyAudits.ToListAsync();
        discrepancies.Should().HaveCount(1);
        discrepancies[0].DiscrepancyType.Should().Be(TollDiscrepancyType.AxleMismatch);
        discrepancies[0].FinancialImpact.Should().Be(90.00m);
    }

    [Fact]
    public async Task ReconcileCrossingAsync_ShouldUpdateCrossingAndAuditRecord()
    {

        var crossing = new TollCrossingEvent
        {
            CompanyId = 1,
            CrossingFolio = "CRU-20261014-7777",
            TagNumber = "TAG-RECON-01",
            EconomicNumber = "T-777",
            CrossingDateTimeUtc = DateTime.UtcNow,
            BoothCode = "CAS-01",
            BoothName = "Caseta San Juan del Río",
            ChargedAmount = 320.00m,
            BilledAxleClass = "C5",
            Status = TollCrossingStatus.Pending
        };
        _context.TollCrossingEvents.Add(crossing);
        await _context.SaveChangesAsync();

        var reconcileCmd = new ReconcileTollCrossingCommand(
            CrossingId: crossing.Id,
            TripAssignmentId: 888,
            TripFolio: "VIAJE-SLP-888",
            DriverId: 12,
            DriverName: "Roberto Gómez Bolaños",
            AuthorizedAxleClass: "C5",
            GpsStatus: GpsVerificationStatus.Matched,
            Notes: "Cruce verificado con telemetría satelital"
        );

        var result = await _service.ReconcileCrossingAsync(reconcileCmd, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(TollCrossingStatus.Reconciled);
        result.Value.TripFolio.Should().Be("VIAJE-SLP-888");
        result.Value.DriverName.Should().Be("Roberto Gómez Bolaños");
        result.Value.AuditSignatureSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ReconcileStatementAsync_ShouldSucceed_WhenDifferenceWithinCentavosTolerance_InCompany1()
    {

        var statementCmd = new CreateConcessionaireStatementCommand(
            ProviderId: 10,
            ProviderName: "CAPUFE Concesiones",
            StatementFolio: "REMESA-2026-10",
            StatementDateUtc: DateTime.UtcNow,
            InvoiceUuid: "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
            TotalGrossAmount: 1000.00m,
            TotalVatAmount: 160.00m,
            TotalNetAmount: 1160.00m,
            CrossingCount: 2,
            Notes: "Remesa quincenal de cruces"
        );
        var statementRes = await _service.CreateStatementAsync(statementCmd, CancellationToken.None);

        var c1 = new TollCrossingEvent
        {
            CompanyId = 1,
            CrossingFolio = "CRU-STM-01",
            TagNumber = "TAG-01",
            EconomicNumber = "T-01",
            CrossingDateTimeUtc = DateTime.UtcNow,
            ChargedAmount = 600.00m,
            Status = TollCrossingStatus.Pending
        };
        var c2 = new TollCrossingEvent
        {
            CompanyId = 1,
            CrossingFolio = "CRU-STM-02",
            TagNumber = "TAG-01",
            EconomicNumber = "T-01",
            CrossingDateTimeUtc = DateTime.UtcNow,
            ChargedAmount = 562.00m, 
            Status = TollCrossingStatus.Pending
        };
        _context.TollCrossingEvents.AddRange(c1, c2);
        await _context.SaveChangesAsync();

        var reconcileCmd = new ReconcileStatementWithInvoiceCommand(
            StatementId: statementRes.Value.Id,
            InvoiceUuid: "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
            CrossingEventIds: new List<int> { c1.Id, c2.Id },
            Notes: "Conciliación conforme dentro del margen de $5.00"
        );

        var result = await _service.ReconcileStatementAsync(reconcileCmd, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(TollStatementStatus.FullyReconciled);
        result.Value.ReconciledCount.Should().Be(2);
    }
}

