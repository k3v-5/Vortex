using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Executive;

public static class ExecutiveLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "periodos-contables-fiscales",
        DisplayName = "Periodos Contables Fiscales",
        StoredProcedureName = "stp_ContabilidadElectronica_PeriodoContabilidad_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodStatus",
        CodeColumn = "FiscalYear",
        VisibleColumns = new[] { "Id", "FiscalYear", "FiscalMonth", "PeriodStatus", "ClosedAtUtc", "ClosedBy" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "codigos-agrupadores-sat",
        DisplayName = "Códigos Agrupadores de Cuentas del SAT",
        StoredProcedureName = "stp_ContabilidadElectronica_AgrupadorSAT_Pick_v1",
        IdColumn = "CodigoAgrupador",
        DescriptionColumn = "NombreCuentaSAT",
        CodeColumn = "NivelSAT",
        VisibleColumns = new[] { "CodigoAgrupador", "NombreCuentaSAT", "NivelSAT", "Naturaleza" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-metricas-kpi",
        DisplayName = "Conceptos y Catálogo de Métricas de KPI",
        StoredProcedureName = "stp_ConceptosKPI_Pick_v1",
        IdColumn = "KpiCode",
        DescriptionColumn = "KpiName",
        CodeColumn = "Category",
        VisibleColumns = new[] { "KpiCode", "KpiName", "Category", "UnitOfMeasure", "DefaultTarget" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "widgets-dashboard-bi",
        DisplayName = "Widgets y Visualizadores de Dashboard Ejecutivo",
        StoredProcedureName = "stp_WidgetsDashboard_Pick_v1",
        IdColumn = "WidgetCode",
        DescriptionColumn = "Title",
        CodeColumn = "ChartType",
        VisibleColumns = new[] { "WidgetCode", "Title", "ChartType", "DefaultRefreshSeconds" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "bitacora-horas-servicio",
        DisplayName = "Registros de Bitácora de Horas de Conducción (Horas de Servicio / ELD)",
        StoredProcedureName = "stp_BitacoraHorasServicio_Pick_v1",
        IdColumn = "LogFolio",
        DescriptionColumn = "OperatorName",
        CodeColumn = "DutyStatus",
        VisibleColumns = new[] { "LogFolio", "OperatorName", "EconomicNumber", "DutyStatus", "ContinuousDrivingMinutes", "ViolationType" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "hologramas-ambientales-activos",
        DisplayName = "Padrón de Hologramas Ambientales y Calcomanías",
        StoredProcedureName = "stp_HologramasAmbientales_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "HologramType",
        VisibleColumns = new[] { "Id", "EconomicNumber", "HologramType", "ValidFromUtc", "ValidToUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-bitacora",
        DisplayName = "Documentos Adjuntos de Despacho",
        StoredProcedureName = "stp_VerDocumentosBitacora_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DocumentName",
        CodeColumn = "DocumentCode",
        VisibleColumns = new[] { "Id", "DocumentCode", "DocumentName", "DocumentType", "IsMandatory", "IsApproved", "VerifiedByUser" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-notas-credito",
        DisplayName = "Notas de Crédito Emitidas y Disponibles",
        StoredProcedureName = "stp_ReporteNotadeCredito_v3",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "CustomerRfc", "TotalAmount", "AvailableBalance", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacoras-sin-liquidar",
        DisplayName = "Bitácoras de Viaje Concluidas Pendientes de Liquidar",
        StoredProcedureName = "stp_BitacorasSinLiquidar_Pick_v1",
        IdColumn = "AssignmentOrderId",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "AssignmentOrderId", "Folio", "Operador", "Unidad", "Ruta", "FechaLlegada" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacoras-seguimiento",
        DisplayName = "Bitácoras Activas de Monitoreo Logístico",
        StoredProcedureName = "stp_BitacorasMonitoreo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "OriginCity", "DestinationCity", "CoveredDistanceKm", "RemainingDistanceKm", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-estatus-bitacora-seguimiento",
        DisplayName = "Estatus Operativo de Bitácora y Seguimiento",
        StoredProcedureName = "stp_EstatusBitacoraSeguimiento_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Nombre" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-estatus-auditoria-pod",
        DisplayName = "Estatus de Auditoría de Evidencias POD",
        StoredProcedureName = "stp_EstatusAuditoriaPod_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Nombre" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-auditorias-ecm-anomalias",
        DisplayName = "Auditorías ECM de Rendimiento con Anomalías Detectadas",
        StoredProcedureName = "stp_FuelEcmAnomalies_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AnomalyClassification",
        CodeColumn = "TractorEconomicNumber",
        VisibleColumns = new[] { "Id", "TractorEconomicNumber", "RouteTargetKmPerLiter", "EcmMeasuredKmPerLiter", "VariancePercentage", "FuelTheftSuspectedLiters", "AnomalyClassification", "IsInvestigated" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "convenio-op-bitacora",
        DisplayName = "Bitácora Operativa de Cambios de Convenio",
        StoredProcedureName = "stp_ConvenioOpBitacora_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Comments",
        CodeColumn = "ActionType",
        VisibleColumns = new[] { "Id", "AgreementId", "ActionType", "PreviousStatus", "NewStatus", "PerformedBy", "TimestampUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "prebitacoras-madrinas-lookup",
        DisplayName = "Pre-Bitácoras de Despacho Nodriza",
        StoredProcedureName = "stp_PreBitacorasMadrinas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DestinationBaseCode",
        CodeColumn = "PreManifestFolio",
        VisibleColumns = new[] { "PreManifestFolio", "CarrierEconomicNumber", "DriverName", "CustomerName", "DealershipName", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "tipos-bienes-embargo-lookup",
        DisplayName = "Clasificación de Bienes Muebles e Inmuebles para Embargo",
        StoredProcedureName = "stp_TiposBienesEmbargo_Pick_v1",
        IdColumn = "AssetTypeCode",
        DescriptionColumn = "Description",
        CodeColumn = "AssetTypeCode",
        VisibleColumns = new[] { "AssetTypeCode", "Description", "PriorityOrderCommercialCode", "RequiresRegistrationRegistry" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-danios-intercambio",
        DisplayName = "Daños de Intercambio (PickDaniosIntercambio)",
        StoredProcedureName = "stp_DaniosIntercambio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SpecificComponent",
        CodeColumn = "DamageSeverity",
        VisibleColumns = new[] { "Id", "DamageSeverity", "DamageLocation", "SpecificComponent", "ResponsibleParty", "EstimatedRepairCostUsd" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-danios-intercambio-v2",
        DisplayName = "Daños Anatómicos de Remolque V2 (PickDaniosIntercambioV2)",
        StoredProcedureName = "stp_DaniosIntercambioV2_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SpecificComponent",
        CodeColumn = "DamageLocation",
        VisibleColumns = new[] { "Id", "DamageLocation", "SpecificComponent", "DamageSeverity", "ResponsibleParty", "EstimatedRepairCostUsd" },
        RequiresCompanyId = true
        });

    }
}
