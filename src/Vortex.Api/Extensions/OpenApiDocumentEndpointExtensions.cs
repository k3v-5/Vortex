using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace Vortex.Api.Extensions;

public static class OpenApiDocumentEndpointExtensions
{
    public static WebApplication MapVortexOpenApiDocument(this WebApplication app)
    {
        app.MapGet("/openapi/{documentName}.json", (
            string documentName,
            IApiDescriptionGroupCollectionProvider apiExplorer) =>
        {
            var paths = new SortedDictionary<string, Dictionary<string, object>>(StringComparer.OrdinalIgnoreCase);

            foreach (var group in apiExplorer.ApiDescriptionGroups.Items)
            {
                foreach (var desc in group.Items)
                {
                    var relativePath = "/" + (desc.RelativePath ?? string.Empty).TrimStart('/');
                    if (relativePath.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var method = (desc.HttpMethod ?? "GET").ToLowerInvariant();
                    if (!paths.TryGetValue(relativePath, out var pathOps))
                    {
                        pathOps = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                        paths[relativePath] = pathOps;
                    }

                    var parameters = desc.ParameterDescriptions
                        .Where(p => p.Source.Id == "Path" || p.Source.Id == "Query")
                        .Select(p => new
                        {
                            name = p.Name,
                            @in = p.Source.Id == "Path" ? "path" : "query",
                            required = p.Source.Id == "Path" || p.IsRequired,
                            schema = new { type = MapPrimitiveOpenApiType(p.Type) }
                        })
                        .ToList();

                    var tags = desc.ActionDescriptor.EndpointMetadata
                        .OfType<TagsAttribute>()
                        .SelectMany(t => t.Tags)
                        .Distinct()
                        .ToArray();

                    var op = new Dictionary<string, object>
                    {
                        ["operationId"] = desc.ActionDescriptor.DisplayName ?? $"{method}_{relativePath}",
                        ["tags"] = tags.Length > 0 ? tags : new[] { group.GroupName ?? "Vortex" },
                        ["responses"] = new Dictionary<string, object>
                        {
                            ["200"] = new { description = "OK" },
                            ["400"] = new { description = "Bad Request" },
                            ["401"] = new { description = "Unauthorized" },
                            ["403"] = new { description = "Forbidden" }
                        }
                    };

                    if (parameters.Count > 0)
                    {
                        op["parameters"] = parameters;
                    }

                    pathOps[method] = op;
                }
            }

            var doc = new
            {
                openapi = "3.0.3",
                info = new
                {
                    title = "Vortex Cloud ERP API",
                    version = string.IsNullOrWhiteSpace(documentName) ? "v1" : documentName,
                    description = "Especificación OpenAPI 3.0 autogenerada de endpoints modulares Vortex ERP."
                },
                servers = new[]
                {
                    new { url = "/", description = "Active Vortex API Server" }
                },
                components = new
                {
                    securitySchemes = new
                    {
                        Bearer = new
                        {
                            type = "http",
                            scheme = "bearer",
                            bearerFormat = "JWT"
                        }
                    }
                },
                security = new[]
                {
                    new { Bearer = Array.Empty<string>() }
                },
                paths
            };

            return Results.Json(doc);
        }).AllowAnonymous();

        return app;
    }

    private static string MapPrimitiveOpenApiType(Type? type)
    {
        if (type == null) return "string";
        var underlying = Nullable.GetUnderlyingType(type) ?? type;
        if (underlying == typeof(int) || underlying == typeof(long) || underlying == typeof(short)) return "integer";
        if (underlying == typeof(decimal) || underlying == typeof(double) || underlying == typeof(float)) return "number";
        if (underlying == typeof(bool)) return "boolean";
        return "string";
    }
}
