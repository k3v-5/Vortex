using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Vortex.Application.Common.Caching;
using Vortex.Application.Common.Communications;
using Vortex.Infrastructure.Caching;
using Vortex.Infrastructure.Communications;
using Vortex.Infrastructure.Messaging;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public sealed class RealInfrastructureAdaptersTests
{
    [Fact]
    public async Task HybridCacheService_DistinguishesDefaultValues_BypassL1_AndPrefixVersioning()
    {
        var memory = new MemoryCache(new MemoryCacheOptions());
        var distributed = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var cache = new HybridCacheService(memory, distributed, NullLogger<HybridCacheService>.Instance);

        await cache.SetAsync("int-zero", 0, TimeSpan.FromMinutes(5));
        (await cache.GetAsync<int?>("int-zero")).Should().Be(0);

        await cache.SetAsync("bool-false", false, TimeSpan.FromMinutes(5));
        (await cache.GetAsync<bool?>("bool-false")).Should().BeFalse();

        var permKey = CacheKeyBuilder.BuildTenantKey(1, "permissions", "10");
        await cache.SetAsync(permKey, new[] { "Fleet.View" }, new CacheEntryOptions(TimeSpan.FromMinutes(5), BypassL1: true));
        memory.TryGetValue(permKey, out _).Should().BeFalse();
        (await cache.GetAsync<string[]>(permKey)).Should().Equal("Fleet.View");

        await cache.SetAsync("vtx:tag:a", "one", TimeSpan.FromMinutes(5));
        await cache.SetAsync("vtx:tag:b", "two", TimeSpan.FromMinutes(5));
        await cache.RemoveByPrefixAsync("vtx:tag:");
        (await cache.GetAsync<string>("vtx:tag:a")).Should().BeNull();
        (await cache.GetAsync<string>("vtx:tag:b")).Should().BeNull();
    }

    [Fact]
    public async Task SmtpEmailSender_SendsRealEmailOverLocalTcpSmtp_WithoutTlsOnPlainPort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var received = new StringBuilder();

        var serverTask = Task.Run(async () =>
        {
            using var client = await listener.AcceptTcpClientAsync();
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
            using var writer = new StreamWriter(stream, Encoding.ASCII, leaveOpen: true) { AutoFlush = true, NewLine = "\r\n" };

            await writer.WriteLineAsync("220 localhost ESMTP VortexTest");
            bool inData = false;
            while (true)
            {
                var line = await reader.ReadLineAsync();
                if (line is null) break;
                if (inData)
                {
                    if (line == ".")
                    {
                        inData = false;
                        await writer.WriteLineAsync("250 2.0.0 OK queued");
                    }
                    else
                    {
                        received.AppendLine(line);
                    }
                    continue;
                }
                if (line.StartsWith("EHLO", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("250-localhost");
                    await writer.WriteLineAsync("250 SIZE 10485760");
                }
                else if (line.StartsWith("MAIL FROM:", StringComparison.OrdinalIgnoreCase) ||
                         line.StartsWith("RCPT TO:", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("250 2.1.0 OK");
                }
                else if (line.Equals("DATA", StringComparison.OrdinalIgnoreCase))
                {
                    inData = true;
                    await writer.WriteLineAsync("354 Start mail input");
                }
                else if (line.Equals("QUIT", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("221 Bye");
                    break;
                }
                else
                {
                    await writer.WriteLineAsync("250 OK");
                }
            }
        });

        try
        {
            var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Email:Host"] = "127.0.0.1",
                ["Email:Port"] = port.ToString(),
                ["Email:StartTls"] = "false",
                ["Email:FromAddress"] = "noreply@vortex.mx"
            }).Build();

            var sender = new SmtpEmailSender(cfg, NullLogger<SmtpEmailSender>.Instance);
            var res = await sender.SendAsync(new EmailMessage("qa@vortex.mx", "Prueba SMTP real", "<p>Hola</p>"));

            res.IsSuccess.Should().BeTrue(res.Error);
            res.Value.ProviderMode.Should().Be("Smtp");
            await serverTask;
            received.ToString().Should().Contain("Prueba SMTP real");
        }
        finally
        {
            listener.Stop();
        }
    }

    [Fact]
    public async Task SmtpEmailSender_RejectsHeaderInjection_AndMissingHost()
    {
        var emptyCfg = new ConfigurationBuilder().Build();
        var sender = new SmtpEmailSender(emptyCfg, NullLogger<SmtpEmailSender>.Instance);

        var inj = await sender.SendAsync(new EmailMessage("qa@vortex.mx", "Bad\r\nBcc: evil@test.com", "<p>x</p>"));
        inj.IsFailure.Should().BeTrue();
        inj.ErrorCode.Should().Be("EMAIL_HEADER_INJECTION");

        var missing = await sender.SendAsync(new EmailMessage("qa@vortex.mx", "Ok", "<p>x</p>"));
        missing.IsFailure.Should().BeTrue();
        missing.ErrorCode.Should().Be("EMAIL_SMTP_NOT_CONFIGURED");
    }

    [Fact]
    public void OutboxProcessor_WhitelistsAllCommandsAndIntegrationEvents()
    {
        var field = typeof(OutboxProcessorBackgroundService).GetField(
            "AllowedContractTypes",
            System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        field.Should().NotBeNull();
        var map = (IReadOnlyDictionary<string, Type>)field!.GetValue(null)!;
        map.Values.Should().Contain(t => t.Name == "TelemetryPingReceivedEvent");
        map.Values.Should().Contain(t => t.Name == "TollCrossingSyncedEvent");
        map.Values.Should().Contain(t => t.Name == "SpeiDisbursementUpdatedEvent");
        map.Values.Should().Contain(t => t.Name == "EdiTransactionProcessedEvent");
    }
}
