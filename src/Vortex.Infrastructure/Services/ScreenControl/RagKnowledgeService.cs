using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class RagKnowledgeService : IRagKnowledgeService
{
    private readonly VortexDbContext _db;
    private readonly IPermissionService _permissionService;
    private readonly IScreenControlService _screenControlService;
    private readonly ITextEmbeddingProvider _embeddingProvider;
    private readonly IPiiRedactionGuard _piiGuard;
    private readonly ILogger<RagKnowledgeService>? _logger;

    public RagKnowledgeService(
        VortexDbContext db,
        IPermissionService permissionService,
        IScreenControlService screenControlService,
        ITextEmbeddingProvider embeddingProvider,
        IPiiRedactionGuard piiGuard,
        ILogger<RagKnowledgeService>? logger = null)
    {
        _db = db;
        _permissionService = permissionService;
        _screenControlService = screenControlService;
        _embeddingProvider = embeddingProvider;
        _piiGuard = piiGuard;
        _logger = logger;
    }

    public async Task<Result<RagSearchResponseDto>> SearchAsync(
        int userId,
        int companyId,
        RagSearchRequest request,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default)
    {
        var flagsRes = await _screenControlService.GetEffectiveFlagsAsync(companyId, ct);
        var flags = flagsRes.IsSuccess ? flagsRes.Value : null;

        if (flags != null && !flags.RagEnabled && !isSuperAdmin)
        {
            return Result<RagSearchResponseDto>.Failure(
                "El asistente de base de conocimiento está deshabilitado por configuración para esta empresa.",
                "FEATURE_DISABLED");
        }

        bool piiMaskingRequired = flags?.PiiMaskingRequired ?? true;
        string llmMode = flags?.LlmMode ?? "LOCAL_LLM";

        var sanitizedQueryRes = piiMaskingRequired
            ? _piiGuard.Redact(request.Query)
            : new PiiRedactionResult(request.Query, 0, Array.Empty<string>());

        var permRes = isSuperAdmin
            ? null
            : await _permissionService.GetUserPermissionsAsync(userId, companyId, ct);
        var matrix = permRes != null && permRes.IsSuccess ? permRes.Value : null;

        bool anyUpdate = isSuperAdmin || (matrix?.Screens.Values.Any(s => s.CanUpdate) ?? false);
        bool anyExec = isSuperAdmin || (matrix?.Screens.Values.Any(s => s.CanExecute) ?? false);
        string callerLevel = ScreenSensitivityResolver.ResolveMaxSensitivity(isSuperAdmin, roles, anyExec, anyUpdate);
        int callerRank = ScreenSensitivityLevels.GetRank(callerLevel);

        var manifestMeta = await _db.ScreenManifests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => !m.IsDeleted && m.IsActive)
            .Select(m => new { m.ScreenKey, m.MinSensitivityLevel, m.MenuNodeId })
            .ToDictionaryAsync(
                m => m.ScreenKey,
                m => (FloorRank: ScreenSensitivityLevels.GetRank(m.MinSensitivityLevel), m.MenuNodeId),
                StringComparer.OrdinalIgnoreCase,
                ct);

        var queryEmbedding = await _embeddingProvider.GenerateEmbeddingDetailedAsync(
            sanitizedQueryRes.RedactedText,
            EmbeddingInputKind.Query,
            ct);
        var queryVec = queryEmbedding.Vector;

        int topK = Math.Clamp(request.TopK, 1, 20);
        int totalRedactions = sanitizedQueryRes.RedactionCount;
        bool restrictToActiveScreen = request.RestrictToActiveScreen && !string.IsNullOrWhiteSpace(request.ActiveScreenKey);

        if (_db.Database.IsNpgsql())
        {
            var allowedScreens = isSuperAdmin
                ? manifestMeta.Keys.ToList()
                : manifestMeta
                    .Where(kv => kv.Value.FloorRank <= callerRank
                        && HasScreenOrNodePermission(matrix, kv.Key, kv.Value.MenuNodeId, "view"))
                    .Select(kv => kv.Key)
                    .ToList();

            var pgResult = await PostgresVectorRagStore.SearchHybridPgVectorAsync(
                _db, _piiGuard, companyId, isSuperAdmin, allowedScreens, callerRank,
                queryVec, sanitizedQueryRes.RedactedText, request.ActiveScreenKey, topK,
                piiMaskingRequired, ct, restrictToActiveScreen, queryEmbedding.ModelName);

            return Result<RagSearchResponseDto>.Success(new RagSearchResponseDto(
                piiMaskingRequired ? sanitizedQueryRes.RedactedText : request.Query,
                sanitizedQueryRes.RedactedText,
                callerLevel,
                llmMode,
                piiMaskingRequired,
                pgResult.TotalCandidates,
                pgResult.FilteredOut,
                totalRedactions + pgResult.AddedRedactions,
                pgResult.Hits));
        }

        var memResult = await ExecuteInMemorySearchAsync(
            companyId,
            isSuperAdmin,
            matrix,
            callerRank,
            manifestMeta,
            queryVec,
            sanitizedQueryRes.RedactedText,
            request.ActiveScreenKey,
            restrictToActiveScreen,
            topK,
            piiMaskingRequired,
            ct);

        return Result<RagSearchResponseDto>.Success(new RagSearchResponseDto(
            piiMaskingRequired ? sanitizedQueryRes.RedactedText : request.Query,
            sanitizedQueryRes.RedactedText,
            callerLevel,
            llmMode,
            piiMaskingRequired,
            memResult.TotalCandidates,
            memResult.FilteredOut,
            totalRedactions + memResult.AddedRedactions,
            memResult.Hits));
    }

    public async Task<Result<RagIndexStatusDto>> GetIndexStatusAsync(int companyId, CancellationToken ct = default)
    {
        var active = await _db.KnowledgeChunks
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.IsActive && (c.CompanyId == 0 || c.CompanyId == companyId))
            .Select(c => new
            {
                c.CompanyId,
                c.ScreenKey,
                c.SourceType,
                c.IndexedAtUtc,
                c.EmbeddingModel,
                c.EmbeddingDimensions
            })
            .ToListAsync(ct);

        string vectorEngine = _db.Database.IsNpgsql() ? "PGVECTOR_HNSW" : "INMEMORY_COSINE";
        int coveredScreens = active
            .Select(x => x.ScreenKey)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        bool isNeuralProvider = !string.Equals(
            _embeddingProvider.ProviderType,
            HybridNeuralEmbeddingProvider.ModeLocalHash,
            StringComparison.OrdinalIgnoreCase);

        int degradedFallbackChunks = active.Count(x =>
            (isNeuralProvider && x.EmbeddingModel.StartsWith("VORTEX_LOCAL_HASH", StringComparison.OrdinalIgnoreCase))
            || !string.Equals(x.EmbeddingModel, _embeddingProvider.ModelName, StringComparison.Ordinal)
            || x.EmbeddingDimensions != _embeddingProvider.Dimensions);

        bool isDegraded = degradedFallbackChunks > 0;

        return Result<RagIndexStatusDto>.Success(new RagIndexStatusDto(
            companyId,
            active.Count,
            active.Count(x => x.CompanyId == 0),
            active.Count(x => x.CompanyId == companyId && companyId > 0),
            active.Count(x => x.SourceType == RagSourceTypes.ScreenManifest || x.SourceType == RagSourceTypes.FieldSpec),
            active.Count(x => x.SourceType == RagSourceTypes.BusinessRule),
            active.Count(x => x.SourceType == RagSourceTypes.VisualGuide),
            active.Count(x => x.SourceType == RagSourceTypes.AuditedKnowledge),
            active.Count > 0 ? active.Max(x => x.IndexedAtUtc) : null,
            _embeddingProvider.ModelName,
            vectorEngine,
            coveredScreens,
            degradedFallbackChunks,
            isDegraded,
            _embeddingProvider.ProviderType,
            _embeddingProvider.Dimensions));
    }

    private static bool HasScreenOrNodePermission(
        Vortex.Application.Features.Identity.DTOs.PermissionMatrixDto? matrix,
        string screenKey,
        int? menuNodeId,
        string permission) =>
        (matrix?.HasPermission(screenKey, permission) ?? false)
        || (menuNodeId.HasValue && (matrix?.HasNodePermission(menuNodeId.Value, permission) ?? false));
}
