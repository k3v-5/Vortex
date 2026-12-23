-- ==============================================================================
-- Migración Versionada 005: Distinción explícita entre Empresas Demo y Reales
-- Agrega columnas IsDemo y EnvironmentType a "Master"."Companies" de forma idempotente.
-- ==============================================================================

ALTER TABLE "Master"."Companies"
    ADD COLUMN IF NOT EXISTS "IsDemo" BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE "Master"."Companies"
    ADD COLUMN IF NOT EXISTS "EnvironmentType" VARCHAR(20) NOT NULL DEFAULT 'Production';

CREATE INDEX IF NOT EXISTS "IX_Companies_IsDemo_EnvironmentType"
    ON "Master"."Companies" ("IsDemo", "EnvironmentType");

-- Marcar únicamente empresas sembradas de demostración por código conocido
UPDATE "Master"."Companies"
SET "IsDemo" = TRUE,
    "EnvironmentType" = 'Demo'
WHERE "CompanyCode" IN ('EMP-01', 'RL-02', 'EMP-03')
  AND "Rfc" IN ('VTX010101XYZ', 'VLE150220AA1', 'VNO180612AB4', 'TDN180612AB4');
