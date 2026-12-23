param(
    [switch]$SmokeTest
)

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[System.Windows.Forms.Application]::EnableVisualStyles()

. (Join-Path $PSScriptRoot "LauncherCore.ps1")
. (Join-Path $PSScriptRoot "LauncherActions.ps1")

$script:RepoRoot = Get-VortexRepoRoot
$script:State = @{ ApiProc = $null; FrontendProc = $null; StartedLocalPg = $false }
$script:ActiveJob = $null
$script:LastReadCount = 0
$script:JobLogPath = Join-Path $env:TEMP "vortex_launcher_job.log"

# Paleta oficial Vortex Nordic Authority (Nordic Graphite Executive)
$cBg     = [System.Drawing.Color]::FromArgb(14, 17, 20)
$cPanel  = [System.Drawing.Color]::FromArgb(20, 24, 28)
$cCard   = [System.Drawing.Color]::FromArgb(27, 32, 38)
$cBorder = [System.Drawing.Color]::FromArgb(46, 55, 65)
$cTeal   = [System.Drawing.Color]::FromArgb(46, 111, 115)
$cText   = [System.Drawing.Color]::FromArgb(230, 234, 238)
$cMuted  = [System.Drawing.Color]::FromArgb(155, 165, 176)
$cOk     = [System.Drawing.Color]::FromArgb(74, 194, 130)
$cWarn   = [System.Drawing.Color]::FromArgb(228, 174, 82)
$cErr    = [System.Drawing.Color]::FromArgb(212, 122, 122)

$fontTitle = New-Object System.Drawing.Font("Segoe UI", 14, [System.Drawing.FontStyle]::Bold)
$fontSub   = New-Object System.Drawing.Font("Segoe UI", 9, [System.Drawing.FontStyle]::Regular)
$fontBold  = New-Object System.Drawing.Font("Segoe UI", 9, [System.Drawing.FontStyle]::Bold)
$fontMono  = New-Object System.Drawing.Font("Consolas", 8.5, [System.Drawing.FontStyle]::Regular)

$form = New-Object System.Windows.Forms.Form
$form.Text = "Vortex ERP — Lanzador y Gestor de Entorno"
$form.Size = New-Object System.Drawing.Size(960, 740)
$form.StartPosition = "CenterScreen"
$form.BackColor = $cBg
$form.ForeColor = $cText
$form.MinimumSize = New-Object System.Drawing.Size(900, 680)

function New-DarkButton([string]$Text, [int]$X, [int]$Y, [int]$W, [int]$H, [switch]$Primary) {
    $b = New-Object System.Windows.Forms.Button
    $b.Text = $Text
    $b.Location = New-Object System.Drawing.Point($X, $Y)
    $b.Size = New-Object System.Drawing.Size($W, $H)
    $b.FlatStyle = "Flat"
    $b.FlatAppearance.BorderColor = if ($Primary) { $cTeal } else { $cBorder }
    $b.BackColor = if ($Primary) { $cTeal } else { $cCard }
    $b.ForeColor = $cText
    $b.Font = $fontBold
    $b.Cursor = [System.Windows.Forms.Cursors]::Hand
    return $b
}

function New-SectionBox([string]$Title, [int]$X, [int]$Y, [int]$W, [int]$H) {
    $g = New-Object System.Windows.Forms.GroupBox
    $g.Text = " $Title "
    $g.Location = New-Object System.Drawing.Point($X, $Y)
    $g.Size = New-Object System.Drawing.Size($W, $H)
    $g.ForeColor = $cTeal
    $g.BackColor = $cPanel
    $g.Font = $fontBold
    return $g
}

# Header
$lblTitle = New-Object System.Windows.Forms.Label
$lblTitle.Text = "Vortex ERP — Lanzador de Pruebas y Entorno Local"
$lblTitle.Font = $fontTitle; $lblTitle.ForeColor = $cText
$lblTitle.Location = New-Object System.Drawing.Point(18, 12)
$lblTitle.Size = New-Object System.Drawing.Size(650, 28)

$lblRoot = New-Object System.Windows.Forms.Label
$lblRoot.Text = "Proyecto: $script:RepoRoot"
$lblRoot.Font = $fontSub; $lblRoot.ForeColor = $cMuted
$lblRoot.Location = New-Object System.Drawing.Point(20, 40)
$lblRoot.Size = New-Object System.Drawing.Size(700, 18)

$btnRefresh = New-DarkButton "Refrescar Estado" 780 16 145 34
$form.Controls.AddRange(@($lblTitle, $lblRoot, $btnRefresh))

