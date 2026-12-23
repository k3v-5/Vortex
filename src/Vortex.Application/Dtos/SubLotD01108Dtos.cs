using System;

namespace Vortex.Application.Dtos;

// 1. abcTipoOperacionBeneficiairo (stp_PrestadoresSeviciosContribuyentes_* / stp_RegimenFiscalServicios_List)
public sealed record TaxRegimeServiceOptionDto(
    int Id,
    string Clave,
    string Descripcion
);

public sealed record TaxContributorOperationTypeLegacyDto(
    int Id,
    int CompanyId,
    int RegimeTypeId,
    string Clave,
    string Descripcion,
    bool IsSystemRecord,
    string Estatus,
    string Message = ""
);

public sealed record SaveTaxContributorOperationTypeLegacyRequest(
    int Id,
    int CompanyId,
    int RegimeTypeId,
    string Clave,
    string Descripcion,
    bool IsSystemRecord = false,
    string? User = null
);

// 2. abcTipoPrestamoConvenio (e_TipoPrestamos / Stp_TipoPrestamos*)
public sealed record LoanAccountTypeOptionLegacyDto(
    int Id,
    string Code,
    string Description
);

public sealed record LoanAuthorizerOptionLegacyDto(
    int Id,
    string FullName,
    string EmployeeNumber
);

public sealed record LoanAgreementTypeLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Concept,
    string? Description,
    string? AccountingExpenseAccountId,
    bool ConDesglose,
    int IdPersonaAutoriza,
    string PersonaAutoriza,
    bool GeneraPoliza,
    bool CuentaDeudor,
    bool ParaTimbrado,
    string? ClaveReporteCfdi,
    bool CuentaContableOperador,
    int IdTipoCuenta,
    bool EsFiscal,
    string Estatus,
    string Message = ""
);

public sealed record SaveLoanAgreementTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Concept,
    string? Code = null,
    string? Description = null,
    string? AccountingExpenseAccountId = null,
    bool ConDesglose = false,
    int IdPersonaAutoriza = 0,
    string? PersonaAutoriza = null,
    bool GeneraPoliza = false,
    bool CuentaDeudor = false,
    bool ParaTimbrado = false,
    string? ClaveReporteCfdi = null,
    bool CuentaContableOperador = false,
    int IdTipoCuenta = 0,
    bool EsFiscal = false,
    string? User = null
);

// 3. abcTipoProveedor (stp_TipoProveedor_*)
public sealed record SupplierTypeCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Comentario,
    string Estatus,
    string Message = ""
);

public sealed record SaveSupplierTypeCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    string? Comentario = null,
    string? User = null
);

// 4. AbcTipoRelacion (e_TipoRelacion_SAT / Billing.SatRelationTypes)
public sealed record SatRelationTypeLegacyDto(
    int Id,
    int CompanyId,
    string CodigoSat,
    string DescripcionSat,
    DateTime? FechaInicioVigencia,
    DateTime? FechaFinVigencia,
    string Estatus,
    string Message = ""
);

public sealed record SaveSatRelationTypeLegacyRequest(
    int Id,
    int CompanyId,
    string CodigoSat,
    string DescripcionSat,
    DateTime? FechaInicioVigencia = null,
    DateTime? FechaFinVigencia = null,
    string? User = null
);

// 5. abcTiposAdjuntos (e_TipoAdjuntos + per-company validation & warning rules)
public sealed record DocumentAttachmentTypeCatalogLegacyDto(
    int Id,
    int CompanyId,
    string NombreCorto,
    int Catalogo,
    int? IdNombreGrupo,
    string? GroupName,
    int LimiteDias,
    int OrdenAparicion,
    bool MostrarEnDespacho,
    bool MostrarEnOperaciones,
    string? Comments,
    string Estatus,
    string Message = ""
);

public sealed record SaveDocumentAttachmentTypeLegacyRequest(
    int Id,
    int CompanyId,
    string NombreCorto,
    int Catalogo,
    int? IdNombreGrupo = null,
    int LimiteDias = 0,
    int OrdenAparicion = 0,
    bool MostrarEnDespacho = false,
    bool MostrarEnOperaciones = false,
    string? Comments = null,
    string? User = null
);

public sealed record DocumentAttachmentRuleItemLegacyDto(
    int ValidationRuleId,
    string RuleCode,
    string RuleName,
    string WorkflowArea,
    string RuleKind,
    bool Habilitado,
    string TipoDatoParametro,
    string ValorParametroEmpresa
);

public sealed record SaveDocumentAttachmentRuleStatusLegacyRequest(
    int CompanyId,
    int DocumentAttachmentTypeId,
    int ValidationRuleId,
    string RuleKind,
    bool Habilitado,
    string? User = null
);

public sealed record UpdateDocumentAttachmentRuleParameterLegacyRequest(
    int CompanyId,
    int DocumentAttachmentTypeId,
    int ValidationRuleId,
    string RuleKind,
    string ValorParametroEmpresa,
    string? TipoDatoParametro = null,
    string? User = null
);

// 6. abcTiposDeMovimiento (e_TipoMovimientoCaja)
public sealed record PettyCashMovementTypeLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    decimal ImportePorDefault,
    string MonedaPorDefault,
    bool NoMostrar,
    bool MostrarMovimientoPatio,
    bool MostrarMovimientoTransfer,
    string Estatus,
    string Message = ""
);

public sealed record SavePettyCashMovementTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Nombre,
    decimal ImportePorDefault,
    string MonedaPorDefault,
    bool NoMostrar = false,
    bool MostrarMovimientoPatio = false,
    bool MostrarMovimientoTransfer = false,
    string? User = null
);
