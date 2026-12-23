using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.GeneralLedger.Dtos;

public record AccountMovementLineWave04Dto(
    int JournalEntryItemId,
    int JournalEntryId,
    string Folio,
    DateTime EntryDateUtc,
    int FiscalYear,
    int FiscalMonth,
    string AccountCode,
    string AccountName,
    string? CostCenterCode,
    decimal Debit,
    decimal Credit,
    string LineConcept);

public record AccountMovementsBrowserWave04ResponseDto(
    int TotalCount,
    decimal TotalDebits,
    decimal TotalCredits,
    IReadOnlyList<AccountMovementLineWave04Dto> Items);

public record TransferAccountMovementsWave04Request(
    IReadOnlyList<int> JournalEntryItemIds,
    string TargetAccountCode,
    string TargetAccountName,
    DateTime? ReferenceDateUtc = null);

public record TransferAccountMovementsResultWave04Dto(
    int UpdatedLinesCount,
    string TargetAccountCode,
    string Message);
