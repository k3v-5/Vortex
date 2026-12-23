using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01113GovernanceAndVacationTests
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
            new Company(CompanyOne, "Empresa 1 SA de CV", "Empresa 1", "E1010101AAA", "EMP1"),
            new Company(CompanyTwo, "Empresa 2 SA de CV", "Empresa 2", "E2020202BBB", "EMP2"));
        db.SaveChanges();
        return db;
    }

    private static SatCfdiUseLegacyService CreateCfdiService(VortexDbContext db) =>
        new(db, NullLogger<SatCfdiUseLegacyService>.Instance, new SaveSatCfdiUseLegacyRequestValidator());

    private static UserGovernanceLegacyService CreateUserService(VortexDbContext db) =>
        new(
            db,
            new Pbkdf2PasswordHasher(),
            NullLogger<UserGovernanceLegacyService>.Instance,
            new SaveUserExpenseComplementRequestValidator(),
            new SaveUserLegacyV1RequestValidator(),
            new SaveUserLegacyV2RequestValidator(),
            new SaveDistributorPortalCredentialRequestValidator());

    private static VacationIncidentLegacyService CreateVacationService(VortexDbContext db) =>
        new(db, new SaveVacationPeriodCatalogRequestValidator(), new SaveEmployeeVacationIncidentRequestValidator());

    [Fact]
    public async Task L560_AbcUsoCfdi_ShouldSaveFilterRejectDuplicateAndIsolateTenant()
    {
        await using var db = CreateDb("D01113_UsoCfdi");
        var svc = CreateCfdiService(db);

        var badDates = await svc.SaveAsync(new SaveSatCfdiUseLegacyRequest(
            0, CompanyOne, "G03", "Gastos", true, true, new DateTime(2026, 5, 1), new DateTime(2026, 4, 1)));
        badDates.IsSuccess.Should().BeFalse();

        var created = await svc.SaveAsync(new SaveSatCfdiUseLegacyRequest(
            0, CompanyOne, "g03", "Gastos en general", true, true, new DateTime(2022, 1, 1), null, "admin"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.SatCode.Should().Be("G03");

        var dup = await svc.SaveAsync(new SaveSatCfdiUseLegacyRequest(
            0, CompanyOne, "G03", "Duplicado", true, false, null, null));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var otherCompany = await svc.SaveAsync(new SaveSatCfdiUseLegacyRequest(
            0, CompanyTwo, "G03", "Empresa 2 G03", true, true, null, null));
        otherCompany.IsSuccess.Should().BeTrue();

        var crossGet = await svc.GetByIdAsync(CompanyTwo, created.Value.Id);
        crossGet.ErrorCode.Should().Be("NOT_FOUND");

        var del = await svc.DeleteAsync(CompanyOne, created.Value.Id, "admin");
        del.IsSuccess.Should().BeTrue();

        var reactivated = await svc.SaveAsync(new SaveSatCfdiUseLegacyRequest(
            0, CompanyOne, "G03", "Gastos en general v2", true, true, null, null, "admin"));
        reactivated.IsSuccess.Should().BeTrue();
        reactivated.Value!.SatDescription.Should().Be("Gastos en general v2");
    }

    [Fact]
    public async Task L561_AbcUsuarioGastos_ShouldSyncLinkEnforceAuthorizerMinMaxAndDup()
    {
        await using var db = CreateDb("D01113_Gastos");
        var user = new SystemUser(0, "op.gastos", "gastos@vortex.mx", "Operador Gastos", "hash", CompanyOne);
        db.SystemUsers.Add(user);
        await db.SaveChangesAsync();

        var svc = CreateUserService(db);
        var synced = await svc.SyncUserExpenseConceptsAsync(new SyncUserExpenseConceptsRequest(
            CompanyOne, user.Id, new[] { new UserExpenseConceptSeedItem(10, "Caseta"), new UserExpenseConceptSeedItem(11, "Maniobra") }, "admin"));
        synced.IsSuccess.Should().BeTrue();
        synced.Value!.Should().HaveCount(2);

        var invalidRange = await svc.LinkUserExpenseComplementAsync(new SaveUserExpenseComplementRequest(
            0, CompanyOne, user.Id, 12, "Diesel", true, "jefe.area", 500m, 100m));
        invalidRange.IsSuccess.Should().BeFalse();

        var linked = await svc.LinkUserExpenseComplementAsync(new SaveUserExpenseComplementRequest(
            0, CompanyOne, user.Id, 12, "Diesel", true, "jefe.area", 100m, 2500m, "admin"));
        linked.IsSuccess.Should().BeTrue();

        var dup = await svc.LinkUserExpenseComplementAsync(new SaveUserExpenseComplementRequest(
            0, CompanyOne, user.Id, 12, "Diesel", true, "JEFE.AREA", 100m, 3000m));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var diffAuth = await svc.LinkUserExpenseComplementAsync(new SaveUserExpenseComplementRequest(
            0, CompanyOne, user.Id, 12, "Diesel", true, "gerente", 100m, 5000m));
        diffAuth.IsSuccess.Should().BeTrue();

        var del = await svc.DeleteUserExpenseComplementAsync(CompanyOne, user.Id, linked.Value!.Id, "admin");
        del.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L562_AbcUsuarios_ShouldEnforceComplexityHistoryReuseAndSelfDeleteGuard()
    {
        await using var db = CreateDb("D01113_UsuariosV1");
        var role = new SecurityProfileRole { CompanyId = CompanyOne, ProfileCode = "SEG", ProfileName = "SEGURIDAD" };
        db.SecurityProfileRoles.Add(role);
        await db.SaveChangesAsync();
        db.SecurityProfilePasswordPolicies.Add(new SecurityProfilePasswordPolicy
        {
            CompanyId = CompanyOne,
            SecurityProfileRoleId = role.Id,
            MinPasswordLength = 10,
            RequireUppercaseCount = 1,
            RequireLowercaseCount = 1,
            RequireNumericCount = 1,
            RequireSpecialCount = 1,
            PasswordExpiryDays = 45
        });
        await db.SaveChangesAsync();

        var svc = CreateUserService(db);
        var weak = await svc.SaveUserV1Async(new SaveUserLegacyV1Request(
            0, CompanyOne, "j.perez", "abc123", "Juan Perez", "jp@vortex.mx",
            role.Id, "SEGURIDAD", 1, null, 0m, 500m, true, false, false, true, false, false, false, true, false));
        weak.IsSuccess.Should().BeFalse();

        var created = await svc.SaveUserV1Async(new SaveUserLegacyV1Request(
            0, CompanyOne, "j.perez", "Vortex2026!", "Juan Perez", "jp@vortex.mx",
            role.Id, "SEGURIDAD", 1, null, 100m, 5000m, true, false, true, true, false, true, false, true, true,
            ActorUser: "admin"));
        created.IsSuccess.Should().BeTrue();

        var reused = await svc.SaveUserV1Async(new SaveUserLegacyV1Request(
            created.Value!.UserId, CompanyOne, "j.perez", "Vortex2026!", "Juan Perez", "jp@vortex.mx",
            role.Id, "SEGURIDAD", 1, null, 100m, 5000m, true, false, true, true, false, true, false, true, true,
            ActorUser: "admin"));
        reused.IsSuccess.Should().BeFalse();
        reused.ErrorCode.Should().Be("PASSWORD_REUSED");

        var selfDel = await svc.DeleteUserAsync(CompanyOne, created.Value.UserId, created.Value.UserId, "j.perez");
        selfDel.IsSuccess.Should().BeFalse();
        selfDel.ErrorCode.Should().Be("SELF_DELETE_FORBIDDEN");

        var otherDel = await svc.DeleteUserAsync(CompanyOne, created.Value.UserId, 999, "admin");
        otherDel.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L563_AbcUsuariosV2_ShouldEnforceAdminPrefixEmailLockReactivateAndSubGrids()
    {
        await using var db = CreateDb("D01113_UsuariosV2");
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = CompanyOne,
            ParameterKey = "VALIDA_MODIFICAR_IMPORTE_DE_PAGO_OPERADOR",
            ParameterName = "Valida Modificar Pago",
            ParameterValue = "0"
        });
        await db.SaveChangesAsync();

        var svc = CreateUserService(db);
        var defaultDisp = new UserOperationalFlagsPayload(false, true, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false);
        var defaultFin = new UserFinanceFlagsPayload(true, false, false, false, false, false, false, false, false, false, false, false, false, true, false, true, false, false);
        var blockedPayRule = new UserBillingAutoReportPayload(false, false, false, false, false, false, true, false, false, true, false, false, false, "to@vortex.mx", "", "");
        var okBill = blockedPayRule with { CanModifyOperatorPayAmount = false };

        var nonAdminBlocked = await svc.SaveUserV2Async(new SaveUserLegacyV2Request(
            0, CompanyOne, "ADMIN_TEST", "Pass2026!", "Admin Test", "ad@vortex.mx", null, "OPER", "", 1, null,
            0m, 0m, 0m, 0m, false, true, true, false, "", null, null, null, "", "", "", 1, 0, false, "", false,
            defaultDisp, defaultFin, okBill, ActorUser: "regular.user"));
        nonAdminBlocked.ErrorCode.Should().Be("FORBIDDEN");

        var opPayBlocked = await svc.SaveUserV2Async(new SaveUserLegacyV2Request(
            0, CompanyOne, "m.lopez", "Pass2026!", "Mario Lopez", "ml@vortex.mx", null, "OPER", "", 1, null,
            0m, 0m, 0m, 0m, false, false, true, false, "", null, null, null, "", "", "", 1, 0, false, "", false,
            defaultDisp, defaultFin, blockedPayRule, ActorUser: "admin"));
        opPayBlocked.IsSuccess.Should().BeFalse();

        var created = await svc.SaveUserV2Async(new SaveUserLegacyV2Request(
            0, CompanyOne, "ADMIN_VTX", "short", "Admin Vtx", "confirmed@vortex.mx", null, "ADMIN", "", 1, null,
            0m, 0m, 100m, 9000m, false, true, true, false, "", null, null, null, "", "", "", 1, 0, false, "", false,
            defaultDisp, defaultFin, okBill, ActorUser: "admin"));
        created.IsSuccess.Should().BeTrue();

        var prof = await db.UserLegacyAccountProfiles.IgnoreQueryFilters().FirstAsync(x => x.UserId == created.Value!.UserId);
        prof.IsEmailConfirmed = true;
        prof.EmailConfirmedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var emailLocked = await svc.SaveUserV2Async(new SaveUserLegacyV2Request(
            created.Value!.UserId, CompanyOne, "ADMIN_VTX", null, "Admin Vtx", "other@vortex.mx", null, "ADMIN", "", 1, null,
            0m, 0m, 100m, 9000m, false, true, true, false, "", null, null, null, "", "", "", 1, 0, false, "", false,
            defaultDisp, defaultFin, okBill, ActorUser: "admin"));
        emailLocked.ErrorCode.Should().Be("EMAIL_LOCKED");

        var alertParamFail = await svc.UpdateUserAlertParamAsync(new UpdateUserAlertParamRequest(CompanyOne, created.Value.UserId, 1, 15, "admin"));
        alertParamFail.ErrorCode.Should().Be("ALERT_NOT_ENABLED");

        await svc.SaveUserAlertAsync(new SaveUserAlertSettingRequest(CompanyOne, created.Value.UserId, 1, "LIC", "Licencia Vencida", true, null, "admin"));
        var alertParamOk = await svc.UpdateUserAlertParamAsync(new UpdateUserAlertParamRequest(CompanyOne, created.Value.UserId, 1, 15, "admin"));
        alertParamOk.Value!.ParameterValue.Should().Be(15);

        await svc.DeleteUserAsync(CompanyOne, created.Value.UserId, 999, "admin");
        var prompt = await svc.SaveUserV2Async(new SaveUserLegacyV2Request(
            0, CompanyOne, "ADMIN_VTX", null, "Admin Vtx", "confirmed@vortex.mx", null, "ADMIN", "", 1, null,
            0m, 0m, 100m, 9000m, false, true, true, false, "", null, null, null, "", "", "", 1, 0, false, "", false,
            defaultDisp, defaultFin, okBill, ActorUser: "admin"));
        prompt.ErrorCode.Should().Be("USER_DELETED_REACTIVATABLE");

        var reactivated = await svc.SaveUserV2Async(new SaveUserLegacyV2Request(
            0, CompanyOne, "ADMIN_VTX", null, "Admin Vtx", "confirmed@vortex.mx", null, "ADMIN", "", 1, null,
            0m, 0m, 100m, 9000m, false, true, true, false, "", null, null, null, "", "", "", 1, 0, false, "", true,
            defaultDisp, defaultFin, okBill, ActorUser: "admin"));
        reactivated.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L564_AbcUsuariosDistribuidores_ShouldHashSecretAndRejectDuplicateUsername()
    {
        await using var db = CreateDb("D01113_Distribuidores");
        var d1 = new DistributionCenter { CompanyId = CompanyOne, Code = "DIST1", CommercialName = "Distribuidora Norte", LegalName = "Dist Norte SA", TaxId = "XAXX010101000" };
        var d2 = new DistributionCenter { CompanyId = CompanyOne, Code = "DIST2", CommercialName = "Distribuidora Sur", LegalName = "Dist Sur SA", TaxId = "XAXX010101001" };
        db.DistributionCenters.AddRange(d1, d2);
        await db.SaveChangesAsync();

        var svc = CreateUserService(db);
        var saved = await svc.SaveDistributorPortalUserAsync(new SaveDistributorPortalCredentialRequest(
            CompanyOne, d1.Id, "portal_norte", "Secr3tDist!", true, "admin"));
        saved.IsSuccess.Should().BeTrue();

        var stored = await db.DistributorPortalCredentials.AsNoTracking().FirstAsync(x => x.DistributorId == d1.Id);
        stored.PasswordHash.Should().NotBe("Secr3tDist!");
        new Pbkdf2PasswordHasher().VerifyPassword("Secr3tDist!", stored.PasswordHash).Should().BeTrue();

        var dup = await svc.SaveDistributorPortalUserAsync(new SaveDistributorPortalCredentialRequest(
            CompanyOne, d2.Id, "PORTAL_NORTE", "OtherPass!", true, "admin"));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("DISTRIBUTOR_USERNAME_CONFLICT");
    }

    [Fact]
    public async Task L565_AbcVacaciones_ShouldCreateDailyBreakdownBlockOverlapAndDeauthorize()
    {
        await using var db = CreateDb("D01113_Vacaciones");
        var emp = new Employee(0, CompanyOne, "EMP-100", "Carlos", null, "Ruiz", null, "RUC900101AA1", "RUC900101HDFRRL01", "OPERADOR", "c@vortex.mx", "5512345678");
        db.Employees.Add(emp);
        await db.SaveChangesAsync();
        db.EmployeeEmployments.Add(new EmployeeEmployment(emp.Id, new DateTime(2022, 1, 1), "TRAFICO", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 800m, 24000m, 5600m, 2.5m, "BBVA", "123", "123"));
        await db.SaveChangesAsync();

        var svc = CreateVacationService(db);
        var period = await svc.SaveVacationPeriodAsync(new SaveVacationPeriodCatalogRequest(0, CompanyOne, 2025, 2026, "admin"));
        period.IsSuccess.Should().BeTrue();

        await svc.SaveEmployeePeriodBalanceAsync(new SaveEmployeeVacationPeriodBalanceRequest(
            CompanyOne, emp.Id, period.Value!.Id, 4, 18, 0, 18, 3600m, 12m, "admin"));

        var info = await svc.GetEmployeeVacationInfoAsync(CompanyOne, emp.Id);
        info.Value!.TotalRemainingDays.Should().Be(12m);

        var saved = await svc.SaveVacationIncidentAsync(new SaveEmployeeVacationIncidentRequest(
            CompanyOne, emp.Id, period.Value.Id, new DateTime(2026, 6, 10), new DateTime(2026, 6, 12), new DateTime(2026, 6, 13), true, "Descanso anual", "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.RequestedDays.Should().Be(3);
        saved.Value.VacationBonusPaymentAmount.Should().Be(600m);
        saved.Value.Days.Should().HaveCount(3);

        var afterInfo = await svc.GetEmployeeVacationInfoAsync(CompanyOne, emp.Id);
        afterInfo.Value!.TotalRemainingDays.Should().Be(9m);

        var overlap = await svc.SaveVacationIncidentAsync(new SaveEmployeeVacationIncidentRequest(
            CompanyOne, emp.Id, period.Value.Id, new DateTime(2026, 6, 11), new DateTime(2026, 6, 14), new DateTime(2026, 6, 15), false, "Traslape", "admin"));
        overlap.IsSuccess.Should().BeFalse();
        overlap.ErrorCode.Should().Be("VACATION_DATE_OVERLAP");

        var vacEntity = await db.VacationLeaveRequests.FirstAsync(r => r.Id == saved.Value.VacationRequestId);
        vacEntity.Status = VacationLeaveStatus.AprobadoJefe;
        vacEntity.ImmediateSupervisorName = "Jefe Directo";
        vacEntity.ApprovedBySupervisorDate = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var deauth = await svc.DeauthorizeVacationIncidentAsync(new DeauthorizeVacationIncidentRequest(
            CompanyOne, vacEntity.Id, "JEFE", "Reprogramación operativa", "director.ops"));
        deauth.IsSuccess.Should().BeTrue();
        deauth.Value!.Status.Should().Be("PendienteJefe");
        deauth.Value.Days.Should().OnlyContain(d => d.ChiefDeauthorizedBy == "director.ops" && d.Status == "DESAUTORIZADA");
    }
}
