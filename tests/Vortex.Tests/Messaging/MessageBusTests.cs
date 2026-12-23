using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Common.Communications;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Communications;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Messaging;
using Vortex.Infrastructure.Messaging.Handlers;
using Xunit;

namespace Vortex.Tests.Messaging;

public class MessageBusTests
{
    private static (IServiceProvider Provider, Channel<QueuedMessage> Channel) CreateTestHost()
    {
        var services = new ServiceCollection();

        var dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"MessagingTestDb_{Guid.NewGuid()}")
            .Options;

        services.AddSingleton(new VortexDbContext(dbOptions));

        var channel = Channel.CreateBounded<QueuedMessage>(new BoundedChannelOptions(500)
        {
            FullMode = BoundedChannelFullMode.Wait
        });

        services.AddSingleton(channel);
        services.AddSingleton<IMessageBus, InMemoryMessageBus>();
        services.AddSingleton<IEmailSender, InMemoryEmailSender>();
        services.AddLogging();

        services.AddScoped<IMessageHandler<RecordSecurityAuditLogCommand>, SecurityAuditLogHandler>();
        services.AddScoped<IMessageHandler<SendTransactionalEmailCommand>, SendTransactionalEmailHandler>();
        services.AddScoped<IMessageHandler<DispatchNotificationCommand>, DispatchNotificationHandler>();

        var sp = services.BuildServiceProvider();
        return (sp, channel);
    }

    [Fact]
    public async Task PublishAsync_EnqueuesMessage_AndCanBeReadFromChannel()
    {
        var (sp, channel) = CreateTestHost();
        var bus = sp.GetRequiredService<IMessageBus>();

        var command = new DispatchNotificationCommand(
            UserId: 42,
            CompanyId: 1,
            Title: "Inspection Alert",
            Message: "Unit 304 passed physical-mechanical inspection.",
            Severity: "Info");

        await bus.PublishAsync(command);

        channel.Reader.TryRead(out var queued).Should().BeTrue();
        queued!.Message.Should().BeOfType<DispatchNotificationCommand>();
        var readCommand = (DispatchNotificationCommand)queued.Message;
        readCommand.UserId.Should().Be(42);
        readCommand.Title.Should().Be("Inspection Alert");
    }

    [Fact]
    public async Task SendAsync_EnqueuesCommand_AndExecutesHandlerSuccessfully()
    {
        var (sp, channel) = CreateTestHost();
        var bus = sp.GetRequiredService<IMessageBus>();

        var emailCommand = new SendTransactionalEmailCommand(
            ToEmail: "auditor@vortex.mx",
            Subject: "Weekly Fuel Reconciliation Report",
            BodyHtml: "<p>Report content</p>");

        await bus.SendAsync(emailCommand);

        channel.Reader.TryRead(out var queued).Should().BeTrue();
        queued!.Message.Should().BeOfType<SendTransactionalEmailCommand>();

        // Process directly through handler
        using var scope = sp.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<IMessageHandler<SendTransactionalEmailCommand>>();

        var act = async () => await handler.HandleAsync(emailCommand);
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SecurityAuditLogHandler_PersistsSecurityAuditLogEntity_ToDatabase()
    {
        var (sp, _) = CreateTestHost();
        var db = sp.GetRequiredService<VortexDbContext>();

        var command = new RecordSecurityAuditLogCommand(
            UserId: 10,
            Username: "driver.supervisor",
            CompanyId: 2,
            Action: "APPROVE_WORK_ORDER",
            StatusCode: 200,
            HttpMethod: "POST",
            Route: "/api/v1/workshop/work-orders/42/approve",
            IpAddress: "192.168.1.100",
            Details: "Approved emergency brake repair.",
            TimestampUtc: DateTime.UtcNow);

        using (var scope = sp.CreateScope())
        {
            var handler = scope.ServiceProvider.GetRequiredService<IMessageHandler<RecordSecurityAuditLogCommand>>();
            await handler.HandleAsync(command);
        }

        var savedEntry = await db.SecurityAuditLogs.FirstOrDefaultAsync(l => l.UserId == 10 && l.Action == "APPROVE_WORK_ORDER");
        savedEntry.Should().NotBeNull();
        savedEntry!.Route.Should().Be("/api/v1/workshop/work-orders/42/approve");
        savedEntry.StatusCode.Should().Be(200);
        savedEntry.CreatedBy.Should().Be("driver.supervisor");
        savedEntry.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void OutboxMessage_ImplementsProperStructure_AndAuditFields()
    {
        string payload = JsonSerializer.Serialize(new { test = 123 });
        var outbox = new OutboxMessage("TestCommand", payload, "critical", DateTime.UtcNow.AddMinutes(5));

        outbox.MessageType.Should().Be("TestCommand");
        outbox.PayloadJson.Should().Be(payload);
        outbox.DestinationQueue.Should().Be("critical");
        outbox.Status.Should().Be("Pending");
        outbox.ScheduledAtUtc.Should().NotBeNull();
        outbox.RetryCount.Should().Be(0);
        outbox.CreatedBy.Should().Be("SYSTEM");
        outbox.IsDeleted.Should().BeFalse();
    }
}
