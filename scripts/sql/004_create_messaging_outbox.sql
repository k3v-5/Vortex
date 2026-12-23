-- ==============================================================================
-- 004_create_messaging_outbox.sql
-- Vortex ERP - Transactional Outbox Pattern Schema & Performance Indexes
-- ==============================================================================

CREATE SCHEMA IF NOT EXISTS "Messaging";

CREATE TABLE IF NOT EXISTS "Messaging"."OutboxMessages" (
    "Id" BIGSERIAL PRIMARY KEY,
    "MessageType" VARCHAR(256) NOT NULL,
    "PayloadJson" TEXT NOT NULL,
    "DestinationQueue" VARCHAR(128) NOT NULL DEFAULT 'default',
    "Status" VARCHAR(32) NOT NULL DEFAULT 'Pending',
    "ScheduledAtUtc" TIMESTAMP WITH TIME ZONE NULL,
    "DispatchedAtUtc" TIMESTAMP WITH TIME ZONE NULL,
    "RetryCount" INTEGER NOT NULL DEFAULT 0,
    "LastError" TEXT NULL,
    "CreatedAtUtc" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    "CreatedBy" VARCHAR(100) NOT NULL DEFAULT 'SYSTEM',
    "UpdatedAtUtc" TIMESTAMP WITH TIME ZONE NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAtUtc" TIMESTAMP WITH TIME ZONE NULL,
    "DeletedBy" VARCHAR(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_Messaging_OutboxMessages_Status_ScheduledAtUtc"
    ON "Messaging"."OutboxMessages" ("Status", "ScheduledAtUtc")
    WHERE "IsDeleted" = FALSE;
