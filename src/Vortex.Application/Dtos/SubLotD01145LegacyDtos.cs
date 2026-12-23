using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L752: brwConfiguracionColumnasDinamicas.aspx
public record UpsertModuleDynamicGridColumnLegacyRequest(
    int CompanyId,
    string ModuleName,
    string ColumnKey,
    string ComponentNameText,
    bool IsVisible,
    int DisplayOrder,
    string User);

public record ToggleModuleDynamicGridColumnVisibilityLegacyRequest(
    int CompanyId,
    int ColumnConfigId,
    bool IsVisible,
    string User);

public record UpdateModuleDynamicGridColumnLabelLegacyRequest(
    int CompanyId,
    int ColumnConfigId,
    string ComponentNameText,
    string User);

public record ModuleDynamicGridColumnConfigLegacyDto(
    int Id,
    int CompanyId,
    string ModuleName,
    string ColumnKey,
    string ComponentNameText,
    bool IsVisible,
    int DisplayOrder);

// L753: brwconfiguraciondocumentosdespacho.aspx
public record UpsertDispatchDocumentConfigLegacyRequest(
    int CompanyId,
    string DocumentCode,
    string DocumentName,
    bool ShowDocument,
    int DisplayOrder,
    string User);

public record ToggleDispatchDocumentVisibilityLegacyRequest(
    int CompanyId,
    int ConfigId,
    bool ShowDocument,
    string User);

public record DispatchDocumentVisibilityConfigLegacyDto(
    int Id,
    int CompanyId,
    string DocumentCode,
    string DocumentName,
    bool ShowDocument,
    int DisplayOrder);

// L754: brwConfiguracionEmpresa.aspx
public record UpdateCompanyCoreIdentityLegacyRequest(
    int CompanyId,
    string ShortName,
    string BusinessName,
    string Rfc,
    string? PrimaryEmail,
    string? PrimaryPhone,
    string User);

public record AddCompanyPaymentCutoffDayLegacyRequest(
    int CompanyId,
    string CutoffDayName,
    string? RuleName,
    string User);

public record CompanyPaymentCutoffDayLegacyDto(
    int Id,
    int CompanyId,
    string CutoffDayName,
    string RuleName);

public record AddCompanyUnitMileageTypeLegacyRequest(
    int CompanyId,
    string MileageType,
    string UnitType,
    string? UnitSubtype,
    string User);

public record CompanyUnitMileageTypeLegacyDto(
    int Id,
    int CompanyId,
    string MileageType,
    string UnitType,
    string UnitSubtype);

public record UpdateCompanyFrontendColorLegacyRequest(
    int CompanyId,
    string Code,
    string ColorHex,
    string User);

public record UpdateCompanyStampingAndCcpLegacyRequest(
    int CompanyId,
    string PacProvider,
    string StampingVersion,
    bool IsProduction,
    string CcpVersion,
    bool IsCcpMigration,
    bool NoCoexistence,
    string User);

public record CompanyFrontendColorLegacyDto(
    int CompanyId,
    string Code,
    string ColorHex);

// L755: brwConfiguracionLiquidacionEmpresa.aspx
public record UpsertCompanySettlementRuleLegacyRequest(
    int CompanyId,
    string RuleCode,
    string RuleName,
    string? RuleCategory,
    bool IsActive,
    string User);

public record ToggleCompanySettlementRuleStatusLegacyRequest(
    int CompanyId,
    int RuleId,
    bool IsActive,
    string? Reason,
    string User);

public record CompanySettlementRuleActivationLegacyDto(
    int Id,
    int CompanyId,
    string RuleCode,
    string RuleName,
    string RuleCategory,
    bool IsActive,
    string? LastModifiedReason);

// L756: brwConfiguracionNominaEmpresa.aspx
public record UpsertCompanyPayrollConfigSettingLegacyRequest(
    int CompanyId,
    string ConfigType,
    string ItemCode,
    string ItemName,
    bool IsEnabled,
    int DisplayOrder,
    string User);

public record ToggleCompanyPayrollConfigSettingLegacyRequest(
    int CompanyId,
    int SettingId,
    bool IsEnabled,
    string User);

public record CompanyPayrollConfigSettingLegacyDto(
    int Id,
    int CompanyId,
    string ConfigType,
    string ItemCode,
    string ItemName,
    bool IsEnabled,
    int DisplayOrder);

// L757: brwConfiguracionPlantillaOrdenMtto.aspx
public record AssignMaintenanceOrderPdfTemplateLegacyRequest(
    int CompanyId,
    int OrderTypeId,
    string OrderTypeName,
    int TemplateId,
    string TemplateType,
    string TemplateCode,
    string User);

public record MaintenanceOrderPdfTemplateLinkLegacyDto(
    int Id,
    int CompanyId,
    int OrderTypeId,
    string OrderTypeName,
    int TemplateId,
    string TemplateType,
    string TemplateCode,
    string OriginModule,
    string Status);
