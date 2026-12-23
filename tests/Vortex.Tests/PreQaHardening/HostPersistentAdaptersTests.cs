using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Npgsql;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Infrastructure.Caching;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Messaging;
using Vortex.Infrastructure.Storage;

namespace Vortex.Tests.PreQaHardening;

public class HostPersistentAdaptersTests : IAsyncLifetime
{
    private readonly string _tempStorageDir = Path.Combine(Path.GetTempPath(), "vtx_local_storage_" + Guid.NewGuid().ToString("N"));
    private readonly string _tempDbName = $"vortex_cache_it_{Guid.NewGuid():N}"[..28];
    private string AdminConnString => "Host=127.0.0.1;Port=5432;Database=postgres;Username=vortex_user;Include Error Detail=true;";
    private string TestDbConnString => $"Host=127.0.0.1;Port=5432;Database={_tempDbName};Username=vortex_user;Include Error Detail=true;";
    private bool _pgReady;
    private string? _pgError;

    public async Task InitializeAsync()
    {
        try
        {
            await using var adminConn = new NpgsqlConnection(AdminConnString);
            await adminConn.OpenAsync();
            await using var cmd = adminConn.CreateCommand();
            cmd.CommandText = $"CREATE DATABASE \"{_tempDbName}\" OWNER \"vortex_user\";";
            await cmd.ExecuteNonQueryAsync();
            _pgReady = true;
        }
        catch (Exception ex) when (ex is NpgsqlException or InvalidOperationException)
        {
            _pgReady = false;
            _pgError = ex.Message;
        }
    }

    public async Task DisposeAsync()
    {
        if (Directory.Exists(_tempStorageDir))
        {
            try { Directory.Delete(_tempStorageDir, recursive: true); }
            catch (IOException ex) { System.Diagnostics.Trace.TraceWarning(ex.Message); }
        }

        if (_pgReady)
        {
            try
            {
                NpgsqlConnection.ClearAllPools();
                await using var adminConn = new NpgsqlConnection(AdminConnString);
                await adminConn.OpenAsync();
                await using var term = adminConn.CreateCommand();
                term.CommandText = "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = @db AND pid <> pg_backend_pid();";
                term.Parameters.AddWithValue("db", _tempDbName);
                await term.ExecuteNonQueryAsync();
                await using var drop = adminConn.CreateCommand();
                drop.CommandText = $"DROP DATABASE IF EXISTS \"{_tempDbName}\";";
                await drop.ExecuteNonQueryAsync();
            }
            catch (NpgsqlException ex)
            {
                System.Diagnostics.Trace.TraceWarning($"Cleanup error for {_tempDbName}: {ex.Message}");
            }
        }
    }

