using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Transactional Outbox pattern message entity.
/// Stored in schema "Messaging" under table "OutboxMessages".
/// Guaranteed at-least-once delivery with audit traceability.
/// </summary>
public class OutboxMessage : Entity<long>, IAuditableEntity, ISoftDeletable
{
    public string MessageType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public string DestinationQueue { get; set; } = "default";
    public string Status { get; set; } = "Pending"; // Pending, Dispatched, Failed
    public DateTime? ScheduledAtUtc { get; set; }
    public DateTime? DispatchedAtUtc { get; set; }
    public int RetryCount { get; set; }
    public string? LastError { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public OutboxMessage() { }

    public OutboxMessage(
        string messageType,
        string payloadJson,
        string destinationQueue = "default",
        DateTime? scheduledAtUtc = null)
    {
        MessageType = messageType;
        PayloadJson = payloadJson;
        DestinationQueue = destinationQueue;
        ScheduledAtUtc = scheduledAtUtc;
        Status = "Pending";
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = "SYSTEM";
    }
}
