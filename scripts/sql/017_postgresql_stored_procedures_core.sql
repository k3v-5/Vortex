-- Migracion 017: Procedimientos almacenados nucleo en PostgreSQL 17
-- Cubre CRUD de Areas de Trabajo (AreaTrabajoService) y Lookups/Browsers de Remolques y Dollys

DO $$
DECLARE
    v_seq TEXT;
BEGIN
    v_seq := pg_get_serial_sequence('"Fleet"."WorkAreas"', 'Id');
    IF v_seq IS NOT NULL THEN
        PERFORM setval(v_seq, COALESCE((SELECT MAX("Id") FROM "Fleet"."WorkAreas"), 1), TRUE);
    END IF;
END $$;

CREATE OR REPLACE FUNCTION public.usp_master_workarea_getbyid(p_id INT)
RETURNS TABLE (
    "ID" INT,
    "Nombre" VARCHAR,
    "Descripcion" TEXT,
    "Orden" INT,
    "Estatus" VARCHAR,
    "EsParaVentas" BOOLEAN,
    "idEmpresa" INT
)
LANGUAGE sql STABLE AS $$
    SELECT w."Id", w."Nombre", w."Descripcion", w."Orden", w."Estatus", w."EsParaVentas", w."IdEmpresa"
    FROM "Fleet"."WorkAreas" w
    WHERE w."Id" = p_id AND NOT COALESCE(w."IsDeleted", FALSE);
$$;

CREATE OR REPLACE FUNCTION public.usp_master_workarea_list(p_company_id INT DEFAULT NULL)
RETURNS TABLE (
    "ID" INT,
    "Nombre" VARCHAR,
    "Descripcion" TEXT,
    "Orden" INT,
    "Estatus" VARCHAR,
    "EsParaVentas" BOOLEAN,
    "idEmpresa" INT
)
LANGUAGE sql STABLE AS $$
    SELECT w."Id", w."Nombre", w."Descripcion", w."Orden", w."Estatus", w."EsParaVentas", w."IdEmpresa"
    FROM "Fleet"."WorkAreas" w
    WHERE NOT COALESCE(w."IsDeleted", FALSE)
      AND (p_company_id IS NULL OR p_company_id <= 0 OR w."IdEmpresa" = p_company_id)
    ORDER BY w."Orden", w."Nombre";
$$;

CREATE OR REPLACE FUNCTION public.usp_master_workarea_save(
    p_id INT DEFAULT 0,
    p_nombre TEXT DEFAULT '',
    p_orden INT DEFAULT 0,
    p_descripcion TEXT DEFAULT NULL,
    p_estatus TEXT DEFAULT 'ACTIVO',
    p_user TEXT DEFAULT 'system',
    p_company_id INT DEFAULT 1,
    p_es_para_ventas BOOLEAN DEFAULT FALSE
)
RETURNS INT
LANGUAGE plpgsql AS $$
DECLARE
    v_id INT;
BEGIN
    IF COALESCE(p_id, 0) <= 0 THEN
        INSERT INTO "Fleet"."WorkAreas" (
            "Nombre", "Descripcion", "Orden", "Estatus", "EsParaVentas", "IdEmpresa",
            "CreatedAtUtc", "CreatedBy", "UpdatedAtUtc", "UpdatedBy", "IsDeleted"
        )
        VALUES (
            COALESCE(p_nombre, ''),
            p_descripcion,
            COALESCE(p_orden, 0),
            COALESCE(NULLIF(p_estatus, ''), 'ACTIVO'),
            COALESCE(p_es_para_ventas, FALSE),
            COALESCE(NULLIF(p_company_id, 0), 1),
            NOW(),
            COALESCE(NULLIF(p_user, ''), 'system'),
            NOW(),
            COALESCE(NULLIF(p_user, ''), 'system'),
            FALSE
        )
        RETURNING "Id" INTO v_id;
        RETURN v_id;
    ELSE
        UPDATE "Fleet"."WorkAreas"
        SET "Nombre" = COALESCE(p_nombre, "Nombre"),
            "Descripcion" = p_descripcion,
            "Orden" = COALESCE(p_orden, "Orden"),
            "Estatus" = COALESCE(NULLIF(p_estatus, ''), "Estatus"),
            "EsParaVentas" = COALESCE(p_es_para_ventas, "EsParaVentas"),
            "IdEmpresa" = COALESCE(NULLIF(p_company_id, 0), "IdEmpresa"),
            "UpdatedAtUtc" = NOW(),
            "UpdatedBy" = COALESCE(NULLIF(p_user, ''), 'system')
        WHERE "Id" = p_id
          AND NOT COALESCE("IsDeleted", FALSE)
        RETURNING "Id" INTO v_id;
        RETURN COALESCE(v_id, 0);
    END IF;
