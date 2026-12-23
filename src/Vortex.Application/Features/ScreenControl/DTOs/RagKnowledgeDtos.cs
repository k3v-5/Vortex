using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ScreenControl.DTOs;

public record RagSearchRequest(
    string Query,
    string? ActiveScreenKey = null,
    int TopK = 5,
    bool RestrictToActiveScreen = false);

public record RagChunkHitDto(
    int ChunkId,
    int CompanyId,
    string ScreenKey,
    string SourceType,
    string SourceKey,
    string SensitivityLevel,
    string TitleEs,
    string TitleEn,
    string ContentEs,
    string ContentEn,
    string CitationLabel,
    string? UiActionHint,
    double Score,
    double VectorScore,
    double LexicalScore,
    bool WasPiiRedacted,
    string? UiActionHintEn = null);

public record RagSearchResponseDto(
    string Query,
    string SanitizedQuery,
    string CallerSensitivityLevel,
    string LlmMode,
    bool PiiMaskingApplied,
    int TotalCandidateChunks,
    int FilteredOutBySecurityCount,
    int RedactionCount,
    IReadOnlyList<RagChunkHitDto> Hits);

public record RagIndexRunResultDto(
    int CompanyId,
    int ChunksInserted,
    int ChunksUpdated,
    int ChunksUnchanged,
    int ChunksDeactivated,
    int TotalActiveChunks,
    DateTime IndexedAtUtc);

public record RagIndexStatusDto(
    int CompanyId,
    int TotalActiveChunks,
    int GlobalChunks,
    int TenantChunks,
    int ManifestChunks,
    int RuleChunks,
    int GuideChunks,
    int AuditedKnowledgeChunks,
    DateTime? LastIndexedAtUtc,
    string EmbeddingModel = "VORTEX_LOCAL_HASH_256",
    string VectorEngine = "INMEMORY_COSINE",
    int CoveredScreenCount = 0,
    int DegradedFallbackChunks = 0,
    bool IsDegraded = false,
    string ActiveProviderType = "LOCAL_HASH",
    int ActiveDimensions = 768);

public record PiiRedactionResult(
    string RedactedText,
    int RedactionCount,
    IReadOnlyList<string> DetectedCategories);
