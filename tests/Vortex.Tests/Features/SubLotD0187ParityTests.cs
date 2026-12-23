using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.OperationalExpenseVerification.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0187ParityTests
{
    private const int TenantA = 11;
    private const int TenantB = 22;

    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static ITenantContext CreateTenant(int companyId, string user = "AUDITOR")
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        mock.Setup(t => t.CurrentUser).Returns(user);
        return mock.Object;
    }

    private static OperationalExpenseVerificationService CreateVerificationService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IOperationalExpenseVerificationPolicy>(It.IsAny<int>()))
            .Returns(new OperationalExpenseVerificationStandardPolicy());

        return new OperationalExpenseVerificationService(
            db,
            pp.Object,
            new CreateExpenseToVerifyVoucherValidator(),
            new RegisterVerifiedExpenseReceiptValidator(),
            new UpsertCfdiAutoKeywordRuleValidator(),
            new CreateYardMovementExpenseTypeValidator(),
            new ConvertPendingBalanceToAgreementValidator());
    }

    private static OperatorTripSettlementService CreateSettlementService(VortexDbContext db, int companyId = TenantA) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId), NullLogger<OperatorTripSettlementService>.Instance);

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId = TenantA) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId), NullLogger<CorporateGovernanceService>.Instance);

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = TenantA) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            CreateTenant(companyId),
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(),
            Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(),
            Mock.Of<IValidator<UpdateCompanyRequest>>());

    private static FinancialStatementService CreateFinancialService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateFinancialStatementConfigurationCommand>>(),
            Mock.Of<IValidator<UpdateCompanyAccountingParameterCommand>>(),
            Mock.Of<IValidator<CloseAccountingPeriodCommand>>(),
            Mock.Of<IValidator<GenerateFinancialStatementReportQuery>>(),
            Mock.Of<IValidator<TransferPolicyDetailMovementCommand>>());

    [Fact]
    public async Task AbcPalabrasClaveGastosComprobadosAutomaticos_EnforcesValidationDuplicateAndTenantIsolation()
    {
        using var db = CreateDb("D0187_AutoKeywords");
        var svc = CreateVerificationService(db);

        var invalidCid = await svc.SaveAutoKeywordRuleLegacyAsync(
            new SaveAutoKeywordRuleLegacyRequest(0, null, "OTROS", "CASETA"));
        invalidCid.IsSuccess.Should().BeFalse();
        invalidCid.Error.Should().Be("Empresa requerida.");

        var emptyFields = await svc.SaveAutoKeywordRuleLegacyAsync(
            new SaveAutoKeywordRuleLegacyRequest(TenantA, null, "", "PEAJE"));
        emptyFields.IsSuccess.Should().BeFalse();
        emptyFields.Error.Should().Contain("[WARN_SET_CON]");

        var created = await svc.SaveAutoKeywordRuleLegacyAsync(
            new SaveAutoKeywordRuleLegacyRequest(TenantA, null, "REPARTO/RECOLECCION", "Maniobra Local"));
        created.IsSuccess.Should().BeTrue();
        created.Value.Data.Tipo.Should().Be("REPARTO/RECOLECCION");

        var duplicate = await svc.SaveAutoKeywordRuleLegacyAsync(
            new SaveAutoKeywordRuleLegacyRequest(TenantA, null, "OTROS", "maniobra local"));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Contain("[WARN_SET_CON]");

        var otherTenant = await svc.SaveAutoKeywordRuleLegacyAsync(
            new SaveAutoKeywordRuleLegacyRequest(TenantB, null, "OTROS", "Maniobra Local"));
        otherTenant.IsSuccess.Should().BeTrue();

        var tenantAList = await svc.ListAutoKeywordRulesLegacyAsync(TenantA);
        tenantAList.Value.Should().ContainSingle(x => x.PalabraClave == "Maniobra Local");

        var del = await svc.DeleteAutoKeywordRuleLegacyAsync(TenantA, created.Value.Data.Id, "ADMIN");
        del.IsSuccess.Should().BeTrue();

        var delAgain = await svc.DeleteAutoKeywordRuleLegacyAsync(TenantA, created.Value.Data.Id, "ADMIN");
        delAgain.IsSuccess.Should().BeFalse();
        delAgain.Error.Should().Contain("[WARN_DEL_CON]");
    }

    [Fact]
    public async Task AbcPapeleriaPendienteLiquidar_GroupsByOperatorAndUnitComputesIsoWeekAndSyncsHoldState()
    {
        using var db = CreateDb("D0187_PendingPaperwork");
        var settlement = new OperatorTripSettlement
        {
            CompanyId = TenantA,
            SettlementFolio = "LIQ-D0187-001",
            SettlementPeriodId = 1,
            OperatorId = 50,
            OperatorName = "CARLOS MENDOZA",
            TractorId = 70,
            TractorEconomicNumber = "TR-701",
            SettlementType = "NACIONAL",
            Status = "BORRADOR",
            SettlementDateUtc = new DateTime(2026, 10, 14, 12, 0, 0, DateTimeKind.Utc),
            CreatedBy = "TEST"
        };
        settlement.Lines.Add(new OperatorTripSettlementLine
        {
            CompanyId = TenantA,
            TripAssignmentOrderId = 5001,
            TripFolio = "OA-5001",
            WaybillNumber = "CP-5001",
            OriginLocation = "MONTERREY",
            DestinationLocation = "LAREDO",
            ClientName = "CLIENTE A",
            TripStartDateUtc = new DateTime(2026, 10, 12, 0, 0, 0, DateTimeKind.Utc),
            TripEndDateUtc = new DateTime(2026, 10, 13, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = "TEST"
        });
        db.OperatorTripSettlements.Add(settlement);
        await db.SaveChangesAsync();

        var svc = CreateSettlementService(db);

        var saved = await svc.SavePendingPaperworkHoldLegacyAsync(
            new SavePendingPaperworkHoldLegacyRequest(
                TenantA, null, settlement.Id, null, "OA-5001", "POD_FIRMADO", "Falta sello cliente", 1500m, false));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Origen.Should().Be("MONTERREY");
        saved.Value.Destino.Should().Be("LAREDO");
        saved.Value.Liberado.Should().Be("NO");
        saved.Value.WeekNumber.Should().Be(42);

        var board = await svc.ListPendingPaperworkLegacyAsync(
            TenantA, soloPendientes: true, referenceDate: new DateTime(2026, 10, 14));
        board.IsSuccess.Should().BeTrue();
        board.Value!.WeekNumber.Should().Be(42);
        board.Value.GrandTotalDocumentos.Should().Be(1);
        board.Value.GrandTotalImporte.Should().Be(1500m);
        board.Value.Groups.Should().ContainSingle(g => g.Operador == "CARLOS MENDOZA" && g.Unidad == "TR-701");

        var released = await svc.SavePendingPaperworkHoldLegacyAsync(
            new SavePendingPaperworkHoldLegacyRequest(
                TenantA, saved.Value.Id, null, null, "OA-5001", "POD_FIRMADO", "Entregado en patio", 1500m, true, "Recibido físico"));
        released.IsSuccess.Should().BeTrue();
        released.Value!.Liberado.Should().Be("SI");

        var pendingAfter = await svc.ListPendingPaperworkLegacyAsync(TenantA, soloPendientes: true);
        pendingAfter.Value!.GrandTotalDocumentos.Should().Be(0);

        var updatedSettlement = await db.OperatorTripSettlements.FirstAsync(s => s.Id == settlement.Id);
        updatedSettlement.HasDocumentHold.Should().BeFalse();
        updatedSettlement.PendingDocumentHoldCount.Should().Be(0);
    }

    [Fact]
    public async Task AbcPaqueteSistemaAndAbcParametrosBase_DelegatesAndEnforcesTenantCrudParity()
    {
        using var db = CreateDb("D0187_BaseAndPackages");
        var svc = CreateGovernanceService(db);

        var invalidBase = await svc.ListBaseParametersLegacyAsync(0);
        invalidBase.IsSuccess.Should().BeFalse();

        var bp1 = await svc.SaveBaseParameterLegacyAsync(
            new SaveOperatingBaseParameterLegacyRequest(
                TenantA, null, 1, "MAX_RETAIN_DAYS", "Días Máximos Retención", "7", "INT", "Tope de días en base Monterrey"));
        bp1.IsSuccess.Should().BeTrue();
        bp1.Value!.LegacyShellNote.Should().Contain("abcparametrosbase.aspx");

        var dupBp = await svc.SaveBaseParameterLegacyAsync(
            new SaveOperatingBaseParameterLegacyRequest(
                TenantA, null, 1, "MAX_RETAIN_DAYS", "Duplicado", "9"));
        dupBp.IsSuccess.Should().BeFalse();

        var pkg = await svc.SaveSystemPackageLegacyAsync(
            new SaveSystemPackageLegacyRequest(
                TenantA, null, "VJ-900", "OA-900", 10, "CLIENTE DEMO", "MTY", "GDL", "JUAN PEREZ", "ECO-12"));
        pkg.IsSuccess.Should().BeTrue();
        pkg.Value!.LegacyShellNote.Should().Contain("abcpaquetesistema.aspx");

        var tenantBPackages = await svc.ListSystemPackagesLegacyAsync(TenantB);
        tenantBPackages.Value.Should().BeEmpty();

        var delPkg = await svc.DeleteSystemPackageLegacyAsync(TenantA, pkg.Value.Id, "ADMIN");
        delPkg.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcParametroEmpresa_UpdatesCompanyProfileContactsAndValidatesX509Certificate()
    {
        using var db = CreateDb("D0187_CompanyParams");
        var company = new Company
        {
            CompanyCode = "EMP11",
            BusinessName = "TRANSPORTES PRUEBA SA DE CV",
            TradeName = "PRUEBA",
            Rfc = "TPR010101AAA",
            IsActive = true,
            CreatedBy = "TEST"
        };
        db.Companies.Add(company);
        await db.SaveChangesAsync();
        var companyId = company.Id;

        var svc = CreateFleetService(db, companyId);

        var badEmail = await svc.SaveCompanyParametersLegacyAsync(new SaveCompanyParametersLegacyRequest(
            companyId, "TRANSPORTES PRUEBA SA DE CV", "PRUEBA", "TPR010101AAA", "REP LEGAL",
            "AV INDUSTRIAL", "100", "", "CENTRO", "MONTERREY", "NUEVO LEON", "MEX", "64000", "601",
            "8180001111", "admin@empresa.test", "https://empresa.test", "correo-invalido",
            "SLOGAN", "LIQ", true, "C1", "C2", "C3", false, 16m, "1100", false, "MXN",
            Array.Empty<CompanyDepartmentContactLegacyDto>()));
        badEmail.IsSuccess.Should().BeFalse();

        var missingCompany = await svc.SaveCompanyParametersLegacyAsync(new SaveCompanyParametersLegacyRequest(
            9999, "NO EXISTE", "NO", "NEX010101AAA", "", "", "", "", "", "", "", "MEX", "64000", "601",
            "", "", "", "ok@empresa.test", "", "", false, "", "", "", false, 16m, "", false, "MXN",
            Array.Empty<CompanyDepartmentContactLegacyDto>()));
        missingCompany.IsSuccess.Should().BeFalse();
        missingCompany.Error.Should().Be("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var contacts = new List<CompanyDepartmentContactLegacyDto>
        {
            new("LEGAL", "LIC MARIO", "legal1@empresa.test", "", "8111111111", "", ""),
            new("COBRO", "CP LAURA", "cobro1@empresa.test", "", "8122222222", "", "")
        };
        var saved = await svc.SaveCompanyParametersLegacyAsync(new SaveCompanyParametersLegacyRequest(
            companyId, "TRANSPORTES ACTUALIZADA SA", "ACTUALIZADA", "TAC020202BBB", "LIC MARIO",
            "BLVD NORTE", "202", "A", "PARQUE", "APODACA", "NL", "MEX", "66600", "601",
            "8181112222", "contacto@empresa.test", "https://actualizada.test", "respaldo@empresa.test",
            "Logística Confiable", "Corte Lunes", true, "A1", "A2", "A3", true, 16m, "1105", false, "MXN",
            contacts));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be($"El registro {companyId} fue actualizado!.");
        saved.Value.Data.StampOnePesoMode.Should().BeTrue();
        saved.Value.Data.DepartmentContacts.Should().HaveCount(4);

        var missingFiles = await svc.ValidateAndSaveCompanyCertificateLegacyAsync(
            new ValidateCompanyCertificateLegacyRequest(companyId, "", "", "", ""));
        missingFiles.IsSuccess.Should().BeFalse();
        missingFiles.Error.Should().Be(
            "Debe seleccionar un archivo para poder procesar, por favor seleccione un archivo e intentelo de nuevo.");

        using var rsa = RSA.Create(2048);
        var certReq = new CertificateRequest("CN=CSD_TEST_EMPRESA", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var cert = certReq.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(365));
        var cerBase64 = Convert.ToBase64String(cert.RawData);
        var keyBase64 = Convert.ToBase64String(rsa.ExportPkcs8PrivateKey());

        var certResult = await svc.ValidateAndSaveCompanyCertificateLegacyAsync(
            new ValidateCompanyCertificateLegacyRequest(companyId, "csd.cer", cerBase64, "csd.key", keyBase64, "secret123"));
        certResult.IsSuccess.Should().BeTrue();
        certResult.Value!.IsValid.Should().BeTrue();
        certResult.Value.SerialNumber.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task AbcParametrosContablesEmpresa_RejectsInsertRequiresAccountWhenFlaggedAndUpdatesFields()
    {
        using var db = CreateDb("D0187_AccountingParams");
        var param = new CompanyAccountingParameter
        {
            CompanyId = TenantA,
            Grouping = "BANCOS",
            ParameterKey = "CTA_BANCOS",
            PossibleValues = "ACTIVO/PASIVO",
            CaptureValueAllowed = true,
            ManualCaptureAllowed = true,
            ParameterValue = "1020-01",
            RequiresAccountCode = true,
            AccountId = 10,
            AccountCode = "1020-01-001",
            AccountName = "Bancos Nacionales",
            Description = "Cuenta principal bancaria",
            Status = "ACTIVO",
            CreatedBy = "TEST"
        };
        db.CompanyAccountingParameters.Add(param);
        await db.SaveChangesAsync();

        var svc = CreateFinancialService(db);

        var insertAttempt = await svc.InsertAccountingParameterLegacyAsync(
            new SaveAccountingParameterLegacyRequest(
                TenantA, null, "BANCOS", "NUEVO", null, true, false, "X", false, null, null, null, null));
        insertAttempt.IsSuccess.Should().BeFalse();
        insertAttempt.Error.Should().Be("No implementado el insertar registros");

        var missingAcc = await svc.UpdateAccountingParameterLegacyAsync(
            TenantA,
            param.Id,
            new SaveAccountingParameterLegacyRequest(
                TenantA, param.Id, "BANCOS", "CTA_BANCOS", null, true, false, "VAL", true, null, null, null, "Req cta"));
        missingAcc.IsSuccess.Should().BeFalse();

        var updated = await svc.UpdateAccountingParameterLegacyAsync(
            TenantA,
            param.Id,
            new SaveAccountingParameterLegacyRequest(
                TenantA, param.Id, "BANCOS", "CTA_BANCOS", "MXN/USD", true, false, "1020-02", true, 25, "1020-02-001", "Bancos Dólares", "Actualizado"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.AccountCode.Should().Be("1020-02-001");
        updated.Value.ManualCaptureAllowed.Should().BeFalse();

        var crossTenant = await svc.GetAccountingParametersLegacyAsync(TenantB);
        crossTenant.Value.Should().BeEmpty();

        var deleted = await svc.DeleteAccountingParameterLegacyAsync(TenantA, param.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
    }
}
