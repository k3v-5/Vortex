using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01116SecurityAndAdminTests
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

    private static SystemAdministrationService CreateSysAdminService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object);

    private static CorporateSecurityAndUserCredentialsService CreateCorpSecService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(It.IsAny<int>()))
            .Returns(new DefaultCorporateSecurityAndUserCredentialsPolicy());
        return new(
            db,
            policyMock.Object,
            NullLogger<CorporateSecurityAndUserCredentialsService>.Instance,
            passwordHasher: new Pbkdf2PasswordHasher());
    }

    [Fact]
    public async Task L581_L582_AboutAndActualizacion_ShouldServeDynamicCompanyInfoAndReleaseNotes()
    {
        await using var db = CreateDb("D01116_AboutUpdates");
        var service = CreateSysAdminService(db);

        var about1 = await service.GetSystemAboutInfoLegacyAsync(CompanyOne);
        about1.IsSuccess.Should().BeTrue();
        about1.Value!.BrandName.Should().Be("Vortex Cloud ERP");
        about1.Value.CompanyBusinessName.Should().Be("Transportes Vortex Norte SA");

        var about2 = await service.GetSystemAboutInfoLegacyAsync(CompanyTwo);
        about2.Value!.CompanyBusinessName.Should().Be("Transportes Vortex Sur SA");

        (await service.GetSystemAboutInfoLegacyAsync(999)).ErrorCode.Should().Be("NOT_FOUND");

        var globalNote = await service.SaveSystemReleaseNoteLegacyAsync(new SaveSystemReleaseNoteLegacyRequest(
            null, 0, "2026.11.0", "Nuevo Portal Tesoreria", "Layouts viaticos unificados", "TREASURY", "NEW", IsPublished: true));
        globalNote.IsSuccess.Should().BeTrue();

        var dupVersion = await service.SaveSystemReleaseNoteLegacyAsync(new SaveSystemReleaseNoteLegacyRequest(
            null, 0, "2026.11.0", "Duplicada", "Resumen", "TREASURY", "NEW"));
        dupVersion.ErrorCode.Should().Be("CONFLICT");

        var co1Draft = await service.SaveSystemReleaseNoteLegacyAsync(new SaveSystemReleaseNoteLegacyRequest(
            null, CompanyOne, "2026.11.1-beta", "Nota Borrador", "No publicada", "SECURITY", "FIX", IsPublished: false));
        co1Draft.IsSuccess.Should().BeTrue();

        var co2Note = await service.SaveSystemReleaseNoteLegacyAsync(new SaveSystemReleaseNoteLegacyRequest(
            null, CompanyTwo, "2026.11.2", "Nota Exclusiva Sur", "Solo empresa 2", "FLEET", "IMPROVEMENT", IsPublished: true));
        co2Note.IsSuccess.Should().BeTrue();

        var co1Published = await service.GetSystemReleaseNotesLegacyAsync(CompanyOne, moduleTag: null, onlyPublished: true);
        co1Published.Value!.Should().Contain(n => n.VersionNumber == "2026.11.0");
        co1Published.Value.Should().NotContain(n => n.VersionNumber == "2026.11.1-beta");
        co1Published.Value.Should().NotContain(n => n.VersionNumber == "2026.11.2");

        var co1All = await service.GetSystemReleaseNotesLegacyAsync(CompanyOne, moduleTag: "SECURITY", onlyPublished: false);
        co1All.Value!.Should().ContainSingle(n => n.VersionNumber == "2026.11.1-beta");
    }

    [Fact]
    public async Task L583_ActualizarContrasena_ShouldEnforcePrevPasswordVerificationHistoryComplexityAndLastLogin()
    {
        await using var db = CreateDb("D01116_PasswordUpdate");
        var hasher = new Pbkdf2PasswordHasher();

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
            RequireSpecialCount = 1
        });

        var salt = "0123456789abcdef";
        var initialUserPass = "ClaveIni#1";
        var targetSysUser = new SystemUser(0, "op.seguridad", "op@vortex.mx", "Operador Seguridad", hasher.HashPassword(initialUserPass), CompanyOne, isSuperAdmin: false);
        db.SystemUsers.Add(targetSysUser);
        await db.SaveChangesAsync();

        var adminSalt = "fedcba9876543210";
        db.UserSecurityCredentials.AddRange(
            new UserSecurityCredential
            {
                CompanyId = CompanyOne,
                UserId = targetSysUser.Id,
                Username = "op.seguridad",
                PasswordSalt = salt,
                PasswordHash = SecurityHelper.ComputeSha256Hash($"{initialUserPass}:{salt}"),
                Status = "ACTIVO"
            },
            new UserSecurityCredential
            {
                CompanyId = CompanyOne,
                UserId = 900,
                Username = "admin.empresa",
                PasswordSalt = adminSalt,
                PasswordHash = SecurityHelper.ComputeSha256Hash($"AdminPass!9:{adminSalt}"),
                Status = "ACTIVO"
            });

        db.UserLegacyAccountProfiles.Add(new UserLegacyAccountProfile
        {
            CompanyId = CompanyOne,
            UserId = targetSysUser.Id,
            Username = "op.seguridad",
            FullName = "Operador Seguridad",
            ProfileRoleId = role.Id,
            ProfileName = "SEGURIDAD",
            Email = "op@vortex.mx"
        });
        db.UserPasswordHistoryLogs.Add(new UserPasswordHistoryLog
        {
            CompanyId = CompanyOne,
            UserId = targetSysUser.Id,
            Username = "op.seguridad",
            PasswordHash = hasher.HashPassword(initialUserPass)
        });
        await db.SaveChangesAsync();

        var service = CreateCorpSecService(db);

        var wrongUserPass = await service.UpdatePasswordLegacyAsync(new UpdatePasswordLegacyRequest(
            CompanyOne, targetSysUser.Id, targetSysUser.Id, false, false, "Incorrecta", "ContraseÑa1!", "ContraseÑa1!"));
        wrongUserPass.ErrorCode.Should().Be("UNAUTHORIZED");

        var wrongAdminPass = await service.UpdatePasswordLegacyAsync(new UpdatePasswordLegacyRequest(
            CompanyOne, targetSysUser.Id, 900, IsActorAdmin: true, IsActorAdminVortex: false, "BadAdmin", "ContraseÑa1!", "ContraseÑa1!"));
        wrongAdminPass.ErrorCode.Should().Be("UNAUTHORIZED");
        wrongAdminPass.Error.Should().Contain("administrador");

        var missingUpper = await service.UpdatePasswordLegacyAsync(new UpdatePasswordLegacyRequest(
            CompanyOne, targetSysUser.Id, targetSysUser.Id, false, false, initialUserPass, "clave12345!", "clave12345!"));
        missingUpper.ErrorCode.Should().Be("VALIDATION");
        missingUpper.Error.Should().Contain("mayúsculas");

        var updateOk = await service.UpdatePasswordLegacyAsync(new UpdatePasswordLegacyRequest(
            CompanyOne, targetSysUser.Id, targetSysUser.Id, false, false, initialUserPass, "ContraseÑa1!", "ContraseÑa1!", "op.seguridad"));
        updateOk.IsSuccess.Should().BeTrue();
        updateOk.Value!.Message.Should().Be("Clave guardada con éxito!");

        var refreshedSysUser = await db.SystemUsers.IgnoreQueryFilters().FirstAsync(u => u.Id == targetSysUser.Id);
        refreshedSysUser.LastLoginAtUtc.Should().NotBeNull();

        var reuseBlocked = await service.UpdatePasswordLegacyAsync(new UpdatePasswordLegacyRequest(
            CompanyOne, targetSysUser.Id, 900, IsActorAdmin: true, IsActorAdminVortex: false, "AdminPass!9", "ContraseÑa1!", "ContraseÑa1!"));
        reuseBlocked.ErrorCode.Should().Be("CONFLICT");
        reuseBlocked.Error.Should().Contain("ya uso anteriormente");

        var superVortexOverride = await service.UpdatePasswordLegacyAsync(new UpdatePasswordLegacyRequest(
            CompanyOne, targetSysUser.Id, 1, IsActorAdmin: true, IsActorAdminVortex: true, null, "NuevaClave#2", "NuevaClave#2", "super.vortex"));
        superVortexOverride.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L583_ActualizarContrasena_ShouldValidateAllowedEmailDomainsAndConfirmByToken()
    {
        await using var db = CreateDb("D01116_EmailConfirm");
        db.UserSecurityCredentials.Add(new UserSecurityCredential
        {
            CompanyId = CompanyOne,
            UserId = 701,
            Username = "u.correo",
            PasswordHash = "h",
            Status = "ACTIVO"
        });
        db.UserLegacyAccountProfiles.Add(new UserLegacyAccountProfile
        {
            CompanyId = CompanyOne,
            UserId = 701,
            Username = "u.correo",
            FullName = "Usuario Correo"
        });
        await db.SaveChangesAsync();

        var service = CreateCorpSecService(db);

        var noDomainCfg = await service.SendEmailConfirmationTokenLegacyAsync(new SendEmailDomainConfirmationRequest(
            CompanyOne, 701, "op@vortex-logistics.com"));
        noDomainCfg.IsSuccess.Should().BeFalse();
        noDomainCfg.Error.Should().Contain("dominios");

        db.CompanySystemConfigurationParameters.Add(new CompanySystemConfigurationParameter
        {
            CompanyId = CompanyOne,
            ParameterKey = "DOMINIO_PRINCIPAL",
            ParameterValue = "@vortex-logistics.com,@transportes.mx"
        });
        await db.SaveChangesAsync();

        var invalidDomain = await service.SendEmailConfirmationTokenLegacyAsync(new SendEmailDomainConfirmationRequest(
            CompanyOne, 701, "otro@gmail.com"));
        invalidDomain.IsSuccess.Should().BeFalse();

        var sent = await service.SendEmailConfirmationTokenLegacyAsync(new SendEmailDomainConfirmationRequest(
            CompanyOne, 701, "analista@vortex-logistics.com", "https://erp.vortex-logistics.com"));
        sent.IsSuccess.Should().BeTrue();
        sent.Value!.Token.Should().NotBeNullOrWhiteSpace();

        var badToken = await service.ConfirmEmailByTokenLegacyAsync(new ConfirmEmailByTokenRequest(CompanyOne, 701, "INVALID-TOKEN"));
        badToken.ErrorCode.Should().Be("NOT_FOUND");

        var confirmed = await service.ConfirmEmailByTokenLegacyAsync(new ConfirmEmailByTokenRequest(CompanyOne, 701, sent.Value.Token));
        confirmed.IsSuccess.Should().BeTrue();

        var profile = await db.UserLegacyAccountProfiles.IgnoreQueryFilters().FirstAsync(p => p.CompanyId == CompanyOne && p.UserId == 701);
        profile.IsEmailConfirmed.Should().BeTrue();
        profile.Email.Should().Be("analista@vortex-logistics.com");
    }
}
