using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;

namespace Vortex.Tests.Features;

public class LegalDebtCollectionAgreementTests : LegalDebtCollectionTestBase
{
    [Fact]
    public async Task CreateDebtAgreementAsync_RejectsQuitaExceedingPolicyLimit()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var reqExceedingQuitaE2 = new CreateRestructuredDebtAgreementRequest(
            LitigationCaseId: null,
            CustomerId: 801,
            CustomerName: "Operadora Seguridad México SA",
            AgreementType: "Extrajudicial",
            OriginalTotalDebtMxn: 200_000m,
            AgreedDiscountQuitaMxn: 10_000m,
            InstallmentsCount: 6,
            PaymentFrequency: "Monthly",
            FirstDueDateUtc: DateTime.UtcNow.AddDays(15),
            IsPromissoryNoteBacked: true,
            CourtAgreementFolio: string.Empty
        );

        var resultE2 = await service.CreateDebtAgreementAsync(companyId: 2, reqExceedingQuitaE2);

        resultE2.IsSuccess.Should().BeFalse();
        resultE2.Error.Should().Contain("quita");

        var reqValidE1 = new CreateRestructuredDebtAgreementRequest(
            LitigationCaseId: null,
            CustomerId: 802,
            CustomerName: "Comercializadora Nacional SA",
            AgreementType: "Judicial",
            OriginalTotalDebtMxn: 200_000m,
            AgreedDiscountQuitaMxn: 10_000m,
            InstallmentsCount: 6,
            PaymentFrequency: "Monthly",
            FirstDueDateUtc: DateTime.UtcNow.AddDays(15),
            IsPromissoryNoteBacked: true,
            CourtAgreementFolio: "CONV-RATIF-JUZ1"
        );

        var resultE1 = await service.CreateDebtAgreementAsync(companyId: 1, reqValidE1);

