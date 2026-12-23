using System;

namespace Vortex.Application.Features.CostAccountingAndBudget.DTOs;

public record FuelTypeCatalogLegacyDto(
    string Clave,
    string Nombre
);

public record SaveTaxFuelIepsLegacyRequest(
    int Id,
    int FuelTypeId,
    string FuelTypeDescription,
    DateTime DecreeDateUtc,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal IncentiveAmountPerLiter,
    decimal QuotaAmountPerLiter,
    string? LegalDecreeReference,
    string? Observations,
    string? User = null,
    int? CompanyId = null
);
