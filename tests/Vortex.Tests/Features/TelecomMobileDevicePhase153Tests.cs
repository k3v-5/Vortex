using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Application.Features.Telecom.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public partial class TelecomMobileDevicePhase153Tests
{
    internal VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        return new VortexDbContext(options, tenantContextMock.Object);
    }

    internal (TelecomMobileDeviceService Service, VortexDbContext DbContext) CreateService(int companyId = 1)
    {
        var db = CreateInMemoryDbContext();

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(companyId);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ITelecomAndMobileDevicePolicy>(1))
            .Returns(new DefaultTelecomAndMobileDevicePolicy());
        policyProviderMock.Setup(p => p.GetPolicy<ITelecomAndMobileDevicePolicy>(2))
            .Returns(new StrictProfileTelecomAndMobileDevicePolicy());

        var service = new TelecomMobileDeviceService(
            db,
            tenantContextMock.Object,
            policyProviderMock.Object,
            new CreateOrUpdateTelecomAccountValidator(),
            new CreateOrUpdateTelecomDataPlanValidator(),
            new CreateOrUpdateTelecomMobileDeviceValidator(),
            new CreateOrUpdateTelecomSimCardValidator(),
            new AssignTelecomTerminalValidator(),
            new ReturnTelecomTerminalValidator(),
            new ConfigureTelecomMobileAppAccessValidator()
        );

        return (service, db);
    }

    [Fact]
    public void DefaultPolicy_ValidateAssignment_AcceptsValidAssignment()
    {

        var policy = new DefaultTelecomAndMobileDevicePolicy();
        var assignment = new TelecomAssignment
        {
            WorkerId = 10,
            MobileDeviceId = 1,
            SimCardId = 1,
            IsAssignedToThirdParty = false
        };

        var isValid = policy.ValidateAssignment(assignment, out var errorMessage);

        isValid.Should().BeTrue();
        errorMessage.Should().BeEmpty();
    }

    [Fact]
    public void SpecializedPolicy_Company2_RejectsMissingResponsiveAgreement()
    {

        var policy = new StrictProfileTelecomAndMobileDevicePolicy();
        var assignment = new TelecomAssignment
        {
            WorkerId = 10,
            MobileDeviceId = 1,
            SimCardId = 1,
            ResponsiveAgreementSignedSha256 = "",
            IncludesHeavyDutyCase = true
        };

        var isValid = policy.ValidateAssignment(assignment, out var errorMessage);

        isValid.Should().BeFalse();
        errorMessage.Should().Contain("POLITICA_RESPONSIVA_OBLIGATORIA");
    }

    [Fact]
    public void SpecializedPolicy_Company2_RejectsUnmatchedImei()
    {

        var policy = new StrictProfileTelecomAndMobileDevicePolicy();
        var access = new TelecomMobileAppAccess
        {
            IsAccessGranted = true,
            RegisteredImei = "860123456789012"
        };

        var isValid = policy.ValidateAppAccess(access, "860123456789999", out var errorMessage);

        isValid.Should().BeFalse();
        errorMessage.Should().Contain("BLOQUEO_IMEI_TERMINAL_OBLIGATORIO");
    }

    [Fact]
    public async Task CreateAccount_ValidPayload_PersistsAccountSuccessfully()
    {

        var (service, db) = CreateService();
        var payload = new CreateOrUpdateTelecomAccountPayload(
            Id: null,
            AccountNumber: "TEL-2026-9901",
            Description: "Flota Operativa Nacional",
            CarrierName: "Telcel Corporativo",
            IsParentAccount: true,
            ParentAccountId: null
        );

        var result = await service.CreateOrUpdateAccountAsync(payload, "ADMIN_TEST");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AccountNumber.Should().Be("TEL-2026-9901");
        result.Value.CarrierName.Should().Be("Telcel Corporativo");

        var dbAccount = await db.TelecomAccounts.FirstOrDefaultAsync(a => a.AccountNumber == "TEL-2026-9901");
        dbAccount.Should().NotBeNull();
        dbAccount!.CreatedBy.Should().Be("ADMIN_TEST");
    }

    [Fact]
    public async Task CreateDataPlan_ValidPayload_PersistsPlanWithPricing()
    {

        var (service, db) = CreateService();
        var account = new TelecomAccount
        {
            CompanyId = 1,
            AccountNumber = "ACC-01",
            Description = "Cuenta Principal",
            CarrierName = "AT&T",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.TelecomAccounts.Add(account);
        await db.SaveChangesAsync();

        var payload = new CreateOrUpdateTelecomDataPlanPayload(
            Id: null,
            TelecomAccountId: account.Id,
            PlanName: "Plan Datos Ilimitado Operadores",
            MonthlyRentPrice: 599.50m,
            IncludedDataGigabytes: 25,
            SmsIncluded: "ILIMITADOS",
            NationalMinutes: "ILIMITADOS",
            VpnOrCommunityMinutes: "ILIMITADOS",
            RoamingNorthAmericaIncluded: true
        );

        var result = await service.CreateOrUpdateDataPlanAsync(payload, "ADMIN_TEST");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.MonthlyRentPrice.Should().Be(599.50m);
        result.Value.IncludedDataGigabytes.Should().Be(25);
    }

}
