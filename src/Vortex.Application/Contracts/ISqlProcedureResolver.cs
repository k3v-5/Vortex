namespace Vortex.Application.Contracts;

/// <summary>
/// Provee resolución bidireccional y normalización de nombres de Stored Procedures
/// entre la nomenclatura canónica (usp_[Dominio]_[Entidad]_[Accion]) y la nomenclatura legacy.
/// </summary>
public interface ISqlProcedureResolver
{
    /// <summary>
    /// Resuelve el nombre canónico oficial para un Stored Procedure legado o actual.
    /// Si ya es canónico o no tiene mapeo, devuelve el valor normalizado.
    /// </summary>
    string ResolveCanonicalProcedureName(string procedureNameOrLegacy);

    /// <summary>
    /// Resuelve el nombre legado histórico correspondiente a un nombre canónico o existente.
    /// </summary>
    string ResolveLegacyProcedureName(string procedureNameOrCanonical);

    /// <summary>
    /// Intenta resolver el nombre canónico formal para el procedimiento indicado.
    /// </summary>
    bool TryResolveCanonical(string input, out string canonicalProcedureName);

    /// <summary>
    /// Intenta resolver el nombre legado histórico para el procedimiento indicado.
    /// </summary>
    bool TryResolveLegacy(string input, out string legacyProcedureName);

    /// <summary>
    /// Normaliza de forma transparente el nombre del Stored Procedure para ejecución SQL segura.
    /// </summary>
    string Normalize(string procedureName);
}
