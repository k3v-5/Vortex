# Acciones e integracion de eventos para VortexLauncher (compatible PowerShell 5.1)

function Invoke-VortexInstallSelected {
    param($PkgChecks, [bool]$PullOllama, [string]$LogFile, [scriptblock]$StartJobFn, [scriptblock]$LogFn)
    $selectedIds = @()
    foreach ($pkg in (Get-VortexPackageCatalog)) {
        if ($PkgChecks[$pkg.Key].Checked) { $selectedIds += $pkg.WingetId }
    }
    if ($selectedIds.Count -eq 0 -and -not $PullOllama) {
        & $LogFn "Selecciona al menos una dependencia para instalar."
        return
    }
    & $StartJobFn "Instalacion de dependencias via winget" @($selectedIds, $PullOllama, $LogFile) {
        param($ids, $doOllama, $logPath)
        function LogLine([string]$m) { Add-Content -LiteralPath $logPath -Value "[$(Get-Date -Format 'HH:mm:ss')] $m" }
        if (-not (Get-Command winget -ErrorAction SilentlyContinue) -and $ids.Count -gt 0) {
            throw "winget no esta disponible en este equipo. Instala App Installer desde Microsoft Store."
        }
        foreach ($id in $ids) {
            LogLine "Instalando $id..."
            & winget install --id $id --exact --accept-source-agreements --accept-package-agreements 2>&1 | ForEach-Object { LogLine "  $_" }
            if ($LASTEXITCODE -ne 0) { LogLine "[AVISO] winget retorno codigo $LASTEXITCODE para $id." }
        }
        if ($doOllama) {
            $mPath = [Environment]::GetEnvironmentVariable("PATH", "Machine")
            $uPath = [Environment]::GetEnvironmentVariable("PATH", "User")
            if ($mPath -or $uPath) { $env:PATH = (@($mPath, $uPath, $env:PATH) -join ";") }
            if (Get-Command ollama -ErrorAction SilentlyContinue) {
                foreach ($m in @("nomic-embed-text", "qwen2.5:3b")) {
                    LogLine "Descargando modelo Ollama $m..."
                    & ollama pull $m 2>&1 | ForEach-Object { LogLine "  $_" }
                }
            } else {
                LogLine "Ollama no esta en PATH todavia. Reinicia el lanzador tras instalarlo."
            }
        }
        "Instalacion finalizada. PATH actualizado en la siguiente ejecucion (si no aparece, reinicia el lanzador)."
    }
}

function Invoke-VortexPrepareProject {
    param($TxtSeedPw, [string]$RepoRoot, [string]$LogFile, [scriptblock]$StartJobFn, [scriptblock]$LogFn)
    $envRes = Ensure-VortexEnvFile -SeedPassword $TxtSeedPw.Text.Trim()
    if ($envRes.Created) {
        & $LogFn "Archivo .env creado desde .env.example con claves criptograficas aleatorias."
        if ($envRes.GeneratedPassword) {
            $TxtSeedPw.Text = $envRes.GeneratedPassword
            $TxtSeedPw.UseSystemPasswordChar = $false
            & $LogFn "Se genero una contrasena semilla aleatoria visible en el campo superior."
        }
    } else {
        & $LogFn "Archivo .env existente conservado."
    }
    & $StartJobFn "Restauracion .NET y npm install" @($RepoRoot, $LogFile) {
        param($root, $logPath)
        function LogLine([string]$m) { Add-Content -LiteralPath $logPath -Value "[$(Get-Date -Format 'HH:mm:ss')] $m" }
        LogLine "Ejecutando dotnet restore..."
        Push-Location $root
        & dotnet restore Vortex.sln 2>&1 | ForEach-Object { LogLine "  $_" }
        LogLine "Ejecutando npm install en frontend/..."
        Set-Location (Join-Path $root "frontend")
        & cmd.exe /c "npm install" 2>&1 | ForEach-Object { LogLine "  $_" }
        Pop-Location
        "Proyecto preparado correctamente."
    }
}

