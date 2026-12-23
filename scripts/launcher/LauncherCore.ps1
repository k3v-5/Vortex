param(
    [switch]$SelfTest
)

$script:VortexRepoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path

$script:VortexPackages = @(
    @{ Key = "dotnet8";  Label = ".NET 8 SDK";                 WingetId = "Microsoft.DotNet.SDK.8";  Required = $true;  Note = "Necesario para compilar y correr la API" },
    @{ Key = "nodejs";   Label = "Node.js LTS + npm";          WingetId = "OpenJS.NodeJS.LTS";       Required = $true;  Note = "Necesario para el frontend React / Vite" },
    @{ Key = "docker";   Label = "Docker Desktop";             WingetId = "Docker.DockerDesktop";    Required = $false; Note = "Recomendado para PostgreSQL 17 + pgvector y microservicios" },
    @{ Key = "pg17";     Label = "PostgreSQL 17 (Local)";      WingetId = "PostgreSQL.PostgreSQL.17";Required = $false; Note = "Opcional si no usas Docker ni modo InMemory" },
    @{ Key = "python";   Label = "Python 3.12";                WingetId = "Python.Python.3.12";      Required = $false; Note = "Opcional para scripts de verificacion y guias" },
    @{ Key = "ollama";   Label = "Ollama (Copiloto IA local)"; WingetId = "Ollama.Ollama";           Required = $false; Note = "Opcional para IA local (nomic-embed-text + qwen2.5:3b)" }
)

function Get-VortexRepoRoot {
    return $script:VortexRepoRoot
}

function Get-VortexPackageCatalog {
    return $script:VortexPackages
}

function Test-VortexTcpPort {
    param(
        [string]$HostName = "127.0.0.1",
        [int]$Port,
        [int]$TimeoutMs = 400
    )
    $client = New-Object System.Net.Sockets.TcpClient
    try {
        $iar = $client.BeginConnect($HostName, $Port, $null, $null)
        if (-not $iar.AsyncWaitHandle.WaitOne($TimeoutMs, $false)) { return $false }
        $client.EndConnect($iar)
        return $true
    }
    catch {
        return $false
    }
    finally {
        $client.Dispose()
    }
}

function Find-VortexLocalPgBin {
    $candidates = @(
        (Join-Path $env:USERPROFILE "Tools\pgsql17\bin"),
        "C:\Program Files\PostgreSQL\17\bin"
    )
    foreach ($dir in $candidates) {
        if ($dir -and (Test-Path (Join-Path $dir "pg_ctl.exe"))) {
            return $dir
        }
    }
    $pgCmd = Get-Command pg_ctl -ErrorAction SilentlyContinue
    if ($pgCmd) { return (Split-Path $pgCmd.Source -Parent) }
    return $null
}

function Get-VortexLocalPgDataDir {
    $localPortable = Join-Path $env:USERPROFILE "Tools\pgsql17\data"
    if (Test-Path (Join-Path $localPortable "PG_VERSION")) {
        return $localPortable
    }
    $programData = "C:\Program Files\PostgreSQL\17\data"
    if (Test-Path (Join-Path $programData "PG_VERSION")) {
        return $programData
    }
    return $localPortable
}

