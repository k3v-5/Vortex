using System;
using Microsoft.EntityFrameworkCore;
using Vortex.Infrastructure.Data;

namespace Vortex.Tests.Features
{
    public abstract class BillingAndCfdiTestBase
    {
        protected VortexDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"BillingCfdiTestDb_{Guid.NewGuid()}")
                .Options;

            return new VortexDbContext(options);
        }
    }
}
