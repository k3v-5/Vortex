using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcNominaTablaISR.aspx (L368) ───

public sealed record PayrollTaxIsrBracketLegacyDto(
    int Id,
    DateTime VigenteDesde,
    string Periodicidad,
    decimal LimiteInferior,
    decimal CuotaFija,
    decimal Porcentaje,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollTaxIsrBracketLegacyRequest(
    int Id,
    DateTime VigenteDesde,
    string Periodicidad,
    decimal LimiteInferior,
    decimal CuotaFija,
    decimal Porcentaje,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaTablaSubsidioEmpleo.aspx (L369) ───

public sealed record PayrollEmploymentSubsidyBracketLegacyDto(
    int Id,
    DateTime VigenteDesde,
    string Periodicidad,
    decimal LimiteInferior,
    decimal Subsidio,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollEmploymentSubsidyBracketLegacyRequest(
    int Id,
    DateTime VigenteDesde,
    string Periodicidad,
    decimal LimiteInferior,
    decimal Subsidio,
    int CompanyId = 0,
    string User = "");

// ─── abcNominaTesoreriaFiscal.aspx (L370) & abcNominaTesoreriaNoFiscal.aspx (L371) ───

public sealed record GeneralTreasuryFilterLegacyDto(
    int CompanyId,
    int? IdRecibo = null,
    string? Trabajador = null,
    int? IdBanco = null,
    DateTime? FechaInicio = null,
    DateTime? FechaFin = null,
    string? Tipo = null,
    int? Periodo = null,
    string? NoNomina = null,
    string? Referencia = null,
    string? TipoPeriodo = null,
    int? IdNomina = null,
    int? IdCategoria = null);

public sealed record GeneralTreasuryReceiptItemLegacyDto(
    int Id,
    int IdRecibo,
    int IdTrabajador,
    string Trabajador,
    int IdBanco,
    string BancoNombre,
    string Cuenta,
    int IdCuentaRetiro,
    decimal Monto,
    string Periodo,
    string NoNomina,
    string? Consecutivo,
    string? Referencia,
    int? IdPoliza,
    bool PagoEfectivo,
    string Estatus,
    int CompanyId);

public sealed record GenerateGeneralTreasuryDepositLegacyRequest(
    int CompanyId,
    int IdCuentaRetiro,
    IReadOnlyList<int> ReceiptIds,
    int Consecutivo = 0,
    string User = "");

public sealed record GeneralTreasuryAlertLegacyDto(
    string Alerta,
    int CompanyId);

// ─── abcNominaTesoreriaNoFiscalCXP.aspx (L372) ───

public sealed record GenerateNoFiscalCxpLegacyRequest(
    int CompanyId,
    DateTime FechaCxp,
    int IdProveedor,
    decimal Iva,
    decimal Comision,
    IReadOnlyList<int> ReceiptIds,
    string User = "");

public sealed record NoFiscalCxpResultLegacyDto(
    bool Success,
    int IdCxp,
    string Message);
