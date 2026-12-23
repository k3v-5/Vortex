using System;

namespace Vortex.Application.Dtos;

// ─── abcNominaUMA.aspx (L376) ───

public sealed record PayrollUmaLegacyDto(
    int Id,
    DateTime FechaInicio,
    decimal Valor,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollUmaLegacyRequest(
    int Id,
    DateTime FechaInicio,
    decimal Valor,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaUMIInfonavit.aspx (L377) ───

public sealed record PayrollUmiInfonavitLegacyDto(
    int Id,
    DateTime FechaInicio,
    decimal Valor,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollUmiInfonavitLegacyRequest(
    int Id,
    DateTime FechaInicio,
    decimal Valor,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaTipoPeriodo.aspx (L375) ───

public sealed record PayrollPeriodTypeCatalogLegacyDto(
    int Id,
    string Nombre,
    DateTime FechaEjercicio,
    int Diasperiodo,
    int Diaspago,
    int PeriodoDeTrabajo,
    int Proporciondelos7Dias,
    int DiaDePago,
    int IdNominaPeriodicidadDePago,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollPeriodTypeCatalogLegacyRequest(
    int Id,
    string Nombre,
    DateTime FechaEjercicio,
    int Diasperiodo,
    int Diaspago,
    int PeriodoDeTrabajo,
    int Proporciondelos7Dias,
    int DiaDePago,
    int IdNominaPeriodicidadDePago,
    int CompanyId = 0,
    string User = "");
