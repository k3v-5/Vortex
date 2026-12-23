using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record FuelPurchaseCostingConventionItemDto(
    int Id,
    int IdCosteo,
    int IdCliente,
    DateTime FechaAPartirDe,
    string Corredor,
    int IdConvenio,
    decimal CostoCombustible,
    double Eficiencia,
    decimal TipoCambio,
    string Observaciones,
    bool UnaSolaLinea,
    bool NoCalcularKms
);

public record FuelPurchaseCostingDetailV2Dto(
    int Id,
    int IdCosteo,
    int IdCliente,
    int IdConvenio,
    decimal Factor,
    decimal Rendimiento,
    decimal Ieps,
    string Moneda,
    bool TodosConvenios,
    DateTime InicioVigencia,
    DateTime FinVigencia,
    string Observaciones
);

public record FuelPurchaseCostingLegacyDto(
    int Id,
    int CompanyId,
    int IdCliente,
    string Cliente,
    string Corredor,
    DateTime Fecha,
    List<FuelPurchaseCostingConventionItemDto> DetailsV1,
    List<FuelPurchaseCostingDetailV2Dto> DetailsV2,
    string Message = ""
);

public record SaveFuelPurchaseCostingHeaderLegacyRequest(
    int Id,
    int IdCliente,
    string Cliente,
    string? Corredor = null,
    DateTime? Fecha = null,
    string? User = null,
    int? CompanyId = null
);

public record SaveFuelPurchaseCostingDetailV1Request(
    int IdCosteo,
    int IdCliente,
    DateTime FechaAPartirDe,
    string Corredor,
    int IdConvenio,
    decimal CostoCombustible,
    double Eficiencia,
    decimal TipoCambio,
    string? Observaciones,
    bool UnaSolaLinea,
    bool NoCalcularKms,
    string? User = null,
    int? CompanyId = null
);

public record SaveFuelPurchaseCostingDetailV2Request(
    int IdCosteo,
    int IdCliente,
    int IdConvenio,
    decimal Factor,
    decimal Rendimiento,
    decimal Ieps,
    string Moneda,
    string? Observaciones,
    string Desde,
    string Hasta,
    bool TodosConvenios,
    string? User = null,
    int? CompanyId = null
);

public record AgreementFuelEfficiencyLegacyDto(
    int IdConvenio,
    int CompanyId,
    decimal RendimientoConvenio
);
