-- ==============================================================================
-- Migración Versionada 006: Índices Automáticos Multi-Tenant sobre CompanyId
-- Garantiza que ninguna tabla con columna "CompanyId" quede sin índice líder en PostgreSQL.
-- ==============================================================================

DO $$
DECLARE
    rec RECORD;
    idx_name TEXT;
BEGIN
    FOR rec IN
        SELECT c.table_schema, c.table_name
        FROM information_schema.columns c
        JOIN information_schema.tables t
          ON t.table_schema = c.table_schema
         AND t.table_name = c.table_name
        WHERE c.column_name = 'CompanyId'
          AND t.table_type = 'BASE TABLE'
          AND c.table_schema NOT IN ('pg_catalog', 'information_schema')
          AND NOT EXISTS (
              SELECT 1
              FROM pg_indexes pi
              WHERE pi.schemaname = c.table_schema
                AND pi.tablename = c.table_name
                AND pi.indexdef ~* '\("CompanyId"(,|\))'
          )
    LOOP
        idx_name := left('IX_' || rec.table_schema || '_' || rec.table_name || '_CompanyId', 60);
        EXECUTE format(
            'CREATE INDEX IF NOT EXISTS %I ON %I.%I ("CompanyId");',
            idx_name,
            rec.table_schema,
            rec.table_name
        );
    END LOOP;
END $$;
