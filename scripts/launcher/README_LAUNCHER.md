# Vortex ERP Launcher (Windows)

Aplicación de escritorio nativa **`.NET 8 + Microsoft Edge WebView2`** (`VortexLauncher.exe`, ejecutable autónomo en la raíz del proyecto con UI embebida `Vortex Nordic Authority · VTX-SYS-06`, claro/oscuro y ES/EN), con respaldo automático al lanzador PowerShell si el `.exe` no está presente.

## Cómo abrirlo
Haz doble clic en **`VortexLauncher.exe`** (o [`VortexLauncher.cmd`](../../VortexLauncher.cmd)) en la raíz del proyecto.

## Funciones principales
1. **Configuración Rápida (apertura automática en primera vez o botón `Config. Rápida`):**
   - 3 perfiles en 1 clic: **Probar Rápido (`InMemory`)**, **Completo (`Docker` + `pgvector`)** y **Con IA Local (`Ollama`)**.
   - Instala solo las dependencias faltantes vía `winget`, **refresca `PATH` en vivo sin reiniciar el launcher**, crea `.env` con claves CSPRNG (UTF-8 sin BOM), restaura `dotnet`/`npm` y arranca la app.
2. **Inicio (Presets + Telemetría y Recuperación por Servicio):**
   - Tarjetas en tiempo real para `:3000` (Frontend / Grafana), `:5175` (`Vortex.Api`), `:5432`/`:5433` (PostgreSQL 17, con aislamiento automático del cluster portátil si `:5432` está ocupado por otro servicio) y `:11434` (Ollama).
   - Controles individuales **Iniciar / Reiniciar / Liberar**, banner de error inmediato ante caídas (`Reintentar API`, `Iniciar Sin BD`, `Ver Logs`) y auto-cambio de modo si falta Docker o PostgreSQL.
3. **Setup y Reparación:** diagnóstico completo, instalador `winget` con lista blanca fija, descarga de modelos Ollama (`nomic-embed-text`, `qwen2.5:3b`) y preparación manual de `.env` + `restore` + `npm install`.
4. **Usuarios Demo:** revela/copia `SEED_DEFAULT_PASSWORD` desde `.env` local y muestra los `11` usuarios semilla verificados con copia en 1 clic.
5. **Avanzado y Logs:** selector de carpeta, estado Git, perfiles Docker (`core`, `integrations`, `observability`, `devtools`), botón **Recompilar API (`-m:1`)** y consola filtrable.

> Nota: el perfil Docker `observability` expone Grafana en `:3000`, igual que Vite. Usa **Stack Completo (Docker)** o cambia `GRAFANA_PORT` en `.env`.

## Compilar / Publicar
```powershell
dotnet test tools\VortexLauncher.Tests\VortexLauncher.Tests.csproj -m:1
dotnet publish tools\VortexLauncher\VortexLauncher.csproj -c Release -r win-x64 --self-contained false -o tools\VortexLauncher\dist -m:1
dotnet publish tools\VortexLauncher\VortexLauncher.csproj -c Release -r win-x64 --self-contained true -p:EnableCompressionInSingleFile=true -o tools\VortexLauncher\dist-standalone -m:1
```

## Diagnóstico CLI
```powershell
.\VortexLauncher.exe --smoke-test
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\launcher\LauncherCore.ps1 -SelfTest
```
