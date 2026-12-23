using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Authorization;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;

namespace Vortex.Tests.SupportCopilot.IdealBehavior;

internal static class IdealBehaviorTestHarness
{
    public const string OllamaTagsUrl = "http://127.0.0.1:11434/api/tags";
    public const string OllamaEmbedUrl = "http://127.0.0.1:11434/api/embed";
    public const string OllamaChatUrl = "http://127.0.0.1:11434/v1/chat/completions";

    public static VortexDbContext CreateInMemoryDb(string? dbName = null)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(dbName ?? $"VortexIdeal_{Guid.NewGuid():N}")
            .Options;
        return new VortexDbContext(opts);
    }

    public static IConfiguration BuildConfig(Dictionary<string, string?>? values = null) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values ?? new Dictionary<string, string?>())
            .Build();

    public static async Task<bool> IsOllamaModelAvailableAsync(string modelPrefix, CancellationToken ct = default)
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            using var res = await client.GetAsync(OllamaTagsUrl, ct);
            if (!res.IsSuccessStatusCode) return false;
            string json = await res.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("models", out var models)) return false;
            foreach (var item in models.EnumerateArray())
            {
                if (item.TryGetProperty("name", out var nProp) &&
                    (nProp.GetString() ?? string.Empty).StartsWith(modelPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return false;
        }
    }

    public static async Task SeedMinimalTenantAndUserAsync(
        VortexDbContext db,
        int companyId,
        int userId,
        string username,
        string roleCode,
        IReadOnlyCollection<int> grantedNodeIds,
        bool isSuperAdmin = false,
        bool grantDelete = false)
    {
        if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == companyId))
        {
            db.Companies.Add(new Company(companyId, $"Vortex Tenant {companyId} S.A.", $"Tenant {companyId}", $"VTX010101{companyId:D3}", $"EMP-{companyId:D3}"));
        }

        if (!await db.SystemUsers.IgnoreQueryFilters().AnyAsync(u => u.Id == userId))
        {
            db.SystemUsers.Add(new SystemUser(userId, username, $"{username}@vortex.local", $"User {username}", "PBKDF2_TEST_HASH", companyId, isSuperAdmin));
        }

        if (!await db.UserCompanyAccesses.IgnoreQueryFilters().AnyAsync(a => a.UserId == userId && a.CompanyId == companyId))
        {
            db.UserCompanyAccesses.Add(new UserCompanyAccess(0, userId, companyId, isActive: true));
        }

        var role = await db.SecurityRoles.IgnoreQueryFilters().FirstOrDefaultAsync(r => r.Code == roleCode);
        if (role == null)
        {
            role = new SecurityRole { Code = roleCode, NameEn = roleCode, NameEs = roleCode, IsActive = true };
            db.SecurityRoles.Add(role);
            await db.SaveChangesAsync();
        }

        if (!await db.UserRoleAssignments.IgnoreQueryFilters().AnyAsync(a => a.UserId == userId && a.RoleId == role.Id && a.CompanyId == companyId))
        {
            db.UserRoleAssignments.Add(new UserRoleAssignment(0, userId, role.Id, companyId));
        }

        foreach (int nodeId in grantedNodeIds)
        {
            if (!await db.RoleMenuPermissions.IgnoreQueryFilters().AnyAsync(p => p.RoleId == role.Id && p.MenuNodeId == nodeId && p.CompanyId == companyId))
            {
                db.RoleMenuPermissions.Add(new RoleMenuPermission(
                    0, role.Id, nodeId,
                    canView: true, canCreate: true, canUpdate: true,
                    canDelete: grantDelete, canExport: true, canExecute: true,
                    companyId: companyId));
            }
        }

        await db.SaveChangesAsync();
    }

    public static PermissionService CreateDbPermissionService(VortexDbContext db, IMemoryCache? cache = null) =>
        new(db, cache ?? new MemoryCache(new MemoryCacheOptions()), NullLogger<PermissionService>.Instance);

    public static (
        ScreenControlService Control,
        RagKnowledgeService Rag,
        OperationalRecordLookupService Lookup,
        ScreenSupportCopilotService Copilot,
        PiiRedactionGuard PiiGuard)
        BuildStack(
            VortexDbContext db,
            IPermissionService? permissionService = null,
            ITextEmbeddingProvider? embeddingProvider = null,
            IEnumerable<ICopilotAiProvider>? aiProviders = null,
            IConfiguration? configuration = null)
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var perms = permissionService ?? CreateDbPermissionService(db, cache);
        var pii = new PiiRedactionGuard();
        var control = new ScreenControlService(db, perms, cache);
        var embedder = embeddingProvider ?? new Deterministic768EmbeddingProvider();
        var rag = new RagKnowledgeService(db, perms, control, embedder, pii, NullLogger<RagKnowledgeService>.Instance);
        var quota = new TenantCopilotQuotaService(db);
        var lookup = new OperationalRecordLookupService(db, control, perms, pii, quota);
        var providers = aiProviders ?? new ICopilotAiProvider[]
        {
            new RuleAwareDiagnosticAiProvider(lookup),
            new OpenAiCompatibleCopilotProvider(new HttpClient(), configuration ?? BuildConfig(), NullLogger<OpenAiCompatibleCopilotProvider>.Instance, pii, lookup)
        };
        var copilot = new ScreenSupportCopilotService(
            db, providers, NullLogger<ScreenSupportCopilotService>.Instance,
            null, control, rag, null, pii, quota);

        return (control, rag, lookup, copilot, pii);
    }

    public sealed class Deterministic768EmbeddingProvider : ITextEmbeddingProvider
    {
        public string ProviderType => HybridNeuralEmbeddingProvider.ModeOllama;
        public string ModelName => "ollama:nomic-embed-text@768";
        public int Dimensions => 768;

        public float[] GenerateEmbedding(string text) =>
            throw new NotSupportedException("Use async embedding generation.");

        public Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken ct = default) =>
            Task.FromResult(BuildVector(text));

        public Task<EmbeddingVectorResult> GenerateEmbeddingDetailedAsync(
            string text, EmbeddingInputKind inputKind, CancellationToken ct = default) =>
            Task.FromResult(new EmbeddingVectorResult(BuildVector(text), ModelName, Dimensions, false));

        public Task<IReadOnlyList<EmbeddingVectorResult>> GenerateEmbeddingsBatchDetailedAsync(
            IReadOnlyList<string> texts, EmbeddingInputKind inputKind, CancellationToken ct = default)
        {
            IReadOnlyList<EmbeddingVectorResult> res = texts
                .Select(t => new EmbeddingVectorResult(BuildVector(t), ModelName, Dimensions, false))
                .ToList();
            return Task.FromResult(res);
        }

        public static float[] BuildVector(string? text)
        {
            var vec = new float[768];
            var tokens = DeterministicLocalEmbeddingProvider.Tokenize(text);
            if (tokens.Count == 0)
            {
                vec[0] = 1.0f;
                return vec;
            }

            foreach (var token in tokens)
            {
                uint h = Fnv1a(token);
                vec[(int)(h % 768)] += 2.0f;
                if (token.Length >= 4)
                {
                    for (int i = 0; i <= token.Length - 3; i++)
                    {
                        vec[(int)(Fnv1a(token.Substring(i, 3)) % 768)] += 0.6f;
                    }
                }
            }

            double sumSq = 0d;
            for (int i = 0; i < vec.Length; i++) sumSq += vec[i] * vec[i];
            if (sumSq > 1e-12)
            {
                float inv = (float)(1.0 / Math.Sqrt(sumSq));
                for (int i = 0; i < vec.Length; i++) vec[i] *= inv;
            }
            return vec;
        }

        private static uint Fnv1a(string text)
        {
            uint hash = 2166136261u;
            foreach (char ch in text)
            {
                hash ^= ch;
                hash *= 16777619u;
            }
            return hash;
        }
    }

    public sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, string, int, Task<HttpResponseMessage>> _handler;
        private int _callCount;

        public List<(Uri? Uri, string Body, Dictionary<string, string> Headers)> Requests { get; } = new();

        public StubHttpMessageHandler(Func<HttpRequestMessage, string, int, Task<HttpResponseMessage>> handler)
        {
            _handler = handler;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            int idx = Interlocked.Increment(ref _callCount);
            string body = request.Content != null ? await request.Content.ReadAsStringAsync(cancellationToken) : string.Empty;
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var h in request.Headers)
            {
                headers[h.Key] = string.Join(",", h.Value);
            }
            Requests.Add((request.RequestUri, body, headers));
            return await _handler(request, body, idx);
        }

        public static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, object payload) =>
            new(statusCode)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
    }

    public sealed class MatrixPermissionService : IPermissionService
    {
        private readonly Dictionary<(int UserId, int CompanyId), PermissionMatrixDto> _matrices = new();

        public void SetMatrix(int userId, int companyId, PermissionMatrixDto matrix) =>
            _matrices[(userId, companyId)] = matrix;

        public Task<Result<PermissionMatrixDto>> GetUserPermissionsAsync(int userId, int companyId, CancellationToken ct = default)
        {
            var m = _matrices.TryGetValue((userId, companyId), out var found)
                ? found
                : new PermissionMatrixDto { UserId = userId, CompanyId = companyId };
            return Task.FromResult(Result<PermissionMatrixDto>.Success(m));
        }

        public Task<Result<bool>> HasPermissionAsync(int userId, int companyId, string screenKey, string permission, CancellationToken ct = default)
        {
            bool ok = _matrices.TryGetValue((userId, companyId), out var m) && m.HasPermission(screenKey, permission);
            return Task.FromResult(Result<bool>.Success(ok));
        }

        public Task<Result<bool>> HasNodePermissionAsync(int userId, int companyId, int menuNodeId, string permission, CancellationToken ct = default)
        {
            bool ok = _matrices.TryGetValue((userId, companyId), out var m) && m.HasNodePermission(menuNodeId, permission);
            return Task.FromResult(Result<bool>.Success(ok));
        }

        public Task InvalidateUserCacheAsync(int userId, int? companyId = null, CancellationToken ct = default) =>
            Task.CompletedTask;
    }
}
