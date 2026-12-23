namespace Vortex.Infrastructure.Services.ScreenControl;

public static partial class PostgresVectorRagStore
{
    public static string BuildCountCandidatesSql() => """
        SELECT
            COUNT(*)::int AS total_cnt,
            COUNT(*) FILTER (
                WHERE NOT (
                    @isSuperAdmin
                    OR (
                        k."ScreenKey" = ANY(@allowedScreens)
                        AND (
                            CASE UPPER(k."SensitivityLevel")
                                WHEN 'PUBLIC' THEN 0
                                WHEN 'INTERNAL' THEN 1
                                WHEN 'PII' THEN 2
                                ELSE 3
                            END
                        ) <= @callerRank
                    )
                )
            )::int AS filtered_cnt
        FROM "Control"."KnowledgeChunks" k
        WHERE NOT k."IsDeleted"
          AND k."IsActive"
          AND (k."CompanyId" = 0 OR k."CompanyId" = @companyId);
        """;

    public static string BuildHybridSearchSql() =>
        BuildHybridSearchSql(PgVectorDimensions, filterByModel: false);

    public static string BuildHybridSearchSql(int dimensions, bool filterByModel = true)
    {
        if (dimensions <= 0 || dimensions > MaxPgVectorDimensions)
            throw new ArgumentOutOfRangeException(nameof(dimensions), "Embedding dimensions must be between 1 and 4000.");

        string vectorType = dimensions == HalfVecDimension ? "halfvec(3072)" : $"vector({dimensions})";
        string modelClause = filterByModel ? "AND k.\"EmbeddingModel\" = @embeddingModel" : string.Empty;

        return $"""
        WITH vec_raw AS (
            SELECT
                k."Id",
                k."CompanyId",
                k."ScreenKey",
                k."SourceType",
                k."SourceKey",
                k."SensitivityLevel",
                k."TitleEs",
                k."TitleEn",
                k."ContentEs",
                k."ContentEn",
                k."CitationLabel",
                k."UiActionHint",
                k."UiActionHintEn",
                (k."EmbeddingVector"::{vectorType} <=> CAST(@queryVec AS {vectorType})) AS cos_dist
            FROM "Control"."KnowledgeChunks" k
            WHERE NOT k."IsDeleted"
              AND k."IsActive"
              AND k."EmbeddingVector" IS NOT NULL
              AND k."EmbeddingDimensions" = {dimensions}
              {modelClause}
              AND (k."CompanyId" = 0 OR k."CompanyId" = @companyId)
              AND (NOT @restrictToActiveScreen OR LOWER(k."ScreenKey") = LOWER(@activeScreenKey))
              AND (
                  @isSuperAdmin
                  OR (
                      k."ScreenKey" = ANY(@allowedScreens)
                      AND (
                          CASE UPPER(k."SensitivityLevel")
                              WHEN 'PUBLIC' THEN 0
                              WHEN 'INTERNAL' THEN 1
                              WHEN 'PII' THEN 2
                              ELSE 3
                          END
                      ) <= @callerRank
                  )
              )
            ORDER BY (k."EmbeddingVector"::{vectorType} <=> CAST(@queryVec AS {vectorType})) ASC
            LIMIT @probeLimit
        ),
        vec_dedup AS (
            SELECT DISTINCT ON (LOWER("ScreenKey"), LOWER("SourceType"), LOWER("SourceKey"))
                "Id", "CompanyId", "ScreenKey", "SourceType", "SourceKey",
                "SensitivityLevel", "TitleEs", "TitleEn", "ContentEs", "ContentEn",
                "CitationLabel", "UiActionHint", "UiActionHintEn",
                GREATEST(0.0, LEAST(1.0, 1.0 - cos_dist)) AS vec_score
            FROM vec_raw
            WHERE (1.0 - cos_dist) > 0.0
            ORDER BY LOWER("ScreenKey"), LOWER("SourceType"), LOWER("SourceKey"), "CompanyId" DESC, cos_dist ASC
        ),
        vec_ranked AS (
            SELECT
                "Id", "CompanyId", "ScreenKey", "SourceType", "SourceKey",
                "SensitivityLevel", "TitleEs", "TitleEn", "ContentEs", "ContentEn",
                "CitationLabel", "UiActionHint", "UiActionHintEn",
                vec_score,
                ROW_NUMBER() OVER (ORDER BY vec_score DESC, "CompanyId" DESC, "Id" ASC) AS rank_vec
            FROM vec_dedup
        ),
        lex_raw AS (
            SELECT
                k."Id",
                k."CompanyId",
                k."ScreenKey",
                k."SourceType",
                k."SourceKey",
                k."SensitivityLevel",
                k."TitleEs",
                k."TitleEn",
                k."ContentEs",
                k."ContentEn",
                k."CitationLabel",
                k."UiActionHint",
                k."UiActionHintEn",
                GREATEST(
                    COALESCE(ts_rank_cd(k."SearchTsvEs", to_tsquery('spanish', @orTerms)), 0.0),
                    COALESCE(ts_rank_cd(k."SearchTsvEn", to_tsquery('english', @orTerms)), 0.0)
                ) AS lex_score
            FROM "Control"."KnowledgeChunks" k
            WHERE @hasQueryText
              AND NOT k."IsDeleted"
              AND k."IsActive"
              AND (k."CompanyId" = 0 OR k."CompanyId" = @companyId)
              AND (NOT @restrictToActiveScreen OR LOWER(k."ScreenKey") = LOWER(@activeScreenKey))
              AND (
                  k."SearchTsvEs" @@ to_tsquery('spanish', @orTerms)
                  OR k."SearchTsvEn" @@ to_tsquery('english', @orTerms)
              )
              AND (
                  @isSuperAdmin
                  OR (
                      k."ScreenKey" = ANY(@allowedScreens)
                      AND (
                          CASE UPPER(k."SensitivityLevel")
                              WHEN 'PUBLIC' THEN 0
                              WHEN 'INTERNAL' THEN 1
                              WHEN 'PII' THEN 2
                              ELSE 3
                          END
                      ) <= @callerRank
                  )
              )
            ORDER BY lex_score DESC, k."CompanyId" DESC
            LIMIT @probeLimit
        ),
        lex_dedup AS (
            SELECT DISTINCT ON (LOWER("ScreenKey"), LOWER("SourceType"), LOWER("SourceKey"))
                "Id", "CompanyId", "ScreenKey", "SourceType", "SourceKey",
                "SensitivityLevel", "TitleEs", "TitleEn", "ContentEs", "ContentEn",
                "CitationLabel", "UiActionHint", "UiActionHintEn",
                LEAST(1.0, lex_score) AS lex_score
            FROM lex_raw
            WHERE lex_score > 0.0
            ORDER BY LOWER("ScreenKey"), LOWER("SourceType"), LOWER("SourceKey"), "CompanyId" DESC, lex_score DESC
        ),
        lex_ranked AS (
            SELECT
                "Id", "CompanyId", "ScreenKey", "SourceType", "SourceKey",
                "SensitivityLevel", "TitleEs", "TitleEn", "ContentEs", "ContentEn",
                "CitationLabel", "UiActionHint", "UiActionHintEn",
                lex_score,
                ROW_NUMBER() OVER (ORDER BY lex_score DESC, "CompanyId" DESC, "Id" ASC) AS rank_lex
            FROM lex_dedup
        )
        SELECT
            COALESCE(v."Id", l."Id") AS "Id",
            COALESCE(v."CompanyId", l."CompanyId") AS "CompanyId",
            COALESCE(v."ScreenKey", l."ScreenKey") AS "ScreenKey",
            COALESCE(v."SourceType", l."SourceType") AS "SourceType",
            COALESCE(v."SourceKey", l."SourceKey") AS "SourceKey",
            COALESCE(v."SensitivityLevel", l."SensitivityLevel") AS "SensitivityLevel",
            COALESCE(v."TitleEs", l."TitleEs") AS "TitleEs",
            COALESCE(v."TitleEn", l."TitleEn") AS "TitleEn",
            COALESCE(v."ContentEs", l."ContentEs") AS "ContentEs",
            COALESCE(v."ContentEn", l."ContentEn") AS "ContentEn",
            COALESCE(v."CitationLabel", l."CitationLabel") AS "CitationLabel",
            COALESCE(v."UiActionHint", l."UiActionHint") AS "UiActionHint",
            COALESCE(v."UiActionHintEn", l."UiActionHintEn") AS "UiActionHintEn",
            ROUND((
                (
                    COALESCE(1.0 / (@rrfK + v.rank_vec), 0.0)
                    + COALESCE(1.0 / (@rrfK + l.rank_lex), 0.0)
                )
                * CASE WHEN @hasActiveScreen AND LOWER(COALESCE(v."ScreenKey", l."ScreenKey")) = LOWER(@activeScreenKey) THEN 1.45 ELSE 1.0 END
                * CASE WHEN @companyId > 0 AND COALESCE(v."CompanyId", l."CompanyId") = @companyId THEN 1.25 ELSE 1.0 END
                * CASE UPPER(COALESCE(v."SourceType", l."SourceType"))
                    WHEN 'AUDITED_KNOWLEDGE' THEN 1.20
                    WHEN 'BUSINESS_RULE' THEN 1.15
                    WHEN 'FIELD_MANIFEST' THEN 1.05
                    WHEN 'SCREEN_MANIFEST' THEN 1.00
                    WHEN 'VISUAL_GUIDE' THEN 0.95
                    ELSE 1.00
                  END
            )::numeric, 6) AS combined_score,
            ROUND(COALESCE(v.vec_score, 0.0)::numeric, 4) AS vec_score_out,
            ROUND(COALESCE(l.lex_score, 0.0)::numeric, 4) AS lex_score_out
        FROM vec_ranked v
        FULL OUTER JOIN lex_ranked l
            ON LOWER(v."ScreenKey") = LOWER(l."ScreenKey")
           AND LOWER(v."SourceType") = LOWER(l."SourceType")
           AND LOWER(v."SourceKey") = LOWER(l."SourceKey")
        ORDER BY combined_score DESC,
                 CASE WHEN @hasActiveScreen AND LOWER(COALESCE(v."ScreenKey", l."ScreenKey")) = LOWER(@activeScreenKey) THEN 1 ELSE 0 END DESC,
                 GREATEST(COALESCE(v.vec_score, 0.0), COALESCE(l.lex_score, 0.0)) DESC,
                 COALESCE(v."CompanyId", l."CompanyId") DESC
        LIMIT @topK;
        """;
    }