# 1. Estado del equipo
$grpStatus = New-SectionBox "1. Estado Actual del Equipo" 18 66 445 255
$lvStatus = New-Object System.Windows.Forms.ListView
$lvStatus.Location = New-Object System.Drawing.Point(12, 24)
$lvStatus.Size = New-Object System.Drawing.Size(420, 218)
$lvStatus.View = "Details"; $lvStatus.FullRowSelect = $true
$lvStatus.BackColor = $cCard; $lvStatus.ForeColor = $cText
$lvStatus.BorderStyle = "FixedSingle"; $lvStatus.Font = $fontSub
[void]$lvStatus.Columns.Add("Estado", 74)
[void]$lvStatus.Columns.Add("Componente", 155)
[void]$lvStatus.Columns.Add("Detalle", 184)
$grpStatus.Controls.Add($lvStatus)
$form.Controls.Add($grpStatus)

# 2. Instalacion de dependencias
$grpDeps = New-SectionBox "2. Descargar / Instalar Dependencias (winget)" 478 66 447 255
$script:PkgChecks = @{}
$yOff = 24
foreach ($pkg in (Get-VortexPackageCatalog)) {
    $cb = New-Object System.Windows.Forms.CheckBox
    $reqTag = if ($pkg.Required) { "[Requerido]" } else { "[Opcional]" }
    $cb.Text = "$($pkg.Label)  $reqTag"; $cb.Tag = $pkg.Key
    $cb.ForeColor = $cText; $cb.Font = $fontSub
    $cb.Location = New-Object System.Drawing.Point(14, $yOff)
    $cb.Size = New-Object System.Drawing.Size(420, 22)
    $grpDeps.Controls.Add($cb)
    $script:PkgChecks[$pkg.Key] = $cb
    $yOff += 25
}
$cbPullModels = New-Object System.Windows.Forms.CheckBox
$cbPullModels.Text = "Descargar modelos Ollama (nomic-embed-text + qwen2.5:3b)"
$cbPullModels.ForeColor = $cMuted; $cbPullModels.Font = $fontSub
$cbPullModels.Location = New-Object System.Drawing.Point(28, $yOff)
$cbPullModels.Size = New-Object System.Drawing.Size(406, 20)
$btnInstall = New-DarkButton "Instalar Seleccionadas" 14 204 195 36 -Primary
$btnPrepare = New-DarkButton "Preparar (.env + Restore + npm)" 220 204 212 36
$grpDeps.Controls.AddRange(@($cbPullModels, $btnInstall, $btnPrepare))
$form.Controls.Add($grpDeps)

# 3. Modo de ejecucion
$grpRun = New-SectionBox "3. Modo de Ejecucion y Controles" 18 330 907 158
$rbInMemory   = New-Object System.Windows.Forms.RadioButton; $rbInMemory.Text   = "Test Rapido (InMemory — sin PostgreSQL ni Docker)"
$rbLocalPg    = New-Object System.Windows.Forms.RadioButton; $rbLocalPg.Text    = "Local PostgreSQL 17 (persistente en este equipo)"
$rbDockerPg   = New-Object System.Windows.Forms.RadioButton; $rbDockerPg.Text   = "Docker solo BD (postgres + pgvector) + Backend/Frontend local"
$rbDockerFull = New-Object System.Windows.Forms.RadioButton; $rbDockerFull.Text = "Docker Compose Completo (perfiles abajo)"
$ry = 24
foreach ($r in @($rbInMemory, $rbLocalPg, $rbDockerPg, $rbDockerFull)) {
    $r.Location = New-Object System.Drawing.Point(16, $ry)
    $r.Size = New-Object System.Drawing.Size(435, 22)
    $r.ForeColor = $cText; $r.Font = $fontSub
    $grpRun.Controls.Add($r); $ry += 24
}
$rbLocalPg.Checked = $true

$lblProf = New-Object System.Windows.Forms.Label
$lblProf.Text = "Perfiles Docker:"; $lblProf.ForeColor = $cMuted; $lblProf.Font = $fontSub
$lblProf.Location = New-Object System.Drawing.Point(34, 123); $lblProf.Size = New-Object System.Drawing.Size(102, 20)
$grpRun.Controls.Add($lblProf)

$cbProfCore = New-Object System.Windows.Forms.CheckBox; $cbProfCore.Text = "core"; $cbProfCore.Checked = $true
$cbProfInt  = New-Object System.Windows.Forms.CheckBox; $cbProfInt.Text = "integrations"
$cbProfObs  = New-Object System.Windows.Forms.CheckBox; $cbProfObs.Text = "observability"
$cbProfDev  = New-Object System.Windows.Forms.CheckBox; $cbProfDev.Text = "devtools"
$px = 140
foreach ($pcb in @($cbProfCore, $cbProfInt, $cbProfObs, $cbProfDev)) {
    $pcb.Location = New-Object System.Drawing.Point($px, 121)
    $pcb.Size = New-Object System.Drawing.Size(100, 22)
    $pcb.ForeColor = $cText; $pcb.Font = $fontSub
    $grpRun.Controls.Add($pcb); $px += 102
}

