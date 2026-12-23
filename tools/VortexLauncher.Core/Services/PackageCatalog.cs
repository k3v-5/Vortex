using VortexLauncher.Core.Models;

namespace VortexLauncher.Core.Services;

public static class PackageCatalog
{
    public static readonly IReadOnlyList<PackageSpec> Packages =
    [
        new("dotnet8", ".NET 8 SDK", ".NET 8 SDK", "Microsoft.DotNet.SDK.8", true,
            "Compila y ejecuta el backend Vortex.Api", "Builds and runs the Vortex.Api backend"),
        new("nodejs", "Node.js LTS + npm", "Node.js LTS + npm", "OpenJS.NodeJS.LTS", true,
            "Compila y sirve el frontend React / Vite", "Builds and serves the React / Vite frontend"),
        new("docker", "Docker Desktop", "Docker Desktop", "Docker.DockerDesktop", false,
            "Recomendado para PostgreSQL 17 + pgvector y microservicios", "Recommended for PostgreSQL 17 + pgvector and microservices"),
        new("pg17", "PostgreSQL 17 (Local)", "PostgreSQL 17 (Local)", "PostgreSQL.PostgreSQL.17", false,
            "Base de datos persistente sin Docker", "Persistent local database without Docker"),
        new("python", "Python 3.12", "Python 3.12", "Python.Python.3.12", false,
            "Scripts de verificación y auditoría", "Verification and audit scripts"),
        new("ollama", "Ollama (IA local)", "Ollama (Local AI)", "Ollama.Ollama", false,
            "Copiloto local (nomic-embed-text + qwen2.5:3b)", "Local copilot (nomic-embed-text + qwen2.5:3b)")
    ];

    public static readonly IReadOnlyList<string> OllamaModels =
    [
        "nomic-embed-text",
        "qwen2.5:3b"
    ];

    public static readonly HashSet<string> AllowedDockerProfiles = new(StringComparer.OrdinalIgnoreCase)
    {
        "core",
        "integrations",
        "observability",
        "devtools"
    };

    public static readonly IReadOnlyList<PresetSpec> Presets =
    [
        new(
            "inmemory",
            "Probar Ahora (Sin BD)",
            "Quick Test (No DB)",
            "Arranca al instante en memoria con datos semilla. No requiere PostgreSQL ni Docker.",
            "Starts instantly in memory with demo seed data. No PostgreSQL or Docker needed.",
            "MÁS RÁPIDO",
            "FASTEST",
            false,
            false
        ),
        new(
            "local-pg",
            "Entorno Local Persistente",
            "Local Persistent DB",
            "Usa PostgreSQL 17 en este equipo, aplica semilla automática y abre Vortex ERP.",
            "Uses local PostgreSQL 17 on this PC, runs auto-seeding, and opens Vortex ERP.",
            "RECOMENDADO",
            "RECOMMENDED",
            false,
            true
        ),
        new(
            "docker-pg",
            "Docker solo BD + App Local",
            "Docker DB Only + Local App",
            "Levanta postgres con pgvector en Docker y corre Backend/Frontend localmente para depurar rápido.",
            "Starts postgres with pgvector in Docker while running Backend/Frontend locally for fast dev.",
            "HIBRIDO",
            "HYBRID",
            true,
            false
        ),
        new(
            "docker-full",
            "Stack Completo (Docker)",
            "Full Stack (Docker)",
            "Ejecuta Docker Compose con los perfiles elegidos (core, integrations, observability, devtools).",
            "Runs Docker Compose with selected profiles (core, integrations, observability, devtools).",
            "COMPLETO",
            "FULL STACK",
            true,
            false
        )
    ];

    public static readonly IReadOnlyList<DemoUserSpec> DemoUsers =
    [
        new("admin", "admin@vortex.local", "Super Administrador", "Super Administrator", "Todas las pantallas", "All screens"),
        new("qa.tester", "qa.tester@vortex.local", "Evaluador QA Universal", "Universal QA Evaluator", "Multi-empresa (sin Delete)", "Multi-company (no Delete)"),
        new("trafico", "trafico@vortex.local", "Operador de Tráfico y Flota", "Fleet & Dispatch Manager", "Operaciones de Flota", "Fleet Operations"),
        new("taller", "taller@vortex.local", "Jefe de Taller Mecánico", "Workshop Manager", "Mantenimiento y Taller", "Maintenance & Workshop"),
        new("facturacion", "facturacion@vortex.local", "Especialista Fiscal CFDI", "CFDI Billing Specialist", "Facturación CFDI 4.0", "CFDI 4.0 Billing"),
        new("combustible", "combustible@vortex.local", "Despachador de Combustible", "Fuel Controller", "Combustible y Patios", "Fuel & Yards"),
        new("nomina", "nomina@vortex.local", "Liquidador de Choferes", "Payroll Officer", "Nómina y Capital Humano", "Payroll & HR"),
        new("tesoreria", "tesoreria@vortex.local", "Analista de Tesorería", "Treasury Analyst", "Tesorería y Bancos", "Treasury & Banking"),
        new("comercial", "comercial@vortex.local", "Ejecutivo Comercial", "Commercial Executive", "Comercial y Clientes", "Commercial & Customers"),
        new("bi", "bi@vortex.local", "Director de Operaciones", "Executive Viewer", "Dirección y Analítica", "Executive Analytics"),
        new("seguridad", "seguridad@vortex.local", "Administrador de Seguridad", "Security Admin", "Seguridad y Configuración", "Security & Settings")
    ];

    public static string? ResolveWingetId(string key) =>
        Packages.FirstOrDefault(p => string.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase))?.WingetId;

    public static IReadOnlyList<string> FilterAllowedKeys(IEnumerable<string> keys) =>
        keys.Select(k => k.Trim())
            .Where(k => ResolveWingetId(k) is not null)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
