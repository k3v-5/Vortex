using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public static class EcmTelematicsAndGpsTestHelper
{
    public class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "USER_TEST";
        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }

    public static VortexDbContext CreateInMemoryDbContext(TestTenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        tenantContext ??= new TestTenantContext();
        var context = new VortexDbContext(options, tenantContext);

        context.Companies.Add(new Company(1, "Vortex Transportes SA de CV", "VTX", "VTX850101AA1", "VTX"));
        context.Companies.Add(new Company(2, "Vortex Logística Especializada SA", "VLE", "VLE820304BB2", "VLE"));

        context.Units.Add(new Unit(1, "T-101", "3AKJHHDR5LS982145", "789-AA-1", "Kenworth T680", 2024, "TRACTOCAMION", 1));
        context.Units.Add(new Unit(2, "T-102", "1FUJGLDR8ML782190", "790-AA-1", "Freightliner Cascadia", 2023, "TRACTOCAMION", 1));
        context.Units.Add(new Unit(3, "T-201", "4V4NC9EH2NN654321", "888-BB-2", "Volvo VNL 760", 2024, "TRACTOCAMION", 2));

        context.Employees.Add(new Employee(1, "EMP-001", "Juan Pérez", "PERJ850101AA1", "PERJ850101HDFRBN01", "OPERADOR", "LIC-101", 1));
        context.Employees.Add(new Employee(2, "EMP-002", "Carlos Ramírez", "RAMC820304BB2", "RAMC820304HDFRBN02", "OPERADOR_HAZMAT", "LIC-202", 2));

        context.SaveChanges();
        return context;
    }

    public static EcmTelematicsAndGpsService CreateService(VortexDbContext db, TestTenantContext tenantContext)
    {
        var policies = new List<IEcmTelematicsAndGpsPolicy>
        {
            new EcmTelematicsAndGpsDefaultPolicy(),
            new EcmTelematicsAndGpsSpecializedPolicy()
        };

        return new EcmTelematicsAndGpsService(
            db,
            tenantContext,
            policies,
            new RegisterEcmDownloadRequestValidator(),
            new ReviewEcmAuditRequestValidator(),
            new AuthorizeExtractionCostRequestValidator(),
            new LogCriticalEngineEventRequestValidator(),
            new RegisterExternalGpsHardwareRequestValidator(),
            new RequestHardwareReplacementRequestValidator(),
            new ConfirmHardwareInstallationRequestValidator(),
            new UploadEcmAttachmentRequestValidator(),
            NullLogger<EcmTelematicsAndGpsService>.Instance
        );
    }
}
