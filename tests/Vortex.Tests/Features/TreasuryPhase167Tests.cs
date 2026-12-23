using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class TreasuryPhase167Tests
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly TreasuryReconciliationService _service;

    public TreasuryPhase167Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TreasuryDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 0);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTreasuryReconciliationPolicy>();
        services.AddTransient<StrictProfileTreasuryReconciliationPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new TreasuryReconciliationService(_context, _policyProvider, NullLogger<TreasuryReconciliationService>.Instance);
    }

    [Fact]
    public async Task CreateBankAccount_ValidData_ShouldSucceed()
    {
        var req = new CreateCorporateBankAccountRequest(
            AccountNumber: "0123456789",
            ClabeNumber: "012180001234567890",
            BankKey: "BBVA",
            BankName: "BBVA México",
            BranchName: "Sucursal Monterrey Centro",
            Currency: "MXN",
            AccountType: BankAccountType.OperativaConcentradora,
            InitialBalance: 50000.00m,
            AccountingLedgerCode: "1102-001-001",
            SatBankCode: "012",
            RequiresDualAuthorization: true
        );

        var result = await _service.CreateBankAccountAsync(companyId: 1, req);

        result.IsSuccess.Should().BeTrue();
        result.Value.AccountNumber.Should().Be("0123456789");
        result.Value.CurrentBalance.Should().Be(50000.00m);
    }

    [Fact]
    public async Task CreateBankAccount_DuplicateAccountNumber_ShouldFail()
    {
        var req = new CreateCorporateBankAccountRequest(
            AccountNumber: "9998887770",
            ClabeNumber: "072180009998887770",
            BankKey: "BANORTE",
            BankName: "Banorte",
            BranchName: "Sucursal San Pedro",
            Currency: "MXN",
            AccountType: BankAccountType.DispersionNomina,
            InitialBalance: 10000.00m,
            AccountingLedgerCode: "1102-002-001",
            SatBankCode: "072",
            RequiresDualAuthorization: false
        );

        var res1 = await _service.CreateBankAccountAsync(companyId: 1, req);
        res1.IsSuccess.Should().BeTrue();

        var res2 = await _service.CreateBankAccountAsync(companyId: 1, req);
        res2.IsFailure.Should().BeTrue();
        res2.Error.Should().Contain("Ya existe una cuenta bancaria registrada");
    }

    [Fact]
    public async Task TransferBetweenAccounts_AboveThreshold_WithoutDualAuth_ShouldFail()
    {

        var source = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "1111111111", "012180001111111111", "BBVA", "BBVA", "Sucursal A", "MXN",
            BankAccountType.OperativaConcentradora, 300000.00m, "1102-001", "012", true));

        var dest = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "2222222222", "012180002222222222", "BBVA", "BBVA", "Sucursal B", "MXN",
            BankAccountType.DispersionNomina, 5000.00m, "1102-002", "012", false));

        var transferReq = new TransferBetweenAccountsRequest(
            SourceAccountId: source.Value.Id,
            DestinationAccountId: dest.Value.Id,
            Amount: 150000.00m,
            Currency: "MXN",
            Concept: "Fondeo para dispersión nómina",
            ReferenceNumber: "TRASP-001",
            AuthorizerSignature1: null,
            AuthorizerSignature2: null
        );

        var result = await _service.TransferBetweenAccountsAsync(companyId: 1, transferReq);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("requiere doble autorización gerencial obligatoria");
    }

    [Fact]
    public async Task TransferBetweenAccounts_AboveThreshold_WithDualAuth_ShouldSucceedAndDeductBalance()
    {
        var source = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "3333333333", "012180003333333333", "BBVA", "BBVA", "Sucursal C", "MXN",
            BankAccountType.OperativaConcentradora, 500000.00m, "1102-001", "012", true));

        var dest = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "4444444444", "012180004444444444", "BBVA", "BBVA", "Sucursal D", "MXN",
            BankAccountType.DispersionNomina, 10000.00m, "1102-002", "012", false));

        var transferReq = new TransferBetweenAccountsRequest(
            SourceAccountId: source.Value.Id,
            DestinationAccountId: dest.Value.Id,
            Amount: 200000.00m,
            Currency: "MXN",
            Concept: "Traspaso autorizado con doble token",
            ReferenceNumber: "TRASP-002",
            AuthorizerSignature1: "TOKEN_CFO_839201",
            AuthorizerSignature2: "TOKEN_TREASURER_920194"
        );

        var result = await _service.TransferBetweenAccountsAsync(companyId: 1, transferReq);

        result.IsSuccess.Should().BeTrue();

        var accounts = await _service.GetBankAccountsAsync(companyId: 1);
        var sourceAcc = accounts.Value.First(a => a.Id == source.Value.Id);
        var destAcc = accounts.Value.First(a => a.Id == dest.Value.Id);

        sourceAcc.CurrentBalance.Should().Be(300000.00m);
        destAcc.CurrentBalance.Should().Be(210000.00m);
    }

    [Fact]
    public async Task TransferBetweenAccounts_InsufficientFunds_ShouldFail()
    {
        var source = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "5555555555", "012180005555555555", "BBVA", "BBVA", "Sucursal E", "MXN",
            BankAccountType.OperativaConcentradora, 5000.00m, "1102-001", "012", false));

        var dest = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "6666666666", "012180006666666666", "BBVA", "BBVA", "Sucursal F", "MXN",
            BankAccountType.DispersionNomina, 1000.00m, "1102-002", "012", false));

        var transferReq = new TransferBetweenAccountsRequest(
            SourceAccountId: source.Value.Id,
            DestinationAccountId: dest.Value.Id,
            Amount: 15000.00m,
            Currency: "MXN",
            Concept: "Traspaso mayor a fondos",
            ReferenceNumber: "TRASP-ERR",
            AuthorizerSignature1: null,
            AuthorizerSignature2: null
        );

        var result = await _service.TransferBetweenAccountsAsync(companyId: 1, transferReq);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Saldo insuficiente");
    }

    [Fact]
    public async Task ReconciliationBatch_WithinTolerance_ShouldAutoApproveOrReconcile()
    {

        var account = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "7777777777", "012180007777777777", "BBVA", "BBVA", "Sucursal G", "MXN",
            BankAccountType.OperativaConcentradora, 100000.00m, "1102-001", "012", false));

        var batchReq = new CreateReconciliationBatchRequest(
            CorporateBankAccountId: account.Value.Id,
            FiscalYear: 2026,
            MonthNumber: 10,
            CutoffDate: new DateTime(2026, 10, 31),
            BankStatementClosingBalance: 100003.00m,
            BookLedgerClosingBalance: 100000.00m,
            InTransitDepositsTotal: 0.00m,
            OutstandingChecksAndChargesTotal: 0.00m,
            ReconciliationNotes: "Diferencia de $3.00 por ajuste de centavos"
        );

        var result = await _service.CreateReconciliationBatchAsync(companyId: 1, batchReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.NetReconciliationDifference.Should().Be(3.00m);
        result.Value.Status.Should().Be(BankReconciliationStatus.Conciliado.ToString());
        result.Value.IsApproved.Should().BeTrue();
    }

    [Fact]
    public async Task ReconciliationBatch_ExceedingTolerance_ShouldFailApproval()
    {

        var account = await _service.CreateBankAccountAsync(2, new CreateCorporateBankAccountRequest(
            "8888888888", "012180008888888888", "BBVA", "BBVA", "Sucursal H", "MXN",
            BankAccountType.OperativaConcentradora, 200000.00m, "1102-001", "012", false));

        var batchReq = new CreateReconciliationBatchRequest(
            CorporateBankAccountId: account.Value.Id,
            FiscalYear: 2026,
            MonthNumber: 10,
            CutoffDate: new DateTime(2026, 10, 31),
            BankStatementClosingBalance: 200050.00m,
            BookLedgerClosingBalance: 200000.00m,
            InTransitDepositsTotal: 0.00m,
            OutstandingChecksAndChargesTotal: 0.00m,
            ReconciliationNotes: "Diferencia de $50 no conciliada"
        );

        var batch = await _service.CreateReconciliationBatchAsync(companyId: 2, batchReq);
        batch.IsSuccess.Should().BeTrue();
        batch.Value.Status.Should().Be(BankReconciliationStatus.CerradoConDiferencias.ToString());

        var approveReq = new ApproveReconciliationBatchRequest(
            BatchId: batch.Value.Id,
            ApprovedBy: "GERENTE_CONTRALORIA",
            ApproverNotes: "Intento de forzar aprobación"
        );

        var approveRes = await _service.ApproveReconciliationBatchAsync(companyId: 2, approveReq);
        approveRes.IsFailure.Should().BeTrue();
        approveRes.Error.Should().Contain("supera la tolerancia corporativa permitida");
    }

    [Fact]
    public async Task WorkerDisability_WhenPolicyRequiresEvidence_MissingEvidence_ShouldFail()
    {

        var req = new RegisterWorkerDisabilityRequest(
            CertificateFolioImss: "IMSS-RT-2026-001",
            EmployeeId: 101,
            EmployeeNumber: "OP-101",
            EmployeeName: "Juan Pérez García",
            Nss: "12345678901",
            RiskBranch: DisabilityRiskBranchType.RiesgoTrabajoAccidente,
            CertificateStatus: DisabilityCertificateStatus.Inicial,
            StartDate: new DateTime(2026, 10, 1),
            EndDate: new DateTime(2026, 10, 5),
            DaysAuthorized: 5,
            SubsidyPercentage: 100.00m,
            BaseDailySalary: 650.00m,
            DiagnosisCodeCie10: "S82.1",
            DiagnosisDescription: "Fractura de la extremidad proximal de la tibia",
            MedicalUnitClinicNumber: "UMF-28",
            AttendingPhysicianName: "Dra. Carmen Salinas",
            EvidenceDocumentUrl: null,
            EvidenceSha256: null,
            IsSubsidizedByCompanyDirectly: false
        );

        var result = await _service.CreateWorkerDisabilityAsync(companyId: 2, req);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("exige certificado médico IMSS digitalizado y hash Integridad");
    }

    [Fact]
    public async Task WorkerDisability_WithEvidence_ShouldCalculateSubsidyCorrectly()
    {
        var req = new RegisterWorkerDisabilityRequest(
            CertificateFolioImss: "IMSS-EG-2026-002",
            EmployeeId: 102,
            EmployeeNumber: "OP-102",
            EmployeeName: "Roberto Gómez Bolaños",
            Nss: "98765432109",
            RiskBranch: DisabilityRiskBranchType.EnfermedadGeneral,
            CertificateStatus: DisabilityCertificateStatus.Inicial,
            StartDate: new DateTime(2026, 10, 10),
            EndDate: new DateTime(2026, 10, 16),
            DaysAuthorized: 7,
            SubsidyPercentage: 60.00m,
            BaseDailySalary: 500.00m,
            DiagnosisCodeCie10: "J06.9",
            DiagnosisDescription: "Infección respiratoria aguda de vías aéreas superiores",
            MedicalUnitClinicNumber: "HGZ-33",
            AttendingPhysicianName: "Dr. Ramón Valdés",
            EvidenceDocumentUrl: "https://vortex.storage/evidence/imss-eg-002.pdf",
            EvidenceSha256: "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
            IsSubsidizedByCompanyDirectly: false
        );

        var result = await _service.CreateWorkerDisabilityAsync(companyId: 2, req);

        result.IsSuccess.Should().BeTrue();

        result.Value.TotalEstimatedSubsidyAmount.Should().Be(2100.00m);
        result.Value.HasDigitalEvidenceAttached.Should().BeTrue();
    }

    [Fact]
    public async Task TreasuryLayout_ShouldGenerateValidSha256Hash()
    {
        var account = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "9999999999", "012180009999999999", "BANORTE", "Banorte", "Sucursal Corporativa", "MXN",
            BankAccountType.DispersionNomina, 800000.00m, "1102-002", "072", true));

        var mov1 = await _service.CreateBankMovementAsync(1, new RegisterBankMovementRequest(
            account.Value.Id, DateTime.UtcNow, BankMovementType.TransferenciaSpeiEgreso, 25000.00m,
            "MXN", 1.0m, "SPEI-001", "Proveedor Diésel SA", "PDS900101XYZ", "Pago combustible", null, null));

        var mov2 = await _service.CreateBankMovementAsync(1, new RegisterBankMovementRequest(
            account.Value.Id, DateTime.UtcNow, BankMovementType.TransferenciaSpeiEgreso, 15000.00m,
            "MXN", 1.0m, "SPEI-002", "Refacciones del Norte", "RDN850202ABC", "Pago refacciones", null, null));

        var layoutReq = new GenerateTreasuryDispersalLayoutRequest(
            CorporateBankAccountId: account.Value.Id,
            BankDestinationProtocol: "BANORTE_PAYW",
            ExecutionDate: DateTime.UtcNow.Date,
            MovementIds: new List<int> { mov1.Value.Id, mov2.Value.Id }
        );

        var layoutResult = await _service.GenerateTreasuryLayoutAsync(companyId: 1, layoutReq);

        layoutResult.IsSuccess.Should().BeTrue();
        layoutResult.Value.TotalTransactionsCount.Should().Be(2);
        layoutResult.Value.TotalBatchAmount.Should().Be(40000.00m);
        layoutResult.Value.PayloadSha256Hash.Should().NotBeNullOrWhiteSpace();
        layoutResult.Value.PayloadSha256Hash.Length.Should().Be(64);
    }

    [Fact]
    public async Task ResolveSpeiReturn_PolicyInvestigationRequirement_ShouldBeEnforced()
    {
        var account = await _service.CreateBankAccountAsync(1, new CreateCorporateBankAccountRequest(
            "1010101010", "012180001010101010", "SANTANDER", "Santander", "Sucursal Financiera", "MXN",
            BankAccountType.OperativaConcentradora, 50000.00m, "1102-001", "014", false));

        var mov = await _service.CreateBankMovementAsync(1, new RegisterBankMovementRequest(
            account.Value.Id, DateTime.UtcNow, BankMovementType.TransferenciaSpeiEgreso, 20000.00m,
            "MXN", 1.0m, "SPEI-DEV-001", "Cliente Rechazado", "CR900101XYZ", "Pago que fue devuelto", null, null));

        var reqMissingFolio = new ResolveSpeiReturnRequest(
            MovementId: mov.Value.Id,
            InvestigationFolio: "",
            ResolutionNotes: "Devolución rechazada por cuenta inexistente"
        );

        var failResult = await _service.ResolveSpeiReturnAsync(1, reqMissingFolio);
        failResult.IsFailure.Should().BeTrue();
        failResult.Error.Should().Contain("exige un folio formal de investigación");

        var reqWithFolio = new ResolveSpeiReturnRequest(
            MovementId: mov.Value.Id,
            InvestigationFolio: "INV-SPEI-2026-999",
            ResolutionNotes: "Aclaración formal aceptada por banco destino"
        );

        var successResult = await _service.ResolveSpeiReturnAsync(1, reqWithFolio);
        successResult.IsSuccess.Should().BeTrue();
        successResult.Value.Description.Should().Contain("INV-SPEI-2026-999");
    }

    private class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
