using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class CorporateSecurityPolicyTests : CorporateSecurityTestBase
{
    [Fact]
    public void Policies_Default_And_StrictProfile_Behavior_Accurate()
    {
        var defaultPolicy = new DefaultCorporateSecurityAndUserCredentialsPolicy();
        var specializedPolicy = new StrictProfileCorporateSecurityAndUserCredentialsPolicy();

        defaultPolicy.GetMinimumPasswordLength(1).Should().Be(8);
        specializedPolicy.GetMinimumPasswordLength(2).Should().Be(12);

        defaultPolicy.GetPasswordExpirationDays(1).Should().Be(90);
        specializedPolicy.GetPasswordExpirationDays(2).Should().Be(60);

        defaultPolicy.GetMaxFailedLoginAttempts(1).Should().Be(5);
        specializedPolicy.GetMaxFailedLoginAttempts(2).Should().Be(3);

        defaultPolicy.GetLockoutDurationMinutes(1).Should().Be(15);
        specializedPolicy.GetLockoutDurationMinutes(2).Should().Be(30);

        defaultPolicy.GetSingleUseTokenValidityMinutes(1).Should().Be(60);
        specializedPolicy.GetSingleUseTokenValidityMinutes(2).Should().Be(30);

        var weakPass = "weak";
        defaultPolicy.ValidatePasswordComplexity(weakPass, 1).IsValid.Should().BeFalse();

        var validPass = "Vortex2026!Secure";
        defaultPolicy.ValidatePasswordComplexity(validPass, 1).IsValid.Should().BeTrue();

        specializedPolicy.ValidatePasswordComplexity("Vortex2026!Secure", 2).IsValid.Should().BeFalse();
        specializedPolicy.ValidatePasswordComplexity("AlphaNumeric99#Lock", 2).IsValid.Should().BeTrue();

        defaultPolicy.ValidateFileUpload("malware.exe", 1024, "application/octet-stream", 1).IsValid.Should().BeFalse();
        defaultPolicy.ValidateFileUpload("document.pdf", 2048, "application/pdf", 1).IsValid.Should().BeTrue();

        defaultPolicy.ValidateEmailNotificationDispatch("admin@vortex.com; user@empresa.com", "Asunto Test", 1).IsValid.Should().BeTrue();
        defaultPolicy.ValidateEmailNotificationDispatch("email-invalido", "Asunto Test", 1).IsValid.Should().BeFalse();
        defaultPolicy.ValidateEmailNotificationDispatch("admin@vortex.com", "", 1).IsValid.Should().BeFalse();
    }

    [Fact]
    public void TenantPolicyProvider_Resolves_Policies_Correctly()
    {
        var policyTenant1 = TenantPolicyProvider.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(1);
        policyTenant1.Should().BeOfType<DefaultCorporateSecurityAndUserCredentialsPolicy>();

        var policyTenant2 = TenantPolicyProvider.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(2);
        policyTenant2.Should().BeOfType<StrictProfileCorporateSecurityAndUserCredentialsPolicy>();
    }

    [Fact]
    public void Lookups_And_Browsers_Registry_Verification()
    {
        var sqlMock = Mock.Of<Vortex.Application.Contracts.ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(sqlMock);
        var browserService = new DynamicBrowserService(sqlMock);

        var lookupKeys = lookupService.GetAvailableLookupKeys();
        lookupKeys.Should().Contain("pick-actualizar-contrasena-tokens");
        lookupKeys.Should().Contain("pick-usuarios-perfiles");
        lookupKeys.Should().Contain("pick-correo-adjuntos");
        lookupKeys.Should().Contain("pick-mensajes-inicio-avisos");
        lookupKeys.Should().Contain("pick-archivos-repositorio");
        lookupKeys.Should().Contain("pick-accionistas-empresa");
        lookupKeys.Should().Contain("pick-grupo-empresa-filiales");
        lookupKeys.Should().Contain("pick-bases-operativas-sucursales");

        var browserKeys = browserService.GetAvailableBrowserKeys();
        browserKeys.Should().Contain("seguridad-credenciales-grid");
        browserKeys.Should().Contain("perfiles-usuario-grid");
        browserKeys.Should().Contain("bandeja-mensajes-correo-grid");
        browserKeys.Should().Contain("repositorio-archivos-multimedia-grid");
        browserKeys.Should().Contain("gobierno-accionistas-grid");
        browserKeys.Should().Contain("bases-sucursales-grid");
        browserKeys.Should().Contain("colores-estatus-operativos-grid");
        browserKeys.Should().Contain("telemetria-activos-moviles-grid");
    }
}
