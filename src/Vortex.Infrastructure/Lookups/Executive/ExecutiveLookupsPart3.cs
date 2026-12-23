using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Executive;

public static class ExecutiveLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-seguimiento-fechas-bitacora",
        DisplayName = "Hitos y Fechas Clave de Viaje en Bitácora",
        StoredProcedureName = "stp_Seguimiento_FechasBitacora_Select",
        IdColumn = "Id",
        DescriptionColumn = "EventType",
        CodeColumn = "FolioBitacora",
        VisibleColumns = new[] { "Id", "FolioBitacora", "EventType", "EventTimestampUtc", "DelayChargedTo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-edi",
        DisplayName = "Selector de Convenios y Reglas de Intercambio EDI Recibidos",
        StoredProcedureName = "stp_ConveniosEDIRecibidos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PartnerName",
        CodeColumn = "AgreementCode",
        VisibleColumns = new[] { "Id", "AgreementCode", "PartnerName", "TransactionTypeCode", "TransmissionProtocol", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reportes-usuario-asignados",
        DisplayName = "Reportes y Consultas Asignadas por Usuario",
        StoredProcedureName = "stp_ReportesUsuario_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "ReportTitle",
        CodeColumn = "ReportKey",
        VisibleColumns = new[] { "Id", "ReportKey", "ReportTitle", "OutputFormat", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reportes-automaticos-cron",
        DisplayName = "Programación de Reportes Automáticos y Dispersión por Correo",
        StoredProcedureName = "stp_ReportesAutomaticos_Pick_v3",
        IdColumn = "Id",
        DescriptionColumn = "ReportTitle",
        CodeColumn = "ReportKey",
        VisibleColumns = new[] { "Id", "ReportKey", "ReportTitle", "CronExpression", "OutputFormat", "RecipientEmails" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ejecuta-reportes-genericos-catalogo",
        DisplayName = "Catálogo de Parámetros y Reportes Genéricos",
        StoredProcedureName = "stp_ReportesGenericos_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "ReportName",
        CodeColumn = "ReportKey",
        VisibleColumns = new[] { "Id", "ReportKey", "ReportName", "OutputFormat" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ubicacion-producto-bodega",
        DisplayName = "Ubicaciones Físicas en Bodegas y Gavetas de Almacén",
        StoredProcedureName = "stp_UbicacionProductoBodega_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "WarehouseName",
        CodeColumn = "LocationCode",
        VisibleColumns = new[] { "Id", "WarehouseCode", "WarehouseName", "Aisle", "Rack", "Shelf", "Bin" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-cambio-divisas",
        DisplayName = "Tipos de Cambio Oficiales DOF y FIX para Divisas",
        StoredProcedureName = "stp_TipoCambio_List_V1",
        IdColumn = "Id",
        DescriptionColumn = "TipoCambio",
        CodeColumn = "Moneda",
        VisibleColumns = new[] { "Id", "Fecha", "Moneda", "TipoCambio", "Fuente", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-financial-cutoffs",
        DisplayName = "Cortes Financieros de Facturación",
        StoredProcedureName = "stp_FinancialBillingCutoffs_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CutoffFolio",
        CodeColumn = "CutoffType",
        VisibleColumns = new[] { "Id", "CutoffFolio", "CutoffDateUtc", "CutoffType", "PeriodYear", "TotalOrdersCount", "TotalBilledMxn", "TotalCollectedMxn", "PendingBalanceMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reportes-genericos",
        DisplayName = "Catálogo de Reportes Generales del Sistema",
        StoredProcedureName = "stp_ReportesGenericos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReportName",
        CodeColumn = "ReportCode",
        VisibleColumns = new[] { "Id", "ReportCode", "ReportName", "Category", "DefaultFormat" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reportes-genericos-graficos",
        DisplayName = "Plantillas de Reportes con Gráficas Ejecutivas",
        StoredProcedureName = "stp_ReportesGenericos_Grafico_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TemplateName",
        CodeColumn = "TemplateCode",
        VisibleColumns = new[] { "Id", "TemplateCode", "TemplateName", "ChartType", "OperationalArea" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-selec-reporte",
        DisplayName = "Selector de Reportes para Ejecución Inmediata",
        StoredProcedureName = "stp_SelecReporte_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DisplayName",
        CodeColumn = "ReportIdentifier",
        VisibleColumns = new[] { "Id", "ReportIdentifier", "DisplayName", "Area", "IsAsyncRecommended" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-agrega-reporte",
        DisplayName = "Asignación de Reportes a Grupos de Permisos",
        StoredProcedureName = "stp_AgregaReporte_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReportName",
        CodeColumn = "ReportCode",
        VisibleColumns = new[] { "Id", "ReportCode", "ReportName", "ModuleGroup", "SecurityRole" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reportes-automaticos",
        DisplayName = "Programaciones de Reportes Automáticos Activas",
        StoredProcedureName = "usp_Analytics_AutomatedReportSchedules_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReportName",
        CodeColumn = "ScheduleCode",
        VisibleColumns = new[] { "Id", "ScheduleCode", "ReportName", "Frequency", "ExportFormat", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reportes-automaticos-v2",
        DisplayName = "Reportes Automáticos con Configuración Avanzada",
        StoredProcedureName = "usp_Analytics_AutomatedReportSchedules_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "ReportName",
        CodeColumn = "ScheduleCode",
        VisibleColumns = new[] { "Id", "ScheduleCode", "ReportName", "ExecutionTime", "Frequency", "RecipientCount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-rep-genericos-automaticos",
        DisplayName = "Catálogo de Reportes Habilitados para Automatización",
        StoredProcedureName = "stp_ReportesGenericos_Automaticos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReportName",
        CodeColumn = "ReportCode",
        VisibleColumns = new[] { "Id", "ReportCode", "ReportName", "SupportedFormats", "EstimatedGenerationSeconds" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-metricas",
        DisplayName = "Métricas, Fórmulas e Indicadores Analíticos (BI)",
        StoredProcedureName = "usp_Analytics_MetricDefinitions_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "MetricCode",
        VisibleColumns = new[] { "Id", "MetricCode", "Name", "BusinessCategory", "UnitOfMeasure", "TargetBenchmarkValue" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-reportes-asincronos",
        DisplayName = "Solicitudes en Cola de Reportes Asíncronos",
        StoredProcedureName = "usp_Analytics_AsyncReportRequests_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReportTitle",
        CodeColumn = "RequestFolio",
        VisibleColumns = new[] { "Id", "RequestFolio", "ReportTitle", "RequestedByUsername", "Status", "ProgressPercent" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-rastreo-activos",
        DisplayName = "Rastreo y Telemetría AVL Transtek / Omnitracs",
        StoredProcedureName = "stp_Bitacoras_UltimaPosicionTranstekAVL",
        IdColumn = "Id",
        DescriptionColumn = "NearestLocationName",
        CodeColumn = "VehicleUnitEconomic",
        VisibleColumns = new[] { "Id", "VehicleUnitEconomic", "Latitude", "Longitude", "SpeedKmh", "TelematicsProvider" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estatus-bitacora-seguimiento",
        DisplayName = "Catálogo de Estatus de Checkpoint Logístico",
        StoredProcedureName = "stp_EstatusBitacoraLogistica_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "StatusCode",
        VisibleColumns = new[] { "Id", "StatusCode", "Description", "StageCategory", "IsTerminal" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-compatibilidad-flags",
        DisplayName = "Banderas de Compatibilidad del Sistema",
        StoredProcedureName = "stp_CompatibilidadFlags_Select",
        IdColumn = "Id",
        DescriptionColumn = "FlagName",
        CodeColumn = "FlagKey",
        VisibleColumns = new[] { "Id", "FlagKey", "FlagName", "IsEnabled" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedidos-recoleccion",
        DisplayName = "Pedidos de Recolección de Materiales",
        StoredProcedureName = "stp_BitacoraRecoleccionesPedido",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "CollectionFolio",
        VisibleColumns = new[] { "Id", "CollectionFolio", "ClientName", "ScheduledDate", "Status" },
        RequiresCompanyId = true
        });

    }
}
