using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Contracts;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Data.Migrations;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class DatabaseMigrationRunnerTests
{
    [Fact]
    public async Task ApplyPendingMigrationsAsync_InMemoryEnvironment_ReturnsZeroGracefully()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new VortexDbContext(options);
        var dbOptions = new DatabaseOptions
        {
            Provider = "InMemory",
            UseInMemoryDatabase = true
        };

        var runner = new DatabaseMigrationRunner(
            context,
            dbOptions,
            NullLogger<DatabaseMigrationRunner>.Instance);

        // Act
        var result = await runner.ApplyPendingMigrationsAsync();

        // Assert
        result.Should().Be(0);
    }

    [Fact]
    public async Task GetMigrationHistoryAsync_InMemoryEnvironment_ReturnsEmptyList()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new VortexDbContext(options);
        var dbOptions = new DatabaseOptions
        {
            Provider = "InMemory",
            UseInMemoryDatabase = true
        };

        var runner = new DatabaseMigrationRunner(
            context,
            dbOptions,
            NullLogger<DatabaseMigrationRunner>.Instance);

        // Act
        var history = await runner.GetMigrationHistoryAsync();

        // Assert
        history.Should().NotBeNull();
        history.Should().BeEmpty();
    }

    [Fact]
    public void DatabaseMigrationRunner_Registration_CanBeResolvedFromServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<VortexDbContext>(opt => opt.UseInMemoryDatabase("TestMigrationDI"));
        services.AddSingleton(new DatabaseOptions { Provider = "InMemory", UseInMemoryDatabase = true });
        services.AddScoped<IDatabaseMigrationRunner, DatabaseMigrationRunner>();

        using var provider = services.BuildServiceProvider();

        // Act
        var runner = provider.GetService<IDatabaseMigrationRunner>();

        // Assert
        runner.Should().NotBeNull();
        runner.Should().BeOfType<DatabaseMigrationRunner>();
    }
}