        resultE1.IsSuccess.Should().BeTrue();
        resultE1.Value.NetRestructuredDebtMxn.Should().Be(190_000m);
        resultE1.Value.AgreedDiscountQuitaMxn.Should().Be(10_000m);
        resultE1.Value.InstallmentsCount.Should().Be(6);
        resultE1.Value.Status.Should().Be("ACTIVE");
    }

    [Fact]
    public async Task RestructuredAgreement_Lifecycle_PayInstallment_AndSuspend()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createReq = new CreateRestructuredDebtAgreementRequest(
            LitigationCaseId: null,
            CustomerId: 901,
            CustomerName: "Cargas del Pacífico SA",
            AgreementType: "Extrajudicial",
            OriginalTotalDebtMxn: 60_000m,
            AgreedDiscountQuitaMxn: 0m,
            InstallmentsCount: 3,
            PaymentFrequency: "Monthly",
            FirstDueDateUtc: DateTime.UtcNow.AddDays(30),
            IsPromissoryNoteBacked: true,
            CourtAgreementFolio: "RATIF-JUZ3-CONV-55/2026"
        );
        var createRes = await service.CreateDebtAgreementAsync(1, createReq);
        createRes.IsSuccess.Should().BeTrue();
        int agreementId = createRes.Value.Id;

        var installmentsPaged = await service.GetAgreementInstallmentsAsync(agreementId, 1, 10);
        installmentsPaged.Items.Count.Should().Be(3);
        var firstInstallment = installmentsPaged.Items.First();
        firstInstallment.Status.Should().Be("PENDING");
        firstInstallment.TotalInstallmentAmountMxn.Should().Be(20_000m);

        var payReq = new RecordPromissoryNotePaymentRequest(
            InstallmentId: firstInstallment.Id,
            PaidAmountMxn: 20_000m,
            PaymentDateUtc: DateTime.UtcNow,
            BankDepositReference: "DEP-SPEI-BBVA-8819230"
        );
        var payRes = await service.CreateInstallmentPaymentAsync(payReq);
        payRes.IsSuccess.Should().BeTrue();
        payRes.Value.Status.Should().Be("PAID");
        payRes.Value.PaidAmountMxn.Should().Be(20_000m);

        var suspendReq = new SuspendAgreementRequest(
            SuspensionReason: "Incumplimiento de cuota 2. Deudor no depositó.",
            SuspensionDateUtc: DateTime.UtcNow
        );
        var suspendRes = await service.SuspendDebtAgreementAsync(agreementId, suspendReq);
        suspendRes.IsSuccess.Should().BeTrue();
        suspendRes.Value.Status.Should().Be("SUSPENDED");
        suspendRes.Value.SuspensionReason.Should().Be("Incumplimiento de cuota 2. Deudor no depositó.");
    }

    [Fact]
    public async Task AuthorizeDebtWriteOffAsync_FiscalDeduction_Art27FraccXV_GeneratesDigitalSeal()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var writeOffReq = new AuthorizeDebtWriteOffRequest(
            CustomerId: 999,
            CustomerName: "Industrias Quebradas S.A. de C.V.",
            InvoiceId: 5541,
            InvoiceFolio: "FAC-9921",
            OutstandingAmountMxn: 85_000m,
            UncollectibleReason: "ART_27_FRACC_XV_LISR_INSOLVENCIA_NOTORIA",
            TaxDeductionApproved: true,
            AccountingJournalEntryFolio: "POL-QUEB-20260401",
            AuthorizedByUser: "C.P. Fernando Maza (Auditor Fiscal)",
            Notes: "Quiebra declarada en concurso mercantil sin activos residuales."
        );

        var result = await service.AuthorizeDebtWriteOffAsync(companyId: 1, writeOffReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.WriteOffFolio.Should().StartWith("WRT-");
        result.Value.Status.Should().Be("WRITTEN_OFF");
        result.Value.UncollectibleReason.Should().Be("ART_27_FRACC_XV_LISR_INSOLVENCIA_NOTORIA");
        result.Value.TaxDeductionApproved.Should().BeTrue();
        result.Value.DigitalSealSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetKpisAsync_CalculatesAggregatesCorrectly()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        await service.CreateLitigationCaseAsync(1, new CreateLitigationCaseRequest(
            CustomerId: 101,
            CustomerName: "Empresa Alfa",
            CustomerRfc: "EAL101010AA1",
            LawFirmOrAttorneyName: "Firma A",
            CourtJurisdiction: "Juzgado 1",
            DocketNumber: "EXP-101",
            TotalDebtClaimedMxn: 100_000m,
            InterestRateMoratoriaMonthlyPercentage: 3.0m,
            FilingDateUtc: DateTime.UtcNow,
            LegalStrategyNotes: "Case 1",
            InvoicesToAttach: null
        ));

        await service.CreateLitigationCaseAsync(1, new CreateLitigationCaseRequest(
            CustomerId: 102,
            CustomerName: "Empresa Beta",
            CustomerRfc: "EBE202020BB2",
            LawFirmOrAttorneyName: "Firma B",
            CourtJurisdiction: "Juzgado 2",
            DocketNumber: "EXP-102",
            TotalDebtClaimedMxn: 200_000m,
            InterestRateMoratoriaMonthlyPercentage: 3.0m,
            FilingDateUtc: DateTime.UtcNow,
            LegalStrategyNotes: "Case 2",
            InvoicesToAttach: null
        ));

        var agrRes = await service.CreateDebtAgreementAsync(1, new CreateRestructuredDebtAgreementRequest(
            LitigationCaseId: null,
            CustomerId: 103,
            CustomerName: "Empresa Gamma",
            AgreementType: "Judicial",
            OriginalTotalDebtMxn: 50_000m,
            AgreedDiscountQuitaMxn: 5_000m,
            InstallmentsCount: 2,
            PaymentFrequency: "Monthly",
            FirstDueDateUtc: DateTime.UtcNow.AddDays(10),
            IsPromissoryNoteBacked: true,
            CourtAgreementFolio: "JUZ-10"
        ));
        var agrDetail = await service.GetDebtAgreementByIdAsync(agrRes.Value.Id);
        var inst = await service.GetAgreementInstallmentsAsync(agrRes.Value.Id, 1, 10);
        var firstInst = inst.Items.First();
        await service.CreateInstallmentPaymentAsync(new RecordPromissoryNotePaymentRequest(
            InstallmentId: firstInst.Id,
            PaidAmountMxn: 22_500m,
            PaymentDateUtc: DateTime.UtcNow,
            BankDepositReference: "REF-111"
        ));

        await service.AuthorizeDebtWriteOffAsync(1, new AuthorizeDebtWriteOffRequest(
            CustomerId: 104,
            CustomerName: "Empresa Delta",
            InvoiceId: 9001,
            InvoiceFolio: "FAC-9001",
            OutstandingAmountMxn: 30_000m,
            UncollectibleReason: "ART_27_FRACC_XV_LISR_INSOLVENCIA_NOTORIA",
            TaxDeductionApproved: true,
            AccountingJournalEntryFolio: "FOL-99",
            AuthorizedByUser: "Auditor",
            Notes: "Incobrable"
        ));

        var kpiResult = await service.GetKpisAsync(1);

        kpiResult.IsSuccess.Should().BeTrue();
        var kpis = kpiResult.Value;
        kpis.ActiveLitigationCasesCount.Should().Be(2);
        kpis.TotalDebtInLitigationMxn.Should().Be(300_000m);
        kpis.ActiveDebtAgreementsCount.Should().Be(1);
        kpis.TotalRecoveredLitigationAmountMxn.Should().Be(22_500m);
        kpis.TotalWrittenOffAmountMxn.Should().Be(30_000m);
    }
}
