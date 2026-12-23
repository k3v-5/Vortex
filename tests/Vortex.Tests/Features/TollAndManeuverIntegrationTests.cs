using System;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class TollAndManeuverIntegrationTests
{
    [Fact]
    public async Task CreateTollBooth_ValidRequest_PersistsInDatabase()
    {
        var (context, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        var request = new CreateTollBoothRequest(
            BoothCode: "CAS-TEST-001",
            BoothName: "Caseta Prueba Tepotzotlán",
            HighwayRoute: "México 57D",
            HighwaySegment: "Km 43",
            ConcessionaireName: "CAPUFE",
            ConcessionaireRfc: "CPU630629AB2",
            Latitude: 19.7123m,
            Longitude: -99.2145m,
            KilometerMarker: 43.0m,
            RateAxles2: 95m,
            RateAxles3: 160m,
            RateAxles5: 310m,
            RateAxles6: 350m,
            RateAxles8: 460m,
            RateAxles9: 530m,
            VatRate: 16m,
            IaveSctCode: "SCT-57D-01"
        );

        var result = await service.CreateTollBoothAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.BoothCode.Should().Be("CAS-TEST-001");
        result.Value.RateAxles5.Should().Be(310m);

        var persisted = await context.TollBooths.FirstOrDefaultAsync(b => b.BoothCode == "CAS-TEST-001");
        persisted.Should().NotBeNull();
        persisted!.BoothName.Should().Be("Caseta Prueba Tepotzotlán");
    }

    [Fact]
    public async Task CreateTollBooth_DuplicateCode_ReturnsFailure()
    {
        var (_, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        var request = new CreateTollBoothRequest(
            BoothCode: "CAS-DUP-01",
            BoothName: "Caseta Original",
            HighwayRoute: "Ruta 1",
            HighwaySegment: "Km 1",
            ConcessionaireName: "CAPUFE",
            ConcessionaireRfc: "CPU630629AB2",
            Latitude: 20m,
            Longitude: -100m,
            KilometerMarker: 1m,
            RateAxles2: 50m,
            RateAxles3: 80m,
            RateAxles5: 150m,
            RateAxles6: 180m,
            RateAxles8: 240m,
            RateAxles9: 300m,
            VatRate: 16m,
            IaveSctCode: "SCT-1"
        );

        var first = await service.CreateTollBoothAsync(request);
        first.IsSuccess.Should().BeTrue();

        var second = await service.CreateTollBoothAsync(request);
        second.IsSuccess.Should().BeFalse();
        second.Error.Should().Contain("Ya existe una caseta registrada");
    }

    [Fact]
    public async Task RegisterVehicleTollTag_ValidRequest_PersistsInDatabase()
    {
        var (context, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        var request = new RegisterVehicleTollTagRequest(
            UnitId: 10,
            EconomicNumber: "TR-10",
            TagProvider: "IAVE",
            TagCardNumber: "IMX-99001122",
            AccountNumber: "CTA-CORP-01",
            TagModality: "POSTPAGO",
            CreditLimitAmount: 30000m,
            SystemNotes: "Tag asignado para ruta norte"
        );

        var result = await service.CreateVehicleTollTagAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TagCardNumber.Should().Be("IMX-99001122");

        var persisted = await context.VehicleTollTags.FirstOrDefaultAsync(t => t.TagCardNumber == "IMX-99001122");
        persisted.Should().NotBeNull();
        persisted!.EconomicNumber.Should().Be("TR-10");
        persisted.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task RecordTollCrossing_PlannedRoute_AuditsAndPersistsCorrectly()
    {
        var (context, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        var request = new RecordTollCrossingRequest(
            VehicleTollTagId: 1,
            TagCardNumber: "IMX-01",
            UnitId: 1,
            EconomicNumber: "TR-101",
            OperatorId: 1,
            OperatorName: "Juan Pérez",
            TripAssignmentId: 1,
            TripAssignmentFolio: "ASG-2026-001",
            TollBoothId: 1,
            BoothCode: "CAS-57D",
            BoothName: "Palmillas",
            LaneNumber: "CARRIL-01",
            CrossingTimestampUtc: DateTime.UtcNow,
            BilledAxlesCount: 5,
            ExpectedAmount: 314m,
            ChargedAmount: 314m,
            PaymentMethod: "TAG_ELECTRONICO",
            AuthorizationFolio: "AUTH-8891",
            TagProvider: "IAVE",
            IsAuthorizedRoute: true
        );

        var result = await service.CreateTollCrossingAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AuditStatus.Should().Be("CONCILIADO_CONFORME");
        result.Value.VarianceAmount.Should().Be(0m);

        var count = await context.TollCrossingTransactions.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task CreateManeuverVoucher_ValidRequest_AppliesTaxesAndPersists()
    {
        var (context, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        var request = new CreateManeuverVoucherRequest(
            TripAssignmentFolio: "ASG-2026-002",
            UnitId: 2,
            EconomicNumber: "TR-102",
            OperatorId: 2,
            OperatorName: "Carlos Gómez",
            ManeuverType: "DESCARGA_EN_BODEGA",
            LocationFacilityName: "Almacén Central Laredo",
            CityAndState: "Nuevo Laredo, Tamps.",
            VendorId: 1,
            VendorName: "Maniobristas de la Frontera S.A.",
            VendorRfc: "MFR990101AB1",
            SubtotalAmount: 2000m,
            VatAmount: 320m,
            VatWithholdingAmount: 80m,
            TotalAmount: 2240m,
            BillToCustomer: true,
            CustomerInvoiceFolio: "FAC-001",
            AuthorizedBy: "Tráfico Central",
            EvidencePhotoUrl: "https://photos.com/m1.jpg",
            IntermodalContainerNumber: ""
        );

        var result = await service.CreateManeuverVoucherAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("AUTORIZADO");
        result.Value.TotalAmount.Should().Be(2240m);

        var voucher = await context.LoadingUnloadingManeuverVouchers.FirstOrDefaultAsync();
        voucher.Should().NotBeNull();
        voucher!.VatWithholdingAmount.Should().Be(80m);
    }

    [Fact]
    public async Task AuthorizeManeuverVoucher_UpdatesStatusSuccessfully()
    {
        var (context, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        var entity = new LoadingUnloadingManeuverVoucher
        {
            Id = 5,
            CompanyId = 1,
            VoucherFolio = "MAN-TEST-005",
            TripAssignmentFolio = "ASG-005",
            UnitId = 1,
            EconomicNumber = "TR-101",
            OperatorId = 1,
            OperatorName = "Juan Pérez",
            ManeuverType = "DESCARGA_EN_BODEGA",
            LocationFacilityName = "Bodega Test",
            CityAndState = "CDMX",
            VendorRfc = "RFC123456789",
            VendorName = "Maniobras Test",
            SubtotalAmount = 5000m,
            VatAmount = 800m,
            VatWithholdingAmount = 200m,
            TotalAmount = 5600m,
            Status = "REQUIERE_DOBLE_AUTORIZACION"
        };
        await context.LoadingUnloadingManeuverVouchers.AddAsync(entity);
        await context.SaveChangesAsync();

        var result = await service.AuthorizeManeuverVoucherAsync(5);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("AUTORIZADO");

        var updated = await context.LoadingUnloadingManeuverVouchers.FindAsync(5);
        updated!.Status.Should().Be("AUTORIZADO");
    }

    [Fact]
    public async Task RunTollInvoiceReconciliation_CrossingsInRange_MatchesExpectedAmount()
    {
        var (context, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        var now = DateTime.UtcNow;

        context.TollCrossingTransactions.AddRange(
            new TollCrossingTransaction
            {
                CompanyId = 1,
                TransactionFolio = "CRX-01",
                TagProvider = "IAVE",
                CrossingTimestampUtc = now.AddDays(-5),
                ExpectedAmount = 300m,
                ChargedAmount = 300m,
                TagCardNumber = "IMX-01",
                EconomicNumber = "TR-101",
                BoothCode = "CAS-01",
                BoothName = "Caseta 1"
            },
            new TollCrossingTransaction
            {
                CompanyId = 1,
                TransactionFolio = "CRX-02",
                TagProvider = "IAVE",
                CrossingTimestampUtc = now.AddDays(-2),
                ExpectedAmount = 250m,
                ChargedAmount = 250m,
                TagCardNumber = "IMX-01",
                EconomicNumber = "TR-101",
                BoothCode = "CAS-02",
                BoothName = "Caseta 2"
            }
        );
        await context.SaveChangesAsync();

        var request = new RunTollInvoiceReconciliationRequest(
            TagProvider: "IAVE",
            SupplierInvoiceFolio: "CFDI-CAPUFE-01",
            SupplierInvoiceUuid: "B8A3F412-C890-4A56-B123-998877665544",
            InvoiceDateUtc: now,
            PeriodStartDateUtc: now.AddDays(-10),
            PeriodEndDateUtc: now,
            TotalInvoiceAmount: 550m,
            ResolutionNotes: "Conciliación de 2 cruces"
        );

        var result = await service.ProcessTollInvoiceReconciliationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCrossingsCount.Should().Be(2);
        result.Value.TotalExpectedAmount.Should().Be(550m);
        result.Value.DiscrepancyAmount.Should().Be(0m);
        result.Value.Status.Should().Be("CONCILIADO_CONFORME");
    }

    [Fact]
    public async Task GetTollAndManeuverSummary_ReturnsCorrectAggregatedKpis()
    {
        var (context, service, _) = TollAndManeuverTestHelper.CreateTestEnvironment();

        context.TollBooths.Add(new TollBooth
        {
            CompanyId = 1,
            BoothCode = "CAS-K1",
            BoothName = "Caseta K1",
            Status = "ACTIVO"
        });

        context.VehicleTollTags.Add(new VehicleTollTag
        {
            CompanyId = 1,
            TagCardNumber = "TAG-K1",
            EconomicNumber = "TR-101",
            Status = "ACTIVO"
        });

        context.TollCrossingTransactions.Add(new TollCrossingTransaction
        {
            CompanyId = 1,
            TransactionFolio = "CRX-K1",
            ChargedAmount = 350m,
            CrossingTimestampUtc = DateTime.UtcNow,
            TagCardNumber = "TAG-K1",
            EconomicNumber = "TR-101",
            BoothCode = "CAS-K1",
            BoothName = "Caseta K1",
            AuditStatus = "CONCILIADO_CONFORME"
        });

        await context.SaveChangesAsync();

        var result = await service.GetTollAndManeuverSummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.ActiveTollBoothsCount.Should().Be(1);
        result.Value.ActiveTagsCount.Should().Be(1);
        result.Value.MonthlyCrossingsCount.Should().Be(1);
        result.Value.MonthlyTollExpenseAmount.Should().Be(350m);
    }
}
