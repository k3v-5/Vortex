# Vortex ERP

Plataforma ERP empresarial moderna con backend **.NET 8** (API + microservicios de integración), frontend **React / Vite** (`Vortex Nordic Authority · VTX-SYS-06`) y soporte opcional para **PostgreSQL 17 + pgvector**, **Docker Compose** e IA local con **Ollama**.

## Inicio rápido en Windows (descargar y ejecutar)

1. Descarga o clona este repositorio:
   ```bash
   git clone https://github.com/k3v-5/Vortex.git
   ```
2. Haz doble clic en **`VortexLauncher.exe`** en la raíz del proyecto (ejecutable autónomo: **no requiere `.NET 8` previo** para abrir; solo Windows 10/11 con Microsoft Edge WebView2, ya preinstalado en la mayoría de equipos).
3. Al abrirlo por primera vez (o pulsando **Config. Rápida** arriba) aparece el asistente de **Configuración Rápida** con 3 perfiles (**Probar Rápido**, **Completo Docker**, **Con IA Local**):
   - Pulsa **Configurar e Iniciar Ahora**: instala dependencias faltantes vía `winget`, **refresca el `PATH` en vivo sin reiniciar el launcher**, crea `.env`, restaura `dotnet`/`npm` y arranca la app automáticamente.
4. Pulsa **Iniciar Vortex**:
   - Genera automáticamente `.env` con claves criptográficas aleatorias (UTF-8 sin BOM).
   - Ejecuta `dotnet restore` y `npm install` automáticamente si aún no existen.
   - Si no tienes Docker ni PostgreSQL 17 local, inicia en modo **Probar Ahora (`InMemory`)** con datos semilla.
   - Si tienes Docker Desktop o PostgreSQL 17 local (portátil), inicia con base de datos persistente y abre automáticamente **`http://localhost:3000`** (API Scalar en `http://localhost:5175/scalar/v1`).

> **Usuarios de prueba:** consulta y copia las credenciales semilla (junto con la contraseña generada en tu `.env` local) desde la pestaña **Usuarios Demo** del launcher.

> **Notas:**
> - El instalador estándar de `PostgreSQL 17` en `winget` no incluye la extensión `pgvector`. Para probar con PostgreSQL + `pgvector` sin instalar extensiones manualmente, elige **Docker solo BD + App Local** o **Stack Completo (Docker)**; sin Docker, usa **Probar Ahora (`InMemory`)**.
> - El perfil Docker `observability` expone Grafana en `:3000` (mismo puerto que el dev server de Vite). Usa **Stack Completo (Docker)** o cambia `GRAFANA_PORT` en `.env`.
> - Si `VortexLauncher.exe` fue eliminado o bloqueado, `VortexLauncher.cmd` abre automáticamente el lanzador de respaldo en PowerShell.

## Estructura principal
- `src/` — Backend `.NET 8` (`Vortex.Api`, `Vortex.Application`, `Vortex.Domain`, `Vortex.Infrastructure`, `Vortex.Common`, `Vortex.PacEmulator`) y `7` microservicios de integración.
- `frontend/` — Aplicación web React + TypeScript + Vite.
- `tools/` — Código fuente y pruebas unitarias del lanzador de escritorio (`VortexLauncher` `.NET 8 + WebView2`).
- `tests/` — Suite de pruebas automatizadas (`xUnit` + `FluentAssertions`).
- `infra/` y `docker-compose.yml` — Infraestructura y perfiles de despliegue.
- `scripts/sql/` — Migraciones SQL incrementales copiadas y ejecutadas por `Vortex.Api`.
- `scripts/verify_*.py` y `.github/workflows/ci.yml` — Compuertas de calidad en CI (secretos, `Result<T>`, diseño, `i18n`, RBAC y nomenclatura).
- `docs/visual-guides/` — Recursos e imágenes usadas en tiempo de ejecución por las guías interactivas.

## Compilar el launcher desde código fuente
```powershell
# Pruebas unitarias del núcleo
dotnet test tools\VortexLauncher.Tests\VortexLauncher.Tests.csproj -m:1

# Publicar ejecutable autónomo (no requiere .NET 8 instalado en destino)
dotnet publish tools\VortexLauncher\VortexLauncher.csproj -c Release -r win-x64 --self-contained true -p:EnableCompressionInSingleFile=true -o tools\VortexLauncher\dist-standalone -m:1
```