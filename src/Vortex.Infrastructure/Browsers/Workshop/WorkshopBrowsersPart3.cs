using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "analisis-desgaste-por-eje",
        Title = "Análisis Milimétrico de Desgaste por Eje y Diagnóstico Mecánico (TMC RP 216)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AnalysisFolio", "Folio Análisis", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("AxleNumber", "No. Eje", "number", null, true, "center"),
        new BrowserColumnDto("AxleType", "Tipo Eje", "string", null, true, "center"),
        new BrowserColumnDto("UnitOdometerKm", "Odómetro (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("AnalysisDateUtc", "Fecha Evaluación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EvaluatedBySpecialist", "Especialista", "string", null, true, "left"),
        new BrowserColumnDto("LeftWearDeltaMm", "Δ Izquierda (mm)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("RightWearDeltaMm", "Δ Derecha (mm)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("CrossAxleDeltaMm", "Δ Cruzado (mm)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MechanicalDiagnostic", "Diagnóstico Geometría", "string", null, true, "center"),
        new BrowserColumnDto("RecommendedAction", "Acción Sugerida", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Unidad", "text"),
        new BrowserFilterDto("MechanicalDiagnostic", "Diagnóstico", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("AxleType", "Tipo Eje", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AnalisisDesgasteEje_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "matriz-acuerdos-sla-clientes",
        Title = "Matriz de Acuerdos de Nivel de Servicio (SLA) y Penalizaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio Acuerdo SLA", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerCode", "Código Cliente", "string", null, true, "center"),
        new BrowserColumnDto("GracePeriodMinutes", "Tolerancia Gracia (min)", "number", null, true, "center"),
        new BrowserColumnDto("PenaltyPerHour", "Penalización / Hora ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MaximumPenaltyCap", "Tope Máximo ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ExemptOnForceMajeure", "Exención Fuerza Mayor", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresPoliceReportForExemption", "Requiere Acta GN/Policía", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Estatus SLA", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("IsActive", "Activo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AcuerdosIncidencias_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-movimientos-patio",
        Title = "Reporte Ejecutivo de Productividad y Dwell Time en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("YardName", "Patio", "string", null, true, "left"),
        new BrowserColumnDto("SlotNumber", "Bahía / Rampa", "string", null, true, "center"),
        new BrowserColumnDto("BlockZone", "Zona / Bloque", "string", null, true, "center"),
        new BrowserColumnDto("OccupancyStatus", "Ocupación", "string", null, true, "center"),
        new BrowserColumnDto("CurrentTrailerEconomicNumber", "Remolque Actual", "string", null, true, "center"),
        new BrowserColumnDto("DwellTimeMinutes", "Permanencia (min)", "number", null, true, "right"),
        new BrowserColumnDto("IsDwellTimeExceeded", "Sobre-Estadía", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Filtrar por Rampa o Remolque", "text"),
        new BrowserFilterDto("OccupancyStatus", "Ocupación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteMovimientosPatios_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-llantas-patio",
        Title = "Catálogo Maestro e Inventario de Neumáticos en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("DotSerialNumber", "Serie DOT", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("SizeSpecification", "Medida", "string", null, true, "center"),
        new BrowserColumnDto("TireCondition", "Condición", "string", null, true, "center"),
        new BrowserColumnDto("YardLocationCode", "Patio", "string", null, true, "center"),
        new BrowserColumnDto("CurrentRackPosition", "Rack/Ubicación", "string", null, true, "center"),
        new BrowserColumnDto("TreadDepthMm", "Milimetraje (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("PressurePsi", "Presión (PSI)", "number", "0.0 PSI", true, "right"),
        new BrowserColumnDto("PurchaseCost", "Costo Compra", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccumulatedCost", "Costo Acumulado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("YardLocationCode", "Patio", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Llantas_Patio_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-rotaciones-llantas",
        Title = "Control de Rotaciones Preventivas y Calibración de Torque",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RotationFolio", "Folio Rotación", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad Vehicular", "string", null, true, "center"),
        new BrowserColumnDto("RotationDateUtc", "Fecha Rotación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("OdometerKm", "Odómetro (km)", "number", "#,##0 km", true, "right"),
        new BrowserColumnDto("RotationTechnicianName", "Técnico Especialista", "string", null, true, "left"),
        new BrowserColumnDto("YardLocationCode", "Patio Maniobras", "string", null, true, "center"),
        new BrowserColumnDto("RotationPattern", "Patrón Rotación", "string", null, true, "center"),
        new BrowserColumnDto("WheelBalancingCompleted", "Balanceo Hecho", "boolean", null, true, "center"),
        new BrowserColumnDto("AppliedTorqueFootPounds", "Torque Tuercas (lb-ft)", "number", "0.0 lb-ft", true, "right"),
        new BrowserColumnDto("TotalTiresRotated", "Llantas Rotadas", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("UnitEconomicNumber", "Económico Unidad", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RotacionLlantas_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-llantas-desmontar",
        Title = "Monitor Predictivo de Llantas por Desmontar Físico-Mecánica / Eficiencia",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("AxleType", "Eje", "string", null, true, "center"),
        new BrowserColumnDto("AverageTreadDepthMm", "Milimetraje (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("WearStatusLamp", "Semáforo", "string", null, true, "center"),
        new BrowserColumnDto("IrregularWearType", "Tipo Desgaste", "string", null, true, "center"),
        new BrowserColumnDto("ActionTaken", "Acción Recomendada", "string", null, true, "left"),
        new BrowserColumnDto("InspectionDateUtc", "Última Medición", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("AxleType", "Tipo de Eje", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_LlantasPorDesmontar_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "recepcion-llantas-renovadas",
        Title = "Control de Recepción de Neumáticos Renovados e Inspección",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("OrderFolio", "Folio Renovado", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("RetreadPlantName", "Planta Renovado", "string", null, true, "left"),
        new BrowserColumnDto("ReceptionDateUtc", "Fecha Recepción", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ReceptionQualityInspector", "Inspector Calidad", "string", null, true, "left"),
        new BrowserColumnDto("PostRetreadTreadDepthMm", "Milimetraje Nuevo (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("RetreadCost", "Costo Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("WarrantyPeriodMonths", "Garantía (Meses)", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Inspección", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RecepcionLlantasRenovadas_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bajas-desecho-llantas",
        Title = "Dictámenes Técnicos de Baja Definitiva y Scrap de Neumáticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ScrapFolio", "Folio Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("DotSerialNumber", "Serie DOT", "string", null, true, "center"),
        new BrowserColumnDto("DisposalDateUtc", "Fecha Dictamen", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("CertifiedTechnicianName", "Técnico Emisor", "string", null, true, "left"),
        new BrowserColumnDto("AuthorizingManagerName", "Gerente Autorizador", "string", null, true, "left"),
        new BrowserColumnDto("DamageClassification", "Clasificación Falla", "string", null, true, "center"),
        new BrowserColumnDto("FinalTreadDepthMm", "Milimetraje Final", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("AccumulatedTotalKm", "Km Acumulados", "number", "#,##0 km", true, "right"),
        new BrowserColumnDto("EcologicalDisposalCertificateNumber", "Certificado Ecológico", "string", null, true, "center"),
        new BrowserColumnDto("ScrapRecyclingFacilityName", "Planta Recicladora", "string", null, true, "left"),
        new BrowserColumnDto("SalvageRecoveryAmount", "Valor Residual Recuperado", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DamageClassification", "Clasificación de Daño", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_LlantasDeshechoBaja_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "prestamos-autoriza",
        Title = "Bandeja de Autorización Ejecutiva de Préstamos al Personal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Préstamo", "string", null, true, "center"),
        new BrowserColumnDto("PromissoryNoteNumber", "No. Pagaré", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("EmployeePosition", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("LoanAgreementTypeName", "Tipo / Convenio", "string", null, true, "left"),
        new BrowserColumnDto("PrincipalAmount", "Monto Solicitado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AnnualInterestRatePercentage", "Tasa Interés", "number", "0.0%", true, "center"),
        new BrowserColumnDto("TotalAmountPayable", "Total a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalInstallments", "Parcialidades", "number", null, true, "center"),
        new BrowserColumnDto("InstallmentAmount", "Cuota Nómina", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Aprobación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "Todos"),
        new BrowserFilterDto("filtro", "Buscar por Folio / Colaborador", "text")
        }
        },
        storedProcedure: "Stp_TipoPrestamoTrabajadorAutoriza_v1"
        );
    }
}
