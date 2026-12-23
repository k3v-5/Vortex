using System;

namespace Vortex.Application.Dtos;

// ─── abcParametrosCostosViaje.aspx (L410) ───
public record TripCostParametersLegacyDto(
    int Id,
    int CompanyId,
    decimal GastosAdminPorcentaje,
    decimal CostoSeguroPorKm,
    decimal CostoDieselBase,
    decimal CostoMantenimientoPorKm,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc
);

public record SaveTripCostParametersLegacyRequest(
    int CompanyId,
    decimal GastosAdminPorcentaje,
    decimal CostoSeguroPorKm,
    decimal CostoDieselBase,
    decimal CostoMantenimientoPorKm,
    string? SystemComments = null
);

// ─── abcParametrosEmpresa.aspx (L411) ───
public record WorkRiskClassOptionDto(
    int Id,
    string Code,
    string Name,
    decimal DefaultPrimeFactor
);

public record CompanyPayrollRiskParametersLegacyDto(
    int CompanyId,
    string NombreCorto,
    string RegistroPatronal,
    int? RiesgoTrabajoId,
    string RiesgoTrabajoNombre,
    decimal DiasCalculoFinQuincena,
    decimal FactorRiesgoTrabajo,
    DateTime? UpdatedAtUtc,
    string? UpdatedBy
);

public record SaveCompanyPayrollRiskParametersLegacyRequest(
    int CompanyId,
    string RegistroPatronal,
    int? RiesgoTrabajoId,
    string? RiesgoTrabajoNombre,
    decimal DiasCalculoFinQuincena,
    decimal FactorRiesgoTrabajo,
    string? User = null
);

// ─── abcParametrosRuta.aspx (L412) ───
public record CompanyRouteParameterLegacyDto(
    int Id,
    int CompanyId,
    string Descripcion,
    string TipoRuta,
    string TipoActivo,
    bool EsMaterialPeligroso,
    string ConfiguracionSct,
    string ClaveProductoServicio,
    decimal RendimientoKmPorLitro,
    bool EsRefrigerado,
    string Estatus,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc
);

public record SaveCompanyRouteParameterLegacyRequest(
    int? Id,
    int CompanyId,
    string Descripcion,
    string TipoRuta,
    string TipoActivo,
    bool EsMaterialPeligroso,
    string ConfiguracionSct,
    string ClaveProductoServicio,
    decimal RendimientoKmPorLitro = 0m,
    bool EsRefrigerado = false,
    string? User = null
);

// ─── abcparodemotorprotocolo.aspx (L413) ───
public record ExecuteEngineCutProtocolLegacyRequest(
    int CompanyId,
    int UnitId,
    string Unidad,
    string Imei,
    string Accion,
    string Comentario,
    string Autoriza,
    string? DeviceModel = null,
    string? DevicePhone = null,
    int Velocidad = 0,
    string? Voltaje = null,
    string? SenalGps = null,
    string? Latitud = null,
    string? Longitud = null,
    DateTime? FechaPosicion = null,
    string? User = null
);

public record EngineCutProtocolExecutionLegacyDto(
    int ProtocolId,
    int DispatchLogId,
    int CompanyId,
    string Folio,
    int UnitId,
    string Unidad,
    string Imei,
    string Accion,
    string CommandText,
    string SafetyProtocol,
    string SafetyMessage,
    string Status,
    int Velocidad,
    string AuthorizedBy,
    DateTime ExecutedAtUtc
);

// ─── abcPatios.aspx (L414) ───
public record YardPatioLegacyDto(
    int Id,
    int CompanyId,
    int IdBase,
    string NombreBase,
    string CodigoPatio,
    string Descripcion,
    bool MostrarEnHistorial,
    bool NoMostrarEnSeguimiento,
    bool MostrarEnAppOperadores,
    bool EsAgrupacion,
    string Estatus,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc
);

public record SaveYardPatioLegacyRequest(
    int? Id,
    int CompanyId,
    int IdBase,
    string Descripcion,
    bool MostrarEnHistorial,
    bool NoMostrarEnSeguimiento,
    bool MostrarEnAppOperadores = true,
    bool EsAgrupacion = false,
    string? User = null
);
