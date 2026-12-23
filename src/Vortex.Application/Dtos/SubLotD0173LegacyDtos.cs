using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcMttoTareaPreventivo.aspx (L325) ───

public record SaveWorkshopPreventiveTaskLegacyDto(
    int Id,
    int CompanyId,
    string User,
    string Nombre,
    string? Descripcion,
    string Estatus,
    int PrimerServicioKm,
    int PrimerServicioHs,
    int CadaKm,
    int CadaHs,
    int AvisoKm1,
    int AvisoHs1,
    int AvisoKm2,
    int AvisoHs2,
    bool EsPreventivo,
    bool ReportePreventivos,
    int IdMttoSistema,
    int IdMttoAccion,
    string? Codigo,
    int IdClasificacionPreventivo,
    string TipoUnidadMedida);

public record WorkshopPreventiveTaskLegacyDto(
    int Id,
    string Nombre,
    string? Descripcion,
    string Estatus,
    int PrimerServicioKm,
    int PrimerServicioHs,
    int CadaKm,
    int CadaHs,
    int AvisoKm1,
    int AvisoHs1,
    int AvisoKm2,
    int AvisoHs2,
    bool EsPreventivo,
    bool ReportePreventivos,
    int IdMttoSistema,
    int IdMttoAccion,
    string? Codigo,
    int IdClasificacionPreventivo,
    string TipoUnidadMedida,
    int CompanyId);

public record WorkshopPreventiveTaskOperationResultDto(bool Success, int Id, string Message);

public record SaveWorkshopTaskActionDetailLegacyDto(
    int CompanyId,
    string User,
    int IdMttoTarea,
    int IdMttoSistema,
    int IdMttoAccion,
    string? Observaciones,
    decimal HorasManoObra,
    decimal HorasTotales);

public record WorkshopTaskActionDetailLegacyDto(
    int Id,
    int IdMttoTarea,
    int IdMttoSistema,
    int IdMttoAccion,
    string? Observaciones,
    decimal HorasManoObra,
    decimal HorasTotales,
    int CompanyId);

public record ReopenWorkshopOrderLegacyDto(int CompanyId, string User, int IdOrden, bool HasStartedTasks);

public record ReopenWorkshopOrderResultDto(bool Success, int IdOrden, string Message);

// ─── abcMunicipios.aspx (L326) ───

public record SaveLegacyMunicipalityRequest(
    int Id,
    int CompanyId,
    int StateProvinceId,
    string Clave,
    string Name,
    string User);

public record LegacyMunicipalityDto(
    int Id,
    int CompanyId,
    int StateProvinceId,
    string StateProvinceCode,
    string Clave,
    string Name,
    bool IsActive,
    string Message);

public record LegacyStateOptionDto(int Id, string Name, string SatStateCode);

// ─── abcNominaAguinaldoTesoreriaFiscal.aspx & abcNominaAguinaldoTesoreriaNoFiscal.aspx (L327–L328) ───

public record AguinaldoTreasuryFilterLegacyDto(
    int CompanyId,
    int? IdRecibo,
    string? Trabajador,
    int? IdBanco,
    string? Tipo,
    string? Periodo,
    int? NoNomina);

public record AguinaldoTreasuryReceiptItemLegacyDto(
    int Id,
    int IdRecibo,
    string Trabajador,
    int IdBanco,
    string BancoNombre,
    int IdCuentaRetiro,
    string Periodo,
    int NoNomina,
    decimal ImporteNeto,
    DateTime FechaAplicacion,
    string? ConsecutivoBajio,
    string? Referencia,
    int? IdPoliza,
    bool EsFiniquito,
    bool EsTimbrado,
    bool EsFiscal,
    string Estatus,
    int CompanyId);

public record GenerateAguinaldoTreasuryDepositLegacyRequest(
    int CompanyId,
    string User,
    int IdCuentaRetiro,
    string? ConsecutivoBajio,
    DateTime? FechaAplicacion,
    IReadOnlyList<int> ReceiptIds);

public record AguinaldoTreasuryDepositLayoutResultDto(
    bool Success,
    int ResultCode,
    string FileName,
    string LayoutContent,
    string TipoTesoreria,
    int ProcessedCount,
    string Message);

public record SaveAguinaldoTreasuryReferenceLegacyRequest(
    int CompanyId,
    string User,
    string Referencia,
    IReadOnlyList<int> DepositIds);

public record AguinaldoTreasuryReferenceResultDto(
    bool Success,
    int ResultCode,
    int? IdPoliza,
    string Message);

// ─── abcNominaBono.aspx (L329) ───

public record SavePayrollCategoryLegacyRequest(
    int Id,
    int CompanyId,
    string User,
    string Nombre,
    int IdNominaAsociada,
    decimal Sdi,
    decimal SueldoSemanal,
    decimal SueldoMensual);

public record PayrollCategoryLegacyDto(
    int Id,
    string Nombre,
    int IdNominaAsociada,
    decimal Sdi,
    decimal SueldoSemanal,
    decimal SueldoMensual,
    int CompanyId,
    string Message);

public record SavePayrollCategoryBonusLegacyRequest(
    int Id,
    int CompanyId,
    string User,
    int IdCategoria,
    int IdConceptoPercepcion,
    string? ConceptoNombre,
    decimal Importe);

public record PayrollCategoryBonusLegacyDto(
    int Id,
    int IdCategoria,
    int IdConceptoPercepcion,
    string ConceptoNombre,
    decimal Importe,
    int CompanyId,
    string Message);
