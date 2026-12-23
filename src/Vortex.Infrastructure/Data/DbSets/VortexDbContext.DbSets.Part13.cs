using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class VortexDbContext
{
    public DbSet<ScreenManifest> ScreenManifests => Set<ScreenManifest>();
    public DbSet<ScreenFieldSpec> ScreenFieldSpecs => Set<ScreenFieldSpec>();
    public DbSet<ScreenActionSpec> ScreenActionSpecs => Set<ScreenActionSpec>();
    public DbSet<TenantFeatureFlag> TenantFeatureFlags => Set<TenantFeatureFlag>();
    public DbSet<ScreenBusinessRuleBinding> ScreenBusinessRuleBindings => Set<ScreenBusinessRuleBinding>();
    public DbSet<ScreenVisualGuide> ScreenVisualGuides => Set<ScreenVisualGuide>();
    public DbSet<ScreenVisualGuideStep> ScreenVisualGuideSteps => Set<ScreenVisualGuideStep>();
    public DbSet<KnowledgeChunk> KnowledgeChunks => Set<KnowledgeChunk>();
    public DbSet<TenantCopilotQuota> TenantCopilotQuotas => Set<TenantCopilotQuota>();
    public DbSet<McpToolInvocationAudit> McpToolInvocationAudits => Set<McpToolInvocationAudit>();
}
