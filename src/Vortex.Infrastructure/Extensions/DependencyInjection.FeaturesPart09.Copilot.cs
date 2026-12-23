using System;
using System.Net.Http;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.ScreenControl.Validators;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    private static readonly HttpClient CopilotFallbackHttpClient = new(
        new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2) })
    {
        Timeout = TimeSpan.FromSeconds(65)
    };

    internal static IServiceCollection AddCopilotAndScreenControlServices(this IServiceCollection services)
    {
        services.AddOptions<CopilotLlmOptions>();
        services.AddSingleton<IOptionsChangeTokenSource<CopilotLlmOptions>>(sp =>
            new ConfigurationChangeTokenSource<CopilotLlmOptions>(
                Options.DefaultName,
                (IConfiguration?)sp.GetService<IConfiguration>()?.GetSection(CopilotLlmOptions.SectionName)
                ?? new ConfigurationBuilder().Build()));
        services.AddSingleton<IConfigureOptions<CopilotLlmOptions>>(sp =>
            new ConfigureOptions<CopilotLlmOptions>(opts =>
                sp.GetService<IConfiguration>()?.GetSection(CopilotLlmOptions.SectionName).Bind(opts)));

        services.AddSingleton<LlmCircuitBreaker>();
        services.AddScoped<LlmChainExecutor>(sp => new LlmChainExecutor(
            sp.GetServices<ICopilotAiProvider>(),
            sp.GetService<IConfiguration>(),
            sp.GetRequiredService<LlmCircuitBreaker>(),
            sp.GetService<ILogger<LlmChainExecutor>>(),
            sp.GetService<IOptionsMonitor<CopilotLlmOptions>>()));

        services.AddScoped<OpenAiCompatibleCopilotProvider>(sp => new OpenAiCompatibleCopilotProvider(
            sp.GetService<HttpClient>() ?? CopilotFallbackHttpClient,
            sp.GetService<IConfiguration>() ?? new ConfigurationBuilder().Build(),
            sp.GetRequiredService<ILogger<OpenAiCompatibleCopilotProvider>>(),
            sp.GetService<IPiiRedactionGuard>(),
            sp.GetService<IOperationalRecordLookupService>(),
            sp.GetService<IVortexMcpServerService>(),
            sp.GetService<IOptionsMonitor<CopilotLlmOptions>>()));

        services.AddScoped<AnthropicCopilotProvider>(sp => new AnthropicCopilotProvider(
            sp.GetService<HttpClient>() ?? CopilotFallbackHttpClient,
            sp.GetService<IConfiguration>() ?? new ConfigurationBuilder().Build(),
            sp.GetRequiredService<ILogger<AnthropicCopilotProvider>>(),
            sp.GetService<IPiiRedactionGuard>(),
            sp.GetService<IOperationalRecordLookupService>(),
            sp.GetService<IVortexMcpServerService>(),
            sp.GetService<IOptionsMonitor<CopilotLlmOptions>>()));

        services.AddScoped<GeminiCopilotProvider>(sp => new GeminiCopilotProvider(
            sp.GetService<HttpClient>() ?? CopilotFallbackHttpClient,
            sp.GetService<IConfiguration>() ?? new ConfigurationBuilder().Build(),
            sp.GetRequiredService<ILogger<GeminiCopilotProvider>>(),
            sp.GetService<IPiiRedactionGuard>(),
            sp.GetService<IOperationalRecordLookupService>(),
            sp.GetService<IVortexMcpServerService>(),
            sp.GetService<IOptionsMonitor<CopilotLlmOptions>>()));

        services.AddScoped<ICopilotAiProvider, RuleAwareDiagnosticAiProvider>();
        services.AddScoped<ICopilotAiProvider>(sp => sp.GetRequiredService<OpenAiCompatibleCopilotProvider>());
        services.AddScoped<ICopilotAiProvider>(sp => sp.GetRequiredService<AnthropicCopilotProvider>());
        services.AddScoped<ICopilotAiProvider>(sp => sp.GetRequiredService<GeminiCopilotProvider>());

        services.AddScoped<IScreenSupportCopilotService, ScreenSupportCopilotService>();
        services.AddScoped<IScreenControlService, ScreenControlService>();
        services.AddScoped<IVisualGuideService, VisualGuideService>();
        services.AddSingleton<DeterministicLocalEmbeddingProvider>();
        services.AddSingleton<ITextEmbeddingProvider, HybridNeuralEmbeddingProvider>();
        services.AddSingleton<IPiiRedactionGuard, PiiRedactionGuard>();
        services.AddScoped<IRagKnowledgeService, RagKnowledgeService>();
        services.AddScoped<ITenantCopilotQuotaService, TenantCopilotQuotaService>();
        services.AddScoped<IOperationalRecordLookupService, OperationalRecordLookupService>();
        services.AddScoped<IVortexMcpServerService, VortexMcpServerService>();

        services.AddScoped<IValidator<UpsertScreenManifestRequest>, UpsertScreenManifestRequestValidator>();
        services.AddScoped<IValidator<UpsertTenantFeatureFlagRequest>, UpsertTenantFeatureFlagRequestValidator>();
        services.AddScoped<IValidator<UpsertVisualGuideRequest>, UpsertVisualGuideRequestValidator>();
        services.AddScoped<IValidator<ApproveVisualGuideRequest>, ApproveVisualGuideRequestValidator>();
        services.AddScoped<IValidator<RagSearchRequest>, RagSearchRequestValidator>();
        services.AddScoped<IValidator<CreateSupportSessionRequestDto>, CreateSupportSessionRequestValidator>();
        services.AddScoped<IValidator<SendSupportMessageRequestDto>, SendSupportMessageRequestValidator>();
        services.AddScoped<IValidator<EscalateSupportSessionRequestDto>, EscalateSupportSessionRequestValidator>();
        services.AddScoped<IValidator<SubmitUserSupportFeedbackRequestDto>, SubmitUserSupportFeedbackRequestValidator>();
        services.AddScoped<IValidator<SubmitCompanyLlmAuditRequestDto>, SubmitCompanyLlmAuditRequestValidator>();
        services.AddScoped<IValidator<ExecutiveReplyRequestDto>, ExecutiveReplyRequestValidator>();
        services.AddScoped<IValidator<TenantCopilotSettingsDto>, TenantCopilotSettingsValidator>();

        return services;
    }
}
