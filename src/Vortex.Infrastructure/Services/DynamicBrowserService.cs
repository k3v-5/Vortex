using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Browsers.Services;
using Vortex.Application.Features.Screens.Services;
using Vortex.Common.Results;
using Vortex.Infrastructure.Browsers;

namespace Vortex.Infrastructure.Services;

public partial class DynamicBrowserService : IBrowserService
{
    private readonly ISqlProcedureExecutor _sqlExecutor;
    private readonly IScreenNameResolver _screenResolver;
    private readonly ISqlProcedureResolver? _procedureResolver;
    private readonly ConcurrentDictionary<string, BrowserMetadataDto> _metadataRegistry = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> _procedureRegistry = new(StringComparer.OrdinalIgnoreCase);

    public DynamicBrowserService(ISqlProcedureExecutor sqlExecutor)
        : this(sqlExecutor, CanonicalScreenRegistry.Default, CanonicalScreenRegistry.Default) { }

    public DynamicBrowserService(ISqlProcedureExecutor sqlExecutor, IScreenNameResolver screenResolver)
        : this(sqlExecutor, screenResolver, screenResolver as ISqlProcedureResolver ?? CanonicalScreenRegistry.Default) { }

    public DynamicBrowserService(
        ISqlProcedureExecutor sqlExecutor,
        IScreenNameResolver screenResolver,
        ISqlProcedureResolver? procedureResolver)
    {
        _sqlExecutor = sqlExecutor ?? throw new ArgumentNullException(nameof(sqlExecutor));
        _screenResolver = screenResolver ?? throw new ArgumentNullException(nameof(screenResolver));
        _procedureResolver = procedureResolver;
        RegisterDefaultBrowsers();
    }

    private void RegisterDefaultBrowsers()
    {
        BrowserRegistrationExtensions.RegisterAllBrowsers(RegisterBrowser);
        RegisterMissingDomainBrowsers(RegisterBrowser);
        RegisterCanonicalDomainBrowsers(RegisterBrowser);
        RegisterBrowserAliases();
    }

