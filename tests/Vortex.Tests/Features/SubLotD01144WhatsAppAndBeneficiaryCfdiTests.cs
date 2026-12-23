using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01144WhatsAppAndBeneficiaryCfdiTests
{
    [Fact]
    public async Task L750_WhatsAppRuleGroupConfig_ShouldEnforceNonEmptyMax100AndUpdateExistingRule()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01144Wa_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultCorporateGovernancePolicy());

        var service = new CorporateGovernanceService(db, policyProvider.Object, tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        // Empty WhatsApp group ID rejected with legacy message
        var emptyFail = await service.SaveUserWhatsAppRuleGroupLegacyAsync(
            new SaveUserWhatsAppRuleGroupLegacyRequest(1, null, 45, "jgarcia", "VAL_CARTA_PORTE", "Alerta Carta Porte", "   ", "admin"));
        emptyFail.IsSuccess.Should().BeFalse();
        emptyFail.Error.Should().Contain("idGrupoWhatsApp no puede estar vacío");

        // >100 chars rejected with legacy message
        var tooLongFail = await service.SaveUserWhatsAppRuleGroupLegacyAsync(
            new SaveUserWhatsAppRuleGroupLegacyRequest(1, null, 45, "jgarcia", "VAL_CARTA_PORTE", "Alerta Carta Porte", new string('A', 101), "admin"));
        tooLongFail.IsSuccess.Should().BeFalse();
        tooLongFail.Error.Should().Contain("máximo 100 caracteres");

        // Valid insert succeeds
        var created = await service.SaveUserWhatsAppRuleGroupLegacyAsync(
            new SaveUserWhatsAppRuleGroupLegacyRequest(1, null, 45, "jgarcia", "VAL_CARTA_PORTE", "Alerta Carta Porte", "120363042198765432@g.us", "admin"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.WhatsAppGroupId.Should().Be("120363042198765432@g.us");

        // Update existing record preserves ID and updates WhatsAppGroupId
        var updated = await service.SaveUserWhatsAppRuleGroupLegacyAsync(
            new SaveUserWhatsAppRuleGroupLegacyRequest(1, created.Value.Id, 45, "jgarcia", "VAL_CARTA_PORTE", null, "120363099999999999@g.us", "admin"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Id.Should().Be(created.Value.Id);
        updated.Value.WhatsAppGroupId.Should().Be("120363099999999999@g.us");

        var list = await service.ListUserWhatsAppRuleConfigsLegacyAsync(1, 45, "CARTA_PORTE");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task L751_BeneficiaryCfdiXmlNodeConfig_ShouldEnforceWhitelistAndWriteExactAuditLog()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01144Cfdi_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx.Object,
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        var upserted = await service.UpsertBeneficiaryCfdiXmlConfigLegacyAsync(
            new UpsertBeneficiaryCfdiXmlConfigLegacyRequest(1, 777, "ACERO MONTERREY SA", "AMO950101AB1", false, false, false, "admin"));
        upserted.IsSuccess.Should().BeTrue();

        // Non-whitelisted XML parameter rejected
        var badParam = await service.ToggleBeneficiaryCfdiXmlNodeParamLegacyAsync(
            new ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest(1, upserted.Value!.Id, 777, "Municipio", true, "admin"));
        badParam.IsSuccess.Should().BeFalse();

        // Toggle whitelisted parameters: HabilitarConfiguracion, Localidad, Colonia
        var t1 = await service.ToggleBeneficiaryCfdiXmlNodeParamLegacyAsync(
            new ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest(1, upserted.Value.Id, 777, "HabilitarConfiguracion", true, "admin"));
        t1.IsSuccess.Should().BeTrue();
        t1.Value!.EnableConfiguration.Should().BeTrue();
        t1.Value.LastChangeAuditLog.Should().Contain($"Configuración con ID {upserted.Value.Id} del beneficiario con ID 777 modificada, se setea el parametro HabilitarConfiguracion como True");

        var t2 = await service.ToggleBeneficiaryCfdiXmlNodeParamLegacyAsync(
            new ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest(1, upserted.Value.Id, 777, "Localidad", true, "admin"));
        t2.IsSuccess.Should().BeTrue();
        t2.Value!.IncludeLocalityNode.Should().BeTrue();

        var t3 = await service.ToggleBeneficiaryCfdiXmlNodeParamLegacyAsync(
            new ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest(1, upserted.Value.Id, 777, "Colonia", true, "admin"));
        t3.IsSuccess.Should().BeTrue();
        t3.Value!.IncludeColonyNode.Should().BeTrue();

        var found = await service.BrowseBeneficiaryCfdiXmlConfigsLegacyAsync(1, "ACERO", "AMO95");
        found.IsSuccess.Should().BeTrue();
        found.Value.Should().HaveCount(1);
    }
}
