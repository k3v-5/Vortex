using Vortex.Application.Features.ScreenViews.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Tenancy;

public class ScreenViewCustomizationTests
{
    private static (VortexDbContext Context, TenantContext Tenant) CreateTenantAwareContext(string dbName)
    {
        var tenant = new TenantContext();
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options, tenant);
        return (context, tenant);
    }

    [Fact]
    public async Task GetViewConfiguration_WhenCompanyHasCustomView_ReturnsCompanyCustomizedLayout()
    {

        var dbName = "Views_CustomLayout_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);
        var service = new ScreenViewService(context, NullLogger<ScreenViewService>.Instance);

        var customLayout = "{\"columns\":[\"Folio\",\"UnitId\",\"DriverId\"],\"density\":\"compact\"}";
        var config = new ScreenViewConfiguration(companyId: 1, screenKey: "brwOrdenAsignacion", viewName: "Mi Vista", layoutJson: customLayout);
        context.ScreenViews.Add(config);
        await context.SaveChangesAsync();

        tenant.SetTenant(1);

        var result = await service.GetViewConfigurationAsync("brwOrdenAsignacion", companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value!.LayoutJson.Should().Be(customLayout);
        result.Value.CompanyId.Should().Be(1);
    }

    [Fact]
    public async Task GetViewConfiguration_WhenCompanyHasNoCustomView_FallsBackToGlobalTemplate()
    {

        var dbName = "Views_FallbackGlobal_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);
        var service = new ScreenViewService(context, NullLogger<ScreenViewService>.Instance);

        var globalLayout = "{\"columns\":[\"Folio\",\"Status\",\"Origin\",\"Destination\"],\"density\":\"normal\"}";

        var globalConfig = new ScreenViewConfiguration(companyId: 0, screenKey: "brwOrdenAsignacion", viewName: "Plantilla Global", layoutJson: globalLayout);
        context.ScreenViews.Add(globalConfig);
        await context.SaveChangesAsync();

        tenant.SetTenant(2);

        var result = await service.GetViewConfigurationAsync("brwOrdenAsignacion", companyId: 2);

        result.IsSuccess.Should().BeTrue();
        result.Value!.LayoutJson.Should().Be(globalLayout, "debe heredar la plantilla global del sistema");
        result.Value.CompanyId.Should().Be(2);
    }

    [Fact]
    public async Task SaveViewConfiguration_PersistsCustomViewsIndependentlyPerCompany()
    {

        var dbName = "Views_IndependentSave_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);
        var service = new ScreenViewService(context, NullLogger<ScreenViewService>.Instance);

        var layoutComp1 = "{\"columns\":[\"Folio\",\"Origin\"],\"density\":\"compact\"}";
        var layoutComp2 = "{\"columns\":[\"Folio\",\"Tracking\",\"Evidences\"],\"density\":\"spacious\"}";

        tenant.SetTenant(1);
        var save1 = await service.UpdateViewConfigurationAsync(new SaveScreenViewRequest
        {
            CompanyId = 1,
            ScreenKey = "brwViajes",
            ViewName = "Vista Empresa 1",
            LayoutJson = layoutComp1
        }, "ADMIN_C1");

        tenant.SetTenant(2);
        var save2 = await service.UpdateViewConfigurationAsync(new SaveScreenViewRequest
        {
            CompanyId = 2,
            ScreenKey = "brwViajes",
            ViewName = "Vista Empresa 2",
            LayoutJson = layoutComp2
        }, "ADMIN_C2");

        save1.IsSuccess.Should().BeTrue();
        save2.IsSuccess.Should().BeTrue();

        tenant.SetTenant(1);
        var view1 = await service.GetViewConfigurationAsync("brwViajes", companyId: 1);

        tenant.SetTenant(2);
        var view2 = await service.GetViewConfigurationAsync("brwViajes", companyId: 2);

        view1.Value!.LayoutJson.Should().Be(layoutComp1);
        view2.Value!.LayoutJson.Should().Be(layoutComp2);
        view1.Value.LayoutJson.Should().NotBe(view2.Value.LayoutJson, "las configuraciones de vista son estrictamente aisladas");
    }
}
