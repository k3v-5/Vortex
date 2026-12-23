using Vortex.Infrastructure.Lookups;
using System.Collections.Concurrent;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Lookups.Services;
using Vortex.Application.Features.Screens.Services;
using Vortex.Common.Results;
using Vortex.Common.Utilities;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Services;

public partial class DynamicLookupService : ILookupService
{
    private readonly ISqlProcedureExecutor _sqlExecutor;
    private readonly IScreenNameResolver _screenResolver;
    private readonly ISqlProcedureResolver? _procedureResolver;
    private readonly ConcurrentDictionary<string, LookupDefinition> _registry = new(StringComparer.OrdinalIgnoreCase);

    public DynamicLookupService(ISqlProcedureExecutor sqlExecutor)
        : this(sqlExecutor, CanonicalScreenRegistry.Default, CanonicalScreenRegistry.Default)
    {
    }

    public DynamicLookupService(ISqlProcedureExecutor sqlExecutor, IScreenNameResolver screenResolver)
        : this(sqlExecutor, screenResolver, screenResolver as ISqlProcedureResolver ?? CanonicalScreenRegistry.Default)
    {
    }

    public DynamicLookupService(
        ISqlProcedureExecutor sqlExecutor,
        IScreenNameResolver screenResolver,
        ISqlProcedureResolver? procedureResolver)
    {
        _sqlExecutor = sqlExecutor ?? throw new ArgumentNullException(nameof(sqlExecutor));
        _screenResolver = screenResolver ?? throw new ArgumentNullException(nameof(screenResolver));
        _procedureResolver = procedureResolver;
        RegisterDefaultLookups();
    }

    private void RegisterDefaultLookups()
    {
        LookupRegistrationExtensions.RegisterAllLookups(Register);
        RegisterMissingDomainLookups(Register);
        Vortex.Infrastructure.Lookups.Parity.Wave05PickParityLookups.RegisterAll(Register);
        Vortex.Infrastructure.Lookups.Parity.Wave06PickParityLookups.RegisterAll(Register);
    }

    public void Register(LookupDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        _registry[definition.Key] = definition;
    }

    public IReadOnlyList<string> GetAvailableLookupKeys()
    {
        return _registry.Keys.OrderBy(k => k).ToList();
    }

    private bool TryResolveDefinition(string? lookupKey, out LookupDefinition? def)
    {
        def = null;
        if (string.IsNullOrWhiteSpace(lookupKey)) return false;

        var clean = lookupKey.Trim();

        if (_registry.TryGetValue(clean, out def))
            return true;

        var effectiveKey = _screenResolver.ResolvePrimaryKey(clean);
        if (!string.IsNullOrEmpty(effectiveKey) && _registry.TryGetValue(effectiveKey, out def))
            return true;

        if (_procedureResolver != null)
        {
            var canonicalSp = _procedureResolver.ResolveCanonicalProcedureName(clean);
            if (!string.IsNullOrEmpty(canonicalSp))
            {
                var pk = _screenResolver.ResolvePrimaryKey(canonicalSp);
                if (!string.IsNullOrEmpty(pk) && _registry.TryGetValue(pk, out def))
                    return true;
            }

            var legacySp = _procedureResolver.ResolveLegacyProcedureName(clean);
            if (!string.IsNullOrEmpty(legacySp))
            {
                var pk = _screenResolver.ResolvePrimaryKey(legacySp);
                if (!string.IsNullOrEmpty(pk) && _registry.TryGetValue(pk, out def))
                    return true;
            }
        }

        foreach (var candidate in _registry.Values)
        {
            if (string.Equals(candidate.StoredProcedureName, clean, StringComparison.OrdinalIgnoreCase))
            {
                def = candidate;
                return true;
            }

            if (_procedureResolver != null)
            {
                var canon = _procedureResolver.ResolveCanonicalProcedureName(candidate.StoredProcedureName);
                if (string.Equals(canon, clean, StringComparison.OrdinalIgnoreCase))
                {
                    def = candidate;
                    return true;
                }

                var legacy = _procedureResolver.ResolveLegacyProcedureName(candidate.StoredProcedureName);
                if (string.Equals(legacy, clean, StringComparison.OrdinalIgnoreCase))
                {
                    def = candidate;
                    return true;
                }
            }
        }

        return false;
    }

    public Task<Result<LookupMetadataDto>> GetMetadataAsync(string lookupKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(lookupKey))
            return Task.FromResult(Result<LookupMetadataDto>.Failure("El identificador del lookup no puede ser nulo o vacío.", "INVALID_LOOKUP_IDENTIFIER"));

        if (!TryResolveDefinition(lookupKey, out var def) || def == null)
            return Task.FromResult(Result<LookupMetadataDto>.Failure($"Lookup '{lookupKey}' no está registrado.", "LOOKUP_NOT_FOUND"));

        var columns = def.VisibleColumns.Select(c => new LookupColumnDto(c, c)).ToList();
        var metadata = new LookupMetadataDto
        {
            Key = def.Key,
            Title = def.DisplayName,
            Columns = columns
        };

