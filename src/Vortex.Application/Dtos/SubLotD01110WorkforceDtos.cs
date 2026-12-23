using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// abcTipoTrabajador.aspx + e_PlantillaPDFSharp_RegistroConfiguracion
// =========================================================================

public record EmployeeTypeLegacyDto(
    int Id,
    int? CompanyId,
    int? LegacySystemCode,
    bool IsSystemRecord,
    string Descripcion,
    string Estatus,
    DateTime CreatedAtUtc,
    IReadOnlyList<PdfTemplateLinkLegacyDto> PlantillasRelacionadas);

public record SaveEmployeeTypeLegacyRequest(
    int Id = 0,
    int? CompanyId = null,
    string Descripcion = "",
    string Estatus = "ACTIVO",
    bool IsSystemRecord = false,
    int? LegacySystemCode = null,
    string User = "SYSTEM");

public record PdfTemplateCatalogLegacyDto(
    int Id,
    int? CompanyId,
    string Tipo,
    string Nombre,
    string? Descripcion,
    string Codigo,
    string Origen,
    string Estatus);

public record PdfTemplateLinkLegacyDto(
    int Id,
    int CompanyId,
    int IdPlantilla,
    string Tipo,
    string Codigo,
    string Origen,
    int IdOrigen,
    string TablaOrigen,
    string Estatus);

public record SavePdfTemplateLinkRequest(
    int CompanyId,
    int TemplateId,
    int OriginRecordId,
    string OriginModule = "TIPO TRABAJADOR",
    string OriginTableName = "e_TipoTrabajador",
    string User = "SYSTEM");

// =========================================================================
// abcTrabajadoreExterno.aspx
// =========================================================================

public record ExternalWorkerLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Empresa,
    bool HasAccessKey,
    bool RecibirMaterial,
    bool AccesoTaller,
    string Estatus,
    DateTime CreatedAtUtc);

public record SaveExternalWorkerLegacyRequest(
    int Id = 0,
    int CompanyId = 0,
    string Nombre = "",
    string Empresa = "",
    string? Clave = null,
    bool RecibirMaterial = false,
    bool AccesoTaller = false,
    string User = "SYSTEM");

// =========================================================================
// abcTrabajadores.aspx (Perfil Extendido & Sub-Tabs)
// =========================================================================

public record EmployeeExtendedLegacyProfileDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string EmploymentStatus,
    int? SubWorkerTypeId,
    int? CanacarPositionId,
    int? OperatorTripCostCategoryId,
    int? FleetOwnerId,
    int? WorkAreaId,
    int? BusinessLineId,
    int? AssociatedPayrollId,
    decimal WeeklyGuaranteedWage,
    decimal NfWeeklySalary,
    bool IsNominaNf,
    bool UseInverseWeeklySalaryCalc,
    bool ExcludeFromImssIsrSettlement,
    bool PayPerKilometer,
    bool PayCash,
    int SettlementDays,
    decimal LoadedPrimaryMileRate,
    decimal EmptyPrimaryMileRate,
    decimal LoadedTeamMileRate,
    decimal EmptyTeamMileRate,
    string SalaryCurrency,
    string SdiCurrency,
    int ImssWorkerType,
    int ImssSalaryType,
    bool ManualSbcEntry,
    string SbcType,
    string TransportFigureCode,
    decimal SavingsBoxPercentage,
    string? CardNumberMasked,
    string? CardLast4,
    decimal UnionFee,
    bool IsRehireable,
    DateTime? VacationSeniorityDate,
    bool UseIndependentSeniorityTable,
    int IndependentYearEndBonusDays,
    int IndependentVacationBonusPercentage,
    int SeniorityYears,
    int SeniorityRemainderDays,
    string SeniorityLabel,
    bool HasPhoto,
    bool HasPersonalPhoto,
    bool HasIdentificationPdf,
    bool HasLicensePhoto,
    bool HasLicensePdf,
    string Status);

