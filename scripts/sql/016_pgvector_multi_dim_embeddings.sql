-- Migracion 016: Soporte multi-dimension en pgvector (vector sin dimension fija + indices HNSW parciales por dimension/modelo)
CREATE EXTENSION IF NOT EXISTS vector;
CREATE SCHEMA IF NOT EXISTS "Control";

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

    DROP INDEX IF EXISTS "Control"."IX_KnowledgeChunks_Embedding_Hnsw";

    SELECT format_type(a.atttypid, a.atttypmod)
    INTO v_vector_type
    FROM pg_attribute a
    JOIN pg_class c ON c.oid = a.attrelid
    JOIN pg_namespace n ON n.oid = c.relnamespace
    WHERE n.nspname = 'Control'
      AND c.relname = 'KnowledgeChunks'
      AND a.attname = 'EmbeddingVector'
      AND NOT a.attisdropped;

    IF v_vector_type IS NULL THEN
        ALTER TABLE "Control"."KnowledgeChunks"
            ADD COLUMN IF NOT EXISTS "EmbeddingVector" vector NULL;
    ELSIF v_vector_type IS DISTINCT FROM 'vector' THEN
        ALTER TABLE "Control"."KnowledgeChunks"
            ALTER COLUMN "EmbeddingVector" TYPE vector USING "EmbeddingVector"::vector;
    END IF;

    UPDATE "Control"."KnowledgeChunks"
    SET "EmbeddingVector" = NULL
    WHERE "EmbeddingModel" LIKE 'VORTEX_LOCAL_HASH%'
       OR "EmbeddingDimensions" <= 0
       OR "EmbeddingDimensions" > 4000;

    UPDATE "Control"."KnowledgeChunks"
    SET "EmbeddingVector" = CAST("EmbeddingVectorJson" AS vector)
    WHERE "EmbeddingVector" IS NULL
      AND "EmbeddingDimensions" > 0
      AND "EmbeddingDimensions" <= 4000
      AND "EmbeddingModel" NOT LIKE 'VORTEX_LOCAL_HASH%'
      AND "EmbeddingVectorJson" LIKE '[%]'
      AND "EmbeddingVectorJson" <> '[]';

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Embedding_Hnsw_384"
        ON "Control"."KnowledgeChunks"
        USING hnsw (("EmbeddingVector"::vector(384)) vector_cosine_ops)
        WITH (m = 16, ef_construction = 64)
        WHERE NOT "IsDeleted" AND "IsActive" AND "EmbeddingVector" IS NOT NULL AND "EmbeddingDimensions" = 384;

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Embedding_Hnsw_768"
        ON "Control"."KnowledgeChunks"
        USING hnsw (("EmbeddingVector"::vector(768)) vector_cosine_ops)
        WITH (m = 16, ef_construction = 64)
        WHERE NOT "IsDeleted" AND "IsActive" AND "EmbeddingVector" IS NOT NULL AND "EmbeddingDimensions" = 768;

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Embedding_Hnsw_1024"
        ON "Control"."KnowledgeChunks"
        USING hnsw (("EmbeddingVector"::vector(1024)) vector_cosine_ops)
        WITH (m = 16, ef_construction = 64)
        WHERE NOT "IsDeleted" AND "IsActive" AND "EmbeddingVector" IS NOT NULL AND "EmbeddingDimensions" = 1024;

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Embedding_Hnsw_1536"
        ON "Control"."KnowledgeChunks"
        USING hnsw (("EmbeddingVector"::vector(1536)) vector_cosine_ops)
        WITH (m = 16, ef_construction = 64)
        WHERE NOT "IsDeleted" AND "IsActive" AND "EmbeddingVector" IS NOT NULL AND "EmbeddingDimensions" = 1536;

    IF EXISTS (SELECT 1 FROM pg_type WHERE typname = 'halfvec') THEN
        CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Embedding_Hnsw_3072"
            ON "Control"."KnowledgeChunks"
            USING hnsw (("EmbeddingVector"::halfvec(3072)) halfvec_cosine_ops)
            WITH (m = 16, ef_construction = 64)
            WHERE NOT "IsDeleted" AND "IsActive" AND "EmbeddingVector" IS NOT NULL AND "EmbeddingDimensions" = 3072;
    END IF;

    CREATE INDEX IF NOT EXISTS "IX_KnowledgeChunks_Active_Model_Dim"
        ON "Control"."KnowledgeChunks" ("EmbeddingModel", "EmbeddingDimensions")
        WHERE NOT "IsDeleted" AND "IsActive";

    ANALYZE "Control"."KnowledgeChunks";
END $$;
