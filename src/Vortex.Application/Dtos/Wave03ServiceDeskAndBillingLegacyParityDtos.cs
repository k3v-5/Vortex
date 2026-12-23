using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record ServiceDeskTrackingItemWave03Dto(
    int TicketId,
    string TicketFolio,
    string Title,
    string TicketType,
    string Priority,
    string Status,
    string RequesterUserName,
    string RequesterDepartment,
    string SystemModuleCategory,
    string? AssignedEngineerUserName,
    DateTime ReportedAtUtc);

public sealed record ServiceDeskTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<ServiceDeskTrackingItemWave03Dto> Items);

public sealed record TransitionTicketWave03Request(
    string Action,
    string? Notes = null,
    string? PerformedBy = null);

public sealed record TransitionTicketWave03Response(
    int TicketId,
    string TicketFolio,
    string Status,
    string Message);

public sealed record AutoCloseItTicketsWave03Response(
    int ClosedCount,
    string Message);

public sealed record PacStampingFollowupItemWave03Dto(
    long DocumentId,
    string Serie,
    string Folio,
    string TipoComprobante,
    string? UuidSat,
    string RfcReceptor,
    string RazonSocialReceptor,
    DateTime FechaEmision,
    DateTime? FechaTimbrado,
    decimal Total,
    string EstadoTimbrado,
    string? PacTimbrado);

public sealed record PacStampingFollowupReportWave03Dto(
    long CompanyId,
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<PacStampingFollowupItemWave03Dto> Items);
