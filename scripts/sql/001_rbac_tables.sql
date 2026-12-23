-- ==============================================================================
-- Vortex ERP — Role-Based Access Control (RBAC) Master Tables DDL
-- File: scripts/sql/001_rbac_tables.sql
-- Target: PostgreSQL 17 (vortex_db / Master schema)
-- Standard: GEMINI.md (PascalCase, 7-field audit signature, idempotent)
-- Execution: docker exec -i vortex-postgres psql -U vortex_user -d vortex_db -f /path/to/001_rbac_tables.sql
-- ==============================================================================

-- 1. Ensure Schema 'Master' Exists
CREATE SCHEMA IF NOT EXISTS "Master";

-- 2. System Users Column Updates (PasswordHash, FailedLoginCount, LockoutEndUtc, LastLoginAtUtc)
CREATE TABLE IF NOT EXISTS "Master"."SystemUsers" (
    "Id" SERIAL PRIMARY KEY,
    "Username" character varying(50) NOT NULL,
    "Email" character varying(100) NOT NULL,
    "FullName" character varying(150) NOT NULL,
    "PasswordHash" character varying(255) NOT NULL,
    "DefaultCompanyId" integer NOT NULL DEFAULT 1,
    "IsSuperAdmin" boolean NOT NULL DEFAULT false,
    "IsActive" boolean NOT NULL DEFAULT true,
    "FailedLoginCount" integer NOT NULL DEFAULT 0,
    "LockoutEndUtc" timestamp with time zone NULL,
    "LastLoginAtUtc" timestamp with time zone NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "CreatedBy" character varying(100) NOT NULL DEFAULT 'SYSTEM'::character varying,
    "UpdatedAtUtc" timestamp with time zone NULL,
    "UpdatedBy" character varying(100) NULL,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeletedAtUtc" timestamp with time zone NULL,
    "DeletedBy" character varying(100) NULL
);

ALTER TABLE "Master"."SystemUsers" 
    ADD COLUMN IF NOT EXISTS "PasswordHash" character varying(255) NOT NULL DEFAULT '',
    ADD COLUMN IF NOT EXISTS "FailedLoginCount" integer NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS "LockoutEndUtc" timestamp with time zone NULL,
    ADD COLUMN IF NOT EXISTS "LastLoginAtUtc" timestamp with time zone NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "IX_SystemUsers_Username" 
    ON "Master"."SystemUsers" ("Username") 
    WHERE "IsDeleted" = false;

CREATE INDEX IF NOT EXISTS "IX_SystemUsers_IsDeleted" 
    ON "Master"."SystemUsers" ("IsDeleted");

-- 3. Menu Navigation Nodes Column Updates (ScreenKey)
CREATE TABLE IF NOT EXISTS "Master"."MenuNavigationNodes" (
    "Id" SERIAL PRIMARY KEY,
    "Code" character varying(100) NOT NULL,
    "ParentId" integer NULL,
    "TitleEn" character varying(150) NOT NULL,
    "TitleEs" character varying(150) NOT NULL,
    "Icon" character varying(50) NOT NULL,
    "CanonicalScreenKey" character varying(100) NULL,
    "ScreenKey" character varying(150) NULL,
    "RoutePath" character varying(150) NULL,
    "DisplayOrder" integer NOT NULL DEFAULT 1,
    "RequiredPermission" character varying(100) NULL,
    "Domain" character varying(50) NOT NULL DEFAULT 'Fleet'::character varying,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAtUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "CreatedBy" character varying(100) NOT NULL DEFAULT 'SYSTEM'::character varying,
    "UpdatedAtUtc" timestamp with time zone NULL,
    "UpdatedBy" character varying(100) NULL,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeletedAtUtc" timestamp with time zone NULL,
    "DeletedBy" character varying(100) NULL
);

ALTER TABLE "Master"."MenuNavigationNodes" 
    ADD COLUMN IF NOT EXISTS "ScreenKey" character varying(150) NULL;