$lblSeed = New-Object System.Windows.Forms.Label
$lblSeed.Text = "Contrasena inicial (.env si no existe):"
$lblSeed.ForeColor = $cMuted; $lblSeed.Font = $fontSub
$lblSeed.Location = New-Object System.Drawing.Point(475, 26); $lblSeed.Size = New-Object System.Drawing.Size(260, 18)

$txtSeedPw = New-Object System.Windows.Forms.TextBox
$txtSeedPw.Location = New-Object System.Drawing.Point(475, 46); $txtSeedPw.Size = New-Object System.Drawing.Size(270, 24)
$txtSeedPw.BackColor = $cCard; $txtSeedPw.ForeColor = $cText
$txtSeedPw.BorderStyle = "FixedSingle"; $txtSeedPw.UseSystemPasswordChar = $true

$btnGenPw     = New-DarkButton "Generar Aleatoria" 753 44 138 27
$btnStart     = New-DarkButton "Iniciar Vortex" 475 84 135 38 -Primary
$btnStop      = New-DarkButton "Detener Todo" 618 84 125 38
$btnOpenUi    = New-DarkButton "Abrir App" 751 84 140 38
$btnOpenApi   = New-DarkButton "API Docs (Scalar)" 475 127 202 24
$btnInfoUsers = New-DarkButton "Usuarios de Prueba" 689 127 202 24
$grpRun.Controls.AddRange(@($lblSeed, $txtSeedPw, $btnGenPw, $btnStart, $btnStop, $btnOpenUi, $btnOpenApi, $btnInfoUsers))
$form.Controls.Add($grpRun)

# 4. Log en vivo
$grpLog = New-SectionBox "4. Registro de Actividad en Vivo" 18 496 907 186
$txtLog = New-Object System.Windows.Forms.TextBox
$txtLog.Location = New-Object System.Drawing.Point(12, 22); $txtLog.Size = New-Object System.Drawing.Size(883, 128)
$txtLog.Multiline = $true; $txtLog.ReadOnly = $true; $txtLog.ScrollBars = "Vertical"
$txtLog.BackColor = $cBg; $txtLog.ForeColor = $cText; $txtLog.BorderStyle = "FixedSingle"; $txtLog.Font = $fontMono

$lblStatus = New-Object System.Windows.Forms.Label
$lblStatus.Text = "Listo."; $lblStatus.ForeColor = $cMuted; $lblStatus.Font = $fontSub
$lblStatus.Location = New-Object System.Drawing.Point(12, 155); $lblStatus.Size = New-Object System.Drawing.Size(700, 20)
$btnClearLog = New-DarkButton "Limpiar Log" 775 153 120 24
$grpLog.Controls.AddRange(@($txtLog, $lblStatus, $btnClearLog))
$form.Controls.Add($grpLog)

$logFn = {
    param([string]$Message)
    $txtLog.AppendText("[$(Get-Date -Format 'HH:mm:ss')] $Message`r`n")
    $lblStatus.Text = $Message
}

function Update-StatusView {
    $lvStatus.Items.Clear()
    foreach ($s in (Get-VortexToolStatus)) {
        $badge = if ($s.Installed) { "OK" } elseif ($s.Required) { "FALTA" } else { "OPCIONAL" }
        $li = New-Object System.Windows.Forms.ListViewItem($badge)
        $li.ForeColor = if ($s.Installed) { $cOk } elseif ($s.Required) { $cErr } else { $cWarn }
        [void]$li.SubItems.Add($s.Name)
        [void]$li.SubItems.Add($s.Detail)
        [void]$lvStatus.Items.Add($li)
        if ($script:PkgChecks.ContainsKey($s.Key)) {
            $script:PkgChecks[$s.Key].Checked = (-not $s.Installed -and $s.Required)
        }
    }
    & $logFn "Diagnostico de entorno actualizado."
}

$timer = New-Object System.Windows.Forms.Timer
$timer.Interval = 350
$timer.Add_Tick({
    if (Test-Path $script:JobLogPath) {
        $lines = @(Get-Content -LiteralPath $script:JobLogPath -ErrorAction SilentlyContinue)
        if ($lines.Count -gt $script:LastReadCount) {
            for ($i = $script:LastReadCount; $i -lt $lines.Count; $i++) { $txtLog.AppendText("$($lines[$i])`r`n") }
            $script:LastReadCount = $lines.Count
        }
    }
    if ($script:ActiveJob -and $script:ActiveJob.State -ne "Running") {
        $timer.Stop()
        foreach ($r in @(Receive-Job -Job $script:ActiveJob -ErrorAction SilentlyContinue)) {
            if ($r) { & $logFn "$r" }
        }
        if ($script:ActiveJob.State -eq "Failed") { & $logFn "ERROR: La tarea termino con errores. Revisa el log arriba." }
        Remove-Job -Job $script:ActiveJob -Force -ErrorAction SilentlyContinue
        $script:ActiveJob = $null
        $btnInstall.Enabled = $true; $btnPrepare.Enabled = $true; $btnStart.Enabled = $true
        Update-StatusView
    }
})

