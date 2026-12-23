using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.SavingsAndLoans.DTOs;

public record OperatorPromissoryNoteLegacyDto(
    int Id,
    int NoPagare,
    string Tipo,
    DateTime Vencimiento,
    decimal Importe,
    decimal Saldo,
    string Estatus,
    DateTime? FechaCobro,
    int? FolioCobro
);

public record OperatorLoanAgreementLegacyDto(
    int Id,
    int CompanyId,
    int FolioConvenio,
    int ConceptoId,
    string ConceptoNombre,
    DateTime Fecha,
    decimal Importe,
    decimal ImporteRespaldado,
    bool RelacionadoBitacora,
    int? Bitacora,
    int? IdUnidad,
    string NoEconomico,
    int IdOperador,
    string OperadorNombre,
    int NoPagares,
    string Frecuencia,
    DateTime FechaInicio,
    string Comentarios,
    bool EsMontoxPagare,
    decimal MontoPagare,
    decimal MontoDescuento,
    bool IsAuthorized,
    string? AuthorizedBy,
    bool SuspendCobro,
    string? SuspensionComment,
    string Estatus,
    int? SettlementId,
    int? DepositReceiptId,
    List<OperatorPromissoryNoteLegacyDto> Pagares,
    string Message = ""
);

public record CalculatePromissoryNotesRequest(
    decimal ImporteTotal,
    decimal ImportePagado,
    int NoPagares,
    decimal MontoPagare,
    bool EsMontoxPagare,
    string Frecuencia = "SEMANAL",
    DateTime? FechaInicio = null
);

public record CalculatedPromissoryNoteScheduleDto(
    int ComputedNoPagares,
    decimal ComputedMontoPagare,
    decimal PendingBalance,
    List<OperatorPromissoryNoteLegacyDto> Schedule
);

public record SaveOperatorLoanAgreementLegacyRequest(
    int Id,
    int ConceptoId,
    string ConceptoNombre,
    DateTime Fecha,
    decimal Importe,
    decimal ImporteRespaldado,
    bool RelacionadoBitacora,
    int? Bitacora,
    int? IdUnidad,
    string? NoEconomico,
    int IdOperador,
    string OperadorNombre,
    bool IsOperatorTerminated,
    bool HasWorkerAccountsConfigured,
    int NoPagares,
    string Frecuencia,
    DateTime FechaInicio,
    string? Comentarios,
    bool EsMontoxPagare,
    decimal MontoPagare,
    decimal MontoDescuento,
    int? DepositReceiptId = null,
    decimal? DepositAmount = null,
    int? DepositOperatorId = null,
    bool DepositAlreadyInAgreement = false,
    bool DepositHasSettledExpenses = false,
    int? ExistingSettlementId = null,
    int? ExpenseToAccountId = null,
    string? EvidenceFileName = null,
    string? User = null,
    int? CompanyId = null
);

public record SuspendOrReactivateOperatorAgreementRequest(
    int Id,
    bool Suspend,
    string Comment,
    string? User = null,
    int? CompanyId = null
);

public record DeleteOperatorLoanAgreementLegacyRequest(
    int Id,
    string? Reason = null,
    string? User = null,
    int? CompanyId = null
);