    public static string BuildLexicalOnlySearchSql() => """
        WITH lex_raw AS (
            SELECT
                k."Id",
                k."CompanyId",
                k."ScreenKey",
                k."SourceType",
                k."SourceKey",
                k."SensitivityLevel",
                k."TitleEs",
                k."TitleEn",
                k."ContentEs",
                k."ContentEn",
                k."CitationLabel",
                k."UiActionHint",
                k."UiActionHintEn",
                GREATEST(
                    COALESCE(ts_rank_cd(k."SearchTsvEs", to_tsquery('spanish', @orTerms)), 0.0),
                    COALESCE(ts_rank_cd(k."SearchTsvEn", to_tsquery('english', @orTerms)), 0.0)
                ) AS lex_score
            FROM "Control"."KnowledgeChunks" k
            WHERE @hasQueryText
              AND NOT k."IsDeleted"
              AND k."IsActive"
              AND (k."CompanyId" = 0 OR k."CompanyId" = @companyId)
              AND (NOT @restrictToActiveScreen OR LOWER(k."ScreenKey") = LOWER(@activeScreenKey))
              AND (
                  k."SearchTsvEs" @@ to_tsquery('spanish', @orTerms)
                  OR k."SearchTsvEn" @@ to_tsquery('english', @orTerms)
              )
              AND (
                  @isSuperAdmin
                  OR (
                      k."ScreenKey" = ANY(@allowedScreens)
                      AND (
                          CASE UPPER(k."SensitivityLevel")
                              WHEN 'PUBLIC' THEN 0
                              WHEN 'INTERNAL' THEN 1
                              WHEN 'PII' THEN 2
                              ELSE 3
                          END
                      ) <= @callerRank
                  )
              )
            ORDER BY lex_score DESC, k."CompanyId" DESC
            LIMIT @probeLimit
        ),
        lex_dedup AS (
            SELECT DISTINCT ON (LOWER("ScreenKey"), LOWER("SourceType"), LOWER("SourceKey"))
                "Id", "CompanyId", "ScreenKey", "SourceType", "SourceKey",
                "SensitivityLevel", "TitleEs", "TitleEn", "ContentEs", "ContentEn",
                "CitationLabel", "UiActionHint", "UiActionHintEn",
                LEAST(1.0, lex_score) AS lex_score
            FROM lex_raw
            WHERE lex_score > 0.0
            ORDER BY LOWER("ScreenKey"), LOWER("SourceType"), LOWER("SourceKey"), "CompanyId" DESC, lex_score DESC
        ),
        lex_ranked AS (
            SELECT
                "Id", "CompanyId", "ScreenKey", "SourceType", "SourceKey",
                "SensitivityLevel", "TitleEs", "TitleEn", "ContentEs", "ContentEn",
                "CitationLabel", "UiActionHint", "UiActionHintEn",
                lex_score,
                ROW_NUMBER() OVER (ORDER BY lex_score DESC, "CompanyId" DESC, "Id" ASC) AS rank_lex
            FROM lex_dedup
        )
        SELECT
            "Id",
            "CompanyId",
            "ScreenKey",
            "SourceType",
            "SourceKey",
            "SensitivityLevel",
            "TitleEs",
            "TitleEn",
            "ContentEs",
            "ContentEn",
            "CitationLabel",
            "UiActionHint",
            "UiActionHintEn",
            ROUND((
                (1.0 / (@rrfK + rank_lex))
                * CASE WHEN @hasActiveScreen AND LOWER("ScreenKey") = LOWER(@activeScreenKey) THEN 1.45 ELSE 1.0 END
                * CASE WHEN @companyId > 0 AND "CompanyId" = @companyId THEN 1.25 ELSE 1.0 END
                * CASE UPPER("SourceType")
                    WHEN 'AUDITED_KNOWLEDGE' THEN 1.20
                    WHEN 'BUSINESS_RULE' THEN 1.15
                    WHEN 'FIELD_MANIFEST' THEN 1.05
                    WHEN 'SCREEN_MANIFEST' THEN 1.00
                    WHEN 'VISUAL_GUIDE' THEN 0.95
                    ELSE 1.00
                  END
            )::numeric, 6) AS combined_score,
            0.0::numeric AS vec_score_out,
            ROUND(lex_score::numeric, 4) AS lex_score_out
        FROM lex_ranked
        ORDER BY combined_score DESC,
                 CASE WHEN @hasActiveScreen AND LOWER("ScreenKey") = LOWER(@activeScreenKey) THEN 1 ELSE 0 END DESC,
                 lex_score DESC,
                 "CompanyId" DESC
        LIMIT @topK;
        """;
}
