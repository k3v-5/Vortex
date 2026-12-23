-- ==============================================================================
-- Vortex ERP: Screen Diagnostics, Contextual Copilot & Multi-Tenant Support
-- ==============================================================================

CREATE SCHEMA IF NOT EXISTS "Master";

CREATE TABLE IF NOT EXISTS "Master"."ScreenValidationTelemetries" (
    "Id" SERIAL CONSTRAINT "PK_ScreenValidationTelemetries" PRIMARY KEY,
    "CompanyId" INT NOT NULL,
    "UserId" INT NOT NULL,
    "ScreenKey" VARCHAR(180) NOT NULL,
    "FieldName" VARCHAR(120) NOT NULL,
    "FieldLabel" VARCHAR(180) NOT NULL DEFAULT '',
    "RuleType" VARCHAR(60) NOT NULL DEFAULT 'REQUIRED',
    "ErrorCode" VARCHAR(40) NOT NULL DEFAULT 'VAL-001',
    "Severity" VARCHAR(30) NOT NULL DEFAULT 'ERROR',
    "ErrorMessage" TEXT NOT NULL DEFAULT '',
    "WasResolvedAtTier1" BOOLEAN NOT NULL DEFAULT FALSE,
    "WasEscalatedToChat" BOOLEAN NOT NULL DEFAULT FALSE,
    "OccurredAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedBy" VARCHAR(100) NOT NULL DEFAULT 'SYSTEM',
    "UpdatedAtUtc" TIMESTAMPTZ NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAtUtc" TIMESTAMPTZ NULL,
    "DeletedBy" VARCHAR(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_ScreenValidationTelemetries_CompanyId_ScreenKey_FieldName"
    ON "Master"."ScreenValidationTelemetries" ("CompanyId", "ScreenKey", "FieldName");

CREATE TABLE IF NOT EXISTS "Master"."ScreenKnowledgeEntries" (
    "Id" SERIAL CONSTRAINT "PK_ScreenKnowledgeEntries" PRIMARY KEY,
    "CompanyId" INT NOT NULL,
    "ScreenKey" VARCHAR(180) NOT NULL,
    "Domain" VARCHAR(60) NOT NULL DEFAULT 'Fleet',
    "TopicCode" VARCHAR(100) NOT NULL,
    "QuestionPattern" TEXT NOT NULL DEFAULT '',
    "OfficialGuidanceEn" TEXT NOT NULL DEFAULT '',
    "RequiredFieldsChecklistJson" TEXT NOT NULL DEFAULT '[]',
    "CommonValidationFixesJson" TEXT NOT NULL DEFAULT '[]',
    "SourceAuditedMessageId" INT NULL,
    "IsCompanyVerifiedOverride" BOOLEAN NOT NULL DEFAULT FALSE,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedBy" VARCHAR(100) NOT NULL DEFAULT 'SYSTEM',
    "UpdatedAtUtc" TIMESTAMPTZ NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAtUtc" TIMESTAMPTZ NULL,
    "DeletedBy" VARCHAR(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_ScreenKnowledgeEntries_CompanyId_ScreenKey_TopicCode"
    ON "Master"."ScreenKnowledgeEntries" ("CompanyId", "ScreenKey", "TopicCode");

CREATE TABLE IF NOT EXISTS "Master"."SupportChatSessions" (
    "Id" SERIAL CONSTRAINT "PK_SupportChatSessions" PRIMARY KEY,
    "CompanyId" INT NOT NULL,
    "UserId" INT NOT NULL,
    "Username" VARCHAR(100) NOT NULL DEFAULT '',
    "UserFullName" VARCHAR(180) NOT NULL DEFAULT '',
    "AssignedExecutiveUserId" INT NULL,
    "AssignedExecutiveName" VARCHAR(180) NULL,
    "ScreenKey" VARCHAR(180) NOT NULL,
    "ScreenTitle" VARCHAR(200) NOT NULL DEFAULT '',
    "Subject" VARCHAR(300) NOT NULL DEFAULT '',
    "CurrentTier" VARCHAR(40) NOT NULL DEFAULT 'TIER2_AI_COPILOT',
    "Status" VARCHAR(40) NOT NULL DEFAULT 'AI_ACTIVE',
    "Priority" VARCHAR(30) NOT NULL DEFAULT 'NORMAL',
    "EscalationReason" TEXT NULL,
    "ActiveScreenErrorsSnapshotJson" TEXT NOT NULL DEFAULT '[]',
    "ActiveUserPermissionsSnapshotJson" TEXT NOT NULL DEFAULT '{}',
    "UserCsatRating" INT NULL,
    "UserFeedbackComment" TEXT NULL,
    "UserRatedAtUtc" TIMESTAMPTZ NULL,
    "CompanyLlmQualityRating" INT NULL,
    "CompanyLlmEvaluationTag" VARCHAR(60) NULL,
    "CompanyLlmAuditNotes" TEXT NULL,
    "AuditedByExecutiveUserId" INT NULL,
    "CompanyAuditedAtUtc" TIMESTAMPTZ NULL,
    "LastActivityAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "EscalatedAtUtc" TIMESTAMPTZ NULL,
    "ResolvedAtUtc" TIMESTAMPTZ NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedBy" VARCHAR(100) NOT NULL DEFAULT 'SYSTEM',
    "UpdatedAtUtc" TIMESTAMPTZ NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAtUtc" TIMESTAMPTZ NULL,
    "DeletedBy" VARCHAR(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_SupportChatSessions_CompanyId_UserId_Status"
    ON "Master"."SupportChatSessions" ("CompanyId", "UserId", "Status");

CREATE INDEX IF NOT EXISTS "IX_SupportChatSessions_CompanyId_Status_Priority"
    ON "Master"."SupportChatSessions" ("CompanyId", "Status", "Priority");

CREATE TABLE IF NOT EXISTS "Master"."SupportChatMessages" (
    "Id" SERIAL CONSTRAINT "PK_SupportChatMessages" PRIMARY KEY,
    "CompanyId" INT NOT NULL,
    "SessionId" INT NOT NULL CONSTRAINT "FK_SupportChatMessages_SupportChatSessions_SessionId"
        REFERENCES "Master"."SupportChatSessions" ("Id") ON DELETE CASCADE,
    "SenderType" VARCHAR(40) NOT NULL DEFAULT 'USER',
    "SenderUserId" INT NULL,
    "SenderDisplayName" VARCHAR(180) NOT NULL DEFAULT '',
    "MessageText" TEXT NOT NULL DEFAULT '',
    "SanitizedScreenContextJson" TEXT NOT NULL DEFAULT '{}',
    "AiProviderName" VARCHAR(80) NULL,
    "AiConfidenceScore" NUMERIC(18, 4) NULL,
    "AiLatencyMs" INT NULL,
    "MatchedRuleOrKnowledgeCode" VARCHAR(100) NULL,
    "IsHelpfulByUser" BOOLEAN NULL,
    "UserReactionNote" TEXT NULL,
    "CompanyMessageGrade" INT NULL,
    "CompanyDiagnosticTag" VARCHAR(60) NULL,
    "CorrectedOfficialAnswer" TEXT NULL,
    "SentAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedBy" VARCHAR(100) NOT NULL DEFAULT 'SYSTEM',
    "UpdatedAtUtc" TIMESTAMPTZ NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAtUtc" TIMESTAMPTZ NULL,
    "DeletedBy" VARCHAR(100) NULL
);

CREATE INDEX IF NOT EXISTS "IX_SupportChatMessages_CompanyId_SessionId_SentAtUtc"
    ON "Master"."SupportChatMessages" ("CompanyId", "SessionId", "SentAtUtc");

CREATE TABLE IF NOT EXISTS "Master"."TenantCopilotSettings" (
    "Id" SERIAL CONSTRAINT "PK_TenantCopilotSettings" PRIMARY KEY,
    "CompanyId" INT NOT NULL,
    "ActiveProvider" VARCHAR(60) NOT NULL DEFAULT 'LOCAL_RULE_ENGINE',
    "ModelName" VARCHAR(120) NOT NULL DEFAULT 'vortex-rule-copilot-v1',
    "EndpointUrl" VARCHAR(400) NULL,
    "ConfidenceThreshold" NUMERIC(18, 4) NOT NULL DEFAULT 0.7000,
    "MaxAiTurnsBeforeEscalation" INT NOT NULL DEFAULT 4,
    "AutoEscalateOnNegativeFeedback" BOOLEAN NOT NULL DEFAULT TRUE,
    "AutoEscalateOnProviderOffline" BOOLEAN NOT NULL DEFAULT TRUE,
    "SystemPromptTemplate" TEXT NOT NULL DEFAULT '',
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedBy" VARCHAR(100) NOT NULL DEFAULT 'SYSTEM',
    "UpdatedAtUtc" TIMESTAMPTZ NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAtUtc" TIMESTAMPTZ NULL,
    "DeletedBy" VARCHAR(100) NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_TenantCopilotSettings_CompanyId"
    ON "Master"."TenantCopilotSettings" ("CompanyId");

SELECT setval(pg_get_serial_sequence('"Master"."ScreenValidationTelemetries"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."ScreenValidationTelemetries";
SELECT setval(pg_get_serial_sequence('"Master"."ScreenKnowledgeEntries"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."ScreenKnowledgeEntries";
SELECT setval(pg_get_serial_sequence('"Master"."SupportChatSessions"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."SupportChatSessions";
SELECT setval(pg_get_serial_sequence('"Master"."SupportChatMessages"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."SupportChatMessages";
SELECT setval(pg_get_serial_sequence('"Master"."TenantCopilotSettings"', 'Id'), coalesce(max("Id"), 1)) FROM "Master"."TenantCopilotSettings";
