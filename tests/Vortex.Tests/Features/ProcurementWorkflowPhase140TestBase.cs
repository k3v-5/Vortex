using Microsoft.EntityFrameworkCore;
using Vortex.Infrastructure.Data;

namespace Vortex.Tests.Features;

public abstract class ProcurementWorkflowPhase140TestBase
{
    protected static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new VortexDbContext(options);
    }
}
