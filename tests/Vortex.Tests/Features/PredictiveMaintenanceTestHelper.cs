using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features
{
    internal static class PredictiveMaintenanceTestHelper
    {
        public static VortexDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"PredictiveMttoDb_{Guid.NewGuid()}")
                .Options;

            return new VortexDbContext(options);
        }

        public static PredictiveMaintenanceService BuildService(
            VortexDbContext context,
            int companyId,
            IPredictiveMaintenancePolicy? customPolicy = null)
        {
            var mockTenantContext = new Mock<ITenantContext>();
            mockTenantContext.Setup(c => c.CurrentCompanyId).Returns(companyId);

            var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
            var policy = customPolicy ?? new DefaultPredictiveMaintenancePolicy();

            mockPolicyProvider
                .Setup(p => p.GetPolicy<IPredictiveMaintenancePolicy>(It.IsAny<int>()))
                .Returns(policy);

            return new PredictiveMaintenanceService(
                context,
                mockPolicyProvider.Object,
                mockTenantContext.Object,
                NullLogger<PredictiveMaintenanceService>.Instance,
                new CreateMaintenanceWorkshopValidator(),
                new CreateDiagnosticTroubleCodeValidator(),
                new RecordEcmTelematicsValidator(),
                new ReportWorkshopIncidentValidator(),
                new CreatePredictiveMaintenancePlanValidator());
        }
    }
}
