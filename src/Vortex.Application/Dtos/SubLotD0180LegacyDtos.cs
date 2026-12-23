using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcNominaReciboUSA.aspx (L362) ───

public sealed record GenerateUsaReceiptsLegacyRequest(
    DateTime? FechaFin,
    string? NoNomina,
    IReadOnlyList<PayrollReceiptGenerationWorkerInput> Workers,
    int IdPeriodo = 0,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaSalarioMinimo.aspx (L363) ───

public sealed record PayrollMinimumWageZoneLegacyDto(
    int Id,
    DateTime FechaInicio,
    decimal ZonaA,
    decimal ZonaB,
    decimal ZonaC,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollMinimumWageZoneLegacyRequest(
    int Id,
    DateTime FechaInicio,
    decimal ZonaA,
    decimal ZonaB,
    decimal ZonaC,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaSBCIMSSCANACAR.aspx (L364) ───

public sealed record PayrollCanacarImssFactorLegacyDto(
    int Id,
    string CategoriaConductor,
    decimal FactorCotizacion,
    decimal Uma,
    DateTime FechaInicioVigencia,
    decimal SbcCalculado,
    bool IsActive,
    int CompanyId);

public sealed record SavePayrollCanacarImssFactorLegacyRequest(
    int Id,
    string CategoriaConductor,
    decimal FactorCotizacion,
    decimal Uma,
    DateTime FechaInicioVigencia,
    bool IsActive = true,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaTablaAntiguedad.aspx (L365) ───

public sealed record PayrollSeniorityTableRowLegacyDto(
    int Id,
    int AntiguedadAnios,
    int DiasVacaciones,
    decimal PorcentajePrimaVacacional,
    int DiasAguinaldo,
    decimal IntegrationFactor,
    DateTime FechaInicioVigencia,
    DateTime? FechaFinVigencia,
    string UserMod,
    DateTime FechaMod,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollSeniorityTableRowLegacyRequest(
    int Id,
    int AntiguedadAnios,
    int DiasVacaciones,
    decimal PorcentajePrimaVacacional,
    int DiasAguinaldo,
    DateTime? FechaInicio,
    DateTime? FechaFin = null,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaTablaImssPatron.aspx (L366) & abcNominaTablaImssTrabajador.aspx (L367) ───

public sealed record PayrollImssFeeScheduleLegacyDto(
    int Id,
    string ContributorRole,
    DateTime Vigencia,
    decimal EgEspecieGastosMedicos1,
    decimal EgEspecieFija2,
    decimal EgEspecieMas3Smdf3,
    decimal EgPrestacionesDinero4,
    decimal InvalidezYVida5,
    decimal CesantiaYVejez6,
    decimal Guarderias7,
    decimal Retiro8,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollImssFeeScheduleLegacyRequest(
    int Id,
    DateTime Vigencia,
    decimal EgEspecieGastosMedicos1,
    decimal EgEspecieFija2,
    decimal EgEspecieMas3Smdf3,
    decimal EgPrestacionesDinero4,
    decimal InvalidezYVida5,
    decimal CesantiaYVejez6,
    decimal Guarderias7,
    decimal Retiro8,
    int CompanyId = 0,
    string User = "");
