using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcNominaPrestaciones.aspx (L350) ───

public sealed record PayrollBenefitAssignmentLegacyDto(
    int Id,
    int IdNominaCatalogo,
    string CodigoNomina,
    string ConceptoNombre,
    decimal PorcentajeDeSueldo,
    int IdTrabajador,
    string TrabajadorNombre,
    bool MontoFijo,
    int CompanyId);

public sealed record AppendPayrollBenefitLegacyRequest(
    int Id,
    int CompanyId,
    int IdNominaCatalogo,
    string CodigoNomina,
    string ConceptoNombre,
    decimal PorcentajeDeSueldo,
    int IdTrabajador,
    string TrabajadorNombre,
    bool MontoFijo,
    string User);

// ─── abcNominaProvisiones.aspx (L351) ───

public sealed record PayrollProvisionLegacyDto(
    int Id,
    string Concepto,
    string CodigoNomina,
    int IdCuentaContable,
    string Cuenta,
    string PeriodicidadPagoSAT,
    string FormaDePago,
    string TipoPorcentaje,
    decimal SueldoPorcentaje,
    string CodigoConceptoNomina,
    decimal MontoFijo,
    string CodigoConceptoNominaPercepcion,
    string Estatus,
    int CompanyId,
    string? Message = null);

public sealed record SavePayrollProvisionLegacyRequest(
    int Id,
    int CompanyId,
    string Concepto,
    int IdCuentaContable,
    string Cuenta,
    string PeriodicidadPagoSAT,
    string FormaDePago,
    string TipoPorcentaje,
    decimal SueldoPorcentaje,
    string CodigoConceptoNomina,
    decimal MontoFijo,
    string CodigoConceptoNominaPercepcion,
    string User);

// ─── abcNominaReciboAdministrativo.aspx (L352) & abcNominaReciboAguinaldo.aspx (L353) ───

public sealed record PayrollDefaultPeriodLegacyDto(
    int IdPeriodo,
    string Periodo,
    string TipoPeriodo,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    int CompanyId);

public sealed record PayrollReceiptGenerationWorkerInput(
    int IdTrabajador,
    string NoNomina,
    string Trabajador,
    string TrabajadorRfc,
    string Nss,
    DateTime? FechaIngreso,
    string Contrato,
    string TipoJornada,
    int IdNomina,
    int IdCategoria,
    int IdBase,
    int IdDepartamento,
    decimal Sdi,
    decimal SalarioBaseCotApar,
    int DiasPeriodo,
    int DiasTrabajados,
    decimal PercepcionBaseImporte,
    decimal DeduccionIsrImporte,
    decimal ObligacionPatronalImporte);

public sealed record GenerateLegacyReceiptsRequest(
    int CompanyId,
    int IdPeriodo,
    string? NoNomina,
    string User,
    bool HasUnauthorizedPeriods,
    IReadOnlyList<PayrollReceiptGenerationWorkerInput> Workers);

public sealed record PayrollLegacyReceiptSummaryDto(
    int Id,
    string ReceiptKind,
    int IdPeriodo,
    string NoNomina,
    int IdTrabajador,
    string Trabajador,
    string TrabajadorRfc,
    int IdNomina,
    int IdCategoria,
    int IdBase,
    int IdDepartamento,
    decimal TotalPercepciones,
    decimal TotalDeducciones,
    decimal TotalObligacionesPatronales,
    decimal Neto,
    bool IsAutorizado,
    int CompanyId);

public sealed record PayrollPeriodLayoutRowInput(
    string Trabajador,
    int? NoNomina,
    string Concepto,
    string? TipoConcepto,
    decimal Importe,
    string? Referencia);

public sealed record UploadAdminPeriodLayoutLegacyRequest(
    int CompanyId,
    int IdPeriodo,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    string NombreArchivo,
    string User,
    IReadOnlyList<PayrollPeriodLayoutRowInput> Rows);

// ─── abcNominaReciboEditar.aspx (L354) & abcNominaReciboEditarAguinaldo.aspx (L355) ───

public sealed record PayrollReceiptEditorHeaderLegacyDto(
    int IdRecibo,
    string ReceiptKind,
    string Contrato,
    string Empresa,
    string EmpresaRfc,
    string NoNomina,
    string Nss,
    string Periodo,
    string TipoJornada,
    string Trabajador,
    string TrabajadorRfc,
    DateTime? FechaIngreso,
    decimal Sdi,
    decimal SalarioBaseCotApar,
    int DiasPeriodo,
    int Incidencias,
    string FechaPeriodo,
    int DiasTrabajados,
    int IdEmpresa,
    int IdPeriodo,
    int IdTrabajador,
    bool AutorizadoEditable,
    bool VerBotonEliminaRecibo,
    bool VerObligacionesPatronales);

public sealed record PayrollReceiptConceptLineLegacyDto(
    int Id,
    int ReceiptId,
    string LineType,
    int IdConcepto,
    string ConceptoNombre,
    decimal Importe,
    decimal ImporteGravado,
    decimal ImporteExento,
    string? Color,
    string? ColorLetra,
    bool IsEditable);

public sealed record AddReceiptConceptLineLegacyRequest(
    int CompanyId,
    int IdRecibo,
    string Tipo,
    int IdConcepto,
    string ConceptoNombre,
    decimal Importe,
    decimal? ImporteGravado,
    string User);

public sealed record ModifyReceiptConceptAmountLegacyRequest(
    int CompanyId,
    int IdRecibo,
    int IdConceptoLinea,
    decimal Importe,
    string Tipo,
    string User);

public sealed record PayrollReceiptDayEntryLegacyDto(
    int Id,
    string EntryKind,
    int IdTrabajador,
    int IdPeriodo,
    DateTime Fecha,
    string Codigo,
    string Descripcion,
    int Horas,
    decimal Importe);

public sealed record SaveReceiptDayEntryLegacyRequest(
    int CompanyId,
    int IdRecibo,
    int IdTrabajador,
    int IdPeriodo,
    DateTime Fecha,
    string Codigo,
    string? Descripcion,
    int Horas,
    decimal? Importe,
    string User);

public sealed record PayrollFixedDailyBonusOptionDto(
    int Id,
    string Codigo,
    string Nombre,
    decimal ImporteDiario);

public sealed record DeleteReceiptWithReasonLegacyRequest(
    int CompanyId,
    int IdRecibo,
    string MotivoEliminacion,
    string User);