        return Task.FromResult(Result<LookupMetadataDto>.Success(metadata));
    }

    public async Task<Result<IReadOnlyList<LookupItemDto>>> SearchAsync(LookupQueryRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.LookupKey))
            return Result<IReadOnlyList<LookupItemDto>>.Failure("El identificador del lookup no puede ser nulo o vacío.", "INVALID_LOOKUP_IDENTIFIER");

        if (!TryResolveDefinition(request.LookupKey, out var def) || def == null)
            return Result<IReadOnlyList<LookupItemDto>>.Failure($"Lookup '{request.LookupKey}' no está registrado en el sistema.", "LOOKUP_NOT_FOUND");

        var parameters = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        foreach (var (k, v) in def.DefaultParameters)
        {
            parameters[k] = v;
        }

        var effectiveFilter = request.Filter?.Trim() ?? string.Empty;
        var effectiveLimit = Math.Clamp(request.Limit, 1, 500);

        parameters["filtro"] = effectiveFilter;
        parameters["Filter"] = effectiveFilter;
        parameters["Limit"] = effectiveLimit;

        if (def.RequiresCompanyId)
        {
            parameters["idEmpresa"] = request.CompanyId ?? 0;
            parameters["CompanyId"] = request.CompanyId ?? 0;
        }

        var dbResult = await _sqlExecutor.QueryDynamicListAsync(
            def.StoredProcedureName,
            parameters,
            cancellationToken: cancellationToken);

        if (dbResult.IsFailure)
            return Result<IReadOnlyList<LookupItemDto>>.Failure(dbResult.Error, dbResult.ErrorCode);

        var list = new List<LookupItemDto>();

        foreach (var row in dbResult.Value)
        {
            var id = SafeConvert.ToStringOrEmpty(GetDictValue(row, def.IdColumn, "Id", "ID", "id", "UnitId", "IdUnidad", "idUnidad", "TrailerId", "IdRemolque", "idRemolque", "DriverId", "EmployeeId", "IdTrabajador", "idTrabajador", "CustomerId", "IdCliente", "idCliente", "VendorId", "IdProveedor", "idProveedor", "BankAccountId", "IdCuenta", "idCuenta", "BankId", "IdBanco", "idBanco", "InvoiceId", "IdFactura", "idFactura", "VoucherId", "IdVale", "idVale", "StationId", "IdEstacion", "idEstacion", "ExpenseTypeId", "IdTipoGasto", "idTipoGasto", "GeofenceId", "IdGeocerca", "idGeocerca", "SettlementId", "IdLiquidacion", "idLiquidacion", "MovementId", "IdMovimiento", "idMovimiento", "JobPositionId", "IdPuesto", "idPuesto", "DepartmentId", "IdDepartamento", "idDepartamento", "IncidentId", "IdIncidencia", "idIncidencia"));
            var code = SafeConvert.ToStringOrNull(GetDictValue(row, def.CodeColumn, "Code", "Codigo", "codigo", "Clave", "PlateNumber", "Placas", "PlacaDelantera", "EconomicNumber", "NoEconomico", "NumeroEconomico", "Folio", "UUID", "Rfc", "RFC", "Kilometros", "Clabe", "ClaveSat", "ClaveSAT"));
            var desc = SafeConvert.ToStringOrEmpty(GetDictValue(row, def.DescriptionColumn, "Description", "Descripcion", "Nombre", "nombre", "NombreCompleto", "FullName", "LegalName", "RazonSocial", "Razon", "DisplayName", "NombreCorto", "Alias", "EconomicNumber", "NoEconomico", "NumeroEconomico", "Ruta", "AccountName", "NombreCuenta", "Comprobante", "Folio"));

            if (string.IsNullOrWhiteSpace(desc) || desc == id)
            {
                var origen = SafeConvert.ToStringOrNull(GetDictValue(row, "LocalidadOrigen", "Origen"))?.Trim();
                var destino = SafeConvert.ToStringOrNull(GetDictValue(row, "LocalidadDestino", "Destino"))?.Trim();

                var hasOrigen = !string.IsNullOrEmpty(origen);
                var hasDestino = !string.IsNullOrEmpty(destino);

                if (hasOrigen && hasDestino)
                {
                    desc = $"{origen} → {destino}";
                }
                else if (hasOrigen)
                {
                    desc = origen!;
                }
                else if (hasDestino)
                {
                    desc = destino!;
                }
            }

            var additional = new Dictionary<string, object?>();
            foreach (var kvp in row)
            {
                if (!string.Equals(kvp.Key, def.IdColumn, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(kvp.Key, def.DescriptionColumn, StringComparison.OrdinalIgnoreCase))
                {
                    additional[kvp.Key] = kvp.Value;
                }
            }

            list.Add(new LookupItemDto
            {
                Id = id,
                Code = code,
                Description = string.IsNullOrEmpty(desc) ? id : desc,
                AdditionalData = additional
            });

            if (list.Count >= effectiveLimit)
                break;
        }

        return Result<IReadOnlyList<LookupItemDto>>.Success(list);
    }

    private static object? GetDictValue(IDictionary<string, object?> dict, params string?[] candidateKeys)
    {
        foreach (var key in candidateKeys)
        {
            if (string.IsNullOrEmpty(key)) continue;
            foreach (var actualKey in dict.Keys)
            {
                if (string.Equals(actualKey, key, StringComparison.OrdinalIgnoreCase))
                    return dict[actualKey];
            }
        }
        return null;
    }
}
