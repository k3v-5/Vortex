using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Features.ProfitSharing.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class ProfitSharingPhase127Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly ProfitSharingDefaultPolicy _defaultPolicy;
    private readonly ProfitSharingStrictPolicy _strictPolicy;

    public ProfitSharingPhase127Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"ProfitSharing_TestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _defaultPolicy = new ProfitSharingDefaultPolicy();
        _strictPolicy = new ProfitSharingStrictPolicy();

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IProfitSharingPolicy>(1)).Returns(_defaultPolicy);
        _policyProviderMock.Setup(p => p.GetPolicy<IProfitSharingPolicy>(2)).Returns(_strictPolicy);
    }

    [Fact]
    public void Policy_StandardDefault_CalculatesLegalPtuCap_SelectingMostFavorableAmount()
    {

        var dailyWage = 600m;
        var avg3Years = 48000m;
        var cap = _defaultPolicy.CalculateLegalPtuCap(dailyWage, avg3Years);

        cap.Should().Be(54000m);

        var higherAvg = 65000m;
        var capHigher = _defaultPolicy.CalculateLegalPtuCap(dailyWage, higherAvg);

        capHigher.Should().Be(65000m);
    }

    [Fact]
    public void Policy_CalculatesTaxExemption_CappedAt15Umas()
    {
        var umaValue = 108.57m;
        var maxExemptLimit = 15m * umaValue; 

        var grossPtuHigh = 25000m;
        var exemptionHigh = _defaultPolicy.CalculateTaxExemption(grossPtuHigh, umaValue);
        exemptionHigh.Should().Be(maxExemptLimit);

        var grossPtuLow = 1200m;
        var exemptionLow = _defaultPolicy.CalculateTaxExemption(grossPtuLow, umaValue);
        exemptionLow.Should().Be(1200m);
    }

    [Fact]
    public async Task Service_CalculatePtuPreview_ComputesAccurateBreakdown()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var request = new CalculatePtuPreviewRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            TotalPtuPoolToDistribute: 1000000m,
            TotalDaysWorkedAllEmployees: 36500m,
            TotalSalariesEarnedAllEmployees: 25000000m,
            EmployeeId: 101,
            DailyWage: 500m,
            DaysWorked: 360m,
            SalariesEarned: 180000m,
            ThreeYearsAveragePtu: 12000m,
            UmaValue: 108.57m
        );

        var result = await service.CalculatePtuPreviewAsync(request);

        result.IsSuccess.Should().BeTrue();
        var preview = result.Value!;

        preview.PtuByDays.Should().BeGreaterThan(0m);
        preview.PtuBySalaries.Should().BeGreaterThan(0m);
        preview.RawPtuAmount.Should().Be(preview.PtuByDays + preview.PtuBySalaries);

        preview.AppliedCap.Should().Be(45000m);
        preview.ExemptAmount.Should().Be(15m * 108.57m);
        preview.TaxableAmount.Should().Be(preview.GrossPayable - preview.ExemptAmount);
        preview.NetToPay.Should().Be(preview.GrossPayable - preview.EstimatedIncomeTax);
    }

    [Fact]
    public async Task Service_GetDashboardKpis_SeedsDataAndReturnsValidAggregates()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var result = await service.GetDashboardKpisAsync(1, 2026);

        result.IsSuccess.Should().BeTrue();
        var kpis = result.Value!;

        kpis.TotalEmployeesCalculated.Should().BeGreaterThan(0);
        kpis.TotalGrossPtuDistributed.Should().BeGreaterThan(0m);
        kpis.TotalPtuExemptAmount.Should().BeGreaterThan(0m);
        kpis.TotalNetPtuDispersed.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task Service_CreateReceipt_PersistsWithCalculatedFolioAndItems()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var request = new CreateProfitSharingReceiptRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            EmployeeId: 501,
            EmployeeNumber: "OP-9999",
            EmployeeFullName: "Francisco Villa Gomez",
            DepartmentName: "Operaciones Foráneas",
            JobPosition: "Operador Transfer B1",
            HireDate: new DateTime(2022, 1, 10),
            DailyWage: 650m,
            DaysWorkedInYear: 350m,
            SalariesEarnedInYear: 227500m,
            ThreeYearsAveragePtu: 18000m,
            PtuByDaysFactor: 0.05m,
            PtuBySalariesFactor: 0.08m,
            UmaValue: 108.57m
        );

        var result = await service.CreateReceiptAsync(request);

        result.IsSuccess.Should().BeTrue();
        var receipt = result.Value!;

        receipt.EmployeeNumber.Should().Be("OP-9999");
        receipt.FolioNumber.Should().StartWith("PTU-2026-");
        receipt.Status.Should().Be("CALCULATED");
        receipt.Items.Should().HaveCount(3); 
    }

    [Fact]
    public async Task Service_AuthorizeReceipt_SoxPolicy_RequiresMixedCommissionAct()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var createRequest = new CreateProfitSharingReceiptRequest(
            CompanyId: 2,
            FiscalYear: 2026,
            EmployeeId: 601,
            EmployeeNumber: "OP-Control Interno-01",
            EmployeeFullName: "Guillermo Del Toro",
            DepartmentName: "Operaciones Especializadas",
            JobPosition: "Operador HazMat",
            HireDate: new DateTime(2020, 5, 1),
            DailyWage: 800m,
            DaysWorkedInYear: 360m,
            SalariesEarnedInYear: 288000m,
            ThreeYearsAveragePtu: 25000m,
            PtuByDaysFactor: 0.05m,
            PtuBySalariesFactor: 0.08m,
            UmaValue: 108.57m
        );
        var created = await service.CreateReceiptAsync(createRequest);

        var failAuth = await service.AuthorizeReceiptAsync(new AuthorizePtuReceiptRequest(
            ReceiptId: created.Value!.Id,
            AuthorizedBy: "AUDITOR_SOX",
            Notes: "Aprobación regular",
            MixedCommissionActFolio: null
        ));

        failAuth.IsSuccess.Should().BeFalse();
        failAuth.Error.Should().Contain("Comisión Mixta");

        var okAuth = await service.AuthorizeReceiptAsync(new AuthorizePtuReceiptRequest(
            ReceiptId: created.Value!.Id,
            AuthorizedBy: "AUDITOR_SOX",
            Notes: "Aprobación formal con acta firmada",
            MixedCommissionActFolio: "ACTA-CM-PTU-2026-001"
        ));

        okAuth.IsSuccess.Should().BeTrue();
        okAuth.Value!.Status.Should().Be("AUTHORIZED");
        okAuth.Value.AuthorizationTokenHmac.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Service_EditReceiptConcept_AdjustsAmountsAndRecalculatesNet()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var receipts = await service.GetReceiptsAsync(1, 2026, status: "CALCULATED");
        var receipt = receipts.Value!.First();
        var initialNet = receipt.NetPtuToPay;

        var editRequest = new EditPtuConceptRequest(
            ReceiptId: receipt.Id,
            ConceptCode: "DED_PRESTAMO_SINDICAL",
            ConceptDescription: "Descuento extraordinario préstamo sindical",
            ItemType: "DEDUCTION",
            Amount: 1500m,
            AdjustmentReason: "Convenio formal firmado por trabajador y sindicato"
        );

        var result = await service.EditReceiptConceptAsync(editRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value!.NetPtuToPay.Should().Be(initialNet - 1500m);
    }

    [Fact]
    public async Task Service_RegisterMarbete_GeneratesSha256FingerprintAndLinksReceipt()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var request = new RegisterMarbeteCaptureRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            EmployeeId: 103,
            EmployeeNumber: "MC-2015",
            EmployeeFullName: "Carlos Eduardo Lopez Peña",
            AmountPaid: 16500.00m,
            PaymentMethod: "CHECK",
            PhysicalReceiptBatchCode: "LOTE-TALLER-PTU-2026",
            BoxArchiveLocation: "ARCHIVERO-4-GAVETA-A",
            SignedByWitness: "Lic. Andrea Morales - RH",
            Notes: "Recibió cheque número 45892 de Banorte y firmó marbete"
        );

        var result = await service.CreateMarbeteAsync(request);

        result.IsSuccess.Should().BeTrue();
        var marbete = result.Value!;

        marbete.MarbeteFolio.Should().StartWith("MAR-PTU-2026-");
        marbete.DigitalFingerprintSha256.Should().NotBeNullOrEmpty();
        marbete.IsSigned.Should().BeTrue();

        var receipt = await service.GetReceiptByIdAsync(3); 
        if (receipt.IsSuccess)
        {
            receipt.Value!.HasSignedPhysicalReceipt.Should().BeTrue();
            receipt.Value.MarbeteFolio.Should().Be(marbete.MarbeteFolio);
        }
    }

    [Fact]
    public async Task Service_PostProvisionMonthlyBatch_CalculatesAndAccumulatesEntries()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var request = new PostProvisionMonthlyBatchRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            Month: 4,
            PostedBy: "JEFE_CONTABILIDAD"
        );

        var result = await service.PostProvisionMonthlyBatchAsync(request);

        result.IsSuccess.Should().BeTrue();
        var entries = result.Value!;

        entries.Should().NotBeEmpty();
        entries.All(e => e.Month == 4).Should().BeTrue();
        entries.All(e => e.Status == "POSTED").Should().BeTrue();
        entries.All(e => e.ProvisionAmountCalculated > 0m).Should().BeTrue();
    }

    [Fact]
    public async Task Service_DispersePtuTreasuryLayout_GeneratesValidFileAndHmacToken()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var request = new DispersePtuTreasuryLayoutRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            BankCode: "BBVA",
            DispersedBy: "TESORERO_CORPORATIVO"
        );

        var result = await service.DispersePtuTreasuryLayoutAsync(request);

        result.IsSuccess.Should().BeTrue();
        var layout = result.Value!;

        layout.BankCode.Should().Be("BBVA");
        layout.LayoutFolio.Should().StartWith("SPEI-PTU-2026-");
        layout.TotalReceiptsDispersed.Should().BeGreaterThan(0);
        layout.TotalAmountDispersed.Should().BeGreaterThan(0m);
        layout.FileContentBase64.Should().NotBeNullOrEmpty();
        layout.HmacToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Service_StampFiscalReceipt_GeneratesSatUuidAndCertificate()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var receipts = await service.GetReceiptsAsync(1, 2026, status: "DISPERSED");
        var receipt = receipts.Value!.First();

        var stampResult = await service.StampFiscalReceiptAsync(receipt.Id);

        stampResult.IsSuccess.Should().BeTrue();
        var stamped = stampResult.Value!;

        stamped.Status.Should().Be("STAMPED");
        stamped.FiscalUuid.Should().NotBeNullOrEmpty();
        stamped.StampedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Service_CancelReceipt_TransitionsStatusWithReason()
    {
        var service = new ProfitSharingService(_dbContext, _policyProviderMock.Object);

        var receipts = await service.GetReceiptsAsync(1, 2026);
        var receipt = receipts.Value!.First(r => r.Status != "STAMPED");

        var cancelResult = await service.CancelReceiptAsync(receipt.Id, "RH_DIRECTOR", "Duplicidad en plantilla salarial");

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value!.Status.Should().Be("CANCELLED");
        cancelResult.Value.SubStatus.Should().Contain("Duplicidad");
    }
}
