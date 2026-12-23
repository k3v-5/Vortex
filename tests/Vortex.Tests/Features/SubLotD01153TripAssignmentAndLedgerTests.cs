using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01153TripAssignmentAndLedgerTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01153GovLed_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static CorporateGovernanceService CreateGovService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new CorporateGovernanceService(db, policyMock.Object, tenantMock.Object, NullLogger<CorporateGovernanceService>.Instance);
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        var pacMock = new Mock<IPacTimbradoService>();
        return new TreasuryService(
            db, policyMock.Object, tenantMock.Object, pacMock.Object, NullLogger<TreasuryService>.Instance,
            new Vortex.Application.Features.Treasury.Validators.CreateBankAccountValidator(),
            new Vortex.Application.Features.Treasury.Validators.CreateBankMovementValidator(),
            new Vortex.Application.Features.Treasury.Validators.ReconcileBankMovementValidator(),
            new Vortex.Application.Features.Treasury.Validators.CreatePaymentComplementValidator());
    }

    [Fact]
    public async Task L800_TripAssignmentDetail_ShouldSumLoadedEmptyKmsAndDeductSegmentTolls()
    {
        using var db = CreateDb();
        var svc = CreateGovService(db);

        var upsert = await svc.UpsertTripAssignmentDetailLegacyAsync(new UpsertTripAssignmentDetailLegacyRequest(
            1,
            "VJ-8001",
            "T-510",
            "D-02",
            "CARGA GENERAL",
            "R-100",
            "R-101",
            "CARLOS MENDOZA",
            2500m,
            "LUIS ROJAS",
            500m,
            4100m,
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(12),
            true,
            "CUIDADO FRAGIL",
            "SALIDA TEMPRANO",
            [
                new TripAssignmentSegmentInputLegacyDto(10, 1, "MTY - SLP", "CARGADO", 412.5m, true),
                new TripAssignmentSegmentInputLegacyDto(11, 2, "SLP - QRO", "VACIO", 205.0m, false)
            ],
            [
                new TripAssignmentTollBoothInputLegacyDto(101, "Caseta Matehuala", 420m, 10),
                new TripAssignmentTollBoothInputLegacyDto(102, "Caseta Palmillas", 315m, null)
            ],
            "admin"));

        upsert.IsSuccess.Should().BeTrue();
        upsert.Value!.LoadedKms.Should().Be(412.5m);
        upsert.Value.EmptyKms.Should().Be(205.0m);
        upsert.Value.TotalKms.Should().Be(617.5m);
        upsert.Value.TotalTollsCost.Should().Be(315m);
        upsert.Value.TollBooths.Should().ContainSingle(t => t.TollBoothId == 101 && !t.IsActiveInSummary);
        upsert.Value.TollBooths.Should().ContainSingle(t => t.TollBoothId == 102 && t.IsActiveInSummary);

        var sizeRes = await svc.UpsertContainerSizeLegacyAsync(new UpsertContainerSizeCatalogLegacyRequest(1, "40HC", "Contenedor 40 High Cube", true, "admin"));
        sizeRes.IsSuccess.Should().BeTrue();
        var listedSizes = await svc.ListContainerSizesLegacyAsync(1);
        listedSizes.Value!.Should().ContainSingle(x => x.SizeCode == "40HC");
    }

    [Fact]
    public async Task L801AndL803_AuxiliaryLedgerAndVoucherOrigin_ShouldComputeRunningBalanceAndFilterOrigins()
    {
        using var db = CreateDb();
        var svc = CreateTreasuryService(db);

        await svc.UpsertAuxiliaryLedgerEntryLegacyAsync(new UpsertAuxiliaryAccountingLedgerEntryLegacyRequest(
            1, "1105-001", "BANCOS NACIONALES", "POL-001", "EGRESO", "VIGENTE", "DEP. PROVEE",
            "PROVEEDOR ALFA", "REF-10", "PAGO FACTURA", DateTime.UtcNow.AddDays(-2), 1500m, 0m, null, 77, 501, "admin"));
        await svc.UpsertAuxiliaryLedgerEntryLegacyAsync(new UpsertAuxiliaryAccountingLedgerEntryLegacyRequest(
            1, "1105-001", "BANCOS NACIONALES", "POL-002", "INGRESO", "VIGENTE", "FACT. PROV",
            "PROVEEDOR ALFA", "REF-11", "ABONO NOTA", DateTime.UtcNow.AddDays(-1), 0m, 400m, 88, null, 502, "admin"));

        var report = await svc.QueryAuxiliaryLedgerDetailLegacyAsync(1, startAccount: "1105-001", endAccount: "1105-999");
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalDebits.Should().Be(1500m);
        report.Value.TotalCredits.Should().Be(400m);
        report.Value.NetBalance.Should().Be(1100m);
        report.Value.Entries[1].RunningBalance.Should().Be(1100m);

        var acctLookup = await svc.SearchAuxiliaryAccountsLegacyAsync(1, "BANCOS");
        acctLookup.Value!.Should().ContainSingle(a => a.AccountNumber == "1105-001");

        var factOrigin = await svc.UpsertVoucherOriginDetailLegacyAsync(new UpsertVoucherOriginDrilldownLegacyRequest(
            1, "FACT. PROV", 9001, null, "F-9001", "2101-01", "P-12", "TRANSPORTES NORTE",
            DateTime.UtcNow, "PROGRAMADA", "VIGENTE", DateTime.UtcNow.AddDays(5), null,
            5800m, 1800m, false, 701, 702, "admin"));
        factOrigin.IsSuccess.Should().BeTrue();
        factOrigin.Value!.BalanceAmount.Should().Be(4000m);
        factOrigin.Value.HasPdf.Should().BeTrue();
        factOrigin.Value.HasXml.Should().BeTrue();

        var invalidOrigin = await svc.QueryVoucherOriginDetailLegacyAsync(1, "OTRO_SISTEMA");
        invalidOrigin.IsFailure.Should().BeTrue();
    }
}
