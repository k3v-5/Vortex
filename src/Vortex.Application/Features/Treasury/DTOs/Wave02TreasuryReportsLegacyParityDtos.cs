using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Treasury.Dtos;

public sealed record RemittanceReportItemWave02Dto(
    int MovementId,
    int BankAccountId,
    string MovementFolio,
    string MovementType,
    string Category,
    decimal Amount,
    string Currency,
    DateTime MovementDateUtc,
    string ReferenceNumber,
    string Concept,
    string? BeneficiaryOrClientName,
    string Status);

public sealed record RemittanceReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalAmount,
    string? Message,
    IReadOnlyList<RemittanceReportItemWave02Dto> Items);

public sealed record OverdueCollectedAgingItemWave02Dto(
    int InvoiceId,
    string Folio,
    int CustomerId,
    string CustomerName,
    DateTime IssuedAtUtc,
    decimal TotalAmount,
    decimal CollectedAmount,
    decimal OutstandingBalance,
    int DaysOverdue,
    string AgingBucket,
    string Status);

public sealed record OverdueCollectedAgingReportWave02Dto(
    int CompanyId,
    DateTime CutoffDateUtc,
    int IntervalDays,
    int TotalCount,
    decimal TotalInvoiced,
    decimal TotalCollected,
    decimal TotalOutstanding,
    IReadOnlyList<OverdueCollectedAgingItemWave02Dto> Items);
