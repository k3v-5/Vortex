using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-seguridad-ctpat-17puntos",
        Title = "Inspecciones de Seguridad Seguridad / 17 Puntos (Contenedores y Cajas)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SecurityInspectionFolio", "Folio Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque / Caja", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("InspectorName", "Inspector Certificado", "string", null, true, "left"),
        new BrowserColumnDto("SecuritySealNumber", "No. Sello ISO 17712", "string", null, true, "center"),
        new BrowserColumnDto("SecuritySealIntact", "Sello Intacto", "boolean", null, true, "center"),
        new BrowserColumnDto("HiddenCompartmentsDetected", "Compartimento Oculto", "boolean", null, true, "center"),
        new BrowserColumnDto("All17PointsPassed", "17 Puntos OK", "boolean", null, true, "center"),
        new BrowserColumnDto("InspectionVerdict", "Veredicto Aduanal", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("InspectionVerdict", "Veredicto", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("All17PointsPassed", "17 Puntos", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_GetAll_InspeccionCaja"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "plantillas-checklist-operativo",
        Title = "Plantillas Dinámicas de Checklist de Seguridad y Mantenimiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TemplateCode", "Código Plantilla", "string", null, true, "center"),
        new BrowserColumnDto("TemplateName", "Nombre de Plantilla", "string", null, true, "left"),
        new BrowserColumnDto("VehicleType", "Tipo Vehículo", "string", null, true, "center"),
        new BrowserColumnDto("Version", "Versión", "string", null, true, "center"),
        new BrowserColumnDto("TotalCheckpoints", "Total Puntos", "number", null, true, "center"),
        new BrowserColumnDto("MandatoryCheckpoints", "Puntos Obligatorios", "number", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("VehicleType", "Tipo de Unidad", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CheckListCompletados_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historial-checklists-operativos",
        Title = "Historial de Checklists Operativos Ejecutados en Patio / App Móvil",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ChecklistFolio", "Folio Checklist", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("ExecutionDateUtc", "Fecha Ejecución", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ComplianceScore", "Cumplimiento (%)", "number", "0.0'%'", true, "right"),
        new BrowserColumnDto("PassedCheckpoints", "Puntos OK", "number", null, true, "center"),
        new BrowserColumnDto("FailedCheckpoints", "Puntos NG", "number", null, true, "center"),
        new BrowserColumnDto("ResultStatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ResultStatus", "Estatus Resultado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CheckListCompletado_SET"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-accesorios-seguridad",
        Title = "Catálogo Maestro de Accesorios y Equipamiento de Seguridad a Bordo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EquipmentCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentName", "Descripción del Accesorio", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("StandardQuantityRequired", "Cantidad Obligatoria", "number", null, true, "center"),
        new BrowserColumnDto("RequiresExpirationDate", "Requiere Caducidad", "boolean", null, true, "center"),
        new BrowserColumnDto("NormativeReference", "Norma de Referencia", "string", null, true, "center"),
        new BrowserColumnDto("IsMandatoryForDispatch", "Mandatorio en Despacho", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Category", "Categoría", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("IsMandatoryForDispatch", "Mandatorio", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteInspeccion_Select_DetalleAccesorios"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "solicitudes-fondos-cajachica",
        Title = "Solicitudes y Asignaciones de Fondos de Caja Chica a Custodios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FundCode", "Código Fondo", "string", null, true, "center"),
        new BrowserColumnDto("FundName", "Nombre del Fondo Fijo", "string", null, true, "left"),
        new BrowserColumnDto("CustodianFullName", "Custodio Responsable", "string", null, true, "left"),
        new BrowserColumnDto("AssignedLimitAmount", "Límite Asignado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentBalance", "Saldo Disponible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PendingReplenishmentAmount", "Por Reponer", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OperatingYardCode", "Patio Operativo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CajaChica_Movimiento_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "expedientes-formacion-escuelita",
        Title = "Expedientes de Formación Integral de Operadores Aprendices (Escuelita)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Operador Aprendiz", "string", null, true, "left"),
        new BrowserColumnDto("ProgramType", "Programa", "string", null, true, "center"),
        new BrowserColumnDto("TrainingStartDateUtc", "Fecha Inicio", "date", null, true, "center"),
        new BrowserColumnDto("ClassroomHoursCompleted", "Horas Aula", "number", null, true, "right"),
        new BrowserColumnDto("SimulatorHoursCompleted", "Horas Simulador", "number", null, true, "right"),
        new BrowserColumnDto("YardManeuverHoursCompleted", "Horas Patio", "number", null, true, "right"),
        new BrowserColumnDto("SupervisedRouteHoursCompleted", "Horas Ruta", "number", null, true, "right"),
        new BrowserColumnDto("TotalTrainingHoursCompleted", "Total Horas", "number", null, true, "right"),
        new BrowserColumnDto("IsGraduatedAndReleasedToSoloRoute", "Liberado a Ruta", "boolean", null, true, "center"),
        new BrowserColumnDto("EvaluationStatus", "Dictamen", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("programType", "Programa", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CapacitacionOperadores_Insert"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "certificaciones-dc3-vigencias",
        Title = "Bitácora de Constancias de Competencias Laborales DC-3 STPS y Acreditaciones Seguridad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CertificateFolio", "Folio DC-3", "string", null, true, "center"),
        new BrowserColumnDto("CourseName", "Curso Acreditado", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("FinalGrade", "Calificación", "number", null, true, "right"),
        new BrowserColumnDto("Result", "Resultado", "string", null, true, "center"),
        new BrowserColumnDto("IssueDateUtc", "Fecha Emisión", "date", null, true, "center"),
        new BrowserColumnDto("ExpiryDateUtc", "Fecha Vencimiento", "date", null, true, "center"),
        new BrowserColumnDto("IsCtpatEndorsed", "Aval Seguridad", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("result", "Resultado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Cursos_Asistentes_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "asignacion-accesorios-herramientas",
        Title = "Control de Resguardo y Asignación de Herramientas y Accesorios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Responsiva", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentType", "Tipo Asignación", "string", null, true, "center"),
        new BrowserColumnDto("ResponsibleSignerName", "Custodio / Responsable", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador Asignado", "string", null, true, "left"),
        new BrowserColumnDto("UnitPlateOrEco", "Unidad / Económico", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentDate", "Fecha Asignación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ExpectedReturnDate", "Fecha Devolución Prog.", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ItemsCount", "Artículos Asignados", "number", null, true, "center"),
        new BrowserColumnDto("TotalAssignedCost", "Valor Total Resguardado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DigitalSignatureHash", "Hash Firma Digital", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Responsiva", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (Folio, Colaborador, Unidad)", "text"),
        new BrowserFilterDto("assignmentType", "Tipo Asignación", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("status", "Estatus Resguardo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteAsignacionAccesorios_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-accesorios-herramientas",
        Title = "Reporte Ejecutivo y Costeo de Herramientas Asignadas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("ItemCode", "Código Artículo", "string", null, true, "center"),
        new BrowserColumnDto("ItemName", "Descripción del Activo", "string", null, true, "left"),
        new BrowserColumnDto("SerialNumber", "No. Serie / IMEI", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca / Modelo", "string", null, true, "left"),
        new BrowserColumnDto("ResponsibleSignerName", "Custodio Actual", "string", null, true, "left"),
        new BrowserColumnDto("UnitPlateOrEco", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("UnitCost", "Costo Reposición", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ConditionAtDelivery", "Condición Entrega", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Línea", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (Código, Serie, Custodio)", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteAsignacionAccesorios_Select"
        );
    }
}
