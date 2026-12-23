-- Fase 3/5 Extensión: Backfill idempotente de vector(768) HNSW y optimización de índice filtrado por empresa/pantalla
CREATE EXTENSION IF NOT EXISTS vector;

CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Active_Company_Screen"
    ON "Control"."KnowledgeChunks" ("CompanyId", "ScreenKey")
    WHERE NOT "IsDeleted" AND "IsActive";

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM pg_attribute a
        JOIN pg_class c ON c.oid = a.attrelid
        JOIN pg_namespace n ON n.oid = c.relnamespace
        WHERE n.nspname = 'Control'
          AND c.relname = 'KnowledgeChunks'
          AND a.attname = 'EmbeddingVector'
          AND NOT a.attisdropped
          AND format_type(a.atttypid, a.atttypmod) = 'vector(768)'
    ) THEN
        UPDATE "Control"."KnowledgeChunks"
        SET "EmbeddingVector" = CAST("EmbeddingVectorJson" AS vector(768))
        WHERE "EmbeddingVector" IS NULL
          AND "EmbeddingDimensions" = 768
          AND "EmbeddingModel" NOT LIKE 'VORTEX_LOCAL_HASH%'
          AND "EmbeddingVectorJson" LIKE '[%]'
          AND "EmbeddingVectorJson" <> '[]';
    END IF;
END $$;