END;
$$;

CREATE OR REPLACE FUNCTION public.usp_master_workarea_delete(
    p_id INT,
    p_user TEXT DEFAULT 'system'
)
RETURNS INT
LANGUAGE plpgsql AS $$
DECLARE
    v_rows INT;
BEGIN
    UPDATE "Fleet"."WorkAreas"
    SET "IsDeleted" = TRUE,
        "DeletedAtUtc" = NOW(),
        "DeletedBy" = COALESCE(NULLIF(p_user, ''), 'system'),
        "UpdatedAtUtc" = NOW(),
        "UpdatedBy" = COALESCE(NULLIF(p_user, ''), 'system')
    WHERE "Id" = p_id
      AND NOT COALESCE("IsDeleted", FALSE);
    GET DIAGNOSTICS v_rows = ROW_COUNT;
    RETURN v_rows;
END;
$$;

-- Tipos compuestos idempotentes para reutilizacion limpia entre funciones SETOF
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_type t
        JOIN pg_namespace n ON n.oid = t.typnamespace
        WHERE n.nspname = 'public' AND t.typname = 'vtx_towing_equipment_row'
    ) THEN
        CREATE TYPE public.vtx_towing_equipment_row AS (
            "Id" INT,
            "EquipmentCode" VARCHAR,
            "EquipmentType" INT,
            "Brand" VARCHAR,
            "ModelYear" VARCHAR,
            "SerialNumber" VARCHAR,
            "LicensePlate" VARCHAR,
            "SctPermitNumber" VARCHAR,
            "AxleCount" INT,
            "TireCount" INT,
            "MinimumTireTreadDepthMm" NUMERIC,
            "HasReeferUnit" BOOLEAN,
            "TargetSetPointTemperatureCelsius" NUMERIC,
            "CurrentLocationYard" VARCHAR,
            "OwnershipType" VARCHAR,
            "OwnerPartnerName" VARCHAR,
            "LastInspectionDateUtc" TIMESTAMPTZ,
            "IsAvailableForDispatch" BOOLEAN,
            "Status" INT,
            "CompanyId" INT
        );
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_type t
        JOIN pg_namespace n ON n.oid = t.typnamespace
        WHERE n.nspname = 'public' AND t.typname = 'vtx_dolly_coupling_row'
    ) THEN
        CREATE TYPE public.vtx_dolly_coupling_row AS (
            "Id" INT,
            "DollyCode" VARCHAR,
            "LeadTrailerCode" VARCHAR,
            "TrailingTrailerCode" VARCHAR,
            "AssignedTractorCode" VARCHAR,
            "AssignedOperatorName" VARCHAR,
            "CouplingDateUtc" TIMESTAMPTZ,
            "YardLocation" VARCHAR,
            "IsActiveCoupling" BOOLEAN,
            "CompanyId" INT
        );
    END IF;
END $$;

DROP FUNCTION IF EXISTS public.stp_remolques_pick_v9(INT, TEXT, INT);

