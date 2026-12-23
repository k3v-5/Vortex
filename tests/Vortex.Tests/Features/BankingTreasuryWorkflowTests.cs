using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;

namespace Vortex.Tests.Features;

public class BankingTreasuryWorkflowTests : BankingTreasuryTestBase
{
    [Fact]
    public async Task ImportBankStatementAsync_ValidStatement_CreatesBatchAndItemsWithChecksum()
    {
        var items = new List<StatementRawItemDto>
        {
            new(
                OperationDateUtc: DateTime.UtcNow.AddDays(-1),
                ValueDateUtc: DateTime.UtcNow.AddDays(-1),
                BankReference: "REF-00129",
                SpeiTrackingKey: "SPEI-COMB-88912",
                MovementType: "CARGO",
                Concept: "Pago liquidación combustible flete",
                CounterpartyName: "Combustibles del Norte SA",
                CounterpartyRfc: "CNO980214AA1",
                Amount: 45_000.00m,
                RunningBalance: 1_455_000.00m
            ),
            new(
                OperationDateUtc: DateTime.UtcNow.AddDays(-1),
                ValueDateUtc: DateTime.UtcNow.AddDays(-1),
                BankReference: "REF-00130",
                SpeiTrackingKey: "SPEI-CLI-99881",
                MovementType: "ABONO",
                Concept: "Cobranza Factura F-9901",
                CounterpartyName: "Logística Internacional SA",
                CounterpartyRfc: "LIN010320BB2",
                Amount: 120_000.00m,
                RunningBalance: 1_575_000.00m
            )
        };

        var request = new ImportBankStatementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            PeriodYear: 2026,
            PeriodMonth: 10,
            CutoffDateUtc: DateTime.UtcNow,
            SourceFileName: "EXTRACTO_BBVA_202610.txt",
            FileFormat: "TXT_BBVA",
            StatementOpeningBalance: 1_500_000.00m,
            StatementClosingBalance: 1_575_000.00m,
            Items: items
        );

        var result = await _service.ImportBankStatementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalItemsCount.Should().Be(2);
        result.Value.TotalDebitsAmount.Should().Be(45_000.00m);
        result.Value.TotalCreditsAmount.Should().Be(120_000.00m);
        result.Value.BatchFolio.Should().StartWith("BATCH-BBVA México-202610-");