    [Fact]
    public async Task LocalFileStorageService_UploadDownloadExistsDelete_PersistsAcrossInstances_AndBlocksTraversal()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ObjectStorage:LocalBasePath"] = _tempStorageDir
            })
            .Build();

        var instance1 = new LocalFileStorageService(config, NullLogger<LocalFileStorageService>.Instance);
        byte[] payload = Encoding.UTF8.GetBytes("Carta Porte XML Persistence Payload 2026");
        string expectedHash = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();

        using (var uploadStream = new MemoryStream(payload))
        {
            var result = await instance1.UploadAsync("invoices", "2026/01/cfdi-001.xml", uploadStream, "application/xml",
                new Dictionary<string, string> { ["tenant"] = "vortex" });

            result.Bucket.Should().Be("invoices");
            result.ObjectKey.Should().Be("2026/01/cfdi-001.xml");
            result.SizeBytes.Should().Be(payload.Length);
            result.Sha256Hash.Should().Be(expectedHash);
            result.LocationUrl.Should().Be("/api/v1/storage/invoices/2026/01/cfdi-001.xml");
        }

        // Sidecar .meta.json should exist on host filesystem
        string expectedMetaFile = Path.Combine(_tempStorageDir, "invoices", "2026", "01", "cfdi-001.xml.meta.json");
        File.Exists(expectedMetaFile).Should().BeTrue();

        // Simulate API restart via brand-new instance reading same host path
        var instance2 = new LocalFileStorageService(config, NullLogger<LocalFileStorageService>.Instance);
        (await instance2.ExistsAsync("invoices", "2026/01/cfdi-001.xml")).Should().BeTrue();

        await using (var downloaded = await instance2.DownloadAsync("invoices", "2026/01/cfdi-001.xml"))
        {
            downloaded.Should().NotBeNull();
            using var ms = new MemoryStream();
            await downloaded!.CopyToAsync(ms);
            ms.ToArray().Should().BeEquivalentTo(payload);
        }

        // Path-traversal and invalid bucket/key attempts must fail safely
        foreach (string badKey in new[] { "../etc/passwd", "a/../../secret.txt", @"sub\backslash.txt", "bad\0null.txt" })
        {
            using var badStream = new MemoryStream(payload);
            Func<Task> uploadAct = () => instance2.UploadAsync("invoices", badKey, badStream, "text/plain");
            await uploadAct.Should().ThrowAsync<ArgumentException>();
            (await instance2.ExistsAsync("invoices", badKey)).Should().BeFalse();
            (await instance2.DownloadAsync("invoices", badKey)).Should().BeNull();
        }

        Func<Task> invalidBucketAct = () => instance2.UploadAsync("../escape", "ok.txt", new MemoryStream(payload), "text/plain");
        await invalidBucketAct.Should().ThrowAsync<ArgumentException>();

        await instance2.DeleteAsync("invoices", "2026/01/cfdi-001.xml");
        (await instance2.ExistsAsync("invoices", "2026/01/cfdi-001.xml")).Should().BeFalse();
        File.Exists(expectedMetaFile).Should().BeFalse();
    }

    [Fact]
    public async Task PostgresDistributedCache_AndCacheTagVersionStore_PersistAcrossInstancesOnPg17()
    {
        _pgReady.Should().BeTrue($"PostgreSQL 17 must be running locally on 127.0.0.1:5432. Error: {_pgError}");

        var dbOptions = new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = TestDbConnString
        };

        using var cache1 = new PostgresDistributedCache(dbOptions, NullLogger<PostgresDistributedCache>.Instance);
        using var tags1 = new CacheTagVersionStore(TestDbConnString, NullLogger<CacheTagVersionStore>.Instance);

        byte[] sessionBytes = Encoding.UTF8.GetBytes("{\"role\":\"ADMIN\",\"company\":2}");
        await cache1.SetAsync("vtx:session:qa1", sessionBytes, new DistributedCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(10)
        });

        await tags1.IncrementVersionAsync("browser:units");
        await tags1.IncrementVersionAsync("browser:units");

        // New instances simulate API restart
        using var cache2 = new PostgresDistributedCache(dbOptions, NullLogger<PostgresDistributedCache>.Instance);
        using var tags2 = new CacheTagVersionStore(TestDbConnString, NullLogger<CacheTagVersionStore>.Instance);

        byte[]? loaded = await cache2.GetAsync("vtx:session:qa1");
        loaded.Should().NotBeNull();
        Encoding.UTF8.GetString(loaded!).Should().Be("{\"role\":\"ADMIN\",\"company\":2}");

        await cache2.RefreshAsync("vtx:session:qa1");
        (await cache2.GetAsync("vtx:session:qa1")).Should().NotBeNull();

        var versions = await tags2.GetVersionsAsync(new[] { "browser:units", "browser:unseen" });
        versions["browser:units"].Should().Be(2);
        versions["browser:unseen"].Should().Be(0);

        await cache2.RemoveAsync("vtx:session:qa1");
        (await cache2.GetAsync("vtx:session:qa1")).Should().BeNull();
    }

    [Fact]
    public async Task PostgresOutboxMessageBus_PersistsOutboxEntries_AndProcessorDispatchesHandler()
    {
        string dbName = "vtx_outbox_" + Guid.NewGuid().ToString("N");
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<VortexDbContext>(o => o.UseInMemoryDatabase(dbName));

        var handledPayloads = new List<DispatchNotificationCommand>();
        var handlerMock = new Mock<IMessageHandler<DispatchNotificationCommand>>();
        handlerMock
            .Setup(h => h.HandleAsync(It.IsAny<DispatchNotificationCommand>(), It.IsAny<CancellationToken>()))
            .Callback<DispatchNotificationCommand, CancellationToken>((cmd, _) => handledPayloads.Add(cmd))
            .Returns(Task.CompletedTask);
        services.AddSingleton(handlerMock.Object);

        var envMock = new Mock<IHostEnvironment>();
        envMock.SetupGet(e => e.EnvironmentName).Returns("QA");
        services.AddSingleton(envMock.Object);
        services.AddSingleton(NullLogger<OutboxProcessorBackgroundService>.Instance);
        services.AddSingleton<OutboxProcessorBackgroundService>();
        services.AddSingleton<IMessageBus>(sp => new PostgresOutboxMessageBus(
            sp.GetRequiredService<IServiceScopeFactory>(),
            sp.GetRequiredService<OutboxProcessorBackgroundService>(),
            NullLogger<PostgresOutboxMessageBus>.Instance));

        await using var provider = services.BuildServiceProvider();
        var bus = provider.GetRequiredService<IMessageBus>();
        var processor = provider.GetRequiredService<OutboxProcessorBackgroundService>();

        var immediateCmd = new DispatchNotificationCommand(1, 10, "QA Alert", "Outbox test body", "INFO");
        var delayedCmd = new DispatchNotificationCommand(1, 10, "Future Alert", "Delayed body", "INFO");

        await bus.PublishAsync(immediateCmd);
        await bus.ScheduleAsync(delayedCmd, TimeSpan.FromHours(1));

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var rows = await db.OutboxMessages.IgnoreQueryFilters().OrderBy(m => m.Id).ToListAsync();
            rows.Should().HaveCount(2);
            rows[0].DestinationQueue.Should().Be("publish");
            rows[0].Status.Should().Be("Pending");
            rows[1].DestinationQueue.Should().Be("schedule");
            rows[1].ScheduledAtUtc.Should().BeAfter(DateTime.UtcNow.AddMinutes(50));
        }

        int processed = await processor.ProcessPendingBatchAsync();
        processed.Should().Be(1);
        handledPayloads.Should().ContainSingle(c => c.Title == "QA Alert");

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var rows = await db.OutboxMessages.IgnoreQueryFilters().OrderBy(m => m.Id).ToListAsync();
            rows[0].Status.Should().Be("Dispatched");
            rows[0].DispatchedAtUtc.Should().NotBeNull();
            rows[1].Status.Should().Be("Pending");
        }
    }
}
