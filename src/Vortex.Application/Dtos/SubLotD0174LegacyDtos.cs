using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcNominaBonosDescuentosIndividuales.aspx (L330) ───

public record SaveIndividualBonusDeductionLegacyRequest(
    int Id,
    int CompanyId,
    string User,
    int IdTrabajador,
    bool ByPeriod,
    int IdPeriodo,
    int IdNominaDeduccionEmpresa,
    string? ConceptoNomina,
    string? Observaciones,
    decimal Importe,
    decimal ImporteTotal,
    int Tipo,
    int? TipoOriginal,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    int? IdCuentaContable);

public record ValidateIndividualBonusAmountRequest(
    DateTime? FechaInicio,
    DateTime? FechaFin,
    decimal Importe,
    decimal ImporteTotal);

public record UpdateIndividualBonusAccountRequest(
    int CompanyId,
    string User,
    int Id,
    int Tipo,
    int IdCuentaContable);

public record IndividualBonusDeductionLegacyDto(
    int Id,
    int CompanyId,
    int IdTrabajador,
    int IdPeriodo,
    int IdNominaDeduccionEmpresa,
    string? ConceptoNomina,
    int Tipo,
    int? TipoOriginal,
    string TipoAgregado,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    decimal Importe,
    decimal ImporteTotal,
    int? IdCuentaContable,
    string? Observaciones,
    string Estatus,
    bool CanDelete,
    bool CanSuspend,
    string Message);

// ─── abcnominacalculadorasueldos.aspx (L331) ───

public record SeniorityTableInfoLegacyDto(
    int SeniorityYears,
    int DiasAguinaldo,
    int DiasVacaciones,
    decimal PorcentajePrimaVacacional,
    decimal FactorIntegracion,
    decimal PorcentajeIsn);

public record PeriodTypeInfoLegacyDto(
    string PeriodType,
    int DiasPeriodo,
    decimal UmaDaily,
    string IngresoLabel);

public record SalaryCalculatorLegacyRequest(
    int CompanyId,
    string PeriodType,
    DateTime HireDate,
    DateTime CalcDate,
    decimal GrossAmount,
    bool CalculateGrossUp,
    decimal TargetNetAmount);

public record SalaryCalculatorLegacyResultDto(
    decimal GrossAmount,
    decimal NetAmount,
    decimal DailySalarySd,
    decimal IntegratedDailySalarySdi,
    decimal IntegrationFactor,
    int DiasPeriodo,
    decimal UmaDaily,
    int SeniorityYears,
    int DiasAguinaldo,
    int DiasVacaciones,
    decimal PorcentajePrimaVacacional,
    decimal IsrWithheld,
    decimal EmploymentSubsidy,
    decimal ImssEmployeeDeduction,
    decimal ImssEmployerObligation,
    decimal PorcentajeIsn,
    decimal EmployerIsnAmount);

// ─── abcNominaCargaLayoutConceptos / ExtraOrdinario / Fonacot (L332–L334) ───

public record PayrollLayoutRowInputLegacyDto(
    string Trabajador,
    int? NoNomina,
    string Concepto,
    string? TipoConcepto,
    decimal Importe,
    string? Referencia);

public record UploadPayrollConceptLayoutLegacyRequest(
    int CompanyId,
    string User,
    string TipoSeleccion,
    int IdPeriodo,
    int? NoNomina,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    string NombreArchivo,
    IReadOnlyList<PayrollLayoutRowInputLegacyDto> Rows);

public record PayrollLayoutRowErrorDto(int RowNumber, string Error);

public record PayrollLayoutUploadResultDto(
    bool Success,
    int LayoutId,
    int TotalInsertado,
    string Message,
    IReadOnlyList<PayrollLayoutRowErrorDto> RowErrors);

public record PayrollLayoutHeaderLegacyDto(
    int Id,
    string LayoutCategory,
    string TipoSeleccion,
    int IdPeriodo,
    int? NoNomina,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    string NombreArchivo,
    string UsuarioCarga,
    int TotalInsertado,
    string Estatus,
    int CompanyId);

public record PayrollLayoutDetailLegacyDto(
    int Id,
    int IdLayout,
    int RowNumber,
    string Trabajador,
    int? NoNomina,
    string Concepto,
    string TipoConcepto,
    decimal Importe,
    string? Referencia,
    bool IsEnabled,
    string Estatus,
    int CompanyId);
