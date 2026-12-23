using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart7
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "distribuidores-agencias-lookup",
        DisplayName = "Red de Agencias y Distribuidores Automotrices",
        StoredProcedureName = "stp_DistribuidoresAgencias_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "DealershipName",
        CodeColumn = "DealershipCode",
        VisibleColumns = new[] { "DealershipCode", "DealershipName", "City", "State", "ContactPhone" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "aiag-partes-lookup",
        DisplayName = "Catálogo Universal de Partes AIAG (PE)",
        StoredProcedureName = "stp_AIAG_Partes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoPE",
        VisibleColumns = new[] { "CodigoPE", "Descripcion", "ZonaCarroceria", "TipoComponente" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "aiag-tipos-dano-lookup",
        DisplayName = "Tipos de Daño Estándar AIAG (TD)",
        StoredProcedureName = "stp_AIAG_TiposDano_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoTD",
        VisibleColumns = new[] { "CodigoTD", "Descripcion", "SeveridadTipica", "RequierePintura" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "aiag-severidades-lookup",
        DisplayName = "Grados de Severidad Dimensional AIAG (SD)",
        StoredProcedureName = "stp_AIAG_Severidades_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoSD",
        VisibleColumns = new[] { "CodigoSD", "Descripcion", "RangoPulgadas", "NivelCriticidad" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "aiag-lados-lookup",
        DisplayName = "Ubicación Perimetral y Lado AIAG (LD)",
        StoredProcedureName = "stp_AIAG_Lados_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoLD",
        VisibleColumns = new[] { "CodigoLD", "Descripcion", "OrientacionVehicular" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "zonas-danos-lookup",
        DisplayName = "Zonas de Daño e Inspección Visual",
        StoredProcedureName = "stp_Zonadedano_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreZona",
        CodeColumn = "ClaveZona",
        VisibleColumns = new[] { "ClaveZona", "NombreZona", "Descripcion" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "estatus-vin-lookup",
        DisplayName = "Estatus Operativo del Ciclo de Vida VIN",
        StoredProcedureName = "stp_EstatusVIN_Pick_v1",
        IdColumn = "StatusCode",
        DescriptionColumn = "Description",
        CodeColumn = "StatusCode",
        VisibleColumns = new[] { "StatusCode", "Description", "NextAllowedActions" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "litigios-demandas-lookup",
        DisplayName = "Expedientes de Demanda Mercantil y Juicios de Cobranza",
        StoredProcedureName = "stp_DemandasMercantiles_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CaseFolio",
        VisibleColumns = new[] { "CaseFolio", "CustomerName", "CustomerRfc", "DocketNumber", "CourtJurisdiction", "TotalDebtClaimedMxn", "LitigationStage", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "embargos-precautorios-lookup",
        DisplayName = "Bienes y Oficios de Embargo Precautorio",
        StoredProcedureName = "stp_EmbargosPrecautorios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AssetDescription",
        CodeColumn = "EmbargoFolio",
        VisibleColumns = new[] { "EmbargoFolio", "AssetType", "AssetDescription", "EstimatedAssetValueMxn", "CourtOrderFolio", "OfficialActuatorName", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "convenios-reestructuracion-lookup",
        DisplayName = "Convenios de Reestructuración de Deuda y Acuerdos de Pago",
        StoredProcedureName = "stp_Convenios_List",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "AgreementFolio", "CustomerName", "OriginalTotalDebtMxn", "AgreedDiscountQuitaMxn", "NetRestructuredDebtMxn", "InstallmentsCount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pagares-convenio-lookup",
        DisplayName = "Pagarés Mercantiles y Cuotas Programadas de Convenio",
        StoredProcedureName = "stp_stp_Detalle_Pagares_ConvenioTotales",
        IdColumn = "Id",
        DescriptionColumn = "PromissoryNoteFolio",
        CodeColumn = "PromissoryNoteFolio",
        VisibleColumns = new[] { "PromissoryNoteFolio", "InstallmentNumber", "DueDateUtc", "TotalInstallmentAmountMxn", "PaidAmountMxn", "RemainingBalanceMxn", "Status" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "motivos-incobrables-lookup",
        DisplayName = "Catálogo de Motivos de Incobrabilidad y Quebranto Fiscal",
        StoredProcedureName = "stp_MotivosIncobrables_List",
        IdColumn = "ReasonCode",
        DescriptionColumn = "Description",
        CodeColumn = "ReasonCode",
        VisibleColumns = new[] { "ReasonCode", "Description", "AppliesLisrDeduction", "LegalEvidenceRequired" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "historial-convenio-audit-lookup",
        DisplayName = "Bitácora de Auditoría e Incumplimientos de Convenio",
        StoredProcedureName = "stp_Convenios_Historial_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "ActionDescription",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "AgreementFolio", "ActionType", "ActionDescription", "RecordedBy", "RecordedAtUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "etapas-litigio-lookup",
        DisplayName = "Etapas Procesales del Juicio Mercantil Ejecutivo",
        StoredProcedureName = "stp_EtapasLitigio_Pick_v1",
        IdColumn = "StageCode",
        DescriptionColumn = "StageName",
        CodeColumn = "StageCode",
        VisibleColumns = new[] { "StageCode", "StageName", "TypicalDurationDays", "AllowsEmbargoExecution" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "abogados-litigio-lookup",
        DisplayName = "Despachos Jurídicos Externos y Abogados Patronos",
        StoredProcedureName = "stp_AbogadosLitigio_Pick_v1",
        IdColumn = "AttorneyId",
        DescriptionColumn = "AttorneyFullName",
        CodeColumn = "AttorneyCode",
        VisibleColumns = new[] { "AttorneyCode", "AttorneyFullName", "LawFirmName", "ProfessionalLicenseNumber", "ContactPhone" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "horarios-por-usuario-lookup",
        DisplayName = "Horarios y Turnos de Conducción por Usuario/Operador",
        StoredProcedureName = "stp_HorariosPorUsuario_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DriverName",
        CodeColumn = "ShiftPatternName",
        VisibleColumns = new[] { "ShiftPatternName", "DriverName", "Year", "WeekNumber", "TotalScheduledHours", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-factoraje-contratos",
        DisplayName = "Contratos de Factoraje Financiero",
        StoredProcedureName = "stp_FactorajeEncabezado_Select_v4",
        IdColumn = "id",
        DescriptionColumn = "NombreFactoraje",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "NombreFactoraje", "TipoFactoraje", "TotalFacturas", "MontoFactoraje", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-factoraje",
        DisplayName = "Entidades Financieras y Factoristas",
        StoredProcedureName = "stp_Beneficiario_TipoCalculoAutomaticoFactoraje_Select",
        IdColumn = "id",
        DescriptionColumn = "NombreBeneficiario",
        CodeColumn = "RFC_Factorista",
        VisibleColumns = new[] { "id", "NombreBeneficiario", "RFC_Factorista", "CuentaFactorista", "ClabeTerceroFactorista", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-accesorios-tracto",
        DisplayName = "Selector de Accesorios de Tractocamión",
        StoredProcedureName = "stp_GetAll_AccesoriosTracto",
        IdColumn = "id",
        DescriptionColumn = "Nombre",
        CodeColumn = "id",
        VisibleColumns = new[] { "id", "Nombre", "EsLuz", "Ubicacion", "Observaciones", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificacion-accesorios-herramientas",
        DisplayName = "Selector de Clasificación de Familias y Herramientas",
        StoredProcedureName = "stp_tipo_clasificacion_accesorios_herramientas_select",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "Descripcion", "Estatus" },
        RequiresCompanyId = true
        });

    }
}
