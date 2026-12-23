using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.GeneralLedger.Dtos;

public sealed record DiotPreliminaryItemWave02Dto(
    int RecordId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string ThirdPartyType,
    string OperationType,
    decimal BasePaidAt16Vat,
    decimal BasePaidAt8VatBorder,
    decimal BasePaidAt0Vat,
    decimal ExemptAmount,
    decimal RetainedVatAmount,
    decimal TotalPaidAmount,
    bool HasInconsistency);

public sealed record DiotPreliminaryReportWave02Dto(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    int TotalCount,
    int InconsistencyCount,
    decimal TotalBase16,
    decimal TotalPaidAmount,
    IReadOnlyList<DiotPreliminaryItemWave02Dto> Items);

public sealed record ExportDiotBatchLayoutWave02Request(
    int FiscalYear,
    int FiscalMonth,
    string? TreasuryType = null,
    string? LayoutType = "DIOT",
    string? PerformedBy = null);

public sealed record ExportDiotBatchLayoutWave02Response(
    string FileName,
    int RecordCount,
    string LayoutContent,
    string Sha256Hash,
    int AuditLogId);