public record SaveEmployeeExtendedLegacyProfileRequest(
    int CompanyId,
    int EmployeeId,
    int? SubWorkerTypeId = null,
    int? CanacarPositionId = null,
    int? OperatorTripCostCategoryId = null,
    int? FleetOwnerId = null,
    int? WorkAreaId = null,
    int? BusinessLineId = null,
    int? AssociatedPayrollId = null,
    decimal WeeklyGuaranteedWage = 0m,
    decimal NfWeeklySalary = 0m,
    bool IsNominaNf = false,
    bool UseInverseWeeklySalaryCalc = false,
    bool ExcludeFromImssIsrSettlement = false,
    bool PayPerKilometer = false,
    bool PayCash = false,
    int SettlementDays = 0,
    decimal LoadedPrimaryMileRate = 0m,
    decimal EmptyPrimaryMileRate = 0m,
    decimal LoadedTeamMileRate = 0m,
    decimal EmptyTeamMileRate = 0m,
    string SalaryCurrency = "MXN",
    string SdiCurrency = "MXN",
    int ImssWorkerType = 1,
    int ImssSalaryType = 0,
    bool ManualSbcEntry = false,
    string SbcType = "FIJO",
    string TransportFigureCode = "01",
    decimal SavingsBoxPercentage = 0m,
    string? CardNumber = null,
    decimal UnionFee = 0m,
    bool IsRehireable = true,
    DateTime? VacationSeniorityDate = null,
    bool UseIndependentSeniorityTable = false,
    string? IndependentYearEndBonusDaysText = null,
    string? IndependentVacationBonusPercentageText = null,
    string? IdentificationPdfName = null,
    string? LicensePdfName = null,
    string User = "SYSTEM");

public record EmployeeStatusChangeLegacyRequest(
    int CompanyId,
    int EmployeeId,
    string NewStatus,
    string? SubStatus = null,
    DateTime? EffectiveDateUtc = null,
    bool IsRehireable = true,
    string? Reason = null,
    string User = "SYSTEM");

public record SaveEmployeeBankAccountStrictRequest(
    int CompanyId,
    int EmployeeId,
    string BankCode,
    string BankName,
    string? BranchCode,
    string AccountNumber,
    string ClabeInterbancaria,
    bool IsPrimary = true,
    string User = "SYSTEM");

public record EmployeePhoneContactLegacyDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    int RelationshipId,
    string RelationshipName,
    int PhoneTypeId,
    string PhoneTypeName,
    string PhoneNumber,
    int ClassificationId,
    string ClassificationName,
    string? Comments,
    string Status);

public record SaveEmployeePhoneContactRequest(
    int CompanyId,
    int EmployeeId,
    int RelationshipId,
    string RelationshipName,
    int PhoneTypeId,
    string PhoneTypeName,
    string PhoneNumber,
    int ClassificationId = 0,
    string ClassificationName = "",
    string? Comments = null,
    string User = "SYSTEM");

public record EmployeeAccountingAccountLinkDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    int AccountingAccountId,
    string AccountCode,
    string AccountName,
    string AccountType,
    string Status);

public record SaveEmployeeAccountingAccountLinkRequest(
    int CompanyId,
    int EmployeeId,
    int AccountingAccountId,
    string AccountCode,
    string AccountName,
    string AccountType,
    string User = "SYSTEM");

public record EmployeeInfonavitScheduleLegacyDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string RetentionType,
    decimal RetentionValue,
    decimal UmaUmiValue,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal ComputedPeriodAmount,
    string GenerationMode,
    string Status);

public record AddEmployeeInfonavitScheduleRequest(
    int CompanyId,
    int EmployeeId,
    string RetentionType,
    decimal RetentionValue,
    decimal UmaUmiValue,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string GenerationMode = "AUTOMATIC",
    string User = "SYSTEM");

public record EmployeeDocumentAttachmentLegacyDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    int AttachmentTypeId,
    string DocumentName,
    string FileToken,
    DateTime? ExpirationDateUtc,
    string Status);

public record SaveEmployeeDocumentAttachmentRequest(
    int CompanyId,
    int EmployeeId,
    int AttachmentTypeId,
    string DocumentName,
    string? FileToken = null,
    DateTime? ExpirationDateUtc = null,
    string User = "SYSTEM");
