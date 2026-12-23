using System.Text;
using FluentAssertions;
using VortexLauncher.Core.Models;
using VortexLauncher.Core.Services;

namespace VortexLauncher.Tests;

public sealed class LauncherCoreTests : IDisposable
{
    private readonly string _tempDir;

    public LauncherCoreTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"vortex_launcher_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void EnsureEnvFile_CreatesUtf8NoBom_PreservesDollarSigns_AndGeneratesUniqueSecrets()
    {
        var example = string.Join(Environment.NewLine,
            "ASPNETCORE_ENVIRONMENT=Development",
            "SEED_DEMO_DATA=false",
            "JWT_SIGNING_KEY=initial",
            "SEED_DEFAULT_PASSWORD=" + "initial",
            "POSTGRES_PASSWORD=" + "initial",
            "DATABASE_CONNECTION_STRING=initial",
            "VALKEY_PASSWORD=" + "initial",
            "VALKEY_CONNECTION_STRING=initial",
            "RABBITMQ_DEFAULT_PASS=initial",
            "SEAWEEDFS_S3_SECRET_KEY=initial",
            "OPENBAO_DEV_ROOT_TOKEN_ID=initial",
            "GRAFANA_ADMIN_PASSWORD=" + "initial",
            "Cors__AllowedOrigins__0=http://localhost:5173",
            "Cors__AllowedOrigins__1=http://127.0.0.1:5173");
        File.WriteAllText(Path.Combine(_tempDir, ".env.example"), example, new UTF8Encoding(false));

        var trickyPw = "My$1&Safe$Pass!2026";
        var res = EnvFileService.EnsureEnvFile(_tempDir, trickyPw);

        res.Success.Should().BeTrue();
        res.Value!.Created.Should().BeTrue();
        res.Value.GeneratedSeedPassword.Should().BeEmpty();

        var bytes = File.ReadAllBytes(res.Value.Path);
        bytes.Take(3).Should().NotEqual([0xEF, 0xBB, 0xBF], "UTF-8 BOM breaks .env loaders");

        var parsed = EnvFileService.ReadDotEnv(_tempDir);
        parsed["SEED_DEMO_DATA"].Should().Be("true");
        parsed["SEED_DEFAULT_PASSWORD"].Should().Be(trickyPw);
        parsed["JWT_SIGNING_KEY"].Length.Should().BeGreaterThan(60);
        parsed["POSTGRES_PASSWORD"].Should().NotBe("initial");
        parsed["DATABASE_CONNECTION_STRING"].Should().Contain($"Password={parsed["POSTGRES_PASSWORD"]};");
        parsed["Cors__AllowedOrigins__0"].Should().Be("http://localhost:3000");

        // Second call without forceOverwrite preserves existing file
        var second = EnvFileService.EnsureEnvFile(_tempDir, "DifferentPw!");
        second.Success.Should().BeTrue();
        second.Value!.Created.Should().BeFalse();
        EnvFileService.ReadSeedPassword(_tempDir).Should().Be(trickyPw);
    }

    [Fact]
    public void EnsureEnvFile_GeneratesRandomPassword_WhenBlank()
    {
        File.WriteAllText(Path.Combine(_tempDir, ".env.example"), "SEED_DEFAULT_PASSWORD=" + "placeholder\n");
        var res = EnvFileService.EnsureEnvFile(_tempDir, "");
        res.Success.Should().BeTrue();
        res.Value!.GeneratedSeedPassword.Should().NotBeNullOrWhiteSpace();
        res.Value.GeneratedSeedPassword.Should().EndWith("!9aZ");
        EnvFileService.ReadSeedPassword(_tempDir).Should().Be(res.Value.GeneratedSeedPassword);
    }

    [Fact]
    public void DockerCommandBuilder_FiltersOutUnknownProfiles()
    {
        var args = DockerCommandBuilder.BuildUpArgs(["core", "EVIL;rm -rf /", "OBSERVABILITY", "unknown"], buildImages: true);
        args.Should().Equal("compose", "--profile", "core", "--profile", "observability", "up", "-d", "--build");

        var pgOnly = DockerCommandBuilder.BuildPostgresOnlyUpArgs();
        pgOnly.Should().Equal("compose", "up", "-d", "postgres");
    }

