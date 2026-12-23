namespace Vortex.Application.Dtos;

// 1. abctiposdepago.aspx (e_TipoPagos / stp_ListarTiposDePagos)
public sealed record LegacyPaymentTypeDto(
    int Id,
    int CompanyId,
    string Clave,
    string Nombre,
    string NombreCorto,
    string CodigoSat,
    string Estatus,
    string Message = ""
);

public sealed record SaveLegacyPaymentTypeRequest(
    int Id,
    int CompanyId,
    string Clave,
    string Nombre,
    string NombreCorto = "",
    string CodigoSat = "",
    string? User = null
);

// 2. abcTiposEvidenciaProveedor.aspx (e_TiposEvidenciaProveedor / stp_TiposEvidenciaProveedor_*)
public sealed record VendorEvidenceTypeLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    bool IsMandatoryForPayment,
    string AllowedExtensions,
    bool IsActive,
    string Message = ""
);

public sealed record SaveVendorEvidenceTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    bool IsMandatoryForPayment = false,
    string? AllowedExtensions = null,
    string? User = null
);

// 3. abcTiposSemanas.aspx (e_TiposSemanas / stp_TiposSemanas_*)
public sealed record PayrollWeekTypeLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string? Descripcion,
    string Estatus,
    string Message = ""
);

public sealed record SavePayrollWeekTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    string? Descripcion = null,
    string? User = null
);

// 4. abcTiposServicios.aspx (e_TiposServicios / stp_TiposServicios_*)
public sealed record ServiceTypeCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string? Corredor,
    string Estatus,
    string Message = ""
);

public sealed record SaveServiceTypeCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string? Corredor = null,
    string? User = null
);

// 5. abcTipoSuelo.aspx (Stp_TipoSuelo_Select / stp_TipoSuelo_Insert / stp_TipoSuelo_Delete)
public sealed record SoilTypeLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string CategoriaTerreno,
    decimal FactorResistencia,
    decimal FactorDesgasteLlanta,
    bool RequiereDobleTraccion,
    bool IsActive,
    string Message = ""
);

public sealed record SaveSoilTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    string? Codigo = null,
    string CategoriaTerreno = "PAVIMENTO",
    decimal FactorResistencia = 1.0m,
    decimal FactorDesgasteLlanta = 1.0m,
    bool RequiereDobleTraccion = false,
    string? User = null
);

// 6. abcTiposVehiculos.aspx (e_TiposVehiculos / stp_tiposvehiculos_*)
public sealed record VehicleTypeCatalogLegacyDto(
    int Id,
    int? CompanyId,
    string Codigo,
    string Nombre,
    string SubTipo,
    string Estatus,
    bool IsGlobal,
    bool IsEditable,
    string Message = ""
);

public sealed record SaveVehicleTypeCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string SubTipo = "",
    string? User = null
);
