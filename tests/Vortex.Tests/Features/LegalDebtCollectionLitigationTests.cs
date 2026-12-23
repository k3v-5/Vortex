using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class LegalDebtCollectionLitigationTests : LegalDebtCollectionTestBase
{
    [Fact]
    public void TenantPolicy_E1_AllowsQuitaUpTo10Percent_AndStandardMoratoriumRate()
    {
        var policy = new DefaultLegalDebtCollectionPolicy();

        policy.CompanyId.Should().Be(1);
        policy.OverdueDaysToLegalThreshold.Should().Be(90);
        policy.DefaultMonthlyMoratoriumInterestRate.Should().Be(3.0m);
        policy.MaxDiscountQuitaPercentage.Should().Be(10.0m);
        policy.MaxInstallmentsMonthsAllowed.Should().Be(12);
        policy.RequiresPromissoryNotesBacking.Should().BeTrue();
        policy.CryptoSealPrefix.Should().Be("VTX-LEGAL-LITIGATION-STD");

        policy.CanAuthorizeQuita(100_000m, 5_000m).Should().BeTrue();
        policy.CanAuthorizeQuita(100_000m, 10_000m).Should().BeTrue();
        policy.CanAuthorizeQuita(100_000m, 12_000m).Should().BeFalse();

        var interest = policy.CalculateMoratoriumInterest(100_000m, 60);
        interest.Should().Be(6_000.00m);
    }

    [Fact]
    public void TenantPolicy_E2_Ctpat_StrictZeroQuita_AndHigherMoratoriumRate()
    {
        var policy = new StrictProfileLegalDebtCollectionPolicy();

        policy.CompanyId.Should().Be(2);
        policy.OverdueDaysToLegalThreshold.Should().Be(60);
        policy.DefaultMonthlyMoratoriumInterestRate.Should().Be(4.5m);
        policy.MaxDiscountQuitaPercentage.Should().Be(0.0m);
        policy.MaxInstallmentsMonthsAllowed.Should().Be(6);
        policy.RequiresPromissoryNotesBacking.Should().BeTrue();
        policy.CryptoSealPrefix.Should().Be("VTX-LEGAL-LITIGATION-SPEC");

        policy.CanAuthorizeQuita(100_000m, 1_000m).Should().BeFalse();
        policy.CanAuthorizeQuita(100_000m, 0m).Should().BeTrue();

        var interest = policy.CalculateMoratoriumInterest(100_000m, 30);
        interest.Should().Be(4_500.00m);
    }

    [Fact]
    public async Task CreateLitigationCaseAsync_GeneratesFolio_AndComputesMoratoriumInterest()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateLitigationCaseRequest(
            CustomerId: 501,
            CustomerName: "Logística del Norte S.A. de C.V.",
            CustomerRfc: "LNO950412AB1",
            LawFirmOrAttorneyName: "Bufete Jurídico Mercantil y Asociados S.C.",
            CourtJurisdiction: "Juzgado 3o de Distrito en Materia Mercantil de la CDMX",
            DocketNumber: "EXP-MERC-458/2026",
            TotalDebtClaimedMxn: 250_000m,
            InterestRateMoratoriaMonthlyPercentage: 3.0m,
            FilingDateUtc: DateTime.UtcNow,
            LegalStrategyNotes: "Demanda radicada por pagarés y facturas insolutas.",
            InvoicesToAttach: null
        );

        var result = await service.CreateLitigationCaseAsync(companyId: 1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.CaseFolio.Should().StartWith("DEM-");
        result.Value.Status.Should().Be("ACTIVE");
        result.Value.LitigationStage.Should().Be("FiledInCourt");
        result.Value.TotalDebtClaimedMxn.Should().Be(250_000m);
        result.Value.InterestRateMoratoriaMonthlyPercentage.Should().Be(3.0m);
        result.Value.AccumulatedMoratoriumInterestMxn.Should().Be(22_500.00m);
        result.Value.DigitalSignatureSha256.Should().NotBeNullOrEmpty();

        var dbCase = await context.CommercialLitigationCases.FirstOrDefaultAsync(c => c.Id == result.Value.Id);
        dbCase.Should().NotBeNull();
        dbCase!.CustomerId.Should().Be(501);
    }

    [Fact]
    public async Task UpdateLitigationStageAsync_UpdatesStage_AndTransitionsStatus()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createReq = new CreateLitigationCaseRequest(
            CustomerId: 502,
            CustomerName: "Distribuciones Rápidas S.A.",
            CustomerRfc: "DRA080101XYZ",
            LawFirmOrAttorneyName: "Legal Transport SC",
            CourtJurisdiction: "Juzgado 1o Civil de Cuautitlán",
            DocketNumber: "JUZ-CIV-1024/2026",
            TotalDebtClaimedMxn: 120_000m,
            InterestRateMoratoriaMonthlyPercentage: 3.0m,
            FilingDateUtc: DateTime.UtcNow,
            LegalStrategyNotes: "Emplazamiento en proceso.",
            InvoicesToAttach: null
        );
        var createResult = await service.CreateLitigationCaseAsync(1, createReq);
        createResult.IsSuccess.Should().BeTrue();
        int caseId = createResult.Value.Id;

        var updateReq = new UpdateLitigationStageRequest(
            NewStage: "SentenceAwarded",
            ActionNotes: "Sentencia condenatoria de primera instancia dictada a favor.",
            ActionDateUtc: DateTime.UtcNow
        );
        var updateResult = await service.UpdateLitigationStageAsync(caseId, updateReq);

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.LitigationStage.Should().Be("SentenceAwarded");
        updateResult.Value.Status.Should().Be("ACTIVE");

        var settlementReq = new UpdateLitigationStageRequest(
            NewStage: "JudicialSettlement",
            ActionNotes: "Convenio transaccional ratificado judicialmente.",
            ActionDateUtc: DateTime.UtcNow
        );
        var settlementResult = await service.UpdateLitigationStageAsync(caseId, settlementReq);
        settlementResult.IsSuccess.Should().BeTrue();
        settlementResult.Value.LitigationStage.Should().Be("JudicialSettlement");
    }

    [Fact]
    public async Task AttachInvoicesToLitigationAsync_AddsInvoices_AndRecalculatesTotals()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createResult = await service.CreateLitigationCaseAsync(1, new CreateLitigationCaseRequest(
            CustomerId: 601,
            CustomerName: "Comercializadora Bajío SA",
            CustomerRfc: "CBA120304MN1",
            LawFirmOrAttorneyName: "Despacho León",
            CourtJurisdiction: "Juzgado 2o Mercantil León",
            DocketNumber: "EXP-77/2026",
            TotalDebtClaimedMxn: 100_000m,
            InterestRateMoratoriaMonthlyPercentage: 3.0m,
            FilingDateUtc: DateTime.UtcNow,
            LegalStrategyNotes: "Flete no liquidado",
            InvoicesToAttach: null
        ));
        int caseId = createResult.Value.Id;

        var invoices = new List<AttachInvoiceItemDto>
        {
            new AttachInvoiceItemDto(1021, "FAC", "1021", Guid.NewGuid().ToString(), DateTime.UtcNow.AddDays(-90), DateTime.UtcNow.AddDays(-60), 45_000m, 45_000m, 90),
            new AttachInvoiceItemDto(1022, "FAC", "1022", Guid.NewGuid().ToString(), DateTime.UtcNow.AddDays(-75), DateTime.UtcNow.AddDays(-45), 60_000m, 60_000m, 75)
        };

        var attachResult = await service.AttachInvoicesToLitigationAsync(caseId, invoices);

        attachResult.IsSuccess.Should().BeTrue();
        attachResult.Value.InvoicesCount.Should().Be(2);
        attachResult.Value.TotalDebtClaimedMxn.Should().Be(105_000m);
    }

    [Fact]
    public async Task RegisterPrecautionaryEmbargoAsync_And_ReleasePrecautionaryEmbargoAsync()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var caseResult = await service.CreateLitigationCaseAsync(1, new CreateLitigationCaseRequest(
            CustomerId: 701,
            CustomerName: "Transportes Integrados de Carga SA",
            CustomerRfc: "TIC990909AA1",
            LawFirmOrAttorneyName: "Abogados GDL",
            CourtJurisdiction: "Juzgado 5o Mercantil Guadalajara",
            DocketNumber: "EXP-991/2026",
            TotalDebtClaimedMxn: 400_000m,
            InterestRateMoratoriaMonthlyPercentage: 3.0m,
            FilingDateUtc: DateTime.UtcNow,
            LegalStrategyNotes: "Medida cautelar solicitada",
            InvoicesToAttach: null
        ));
        int caseId = caseResult.Value.Id;

        var embargoReq = new RegisterPrecautionandoEmbargoRequestWrapper(
            AssetType: "BANK_ACCOUNT",
            AssetDescription: "Aseguramiento de cuenta de cheques BBVA Bancomer Clabe 012180001234567890",
            EstimatedAssetValueMxn: 450_000m,
            EmbargoDateUtc: DateTime.UtcNow,
            OfficialActuatorName: "Lic. Roberto Silva",
            DepositaryTrusteeName: "Lic. Sofía Ramos",
            CourtOrderFolio: "OFICIO-JUZ5-EMB-102/2026"
        );
        var embargoResult = await service.CreatePrecautionaryEmbargoAsync(caseId, embargoReq.ToRequest());

        embargoResult.IsSuccess.Should().BeTrue();
        embargoResult.Value.EmbargoFolio.Should().StartWith("EMB-");
        embargoResult.Value.Status.Should().Be("SECURED");
        embargoResult.Value.AssetType.Should().Be("BANK_ACCOUNT");
        embargoResult.Value.EstimatedAssetValueMxn.Should().Be(450_000m);
        int embargoId = embargoResult.Value.Id;

        var releaseReq = new ReleasePrecautionaryEmbargoRequest(
            ReleaseCourtOrderFolio: "OFICIO-LEVANTA-305/2026",
            JustificationReason: "Liquidación y pago total en consignación",
            ReleaseDateUtc: DateTime.UtcNow
        );
        var releaseResult = await service.ReleasePrecautionaryEmbargoAsync(embargoId, releaseReq);

        releaseResult.IsSuccess.Should().BeTrue();
        releaseResult.Value.Status.Should().Be("RELEASED");
        releaseResult.Value.ReleaseCourtOrderFolio.Should().Be("OFICIO-LEVANTA-305/2026");
        releaseResult.Value.ReleasedDateUtc.Should().NotBeNull();
    }
}
