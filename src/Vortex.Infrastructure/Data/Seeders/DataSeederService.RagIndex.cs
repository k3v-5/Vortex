using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Authorization.DTOs;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.ScreenControl;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private sealed class SeederNoOpPermissionService : IPermissionService
    {
        public Task<Result<PermissionMatrixDto>> GetUserPermissionsAsync(int userId, int companyId, CancellationToken ct = default) =>
            Task.FromResult(Result<PermissionMatrixDto>.Success(new PermissionMatrixDto()));
        public Task<Result<bool>> HasPermissionAsync(int userId, int companyId, string screenKey, string permission, CancellationToken ct = default) =>
            Task.FromResult(Result<bool>.Success(false));
        public Task<Result<bool>> HasNodePermissionAsync(int userId, int companyId, int menuNodeId, string permission, CancellationToken ct = default) =>
            Task.FromResult(Result<bool>.Success(false));
        public Task InvalidateUserCacheAsync(int userId, int? companyId = null, CancellationToken ct = default) =>
            Task.CompletedTask;
    }

    /// <summary>
    /// Seeds or incrementally upgrades KnowledgeChunks across all controlled manifests, rules, and approved guides
    /// whenever new/upgraded screens are added or the active ITextEmbeddingProvider model changes.
    /// </summary>
    private async Task SeedInitialRagKnowledgeChunksAsync(bool forceCatalogReindex, CancellationToken ct)
    {
        var embedder = _embeddingProvider ?? new DeterministicLocalEmbeddingProvider();
        string targetModel = embedder.ModelName;

        int activeManifestCount = await _context.ScreenManifests
            .IgnoreQueryFilters()
            .CountAsync(m => !m.IsDeleted && m.IsActive, ct);

        int coveredScreens = await _context.KnowledgeChunks
            .IgnoreQueryFilters()
            .Where(c => !c.IsDeleted && c.IsActive)
            .Select(c => c.ScreenKey)
            .Distinct()
            .CountAsync(ct);

        bool hasMismatchedModel = await _context.KnowledgeChunks
            .IgnoreQueryFilters()
            .AnyAsync(c => !c.IsDeleted && c.IsActive && c.EmbeddingModel != targetModel, ct);

        bool hasObsoleteGenericChunks = await _context.KnowledgeChunks
            .IgnoreQueryFilters()
            .AnyAsync(c => !c.IsDeleted && c.IsActive
                && (c.SourceKey == "primaryIdentifier"
                    || c.SourceKey == "operationalStatus"
                    || c.SourceKey == "searchFilter"), ct);

        if (!forceCatalogReindex
            && !hasObsoleteGenericChunks
            && coveredScreens >= activeManifestCount
            && !hasMismatchedModel
            && activeManifestCount > 0)
        {
            return;
        }

        var pii = new PiiRedactionGuard();
        var noPerm = new SeederNoOpPermissionService();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var controlSvc = new ScreenControlService(_context, noPerm, cache);
        var ragSvc = new RagKnowledgeService(_context, noPerm, controlSvc, embedder, pii);

        await ragSvc.ReindexAsync(0, "SYSTEM", ct);
    }
}
