using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-siniestros-accidentes",
        Title = "Monitor de Siniestros y Accidentes Viales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Siniestro", "string", null, true, "center"),
        new BrowserColumnDto("InsuranceClaimNumber", "No. Aseguradora", "string", null, true, "center"),
        new BrowserColumnDto("InsuranceCompany", "Aseguradora", "string", null, true, "left"),
        new BrowserColumnDto("OrderFolio", "Orden Flete", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("IncidentDateUtc", "Fecha Incidente", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("IncidentType", "Tipo Siniestro", "string", null, true, "center"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("TotalIncidentCostMxn", "Costo Total MXN", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Dictamen", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Severity", "Severidad", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("IncidentType", "Tipo de Siniestro", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_IncidenciasOperaciones_ReporteSelect"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-recibos-nomina",
        Title = "Monitor de Recibos de Nómina y Lista de Raya",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Recibo", "string", null, true, "center"),
        new BrowserColumnDto("PeriodCode", "Periodo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("JobTitle", "Puesto / Rol", "string", null, true, "left"),
        new BrowserColumnDto("DaysWorked", "Días", "number", "0.0", true, "center"),
        new BrowserColumnDto("TotalPerceptions", "Percepciones", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDeductions", "Deducciones", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPay", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("Uuid", "Folio Fiscal UUID", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("PeriodCode", "Periodo", "text")
        }
        },
        storedProcedure: "stp_NominaRecibos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-periodos-nomina",
        Title = "Control y Calendario de Periodos de Nómina",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código Periodo", "string", null, true, "center"),
        new BrowserColumnDto("PeriodType", "Tipo Periodo", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("PeriodNumber", "No. Periodo", "number", null, true, "center"),
        new BrowserColumnDto("StartDate", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDate", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PaymentDate", "Fecha Pago", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalEmployees", "Colaboradores", "number", null, true, "center"),
        new BrowserColumnDto("TotalNetPay", "Monto Dispersión", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Periodo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("PeriodType", "Tipo Periodo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PeriodosNomina_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-prestamos-empleados",
        Title = "Control de Préstamos y Amortizaciones de Personal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Préstamo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("LoanType", "Tipo Crédito", "string", null, true, "center"),
        new BrowserColumnDto("RequestDate", "Fecha Préstamo", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PrincipalAmount", "Monto Solicitado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("InstallmentAmount", "Descuento Semanal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalRepaid", "Total Amortizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalance", "Saldo Deudor", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Préstamo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("LoanType", "Tipo Crédito", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PrestamosEmpleados_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-incapacidades-laborales",
        Title = "Incapacidades Médicas IMSS, Accidentes de Trabajo y Subsidios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ImssFolio", "Folio IMSS", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Empleado", "string", null, true, "left"),
        new BrowserColumnDto("DisabilityType", "Tipo Incapacidad", "string", null, true, "center"),
        new BrowserColumnDto("StartDate", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDate", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("AuthorizedDays", "Días Autorizados", "number", null, true, "right"),
        new BrowserColumnDto("MedicalDiagnosisCie10", "Diagnóstico CIE-10", "string", null, true, "left"),
        new BrowserColumnDto("ImssClinicNumber", "Clínica IMSS", "string", null, true, "left"),
        new BrowserColumnDto("SubsidyPercentage", "Subsidio (%)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus RH", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio IMSS o Empleado", "text"),
        new BrowserFilterDto("status", "Estatus RH", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_IncapacidadesLaborales_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-tipos-incidencia",
        Title = "Catálogo Clasificado de Tipos de Incidencia y Matriz de Severidad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TypeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("TypeName", "Descripción de Tipo", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("DefaultSeverity", "Severidad por Defecto", "string", null, true, "center"),
        new BrowserColumnDto("RequiresCustomerNotification", "Notifica Cliente", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresSupervisorEscalation", "Escalamiento Supervisor", "boolean", null, true, "center"),
        new BrowserColumnDto("StandardDelayEstimateMinutes", "Demora Estimada (min)", "number", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Nombre", "text"),
        new BrowserFilterDto("Category", "Categoría", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("DefaultSeverity", "Severidad", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TiposIncidencias_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ciclos-fondo-caja-ahorro",
        Title = "Ciclos Anuales y Periodos de Caja de Ahorro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CycleCode", "Código Ciclo", "string", null, true, "center"),
        new BrowserColumnDto("CycleName", "Nombre del Ciclo", "string", null, true, "left"),
        new BrowserColumnDto("FiscalYear", "Año Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("StartDate", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDate", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Liquidación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("TotalAccountsCount", "Cuentas", "number", null, true, "center"),
        new BrowserColumnDto("TotalFundAccumulated", "Fondo Acumulado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalYieldDistributed", "Rendimientos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalLoansDisbursed", "Préstamos Otorgados", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("FiscalYear", "Año Fiscal", "number"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CajaAhorroPeriodo_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cuentas-trabajadores-caja-ahorro",
        Title = "Cuentas Individuales de Ahorro de Trabajadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeId", "ID Trabajador", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador / Operador", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeCode", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("CycleCode", "Ciclo", "string", null, true, "center"),
        new BrowserColumnDto("DeductionType", "Tipo Deducción", "string", null, true, "center"),
        new BrowserColumnDto("DeductionFixedAmount", "Monto Fijo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DeductionPercentage", "Porcentaje (%)", "number", "0.00%", true, "center"),
        new BrowserColumnDto("AccumulatedSavings", "Ahorro Acumulado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccumulatedYields", "Rendimientos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ActiveLoansBalance", "Saldo Préstamos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AvailableForLoan", "Disponible Préstamo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("CycleCode", "Ciclo", "text"),
        new BrowserFilterDto("DeductionType", "Tipo Deducción", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CajaAhorroTrabajadores_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-aportaciones-caja-ahorro",
        Title = "Reporte de Aportaciones a Caja de Ahorro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReceiptFolio", "Folio Recibo", "string", null, true, "center"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("ContributionType", "Tipo Aportación", "string", null, true, "center"),
        new BrowserColumnDto("SourceChannel", "Canal / Origen", "string", null, true, "center"),
        new BrowserColumnDto("Amount", "Monto Aportado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ContributionDateUtc", "Fecha Aportación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PayrollPeriodFolio", "Periodo Nómina", "string", null, true, "center"),
        new BrowserColumnDto("BankReference", "Referencia Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ContributionType", "Tipo Aportación", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("SourceChannel", "Canal de Origen", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteAportacionesCajadeAhorro_SelectBrowser"
        );
    }
}
