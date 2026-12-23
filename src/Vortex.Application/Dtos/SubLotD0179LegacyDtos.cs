using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcNominaReciboPtu.aspx & abcNominaReciboEditarPTU.aspx ───

public record PayrollPtuPeriodSummaryLegacyDto(
    int Id,
    int IdPeriodo,
    int FiscalYear,
    decimal RentaNetaPTU,
    decimal PorcentajeParticipacionPTU,
    decimal MontoParticipacion,
    decimal TotalRemuneracionPagada,
    decimal TotalDiasTrabajados,
    decimal FactorIngresos,
    decimal FactorDias,
    bool IsAutorizado,
    string Observaciones,
    int CompanyId);

public record SavePayrollPtuPeriodSummaryLegacyRequest(
    int IdPeriodo,
    int FiscalYear,
    decimal RentaNetaPTU,
    decimal PorcentajeParticipacionPTU,
    decimal TotalRemuneracionPagada,
    decimal TotalDiasTrabajados,
    string? Observaciones = null,
    int CompanyId = 0,
    string User = "");

public record PayrollPtuWorkerInputRequest(
    int IdTrabajador,
    string Trabajador,
    string TrabajadorRfc,
    string Nss,
    string Contrato,
    string? NoNomina,
    int IdNomina,
    int IdCategoria,
    int IdBase,
    decimal DiasTrabajadosAnio,
    decimal RemuneracionAnualDevengada,
    decimal TopeTresMesesSalario = 0m,
    decimal TopePromedioTresAnios = 0m,
    decimal IsrRetenido = 0m,
    decimal OtrasDeducciones = 0m,
    decimal Sdi = 0m,
    decimal SalarioBaseCotApar = 0m);

public record GeneratePayrollPtuReceiptsLegacyRequest(
    int IdPeriodo,
    string? NoNomina,
    IReadOnlyList<PayrollPtuWorkerInputRequest> Workers,
    int CompanyId = 0,
    string User = "");

public record PayrollAbsenceTypeOptionDto(
    int Id,
    string Codigo,
    string Nombre,
    bool ConGoceSueldo);

// ─── abcNominaReciboOpeBitacora.aspx & abcNominaReciboOpeLiq.aspx ───

public record PayrollOperatingBaseOptionDto(
    int Id,
    string Code,
    string Name);

public record PayrollOperativeLogbookSourceDto(
    int Id,
    int IdPeriodo,
    string NoNomina,
    int IdTrabajador,
    string Trabajador,
    string TrabajadorRfc,
    string LogbookFolio,
    int TotalViajes,
    decimal KilometrosRecorridos,
    decimal SueldoBaseImporte,
    decimal ComisionViajeImporte,
    decimal BonosBitacoraImporte,
    decimal DeduccionIsrImporte,
    bool IsIntegrated,
    int CompanyId);

public record SavePayrollOperativeLogbookSourceRequest(
    int IdPeriodo,
    string? NoNomina,
    int IdTrabajador,
    string Trabajador,
    string TrabajadorRfc,
    string Nss,
    string Contrato,
    int IdNomina,
    int IdCategoria,
    int IdBase,
    string LogbookFolio,
    int TotalViajes,
    decimal KilometrosRecorridos,
    decimal SueldoBaseImporte,
    decimal ComisionViajeImporte,
    decimal BonosBitacoraImporte,
    decimal DeduccionIsrImporte,
    int CompanyId = 0,
    string User = "");

public record PayrollOperativeLiquidationSourceDto(
    int Id,
    int IdPeriodo,
    string NoNomina,
    int IdTrabajador,
    string Trabajador,
    string TrabajadorRfc,
    string LiquidationFolio,
    decimal FleteBrutoImporte,
    decimal ComisionOperadorImporte,
    decimal GastosComprobadosImporte,
    decimal AnticiposDeduccionImporte,
    decimal DeduccionIsrImporte,
    bool IsIntegrated,
    int CompanyId);

public record SavePayrollOperativeLiquidationSourceRequest(
    int IdPeriodo,
    string? NoNomina,
    int IdTrabajador,
    string Trabajador,
    string TrabajadorRfc,
    string Nss,
    string Contrato,
    int IdNomina,
    int IdCategoria,
    int IdBase,
    string LiquidationFolio,
    decimal FleteBrutoImporte,
    decimal ComisionOperadorImporte,
    decimal GastosComprobadosImporte,
    decimal AnticiposDeduccionImporte,
    decimal DeduccionIsrImporte,
    int CompanyId = 0,
    string User = "");

public record IntegrateOperativePayrollLegacyRequest(
    int IdPeriodo,
    string? NoNomina,
    int CompanyId = 0,
    string User = "");

public record LegacyProcedureMessageResultDto(
    bool FatalError,
    int StatusCode,
    string Message,
    int GeneratedCount,
    IReadOnlyList<PayrollLegacyReceiptSummaryDto> Receipts);

// ─── abcNominaReciboExtraordinario.aspx & abcNominaReciboPensionAlimenticia.aspx ───

public record RegenerateExtraordinaryReceiptsLegacyRequest(
    int IdPeriodo,
    string? NoNomina,
    IReadOnlyList<PayrollReceiptGenerationWorkerInput>? Workers = null,
    decimal AjustePercepcionExtra = 0m,
    decimal AjusteDeduccionExtra = 0m,
    int CompanyId = 0,
    string User = "");

public record PayrollAlimonyWorkerInputRequest(
    int IdTrabajador,
    string Trabajador,
    string TrabajadorRfc,
    string Nss,
    string Contrato,
    string? NoNomina,
    int IdNomina,
    int IdCategoria,
    int IdBase,
    decimal PercepcionBaseImporte,
    decimal PorcentajePension,
    decimal MontoFijoPension = 0m,
    decimal Sdi = 0m,
    decimal SalarioBaseCotApar = 0m);

public record GenerateAlimonyReceiptsLegacyRequest(
    int IdPeriodo,
    string? NoNomina,
    IReadOnlyList<PayrollAlimonyWorkerInputRequest>? Workers = null,
    int CompanyId = 0,
    string User = "");
