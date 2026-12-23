using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "expediente-empresas-fiscal",
        Title = "Expediente Fiscal y Configuración Multi-Empresa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RazonSocial", "Razón Social SAT", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("RegimenFiscal", "Régimen Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("CSD_Numero", "No. Certificado CSD", "string", null, true, "center"),
        new BrowserColumnDto("VigenciaCSD", "Vencimiento CSD", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DiasVigenciaCSD", "Días Restantes CSD", "number", null, true, "center"),
        new BrowserColumnDto("SerieFactura", "Serie Factura", "string", null, true, "center"),
        new BrowserColumnDto("SerieCP", "Serie Carta Porte", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("RFC", "RFC", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select", DefaultValue: "ACTIVO")
        }
        },
        storedProcedure: "stp_Empresas_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-paro-motor-remoto",
        Title = "Bitácora de Paro de Motor Remoto IoT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Evento", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("TriggerReason", "Motivo de Corte", "string", null, true, "center"),
        new BrowserColumnDto("ExecutionType", "Tipo Ejecución", "string", null, true, "center"),
        new BrowserColumnDto("CurrentSpeedKmHAtExecution", "Velocidad (km/h)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("ExecutedAtUtc", "Fecha Ejecución", "date", "yyyy-MM-dd HH:mm:ss", true, "center"),
        new BrowserColumnDto("Status", "Estatus Motor", "string", null, true, "center"),
        new BrowserColumnDto("RestoredBy", "Restablecido Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus Motor", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("TriggerReason", "Motivo Disparo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ParoMotor_Historial_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tablero-metricas-kpi",
        Title = "Tablero Maestro de Metas y Desempeño de KPIs",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("KpiCode", "Código KPI", "string", null, true, "center"),
        new BrowserColumnDto("KpiName", "Indicador", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("TargetValue", "Meta", "number", "0.00", true, "right"),
        new BrowserColumnDto("UnitOfMeasure", "U.M.", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Category", "Categoría", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "select", DefaultValue: "2026")
        }
        },
        storedProcedure: "stp_MetricaKPI_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "torre-control-alertas",
        Title = "Torre de Control Logística - Monitor de Alertas en Tiempo Real",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AlertCode", "Código Alerta", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título Alerta", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("RelatedEntity", "Entidad", "string", null, true, "center"),
        new BrowserColumnDto("RelatedEntityId", "Referencia", "string", null, true, "center"),
        new BrowserColumnDto("IsResolved", "Resuelta", "boolean", null, true, "center"),
        new BrowserColumnDto("TriggeredAtUtc", "Fecha Disparo", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Category", "Categoría", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("Severity", "Severidad", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("IsResolved", "Estatus Resolución", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_ControlTowerAlerts_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "graficas-kpi-usuarios",
        Title = "Configuración de Visualizadores de Gráficas y Tableros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WidgetCode", "Código Widget", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título Widget", "string", null, true, "left"),
        new BrowserColumnDto("ChartType", "Tipo Gráfico", "string", null, true, "center"),
        new BrowserColumnDto("DisplayOrder", "Orden", "number", null, true, "center"),
        new BrowserColumnDto("IsVisible", "Visible", "boolean", null, true, "center"),
        new BrowserColumnDto("RefreshIntervalSeconds", "Refresco (seg)", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ChartType", "Tipo Gráfico", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_GraficasKPIUsuarios_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-pesos-dimensiones-nom012",
        Title = "Auditoría de Pesos y Dimensiones Máximas (NOM-012-SCT-2-2017)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AuditFolio", "Folio Auditoría", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("ConfigurationCode", "Configuración SCT", "string", null, true, "center"),
        new BrowserColumnDto("RoadClassification", "Camino", "string", null, true, "center"),
        new BrowserColumnDto("MaximumAuthorizedWeightKg", "PBVM Límite (kg)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("ActualGrossWeightKg", "Peso Báscula (kg)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("OverweightKg", "Sobrepeso (kg)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("TotalLengthMeters", "Largo Total (m)", "number", "0.00", true, "right"),
        new BrowserColumnDto("ComplianceStatus", "Dictamen Norma", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Auditoría", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("RoadClassification", "Clasificación Camino", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ComplianceStatus", "Estatus Dictamen", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PesosDimensionesNOM012_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "permisos-regulaciones-sct",
        Title = "Padrón de Permisos Federales, Distintivos y Conectividad SICT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PermitFolio", "Folio Permiso / Autorización", "string", null, true, "center"),
        new BrowserColumnDto("PermitType", "Tipo de Permiso", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad / Remolque", "string", null, true, "center"),
        new BrowserColumnDto("IssuedByAuthority", "Autoridad Emisora", "string", null, true, "center"),
        new BrowserColumnDto("IssuedDateUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Vencimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus Permiso", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("PermitType", "Tipo Permiso", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PermisosRegulacionesSCT_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-transportistas-permisionarios",
        Title = "Directorio Maestro de Transportistas Permisionarios / Hombres-Camión",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("BusinessName", "Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("CommercialName", "Nombre Comercial", "string", null, true, "left"),
        new BrowserColumnDto("TaxIdRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("CarrierType", "Tipo de Transportista", "string", null, true, "center"),
        new BrowserColumnDto("SctPermitNumber", "Permiso SCT", "string", null, true, "center"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "left"),
        new BrowserColumnDto("CommissionPercentage", "% Comisión", "number", "0.00'%'", true, "right"),
        new BrowserColumnDto("RequiresCtpatCertification", "Seguridad", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Razón Social, RFC o Código", "text"),
        new BrowserFilterDto("carrierType", "Tipo Transportista", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_Propietario_Select_v8"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-addendas-corporativas",
        Title = "Auditoría de Inyección de Addendas Corporativas EDI / XML",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CartaPorteDocumentId", "ID Carta Porte", "number", null, true, "center"),
        new BrowserColumnDto("AddendaType", "Tipo Addenda", "string", null, true, "center"),
        new BrowserColumnDto("CustomerIdentifier", "Identificador Cliente", "string", null, true, "center"),
        new BrowserColumnDto("VendorNumber", "No. Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("PurchaseOrderNumber", "Orden Compra (P.O.)", "string", null, true, "center"),
        new BrowserColumnDto("DeliveryRemisionNumber", "Remisión / Entrega", "string", null, true, "center"),
        new BrowserColumnDto("DistributionCenterCedis", "CEDIS / Tienda", "string", null, true, "center"),
        new BrowserColumnDto("IsValidatedAgainstSchema", "Validada", "boolean", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Inyección", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por P.O., Proveedor o Remisión", "text"),
        new BrowserFilterDto("addendaType", "Tipo Addenda", "text")
        }
        },
        storedProcedure: "stp_AddendasCorporativas_Grid_v1"
        );
    }
}
