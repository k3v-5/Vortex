using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-alertas-geocercas",
        Title = "Bitácora de Alertas de Seguridad y Geocercas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TimestampUtc", "Fecha/Hora", "date", "yyyy-MM-dd HH:mm:ss", true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("AlertType", "Tipo Alerta", "string", null, true, "center"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("GeofenceName", "Geocerca Involucrada", "string", null, true, "left"),
        new BrowserColumnDto("SpeedKmH", "Velocidad (km/h)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("Message", "Mensaje de Incidencia", "string", null, true, "left"),
        new BrowserColumnDto("IsAcknowledged", "Atendida", "boolean", null, true, "center"),
        new BrowserColumnDto("AcknowledgedBy", "Operador Monitoreo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Severity", "Severidad", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("AlertType", "Tipo de Alerta", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("IsAcknowledged", "Estatus Atención", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Alertas_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-seguros-vehiculares",
        Title = "Monitor y Control de Vencimiento de Pólizas de Seguro Vehicular",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InsuranceCompanyName", "Aseguradora", "string", null, true, "left"),
        new BrowserColumnDto("PolicyNumber", "No. Póliza", "string", null, true, "center"),
        new BrowserColumnDto("EndorsementNumber", "Endoso", "string", null, true, "center"),
        new BrowserColumnDto("UnitNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("CoverageType", "Tipo Cobertura", "string", null, true, "center"),
        new BrowserColumnDto("EffectiveStartDateUtc", "Inicio Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EffectiveEndDateUtc", "Fin Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("InsuredAmount", "Suma Asegurada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPremium", "Prima Neta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PolicyStatus", "Estatus Póliza", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("PolicyStatus", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("InsuranceCompanyName", "Aseguradora", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_SegurosUnidades_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-fisicomecanicas-nom068",
        Title = "Inspecciones Físico-Mecánicas de Unidades (Físico-Mecánica-SCT-2-2014)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TractorCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("TrailerCode", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("TotalPointsInspected", "Puntos Evaluados", "number", null, true, "center"),
        new BrowserColumnDto("PassedPoints", "Aprobados", "number", null, true, "center"),
        new BrowserColumnDto("FailedPoints", "Fallas", "number", null, true, "center"),
        new BrowserColumnDto("ResultStatus", "Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("PassedNom068", "Aprobó Físico-Mecánica", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ResultStatus", "Dictamen", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_InspeccionesNom068_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-seguridad-ctpat",
        Title = "Inspecciones de Seguridad Antiterrorista Seguridad (17 Puntos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TractorCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("TrailerOrContainerCode", "Remolque / Contenedor", "string", null, true, "center"),
        new BrowserColumnDto("ContainerType", "Tipo Contenedor", "string", null, true, "center"),
        new BrowserColumnDto("SealNumberIso17712", "Sello ISO 17712", "string", null, true, "center"),
        new BrowserColumnDto("VvttMethodVerified", "Método VVTT", "boolean", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("InspectorName", "Inspector Seguridad", "string", null, true, "left"),
        new BrowserColumnDto("PointsCompliant", "Puntos Conformes (de 17)", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("SecurityAlertDispatched", "Alerta Seguridad", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_InspeccionesCtpat_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "expediente-documental-proveedores",
        Title = "Expediente Digital y Cumplimiento de Proveedores (Opinión 32-D, CSF, Seguridad)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("DocumentType", "Tipo Documento", "string", null, true, "center"),
        new BrowserColumnDto("DocumentFolio", "Folio Documental", "string", null, true, "center"),
        new BrowserColumnDto("FileName", "Archivo Digital", "string", null, true, "left"),
        new BrowserColumnDto("IssueDate", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ExpiryDate", "Fecha Vencimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("VerificationStatus", "Estatus Validación", "string", null, true, "center"),
        new BrowserColumnDto("VerifiedBy", "Auditado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DocumentType", "Tipo Documento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("VerificationStatus", "Estatus Validación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ExpedienteDocumentalProveedores_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-fisico-mecanicas-nom068",
        Title = "Inspecciones Físico-Mecánicas de Unidades (Físico-Mecánica-SCT & Previa al Viaje)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InspectionFolio", "Folio Inspección", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("InspectionType", "Tipo Inspección", "string", null, true, "center"),
        new BrowserColumnDto("OverallResult", "Resultado Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("IsOutOfService", "Fuera de Servicio", "boolean", null, true, "center"),
        new BrowserColumnDto("MaintenanceOrderId", "Orden Taller", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("InspectionType", "Tipo Inspección", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("OverallResult", "Resultado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_SeguimientoFormatoInspeccion_UnidadesPreviaViaje_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tags-telepeaje-unidades",
        Title = "Asignación y Control de Tags de Telepeaje Vehicular (IAVE/PASE/TeleVía)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TagSerialNumber", "Número de Serie Tag", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad Asignada", "string", null, true, "center"),
        new BrowserColumnDto("Provider", "Proveedor Tag", "string", null, true, "center"),
        new BrowserColumnDto("Modality", "Modalidad", "string", null, true, "center"),
        new BrowserColumnDto("CurrentBalance", "Saldo Actual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MinimumBalanceAlert", "Alerta Saldo Mínimo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AssignedAtUtc", "Fecha Asignación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Provider", "Proveedor", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Modality", "Modalidad", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TagsTelepeaje_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "telemetria-descargas-ecm",
        Title = "Ingesta Telemática ECM y Diagnóstico Continuo J1939",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("IngestionTimestampUtc", "Fecha Ingesta", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("OdometerKm", "Odómetro ECM (km)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("EngineHours", "Horas Motor", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("InstantFuelEconomyKmPerLiter", "Rendimiento (km/l)", "number", "0.00", true, "center"),
        new BrowserColumnDto("DefLevelPercentage", "Nivel Urea DEF (%)", "number", "0.0%", true, "center"),
        new BrowserColumnDto("EngineCoolantTempCelsius", "Temp. Motor (°C)", "number", "0.0", true, "center"),
        new BrowserColumnDto("EngineOilPressurePsi", "Presión Aceite (PSI)", "number", "0.0", true, "center"),
        new BrowserColumnDto("ActiveDtcCount", "DTCs Activos", "number", null, true, "center"),
        new BrowserColumnDto("TelematicsProvider", "Proveedor GPS", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Diagnóstico", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("UnitEconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TelemetriaDescargasECM_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-milimetraje-llantas",
        Title = "Bitácora de Inspecciones Físicas en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "date", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("InspectionYardLocation", "Patio", "string", null, true, "left"),
        new BrowserColumnDto("OuterTreadDepthMm", "Ext (mm)", "number", "0.0", true, "right"),
        new BrowserColumnDto("CenterTreadDepthMm", "Centro (mm)", "number", "0.0", true, "right"),
        new BrowserColumnDto("InnerTreadDepthMm", "Int (mm)", "number", "0.0", true, "right"),
        new BrowserColumnDto("AverageTreadDepthMm", "Promedio (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("MeasuredPressurePsi", "Presión (PSI)", "number", "#,##0 PSI", true, "right"),
        new BrowserColumnDto("WearPattern", "Patrón Desgaste", "string", null, true, "center"),
        new BrowserColumnDto("DetectedDamageType", "Daño Físico", "string", null, true, "left"),
        new BrowserColumnDto("WearSeverityLamp", "Semáforo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("WearSeverityLamp", "Semáforo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("InspectionYardLocation", "Patio", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_InspeccionesLlantas_Browser_v1"
        );
    }
}