    public void RegisterBrowser(BrowserMetadataDto metadata, string storedProcedure)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentException.ThrowIfNullOrWhiteSpace(storedProcedure);
        _metadataRegistry[metadata.Key] = metadata;
        _procedureRegistry[metadata.Key] = storedProcedure;
    }

    public IReadOnlyList<string> GetAvailableBrowserKeys() => _metadataRegistry.Keys.OrderBy(k => k).ToList();

    private bool TryFindBrowser(string? browserKey, out string effectiveKey, out BrowserMetadataDto? metadata, out string? procedureName)
    {
        effectiveKey = string.Empty;
        metadata = null;
        procedureName = null;

        if (string.IsNullOrWhiteSpace(browserKey)) return false;

        var clean = browserKey.Trim();

        if (_metadataRegistry.TryGetValue(clean, out metadata) && _procedureRegistry.TryGetValue(clean, out procedureName))
        {
            effectiveKey = clean;
            return true;
        }

        if (clean.EndsWith("-grid", StringComparison.OrdinalIgnoreCase))
        {
            var noGrid = clean[..^5];
            if (TryFindBrowser(noGrid, out effectiveKey, out metadata, out procedureName))
                return true;
        }

        if (_screenResolver.TryResolvePrimaryKey(clean, out var candidatePk) && !string.IsNullOrEmpty(candidatePk))
        {
            if (_metadataRegistry.TryGetValue(candidatePk, out metadata) &&
                _procedureRegistry.TryGetValue(candidatePk, out procedureName))
            {
                effectiveKey = candidatePk;
                return true;
            }
        }

        if (_screenResolver.TryResolveStandardName(clean, out var std) && !string.IsNullOrEmpty(std))
        {
            if (_metadataRegistry.TryGetValue(std, out metadata) &&
                _procedureRegistry.TryGetValue(std, out procedureName))
            {
                effectiveKey = std;
                return true;
            }
        }

        var resolvedPk = _screenResolver.ResolvePrimaryKey(clean);
        if (!string.IsNullOrEmpty(resolvedPk) &&
            _metadataRegistry.TryGetValue(resolvedPk, out metadata) &&
            _procedureRegistry.TryGetValue(resolvedPk, out procedureName))
        {
            effectiveKey = resolvedPk;
            return true;
        }

        if (_procedureResolver != null)
        {
            var canonicalSp = _procedureResolver.ResolveCanonicalProcedureName(clean);
            if (!string.IsNullOrEmpty(canonicalSp))
            {
                var pk = _screenResolver.ResolvePrimaryKey(canonicalSp);
                if (!string.IsNullOrEmpty(pk) &&
                    _metadataRegistry.TryGetValue(pk, out metadata) &&
                    _procedureRegistry.TryGetValue(pk, out procedureName))
                {
                    effectiveKey = pk;
                    return true;
                }
            }

            var legacySp = _procedureResolver.ResolveLegacyProcedureName(clean);
            if (!string.IsNullOrEmpty(legacySp))
            {
                var pk = _screenResolver.ResolvePrimaryKey(legacySp);
                if (!string.IsNullOrEmpty(pk) &&
                    _metadataRegistry.TryGetValue(pk, out metadata) &&
                    _procedureRegistry.TryGetValue(pk, out procedureName))
                {
                    effectiveKey = pk;
                    return true;
                }
            }
        }

        foreach (var (key, sp) in _procedureRegistry)
        {
            if (string.Equals(sp, clean, StringComparison.OrdinalIgnoreCase))
            {
                effectiveKey = key;
                procedureName = sp;
                _metadataRegistry.TryGetValue(key, out metadata);
                return metadata != null;
            }

            if (_procedureResolver != null)
            {
                var canon = _procedureResolver.ResolveCanonicalProcedureName(sp);
                if (string.Equals(canon, clean, StringComparison.OrdinalIgnoreCase))
                {
                    effectiveKey = key;
                    procedureName = sp;
                    _metadataRegistry.TryGetValue(key, out metadata);
                    return metadata != null;
                }

                var legacy = _procedureResolver.ResolveLegacyProcedureName(sp);
                if (string.Equals(legacy, clean, StringComparison.OrdinalIgnoreCase))
                {
                    effectiveKey = key;
                    procedureName = sp;
                    _metadataRegistry.TryGetValue(key, out metadata);
                    return metadata != null;
                }
            }
        }

        return false;
    }

    public Task<Result<BrowserMetadataDto>> GetMetadataAsync(string browserKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(browserKey))
            return Task.FromResult(Result<BrowserMetadataDto>.Failure("El identificador del browser no puede ser nulo o vacío.", "INVALID_BROWSER_IDENTIFIER"));

        if (!TryFindBrowser(browserKey, out _, out var metadata, out _) || metadata == null)
            return Task.FromResult(Result<BrowserMetadataDto>.Failure($"Browser '{browserKey}' no está configurado.", "BROWSER_NOT_FOUND"));

        return Task.FromResult(Result<BrowserMetadataDto>.Success(metadata));
    }

    public async Task<Result<PagedResult<IDictionary<string, object?>>>> QueryAsync(
        BrowserQueryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.BrowserKey))
            return Result<PagedResult<IDictionary<string, object?>>>.Failure("El identificador del browser no puede ser nulo o vacío.", "INVALID_BROWSER_IDENTIFIER");

        if (!TryFindBrowser(request.BrowserKey, out var effectiveKey, out var metadataDef, out var procedureName) ||
            string.IsNullOrWhiteSpace(procedureName))
            return Result<PagedResult<IDictionary<string, object?>>>.Failure($"Browser '{request.BrowserKey}' no está configurado en el sistema.", "BROWSER_NOT_FOUND");

        var sqlParameters = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        metadataDef ??= _metadataRegistry.TryGetValue(request.BrowserKey, out var mDef)
            ? mDef
            : (_metadataRegistry.TryGetValue(effectiveKey, out mDef) ? mDef : null);

        if (metadataDef != null)
            foreach (var filter in metadataDef.Filters)
                if (!IsTenantFilterKey(filter.Field))
                    sqlParameters[filter.Field] = filter.DefaultValue ?? string.Empty;

        if (request.Filters != null)
        {
            foreach (var tk in request.Filters.Keys.Where(IsTenantFilterKey).ToList())
                request.Filters.Remove(tk);
            foreach (var (key, value) in request.Filters)
                if (!IsTenantFilterKey(key))
                    sqlParameters[key] = value ?? (object)DBNull.Value;
        }

        if (request.CompanyId.HasValue)
        {
            sqlParameters["idEmpresa"] = request.CompanyId.Value;
            sqlParameters["CompanyId"] = request.CompanyId.Value;
        }

        if (sqlParameters.TryGetValue("Estatus", out var estatusVal) && !sqlParameters.ContainsKey("Status")) sqlParameters["Status"] = estatusVal;
        else if (sqlParameters.TryGetValue("Status", out var statusVal) && !sqlParameters.ContainsKey("Estatus")) sqlParameters["Estatus"] = statusVal;

        if (sqlParameters.TryGetValue("idUnidad", out var unitVal) && !sqlParameters.ContainsKey("UnitId")) sqlParameters["UnitId"] = unitVal;
        else if (sqlParameters.TryGetValue("UnitId", out var uVal) && !sqlParameters.ContainsKey("idUnidad")) sqlParameters["idUnidad"] = uVal;

        if (sqlParameters.TryGetValue("NoEconomico", out var econVal) && !sqlParameters.ContainsKey("EconomicNumber")) sqlParameters["EconomicNumber"] = econVal;
        else if (sqlParameters.TryGetValue("NumEconomico", out var numEconVal) && !sqlParameters.ContainsKey("EconomicNumber")) sqlParameters["EconomicNumber"] = numEconVal;
        else if (sqlParameters.TryGetValue("EconomicNumber", out var enVal))
        {
            if (!sqlParameters.ContainsKey("NoEconomico")) sqlParameters["NoEconomico"] = enVal;
            if (!sqlParameters.ContainsKey("NumEconomico")) sqlParameters["NumEconomico"] = enVal;
        }

        if (sqlParameters.TryGetValue("Placas", out var plateVal) && !sqlParameters.ContainsKey("PlateNumber")) sqlParameters["PlateNumber"] = plateVal;
        else if (sqlParameters.TryGetValue("PlateNumber", out var pVal) && !sqlParameters.ContainsKey("Placas")) sqlParameters["Placas"] = pVal;

        if (!sqlParameters.ContainsKey("StatusId"))
        {
            var rawStatus = sqlParameters.TryGetValue("Status", out var s) ? s?.ToString()
                          : (sqlParameters.TryGetValue("Estatus", out var es) ? es?.ToString() : null);
            if (!string.IsNullOrWhiteSpace(rawStatus))
            {
                if (int.TryParse(rawStatus, out var parsedStatusId)) sqlParameters["StatusId"] = parsedStatusId;
                else if (string.Equals(rawStatus, "ACTIVO", StringComparison.OrdinalIgnoreCase)) sqlParameters["StatusId"] = 1;
                else if (string.Equals(rawStatus, "ELIMINADO", StringComparison.OrdinalIgnoreCase)) sqlParameters["StatusId"] = 2;
                else if (string.Equals(rawStatus, "CANCELADO", StringComparison.OrdinalIgnoreCase)) sqlParameters["StatusId"] = 3;
                else if (string.Equals(rawStatus, "TODOS", StringComparison.OrdinalIgnoreCase) || string.Equals(rawStatus, "TODAS", StringComparison.OrdinalIgnoreCase)) sqlParameters["StatusId"] = 99;
            }
        }

        var pageIndex = Math.Max(1, request.PageIndex);
        var pageSize = Math.Clamp(request.PageSize, 1, 5000);
        if (!sqlParameters.ContainsKey("Limit"))
            sqlParameters["Limit"] = Math.Max(500, pageSize);

        var dbResult = await _sqlExecutor.QueryDynamicListAsync(
            procedureName,
            sqlParameters,
            cancellationToken: cancellationToken);

        if (dbResult == null || dbResult.IsFailure)
            return Result<PagedResult<IDictionary<string, object?>>>.Failure(
                dbResult?.Error ?? "Error al consultar el procedimiento de base de datos.",
                dbResult?.ErrorCode ?? "DATABASE_ERROR");

        var allItems = dbResult.Value;

        var enrichedItems = new List<IDictionary<string, object?>>(allItems.Count);
        foreach (var row in allItems)
        {
            var enriched = new Dictionary<string, object?>(row.Count + 4, StringComparer.OrdinalIgnoreCase);
            foreach (var (colKey, colVal) in row)
            {
                if (!enriched.TryGetValue(colKey, out var existing) ||
                    ((existing is null || existing == DBNull.Value) && colVal is not null && colVal != DBNull.Value))
                {
                    enriched[colKey] = colVal;
                }
            }
            ProjectCanonicalAliases(enriched);
            enrichedItems.Add(enriched);
        }

        if (!string.IsNullOrWhiteSpace(request.SortColumn))
        {
            var sortCol = request.SortColumn.Trim();
            enrichedItems = enrichedItems
                .OrderBy(row => ResolveSortValue(row, sortCol), new BrowserSortValueComparer(request.SortDescending))
                .ToList();
        }

        var totalCount = enrichedItems.Count;
        var pagedItems = enrichedItems
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var pagedResult = PagedResult<IDictionary<string, object?>>.Create(
            pagedItems,
            totalCount,
            pageIndex,
            pageSize);

        return Result<PagedResult<IDictionary<string, object?>>>.Success(pagedResult);
    }

    private static bool IsTenantFilterKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return false;
        var clean = key.Trim().TrimStart('@');
        return string.Equals(clean, "CompanyId", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(clean, "idEmpresa", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(clean, "company_id", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(clean, "p_company_id", StringComparison.OrdinalIgnoreCase);
    }

    private static object? ResolveSortValue(IDictionary<string, object?> row, string sortColumn)
    {
        if (row.TryGetValue(sortColumn, out var direct))
            return direct == DBNull.Value ? null : direct;

        string[]? aliases = sortColumn.ToUpperInvariant() switch
        {
            "DATE" or "FECHA" or "CREATEDATUTC" or "TIMESTAMP" => new[] { "Date", "Fecha", "FechaCreacion", "CreatedAtUtc", "Timestamp", "IssueDateUtc", "OrderDateUtc" },
            "STATUS" or "ESTATUS" or "STATUSID" => new[] { "Status", "Estatus", "StatusId" },
            "VENDOR" or "PROVEEDOR" => new[] { "Vendor", "Proveedor", "SupplierName", "LegalName", "RazonSocial" },
            "CUSTOMER" or "CLIENTE" => new[] { "Customer", "Cliente", "ClientBusinessName", "LegalName", "RazonSocial" },
            "AMOUNT" or "TOTAL" or "IMPORTE" or "IMPORTETOTAL" => new[] { "Amount", "Total", "ImporteTotal", "Importe", "NetAmountToPay" },
            "CODE" or "CODIGO" or "CLAVE" => new[] { "Code", "Codigo", "Clave" },
            "DESCRIPTION" or "DESCRIPCION" => new[] { "Description", "Descripcion", "Name", "Nombre" },
            "ECONOMICNUMBER" or "NOECONOMICO" or "NUMECONOMICO" => new[] { "EconomicNumber", "NoEconomico", "NumEconomico", "UnitEconomicNumber" },
            "PLATENUMBER" or "PLACAS" => new[] { "PlateNumber", "Placas", "Plate", "UnitPlate" },
            _ => null
        };
        if (aliases != null)
        {
            foreach (var alias in aliases)
                if (row.TryGetValue(alias, out var aliasVal))
                    return aliasVal == DBNull.Value ? null : aliasVal;
        }
        return null;
    }

    private sealed class BrowserSortValueComparer(bool descending) : IComparer<object?>
    {
        public int Compare(object? x, object? y)
        {
            if (x == DBNull.Value) x = null;
            if (y == DBNull.Value) y = null;
            if (x is null && y is null) return 0;
            if (x is null) return 1;
            if (y is null) return -1;
            int cmp = CompareNonNull(x, y);
            return descending ? -cmp : cmp;
        }

        private static int CompareNonNull(object a, object b)
        {
            if (IsFloatingNumeric(a) && IsNumeric(b) || IsNumeric(a) && IsFloatingNumeric(b))
                return Convert.ToDouble(a, CultureInfo.InvariantCulture).CompareTo(Convert.ToDouble(b, CultureInfo.InvariantCulture));
            if (IsIntegralOrDecimal(a) && IsIntegralOrDecimal(b))
                return Convert.ToDecimal(a, CultureInfo.InvariantCulture).CompareTo(Convert.ToDecimal(b, CultureInfo.InvariantCulture));
            if (TryToDateTimeOffset(a, out var dta) && TryToDateTimeOffset(b, out var dtb))
                return dta.CompareTo(dtb);
            if (a is bool ba && b is bool bb)
                return ba.CompareTo(bb);
            if (a is Guid ga && b is Guid gb)
                return ga.CompareTo(gb);
            return StringComparer.OrdinalIgnoreCase.Compare(
                Convert.ToString(a, CultureInfo.InvariantCulture),
                Convert.ToString(b, CultureInfo.InvariantCulture));
        }

        private static bool IsFloatingNumeric(object v) => v is float or double;
        private static bool IsIntegralOrDecimal(object v) =>
            v is byte or sbyte or short or ushort or int or uint or long or ulong or decimal;
        private static bool IsNumeric(object v) => IsFloatingNumeric(v) || IsIntegralOrDecimal(v);

        private static bool TryToDateTimeOffset(object v, out DateTimeOffset dto)
        {
            switch (v)
            {
                case DateTimeOffset d: dto = d; return true;
                case DateTime dt:
                    dto = new DateTimeOffset(dt.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(dt, DateTimeKind.Utc) : dt);
                    return true;
                case DateOnly dOnly:
                    dto = new DateTimeOffset(dOnly.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
                    return true;
                default: dto = default; return false;
            }
        }
    }
}
