using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-prestamos-caja-ahorro",
        Title = "Control Maestro de Préstamos y Saldos Insolutos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LoanFolio", "Folio Préstamo", "string", null, true, "center"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("RequestedAmount", "Monto Solicitado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ApprovedAmount", "Monto Aprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AnnualInterestRatePercentage", "Tasa Anual (%)", "number", "0.00%", true, "center"),
        new BrowserColumnDto("TotalInterestAmount", "Total Intereses", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TermMonths", "Plazo (Meses)", "number", null, true, "center"),
        new BrowserColumnDto("BiweeklyPaymentAmount", "Pago Quincenal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentBalance", "Saldo Insoluto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CapitalRepaid", "Capital Amortizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ApprovalLevelRequired", "Nivel Aprobación", "string", null, true, "center"),
        new BrowserColumnDto("LoanStatus", "Estatus Préstamo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("LoanStatus", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ApprovalLevelRequired", "Nivel Aprobación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReportePrestamosCajadeAhorro_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizacion-prestamos-extraordinarios",
        Title = "Dictamen y Autorización de Préstamos de Caja (Comité)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LoanFolio", "Folio Préstamo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("RequestedAmount", "Monto Solicitado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RatioToSavings", "Ratio vs Ahorro", "number", "0.00x", true, "center"),
        new BrowserColumnDto("PresidentApproved", "Presidencia", "boolean", null, true, "center"),
        new BrowserColumnDto("TreasurerApproved", "Tesorería", "boolean", null, true, "center"),
        new BrowserColumnDto("OversightApproved", "Comisario", "boolean", null, true, "center"),
        new BrowserColumnDto("CommitteeSignaturesObtained", "Firmas Obtenidas", "number", null, true, "center"),
        new BrowserColumnDto("SignaturesRequired", "Firmas Requeridas", "number", null, true, "center"),
        new BrowserColumnDto("ApplicationDateUtc", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("LoanStatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("LoanStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PrestamosExtraordinariosCajaAhorro_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "beneficiarios-cuentas-ahorro",
        Title = "Padrón de Beneficiarios Legales de Cuentas de Ahorro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("FullName", "Nombre Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("Relationship", "Parentesco", "string", null, true, "center"),
        new BrowserColumnDto("AllocationPercentage", "% Asignación", "number", "0.00%", true, "center"),
        new BrowserColumnDto("Phone", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("NationalId", "CURP", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Relationship", "Parentesco", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CajaAhorroTrabajador_Beneficiarios_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "saldos-vacaciones-dignas",
        Title = "Saldos y Acumulados de Vacaciones Dignas (LFT Art. 76)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Nombre Empleado", "string", null, true, "left"),
        new BrowserColumnDto("JobPosition", "Puesto / Función", "string", null, true, "left"),
        new BrowserColumnDto("SeniorityYears", "Antigüedad (Años)", "number", null, true, "center"),
        new BrowserColumnDto("EntitledVacationDays", "Días con Derecho", "number", null, true, "center"),
        new BrowserColumnDto("DaysEnjoyed", "Días Gozados", "number", null, true, "center"),
        new BrowserColumnDto("DaysPendingEnjoyment", "Días Disponibles", "number", null, true, "center"),
        new BrowserColumnDto("DailyBaseSalary", "Salario Diario Base", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VacationBonusPercentage", "Prima Vac %", "number", "0.00%", true, "center"),
        new BrowserColumnDto("VacationBonusAmount", "Importe Prima ($)", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_VacacionesTrabajador_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "solicitudes-autorizacion-vacaciones",
        Title = "Bandeja de Autorización y Programación de Vacaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RequestFolio", "Folio Solicitud", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ReturnToWorkDateUtc", "Fecha Retorno", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DaysRequested", "Días Solicitados", "number", null, true, "center"),
        new BrowserColumnDto("VacationSalaryAmount", "Salario Vacaciones", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VacationBonusCalculated", "Prima Calculada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SubstituteEmployeeName", "Sustituto / Backup", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus Aprobación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_VacacionesAutoriza_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-incidencias-laborales",
        Title = "Bitácora de Incidencias Laborales, Faltas y Permisos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("IncidentFolio", "Folio Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Empleado", "string", null, true, "left"),
        new BrowserColumnDto("IncidentType", "Tipo Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("IncidentDateUtc", "Fecha Ocurrencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalDays", "Días", "number", null, true, "center"),
        new BrowserColumnDto("TotalHours", "Horas", "number", null, true, "center"),
        new BrowserColumnDto("ReasonOrCause", "Causa / Motivo", "string", null, true, "left"),
        new BrowserColumnDto("SatAbsenceCode", "Clave SAT", "string", null, true, "center"),
        new BrowserColumnDto("DeductionOrBonusAmount", "Impacto Nómina ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("IncidentType", "Tipo Incidencia", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReportarIncidencias_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-incapacidades-imss",
        Title = "Control y Validación de Incapacidades Médicas IMSS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ImssCertificateFolio", "Folio Certificado IMSS", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("NssNumber", "NSS", "string", null, true, "center"),
        new BrowserColumnDto("DisabilityType", "Ramo Seguro IMSS", "string", null, true, "center"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DaysAuthorized", "Días Autorizados", "number", null, true, "center"),
        new BrowserColumnDto("SubsidizedPercentage", "Subsidio %", "number", "0.00%", true, "center"),
        new BrowserColumnDto("MedicalDiagnostic", "Diagnóstico Médico", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus IMSS", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DisabilityType", "Ramo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_IncapacidadesTrabajador_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "calculo-aguinaldo-anual",
        Title = "Cálculo y Dispersión de Aguinaldo Anual (LFT Art. 87 / LISR)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("DaysWorkedInYear", "Días Laborados", "number", null, true, "center"),
        new BrowserColumnDto("DailyBaseSalary", "Salario Base Diario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EntitledBonusDays", "Días Aguinaldo", "number", null, true, "center"),
        new BrowserColumnDto("GrossBonusAmount", "Aguinaldo Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ExemptBonusAmount", "Exención 30 UMAS", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxableBonusAmount", "Base Gravable ISR", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsrWithholdingAmount", "Retención ISR", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetBonusAmountToPay", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("FiscalYear", "Año Fiscal", "number", DefaultValue: 2026),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_NominaAguinaldo_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-consumos-comedor",
        Title = "Bitácora y Trazabilidad de Consumos de Comedor Industrial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ConsumptionFolio", "Folio Consumo", "string", null, true, "center"),
        new BrowserColumnDto("DiningFacilityName", "Comedor / Patio", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Depto / Puesto", "string", null, true, "left"),
        new BrowserColumnDto("ConsumptionDateUtc", "Fecha / Hora", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ServiceType", "Servicio", "string", null, true, "center"),
        new BrowserColumnDto("TotalMealCost", "Costo Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SubsidizedAmountByCompany", "Subsidio Empresa", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ChargedAmountToEmployee", "Cuota Colaborador", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsExemptFromSbcIntegration", "Exento SBC (LSS 27)", "boolean", null, true, "center"),
        new BrowserColumnDto("IsFraudSuspect", "Alerta Fraude", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ServiceType", "Tipo de Servicio", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("OnlyFraudSuspects", "Solo Alertas de Fraude", "boolean", DefaultValue: "false")
        }
        },
        storedProcedure: "stp_ComedorConsumos_SelectBrowser_v1"
        );
    }
}
