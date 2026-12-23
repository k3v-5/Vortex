using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-fraude-comedor",
        Title = "Auditoría de Fraude y Consumos Duplicados en Comedor",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ConsumptionFolio", "Folio Consumo", "string", null, true, "center"),
        new BrowserColumnDto("DiningFacilityName", "Comedor / Patio", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("ConsumptionDateUtc", "Fecha / Hora", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ServiceType", "Turno", "string", null, true, "center"),
        new BrowserColumnDto("TotalMealCost", "Costo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FraudAlertReason", "Causa de Alerta", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_ComedorFraude_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-dotaciones-uniformes",
        Title = "Bitácora Histórica de Dotaciones de Uniformes y EPP a Colaboradores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Dotación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("IssuanceDate", "Fecha Entrega", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("IssuanceType", "Tipo Dotación", "string", null, true, "center"),
        new BrowserColumnDto("DeliveryYard", "Patio de Entrega", "string", null, true, "left"),
        new BrowserColumnDto("TotalPieces", "Piezas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalValue", "Valor Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeSignatureAcuse", "Token Acuse", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("IssuanceType", "Tipo de Dotación", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_DotacionesUniformes_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "devoluciones-uniformes-baja",
        Title = "Actas de Devolución e Inspección de Prendas e Insignias (Bajas / Finiquito)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Acta", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("ReturnDate", "Fecha Devolución", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Reason", "Motivo Devolución", "string", null, true, "center"),
        new BrowserColumnDto("TotalItemsExpected", "Esperadas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalItemsReturned", "Devueltas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalItemsMissingOrDamaged", "Faltantes / Daño", "number", "#,##0", true, "right"),
        new BrowserColumnDto("PenaltyDeductionAmount", "Retención Nómina", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsPayrollDeductionAuthorized", "Autorizado Nómina", "boolean", null, true, "center"),
        new BrowserColumnDto("SecurityDisposition", "Disposición Insignias", "string", null, true, "center"),
        new BrowserColumnDto("InspectorUserId", "Inspector", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Reason", "Motivo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_DevolucionesUniformes_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "uniformes-costo-nomina",
        Title = "Reporte de Deducciones de Prendas y EPP Imputables a Nómina y Finiquito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Acta", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("ReturnDate", "Fecha Devolución", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalItemsMissingOrDamaged", "Prendas Faltantes", "number", "#,##0", true, "right"),
        new BrowserColumnDto("PenaltyDeductionAmount", "Monto a Deducir", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsPayrollDeductionAuthorized", "Estatus Deducción", "boolean", null, true, "center"),
        new BrowserColumnDto("InspectorUserId", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("Remarks", "Observaciones", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("OnlyPendingAuthorization", "Solo Pendientes de Autorizar", "boolean", DefaultValue: "false")
        }
        },
        storedProcedure: "stp_UniformesCostoNomina_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-cursos-capacitacion",
        Title = "Catálogo y Programación de Cursos de Capacitación Técnica y Normativa STPS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CourseCode", "Código Curso", "string", null, true, "left"),
        new BrowserColumnDto("CourseName", "Nombre del Curso", "string", null, true, "left"),
        new BrowserColumnDto("StandardTopicNorm", "Norma Oficial", "string", null, true, "center"),
        new BrowserColumnDto("Modality", "Modalidad", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledStartDateUtc", "Fecha Inicio", "date", null, true, "center"),
        new BrowserColumnDto("ScheduledEndDateUtc", "Fecha Fin", "date", null, true, "center"),
        new BrowserColumnDto("TotalDurationHours", "Horas Totales", "number", null, true, "right"),
        new BrowserColumnDto("InstructorName", "Instructor / Agente", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Cursos_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inscripciones-asistencias-cursos",
        Title = "Control de Participantes, Asistencia y Evaluaciones de Cursos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CourseName", "Curso", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("AttendedSessionsCount", "Sesiones Asistidas", "number", null, true, "center"),
        new BrowserColumnDto("AttendancePercentage", "% Asistencia", "number", null, true, "right"),
        new BrowserColumnDto("EvaluationScore", "Calificación", "number", null, true, "right"),
        new BrowserColumnDto("HasPassedCourse", "Acreditado", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus Inscripción", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Cursos_Asistentes_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "padron-afiliacion-imss",
        Title = "Padrón General de Seguridad Social IMSS y Expedientes Afiliatorios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("FullName", "Nombre Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Nss", "NSS (11 Dígitos)", "string", null, true, "center"),
        new BrowserColumnDto("Curp", "CURP", "string", null, true, "center"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("EmployerRegistrationNumber", "Registro Patronal", "string", null, true, "center"),
        new BrowserColumnDto("DailySalary", "Salario Diario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IntegrationFactor", "Factor Integración", "number", "0.0000", true, "right"),
        new BrowserColumnDto("BaseContributionSalary", "SBC Diario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RiskClass", "Clase RT", "string", null, true, "center"),
        new BrowserColumnDto("AffiliationStatus", "Estatus IMSS", "string", null, true, "center"),
        new BrowserColumnDto("HasActiveDisability", "Incapacidad Activa", "boolean", null, true, "center"),
        new BrowserColumnDto("HasInfonavitCredit", "INFONAVIT", "boolean", null, true, "center"),
        new BrowserColumnDto("HasFonacotCredit", "FONACOT", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (Nombre, NSS, CURP, No. Emp)", "text"),
        new BrowserFilterDto("affiliationStatus", "Estatus Afiliación", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("riskClass", "Clase Riesgo Trabajo", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_TrabajadoresPendientesAltaIMSS_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-movimientos-idse",
        Title = "Bitácora de Movimientos Afiliatorios IDSE / SUA (Altas, Bajas y Modificaciones)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BatchNumber", "Lote IDSE", "string", null, true, "center"),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("FullName", "Nombre Empleado", "string", null, true, "left"),
        new BrowserColumnDto("Nss", "NSS", "string", null, true, "center"),
        new BrowserColumnDto("EffectiveDateUtc", "Fecha Efectiva", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("NewBaseContributionSalary", "Nuevo SBC", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SeparationReason", "Causa Baja LFT", "string", null, true, "left"),
        new BrowserColumnDto("IdseFolio", "Folio IDSE", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Transmisión", "string", null, true, "center"),
        new BrowserColumnDto("TransmissionDateUtc", "Fecha Transmisión", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (Lote, Folio, NSS, Nombre)", "text"),
        new BrowserFilterDto("movementType", "Tipo Movimiento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("status", "Estatus Lote", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TrabajadoresMovimientosIMSS_Insert"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-incapacidades-medicas",
        Title = "Control Integral de Certificados de Incapacidad Médica IMSS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CertificateFolio", "Folio Certificado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("FullName", "Nombre Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Nss", "NSS", "string", null, true, "center"),
        new BrowserColumnDto("DisabilityBranch", "Rama Incapacidad", "string", null, true, "center"),
        new BrowserColumnDto("RiskType", "Tipo Riesgo / Secuela", "string", null, true, "center"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("AuthorizedDays", "Días Autorizados", "number", null, true, "center"),
        new BrowserColumnDto("SubsidyPercentage", "% Subsidio IMSS", "number", "0'%'", true, "right"),
        new BrowserColumnDto("CompanyAbsorbedDays", "Días Absorbidos Patrón", "number", null, true, "center"),
        new BrowserColumnDto("CompanyAbsorbedAmount", "Importe Absorbido Patrón", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Incapacidad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (Folio, NSS, Nombre)", "text"),
        new BrowserFilterDto("disabilityBranch", "Rama Incapacidad", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("status", "Estatus Certificado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TrabajadoresIncapacidades_Guarda"
        );
    }
}
