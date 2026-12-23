using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record ValidateTireUniqueFolioRequest(
    int? CurrentTireId,
    int ConsecutivoNumber
);

public sealed record ValidateTireUniqueFolioResponse(
    bool IsFolioUsed,
    string Message
);

public sealed record GetTireLastConsecutiveResponse(
    int LastConsecutiveNumber,
    string ProjectCodePrefix
);

public sealed record SaveTireAssetLegacyRequest(
    int? Id,
    int Consecutivo,
    string? Codigo,
    string? Serie,
    string? Mes,
    string? Anio,
    DateTime? FechaCompra,
    DateTime? FechaAlta,
    int? IdTipoLlanta,
    string? TipoNombre,
    int? IdFactura,
    int? IdProveedor,
    string? NombreProveedor,
    int? IdTipoDibujo,
    int? IdTipoUso,
    decimal Costo,
    int Profundidad,
    int IdEstatus,
    int IdCondicion,
    int? IdAlmacen,
    int? IdUnidadAsignada,
    string? UnidadNombre,
    string? UnidadTipo,
    string? Posicion,
    decimal? Kms,
    decimal? KmsVida,
    string? Dot,
    string? Observaciones
);

public sealed record TireAssetLegacyDto(
    int Id,
    int CompanyId,
    int Consecutivo,
    string Codigo,
    string Serie,
    string? Mes,
    string? Anio,
    DateTime? FechaCompra,
    DateTime? FechaAlta,
    int? IdTipoLlanta,
    string? TipoNombre,
    int? IdFactura,
    int? IdProveedor,
    string? Proveedor,
    int? IdTipoDibujo,
    int? IdTipoUso,
    decimal Costo,
    int Profundidad,
    int IdEstatus,
    int IdCondicion,
    int? IdAlmacen,
    int? IdUnidadAsignada,
    string? UnidadNombre,
    string? UnidadTipo,
    string? Posicion,
    decimal Kms,
    decimal KmsVida,
    string? Dot,
    string? Observaciones
);

public sealed record BulkUploadTiresLegacyRequest(
    List<SaveTireAssetLegacyRequest> Items,
    bool UploadValidOnly
);

public sealed record BulkUploadTiresLegacyResult(
    int TotalProcessed,
    int InsertedCount,
    List<string> Errors
);

public sealed record SaveTireRetreadOrderLegacyRequest(
    int? Id,
    string? BatchToken,
    DateTime? FechaRenovado,
    string? HoraRenovado,
    int? IdProveedor,
    string? RazonProveedor,
    string TipoRenovado,
    decimal TotalAmount,
    string? Observaciones
);

public sealed record TireRetreadOrderDetailItemDto(
    int Id,
    string BatchToken,
    int TireId,
    string? TireCode,
    decimal Cost,
    int DepthBefore32nds,
    int DepthAfter32nds,
    string? Observations
);

public sealed record TireRetreadOrderLegacyDto(
    int Id,
    int CompanyId,
    string BatchToken,
    DateTime? FechaRenovado,
    string? HoraRenovado,
    int? IdProveedor,
    string? RazonProveedor,
    string TipoRenovado,
    string Status,
    decimal TotalAmount,
    string? Observations,
    List<TireRetreadOrderDetailItemDto> Items
);

public sealed record AddTireRetreadDetailItemRequest(
    string BatchToken,
    int TireId,
    string? TireCode,
    decimal Cost,
    int DepthBefore32nds,
    int DepthAfter32nds,
    string? Observations
);

public sealed record SaveTireBrandModelAssignmentLegacyRequest(
    int? Id,
    int IdMarca,
    string Marca,
    int? IdModelo,
    string? Modelo,
    int? IdMedida,
    string? Medida,
    int NumeroDeLlanta,
    string? SerieMarca,
    decimal Costo,
    DateTime? FechaCompra,
    int? IdUnidadActual,
    string? TipoUnidadActual,
    int? IdPosicionActual,
    decimal KmsRecorridos,
    string? CondicionDeEntrada,
    int? IdProfundidadInicial,
    string? TipoPiso,
    string? Observaciones,
    string? SerieControl,
    string? Dot
);

public sealed record TireBrandModelAssignmentLegacyDto(
    int Id,
    int CompanyId,
    int IdMarca,
    string Marca,
    int? IdModelo,
    string? Modelo,
    int? IdMedida,
    string? Medida,
    int NumeroDeLlanta,
    string? SerieMarca,
    decimal Costo,
    DateTime? FechaCompra,
    int? IdUnidadActual,
    string? TipoUnidadActual,
    int? IdPosicionActual,
    decimal KmsRecorridos,
    string? CondicionDeEntrada,
    int? IdProfundidadInicial,
    string? TipoPiso,
    string? Observaciones,
    string? SerieControl,
    string? Dot
);

public sealed record SaveTireConditionLegacyRequest(
    string ConditionCode,
    string ConditionName,
    string? Description
);

public sealed record TireConditionCatalogLegacyDto(
    int Id,
    int CompanyId,
    string ConditionCode,
    string ConditionName,
    string? Description,
    bool IsActive
);