function Get-VortexToolStatus {
    $root = Get-VortexRepoRoot
    $items = @()

    $wingetCmd = Get-Command winget -ErrorAction SilentlyContinue
    $items += [pscustomobject]@{
        Key = "winget"; Name = "winget (Gestor Windows)"; Installed = ($null -ne $wingetCmd)
        Required = $false; Detail = if ($wingetCmd) { "Disponible" } else { "No detectado" }
    }

    $dotnetCmd = Get-Command dotnet -ErrorAction SilentlyContinue
    $dotnet8Ok = $false
    $dotnetDetail = "No instalado"
    if ($dotnetCmd) {
        $sdks = @(& dotnet --list-sdks 2>$null)
        $sdk8 = $sdks | Where-Object { $_ -match "^8\." } | Select-Object -First 1
        if ($sdk8) {
            $dotnet8Ok = $true
            $dotnetDetail = "SDK $($sdk8.Split(' ')[0])"
        } elseif ($sdks.Count -gt 0) {
            $dotnetDetail = "Instalado otro SDK: $($sdks[0].Split(' ')[0])"
        } else {
            $dotnetDetail = "Solo runtime (falta SDK 8)"
        }
    }
    $items += [pscustomobject]@{
        Key = "dotnet8"; Name = ".NET 8 SDK"; Installed = $dotnet8Ok
        Required = $true; Detail = $dotnetDetail
    }

    $nodeCmd = Get-Command node -ErrorAction SilentlyContinue
    $npmCmd = Get-Command npm -ErrorAction SilentlyContinue
    $nodeOk = ($null -ne $nodeCmd) -and ($null -ne $npmCmd)
    $nodeDetail = if ($nodeOk) { (& node -v 2>$null).Trim() } else { "No instalado" }
    $items += [pscustomobject]@{
        Key = "nodejs"; Name = "Node.js / npm"; Installed = $nodeOk
        Required = $true; Detail = $nodeDetail
    }

    $dockerCmd = Get-Command docker -ErrorAction SilentlyContinue
    $dockerRunning = $false
    $dockerDetail = "No instalado"
    if ($dockerCmd) {
        & docker info *> $null
        if ($LASTEXITCODE -eq 0) {
            $dockerRunning = $true
            $dockerDetail = "Instalado y activo"
        } else {
            $dockerDetail = "Instalado (daemon detenido)"
        }
    }
    $items += [pscustomobject]@{
        Key = "docker"; Name = "Docker Desktop"; Installed = ($null -ne $dockerCmd)
        Required = $false; Detail = $dockerDetail; Running = $dockerRunning
    }

    $pgBin = Find-VortexLocalPgBin
    $pgPortOpen = Test-VortexTcpPort -Port 5432
    $pgInstalled = ($null -ne $pgBin) -or $pgPortOpen
    $pgDetail = if ($pgPortOpen) { "Activo en :5432" } elseif ($pgBin) { "Local listo ($pgBin)" } else { "No instalado (usa Docker o InMemory)" }
    $items += [pscustomobject]@{
        Key = "pg17"; Name = "PostgreSQL 17"; Installed = $pgInstalled
        Required = $false; Detail = $pgDetail; Running = $pgPortOpen
    }

    $pyCmd = Get-Command python -ErrorAction SilentlyContinue
    $pyDetail = if ($pyCmd) { ((& python --version 2>&1) -join "").Trim() } else { "No instalado" }
    $items += [pscustomobject]@{
        Key = "python"; Name = "Python 3"; Installed = ($null -ne $pyCmd)
        Required = $false; Detail = $pyDetail
    }

    $ollamaCmd = Get-Command ollama -ErrorAction SilentlyContinue
    $ollamaPort = Test-VortexTcpPort -Port 11434
    $ollamaDetail = if ($ollamaPort) { "Activo en :11434" } elseif ($ollamaCmd) { "Instalado (servicio apagado)" } else { "No instalado" }
    $items += [pscustomobject]@{
        Key = "ollama"; Name = "Ollama (IA local)"; Installed = ($null -ne $ollamaCmd)
        Required = $false; Detail = $ollamaDetail; Running = $ollamaPort
    }

    $envExists = Test-Path (Join-Path $root ".env")
    $items += [pscustomobject]@{
        Key = "env"; Name = "Archivo .env"; Installed = $envExists
        Required = $true; Detail = if ($envExists) { "Configurado" } else { "Se creara automaticamente" }
    }

    $nodeModulesOk = Test-Path (Join-Path $root "frontend\node_modules")
    $items += [pscustomobject]@{
        Key = "node_modules"; Name = "Frontend node_modules"; Installed = $nodeModulesOk
        Required = $true; Detail = if ($nodeModulesOk) { "Listo" } else { "Ejecutar Preparar Proyecto" }
    }

    $apiDllOk = Test-Path (Join-Path $root "src\Vortex.Api\bin\Debug\net8.0\Vortex.Api.dll")
    $items += [pscustomobject]@{
        Key = "api_dll"; Name = "Compilacion Vortex.Api"; Installed = $apiDllOk
        Required = $false; Detail = if ($apiDllOk) { "Compilado (Debug)" } else { "Pendiente compilar" }
    }

    return $items
}

