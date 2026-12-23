using System;

namespace Vortex.Application.Dtos;

public record VehicleBrandLegacyDto(
    int Id,
    int CompanyId,
    string BrandName,
    bool IsGlobal
);

public record SaveVehicleBrandLegacyRequest(
    int? Id,
    string BrandName
);

public record ProductBrandLegacyDto(
    int Id,
    int CompanyId,
    string BrandCode,
    string Description
);

public record SaveProductBrandLegacyRequest(
    int? Id,
    string BrandCode,
    string Description
);

public record RecoveredWorkshopMaterialDto(
    int Id,
    int CompanyId,
    int WarehouseId,
    string? WarehouseName,
    int ArticleId,
    string? ArticleName,
    decimal CurrentStock,
    decimal Quantity
);

public record RegisterRecoveredMaterialRequest(
    int WarehouseId,
    int ArticleId,
    decimal CurrentStock,
    decimal Quantity
);

public record BeneficiaryOperatorInfoDto(
    int BeneficiaryId,
    string BeneficiaryName
);

public record OperatorSalaryMatrixRuleDto(
    int Id,
    int CompanyId,
    int BeneficiaryId,
    string? BeneficiaryName,
    DateTime? EffectiveFromDate,
    decimal InitialKm,
    decimal FinalKm,
    decimal LoadedGuaranteedSalary,
    decimal EmptyGuaranteedSalary,
    decimal AssistantGuaranteedSalary,
    decimal AssistantEmptyGuaranteedSalary,
    decimal LeadOperatorPercentage,
    decimal AssistantOperatorPercentage,
    decimal LeadOperatorLoadedKmRate,
    decimal LeadOperatorEmptyKmRate,
    decimal AssistantLoadedKmRate,
    decimal AssistantEmptyKmRate
);

public record SaveOperatorSalaryMatrixRuleRequest(
    int? Id,
    int BeneficiaryId,
    DateTime? EffectiveFromDate,
    decimal InitialKm,
    decimal FinalKm,
    decimal LoadedGuaranteedSalary,
    decimal EmptyGuaranteedSalary,
    decimal AssistantGuaranteedSalary,
    decimal AssistantEmptyGuaranteedSalary,
    decimal LeadOperatorPercentage,
    decimal AssistantOperatorPercentage,
    decimal LeadOperatorLoadedKmRate,
    decimal LeadOperatorEmptyKmRate,
    decimal AssistantLoadedKmRate,
    decimal AssistantEmptyKmRate
);

public record TireSizeCatalogLegacyDto(
    int Id,
    int CompanyId,
    string SizeName,
    bool IsActive
);

public record SaveTireSizeCatalogLegacyRequest(
    int? Id,
    string SizeName
);