function Invoke-VortexStartMode {
    param(
        [string]$Mode,
        [string[]]$DockerProfiles,
        [string]$SeedPw,
        [string]$RepoRoot,
        [string]$LogFile,
        [scriptblock]$StartJobFn,
        [scriptblock]$LogFn,
        [hashtable]$State
    )
    $envRes = Ensure-VortexEnvFile -SeedPassword $SeedPw
    if ($envRes.Created) { & $LogFn "Archivo .env creado automaticamente con claves aleatorias." }
    Import-VortexDotEnv

    $mPath = [Environment]::GetEnvironmentVariable("PATH", "Machine")
    $uPath = [Environment]::GetEnvironmentVariable("PATH", "User")
    if ($mPath -or $uPath) { $env:PATH = (@($mPath, $uPath, $env:PATH) -join ";") }

    $effectiveMode = $Mode
    if ($effectiveMode -eq "DockerFull") {
        if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
            & $LogFn "AVISO: Docker no esta instalado; cambiando automaticamente a modo InMemory."
            $effectiveMode = "InMemory"
        } else {
            $dockerArgs = Build-VortexDockerArgs -Profiles $DockerProfiles -BuildImages
            & $StartJobFn "Docker Compose ($($DockerProfiles -join ', '))" @($RepoRoot, $dockerArgs, $LogFile) {
                param($root, $dArgs, $logPath)
                function LogLine([string]$m) { Add-Content -LiteralPath $logPath -Value "[$(Get-Date -Format 'HH:mm:ss')] $m" }
                Push-Location $root
                LogLine "Ejecutando: docker $($dArgs -join ' ')"
                & docker @dArgs 2>&1 | ForEach-Object { LogLine "  $_" }
                Pop-Location
                "Docker Compose iniciado. Frontend: http://localhost:3000 (nota: observability usa Grafana en :3000)."
            }
            return
        }
    }

    if ($effectiveMode -eq "DockerPg") {
        if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
            & $LogFn "AVISO: Docker no esta instalado; cambiando automaticamente a modo InMemory."
            $effectiveMode = "InMemory"
        } else {
            & $LogFn "Levantando contenedor PostgreSQL 17 + pgvector..."
            Push-Location $RepoRoot
            & docker compose up -d postgres 2>&1 | ForEach-Object { & $LogFn "  $_" }
            Pop-Location
            if ($LASTEXITCODE -ne 0) {
                & $LogFn "AVISO: Docker postgres no pudo iniciar; cambiando automaticamente a modo InMemory."
                $effectiveMode = "InMemory"
            } else {
                $env:Database__Provider = "PostgreSQL"
                $env:Database__UseInMemoryDatabase = "false"
                $env:Database__AutoEnsureCreated = "true"
                $env:Database__ConnectionString = $env:DATABASE_CONNECTION_STRING
            }
        }
    }
    if ($effectiveMode -eq "LocalPg") {
        $pgReady = Test-VortexTcpPort -Port 5432
        if (-not $pgReady) {
            $pgBin = Find-VortexLocalPgBin
            $pgData = Get-VortexLocalPgDataDir
            if ($pgBin -and (Test-Path (Join-Path $pgData "PG_VERSION"))) {
                $pgCtl = Join-Path $pgBin "pg_ctl.exe"
                $pgLog = Join-Path (Split-Path $pgData -Parent) "postgres.log"
                & $LogFn "Iniciando PostgreSQL 17 local..."
                & $pgCtl -D $pgData -l $pgLog -o "-p 5432" start 2>&1 | ForEach-Object { & $LogFn "  $_" }
                $State.StartedLocalPg = $true
                for ($w = 0; $w -lt 15; $w++) {
                    if (Test-VortexTcpPort -Port 5432) { $pgReady = $true; break }
                    Start-Sleep -Seconds 1
                }
            }
        }
        if ($pgReady) {
            $env:Database__Provider = "PostgreSQL"
            $env:Database__UseInMemoryDatabase = "false"
            $env:Database__AutoEnsureCreated = "true"
            $env:Database__ConnectionString = $env:DATABASE_CONNECTION_STRING
        } else {
            & $LogFn "AVISO: PostgreSQL 17 local no esta disponible (nota: el paquete winget no incluye pgvector). Cambiando a InMemory."
            $effectiveMode = "InMemory"
        }
    }
    if ($effectiveMode -eq "InMemory") {
        $env:Database__Provider = "InMemory"
        $env:Database__UseInMemoryDatabase = "true"
        $env:Database__AutoEnsureCreated = "false"
        & $LogFn "Modo Test Rapido (InMemory) activo."
    }

    $env:ASPNETCORE_ENVIRONMENT = "Development"
    if ($env:JWT_SIGNING_KEY) { $env:Jwt__SigningKey = $env:JWT_SIGNING_KEY }
    if ($env:SEED_DEFAULT_PASSWORD) { $env:Seed__DefaultPassword = $env:SEED_DEFAULT_PASSWORD }
    $env:Database__SeedDemoData = "true"
    $env:Seed__DemoData = "true"
    $env:Pac__Provider = "Sandbox"
    $env:Pac__Environment = "Sandbox"

    $apiProj = Join-Path $RepoRoot "src\Vortex.Api\Vortex.Api.csproj"
    $apiDll = Join-Path $RepoRoot "src\Vortex.Api\bin\Debug\net8.0\Vortex.Api.dll"
    $runArgs = if (Test-Path $apiDll) { @("run", "--no-build", "--project", $apiProj, "--launch-profile", "http") } else { @("run", "--project", $apiProj, "--launch-profile", "http") }
    $feDir = Join-Path $RepoRoot "frontend"
    & $LogFn "Iniciando Backend (:5175, $effectiveMode) y Frontend Vite (:3000)..."
    $State.ApiProc = Start-Process -FilePath "dotnet" -ArgumentList $runArgs -WorkingDirectory $RepoRoot -PassThru
    $State.FrontendProc = Start-Process -FilePath "cmd.exe" -ArgumentList @("/c", "npm run dev") -WorkingDirectory $feDir -PassThru
    & $LogFn "Backend PID=$($State.ApiProc.Id) | Frontend PID=$($State.FrontendProc.Id). Esperando puertos :5175 y :3000..."

    & $StartJobFn "Espera de arranque de Vortex ERP" @($LogFile) {
        param($logPath)
        function LogLine([string]$m) { Add-Content -LiteralPath $logPath -Value "[$(Get-Date -Format 'HH:mm:ss')] $m" }
        function CheckPort([int]$port) {
            $c = New-Object System.Net.Sockets.TcpClient
            try {
                $iar = $c.BeginConnect("127.0.0.1", $port, $null, $null)
                if (-not $iar.AsyncWaitHandle.WaitOne(400, $false)) { return $false }
                $c.EndConnect($iar); return $true
            } catch { return $false } finally { $c.Dispose() }
        }
        $apiOk = $false; $feOk = $false
        for ($i = 0; $i -lt 180; $i++) {
            if (-not $apiOk) { $apiOk = CheckPort 5175 }
            if (-not $feOk)  { $feOk  = CheckPort 3000 }
            if ($apiOk -and $feOk) { break }
            if (($i % 15) -eq 14) {
                LogLine "... esperando arranque ($($i + 1)s): API=$(if ($apiOk) {'OK'} else {'iniciando'}) | Frontend=$(if ($feOk) {'OK'} else {'iniciando'})"
            }
            Start-Sleep -Seconds 1
        }
        if ($apiOk -and $feOk) {
            Start-Process "http://localhost:3000"
            "Vortex ERP listo en http://localhost:3000 (API Scalar: http://localhost:5175/scalar/v1)."
        } else {
            "Tiempo agotado esperando puertos (API=$apiOk, Frontend=$feOk). Revisa las ventanas iniciadas."
        }
    }
}

function Show-VortexDemoUsersDialog {
    [System.Windows.Forms.MessageBox]::Show(
        "Usuarios semilla disponibles (con la contrasena SEED_DEFAULT_PASSWORD de tu .env):`n`n" +
        "  • admin       -> Super Administrador (todas las pantallas)`n" +
        "  • qa.tester   -> Evaluador QA global (multi-empresa, sin Delete)`n" +
        "  • trafico     -> Operaciones de Flota`n" +
        "  • taller      -> Mantenimiento y Taller`n" +
        "  • facturacion -> Facturacion CFDI 4.0`n" +
        "  • combustible -> Combustible y Patios`n" +
        "  • nomina      -> Nomina y Capital Humano`n" +
        "  • tesoreria   -> Tesoreria y Bancos`n" +
        "  • comercial   -> Comercial y Clientes`n" +
        "  • bi          -> Direccion y Analitica`n" +
        "  • seguridad   -> Seguridad y Configuracion",
        "Usuarios de Prueba Vortex ERP",
        "OK",
        "Information"
    ) | Out-Null
}
