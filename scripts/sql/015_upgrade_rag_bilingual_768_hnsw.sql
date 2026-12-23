-- Migracion 015: Actualizacion idempotente a esquema bilingue ES/EN, vector(768) e indice parcial HNSW
CREATE EXTENSION IF NOT EXISTS vector;
CREATE SCHEMA IF NOT EXISTS "Control";
CREATE SCHEMA IF NOT EXISTS "Master";

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.tables
        WHERE table_schema = 'Master' AND table_name = 'ScreenKnowledgeEntries'
    ) THEN
        ALTER TABLE "Master"."ScreenKnowledgeEntries"
            ADD COLUMN IF NOT EXISTS "OfficialGuidanceEs" VARCHAR(2400) NOT NULL DEFAULT '';

        UPDATE "Master"."ScreenKnowledgeEntries"
        SET "OfficialGuidanceEs" = LEFT("OfficialGuidanceEn", 2400)
        WHERE COALESCE("OfficialGuidanceEs", '') = ''
          AND COALESCE("OfficialGuidanceEn", '') <> '';
    END IF;
END $$;

DO $$
DECLARE
    v_vector_type TEXT;
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.tables
        WHERE table_schema = 'Control' AND table_name = 'KnowledgeChunks'
    ) THEN
        RETURN;
    END IF;

    ALTER TABLE "Control"."KnowledgeChunks"
        ADD COLUMN IF NOT EXISTS "UiActionHintEn" VARCHAR(240) NULL;

    ALTER TABLE "Control"."KnowledgeChunks"
        ADD COLUMN IF NOT EXISTS "EmbeddingVector" vector(768) NULL;

    DROP INDEX IF EXISTS "Control"."IX_KnowledgeChunks_Embedding_Hnsw";

    UPDATE "Control"."KnowledgeChunks"
    SET "EmbeddingVector" = NULL
    WHERE "EmbeddingDimensions" <> 768
       OR "EmbeddingModel" LIKE 'VORTEX_LOCAL_HASH%';

    SELECT format_type(a.atttypid, a.atttypmod)
    INTO v_vector_type
    FROM pg_attribute a
    JOIN pg_class c ON c.oid = a.attrelid
    JOIN pg_namespace n ON n.oid = c.relnamespace
    WHERE n.nspname = 'Control'
      AND c.relname = 'KnowledgeChunks'
      AND a.attname = 'EmbeddingVector'
      AND NOT a.attisdropped;

    IF v_vector_type IS DISTINCT FROM 'vector(768)' THEN
        ALTER TABLE "Control"."KnowledgeChunks"
            ALTER COLUMN "EmbeddingVector" TYPE vector(768) USING NULL;
    END IF;

    DROP INDEX IF EXISTS "Control"."IX_KnowledgeChunks_SearchTsv_Gin";
    DROP INDEX IF EXISTS "Control"."IX_KnowledgeChunks_SearchTsvEs_Gin";
    DROP INDEX IF EXISTS "Control"."IX_KnowledgeChunks_SearchTsvEn_Gin";

    ALTER TABLE "Control"."KnowledgeChunks"
        DROP COLUMN IF EXISTS "SearchTsv",
        DROP COLUMN IF EXISTS "SearchTsvEs",
        DROP COLUMN IF EXISTS "SearchTsvEn";

    ALTER TABLE "Control"."KnowledgeChunks"
        ADD COLUMN "SearchTsv" tsvector GENERATED ALWAYS AS (
            to_tsvector('spanish', coalesce("TitleEs",'') || ' ' || coalesce("ContentEs",'') || ' ' || coalesce("SearchableTokens",''))
            || to_tsvector('english', coalesce("TitleEn",'') || ' ' || coalesce("ContentEn",''))
        ) STORED,
        ADD COLUMN "SearchTsvEs" tsvector GENERATED ALWAYS AS (
            to_tsvector('spanish', coalesce("TitleEs",'') || ' ' || coalesce("ContentEs",'') || ' ' || coalesce("SearchableTokens",''))
        ) STORED,
        ADD COLUMN "SearchTsvEn" tsvector GENERATED ALWAYS AS (
            to_tsvector('english', coalesce("TitleEn",'') || ' ' || coalesce("ContentEn",''))
        ) STORED;

    UPDATE "Control"."KnowledgeChunks"
    SET "EmbeddingVector" = CAST("EmbeddingVectorJson" AS vector(768))
    WHERE "EmbeddingVector" IS NULL
      AND "EmbeddingDimensions" = 768
      AND "EmbeddingModel" NOT LIKE 'VORTEX_LOCAL_HASH%'
      AND "EmbeddingVectorJson" LIKE '[%]'
      AND "EmbeddingVectorJson" <> '[]';

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Embedding_Hnsw"
        ON "Control"."KnowledgeChunks" USING hnsw ("EmbeddingVector" vector_cosine_ops)
        WITH (m = 16, ef_construction = 64)
        WHERE NOT "IsDeleted" AND "IsActive" AND "EmbeddingVector" IS NOT NULL;

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_SearchTsv_Gin"
        ON "Control"."KnowledgeChunks" USING gin ("SearchTsv");

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_SearchTsvEs_Gin"
        ON "Control"."KnowledgeChunks" USING gin ("SearchTsvEs");

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_SearchTsvEn_Gin"
        ON "Control"."KnowledgeChunks" USING gin ("SearchTsvEn");

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Active_Company_Screen"
        ON "Control"."KnowledgeChunks" ("CompanyId", "ScreenKey")
        WHERE NOT "IsDeleted" AND "IsActive";

    ANALYZE "Control"."KnowledgeChunks";
END $$;
