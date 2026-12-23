-- ==============================================================================
-- Vortex Enterprise PostgreSQL 17 Performance Indexes
-- Eliminates sequential scans on security, tenancy, identity and core operations.
-- Idempotent: Uses IF NOT EXISTS.
-- Note: Run without transaction wrapping to allow CONCURRENT execution in production.
-- ==============================================================================

-- 1. Identity & Session Lookups
CREATE INDEX IF NOT EXISTS "IX_SystemUsers_Username_IsDeleted" 
    ON "Master"."SystemUsers" ("Username", "IsDeleted");

CREATE INDEX IF NOT EXISTS "IX_SystemUsers_DefaultCompanyId" 
    ON "Master"."SystemUsers" ("DefaultCompanyId");

CREATE INDEX IF NOT EXISTS "IX_UserRefreshTokens_Token_IsRevoked" 
    ON "Master"."UserRefreshTokens" ("Token", "IsRevoked");

-- 2. Security & RBAC Permission Evaluation
CREATE INDEX IF NOT EXISTS "IX_UserRoleAssignments_UserId_RoleId_CompanyId" 
    ON "Master"."UserRoleAssignments" ("UserId", "RoleId", "CompanyId");

CREATE INDEX IF NOT EXISTS "IX_UserCompanyAccesses_UserId_CompanyId" 
    ON "Master"."UserCompanyAccesses" ("UserId", "CompanyId");

CREATE INDEX IF NOT EXISTS "IX_RoleMenuPermissions_RoleId_MenuNodeId_CompanyId" 
    ON "Master"."RoleMenuPermissions" ("RoleId", "MenuNodeId", "CompanyId");

CREATE INDEX IF NOT EXISTS "IX_UserPermissionOverrides_UserId_CompanyId_MenuNodeId" 
    ON "Master"."UserPermissionOverrides" ("UserId", "CompanyId", "MenuNodeId");

CREATE INDEX IF NOT EXISTS "IX_ApiRoutePermissionMaps_RoutePrefix_IsActive" 
    ON "Master"."ApiRoutePermissionMaps" ("RoutePrefix", "IsActive");

-- 3. Tenancy Policies & Master Catalogs
CREATE INDEX IF NOT EXISTS "IX_TenantBusinessRules_CompanyId_RuleKey" 
    ON "Master"."TenantBusinessRules" ("CompanyId", "RuleKey");

CREATE INDEX IF NOT EXISTS "IX_StatusCatalog_CompanyId_Code" 
    ON "Master"."StatusCatalog" ("CompanyId", "Code");

-- 4. Security Audit Log Queries
CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_CompanyId_TimestampUtc" 
    ON "Master"."SecurityAuditLogs" ("CompanyId", "TimestampUtc" DESC);

CREATE INDEX IF NOT EXISTS "IX_SecurityAuditLogs_UserId_TimestampUtc" 
    ON "Master"."SecurityAuditLogs" ("UserId", "TimestampUtc" DESC);

-- 5. High-Frequency Fleet & Operational Queries
CREATE INDEX IF NOT EXISTS "IX_AssignmentOrders_CompanyId_Status" 
    ON "Fleet"."AssignmentOrders" ("CompanyId", "Status");

CREATE INDEX IF NOT EXISTS "IX_AssignmentOrders_CompanyId_Folio" 
    ON "Fleet"."AssignmentOrders" ("CompanyId", "Folio");

CREATE INDEX IF NOT EXISTS "IX_Units_CompanyId_EconomicNumber" 
    ON "Fleet"."Units" ("CompanyId", "EconomicNumber");

-- 6. High-Frequency Billing & Payroll Queries
CREATE INDEX IF NOT EXISTS "IX_Invoices_CompanyId_Folio" 
    ON "Billing"."Invoices" ("CompanyId", "Folio");

CREATE INDEX IF NOT EXISTS "IX_Invoices_CompanyId_Status" 
    ON "Billing"."Invoices" ("CompanyId", "Status");

CREATE INDEX IF NOT EXISTS "IX_Invoices_CompanyId_ClientId" 
    ON "Billing"."Invoices" ("CompanyId", "ClientId");

CREATE INDEX IF NOT EXISTS "IX_PayrollPeriods_CompanyId_Status" 
    ON "Payroll"."PayrollPeriods" ("CompanyId", "Status");

CREATE INDEX IF NOT EXISTS "IX_PayrollPeriods_CompanyId_Code" 
    ON "Payroll"."PayrollPeriods" ("CompanyId", "Code");
