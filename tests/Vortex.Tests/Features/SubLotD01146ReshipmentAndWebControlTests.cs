using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01146ReshipmentAndWebControlTests
{
    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new FleetMasterService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            NullLogger<FleetMasterService>.Instance,
            new Mock<IValidator<CreateUnitRequest>>().Object,
            new Mock<IValidator<UpdateUnitRequest>>().Object,
            new Mock<IValidator<CreateCompanyRequest>>().Object,
            new Mock<IValidator<UpdateCompanyRequest>>().Object);
    }

    private static ExecutiveBiService CreateExecutiveBiService(VortexDbContext db) =>
        new(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new Mock<IValidator<CreateKpiTargetRequest>>().Object,
            new Mock<IValidator<ResolveControlTowerAlertRequest>>().Object,
            NullLogger<ExecutiveBiService>.Instance);

    [Fact]
    public async Task L761_CompanyReshipmentRules_ShouldUpsertToggleAndIsolateByCompany()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01146_Reship_{Guid.NewGuid():N}")
            .Options;
        await using var db = new VortexDbContext(options);
        var service = CreateFleetService(db);

        var created = await service.UpsertCompanyReshipmentRuleLegacyAsync(
            new UpsertCompanyReshipmentRuleLegacyRequest(1, "reemb_gps", "Validar GPS en Reembarque", "Exige ping activo", true, "tester"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.RuleCode.Should().Be("REEMB_GPS");
        created.Value.IsActive.Should().BeTrue();

        var otherCompany = await service.UpsertCompanyReshipmentRuleLegacyAsync(
            new UpsertCompanyReshipmentRuleLegacyRequest(2, "reemb_gps", "Otra Empresa", null, false, "tester2"));
        otherCompany.IsSuccess.Should().BeTrue();

        var toggled = await service.ToggleCompanyReshipmentRuleLegacyAsync(
            new ToggleCompanyReshipmentRuleLegacyRequest(1, created.Value.Id, false, "supervisor"));
        toggled.IsSuccess.Should().BeTrue();
        toggled.Value!.IsActive.Should().BeFalse();

        // Cross-tenant toggle must fail NOT_FOUND
        var crossTenant = await service.ToggleCompanyReshipmentRuleLegacyAsync(
            new ToggleCompanyReshipmentRuleLegacyRequest(2, created.Value.Id, true, "intruder"));
        crossTenant.IsSuccess.Should().BeFalse();
        crossTenant.ErrorCode.Should().Be("NOT_FOUND");

        var listCompany1 = await service.ListCompanyReshipmentRulesLegacyAsync(1);
        listCompany1.Value.Should().ContainSingle(x => x.Id == created.Value.Id && !x.IsActive);
    }

    [Fact]
    public async Task L763_DynamicWebControlRules_ShouldValidateBooleanTypeNormalizeAndFilter()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01146_WebCtrl_{Guid.NewGuid():N}")
            .Options;
        await using var db = new VortexDbContext(options);
        var service = CreateExecutiveBiService(db);

        // Invalid PropertyDataType rejected
        var badType = await service.SaveDynamicWebControlRuleLegacyAsync(
            new SaveDynamicWebControlRuleLegacyRequest(1, "Despacho", "Viajes", "TextBox", "txtFolio", "MaxLength", "integer", "20", true, "tester"));
        badType.IsSuccess.Should().BeFalse();

        // Boolean property with non-boolean value rejected
        var badBool = await service.SaveDynamicWebControlRuleLegacyAsync(
            new SaveDynamicWebControlRuleLegacyRequest(1, "Despacho", "Viajes", "Button", "btnCerrar", "Visible", "boolean", "SI", true, "tester"));
        badBool.IsSuccess.Should().BeFalse();

        // Valid boolean normalizes to "True"/"False"
        var savedBool = await service.SaveDynamicWebControlRuleLegacyAsync(
            new SaveDynamicWebControlRuleLegacyRequest(1, "Despacho", "Viajes", "Button", "btnCerrar", "Visible", "boolean", "false", true, "tester"));
        savedBool.IsSuccess.Should().BeTrue();
        savedBool.Value!.ComponentValue.Should().Be("False");

        // Upsert on same composite key updates value and status
        var updatedBool = await service.SaveDynamicWebControlRuleLegacyAsync(
            new SaveDynamicWebControlRuleLegacyRequest(1, "Despacho", "Viajes", "Button", "btnCerrar", "Visible", "boolean", "true", false, "editor"));
        updatedBool.IsSuccess.Should().BeTrue();
        updatedBool.Value!.Id.Should().Be(savedBool.Value.Id);
        updatedBool.Value.ComponentValue.Should().Be("True");
        updatedBool.Value.IsActive.Should().BeFalse();

        // String property allowed
        var savedStr = await service.SaveDynamicWebControlRuleLegacyAsync(
            new SaveDynamicWebControlRuleLegacyRequest(1, "Facturacion", "CFDI", "Label", "lblTitulo", "Text", "string", "Emitir CFDI 4.0", true, "tester"));
        savedStr.IsSuccess.Should().BeTrue();
        savedStr.Value!.ComponentValue.Should().Be("Emitir CFDI 4.0");

        var filtered = await service.ListDynamicWebControlRulesLegacyAsync(1, "Fact", "CFDI", "lbl");
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value.Should().ContainSingle(x => x.Id == savedStr.Value.Id);
    }
}