-- Synchronize ScreenKey from CanonicalScreenKey where ScreenKey is NULL
UPDATE "Master"."MenuNavigationNodes" 
SET "ScreenKey" = "CanonicalScreenKey" 
WHERE "ScreenKey" IS NULL AND "CanonicalScreenKey" IS NOT NULL;

CREATE INDEX IF NOT EXISTS "IX_MenuNavigationNodes_ScreenKey" 
    ON "Master"."MenuNavigationNodes" ("ScreenKey") 
    WHERE "ScreenKey" IS NOT NULL AND "IsDeleted" = false;

CREATE INDEX IF NOT EXISTS "IX_MenuNavigationNodes_CanonicalScreenKey" 
    ON "Master"."MenuNavigationNodes" ("CanonicalScreenKey") 
    WHERE "CanonicalScreenKey" IS NOT NULL AND "IsDeleted" = false;

CREATE INDEX IF NOT EXISTS "IX_MenuNavigationNodes_ParentId" 
    ON "Master"."MenuNavigationNodes" ("ParentId");

CREATE INDEX IF NOT EXISTS "IX_MenuNavigationNodes_IsDeleted" 
    ON "Master"."MenuNavigationNodes" ("IsDeleted");

-- 4. Role Menu Permissions Table Updates (CanView, CanCreate, CanUpdate, CanDelete, CanExport, CanExecute, CompanyId)
CREATE TABLE IF NOT EXISTS "Master"."RoleMenuPermissions" (
    "Id" SERIAL PRIMARY KEY,
    "RoleId" integer NOT NULL,
    "MenuNodeId" integer NOT NULL,
    "CompanyId" integer NULL,
    "CanView" boolean NOT NULL DEFAULT true,
    "CanCreate" boolean NOT NULL DEFAULT false,
    "CanUpdate" boolean NOT NULL DEFAULT false,
    "CanDelete" boolean NOT NULL DEFAULT false,
    "CanExport" boolean NOT NULL DEFAULT false,
    "CanExecute" boolean NOT NULL DEFAULT false,
    "CreatedAtUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "CreatedBy" character varying(100) NOT NULL DEFAULT 'SYSTEM'::character varying,
    "UpdatedAtUtc" timestamp with time zone NULL,
    "UpdatedBy" character varying(100) NULL,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeletedAtUtc" timestamp with time zone NULL,
    "DeletedBy" character varying(100) NULL
);

ALTER TABLE "Master"."RoleMenuPermissions" 
    ADD COLUMN IF NOT EXISTS "CompanyId" integer NULL,
    ADD COLUMN IF NOT EXISTS "CanCreate" boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS "CanUpdate" boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS "CanDelete" boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS "CanExport" boolean NOT NULL DEFAULT false;

CREATE INDEX IF NOT EXISTS "IX_RoleMenuPermissions_RoleId_CompanyId" 
    ON "Master"."RoleMenuPermissions" ("RoleId", "CompanyId");

CREATE INDEX IF NOT EXISTS "IX_RoleMenuPermissions_MenuNodeId" 
    ON "Master"."RoleMenuPermissions" ("MenuNodeId");

CREATE INDEX IF NOT EXISTS "IX_RoleMenuPermissions_IsDeleted" 
    ON "Master"."RoleMenuPermissions" ("IsDeleted");

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_RoleMenuPermissions_SecurityRoles_RoleId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."RoleMenuPermissions"
            ADD CONSTRAINT "FK_RoleMenuPermissions_SecurityRoles_RoleId"
            FOREIGN KEY ("RoleId") REFERENCES "Master"."SecurityRoles" ("Id") ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_RoleMenuPermissions_MenuNavigationNodes_MenuNodeId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."RoleMenuPermissions"
            ADD CONSTRAINT "FK_RoleMenuPermissions_MenuNavigationNodes_MenuNodeId"
            FOREIGN KEY ("MenuNodeId") REFERENCES "Master"."MenuNavigationNodes" ("Id") ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_RoleMenuPermissions_Companies_CompanyId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."RoleMenuPermissions"
            ADD CONSTRAINT "FK_RoleMenuPermissions_Companies_CompanyId"
            FOREIGN KEY ("CompanyId") REFERENCES "Master"."Companies" ("Id") ON DELETE CASCADE;
    END IF;