function New-VortexRandomSecret {
    param([int]$ByteLength = 48)
    $bytes = New-Object byte[] $ByteLength
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $rng.GetBytes($bytes)
    }
    finally {
        $rng.Dispose()
    }
    return [Convert]::ToBase64String($bytes)
}

function New-VortexPassword {
    $raw = New-VortexRandomSecret -ByteLength 18
    $clean = ($raw -replace "[^a-zA-Z0-9]", "")
    if ($clean.Length -lt 14) { $clean = $clean + "Vortex2026" }
    return ($clean.Substring(0, 12) + "!9aZ")
}

function Ensure-VortexEnvFile {
    param(
        [string]$SeedPassword = "",
        [switch]$ForceOverwrite
    )
    $root = Get-VortexRepoRoot
    $envPath = Join-Path $root ".env"
    $examplePath = Join-Path $root ".env.example"

    if ((Test-Path $envPath) -and -not $ForceOverwrite) {
        return @{ Created = $false; Path = $envPath; GeneratedPassword = "" }
    }
    if (-not (Test-Path $examplePath)) {
        throw "No se encontro .env.example en $root"
    }

    $jwtKey = New-VortexRandomSecret -ByteLength 64
    $pgPass = (New-VortexRandomSecret -ByteLength 24) -replace "[^a-zA-Z0-9]", ""
    $valkeyPass = (New-VortexRandomSecret -ByteLength 24) -replace "[^a-zA-Z0-9]", ""
    $rabbitPass = (New-VortexRandomSecret -ByteLength 24) -replace "[^a-zA-Z0-9]", ""
    $grafanaPass = (New-VortexRandomSecret -ByteLength 24) -replace "[^a-zA-Z0-9]", ""
    $seaweedSecret = (New-VortexRandomSecret -ByteLength 24) -replace "[^a-zA-Z0-9]", ""
    $openBaoRoot = (New-VortexRandomSecret -ByteLength 24) -replace "[^a-zA-Z0-9]", ""

    $effectiveSeedPw = $SeedPassword
    $generated = ""
    if ([string]::IsNullOrWhiteSpace($effectiveSeedPw)) {
        $effectiveSeedPw = New-VortexPassword
        $generated = $effectiveSeedPw
    }

    $overrides = @{
        "SEED_DEMO_DATA"             = "true"
        "JWT_SIGNING_KEY"            = $jwtKey
        "SEED_DEFAULT_PASSWORD"      = $effectiveSeedPw
        "POSTGRES_PASSWORD"          = $pgPass
        "DATABASE_CONNECTION_STRING" = "Host=localhost;Port=5432;Database=vortex_db;Username=vortex_user;Password=$pgPass;Include Error Detail=true;"
        "VALKEY_PASSWORD"            = $valkeyPass
        "VALKEY_CONNECTION_STRING"   = "localhost:6379,password=$valkeyPass,abortConnect=false"
        "RABBITMQ_DEFAULT_PASS"      = $rabbitPass
        "SEAWEEDFS_S3_SECRET_KEY"    = $seaweedSecret
        "OPENBAO_DEV_ROOT_TOKEN_ID"  = $openBaoRoot
        "GRAFANA_ADMIN_PASSWORD"     = $grafanaPass
        "Cors__AllowedOrigins__0"    = "http://localhost:3000"
        "Cors__AllowedOrigins__1"    = "http://127.0.0.1:3000"
    }

    $rawLines = Get-Content -LiteralPath $examplePath -Encoding UTF8
    $outLines = New-Object System.Collections.Generic.List[string]
    $seenKeys = @{}
    foreach ($line in $rawLines) {
        $trimmed = $line.Trim()
        if (-not [string]::IsNullOrWhiteSpace($trimmed) -and -not $trimmed.StartsWith("#")) {
            $eqIdx = $line.IndexOf("=")
            if ($eqIdx -gt 0) {
                $k = $line.Substring(0, $eqIdx).Trim()
                if ($overrides.ContainsKey($k)) {
                    $outLines.Add("$k=$($overrides[$k])")
                    $seenKeys[$k] = $true
                    continue
                }
            }
        }
        $outLines.Add($line)
    }
    foreach ($k in $overrides.Keys) {
        if (-not $seenKeys.ContainsKey($k)) {
            $outLines.Add("$k=$($overrides[$k])")
        }
    }

    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($envPath, ($outLines -join [Environment]::NewLine) + [Environment]::NewLine, $utf8NoBom)
    return @{ Created = $true; Path = $envPath; GeneratedPassword = $generated }
}

