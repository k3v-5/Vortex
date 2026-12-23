using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FiscalAudit.DTOs;

public record StageImssConfrontaWorkerRowDto(
    string EmployeeNumber,
    string SocialSecurityNumber,
    string EmployeeFullName,
    string Curp,
    decimal ErpValue,
    decimal ImssValue,
    bool HasWorkerError,
    string? ErrorMessage
);

public record StageImssConfrontaExcelRequest(
    string? Token,
    int FiscalYear,
    int PeriodNumber,
    string PeriodKind,
    int LayoutType,
    string SourceFileName,
    List<StageImssConfrontaWorkerRowDto> Rows,
    string? UploadedBy
);

public record StagedImssConfrontaPreviewDto(
    int BatchId,
    string Token,
    string Status,
    int TotalRows,
    int ValidRowsCount,
    int ErroneousRowsCount,
    IReadOnlyList<ImssConfrontaDiscrepancyDto> ValidRows,
    IReadOnlyList<ImssConfrontaDiscrepancyDto> ErroneousRows
);

public record ConfirmStagedImssConfrontaResultDto(
    int BatchId,
    string Token,
    int ConfirmedCount,
    string Message
);

public record ExecuteGenericLayoutUploadRequest(
    int? LayoutId,
    string? LayoutName,
    string? LayoutCategory,
    int QueryFormat,
    List<List<string?>> Rows,
    string? UploadedBy
);

public record GenericLayoutUploadResultDto(
    int LayoutId,
    string LayoutName,
    int AcceptedRowsCount,
    int ErrorRowsCount,
    IReadOnlyList<string> ValidationErrors,
    string Message
);


public record CatalogLayoutDownloadItemDto(
    int Id,
    string Name,
    string SampleDownloadPath,
    string StoredProcedureKey,
    bool IsActive
);

public record ExecuteCatalogLayoutRequest(
    int? LayoutId,
    string? StoredProcedureKey,
    string? LayoutName,
    List<List<string?>> Rows,
    string? UploadedBy
);

public record CatalogLayoutExecutionResultDto(
    int StatusCode,
    string Message,
    string? Error,
    int ImportedCount
);
