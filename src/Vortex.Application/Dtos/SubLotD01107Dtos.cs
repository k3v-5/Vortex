namespace Vortex.Application.Dtos;

// 1. abcTipoDevolucion (e_TipoDevolucion)
public sealed record ReturnTypeCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Nombre,
    string Category,
    bool GeneratesCreditNote,
    bool RequiresClaimInspection,
    string Estatus,
    string Message = ""
);

public sealed record SaveReturnTypeCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    string? Code = null,
    string? Category = null,
    bool GeneratesCreditNote = false,
    bool RequiresClaimInspection = false,
    string? User = null
);

// 2. abcTipoGrupoEmpresa (e_TipoGrupoEmpresa)
public sealed record CompanyGroupTypeLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string Estatus,
    string Message = ""
);

public sealed record SaveCompanyGroupTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string? User = null
);

// 3. abcTipoIncidencia (e_TipoIncidencia + HACE_DEVOLUCIONES)
public sealed record PayrollIncidentTypeRuleStatusDto(
    int CompanyId,
    bool AllowsReturnGeneration,
    string RuleCode
);

public sealed record PayrollIncidentTypeLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Nombre,
    bool GeneraRetorno,
    bool CanConfigureGeneratesReturn,
    string Estatus,
    string Message = ""
);

public sealed record SavePayrollIncidentTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    bool GeneraRetorno = false,
    string? Code = null,
    string? Description = null,
    string? User = null
);

// 4. abcTipoIncidenciasCliente (e_TipoIncidenciasCliente)
public sealed record ClientIncidentTypeLegacyCatalogDto(
    int Id,
    int CompanyId,
    string Code,
    string Descripcion,
    string OperationType,
    bool BillingImpact,
    string Estatus,
    string Message = ""
);

public sealed record SaveClientIncidentTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Descripcion,
    string? Code = null,
    string? OperationType = null,
    bool BillingImpact = false,
    string? User = null
);

// 5. abcTipoLlanta (e_tipoLlanta)
public sealed record TireTypeCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Marca,
    string Modelo,
    string TipoConstruccion,
    string Medida,
    int? CargaMax,
    string VelMax,
    int ProfundidadInicial,
    decimal VidaUtilEstimadaKm,
    string Estatus,
    string Message = ""
);

public sealed record SaveTireTypeCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string Marca,
    string Modelo,
    string Medida,
    int ProfundidadInicial,
    decimal VidaUtilEstimadaKm = 0m,
    string? Nombre = null,
    string? TipoConstruccion = null,
    int? CargaMax = null,
    string? VelMax = null,
    string? User = null
);

// 6. abcTipoMovimientoViaje (e_Tipo_Viaje)
public sealed record TripMovementTypeLegacyDto(
    int Id,
    int CompanyId,
    string MovementCode,
    string Nombre,
    decimal PagoOperador,
    bool IsLoaded,
    bool RequiresCustomerOrder,
    string Estatus,
    string Message = ""
);

public sealed record SaveTripMovementTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    decimal PagoOperador,
    string? MovementCode = null,
    bool IsLoaded = true,
    bool RequiresCustomerOrder = true,
    string? User = null
);
