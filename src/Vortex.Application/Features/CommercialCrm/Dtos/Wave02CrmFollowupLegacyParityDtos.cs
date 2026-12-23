using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialCrm.Dtos;

public sealed record CrmFollowupItemWave02Dto(
    int ActivityId,
    int CrmCompanyAccountId,
    string AccountCode,
    string LegalName,
    string TradeName,
    string ActivityType,
    string Subject,
    string? Description,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    string ActivityStatus,
    int? ExecutiveId);

public sealed record CrmFollowupReportWave02Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<CrmFollowupItemWave02Dto> Items);
