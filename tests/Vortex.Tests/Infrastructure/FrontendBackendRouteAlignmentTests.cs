using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Infrastructure;

[Collection("ApiIntegrationTests")]
public sealed class FrontendBackendRouteAlignmentTests
{
    private static readonly Regex InterpRegex = new(@"\$\{[^}]*\}", RegexOptions.Compiled);
    private static readonly Regex TemplateParamRegex = new(@"\{[^}]+\}", RegexOptions.Compiled);
    private static readonly Regex CallStartRegex = new(@"\b(request|fetchWithAuth|fetch)\b", RegexOptions.Compiled);
    private static readonly Regex MethodOptionRegex = new(@"method\s*:\s*['""](GET|POST|PUT|PATCH|DELETE)['""]", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly WebApplicationFactory<Program> _factory;

    public FrontendBackendRouteAlignmentTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void AllFrontendApiCalls_MustMatchRegisteredBackendRoutes()
    {
        string repoRoot = ResolveRepoRoot();
        string feApiDir = Path.Combine(repoRoot, "frontend", "src", "api");
        Directory.Exists(feApiDir).Should().BeTrue("el directorio frontend/src/api debe existir");

        var beRoutes = BuildBackendRouteSet();
        var feCalls = ExtractFrontendApiCalls(feApiDir);
        feCalls.Count.Should().BeGreaterThan(2000);

        var unmatched = new List<string>();
        foreach (var (method, normPath, file, line) in feCalls)
        {
            var candidates = new List<string> { normPath };
            string trimmed = normPath;
            while (trimmed.EndsWith("{}", StringComparison.Ordinal))
            {
                trimmed = trimmed[..^2].TrimEnd('/');
                candidates.Add(trimmed);
            }

            if (!candidates.Any(c => beRoutes.Contains((method, c))))
            {
                unmatched.Add($"{method} {normPath} ({Path.GetFileName(file)}:{line})");
            }
        }

        unmatched.Should().BeEmpty("todas las llamadas HTTP del frontend deben coincidir con un endpoint registrado en el backend");
    }

    private HashSet<(string Method, string Path)> BuildBackendRouteSet()
    {
        var set = new HashSet<(string, string)>();
        var endpoints = _factory.Services.GetServices<EndpointDataSource>().SelectMany(s => s.Endpoints).OfType<RouteEndpoint>();
        foreach (var ep in endpoints)
        {
            string raw = "/" + (ep.RoutePattern.RawText ?? string.Empty).TrimStart('/');
            string norm = TemplateParamRegex.Replace(raw, "{}").TrimEnd('/').ToLowerInvariant();
            var methods = ep.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods;
            if (methods == null || methods.Count == 0)
            {
                set.Add(("ANY", norm));
                continue;
            }
            foreach (var m in methods)
            {
                set.Add((m.ToUpperInvariant(), norm));
            }
        }
        return set;
    }

    private static List<(string Method, string Path, string File, int Line)> ExtractFrontendApiCalls(string feApiDir)
    {
        var results = new List<(string, string, string, int)>();
        foreach (var file in Directory.GetFiles(feApiDir, "*.ts*", SearchOption.AllDirectories))
        {
            if (Path.GetFileName(file).Equals("baseClient.ts", StringComparison.OrdinalIgnoreCase)) continue;
            string txt = File.ReadAllText(file);
            foreach (Match m in CallStartRegex.Matches(txt))
            {
                string fnName = m.Groups[1].Value;
                int pos = SkipWhitespaceAndGenerics(txt, m.Index + m.Length);
                if (pos < 0 || pos >= txt.Length || txt[pos] != '(') continue;
                pos++;
                while (pos < txt.Length && char.IsWhiteSpace(txt[pos])) pos++;
                if (pos >= txt.Length || (txt[pos] != '\'' && txt[pos] != '"' && txt[pos] != '`')) continue;

                char quote = txt[pos++];
                if (!TryReadQuotedLiteral(txt, quote, ref pos, out string rawUrl)) continue;

                string tail = txt.Substring(pos, Math.Min(450, txt.Length - pos));
                int cut = tail.IndexOf(");", StringComparison.Ordinal);
                if (cut >= 0) tail = tail[..cut];
                var mm = MethodOptionRegex.Match(tail);
                string method = mm.Success ? mm.Groups[1].Value.ToUpperInvariant() : "GET";

                string urlPath = NormalizeTemplateUrl(rawUrl.Trim()).Split('?')[0].Trim();
                if (rawUrl.Contains("${API_BASE}", StringComparison.Ordinal))
                {
                    int idx = urlPath.IndexOf("{}", StringComparison.Ordinal);
                    if (idx >= 0) urlPath = string.Concat(urlPath.AsSpan(0, idx), "/api/v1", urlPath.AsSpan(idx + 2));
                }
                else if (fnName == "fetch")
                {
                    if (!urlPath.StartsWith("/api/", StringComparison.Ordinal)) continue;
                }
                else if (urlPath.StartsWith('/') && !urlPath.StartsWith("/api/", StringComparison.Ordinal))
                {
                    urlPath = "/api/v1" + urlPath;
                }
                else if (!urlPath.StartsWith("/api/", StringComparison.Ordinal))
                {
                    continue;
                }

                string norm = urlPath.TrimEnd('/').ToLowerInvariant();
                int lineNo = txt[..m.Index].Count(c => c == '\n') + 1;
                results.Add((method, norm, file, lineNo));
            }
        }
        return results;
    }

    private static int SkipWhitespaceAndGenerics(string txt, int pos)
    {
        while (pos < txt.Length && char.IsWhiteSpace(txt[pos])) pos++;
        if (pos < txt.Length && txt[pos] == '<')
        {
            int depth = 0;
            while (pos < txt.Length)
            {
                if (txt[pos] == '<') depth++;
                else if (txt[pos] == '>' && --depth == 0) { pos++; break; }
                pos++;
            }
            while (pos < txt.Length && char.IsWhiteSpace(txt[pos])) pos++;
        }
        return pos;
    }

    private static bool TryReadQuotedLiteral(string txt, char quote, ref int pos, out string literal)
    {
        int start = pos;
        int tplDepth = 0;
        while (pos < txt.Length)
        {
            if (txt[pos] == '\\') { pos += 2; continue; }
            if (quote == '`' && txt[pos] == '$' && pos + 1 < txt.Length && txt[pos + 1] == '{') { tplDepth++; pos += 2; continue; }
            if (quote == '`' && tplDepth > 0)
            {
                if (txt[pos] == '{') tplDepth++;
                else if (txt[pos] == '}') tplDepth--;
                pos++;
                continue;
            }
            if (txt[pos] == quote)
            {
                literal = txt[start..pos];
                pos++;
                return true;
            }
            pos++;
        }
        literal = string.Empty;
        return false;
    }

    private static string NormalizeTemplateUrl(string raw)
    {
        var sb = new StringBuilder(raw.Length);
        for (int i = 0; i < raw.Length;)
        {
            if (raw[i] == '$' && i + 1 < raw.Length && raw[i + 1] == '{')
            {
                int depth = 1, j = i + 2;
                while (j < raw.Length && depth > 0)
                {
                    if (raw[j] == '{') depth++;
                    else if (raw[j] == '}') depth--;
                    j++;
                }
                sb.Append("{}");
                i = j;
            }
            else
            {
                sb.Append(raw[i++]);
            }
        }
        return InterpRegex.Replace(sb.ToString(), "{}");
    }

    private static string ResolveRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Vortex.slnx")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new DirectoryNotFoundException("No se encontró la raíz del repositorio Vortex.slnx");
    }
}
