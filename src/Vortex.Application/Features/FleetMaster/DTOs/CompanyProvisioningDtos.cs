namespace Vortex.Application.Features.FleetMaster.DTOs;

public record ValidateCompanyCsdRequest(
    string Rfc,
    string CerBase64,
    string KeyBase64,
    string Password);

public record ValidateCompanyCsdResultDto(
    bool IsValid,
    string SerialNumber,
    string Subject,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    bool KeyPairMatches,
    bool RfcMatchedInSubject,
    string Message);

public record ProvisionCustomRuleDto(
    string RuleKey,
    string RuleValue,
    bool IsActive = true);

public record ProvisionCompanyAdminRequest(
    bool CreateNewUser,
    int? ExistingUserId = null,
    string? Username = null,
    string? Email = null,
    string? FullName = null,
    string? Password = null,
    string RoleCode = "SECURITY_ADMIN");

public record ProvisionCompanyRequest(
    string BusinessName,
    string TradeName,
    string Rfc,
    string CompanyCode,
    string TaxRegime = "601",
    string FiscalStreet = "",
    string ExteriorNumber = "",
    string? InteriorNumber = null,
    string Colony = "",
    string Municipality = "",
    string State = "",
    string PostalCode = "64000",
    string? SctGeneralPermitNumber = null,
    string PrimaryContactEmail = "",
    string PrimaryContactPhone = "",
    string InvoiceSeries = "A",
    string CartaPorteSeries = "CP",
    bool IsDemo = false,
    string EnvironmentType = "Production",
    string? CerBase64 = null,
    string? KeyBase64 = null,
    string? CsdPassword = null,
    string OperationalProfile = "STANDARD",
    IReadOnlyList<ProvisionCustomRuleDto>? CustomRules = null,
    bool SeedOperationalCatalogs = true,
    ProvisionCompanyAdminRequest? InitialAdmin = null);

public record CompanyProvisioningStepSummaryDto(
    string StepKey,
    string Title,
    bool Completed,
    string Detail);

public record CompanyProvisioningResultDto(
    CompanyDetailDto Company,
    bool CsdInstalled,
    string? CsdSerialNumber,
    string OperationalProfile,
    int RulesCreatedCount,
    bool CatalogsSeeded,
    int? AdminUserId,
    string? AdminUsername,
    bool SmokeTestPassed,
    IReadOnlyList<CompanyProvisioningStepSummaryDto> Steps);
