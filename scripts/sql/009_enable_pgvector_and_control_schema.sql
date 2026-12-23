-- 009_enable_pgvector_and_control_schema.sql
-- Habilita extensión pgvector (si está disponible en el servidor PostgreSQL 17)
-- y prepara el esquema canónico "Control" para Manifiestos de Pantalla, Flags y RAG.
-- Idempotente y no destructivo.

DO $$
BEGIN
    CREATE EXTENSION IF NOT EXISTS vector;
EXCEPTION
    WHEN OTHERS THEN
        RAISE NOTICE 'No se pudo habilitar extensión vector automáticamente: %', SQLERRM;
END $$;

CREATE SCHEMA IF NOT EXISTS "Control";

DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'Master' AND table_name = 'SupportChatSessions'
    ) THEN
        CREATE INDEX IF NOT EXISTS "IX_SupportChatSessions_CompanyId_Status_LastActivity"
            ON "Master"."SupportChatSessions" ("CompanyId", "Status", "LastActivityAtUtc" DESC);
    END IF;

    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'Master' AND table_name = 'ScreenKnowledgeEntries'
    ) THEN
        CREATE INDEX IF NOT EXISTS "IX_ScreenKnowledgeEntries_CompanyId_ScreenKey_Active"
            ON "Master"."ScreenKnowledgeEntries" ("CompanyId", "ScreenKey", "IsActive");
    END IF;
END $$;