END $$;

-- 5. User Permission Overrides Table (UserId, CompanyId, MenuNodeId, Permission, IsGranted)
CREATE TABLE IF NOT EXISTS "Master"."UserPermissionOverrides" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" integer NOT NULL,
    "CompanyId" integer NULL,
    "MenuNodeId" integer NULL,
    "Permission" character varying(50) NOT NULL,
    "IsGranted" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "CreatedBy" character varying(100) NOT NULL DEFAULT 'SYSTEM'::character varying,
    "UpdatedAtUtc" timestamp with time zone NULL,
    "UpdatedBy" character varying(100) NULL,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeletedAtUtc" timestamp with time zone NULL,
    "DeletedBy" character varying(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_UserPermissionOverrides_UserId_CompanyId" 
    ON "Master"."UserPermissionOverrides" ("UserId", "CompanyId");

CREATE INDEX IF NOT EXISTS "IX_UserPermissionOverrides_MenuNodeId" 
    ON "Master"."UserPermissionOverrides" ("MenuNodeId");

CREATE INDEX IF NOT EXISTS "IX_UserPermissionOverrides_Permission" 
    ON "Master"."UserPermissionOverrides" ("Permission");

CREATE INDEX IF NOT EXISTS "IX_UserPermissionOverrides_IsDeleted" 
    ON "Master"."UserPermissionOverrides" ("IsDeleted");

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_UserPermissionOverrides_SystemUsers_UserId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."UserPermissionOverrides"
            ADD CONSTRAINT "FK_UserPermissionOverrides_SystemUsers_UserId"
            FOREIGN KEY ("UserId") REFERENCES "Master"."SystemUsers" ("Id") ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_UserPermissionOverrides_Companies_CompanyId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."UserPermissionOverrides"
            ADD CONSTRAINT "FK_UserPermissionOverrides_Companies_CompanyId"
            FOREIGN KEY ("CompanyId") REFERENCES "Master"."Companies" ("Id") ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_UserPermissionOverrides_MenuNavigationNodes_MenuNodeId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."UserPermissionOverrides"
            ADD CONSTRAINT "FK_UserPermissionOverrides_MenuNavigationNodes_MenuNodeId"
            FOREIGN KEY ("MenuNodeId") REFERENCES "Master"."MenuNavigationNodes" ("Id") ON DELETE CASCADE;
    END IF;
END $$;

-- 6. API Route Permission Maps Table (RoutePrefix, MenuNodeId, HttpMethod, RequiredPermission)
CREATE TABLE IF NOT EXISTS "Master"."ApiRoutePermissionMaps" (
    "Id" SERIAL PRIMARY KEY,
    "RoutePrefix" character varying(200) NOT NULL,
    "MenuNodeId" integer NOT NULL,
    "HttpMethod" character varying(10) NULL,
    "RequiredPermission" character varying(50) NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAtUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "CreatedBy" character varying(100) NOT NULL DEFAULT 'SYSTEM'::character varying,
    "UpdatedAtUtc" timestamp with time zone NULL,
    "UpdatedBy" character varying(100) NULL,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeletedAtUtc" timestamp with time zone NULL,
    "DeletedBy" character varying(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_ApiRoutePermissionMaps_RoutePrefix" 
    ON "Master"."ApiRoutePermissionMaps" ("RoutePrefix");

CREATE INDEX IF NOT EXISTS "IX_ApiRoutePermissionMaps_MenuNodeId" 
    ON "Master"."ApiRoutePermissionMaps" ("MenuNodeId");

CREATE INDEX IF NOT EXISTS "IX_ApiRoutePermissionMaps_IsActive" 
    ON "Master"."ApiRoutePermissionMaps" ("IsActive");

CREATE INDEX IF NOT EXISTS "IX_ApiRoutePermissionMaps_IsDeleted" 
    ON "Master"."ApiRoutePermissionMaps" ("IsDeleted");

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_ApiRoutePermissionMaps_MenuNavigationNodes_MenuNodeId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."ApiRoutePermissionMaps"
            ADD CONSTRAINT "FK_ApiRoutePermissionMaps_MenuNavigationNodes_MenuNodeId"
            FOREIGN KEY ("MenuNodeId") REFERENCES "Master"."MenuNavigationNodes" ("Id") ON DELETE CASCADE;
    END IF;
END $$;

-- 7. User Refresh Tokens Table (UserId, Token, ExpiresAtUtc, IsRevoked, RevokedAtUtc, ReplacedByToken)
CREATE TABLE IF NOT EXISTS "Master"."UserRefreshTokens" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" integer NOT NULL,
    "Token" character varying(500) NOT NULL,
    "ExpiresAtUtc" timestamp with time zone NOT NULL,
    "IsRevoked" boolean NOT NULL DEFAULT false,
    "RevokedAtUtc" timestamp with time zone NULL,
    "ReplacedByToken" character varying(500) NULL,
    "CreatedByIp" character varying(100) NULL,
    "RevokedByIp" character varying(100) NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "CreatedBy" character varying(100) NOT NULL DEFAULT 'SYSTEM'::character varying,
    "UpdatedAtUtc" timestamp with time zone NULL,
    "UpdatedBy" character varying(100) NULL,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeletedAtUtc" timestamp with time zone NULL,
    "DeletedBy" character varying(100) NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_UserRefreshTokens_Token" 
    ON "Master"."UserRefreshTokens" ("Token");

CREATE INDEX IF NOT EXISTS "IX_UserRefreshTokens_UserId" 
    ON "Master"."UserRefreshTokens" ("UserId");

CREATE INDEX IF NOT EXISTS "IX_UserRefreshTokens_ExpiresAtUtc" 
    ON "Master"."UserRefreshTokens" ("ExpiresAtUtc");

CREATE INDEX IF NOT EXISTS "IX_UserRefreshTokens_IsRevoked" 
    ON "Master"."UserRefreshTokens" ("IsRevoked");

CREATE INDEX IF NOT EXISTS "IX_UserRefreshTokens_IsDeleted" 
    ON "Master"."UserRefreshTokens" ("IsDeleted");

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_UserRefreshTokens_SystemUsers_UserId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."UserRefreshTokens"
            ADD CONSTRAINT "FK_UserRefreshTokens_SystemUsers_UserId"
            FOREIGN KEY ("UserId") REFERENCES "Master"."SystemUsers" ("Id") ON DELETE CASCADE;
    END IF;
END $$;

-- 8. Security Audit Logs Table (UserId, Username, CompanyId, ScreenKey, Action, HttpMethod, Route, StatusCode, IpAddress, TimestampUtc, Details)
CREATE TABLE IF NOT EXISTS "Master"."SecurityAuditLogs" (
    "Id" BIGSERIAL PRIMARY KEY,
    "UserId" integer NULL,
    "Username" character varying(100) NULL,
    "CompanyId" integer NULL,
    "ScreenKey" character varying(150) NULL,
    "Action" character varying(100) NOT NULL,
    "HttpMethod" character varying(10) NULL,
    "Route" character varying(250) NULL,
    "StatusCode" integer NOT NULL DEFAULT 0,
    "IpAddress" character varying(100) NULL,
    "UserAgent" character varying(500) NULL,
    "TimestampUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "Details" text NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL DEFAULT (timezone('utc'::text, now())),
    "CreatedBy" character varying(100) NOT NULL DEFAULT 'SYSTEM'::character varying,
    "UpdatedAtUtc" timestamp with time zone NULL,
    "UpdatedBy" character varying(100) NULL,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeletedAtUtc" timestamp with time zone NULL,
    "DeletedBy" character varying(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_UserId" 
    ON "Master"."SecurityAuditLogs" ("UserId");

CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_CompanyId" 
    ON "Master"."SecurityAuditLogs" ("CompanyId");

CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_TimestampUtc" 
    ON "Master"."SecurityAuditLogs" ("TimestampUtc");

CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_Action" 
    ON "Master"."SecurityAuditLogs" ("Action");

CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_ScreenKey" 
    ON "Master"."SecurityAuditLogs" ("ScreenKey");

CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_IsDeleted" 
    ON "Master"."SecurityAuditLogs" ("IsDeleted");

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_SecurityAuditLogs_SystemUsers_UserId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."SecurityAuditLogs"
            ADD CONSTRAINT "FK_SecurityAuditLogs_SystemUsers_UserId"
            FOREIGN KEY ("UserId") REFERENCES "Master"."SystemUsers" ("Id") ON DELETE SET NULL;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_SecurityAuditLogs_Companies_CompanyId'
          AND table_schema = 'Master'
    ) THEN
        ALTER TABLE "Master"."SecurityAuditLogs"
            ADD CONSTRAINT "FK_SecurityAuditLogs_Companies_CompanyId"
            FOREIGN KEY ("CompanyId") REFERENCES "Master"."Companies" ("Id") ON DELETE SET NULL;
    END IF;
END $$;

-- 9. Optimization Indexes for UserCompanyAccesses & UserRoleAssignments
CREATE INDEX IF NOT EXISTS "IX_UserCompanyAccesses_UserId_CompanyId" 
    ON "Master"."UserCompanyAccesses" ("UserId", "CompanyId");

CREATE INDEX IF NOT EXISTS "IX_UserCompanyAccesses_IsDeleted" 
    ON "Master"."UserCompanyAccesses" ("IsDeleted");

CREATE INDEX IF NOT EXISTS "IX_UserRoleAssignments_UserId_RoleId" 
    ON "Master"."UserRoleAssignments" ("UserId", "RoleId");

CREATE INDEX IF NOT EXISTS "IX_UserRoleAssignments_IsDeleted" 
    ON "Master"."UserRoleAssignments" ("IsDeleted");

-- 10. Resynchronize Identity Sequences for Seeded Master Tables
SELECT setval(pg_get_serial_sequence('"Master"."MenuNavigationNodes"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."MenuNavigationNodes";
SELECT setval(pg_get_serial_sequence('"Master"."SystemUsers"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."SystemUsers";
SELECT setval(pg_get_serial_sequence('"Master"."SecurityRoles"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."SecurityRoles";
SELECT setval(pg_get_serial_sequence('"Master"."RoleMenuPermissions"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."RoleMenuPermissions";
SELECT setval(pg_get_serial_sequence('"Master"."UserCompanyAccesses"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."UserCompanyAccesses";
SELECT setval(pg_get_serial_sequence('"Master"."UserRoleAssignments"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."UserRoleAssignments";
SELECT setval(pg_get_serial_sequence('"Master"."UserPermissionOverrides"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."UserPermissionOverrides";
SELECT setval(pg_get_serial_sequence('"Master"."ApiRoutePermissionMaps"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."ApiRoutePermissionMaps";
SELECT setval(pg_get_serial_sequence('"Master"."UserRefreshTokens"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."UserRefreshTokens";
SELECT setval(pg_get_serial_sequence('"Master"."SecurityAuditLogs"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."SecurityAuditLogs";
SELECT setval(pg_get_serial_sequence('"Master"."Companies"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."Companies";