CREATE OR REPLACE FUNCTION public.stp_remolques_pick_v9(
    p_company_id INT DEFAULT NULL,
    p_filter TEXT DEFAULT NULL,
    p_limit INT DEFAULT 200
)
RETURNS SETOF public.vtx_towing_equipment_row
LANGUAGE sql STABLE AS $$
    SELECT t."Id",
           t."EquipmentCode",
           t."EquipmentType",
           t."Brand",
           t."ModelYear",
           t."SerialNumber",
           t."LicensePlate",
           t."SctPermitNumber",
           t."AxleCount",
           t."TireCount",
           t."MinimumTireTreadDepthMm",
           t."HasReeferUnit",
           t."TargetSetPointTemperatureCelsius",
           t."CurrentLocationYard",
           t."OwnershipType",
           t."OwnerPartnerName",
           t."LastInspectionDateUtc",
           t."IsAvailableForDispatch",
           t."Status",
           t."CompanyId"
    FROM "Maintenance"."TowingEquipments" t
    WHERE NOT COALESCE(t."IsDeleted", FALSE)
      AND (p_company_id IS NULL OR p_company_id <= 0 OR t."CompanyId" = p_company_id)
      AND (COALESCE(TRIM(p_filter), '') = ''
           OR t."EquipmentCode" ILIKE '%' || TRIM(p_filter) || '%'
           OR COALESCE(t."LicensePlate", '') ILIKE '%' || TRIM(p_filter) || '%'
           OR COALESCE(t."Brand", '') ILIKE '%' || TRIM(p_filter) || '%'
           OR COALESCE(t."SerialNumber", '') ILIKE '%' || TRIM(p_filter) || '%')
    ORDER BY t."Id" DESC
    LIMIT GREATEST(1, LEAST(COALESCE(p_limit, 200), 1000));
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquesasignacion_list_v3(
    p_company_id INT DEFAULT NULL,
    p_filter TEXT DEFAULT NULL,
    p_tipo_activo TEXT DEFAULT 'REMOLQUE',
    p_limit INT DEFAULT 200
)
RETURNS TABLE (
    "ID" INT,
    "NoEconomico" VARCHAR,
    "Placas" VARCHAR,
    "SubTipoUnidad" VARCHAR,
    "Marca" VARCHAR,
    "Modelo" VARCHAR,
    "Estatus" VARCHAR,
    "CompanyId" INT
)
LANGUAGE sql STABLE AS $$
    SELECT * FROM (
        SELECT t."Id" AS "ID",
               t."EquipmentCode"::VARCHAR AS "NoEconomico",
               COALESCE(t."LicensePlate", '')::VARCHAR AS "Placas",
               t."EquipmentType"::VARCHAR AS "SubTipoUnidad",
               COALESCE(t."Brand", '')::VARCHAR AS "Marca",
               COALESCE(t."ModelYear", '')::VARCHAR AS "Modelo",
               t."Status"::VARCHAR AS "Estatus",
               t."CompanyId" AS "CompanyId"
        FROM "Maintenance"."TowingEquipments" t
        WHERE NOT COALESCE(t."IsDeleted", FALSE)
          AND (p_company_id IS NULL OR p_company_id <= 0 OR t."CompanyId" = p_company_id)
        UNION ALL
        SELECT u."Id" AS "ID",
               u."EconomicNumber"::VARCHAR AS "NoEconomico",
               COALESCE(u."Plate", '')::VARCHAR AS "Placas",
               COALESCE(u."UnitType", '')::VARCHAR AS "SubTipoUnidad",
               COALESCE(u."Brand", '')::VARCHAR AS "Marca",
               COALESCE(u."ModelYear"::VARCHAR, '')::VARCHAR AS "Modelo",
               COALESCE(u."Status", '')::VARCHAR AS "Estatus",
               u."CompanyId" AS "CompanyId"
        FROM "Fleet"."Units" u
        WHERE NOT COALESCE(u."IsDeleted", FALSE)
          AND (p_company_id IS NULL OR p_company_id <= 0 OR u."CompanyId" = p_company_id)
          AND (COALESCE(TRIM(p_tipo_activo), '') = ''
               OR UPPER(COALESCE(u."UnitType", '')) LIKE '%' || UPPER(TRIM(p_tipo_activo)) || '%'
               OR UPPER(COALESCE(u."UnitType", '')) LIKE '%CAJA%'
               OR UPPER(COALESCE(u."UnitType", '')) LIKE '%TRAILER%'
               OR UPPER(COALESCE(u."UnitType", '')) LIKE '%REMOL%')
    ) r
    WHERE COALESCE(TRIM(p_filter), '') = ''
       OR r."NoEconomico" ILIKE '%' || TRIM(p_filter) || '%'
       OR r."Placas" ILIKE '%' || TRIM(p_filter) || '%'
       OR r."Marca" ILIKE '%' || TRIM(p_filter) || '%'
    ORDER BY r."ID" DESC
    LIMIT GREATEST(1, LEAST(COALESCE(p_limit, 200), 1000));
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquesasignacion_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit) WHERE COALESCE("IsAvailableForDispatch", TRUE);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquemaster_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquescapturarapida_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquespendientesasignacion_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit) WHERE COALESCE("IsAvailableForDispatch", TRUE);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolqueasignarpropietario_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquesentradapatio_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolqueasignar_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit) WHERE COALESCE("IsAvailableForDispatch", TRUE);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquesservicio_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_dollyremolque_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_dollyentradapatio_pick_v9(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_towing_equipment_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_remolques_pick_v9(p_company_id, p_filter, p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolques_list(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS TABLE (
    "idRemolque" INT,
    "NumeroEconomico" VARCHAR,
    "Placas" VARCHAR,
    "TipoRemolque" VARCHAR,
    "Capacidad" VARCHAR,
    "Estatus" VARCHAR,
    "CompanyId" INT
)
LANGUAGE sql STABLE AS $$
    SELECT "ID", "NoEconomico", "Placas", "SubTipoUnidad", ''::VARCHAR, "Estatus", "CompanyId"
    FROM public.stp_remolquesasignacion_list_v3(p_company_id, p_filter, 'REMOLQUE', p_limit);
$$;

CREATE OR REPLACE FUNCTION public.stp_remolquesasignar_propietario_list(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS TABLE (
    "Id" INT,
    "EconomicNumber" VARCHAR,
    "LicensePlate" VARCHAR,
    "VehicleConfiguration" VARCHAR,
    "DriverFullName" VARCHAR,
    "InsuranceCarrier" VARCHAR,
    "Status" VARCHAR,
    "CompanyId" INT
)
LANGUAGE sql STABLE AS $$
    SELECT t."Id",
           t."EquipmentCode"::VARCHAR,
           COALESCE(t."LicensePlate", '')::VARCHAR,
           t."EquipmentType"::VARCHAR,
           COALESCE(t."OwnerPartnerName", '')::VARCHAR,
           COALESCE(t."OwnershipType", '')::VARCHAR,
           t."Status"::VARCHAR,
           t."CompanyId"
    FROM "Maintenance"."TowingEquipments" t
    WHERE NOT COALESCE(t."IsDeleted", FALSE)
      AND (p_company_id IS NULL OR p_company_id <= 0 OR t."CompanyId" = p_company_id)
      AND (COALESCE(TRIM(p_filter), '') = ''
           OR t."EquipmentCode" ILIKE '%' || TRIM(p_filter) || '%'
           OR COALESCE(t."LicensePlate", '') ILIKE '%' || TRIM(p_filter) || '%')
    ORDER BY t."Id" DESC
    LIMIT GREATEST(1, LEAST(COALESCE(p_limit, 200), 1000));
$$;

DROP FUNCTION IF EXISTS public.stp_dollyremolqueunidadteam_pick_v9(INT, TEXT, INT);

CREATE OR REPLACE FUNCTION public.stp_dollyremolqueunidadteam_pick_v9(
    p_company_id INT DEFAULT NULL,
    p_filter TEXT DEFAULT NULL,
    p_limit INT DEFAULT 200
)
RETURNS SETOF public.vtx_dolly_coupling_row
LANGUAGE sql STABLE AS $$
    SELECT d."Id",
           d."DollyCode",
           d."LeadTrailerCode",
           d."TrailingTrailerCode",
           d."AssignedTractorCode",
           d."AssignedOperatorName",
           d."CouplingDateUtc",
           d."YardLocation",
           d."IsActiveCoupling",
           d."CompanyId"
    FROM "Maintenance"."DollyCouplingAssignments" d
    WHERE NOT COALESCE(d."IsDeleted", FALSE)
      AND (p_company_id IS NULL OR p_company_id <= 0 OR d."CompanyId" = p_company_id)
      AND (COALESCE(TRIM(p_filter), '') = ''
           OR COALESCE(d."DollyCode", '') ILIKE '%' || TRIM(p_filter) || '%'
           OR COALESCE(d."LeadTrailerCode", '') ILIKE '%' || TRIM(p_filter) || '%'
           OR COALESCE(d."AssignedTractorCode", '') ILIKE '%' || TRIM(p_filter) || '%')
    ORDER BY d."Id" DESC
    LIMIT GREATEST(1, LEAST(COALESCE(p_limit, 200), 1000));
$$;

CREATE OR REPLACE FUNCTION public.stp_dollytrailerlinks_brw_v1(p_company_id INT DEFAULT NULL, p_filter TEXT DEFAULT NULL, p_limit INT DEFAULT 200)
RETURNS SETOF public.vtx_dolly_coupling_row LANGUAGE sql STABLE AS $$
    SELECT * FROM public.stp_dollyremolqueunidadteam_pick_v9(p_company_id, p_filter, p_limit);
$$;