    [Fact]
    public void PackageCatalog_AllowlistAndDemoUsers_AreValid()
    {
        PackageCatalog.ResolveWingetId("dotnet8").Should().Be("Microsoft.DotNet.SDK.8");
        PackageCatalog.ResolveWingetId("malicious-pkg").Should().BeNull();
        PackageCatalog.FilterAllowedKeys(["dotnet8", "evil", "DOCKER", "dotnet8"])
            .Should().Equal("dotnet8", "DOCKER");

        PackageCatalog.DemoUsers.Select(u => u.Username).Should().Contain(
            ["admin", "qa.tester", "trafico", "taller", "facturacion", "combustible", "nomina", "tesoreria", "comercial", "bi", "seguridad"]);
    }

    [Fact]
    public void PortInspector_ParseNetstatListeners_ExtractsTcpListeningPortsAndPids()
    {
        const string sample = """
            Active Connections
              Proto  Local Address          Foreign Address        State           PID
              TCP    0.0.0.0:3000           0.0.0.0:0              LISTENING       12345
              TCP    127.0.0.1:5175         0.0.0.0:0              LISTENING       23456
              TCP    [::]:5432              [::]:0                 LISTENING       34567
              TCP    127.0.0.1:5175         127.0.0.1:60123        ESTABLISHED     99999
              UDP    0.0.0.0:11434          *:*                                    44444
            """;

        var map = PortInspector.ParseNetstatListeners(sample);
        map.Should().ContainKey(3000).WhoseValue.Should().Be(12345);
        map.Should().ContainKey(5175).WhoseValue.Should().Be(23456);
        map.Should().ContainKey(5432).WhoseValue.Should().Be(34567);
        map.Should().NotContainKey(11434);
    }

    [Fact]
    public void SettingsStore_RoundTripsAndSanitizesThemeAndLanguage()
    {
        var path = Path.Combine(_tempDir, "settings.json");
        var store = new SettingsStore(path);

        var save = store.Save(new LauncherSettings(Language: "xx", Theme: "neon", LastRepoRoot: _tempDir, LastPreset: "inmemory", AutoOpenBrowser: false));
        save.Success.Should().BeTrue();

        var loaded = store.Load();
        loaded.Language.Should().Be("es");
        loaded.Theme.Should().Be("dark");
        loaded.LastRepoRoot.Should().Be(_tempDir);
        loaded.LastPreset.Should().Be("inmemory");
        loaded.AutoOpenBrowser.Should().BeFalse();

        store.Save(loaded with { Language = "en", Theme = "light" });
        var reloaded = store.Load();
        reloaded.Language.Should().Be("en");
        reloaded.Theme.Should().Be("light");
    }

    [Fact]
    public void RepoLocator_ValidatesRequiredVortexStructure()
    {
        RepoLocator.IsValidRepoRoot(_tempDir).Should().BeFalse();

        File.WriteAllText(Path.Combine(_tempDir, "Vortex.sln"), "");
        File.WriteAllText(Path.Combine(_tempDir, ".env.example"), "");
        Directory.CreateDirectory(Path.Combine(_tempDir, "frontend"));
        Directory.CreateDirectory(Path.Combine(_tempDir, "src", "Vortex.Api"));
        File.WriteAllText(Path.Combine(_tempDir, "src", "Vortex.Api", "Vortex.Api.csproj"), "");

        RepoLocator.IsValidRepoRoot(_tempDir).Should().BeTrue();
        var nested = Directory.CreateDirectory(Path.Combine(_tempDir, "tools", "VortexLauncher", "dist")).FullName;
        RepoLocator.FindRepoRoot(nested).Should().Be(_tempDir);
    }

    [Theory]
    [InlineData("docker-full", true, false, false, "local-pg", true)]
    [InlineData("docker-pg", false, false, false, "inmemory", true)]
    [InlineData("local-pg", false, false, false, "inmemory", true)]
    [InlineData("local-pg", false, true, false, "docker-pg", true)]
    [InlineData("docker-full", true, true, false, "docker-full", false)]
    [InlineData("docker-full", true, true, true, "docker-full", false)]
    public void StartupResolverService_ResolvesBestFallbackWithoutDeadEnds(
        string requested, bool hasLocalPg, bool dockerInstalled, bool dockerRunning,
        string expectedEffective, bool expectedFallback)
    {
        var res = StartupResolverService.ResolvePreset(requested, hasLocalPg, dockerInstalled, dockerRunning);
        res.EffectivePreset.Should().Be(expectedEffective);
        res.UsedFallback.Should().Be(expectedFallback);
    }

