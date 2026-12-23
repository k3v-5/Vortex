using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record CartaPorteManageWave15Request(
    int CompanyId,
    int ComprobanteId,
    string ActionType,
    string? CancellationReason = null,
    string? FolioOverride = null);

public record CartaPorteManageResultWave15Dto(
    int ComprobanteId,
    string Folio,
    string Status,
    string DownloadFormat,
    string Message);

public record ChartAccountManageWave15Request(
    int CompanyId,
    int? AccountId,
    string ActionType,
    string AccountNumber,
    string AccountName,
    string Nature,
    bool IsAffectable);

public record PettyCashVoucherAttachWave15Request(
    int CompanyId,
    int TransactionId,
    string FileName,
    string? DocumentFolio = null,
    bool CloseCheck = false,
    string? Comments = null);

public record ViaticoVoucherAttachWave15Request(
    int CompanyId,
    int TravelExpenseAdvanceId,
    string ConceptCode,
    string DocumentFolio,
    decimal SubtotalAmount,
    decimal VatPercentage);

public record CompanyPortalConfigWave15Request(
    int CompanyId,
    string ActionType,
    string ProfileOrUser,
    string? ConfigPayload = null,
    string? NewPasswordSample = null);

public record WorkshopAppointmentsDashboardWave15Dto(
    int OpenAppointmentsCount,
    int OpenIncidentsCount,
    IReadOnlyList<string> RecentFolios);

public record YardPortalSummaryWave15Dto(
    int TotalUnits,
    int ActiveUnits,
    int InYardMovements);
