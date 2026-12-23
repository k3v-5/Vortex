using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Treasury.Dtos;

public sealed record AccountTransferItemWave03Dto(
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
    string Status);

public sealed record AccountTransfersReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<AccountTransferItemWave03Dto> Items);

public sealed record CancelAccountTransferWave03Response(
    int MovementId,
    string Folio,
    string Status,
    string Message);

public sealed record InvoiceLitigationBalanceItemWave03Dto(
    int InvoiceId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    DateTime IssuedAtUtc,
    decimal TotalAmount,
    decimal CollectedAmount,
    decimal OutstandingBalance,
    string Status);

public sealed record InvoiceLitigationBalancesReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalInvoiced,
    decimal TotalCollected,
    decimal TotalOutstanding,
    IReadOnlyList<InvoiceLitigationBalanceItemWave03Dto> Items);
