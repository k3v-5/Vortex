using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcNominaFiniquitoTesoreria.aspx / abcNominaFiniquitoTesoreria2.aspx (L340–L341) ───

public record FiniquitoTreasuryFilterLegacyDto(
    int CompanyId,
    int? IdRecibo,
    int? Categoria,
    string? Trabajador,
    int? IdBanco,
    string? Tipo,
    int? NoNomina,
    string? Periodo,
    string? ReferenciaFilter);

public record FiniquitoTreasuryReceiptItemLegacyDto(
    int Id,
    int IdRecibo,
    int IdCategoria,
    string Trabajador,
    int IdBanco,
    string BancoNombre,
    int IdCuentaRetiro,
    string TipoDeposito,
    int NoCheque,
    string Periodo,
    int NoNomina,
    decimal ImporteNeto,
    DateTime FechaAplicacion,
    string? Consecutivo,
    string? Referencia,
    int? IdPoliza,
    bool EsFiniquito,
    bool EsTimbrado,
    bool EsFiscal,
    bool IsClosedPeriod,
    string Estatus,
    int CompanyId);

public record GenerateFiniquitoTreasuryDepositLegacyRequest(
    int CompanyId,
    int IdCuentaRetiro,
    string TipoDeposito,
    int NoCheque,
    string? Consecutivo,
    DateTime? FechaAplicacion,
    string User,
    IReadOnlyList<int> ReceiptIds);

public record FiniquitoTreasuryDepositLayoutResultDto(
    bool Success,
    string Code,
    string FileName,
    string Token,
    int AffectedCount,
    string LayoutContent,
    string Message);

public record SaveFiniquitoTreasuryReferenceLegacyRequest(
    int CompanyId,
    int DepositId,
    DateTime FechaDeposito,
    string FolioDeposito,
    string User);

public record SaveFiniquitoTreasuryMassiveReferenceLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> DepositIds,
    DateTime FechaDeposito,
    string FolioDeposito,
    string User);

public record FiniquitoTreasuryReferenceResultDto(
    bool Success,
    string Code,
    int IdPoliza,
    string Message);

// ─── abcNominaImpuestoEstatal.aspx (L343) ───

public record CompanyStateTaxLegacyDto(
    int Id,
    int CompanyId,
    decimal Porcentaje,
    DateTime? Vigencia,
    string Estatus,
    string Message);

public record SaveCompanyStateTaxLegacyRequest(
    int Id,
    int CompanyId,
    decimal Porcentaje,
    DateTime? Vigencia,
    string User);
