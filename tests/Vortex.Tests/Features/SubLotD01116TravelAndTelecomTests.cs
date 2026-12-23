using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Telecom.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01116TravelAndTelecomTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        db.Companies.AddRange(
            new Company(CompanyOne, "Transportes Vortex Norte SA", "Vortex Norte", "TVN010101AAA", "TVN"),
            new Company(CompanyTwo, "Transportes Vortex Sur SA", "Vortex Sur", "TVS020202BBB", "TVS"));
        db.SaveChanges();
        return db;
    }

    private static TravelExpenseService CreateTravelService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<ITravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultTravelExpensePolicy());
        return new(
            db,
            policyMock.Object,
            tenantMock.Object,
            new CreateTravelExpenseAdvanceRequestValidator(),
            new AuthorizeTravelExpenseAdvanceRequestValidator(),
            new CreateTravelExpenseDisbursementRequestValidator(),
            new RegisterTravelExpenseVoucherRequestValidator(),
            new VerifyVoucherOperationalRequestValidator(),
            new VerifyVoucherAccountingRequestValidator());
    }

    private static TreasuryReconciliationService CreateTreasuryService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<TreasuryReconciliationService>.Instance);

    private static TelecomMobileDeviceService CreateTelecomService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<ITelecomAndMobileDevicePolicy>(It.IsAny<int>()))
            .Returns(new DefaultTelecomAndMobileDevicePolicy());

        return new(
            db,
            tenantMock.Object,
            policyMock.Object,
            new CreateOrUpdateTelecomAccountValidator(),
            new CreateOrUpdateTelecomDataPlanValidator(),
            new CreateOrUpdateTelecomMobileDeviceValidator(),
            new CreateOrUpdateTelecomSimCardValidator(),
            new AssignTelecomTerminalValidator(),
            new ReturnTelecomTerminalValidator(),
            new ConfigureTelecomMobileAppAccessValidator());
    }

    [Fact]
    public async Task L578_AbcViaticosGastos_ShouldEnforceCapsBooleansAccountingMutualExclusionAndUsageDeleteGuard()
    {
        await using var db = CreateDb("D01116_ConceptosViaticos");
        var service = CreateTravelService(db);

        var invalidNoAcct = await service.SaveExpenseConceptLegacyAsync(new SaveTravelExpenseConceptLegacyRequest(
            null, CompanyOne, "Concepto Invalido", 500m, 400m, true, false, false, true, false,
            RelateToOperatorAccountingAccount: false, AccountingAccountId: null, AccountingAccountCode: null, AccountingAccountName: null));
        invalidNoAcct.IsSuccess.Should().BeFalse();

        var lodging = await service.SaveExpenseConceptLegacyAsync(new SaveTravelExpenseConceptLegacyRequest(
            null, CompanyOne, "Hospedaje Ruta", 1200.50m, 850.25m, true, true, true, false, true,
            RelateToOperatorAccountingAccount: false, AccountingAccountId: 501, AccountingAccountCode: "5100-02", AccountingAccountName: "Hospedaje Operadores"));
        lodging.IsSuccess.Should().BeTrue();
        lodging.Value!.TopeInter.Should().Be(1200.50m);
        lodging.Value.TopeTransCar.Should().Be(850.25m);
        lodging.Value.AccountingAccountCode.Should().Be("5100-02");

        var duplicate = await service.SaveExpenseConceptLegacyAsync(new SaveTravelExpenseConceptLegacyRequest(
            null, CompanyOne, "HOSPEDAJE RUTA", 100m, 100m, true, false, false, false, true, true, null, null, null));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("CONFLICT");

        var toll = await service.SaveExpenseConceptLegacyAsync(new SaveTravelExpenseConceptLegacyRequest(
            null, CompanyOne, "Caseta Autopista", 400m, 450m, true, true, false, true, false,
            RelateToOperatorAccountingAccount: true, AccountingAccountId: 999, AccountingAccountCode: "9999-00", AccountingAccountName: "Ignorar"));
        toll.IsSuccess.Should().BeTrue();
        toll.Value!.AccountingAccountId.Should().BeNull();
        toll.Value.AccountingAccountCode.Should().BeEmpty();

        var pettyOnly = await service.ListExpenseConceptsLegacyAsync(CompanyOne, onlyPettyCash: true);
        pettyOnly.Value!.Should().ContainSingle(c => c.Id == lodging.Value.Id);

        (await service.GetExpenseConceptByIdLegacyAsync(CompanyTwo, lodging.Value.Id)).ErrorCode.Should().Be("NOT_FOUND");
        (await service.DeleteExpenseConceptLegacyAsync(CompanyOne, toll.Value.Id, "admin")).IsSuccess.Should().BeTrue();

        var adv = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            201, "OP-201", "Mario Luna", "TR-10", string.Empty, "ASIG-201", "MTY", "GDL", 2, 2000m,
            DateTime.UtcNow, DateTime.UtcNow.AddDays(2), "Ruta", ""));
        await service.AuthorizeAdvanceAsync(adv.Value!.Id, new AuthorizeTravelExpenseAdvanceRequest(2000m, "jefe", null, ""));
        await service.DisburseAdvanceAsync(adv.Value.Id, new CreateTravelExpenseDisbursementRequest(
            DisbursementMethod.SpeiTransfer, "BBVA", "0123", 2000m, "REF-201", "tesorero", ""));

        var voucherRes = await service.CreateExpenseVoucherAsync(adv.Value.Id, new RegisterTravelExpenseVoucherRequest(
            "HOSP", "Hospedaje Ruta", TravelExpenseCategory.AlimentosHospedaje, ExpenseDocumentType.CfdiFactura,
            "H-01", "HOT010101AAA", "Hotel Norte", DateTime.UtcNow, 1000m, 160m, 1160m, true, null,
            "11111111-2222-3333-4444-555555555555", "", null));
        voucherRes.IsSuccess.Should().BeTrue();

        var blockedDel = await service.DeleteExpenseConceptLegacyAsync(CompanyOne, lodging.Value.Id, "admin");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task L579_AbcViaticosTesoreriaLayOut_ShouldStageGenerateNotifyDeleteUnpaidAndSummarizePolicies()
    {
        await using var db = CreateDb("D01116_ViaticosLayout");
        var travelSvc = CreateTravelService(db);
        var treasurySvc = CreateTreasuryService(db);

        var bank = new BankAccount
        {
            CompanyId = CompanyOne,
            BankName = "BBVA",
            AccountNumber = "0199887766",
            Clabe = "012180001998877661",
            Currency = "MXN",
            Alias = "BBVA VIATICOS",
            IsActive = true
        };
        db.BankAccounts.Add(bank);
        await db.SaveChangesAsync();

        var sameTpl = new TreasuryLayoutTemplate
        {
            CompanyId = CompanyOne,
            BankId = bank.Id,
            BankCode = "012",
            BankName = "BBVA",
            LayoutName = "BBVA VIATICOS H2H",
            TreasuryType = "VIATICOS",
            IsSameBank = true,
            FileExtension = "txt",
            FieldDelimiter = "|",
            IncludeHeader = true,
            IncludeSummary = true
        };
        var interTpl = new TreasuryLayoutTemplate
        {
            CompanyId = CompanyOne,
            BankId = bank.Id,
            BankCode = "012",
            BankName = "BBVA",
            LayoutName = "BBVA VIATICOS SPEI",
            TreasuryType = "VIATICOS",
            IsSameBank = false,
            FileExtension = "txt",
            FieldDelimiter = "|",
            IncludeHeader = true,
            IncludeSummary = true
        };
        db.TreasuryLayoutTemplates.AddRange(sameTpl, interTpl);
        await db.SaveChangesAsync();

        db.BankAccountTreasuryLayoutLinks.AddRange(
            new BankAccountTreasuryLayoutLink { CompanyId = CompanyOne, BankAccountId = bank.Id, LayoutType = "MISMO_BANCO", LayoutId = sameTpl.Id, Status = "ACTIVO" },
            new BankAccountTreasuryLayoutLink { CompanyId = CompanyOne, BankAccountId = bank.Id, LayoutType = "INTERBANCARIO", LayoutId = interTpl.Id, Status = "ACTIVO" });
        db.BankAccountTreasuryProfiles.Add(new BankAccountTreasuryProfile
        {
            CompanyId = CompanyOne,
            BankAccountId = bank.Id,
            BankCatalogId = bank.Id,
            ShowPettyCash = true,
            ShowAdvancesAndExpenses = true,
            CheckFormatId = 1,
            PolicyGenerationMode = 1,
            SkipClientDepositPolicy = false,
            Status = "ACTIVO"
        });
        db.UserLegacyAccountProfiles.Add(new UserLegacyAccountProfile
        {
            CompanyId = CompanyOne,
            UserId = 801,
            Username = "op.viaticos",
            FullName = "Pedro Soto",
            Email = "pedro.soto@vortex-logistics.com",
            RelatedEmployeeId = 301
        });
        await db.SaveChangesAsync();

        var adv1 = await travelSvc.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            301, "OP-301", "Pedro Soto", "TR-301", string.Empty, "ASIG-301", "MTY", "SLW", 1, 1850.25m,
            DateTime.UtcNow, DateTime.UtcNow.AddDays(1), "Viaje 1", ""));
        var adv2 = await travelSvc.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            302, "OP-302", "Raul Diaz", "TR-302", string.Empty, "ASIG-302", "MTY", "QRO", 1, 950.00m,
            DateTime.UtcNow, DateTime.UtcNow.AddDays(1), "Viaje 2", ""));

        var staged1 = await treasurySvc.StageViaticosDepositFromAdvanceLegacyAsync(new StageViaticosDepositFromAdvanceRequest(
            CompanyOne, adv1.Value!.Id, bank.Id, bank.Id, "BBVA", "0155667788", null, null, null, "tesorero"));
        staged1.IsSuccess.Should().BeTrue();
        staged1.Value!.Amount.Should().Be(1850.25m);

        var dupStage = await treasurySvc.StageViaticosDepositFromAdvanceLegacyAsync(new StageViaticosDepositFromAdvanceRequest(
            CompanyOne, adv1.Value.Id, bank.Id, bank.Id, "BBVA", "0155667788", null, null, null, "tesorero"));
        dupStage.ErrorCode.Should().Be("CONFLICT");

        var staged2 = await treasurySvc.StageViaticosDepositFromAdvanceLegacyAsync(new StageViaticosDepositFromAdvanceRequest(
            CompanyOne, adv2.Value!.Id, bank.Id, 14, "SANTANDER", null, "014180009988776655", null, null, "tesorero"));
        (await treasurySvc.DeleteUnpaidViaticoDepositLegacyAsync(CompanyOne, staged2.Value!.Id, "tesorero")).IsSuccess.Should().BeTrue();

        var pending = await treasurySvc.GetViaticosTreasurySelectionLegacyAsync(CompanyOne, status: "SOLICITADO");
        pending.Value!.Should().ContainSingle(i => i.Id == staged1.Value.Id);

        var batchRes = await treasurySvc.GenerateViaticosTreasuryLayoutBatchLegacyAsync(new GenerateViaticosLayoutBatchLegacyRequest(
            CompanyOne, bank.Id, new[] { staged1.Value.Id }, ValidateSameCurrency: true, SendEmailNotifications: true, User: "tesorero"));
        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value!.NotificationsQueued.Should().Be(1);
        batchRes.Value.Batch.Archives.Should().ContainSingle(a => a.ContentSha256.Length == 64);

        var queuedMail = await db.SystemEmailNotificationMessages.FirstAsync(m => m.SourceScreen == "abcViaticosTesoreriaLayOut");
        queuedMail.RecipientEmails.Should().Be("pedro.soto@vortex-logistics.com");

        var policyRes = await treasurySvc.GenerateViaticosPolicyWithoutReferenceLegacyAsync(CompanyOne,
            new GenerateTreasuryPolicyWithoutReferenceRequest(CompanyOne, staged1.Value.Id, bank.Id, DateTime.UtcNow, "tesorero"), "tesorero");
        policyRes.IsSuccess.Should().BeTrue();

        var printSummary = await treasurySvc.GetViaticosPolicyPrintSummaryLegacyAsync(CompanyOne, new[] { staged1.Value.Id });
        printSummary.IsSuccess.Should().BeTrue();
        printSummary.Value!.Should().ContainSingle(p => p.DepositItemId == staged1.Value.Id);

        var paidList = await treasurySvc.GetViaticosTreasurySelectionLegacyAsync(CompanyOne, status: "PAGADO");
        paidList.Value!.Should().ContainSingle(i => i.Id == staged1.Value.Id);
    }

    [Fact]
    public async Task L580_AbcVortexMovilAcceso_ShouldEnforceTokenRequirementRegenerateAndUnlinkDevices()
    {
        await using var db = CreateDb("D01116_MovilAcceso");
        var emp = new EmployeeMaster
        {
            CompanyId = CompanyOne,
            EmployeeNumber = "OP-580",
            FirstName = "Hugo",
            LastName = "Nava",
            FullName = "Hugo Nava",
            WorkerType = "OPERADOR",
            EmploymentStatus = "ACTIVE"
        };
        db.EmployeeMasters.Add(emp);
        await db.SaveChangesAsync();

        var service = CreateTelecomService(db);

        var missingToken = await service.SaveVortexMobileAccessLegacyAsync(new SaveVortexMobileAccessLegacyRequest(
            CompanyOne, emp.Id, emp.EmployeeNumber, true, "hugo.movil", "Pass123!", "GPO-NORTE", AllowAutoGenerateMissingToken: false, "admin"));
        missingToken.IsSuccess.Should().BeFalse();

        var regen = await service.RegenerateVortexMobileTokenLegacyAsync(CompanyOne, emp.Id, "admin");
        regen.IsSuccess.Should().BeTrue();
        Guid.TryParse(regen.Value!.UniqueDeviceToken, out _).Should().BeTrue();

        var saved = await service.SaveVortexMobileAccessLegacyAsync(new SaveVortexMobileAccessLegacyRequest(
            CompanyOne, emp.Id, emp.EmployeeNumber, true, "hugo.nuevo", "NewPass!1", "GPO-SUR", AllowAutoGenerateMissingToken: false, "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.UniqueDeviceToken.Should().NotBe(regen.Value.UniqueDeviceToken);
        Guid.TryParse(saved.Value.UniqueDeviceToken, out _).Should().BeTrue();

        db.TelecomMobileLinkedDevices.Add(new TelecomMobileLinkedDevice
        {
            CompanyId = CompanyOne,
            TelecomMobileAppAccessId = saved.Value.Id,
            WorkerId = emp.Id,
            WorkerFullName = emp.FullName,
            ApplicationName = "Vortex Operadores",
            DeviceIdentifier = "IMEI-358899001122334",
            DeviceModel = "Samsung XCover",
            IsLinked = true
        });
        await db.SaveChangesAsync();

        var detail = await service.GetVortexMobileAccessByWorkerLegacyAsync(CompanyOne, emp.Id);
        detail.Value!.LinkedDevices.Should().ContainSingle();
        (await service.GetVortexMobileAccessByWorkerLegacyAsync(CompanyTwo, emp.Id)).ErrorCode.Should().Be("NOT_FOUND");

        var unlink = await service.UnlinkVortexMobileDeviceLegacyAsync(CompanyOne, emp.Id, "admin");
        unlink.IsSuccess.Should().BeTrue();
        unlink.Value!.UnlinkedCount.Should().Be(1);

        var afterUnlink = await service.GetVortexMobileAccessByWorkerLegacyAsync(CompanyOne, emp.Id);
        afterUnlink.Value!.LinkedDevices.Should().BeEmpty();
    }
}