        var savedItems = await _dbContext.BankStatementItems
            .Where(i => i.BankReconciliationRecordId == result.Value.Id)
            .ToListAsync();
        savedItems.Count.Should().Be(2);
    }

    [Fact]
    public async Task AutoReconcileStatementAsync_ExactSpeiMatch_ReconcilesMovement()
    {
        var items = new List<StatementRawItemDto>
        {
            new(
                OperationDateUtc: DateTime.UtcNow.AddDays(-1),
                ValueDateUtc: DateTime.UtcNow.AddDays(-1),
                BankReference: "SPEI-COMB-88912",
                SpeiTrackingKey: "SPEI-COMB-88912",
                MovementType: "CARGO",
                Concept: "Pago liquidación combustible flete",
                CounterpartyName: "Combustibles del Norte SA",
                CounterpartyRfc: "CNO980214AA1",
                Amount: 45_000.00m,
                RunningBalance: 1_455_000.00m
            )
        };

        var importReq = new ImportBankStatementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            PeriodYear: 2026,
            PeriodMonth: 10,
            CutoffDateUtc: DateTime.UtcNow,
            SourceFileName: "EXTRACTO_SPEI_MATCH.txt",
            FileFormat: "TXT_BBVA",
            StatementOpeningBalance: 1_500_000.00m,
            StatementClosingBalance: 1_455_000.00m,
            Items: items
        );

        var importResult = await _service.ImportBankStatementAsync(importReq);
        importResult.IsSuccess.Should().BeTrue();

        var reconcileReq = new AutoReconcileStatementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            StatementBatchId: importResult.Value!.Id
        );

        var autoResult = await _service.AutoReconcileStatementAsync(reconcileReq);

        autoResult.IsSuccess.Should().BeTrue();
        autoResult.Value.Should().NotBeNull();
        autoResult.Value!.SuccessfullyMatchedCount.Should().Be(1);
        autoResult.Value.RemainingUnmatchedCount.Should().Be(0);
        autoResult.Value.ReconciledTotalAmount.Should().Be(45_000.00m);

        var mov = await _dbContext.BankMovements.FindAsync(101);
        mov!.Status.Should().Be("CONCILIADO");
    }

    [Fact]
    public async Task AutoReconcileStatementAsync_AmountAndDateWindowMatch_ReconcilesMovement()
    {
        var items = new List<StatementRawItemDto>
        {
            new(
                OperationDateUtc: DateTime.UtcNow.AddDays(-1),
                ValueDateUtc: DateTime.UtcNow.AddDays(-1),
                BankReference: "AUT-REF-998822",
                SpeiTrackingKey: "NO-SPEI-MATCH",
                MovementType: "ABONO",
                Concept: "Depósito cliente transferencia banco",
                CounterpartyName: "Logística Internacional SA",
                CounterpartyRfc: "LIN010320BB2",
                Amount: 120_000.00m,
                RunningBalance: 1_620_000.00m
            )
        };

        var importReq = new ImportBankStatementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            PeriodYear: 2026,
            PeriodMonth: 10,
            CutoffDateUtc: DateTime.UtcNow,
            SourceFileName: "EXTRACTO_HEURISTIC_MATCH.txt",
            FileFormat: "CSV",
            StatementOpeningBalance: 1_500_000.00m,
            StatementClosingBalance: 1_620_000.00m,
            Items: items
        );

        var importResult = await _service.ImportBankStatementAsync(importReq);
        importResult.IsSuccess.Should().BeTrue();

        var reconcileReq = new AutoReconcileStatementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            StatementBatchId: importResult.Value!.Id
        );

        var autoResult = await _service.AutoReconcileStatementAsync(reconcileReq);

        autoResult.IsSuccess.Should().BeTrue();
        autoResult.Value.Should().NotBeNull();
        autoResult.Value!.SuccessfullyMatchedCount.Should().Be(1);
        autoResult.Value.ReconciledTotalAmount.Should().Be(120_000.00m);

        var mov = await _dbContext.BankMovements.FindAsync(102);
        mov!.Status.Should().Be("CONCILIADO");
    }

    [Fact]
    public async Task RegisterBeneficiaryAccountAsync_ValidClabeAndRfc_SavesSuccessfully()
    {
        var request = new RegisterBankBeneficiaryAccountRequest(
            CompanyId: 1,
            BeneficiaryId: 8821,
            BeneficiaryType: "PROVEEDOR",
            BeneficiaryName: "Refacciones Diesel del Bajío SA de CV",
            BeneficiaryRfc: "RDB140520AA1",
            InstitutionCodeSat: "012",
            InstitutionName: "BBVA México",
            AccountNumber: "0123456789",
            Clabe18Digits: "012180001234567899",
            Currency: "MXN",
            BranchOffice: "Sucursal Central Monterrey",
            AccountAlias: "BBVA Pagos Refacciones",
            ContactEmail: "cobranza@refaccionesbajio.com",
            ContactPhone: "8181928374",
            Notes: "Proveedor prioritario de filtros y aceites"
        );

        var result = await _service.CreateBeneficiaryAccountAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.BeneficiaryName.Should().Be("Refacciones Diesel del Bajío SA de CV");
        result.Value.Clabe18Digits.Should().Be("012180001234567899");
        result.Value.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterBeneficiaryAccountAsync_InvalidClabeChecksum_ReturnsFailure()
    {
        var request = new RegisterBankBeneficiaryAccountRequest(
            CompanyId: 1,
            BeneficiaryId: 8822,
            BeneficiaryType: "PROVEEDOR",
            BeneficiaryName: "Llantas y Vulcanizados SA",
            BeneficiaryRfc: "LVU081010BB2",
            InstitutionCodeSat: "012",
            InstitutionName: "BBVA México",
            AccountNumber: "0123456789",
            Clabe18Digits: "012180001234567895",
            Currency: "MXN",
            BranchOffice: string.Empty,
            AccountAlias: string.Empty,
            ContactEmail: string.Empty,
            ContactPhone: string.Empty,
            Notes: string.Empty
        );

        var result = await _service.CreateBeneficiaryAccountAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("dígito de control de la CLABE");
    }

    [Fact]
    public async Task RegisterBeneficiaryAccountAsync_E2StrictBankCodeMismatch_ReturnsFailure()
    {
        var request = new RegisterBankBeneficiaryAccountRequest(
            CompanyId: 2,
            BeneficiaryId: 9931,
            BeneficiaryType: "PROVEEDOR",
            BeneficiaryName: "Transportes Fronterizos Seguridad",
            BeneficiaryRfc: "TFR120301CC3",
            InstitutionCodeSat: "014",
            InstitutionName: "Santander México",
            AccountNumber: "0123456789",
            Clabe18Digits: "012180001234567899",
            Currency: "MXN",
            BranchOffice: string.Empty,
            AccountAlias: string.Empty,
            ContactEmail: string.Empty,
            ContactPhone: string.Empty,
            Notes: string.Empty
        );

        var result = await _service.CreateBeneficiaryAccountAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no coinciden con la clave SAT");
    }

    [Fact]
    public async Task GenerateDisbursementLayoutAsync_ValidRequest_CreatesFormattedPayload()
    {
        var request = new GenerateDisbursementLayoutRequest(
            CompanyId: 1,
            SourceBankAccountId: 1,
            BankFormatCode: "BBVA_LAYOUT_PAGOS",
            TargetPurpose: "DISPERSION_PROVEEDORES",
            ExecutionDateUtc: DateTime.UtcNow,
            BeneficiaryAccountIds: new List<int> { 1, 2 },
            OperationAmounts: new List<decimal> { 25_000.00m, 35_000.00m },
            ConceptReferences: new List<string> { "FAC-A-102", "FAC-B-205" }
        );

        var result = await _service.GenerateDisbursementLayoutAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalOperationsCount.Should().Be(2);
        result.Value.TotalAmount.Should().Be(60_000.00m);
        result.Value.Status.Should().Be("GENERADO");
        result.Value.BankAckTrackingFolio.Should().StartWith("ACK-BBVA México-");

        var layout = await _dbContext.BankDisbursementLayouts.FindAsync(result.Value.Id);
        layout.Should().NotBeNull();
        layout!.GeneratedFilePayload.Should().Contain("HDR|");
        layout.GeneratedFilePayload.Should().Contain("DET|0001|BEN-1|25000.00|FAC-A-102|03");
        layout.GeneratedFilePayload.Should().Contain("TRL|2|60000.00");
    }

    [Fact]
    public async Task CloseConciliationAsync_BalancedSquare_GeneratesSha256DigitalSealAndCloses()
    {
        var request = new CloseBankConciliationRequest(
            CompanyId: 1,
            BankAccountId: 1,
            PeriodCode: "2026-10",
            StatementClosingBalance: 1_000_000.00m,
            BookClosingBalance: 1_040_000.00m,
            DepositsInTransit: 50_000.00m,
            OutstandingChecksInTransit: 10_000.00m,
            ClosedByUsername: "auditor_tesoreria",
            AuditComments: "Conciliación mensual cerrada exitosamente con corte bancario a fin de mes."
        );

        var result = await _service.CloseConciliationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.IsBalancedSquare.Should().BeTrue();
        result.Value.VarianceAmount.Should().Be(0.00m);
        result.Value.AdjustedStatementBalance.Should().Be(1_040_000.00m);
        result.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.DigitalSealSha256.Length.Should().Be(64);
    }

    [Fact]
    public async Task CloseConciliationAsync_UnbalancedExceedsTolerance_ReturnsFailureInE2()
    {
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(2);

        var request = new CloseBankConciliationRequest(
            CompanyId: 2,
            BankAccountId: 3,
            PeriodCode: "2026-10",
            StatementClosingBalance: 500_000.00m,
            BookClosingBalance: 500_005.00m,
            DepositsInTransit: 0.00m,
            OutstandingChecksInTransit: 0.00m,
            ClosedByUsername: "auditor_e2",
            AuditComments: "Diferencia no conciliada"
        );

        var result = await _service.CloseConciliationAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("diferencias monetarias ($5.00 MXN)");
    }
}
