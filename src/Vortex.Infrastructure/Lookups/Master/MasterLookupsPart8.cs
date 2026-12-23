using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart8
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-inspeccion-frenos-aire",
        DisplayName = "Inspecciones de Frenos de Aire (Físico-Mecánica-SCT / FMVSS 121)",
        StoredProcedureName = "stp_PickInspeccionFrenosAire_List_v1",
        IdColumn = "id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "TrailerNumber", "InspectorName", "Verdict", "Nom068Compliant", "AirPressureLeakPsiPerMin" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-camaras-freno-tipo-3030",
        DisplayName = "Cámaras de Freno Tipo 30/30 (Vástago Estándar / Largo)",
        StoredProcedureName = "stp_PickCamarasFrenoTipo3030_List_v1",
        IdColumn = "id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "BrakeChamberType",
        VisibleColumns = new[] { "id", "TrailerNumber", "BrakeChamberType", "StrokeMeasurementMmAxle1", "StrokeMeasurementMmAxle2", "Verdict" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bolsas-aire-suspension",
        DisplayName = "Fuelles y Bolsas de Aire de Suspensión Neumática",
        StoredProcedureName = "stp_PickBolsasAireSuspension_List_v1",
        IdColumn = "id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "SuspensionType",
        VisibleColumns = new[] { "id", "TrailerNumber", "SuspensionType", "AirBagCondition", "ShockAbsorberStatus", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso",
        DisplayName = "Documentos Maestros del SGC ISO 9001:2015",
        StoredProcedureName = "stp_PickDocumentosISO_List_v1",
        IdColumn = "id",
        DescriptionColumn = "Title",
        CodeColumn = "DocumentCode",
        VisibleColumns = new[] { "id", "DocumentCode", "Title", "HierarchyLevel", "DocumentTypeName", "RevisionNumber", "Status", "NextReviewDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-disposicional-termino",
        DisplayName = "Políticas de Retención y Disposición Final de Documentos",
        StoredProcedureName = "stp_PickDocumentosISODisposicionalTermino_List_v1",
        IdColumn = "id",
        DescriptionColumn = "PolicyName",
        CodeColumn = "PolicyCode",
        VisibleColumns = new[] { "id", "PolicyCode", "PolicyName", "ActiveArchiveYears", "InactiveArchiveYears", "FinalDispositionMethod", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-jerarquia",
        DisplayName = "Jerarquías Documentales y Procesos ISO",
        StoredProcedureName = "stp_PickDocumentosISOJerarquia_List_v1",
        IdColumn = "id",
        DescriptionColumn = "LevelName",
        CodeColumn = "HierarchyCode",
        VisibleColumns = new[] { "id", "HierarchyCode", "LevelName", "Description", "ProcessArea", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-responsables",
        DisplayName = "Responsables de Elaboración, Revisión y Aprobación ISO",
        StoredProcedureName = "stp_PickDocumentosResponsables_List_v1",
        IdColumn = "id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "id", "EmployeeCode", "EmployeeName", "Department", "JobTitle", "RoleInSgc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-documentos-adjuntos",
        DisplayName = "Catálogo de Tipos de Documentos Adjuntos",
        StoredProcedureName = "stp_PickTipoDocumentosAdjuntos_List_v1",
        IdColumn = "id",
        DescriptionColumn = "TypeName",
        CodeColumn = "TypeCode",
        VisibleColumns = new[] { "id", "TypeCode", "TypeName", "Category", "AllowedExtensions", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-documentos-adjuntos-contenedores",
        DisplayName = "Documentos Adjuntos a Contenedores y Cajas",
        StoredProcedureName = "stp_PickTipoDocumentosAdjuntosContenedores_List_v1",
        IdColumn = "id",
        DescriptionColumn = "DocumentTypeName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "EntityId", "DocumentTypeName", "FileName", "ValidationStatus", "ExpirationDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntar-documentos-garantias",
        DisplayName = "Pólizas de Garantía de Refacciones y Equipos",
        StoredProcedureName = "stp_PickAdjuntarDocumentosGarantias_List_v1",
        IdColumn = "id",
        DescriptionColumn = "FileName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "EntityId", "DocumentTypeName", "InsuranceAmount", "EffectiveDate", "ExpirationDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-pedido",
        DisplayName = "Expediente Documental de Pedidos de Carga",
        StoredProcedureName = "stp_PickDocumentosPedido_List_v1",
        IdColumn = "id",
        DescriptionColumn = "FileName",
        CodeColumn = "EntityId",
        VisibleColumns = new[] { "id", "EntityId", "DocumentCategory", "FileName", "ValidationStatus", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-forma-pago-sat",
        DisplayName = "Catálogo Oficial SAT - Formas de Pago",
        StoredProcedureName = "stp_FormaPago_SAT_Pick_v1",
        IdColumn = "Clave",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Clave", "Descripcion", "Bancarizado", "PermiteSPEI", "Estatus" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-metodo-pago-sat",
        DisplayName = "Catálogo Oficial SAT - Métodos de Pago",
        StoredProcedureName = "stp_MetodoPago_SAT_Pick_v1",
        IdColumn = "Clave",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Clave", "Descripcion", "AplicaComplementoPago", "Estatus" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-metodos-pago-abc",
        DisplayName = "Métodos de Pago Autorizados para Formularios CRUD",
        StoredProcedureName = "stp_MetodosPagoParaABC_Pick_v1",
        IdColumn = "Clave",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Clave", "Descripcion", "RequiereReferenciaBancaria", "Estatus" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntar-danio",
        DisplayName = "Evidencias Digitales de Daños EIR (pickAdjuntarDanio)",
        StoredProcedureName = "stp_AdjuntarDanio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PhotographicEvidenceUrl",
        CodeColumn = "Id",
        VisibleColumns = new[] { "Id", "TrailerInterchangeRecordId", "PhotographicEvidenceUrl", "InspectorComments" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificacion-danios",
        DisplayName = "Clasificación de Daños de Remolque (pickClasificacionDanios)",
        StoredProcedureName = "stp_ClasificacionDanios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClassificationName",
        CodeColumn = "ClassificationCode",
        VisibleColumns = new[] { "Id", "ClassificationCode", "ClassificationName", "DefaultSeverity", "EstimatedStandardCostUsd" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aux-contable",
        DisplayName = "Auxiliares Contables y Subcuentas Operativas (PickAuxContable)",
        StoredProcedureName = "getPeriodosContables_Saldos",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "OpeningBalance", "ClosingBalance" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aux-contable-fiscal",
        DisplayName = "Auxiliares Contables Fiscales SAT (PickAuxContableFiscal)",
        StoredProcedureName = "getPeriodosContables_Saldos",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "SatGroupCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "SatGroupCode", "ClosingBalance" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-contab-electronica-balanza",
        DisplayName = "Envíos de Balanza de Comprobación XML 1.3 SAT (PickContabilidadElectronicaBalanza)",
        StoredProcedureName = "usp_Accounting_SatBalanzaXml_List",
        IdColumn = "Id",
        DescriptionColumn = "SubmissionFolio",
        CodeColumn = "Rfc",
        VisibleColumns = new[] { "Id", "SubmissionFolio", "Rfc", "FiscalYear", "FiscalMonth", "SendType", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conciliacion-automatica",
        DisplayName = "Conciliación Bancaria Automática (PickConciliacionAutomatica)",
        StoredProcedureName = "stp_ConciliacionAutomatica_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Reference",
        VisibleColumns = new[] { "Id", "OperationDate", "Reference", "Description", "DebitAmount", "CreditAmount", "IsReconciled" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conciliacion-ctas-sat",
        DisplayName = "Cuentas Bancarias Conciliadas SAT (PickConciliacionCtasSAT)",
        StoredProcedureName = "stp_ConciliacionCtasSAT_Select",
        IdColumn = "Id",
        DescriptionColumn = "AccountingAccount",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "AccountNumber", "Alias", "AccountingAccount", "Currency", "Status" },
        RequiresCompanyId = true
        });

    }
}
