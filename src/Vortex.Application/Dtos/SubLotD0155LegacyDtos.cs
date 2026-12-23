using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SaveExpenseConceptB1PolicyRequest(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    bool RequiresTrip,
    bool RequiresPromissoryNotes,
    bool IsSalaryAdvance,
    decimal? MaxAdvanceLimitMxn,
    int? MaxRepetitionsPerTrip,
    string User = "SYSTEM");

public record ExpenseConceptB1PolicyDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    bool RequiresTrip,
    bool RequiresPromissoryNotes,
    bool IsSalaryAdvance,
    decimal? MaxAdvanceLimitMxn,
    int? MaxRepetitionsPerTrip,
    bool IsActive);

public record SaveExpenseComplementB1LegacyRequest(
    int Id,
    int CompanyId,
    int ConceptB1PolicyId,
    string CurrencyCode,
    int OperatorId,
    string OperatorName,
    int PaymentMethodId,
    string PaymentMethodName,
    bool PaymentMethodRequiresEvidence,
    int? TripId,
    string? BitacoraFolio,
    decimal AmountMxn,
    decimal AmountCurrency,
    decimal ExchangeRate,
    string Observations,
    string? PromissoryNoteInfo,
    string? EvidenceReference,
    bool CargoOperador = false,
    bool SinDeposito = false,
    bool EsperaRefacciones = false,
    bool Transferencia = false,
    int CantidadLlantas = 0,
    bool GastoTransfer = false,
    bool GastoCarretera = false,
    int RrpCount = 0,
    string Status = "PENDIENTE",
    string User = "SYSTEM");

public record ExpenseComplementB1LegacyDto(
    int Id,
    int CompanyId,
    int ConceptB1PolicyId,
    string ConceptName,
    string CurrencyCode,
    int OperatorId,
    string OperatorName,
    int PaymentMethodId,
    string PaymentMethodName,
    int? TripId,
    string? BitacoraFolio,
    decimal AmountMxn,
    decimal AmountCurrency,
    decimal ExchangeRate,
    string Observations,
    string? PromissoryNoteInfo,
    string? EvidenceReference,
    bool CargoOperador,
    bool SinDeposito,
    bool EsperaRefacciones,
    bool Transferencia,
    int CantidadLlantas,
    bool GastoTransfer,
    bool GastoCarretera,
    string Status);

public record ExpenseComplementB1SummaryLegacyDto(
    decimal TotalPagado,
    decimal TotalPendiente,
    decimal TotalAutorizado,
    decimal TotalEliminado,
    decimal TotalSueldo,
    decimal TotalDeducciones,
    decimal TotalNeto,
    IReadOnlyList<ExpenseComplementB1LegacyDto> Items);

public record ExpenseComplementMassUploadRowInput(
    int OperatorId,
    string OperatorName,
    int? TripId,
    string? BitacoraFolio,
    decimal AmountMxn,
    DateTime? ExpenseDateUtc,
    string PaymentMethodName,
    string? Observations);

public record UploadExpenseComplementsMassLegacyRequest(
    int CompanyId,
    int ConceptId,
    string ConceptName,
    string? FileName,
    long FileSizeBytes,
    IReadOnlyList<ExpenseComplementMassUploadRowInput>? Rows,
    string User = "SYSTEM");

public record ExpenseComplementMassUploadItemDto(
    int Id,
    int CompanyId,
    string BatchToken,
    int ConceptId,
    string ConceptName,
    int OperatorId,
    string OperatorName,
    int? TripId,
    string? BitacoraFolio,
    decimal AmountMxn,
    DateTime ExpenseDateUtc,
    string PaymentMethodName,
    string? Observations,
    string Status);

public record UploadExpenseComplementsMassLegacyResultDto(
    string Message,
    string BatchToken,
    int InsertedCount,
    IReadOnlyList<string> Errors,
    IReadOnlyList<ExpenseComplementMassUploadItemDto> Items);

public record SaveYardExpenseComplementLegacyRequest(
    int Id,
    int CompanyId,
    int YardExpenseConceptId,
    string ConceptName,
    int OperatorId,
    string OperatorName,
    int TeamId,
    decimal AmountMxn,
    decimal MaxAllowedAmountMxn,
    string Observations,
    string? EvidenceReference,
    bool RequiresArticulatedTeam = true,
    string User = "SYSTEM");

public record YardExpenseComplementLegacyDto(
    int Id,
    int CompanyId,
    int YardExpenseConceptId,
    string ConceptName,
    int OperatorId,
    string OperatorName,
    int TeamId,
    decimal AmountMxn,
    decimal MaxAllowedAmountMxn,
    string Observations,
    string? EvidenceReference,
    bool IsLiquidated,
    string Status);

public record YardExpenseComplementsSummaryLegacyDto(
    decimal TotalPagado,
    decimal TotalPendiente,
    decimal TotalAutorizado,
    decimal TotalEliminado,
    IReadOnlyList<YardExpenseComplementLegacyDto> Items);

public record ExtraordinaryExpenseMassRowInput(
    int OperatorId,
    string OperatorName,
    decimal AmountMxn,
    DateTime? ExpenseDateUtc,
    string? Observations);

public record UploadExtraordinaryExpensesMassLegacyRequest(
    int CompanyId,
    int ConceptId,
    string ConceptName,
    string ExpenseType,
    string? FileName,
    bool GenerateReceipt,
    string? BatchLabel,
    IReadOnlyList<ExtraordinaryExpenseMassRowInput>? Rows,
    string User = "SYSTEM");

public record ExtraordinaryExpenseMassItemDto(
    int Id,
    int CompanyId,
    string BatchToken,
    int ConceptId,
    string ConceptName,
    string ExpenseType,
    int OperatorId,
    string OperatorName,
    decimal AmountMxn,
    DateTime ExpenseDateUtc,
    string? Observations,
    bool GenerateReceipt,
    string? BatchLabel,
    string Status);

public record UploadExtraordinaryExpensesMassLegacyResultDto(
    string Message,
    string BatchToken,
    int InsertedCount,
    IReadOnlyList<ExtraordinaryExpenseMassItemDto> Items);

public record SaveSettlementExpenseConceptLegacyRequest(
    int Id,
    int CompanyId,
    string Code,
    string Concept,
    string? AccountingAccount,
    string? AccountingConcept,
    string PerceptionFlag = "NO",
    string User = "SYSTEM");

public record SettlementExpenseConceptLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Concept,
    string? AccountingAccount,
    string? AccountingConcept,
    string PerceptionFlag,
    bool IsPerception,
    bool IsActive);
