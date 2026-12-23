using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcNominaCargaLayoutUSA.aspx (L335) ───

public record UploadPayrollUsaLayoutLegacyRequest(
    int CompanyId,
    string User,
    decimal TipoCambio,
    string NombreArchivo,
    IReadOnlyList<PayrollLayoutRowInputLegacyDto> Rows);

public record PayrollUsaLayoutHeaderLegacyDto(
    int Id,
    string LayoutCategory,
    decimal? TipoCambio,
    string NombreArchivo,
    string UsuarioCarga,
    int TotalInsertado,
    string Estatus,
    int CompanyId);

// ─── abcNominaCatalogo.aspx (L336) ───

public record SavePayrollCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string User,
    string Codigo,
    string Nombre,
    bool TieneCategorias,
    string TipoIsr,
    decimal Porcentaje,
    bool PeriodoIndependiente,
    bool Timbrar,
    bool EsAsimilado,
    bool IntegraLiquidaciones,
    bool IntegraBitacoras,
    string TipoAjusteComplemento,
    bool SoloNomina2);

public record PayrollCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    bool TieneCategorias,
    string TipoIsr,
    decimal Porcentaje,
    bool PeriodoIndependiente,
    bool Timbrar,
    bool EsAsimilado,
    bool IntegraLiquidaciones,
    bool IntegraBitacoras,
    string TipoAjusteComplemento,
    bool SoloNomina2,
    string Message);

// ─── abcNominaDeduccionGlobal.aspx (L339) ───

public record SavePayrollGlobalConceptLegacyRequest(
    int Id,
    int CompanyId,
    string User,
    int TipoConcepto,
    string CodigoNomina,
    string Concepto,
    string? CuentaContable,
    int IdCuenta,
    bool EsFiscal,
    string? CodigoSat,
    int IdCodigoSat,
    string Estatus,
    bool ManipularEnRecibo,
    bool ConceptoDefault,
    string? Observaciones);

public record PayrollGlobalConceptLegacyDto(
    int Id,
    int CompanyId,
    int TipoConcepto,
    string CodigoNomina,
    string Concepto,
    string? CuentaContable,
    int IdCuenta,
    bool EsFiscal,
    string? CodigoSat,
    int IdCodigoSat,
    string Estatus,
    bool ManipularEnRecibo,
    bool ConceptoDefault,
    string? Observaciones,
    string Message);

// ─── abcNominaDeduccionEmpresa.aspx (L338) ───

public record AssignPayrollCompanyConceptsLegacyRequest(
    int CompanyId,
    int Tipo,
    int GlobalConceptId,
    IReadOnlyList<int>? GlobalConceptIds,
    IReadOnlyList<int>? TargetCompanyIds,
    string User);

public record UpdateCompanyConceptAccountLegacyRequest(
    int CompanyId,
    int GlobalConceptId,
    int Tipo,
    string? CuentaContable,
    int IdCuentaContable,
    string User);

public record PayrollCompanyConceptAssignmentLegacyDto(
    int Id,
    int CompanyId,
    int IdGlobal,
    int Tipo,
    string CodigoNomina,
    string Concepto,
    string? CuentaContable,
    int IdCuentaContable,
    string Estatus,
    string Message);