    [Fact]
    public void StartupResolverService_PickBestPreset_PrefersLocalPgThenDockerThenInMemory()
    {
        StartupResolverService.PickBestPreset(true, false, false).Should().Be("local-pg");
        StartupResolverService.PickBestPreset(false, true, true).Should().Be("docker-pg");
        StartupResolverService.PickBestPreset(false, true, false).Should().Be("docker-pg");
        StartupResolverService.PickBestPreset(false, false, false).Should().Be("inmemory");
    }

    [Fact]
    public void ExtractPasswordFromConnectionString_HandlesValuesAndEmptySafely()
    {
        var sample = "Host=localhost;Port=5432;Database=vortex_db;Username=vortex_user;Password=" + "Abc$123;Include Error Detail=true;";
        LocalServiceBootstrapper.ExtractPasswordFromConnectionString(sample).Should().Be("Abc$123");
        LocalServiceBootstrapper.ExtractPasswordFromConnectionString("Host=localhost;Password=;").Should().BeEmpty();
        LocalServiceBootstrapper.ExtractPasswordFromConnectionString(null).Should().BeEmpty();
    }

    [Fact]
    public async Task ManagedProcessSlot_CapturesExitErrorImmediately()
    {
        var logs = new List<string>();
        var slot = new ManagedProcessSlot("API", (_, msg) => logs.Add(msg), () => { });
        var psi = OperatingSystem.IsWindows()
            ? new System.Diagnostics.ProcessStartInfo("cmd.exe") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true }
            : new System.Diagnostics.ProcessStartInfo("sh") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
        if (OperatingSystem.IsWindows()) { psi.ArgumentList.Add("/c"); psi.ArgumentList.Add("echo 28P01: auth failed 1>&2 & exit /b 42"); }
        else { psi.ArgumentList.Add("-c"); psi.ArgumentList.Add("echo '28P01: auth failed' >&2; exit 42"); }

        var proc = slot.Start(psi);
        proc.Should().NotBeNull();
        await proc!.WaitForExitAsync();
        await Task.Delay(120);

        slot.IsAlive.Should().BeFalse();
        slot.LastError.Should().Contain("28P01");
    }

    [Fact]
    public void ProcessRunnerService_MergePathEntries_DeduplicatesAndPreservesOrder()
    {
        var sep = Path.PathSeparator;
        var merged = ProcessRunnerService.MergePathEntries(
            $"C:\\Tools{sep}C:\\Program Files\\dotnet",
            $"\"C:\\tools\"{sep}C:\\Users\\Demo\\AppData\\Local\\Programs\\node",
            "");

        var parts = merged.Split(sep);
        parts.Should().Equal("C:\\Tools", "C:\\Program Files\\dotnet", "C:\\Users\\Demo\\AppData\\Local\\Programs\\node");
    }

    [Theory]
    [InlineData("quick-test", false, false, false, false, "inmemory", false, new[] { "dotnet8", "nodejs" })]
    [InlineData("docker-db", true, true, false, false, "docker-pg", false, new[] { "docker" })]
    [InlineData("with-ollama", true, true, false, false, "inmemory", true, new[] { "ollama" })]
    public void QuickSetupService_ComputeMissingPackages_ReturnsOnlyMissingTools(
        string profile, bool hasDotnet, bool hasNode, bool hasDocker, bool hasOllama,
        string expectedPreset, bool expectedPull, string[] expectedMissing)
    {
        var tools = new List<ToolStatus>
        {
            new("dotnet8", ".NET 8", ".NET 8", hasDotnet, true, hasDotnet, "", ""),
            new("nodejs", "Node", "Node", hasNode, true, hasNode, "", ""),
            new("docker", "Docker", "Docker", hasDocker, false, hasDocker, "", ""),
            new("ollama", "Ollama", "Ollama", hasOllama, false, hasOllama, "", "")
        };

        var missing = QuickSetupService.ComputeMissingPackages(profile, tools, out var pullOllama, out var targetPreset);
        targetPreset.Should().Be(expectedPreset);
        pullOllama.Should().Be(expectedPull);
        missing.Should().Equal(expectedMissing);
    }
}