$startJobFn = {
    param([string]$Description, [object[]]$ArgsList, [scriptblock]$Action)
    if ($script:ActiveJob -and $script:ActiveJob.State -eq "Running") {
        & $logFn "Ya hay una tarea en ejecucion. Espera a que termine."
        return
    }
    if (Test-Path $script:JobLogPath) { Remove-Item $script:JobLogPath -Force -ErrorAction SilentlyContinue }
    $script:LastReadCount = 0
    & $logFn "Iniciando: $Description..."
    $script:ActiveJob = Start-Job -ScriptBlock $Action -ArgumentList $ArgsList
    $btnInstall.Enabled = $false; $btnPrepare.Enabled = $false; $btnStart.Enabled = $false
    $timer.Start()
}

$btnRefresh.Add_Click({ Update-StatusView })
$btnClearLog.Add_Click({ $txtLog.Clear() })
$btnGenPw.Add_Click({
    $txtSeedPw.Text = New-VortexPassword
    $txtSeedPw.UseSystemPasswordChar = $false
    & $logFn "Contrasena aleatoria generada (se guardara solo en .env al preparar/iniciar)."
})
$btnOpenUi.Add_Click({ Start-Process "http://localhost:3000" })
$btnOpenApi.Add_Click({ Start-Process "http://localhost:5175/scalar/v1" })
$btnInfoUsers.Add_Click({ Show-VortexDemoUsersDialog })
$btnInstall.Add_Click({ Invoke-VortexInstallSelected -PkgChecks $script:PkgChecks -PullOllama $cbPullModels.Checked -LogFile $script:JobLogPath -StartJobFn $startJobFn -LogFn $logFn })
$btnPrepare.Add_Click({ Invoke-VortexPrepareProject -TxtSeedPw $txtSeedPw -RepoRoot $script:RepoRoot -LogFile $script:JobLogPath -StartJobFn $startJobFn -LogFn $logFn })
$btnStart.Add_Click({
    $mode = if ($rbDockerFull.Checked) { "DockerFull" } elseif ($rbDockerPg.Checked) { "DockerPg" } elseif ($rbLocalPg.Checked) { "LocalPg" } else { "InMemory" }
    $profs = @()
    if ($cbProfCore.Checked) { $profs += "core" }
    if ($cbProfInt.Checked)  { $profs += "integrations" }
    if ($cbProfObs.Checked)  { $profs += "observability" }
    if ($cbProfDev.Checked)  { $profs += "devtools" }
    Invoke-VortexStartMode -Mode $mode -DockerProfiles $profs -SeedPw $txtSeedPw.Text.Trim() -RepoRoot $script:RepoRoot -LogFile $script:JobLogPath -StartJobFn $startJobFn -LogFn $logFn -State $script:State
})
$btnStop.Add_Click({
    $apiId = if ($script:State.ApiProc -and -not $script:State.ApiProc.HasExited) { $script:State.ApiProc.Id } else { 0 }
    $feId  = if ($script:State.FrontendProc -and -not $script:State.FrontendProc.HasExited) { $script:State.FrontendProc.Id } else { 0 }
    $msgs = Stop-VortexLocalServices -ApiPid $apiId -FrontendPid $feId -StopLocalPg $script:State.StartedLocalPg
    $script:State.ApiProc = $null; $script:State.FrontendProc = $null; $script:State.StartedLocalPg = $false
    foreach ($m in $msgs) { & $logFn $m }
    if ($msgs.Count -eq 0) { & $logFn "No habia procesos lanzados por esta ventana." }
    Update-StatusView
})
$form.Add_FormClosing({
    $apiId = if ($script:State.ApiProc -and -not $script:State.ApiProc.HasExited) { $script:State.ApiProc.Id } else { 0 }
    $feId  = if ($script:State.FrontendProc -and -not $script:State.FrontendProc.HasExited) { $script:State.FrontendProc.Id } else { 0 }
    if ($apiId -gt 0 -or $feId -gt 0 -or $script:State.StartedLocalPg) {
        [void](Stop-VortexLocalServices -ApiPid $apiId -FrontendPid $feId -StopLocalPg $script:State.StartedLocalPg)
    }
})

Update-StatusView
if ($SmokeTest) {
    Write-Output "WINFORMS_SMOKE_OK Controls=$($form.Controls.Count) StatusRows=$($lvStatus.Items.Count)"
    $form.Dispose()
    exit 0
}
[void]$form.ShowDialog()
