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
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01145CompanyAndColumnsConfigTests
{
    private static CorporateGovernanceService CreateGovService(VortexDbContext db)
    {
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultCorporateGovernancePolicy());
        return new CorporateGovernanceService(db, policyProvider.Object, tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);
    }

    [Fact]
    public async Task L752AndL753_DynamicGridColumnsAndDispatchDocuments_ShouldUpsertToggleAndUpdateLabels()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01145ColsDocs_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var govService = CreateGovService(db);

        // L752: Dynamic grid columns
        var col = await govService.UpsertModuleDynamicGridColumnLegacyAsync(
            new UpsertModuleDynamicGridColumnLegacyRequest(1, "SeguimientoBitacora_v5.aspx", "ColFolio", "Folio Viaje", true, 1, "admin"));
        col.IsSuccess.Should().BeTrue();
        col.Value!.IsVisible.Should().BeTrue();

        var hidden = await govService.ToggleModuleDynamicGridColumnVisibilityLegacyAsync(
            new ToggleModuleDynamicGridColumnVisibilityLegacyRequest(1, col.Value.Id, false, "admin"));
        hidden.IsSuccess.Should().BeTrue();
        hidden.Value!.IsVisible.Should().BeFalse();

        var relabeled = await govService.UpdateModuleDynamicGridColumnLabelLegacyAsync(
            new UpdateModuleDynamicGridColumnLabelLegacyRequest(1, col.Value.Id, "Folio Operativo", "admin"));
        relabeled.IsSuccess.Should().BeTrue();
        relabeled.Value!.ComponentNameText.Should().Be("Folio Operativo");

        var list = await govService.ListModuleDynamicGridColumnsLegacyAsync(1, "SeguimientoBitacora_v5.aspx");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        // L753: Dispatch document visibility
        var fleetTenant = new Mock<ITenantContext>();
        fleetTenant.Setup(c => c.CurrentCompanyId).Returns(1);
        var fleetService = new FleetMasterService(
            db, Mock.Of<ITenantPolicyProvider>(), fleetTenant.Object, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());

        var doc = await fleetService.UpsertDispatchDocumentConfigLegacyAsync(
            new UpsertDispatchDocumentConfigLegacyRequest(1, "CARTA_INSTRUCCIONES", "Carta de Instrucciones", true, 1, "admin"));
        doc.IsSuccess.Should().BeTrue();

        var toggledDoc = await fleetService.ToggleDispatchDocumentVisibilityLegacyAsync(
            new ToggleDispatchDocumentVisibilityLegacyRequest(1, doc.Value!.Id, false, "admin"));
        toggledDoc.IsSuccess.Should().BeTrue();
        toggledDoc.Value!.ShowDocument.Should().BeFalse();
    }

    [Fact]
    public async Task L754_CompanyConfig_ShouldValidateRfcCutoffDayRulesMileageTypesFrontendColorAndStamping()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01145CompanyCfg_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var comp = new Company(1, "VORTEX LOGISTICA SA DE CV", "VORTEX", "VLO200101AA1", "EMP-01");
        comp.BillingConfig = new CompanyBillingConfig { CompanyId = 1 };
        db.Companies.Add(comp);
        await db.SaveChangesAsync();

        var govService = CreateGovService(db);

        // RFC must be 12 or 13 chars
        var badRfc = await govService.UpdateCompanyCoreIdentityLegacyAsync(
            new UpdateCompanyCoreIdentityLegacyRequest(1, "VTX", "VORTEX SA", "INVALID", "ops@vortex.mx", "8110000000", "admin"));
        badRfc.IsSuccess.Should().BeFalse();
        badRfc.Error.Should().Contain("El RFC capturado no es válido.");

        var goodRfc = await govService.UpdateCompanyCoreIdentityLegacyAsync(
            new UpdateCompanyCoreIdentityLegacyRequest(1, "VTX", "VORTEX LOGISTICS SA DE CV", "VLO200101AA1", "ops@vortex.mx", "8110000000", "admin"));
        goodRfc.IsSuccess.Should().BeTrue();

        // Cutoff day rule -2: first day MUST have no rule
        var firstWithRule = await govService.AddCompanyPaymentCutoffDayLegacyAsync(
            new AddCompanyPaymentCutoffDayLegacyRequest(1, "VIERNES", "URGENTE", "admin"));
        firstWithRule.IsSuccess.Should().BeFalse();
        firstWithRule.Error.Should().Contain("El primer día para agregar debe ser sin regla.");

        // Add base ruleless cutoff day
        var baseDay = await govService.AddCompanyPaymentCutoffDayLegacyAsync(
            new AddCompanyPaymentCutoffDayLegacyRequest(1, "VIERNES", null, "admin"));
        baseDay.IsSuccess.Should().BeTrue();

        // Duplicate cutoff day rejected (-1)
        var dupDay = await govService.AddCompanyPaymentCutoffDayLegacyAsync(
            new AddCompanyPaymentCutoffDayLegacyRequest(1, "VIERNES", "EXTRA", "admin"));
        dupDay.IsSuccess.Should().BeFalse();
        dupDay.Error.Should().Contain("El día ya ha sido agregado anteriormente.");

        // Add second day with rule
        var ruleDay = await govService.AddCompanyPaymentCutoffDayLegacyAsync(
            new AddCompanyPaymentCutoffDayLegacyRequest(1, "MARTES", "URGENTE", "admin"));
        ruleDay.IsSuccess.Should().BeTrue();

        // Deleting sole ruleless day while rule-based day exists is blocked (-1)
        var blockDel = await govService.DeleteCompanyPaymentCutoffDayLegacyAsync(1, baseDay.Value!.Id, "admin");
        blockDel.IsSuccess.Should().BeFalse();
        blockDel.Error.Should().Contain("Debe existir un día sin regla.");

        // Delete rule day first, then base day succeeds
        (await govService.DeleteCompanyPaymentCutoffDayLegacyAsync(1, ruleDay.Value!.Id, "admin")).IsSuccess.Should().BeTrue();
        (await govService.DeleteCompanyPaymentCutoffDayLegacyAsync(1, baseDay.Value.Id, "admin")).IsSuccess.Should().BeTrue();

        // Mileage types, frontend color & stamping/CCP
        var km = await govService.AddCompanyUnitMileageTypeLegacyAsync(
            new AddCompanyUnitMileageTypeLegacyRequest(1, "GPS", "TRACTOCAMION", "FULL", "admin"));
        km.IsSuccess.Should().BeTrue();
        (await govService.AddCompanyUnitMileageTypeLegacyAsync(
            new AddCompanyUnitMileageTypeLegacyRequest(1, "GPS", "TRACTOCAMION", "FULL", "admin"))).IsSuccess.Should().BeFalse();
        (await govService.DeleteCompanyUnitMileageTypeLegacyAsync(1, km.Value!.Id, "admin")).IsSuccess.Should().BeTrue();

        var color = await govService.UpdateCompanyFrontendColorLegacyAsync(
            new UpdateCompanyFrontendColorLegacyRequest(1, "PRIMARY_HEADER", "#1E3A5F", "admin"));
        color.IsSuccess.Should().BeTrue();

        var stamp = await govService.UpdateCompanyStampingAndCcpLegacyAsync(
            new UpdateCompanyStampingAndCcpLegacyRequest(1, "SW_SAPIEN", "4.0", true, "3.1", false, true, "admin"));
        stamp.IsSuccess.Should().BeTrue();
    }
}
