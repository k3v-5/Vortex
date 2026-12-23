using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// 1. abcPalabrasClaveGastosComprobadosAutomaticos.aspx
public record AutoKeywordRuleLegacyDto(
    Guid Id,
    int CompanyId,
    string Tipo,
    string PalabraClave,
    string TargetAccountingAccount,
    decimal MaxAutoApproveAmountMxn,
    int PriorityOrder,
    bool IsActive,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveAutoKeywordRuleLegacyRequest(
    int CompanyId,
    Guid? Id,
    string Tipo,
    string PalabraClave,
    string? TargetAccountingAccount = "5100-99-001",
    decimal? MaxAutoApproveAmountMxn = null,
    int? PriorityOrder = null,
    bool IsActive = true,
    string? User = "SYSTEM"
);

// 2. abcPapeleriaPendienteLiquidar.aspx
public record PendingPaperworkTripLegacyDto(
    int Id,
    int CompanyId,
    int OperatorTripSettlementId,
    string SettlementFolio,
    string Viaje,
    string Origen,
    string Destino,
    decimal Subtotal,
    string Liberado,
    string MissingDocumentCode,
    string HoldReason,
    int WeekNumber,
    DateTime SettlementDateUtc
);

public record PendingPaperworkGroupLegacyDto(
    string Operador,
    string Unidad,
    decimal Importe,
    int Total,
    IReadOnlyList<PendingPaperworkTripLegacyDto> Rows
);

public record PendingPaperworkBoardLegacyDto(
    int CompanyId,
    int WeekNumber,
    decimal GrandTotalImporte,
    int GrandTotalDocumentos,
    IReadOnlyList<PendingPaperworkGroupLegacyDto> Groups
);

public record SavePendingPaperworkHoldLegacyRequest(
    int CompanyId,
    int? Id,
    int? OperatorTripSettlementId,
    string? SettlementFolio,
    string TripFolio,
    string MissingDocumentCode,
    string HoldReason,
    decimal WithheldAmount,
    bool Liberado,
    string? ReleaseNotes = null,
    string? User = "SYSTEM"
);

// 3. abcpaquetesistema.aspx
public record SystemPackageLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string TripFolio,
    string AssignmentOrderFolio,
    int ClientId,
    string ClientName,
    string Origin,
    string Destination,
    string DriverName,
    string TractorNumber,
    string Status,
    int TotalRequiredDocuments,
    int UploadedDocumentsCount,
    int ValidatedDocumentsCount,
    string? Notes,
    string LegacyShellNote
);

public record SaveSystemPackageLegacyRequest(
    int CompanyId,
    int? Id,
    string TripFolio,
    string AssignmentOrderFolio,
    int ClientId,
    string ClientName,
    string Origin,
    string Destination,
    string DriverName,
    string TractorNumber,
    string? Notes = null,
    string? User = "SYSTEM"
);

// 4. abcParametroEmpresa.aspx
public record CompanyDepartmentContactLegacyDto(
    string ContactRole,
    string ContactName,
    string Email1,
    string Email2,
    string Phone1,
    string Phone2,
    string Nextel
);

public record CompanyParametersLegacyDto(
    int CompanyId,
    string BusinessName,
    string TradeName,
    string Rfc,
    string CompanyCode,
    bool IsActive,
    string LegalRepresentative,
    string FiscalStreet,
    string ExteriorNumber,
    string InteriorNumber,
    string Colony,
    string Municipality,
    string State,
    string Country,
    string PostalCode,
    string TaxRegime,
    string PrimaryPhone,
    string PrimaryEmail,
    string WebsiteUrl,
    string BackupEmail,
    string Slogan,
    string SettlementPolicyNote,
    bool EnableNotifications,
    string NotificationContact1,
    string NotificationContact2,
    string NotificationContact3,
    bool StampOnePesoMode,
    decimal TaxPercentage,
    string InternalAccountCode,
    bool IsSuspended,
    string DefaultCurrency,
    bool HasCsdInstalled,
    string? CertificateNumber,
    DateTime? CertificateExpirationDateUtc,
    IReadOnlyList<CompanyDepartmentContactLegacyDto> DepartmentContacts
);

public record SaveCompanyParametersLegacyRequest(
    int CompanyId,
    string BusinessName,
    string TradeName,
    string Rfc,
    string LegalRepresentative,
    string FiscalStreet,
    string ExteriorNumber,
    string InteriorNumber,
    string Colony,
    string Municipality,
    string State,
    string Country,
    string PostalCode,
    string TaxRegime,
    string PrimaryPhone,
    string PrimaryEmail,
    string WebsiteUrl,
    string BackupEmail,
    string Slogan,
    string SettlementPolicyNote,
    bool EnableNotifications,
    string NotificationContact1,
    string NotificationContact2,
    string NotificationContact3,
    bool StampOnePesoMode,
    decimal TaxPercentage,
    string InternalAccountCode,
    bool IsSuspended,
    string DefaultCurrency,
    IReadOnlyList<CompanyDepartmentContactLegacyDto> DepartmentContacts,
    string? User = "SYSTEM"
);

public record ValidateCompanyCertificateLegacyRequest(
    int CompanyId,
    string CerFileName,
    string CerBase64,
    string KeyFileName,
    string KeyBase64,
    string? KeyPassword = null,
    string? User = "SYSTEM"
);

public record CompanyCertificateValidationLegacyDto(
    int CompanyId,
    string SerialNumber,
    string SubjectName,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    bool IsValid,
    string Message
);

// 5. abcparametrosbase.aspx
public record OperatingBaseParameterLegacyDto(
    int Id,
    int CompanyId,
    int BaseId,
    string ParameterKey,
    string ParameterName,
    string ParameterValue,
    string DataType,
    string Description,
    string LegacyShellNote
);

public record SaveOperatingBaseParameterLegacyRequest(
    int CompanyId,
    int? Id,
    int BaseId,
    string ParameterKey,
    string ParameterName,
    string ParameterValue,
    string? DataType = "STRING",
    string? Description = null,
    string? User = "SYSTEM"
);

// 6. abcParametrosContablesEmpresa.aspx
public record AccountingParameterLegacyDto(
    int Id,
    int CompanyId,
    string Grouping,
    string ParameterKey,
    string? PossibleValues,
    bool CaptureValueAllowed,
    bool ManualCaptureAllowed,
    string ParameterValue,
    bool RequiresAccountCode,
    int? AccountId,
    string? AccountCode,
    string? AccountName,
    string? Description,
    string Status,
    DateTime? UpdatedAtUtc
);

public record SaveAccountingParameterLegacyRequest(
    int CompanyId,
    int? Id,
    string Grouping,
    string ParameterKey,
    string? PossibleValues,
    bool CaptureValueAllowed,
    bool ManualCaptureAllowed,
    string ParameterValue,
    bool RequiresAccountCode,
    int? AccountId,
    string? AccountCode,
    string? AccountName,
    string? Description,
    string Status = "ACTIVO",
    string? User = "SYSTEM"
);
