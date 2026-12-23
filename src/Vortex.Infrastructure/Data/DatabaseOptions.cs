namespace Vortex.Infrastructure.Data;

public class DatabaseOptions
{
    public const string SectionName = "Database";

    public string Provider { get; set; } = "PostgreSQL"; // "PostgreSQL", "SqlServer", "InMemory"

    public string ConnectionString { get; set; } = string.Empty;

    public int CommandTimeoutSeconds { get; set; } = 30;

    public bool EnableSensitiveDataLogging { get; set; } = false;

    public bool UseInMemoryDatabase { get; set; } = false;

    public bool AutoEnsureCreated { get; set; } = true;

    public bool? SeedDemoData { get; set; } = null;
}
