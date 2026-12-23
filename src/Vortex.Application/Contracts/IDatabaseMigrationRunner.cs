using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Application.Contracts;

/// <summary>
/// Contrato para ejecución automatizada y versionada de scripts de migración DDL en base de datos.
/// Cumple con Principio de Inversión de Dependencias (DIP) y estrategia de despliegue continuo.
/// </summary>
public interface IDatabaseMigrationRunner
{
    /// <summary>
    /// Aplica todos los scripts SQL pendientes en orden numérico dentro de transacciones aisladas.
    /// </summary>
    /// <returns>Cantidad de migraciones aplicadas en esta ejecución.</returns>
    Task<int> ApplyPendingMigrationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retorna el historial completo de migraciones aplicadas y pendientes.
    /// </summary>
    Task<IReadOnlyList<MigrationStatusDto>> GetMigrationHistoryAsync(CancellationToken cancellationToken = default);
}

public record MigrationStatusDto(
    string ScriptId,
    string ScriptName,
    string HashSha256,
    DateTime? AppliedAtUtc,
    int DurationMs,
    bool IsApplied);
