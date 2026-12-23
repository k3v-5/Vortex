# Vortex ERP Launcher (Windows)

Aplicación de escritorio nativa **`.NET 8 + Microsoft Edge WebView2`** (`VortexLauncher.exe`, archivo único con interfaz embebida en la paleta `Vortex Nordic Authority · VTX-SYS-06`, claro/oscuro y ES/EN), con respaldo automático al lanzador PowerShell si el `.exe` aún no ha sido compilado.

## Cómo abrirlo
Haz doble clic en [`VortexLauncher.cmd`](../../VortexLauncher.cmd) en la raíz del proyecto, o directamente en `tools\VortexLauncher\dist\VortexLauncher.exe`.

## Funciones principales (4 vistas)
1. **Inicio (Presets de 1 clic + Telemetría en vivo):**
   - Tarjetas en tiempo real para puertos `:3000` (Frontend / Grafana), `:5175` (Backend `Vortex.Api`), `:5432` (PostgreSQL 17) y `:11434` (Ollama) con detección de PID/proceso y botón **Liberar**.
   - Barra de preparación del equipo y 4 modos: **Probar Ahora (Sin BD / InMemory)**, **Entorno Local Persistente (PostgreSQL 17)**, **Docker solo BD + App Local** y **Stack Completo (Docker)**.
2. **Setup y Reparación (Wizard guiado en 3 pasos):**
   - Diagnóstico completo (`winget`, `WebView2`, `.NET 8 SDK`, `Node.js / npm`, `Docker Desktop`, `PostgreSQL 17`, `Python 3`, `Ollama`, `.env`, `node_modules`, compilación de `Vortex.Api`).
   - Instalador vía `winget` con lista blanca fija + descarga opcional de modelos Ollama (`nomic-embed-text`, `qwen2.5:3b`).
   - Generación de `.env` seguro (claves criptográficas aleatorias, UTF-8 sin BOM), `dotnet restore` y `npm install`.
3. **Usuarios Demo:**
   - Vista/copia segura de `SEED_DEFAULT_PASSWORD` desde tu `.env` local (nunca se escribe al log) y los `11` usuarios semilla verificados con botón **Copiar**.
4. **Avanzado y Logs:**
   - Selector de carpeta del proyecto, estado Git (`rama`, `commit`, cambios locales), perfiles Docker (`core`, `integrations`, `observability`, `devtools`) y consola en vivo filtrable.

> Nota: el perfil Docker `observability` expone Grafana en `:3000`, igual que el dev server de Vite. Usa el modo *Stack Completo (Docker)* para todo o cambia `GRAFANA_PORT` en `.env`.

## Compilar / Publicar
```powershell
# Pruebas unitarias del núcleo
dotnet test tools\VortexLauncher.Tests\VortexLauncher.Tests.csproj -m:1

# Ejecutable único (requiere .NET 8 Runtime en el equipo destino, ~1.35 MB)
dotnet publish tools\VortexLauncher\VortexLauncher.csproj -c Release -r win-x64 --self-contained false -o tools\VortexLauncher\dist -m:1

# Ejecutable totalmente autónomo para PCs sin .NET 8 instalado
dotnet publish tools\VortexLauncher\VortexLauncher.csproj -c Release -r win-x64 --self-contained true -p:EnableCompressionInSingleFile=true -o tools\VortexLauncher\dist-standalone -m:1
```

## Diagnóstico CLI (respaldo PowerShell)
```powershell
tools\VortexLauncher\dist\VortexLauncher.exe --smoke-test
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\launcher\LauncherCore.ps1 -SelfTest
```
