using System;
using System.Threading.Tasks;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class SystemAdministrationPhase197Tests
{
    private readonly DbContextOptions<VortexDbContext> _dbOptions;
    private readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;

    public SystemAdministrationPhase197Tests()
    {
        _dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SystemAdminTestDb_{Guid.NewGuid()}")
            .Options;

        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        _mockPolicyProvider
            .Setup(p => p.GetPolicy<ISystemAdministrationPolicy>(1))
            .Returns(new DefaultSystemAdministrationPolicy());
        _mockPolicyProvider
            .Setup(p => p.GetPolicy<ISystemAdministrationPolicy>(2))
            .Returns(new StrictProfileSystemAdministrationPolicy());
    }

    [Fact]
    public async Task GetKpisAsync_WhenEmpty_ReturnsFallbackMetrics()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var result = await service.GetKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalActiveModulesCount.Should().BeGreaterThan(0);
        result.Value.RegisteredSecurityProfilesCount.Should().BeGreaterThan(0);
        result.Value.TodayPageVisitsCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetModulesAsync_WhenEmpty_ReturnsSeededHierarchy()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var result = await service.GetModulesAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Count.Should().BeGreaterThan(0);
        result.Value[0].ModuleCode.Should().StartWith("MOD-");
    }

    [Fact]
    public async Task CreateModuleAsync_ValidCommand_PersistsAndReturnsDto()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new CreateSystemModuleCommand(
            CompanyId: 1,
            ModuleCode: "MOD-ALM-NEW",
            DisplayName: "Control Avanzado de Almacén",
            Description: "Gestión de inventarios y stock",
            NavigationPath: "/procurement/inventory",
            TargetFrame: "mainFrame",
            ParentModuleId: null,
            DisplayOrder: 10,
            Classification: "OPERACION",
            PonderationPoints: 12,
            IconName: "Box"
        );

        var result = await service.CreateModuleAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ModuleCode.Should().Be("MOD-ALM-NEW");

        var stored = await dbContext.SystemModuleHierarchyItems.FirstOrDefaultAsync(m => m.ModuleCode == "MOD-ALM-NEW");
        stored.Should().NotBeNull();
        stored!.DisplayName.Should().Be("Control Avanzado de Almacén");
    }

    [Fact]
    public async Task GetSecurityProfilesAsync_ReturnsProfiles()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var result = await service.GetSecurityProfilesAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Count.Should().BeGreaterThan(0);
        result.Value[0].ProfileCode.Should().StartWith("PERF-");
    }

    [Fact]
    public async Task CreateSecurityProfileAsync_PersistsProfile()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new CreateSecurityProfileCommand(
            CompanyId: 1,
            ProfileCode: "PERF-MON-06",
            ProfileName: "Monitorista Satelital Torre de Control",
            Description: "Seguimiento en vivo y resolución de alertas SUAT",
            SecurityLevel: "OPERATIVO",
            CanAuthorizeExpenses: false,
            CanModifyAgreements: false,
            CanCancelInvoices: false,
            IsRestrictedToAssignedBranch: true
        );

        var result = await service.CreateSecurityProfileAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.ProfileCode.Should().Be("PERF-MON-06");

        var stored = await dbContext.SecurityProfileRoles.FirstOrDefaultAsync(p => p.ProfileCode == "PERF-MON-06");
        stored.Should().NotBeNull();
        stored!.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task GetScreenPonderationsAsync_ReturnsPonderations()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var result = await service.GetScreenPonderationsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateScreenPonderationAsync_PersistsRecord()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new CreateScreenPonderationCommand(
            CompanyId: 1,
            SystemModuleId: 1,
            ScreenReference: "abcLiquidacionOperadores.aspx",
            MenuOptionName: "Liquidación de Fletes",
            MenuParentName: "Liquidaciones",
            MenuGrandparentName: "Tráfico",
            PonderationPoints: 28,
            OperationalRiskLevel: "CRITICO",
            FunctionalArea: "LIQUIDACIONES",
            ResponsiblePerson: "Ing. R. Valdez"
        );

        var result = await service.CreateScreenPonderationAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.PonderationPoints.Should().Be(28);
    }

    [Fact]
    public async Task CreateNoticeAsync_GeneratesFolioAndPersists()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new CreateBroadcastNoticeCommand(
            CompanyId: 1,
            Title: "Aviso de Cierre Contable Mensual",
            MessageBody: "Se solicita concluir recepciones de almacén antes del día 30.",
            Severity: "INFO",
            ValidityDays: 10,
            RequiresAcknowledgment: true,
            TargetAudience: "ADMINISTRATIVOS"
        );

        var result = await service.CreateNoticeAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.NoticeCode.Should().StartWith("AVIS-");
        result.Value.RequiresAcknowledgment.Should().BeTrue();
    }

    [Fact]
    public async Task AcknowledgeNoticeAsync_IncrementsCount()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var notice = new SystemBroadcastNotice
        {
            CompanyId = 1,
            NoticeCode = "AVIS-TEST-01",
            Title = "Aviso Prueba",
            MessageBody = "Cuerpo prueba",
            Severity = "INFO",
            ValidFromUtc = DateTime.UtcNow,
            ValidToUtc = DateTime.UtcNow.AddDays(5),
            IsActive = true,
            AcknowledgmentsCount = 0
        };
        dbContext.SystemBroadcastNotices.Add(notice);
        await dbContext.SaveChangesAsync();

        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);
        var result = await service.AcknowledgeNoticeAsync(1, notice.Id, "usuario1");

        result.IsSuccess.Should().BeTrue();

        var updated = await dbContext.SystemBroadcastNotices.FindAsync(notice.Id);
        updated!.AcknowledgmentsCount.Should().Be(1);
    }

    [Fact]
    public async Task PolicyProvider_DifferentiatesStandardVsHighSecurityCompany()
    {
        var standardPolicy = _mockPolicyProvider.Object.GetPolicy<ISystemAdministrationPolicy>(1);
        var specializedPolicy = _mockPolicyProvider.Object.GetPolicy<ISystemAdministrationPolicy>(2);

        standardPolicy.PasswordRecoveryTokenExpiryMinutes.Should().Be(15);
        specializedPolicy.PasswordRecoveryTokenExpiryMinutes.Should().Be(5);

        standardPolicy.RequireAcknowledgmentForNotices.Should().BeFalse();
        specializedPolicy.RequireAcknowledgmentForNotices.Should().BeTrue();

        standardPolicy.EnforceStrictSegregationOfDuties.Should().BeFalse();
        specializedPolicy.EnforceStrictSegregationOfDuties.Should().BeTrue();
    }

    [Fact]
    public async Task RequestPasswordRecoveryAsync_GeneratesSecureTokenWithPolicyExpiry()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new PasswordRecoveryRequestCommand(
            CompanyId: 2,
            Username: "admin_ctpat",
            Email: "seguridad@vortexlogistics.com",
            ClientIp: "10.0.0.50"
        );

        var result = await service.RequestPasswordRecoveryAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.Success.Should().BeTrue();
        result.Value.TokenHash.Should().NotBeNullOrEmpty();
        result.Value.ExpiresAtUtc.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(5), TimeSpan.FromSeconds(5));

        var audit = await dbContext.UserCredentialRecoveryAudits.FirstOrDefaultAsync(a => a.Username == "admin_ctpat");
        audit.Should().NotBeNull();
        audit!.IsUsed.Should().BeFalse();
    }

    [Fact]
    public async Task ToggleValidationRuleAsync_UpdatesRuleStatus()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var rule = new WorkflowActiveValidationRule
        {
            CompanyId = 1,
            WorkflowArea = "DESPACHO",
            ValidationRuleCode = "VAL-DSP-PRUEBA",
            ValidationRuleName = "Regla Prueba",
            ValidationBehavior = "BLOQUEANTE",
            IsActiveForCompany = true,
            ErrorMessageText = "Error prueba"
        };
        dbContext.WorkflowActiveValidationRules.Add(rule);
        await dbContext.SaveChangesAsync();

        var service = new SystemAdministrationService(dbContext, _mockPolicyProvider.Object);
        var toggleCmd = new ToggleValidationRuleCommand(1, "VAL-DSP-PRUEBA", false);

        var result = await service.ToggleValidationRuleAsync(toggleCmd);

        result.IsSuccess.Should().BeTrue();
        var updated = await dbContext.WorkflowActiveValidationRules.FindAsync(rule.Id);
        updated!.IsActiveForCompany.Should().BeFalse();
    }
}
