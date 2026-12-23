using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-activos-depreciacion",
        Title = "Monitor de Activos Fijos y Depreciación Fiscal LISR Art. 34",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssetCode", "Código Activo", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción del Activo", "string", null, true, "left"),
        new BrowserColumnDto("AssetType", "Tipo de Activo", "string", null, true, "center"),
        new BrowserColumnDto("AcquisitionDateUtc", "Fecha Adquisición", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("OriginalAcquisitionCost", "Costo MOI", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ResidualValue", "Valor Rescate", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AnnualDepreciationRate", "Tasa Anual %", "number", "0.00%", true, "right"),
        new BrowserColumnDto("AccumulatedDepreciation", "Depreciación Acum.", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentBookValue", "Valor en Libros", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("AssetType", "Tipo de Activo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ActivoFijo_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-convenios-venta",
        Title = "Monitor de Convenios Comerciales y Contratos Marco",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("AgreementType", "Tipo Contrato", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("CreditDays", "Días Crédito", "number", null, true, "center"),
        new BrowserColumnDto("EffectiveStartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EffectiveEndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BaseDieselPrice", "Diésel Base", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LayoverHourlyRate", "Costo Estadía/Hr", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Currency", "Moneda", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_ConveniosVenta_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dictamenes-verificacion-uva-nom068",
        Title = "Dictámenes y Hologramas de Verificación Físico-Mecánica UVA (SICT)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InspectionFolio", "Folio Inspección", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("UvaDictamenFolio", "Folio Dictamen UVA", "string", null, true, "center"),
        new BrowserColumnDto("UvaVerificationCenter", "Centro Verificación Autorizado", "string", null, true, "left"),
        new BrowserColumnDto("UvaHologramNumber", "No. Holograma SICT", "string", null, true, "center"),
        new BrowserColumnDto("UvaValidityExpirationDateUtc", "Vigencia Dictamen", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("OverallResult", "Dictamen", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("EconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("UvaVerificationCenter", "Centro Verificación", "text")
        }
        },
        storedProcedure: "stp_DictamenesUvaNOM068_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "deducciones-descuentos-liquidacion",
        Title = "Deducciones, Anticipos y Descuentos de Liquidación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DeductionType", "Tipo Deducción", "string", null, true, "left"),
        new BrowserColumnDto("Description", "Concepto de Descuento", "string", null, true, "left"),
        new BrowserColumnDto("Amount", "Monto Deducción", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SatDeductionCode", "Clave SAT", "string", null, true, "center"),
        new BrowserColumnDto("IsFiscalDeduction", "Deducción Fiscal", "boolean", null, true, "center"),
        new BrowserColumnDto("SourceReferenceFolio", "Folio Origen (Anticipo/Vale)", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DeductionType", "Tipo Descuento", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_LiquidacionDeducciones_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "siniestros-viales-reportados",
        Title = "Siniestros Viales, Colisiones y Eventos de Carretera",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InsuranceReportNumber", "No. Reporte Cabina", "string", null, true, "center"),
        new BrowserColumnDto("IncidentDateUtc", "Fecha Incidente", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("SiniestroType", "Tipo Siniestro", "string", null, true, "center"),
        new BrowserColumnDto("HighwayLocation", "Ubicación Carretera", "string", null, true, "left"),
        new BrowserColumnDto("ClaimSeverity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("LegalProcessStatus", "Estatus Legal", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("SiniestroType", "Tipo Siniestro", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("LegalProcessStatus", "Estatus Legal", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_SiniestrosViales_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dictamenes-ajustador-siniestros",
        Title = "Dictámenes Técnicos y Evaluaciones de Ajustador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccidentSiniestroRecordId", "ID Siniestro", "number", null, true, "center"),
        new BrowserColumnDto("AdjusterFullName", "Ajustador de Seguros", "string", null, true, "left"),
        new BrowserColumnDto("InsuranceCompanyName", "Aseguradora", "string", null, true, "left"),
        new BrowserColumnDto("ResponsibilityVerdict", "Veredicto", "string", null, true, "center"),
        new BrowserColumnDto("EstimatedRepairCost", "Costo Estimado Reparación", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DeductiblePayableAmount", "Deducible Aplicable", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsTotalLoss", "Pérdida Total", "boolean", null, true, "center"),
        new BrowserColumnDto("AssessmentDateUtc", "Fecha Dictamen", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ResponsibilityVerdict", "Veredicto", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_DictamenesAjustadorSiniestros_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "indemnizaciones-recuperadas-seguro",
        Title = "Indemnizaciones y Recuperaciones Cobradas de Aseguradoras",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccidentSiniestroRecordId", "ID Siniestro", "number", null, true, "center"),
        new BrowserColumnDto("InsuranceCarrierName", "Aseguradora Pagadora", "string", null, true, "left"),
        new BrowserColumnDto("PaymentConcept", "Concepto Pago", "string", null, true, "left"),
        new BrowserColumnDto("IndemnifiedGrossAmount", "Monto Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DeductibleSubtractedAmount", "Deducible Descontado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetRecoveredAmount", "Neto Cobrado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BankReferenceTrackingNumber", "Clave Rastreo SPEI", "string", null, true, "center"),
        new BrowserColumnDto("PaymentDateUtc", "Fecha Pago", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("InsuranceCarrierName", "Aseguradora", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_IndemnizacionesRecuperadasSeguro_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "manifiestos-crossdock-hubs",
        Title = "Manifiestos y Consolidación Cross-Docking en Hubs Logísticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("HubManifestFolio", "Folio Manifiesto", "string", null, true, "center"),
        new BrowserColumnDto("SourceHubWarehouseName", "Hub Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationHubWarehouseName", "Hub Destino", "string", null, true, "left"),
        new BrowserColumnDto("InboundArrivalDateUtc", "Fecha Arribo", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SortingDockNumber", "Andén Clasif.", "string", null, true, "center"),
        new BrowserColumnDto("OutboundLoadingDockNumber", "Andén Salida", "string", null, true, "center"),
        new BrowserColumnDto("TotalConsolidatedPackages", "Total Bultos", "number", null, true, "right"),
        new BrowserColumnDto("TotalConsolidatedWeightKg", "Peso Total (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("SupervisorEmployeeName", "Supervisor Hub", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus Consolidación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Hub", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CrossDockHubs_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "consultas-medicas-recetas",
        Title = "Consultas Médicas Ocupacionales en Planta y Prescripción",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PrescriptionFolio", "Folio Consulta", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Paciente / Empleado", "string", null, true, "left"),
        new BrowserColumnDto("ConsultationDateUtc", "Fecha Consulta", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ChiefComplaint", "Motivo Consulta", "string", null, true, "left"),
        new BrowserColumnDto("DiagnosisCie10", "Diagnóstico CIE-10", "string", null, true, "left"),
        new BrowserColumnDto("PrescribedMedications", "Tratamiento / Receta", "string", null, true, "left"),
        new BrowserColumnDto("IsSedativeDrowsinessRisk", "Riesgo Somnolencia", "boolean", null, true, "center"),
        new BrowserColumnDto("RestDaysGiven", "Días Reposo", "number", null, true, "center"),
        new BrowserColumnDto("TreatingDoctorName", "Médico Tratante", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Paciente o Diagnóstico", "text")
        }
        },
        storedProcedure: "stp_ConsultasMedicasRecetas_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "evaluaciones-cascos-renovado",
        Title = "Padrón y Evaluación Estructural de Cascos para Renovado Precurado",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EvaluationFolio", "Folio Evaluación", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Neumático", "string", null, true, "center"),
        new BrowserColumnDto("DotSerialNumber", "Código DOT", "string", null, true, "center"),
        new BrowserColumnDto("AccumulatedRetreadCycles", "Ciclos Previos", "number", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("RetreadPlantName", "Planta Renovado", "string", null, true, "left"),
        new BrowserColumnDto("EvaluationVerdict", "Veredicto", "string", null, true, "center"),
        new BrowserColumnDto("AppliedTreadModelTarget", "Banda Asignada", "string", null, true, "left"),
        new BrowserColumnDto("EstimatedCasingSalvageValue", "Valor Casco ($)", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Neumático o Planta", "text"),
        new BrowserFilterDto("EvaluationVerdict", "Veredicto", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_EvaluacionesCascos_Browser_v1"
        );
    }
}
