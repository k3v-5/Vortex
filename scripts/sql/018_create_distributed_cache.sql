-- ==============================================================================
-- 018_create_distributed_cache.sql
-- Vortex ERP - Persistent PostgreSQL Distributed Cache & Tag Version Store
-- Idempotent DDL for host-local persistent caching without Valkey/Docker.
-- ==============================================================================

CREATE SCHEMA IF NOT EXISTS "Control";

CREATE TABLE IF NOT EXISTS "Control"."DistributedCacheEntries" (
    "Id" VARCHAR(449) PRIMARY KEY,
    "Value" BYTEA NOT NULL,
    "ExpiresAtTime" TIMESTAMPTZ NOT NULL,
    "SlidingExpirationInSeconds" BIGINT NULL,
    "AbsoluteExpiration" TIMESTAMPTZ NULL
);

CREATE INDEX IF NOT EXISTS "IX_Control_DistributedCacheEntries_ExpiresAtTime"
    ON "Control"."DistributedCacheEntries" ("ExpiresAtTime");

CREATE TABLE IF NOT EXISTS "Control"."CacheTagVersions" (
    "TagKey" VARCHAR(256) PRIMARY KEY,
    "Version" BIGINT NOT NULL DEFAULT 0,
    "UpdatedAtUtc" TIMESTAMPTZ NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC')
);
