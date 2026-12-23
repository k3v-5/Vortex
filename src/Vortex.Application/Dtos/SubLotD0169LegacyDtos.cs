namespace Vortex.Application.Dtos;

public sealed record SaveTireModelLegacyRequest(
    int Id,
    string Nombre,
    string? User = null
);

public sealed record TireModelLegacyResponse(
    int Id,
    string Nombre,
    string Estatus
);

public sealed record TireModelLegacyOperationResult(
    bool Success,
    string Message,
    int? Id = null
);

public sealed record SaveVehicleModelLegacyRequest(
    int Id,
    string Nombre,
    string? User = null
);

public sealed record VehicleModelLegacyResponse(
    int Id,
    string Nombre,
    bool StatusReg,
    int? CompanyId
);

public sealed record VehicleModelLegacyOperationResult(
    bool Success,
    string Message,
    int? Id = null
);

public sealed record SaveHeavyVehicleModelLegacyRequest(
    int Id,
    string Codigo,
    string Modelo,
    string? Descripcion,
    int Fabricante,
    int? Marca,
    double? Alto,
    double? Largo,
    double? Peso,
    string? TipoVehiculo,
    double? Coeficiente,
    string? LineaModelo,
    string? User = null
);

public sealed record HeavyVehicleModelLegacyResponse(
    int Id,
    string Codigo,
    string Modelo,
    string? Descripcion,
    int Fabricante,
    int? Marca,
    double? Alto,
    double? Largo,
    double? Peso,
    string? TipoVehiculo,
    double? Coeficiente,
    string? LineaModelo,
    bool StatusReg
);

public sealed record SaveOccupationTariffLegacyRequest(
    int Id,
    int ModelId,
    int ClientId,
    double Coeficiente,
    string? User = null
);

public sealed record VehicleModelOccupationTariffResponse(
    int Id,
    int ModelId,
    int ClientId,
    string? ClientName,
    double Coeficiente
);

public sealed record ModifyConvenioAmountRequest(
    int Id,
    decimal Importe,
    string? User = null
);

public sealed record ModifyConvenioAmountResponse(
    bool Success,
    string Message,
    int? Id = null
);

public sealed record SaveCancellationReasonLegacyRequest(
    int Id,
    string Descripcion,
    string? User = null
);

public sealed record CancellationReasonLegacyResponse(
    int Id,
    string Descripcion,
    string Estatus
);

public sealed record CancellationReasonLegacyOperationResult(
    bool Success,
    string Message,
    int? Id = null
);
