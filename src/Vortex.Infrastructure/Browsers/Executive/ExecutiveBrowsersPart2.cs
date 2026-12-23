using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-recolecciones-pedido",
        Title = "Seguimiento y Torre de Control de Recolecciones Primera Milla",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PickupFolio", "Folio Recolección", "string", null, true, "center"),
        new BrowserColumnDto("CustomerBusinessName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("OriginAddress", "Origen Recolección", "string", null, true, "left"),
        new BrowserColumnDto("ContactPerson", "Contacto", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledPickupDateUtc", "Fecha Programada", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("AssignedDriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("AssignedTractorEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("TotalPackagesCount", "Bultos", "number", null, true, "right"),
        new BrowserColumnDto("TotalGrossWeightKg", "Peso Bruto (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o Dirección", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RecoleccionesPedido_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-toxicologico-antidoping",
        Title = "Control Toxicológico, Antidoping y Alcoholimetría Horas de Servicio / DOT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TestFolio", "Folio Prueba", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Reason", "Motivo de Examen", "string", null, true, "center"),
        new BrowserColumnDto("TestType", "Tipo de Panel", "string", null, true, "center"),
        new BrowserColumnDto("TestDateUtc", "Fecha Prueba", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BreathAlcoholLevel", "Alcohol Aliento (mg/L)", "number", "#,##0.0000", true, "right"),
        new BrowserColumnDto("IsAlcoholNegative", "Alcoholemia Negativa", "boolean", null, true, "center"),
        new BrowserColumnDto("ResultStatus", "Resultado Toxicológico", "string", null, true, "center"),
        new BrowserColumnDto("CertifiedLaboratoryName", "Laboratorio", "string", null, true, "left"),
        new BrowserColumnDto("AdministrativeAction", "Acción Dictaminada", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Operador o Laboratorio", "text"),
        new BrowserFilterDto("status", "Resultado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ControlToxicologico_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-verificaciones-ambientales",
        Title = "Bitácora Oficial de Verificación Ambiental y Opacidad NOM-045",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("VerificationCertificateFolio", "Certificado / Folio", "string", null, true, "center"),
        new BrowserColumnDto("VerificationPeriod", "Periodo", "string", null, true, "center"),
        new BrowserColumnDto("HologramType", "Holograma", "string", null, true, "center"),
        new BrowserColumnDto("TestDateUtc", "Fecha Prueba", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ValidToUtc", "Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SmokeAbsorptionCoefficientK", "Coeficiente k (m^-1)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("SmokeOpacityPercentage", "Opacidad %", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("VerificationCenterName", "Verificentro", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Unidad o Verificentro", "text"),
        new BrowserFilterDto("status", "Estatus Dictamen", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_VerificacionesAmbientales_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-transporte-limpio-smartway",
        Title = "Auditoría de Sustentabilidad y Programa Transporte Limpio / EPA Eficiencia",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssessmentYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("ProgramType", "Programa", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("AverageFuelEfficiencyKmPerLiter", "Rendimiento (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("CarbonIntensityGramsCo2PerTonKm", "Intensidad (g CO2/t-km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("AwardLevel", "Galardón", "string", null, true, "center"),
        new BrowserColumnDto("AwardScore", "Puntaje", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("HasTrailerSideSkirts", "Faldones", "boolean", null, true, "center"),
        new BrowserColumnDto("HasSpeedGovernor", "Gobernador", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Unidad o Notas", "text"),
        new BrowserFilterDto("year", "Año Evaluación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TransporteLimpioEficiencia_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-hologramas-emisiones",
        Title = "Auditoría y Padrón de Hologramas Ambientales SEMARNAT / CAMe",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("VerificationCertificateFolio", "Certificado", "string", null, true, "center"),
        new BrowserColumnDto("HologramType", "Tipo Holograma", "string", null, true, "center"),
        new BrowserColumnDto("ValidFromUtc", "Inicio Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ValidToUtc", "Vencimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("LocationState", "Entidad Federativa", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Unidad o Certificado", "text"),
        new BrowserFilterDto("hologram", "Tipo Holograma", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_HologramasAmbientales_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-renovado-cascos",
        Title = "Órdenes de Renovado y Trazabilidad de Cascos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("OrderFolio", "Folio Orden", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("DotSerialNumber", "Serie DOT", "string", null, true, "center"),
        new BrowserColumnDto("RetreadPlantName", "Planta Renovadora", "string", null, true, "left"),
        new BrowserColumnDto("ShipmentDateUtc", "Fecha Envío", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ShipmentGuideNumber", "No. Guía Envío", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedRetreadTreadPattern", "Dibujo Banda", "string", null, true, "left"),
        new BrowserColumnDto("RetreadCycleIndex", "Ciclo (R1/R2/R3)", "string", null, true, "center"),
        new BrowserColumnDto("RetreadCost", "Costo Renovado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("RetreadPlantName", "Planta Renovadora", "text")
        }
        },
        storedProcedure: "stp_EnvioCascosRenovado_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-finiquitos-liquidaciones",
        Title = "Bitácora General de Finiquitos y Liquidaciones Laborales LFT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("TerminationType", "Causa de Separación", "string", null, true, "center"),
        new BrowserColumnDto("DailyBaseSalary", "Salario Diario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("GrossSeveranceAmount", "Importe Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ExemptSeveranceAmount", "Exención SAT", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsrWithholdingAmount", "Retención ISR", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetSeveranceAmountToPay", "Neto a Dispersar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("TerminationType", "Causa de Baja", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Finiquitos_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-indemnizaciones-departamento",
        Title = "Reporte Consolidado de Indemnizaciones y Finiquitos por Departamento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("ConstitutionalIndemnityAmount", "Indemnización 90 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SeniorityIndemnityAmount", "20 Días x Año", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SeniorityPremiumAmount", "Prima Antigüedad", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("GrossSeveranceAmount", "Monto Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetSeveranceAmountToPay", "Neto Finiquito", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_FiniquitosTotalesxDepto_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-convenios-cfcrl",
        Title = "Control y Expedientes de Convenios Conciliatorios ante el CFCRL",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CfcrlBranchOffice", "Delegación CFCRL", "string", null, true, "left"),
        new BrowserColumnDto("ConciliatorOfficialName", "Funcionario Conciliador", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledAudienciaUtc", "Fecha Audiencia", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("RatificationStatus", "Estatus Ratificación", "string", null, true, "center"),
        new BrowserColumnDto("DigitalSignatureToken", "Token Firma Digital", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("RatificationStatus", "Estatus Ratificación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ConveniosCFCRL_SelectBrowser_v1"
        );
    }
}