function Import-VortexDotEnv {
    $envPath = Join-Path (Get-VortexRepoRoot) ".env"
    if (-not (Test-Path $envPath)) { return }
    foreach ($raw in Get-Content -LiteralPath $envPath -Encoding UTF8) {
        $line = $raw.Trim()
        if ([string]::IsNullOrWhiteSpace($line) -or $line.StartsWith("#")) { continue }
        $idx = $line.IndexOf("=")
        if ($idx -le 0) { continue }
        $key = $line.Substring(0, $idx).Trim()
        $val = $line.Substring($idx + 1).Trim()
        if ($val.Length -ge 2 -and (($val.StartsWith('"') -and $val.EndsWith('"')) -or ($val.StartsWith("'") -and $val.EndsWith("'")))) {
            $val = $val.Substring(1, $val.Length - 2)
        }
        [Environment]::SetEnvironmentVariable($key, $val, "Process")
    }
}

function Get-VortexWingetIdForKey {
    param([string]$Key)
    foreach ($pkg in $script:VortexPackages) {
        if ($pkg.Key -eq $Key) { return $pkg.WingetId }
    }
    return $null
}

function Build-VortexDockerArgs {
    param(
        [string[]]$Profiles,
        [switch]$BuildImages
    )
    $argsList = @("compose")
    foreach ($prof in $Profiles) {
        if ($prof -in @("core", "integrations", "observability", "devtools")) {
            $argsList += @("--profile", $prof)
        }
    }
    $argsList += @("up", "-d")
    if ($BuildImages) { $argsList += "--build" }
    return $argsList
}

function Stop-VortexLocalServices {
    param(
        [int]$ApiPid = 0,
        [int]$FrontendPid = 0,
        [bool]$StopLocalPg = $false
    )
    $messages = @()
    if ($FrontendPid -gt 0) {
        & taskkill /PID $FrontendPid /T /F *> $null
        $messages += "Frontend Vite detenido (PID $FrontendPid)."
    }
    if ($ApiPid -gt 0) {
        & taskkill /PID $ApiPid /T /F *> $null
        $messages += "Backend Vortex.Api detenido (PID $ApiPid)."
    }
    if ($StopLocalPg) {
        $pgBin = Find-VortexLocalPgBin
        $pgData = Get-VortexLocalPgDataDir
        if ($pgBin -and (Test-Path (Join-Path $pgData "PG_VERSION"))) {
            $pgCtl = Join-Path $pgBin "pg_ctl.exe"
            & $pgCtl -D $pgData stop -m fast *> $null
            $messages += "PostgreSQL 17 local detenido limpiamente (pg_ctl stop -m fast)."
        }
    }
    return $messages
}

if ($SelfTest) {
    Write-Output "=== VORTEX LAUNCHER SELF-TEST ==="
    Write-Output "RepoRoot: $(Get-VortexRepoRoot)"
    $status = Get-VortexToolStatus
    foreach ($s in $status) {
        $tag = if ($s.Installed) { "OK" } elseif ($s.Required) { "FALTA" } else { "OPCIONAL" }
        Write-Output ("[{0,-8}] {1,-24} : {2}" -f $tag, $s.Name, $s.Detail)
    }
    $dArgs = (Build-VortexDockerArgs -Profiles @("core", "integrations", "invalido") -BuildImages) -join " "
    Write-Output "DockerArgsTest: docker $dArgs"
    Write-Output "WingetAllowlistCheck: dotnet8=$(Get-VortexWingetIdForKey 'dotnet8') invalid=$(Get-VortexWingetIdForKey 'evil')"
    Write-Output "=== SELF-TEST OK ==="
}
