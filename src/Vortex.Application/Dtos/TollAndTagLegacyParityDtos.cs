using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SaveLegacyTollBoothRequest(
    int? Id,
    int CompanyId,
    string? BoothCode,
    string BoothName,
    string? Observations,
    string? CrossingType,
    bool HasAgreement,
    int? SupplierId,
    bool HasTaxBreakdown,
    int? TaxId,
    string? SctOfficialName,
    decimal Rate1,
    decimal Rate2,
    decimal Rate3,
    decimal Rate4,
    decimal Rate5,
    decimal Rate6,
    decimal Rate7,
    decimal Rate8,
    decimal Rate9,
    string? User
);

public record LegacyTollBoothResultDto(
    int Id,
    string BoothCode,
    string BoothName,
    string CrossingType,
    int? SupplierId,
    int? TaxId,
    string? SctOfficialName,
    bool HasAgreement,
    bool HasTaxBreakdown,
    string Message
);

public record SaveUnreconciledTollCrossRequest(
    int? Id,
    int CompanyId,
    string TagNumber,
    string VehicleEconomicNumber,
    DateTime? CrossDateUtc,
    string TollBoothName,
    string? LaneNumber,
    decimal DebitedAmount,
    string? ClassCode,
    string? PlazaCode,
    string? RecordSequenceNumber,
    decimal RemainingBalance,
    string? User
);

public record UnreconciledTollCrossResultDto(
    int Id,
    string CrossFolio,
    string TagNumber,
    string TollBoothName,
    DateTime CrossDateUtc,
    decimal DebitedAmount,
    decimal RemainingBalance,
    string Message
);
