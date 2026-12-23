using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "vacaciones-autoriza",
        Title = "Autorización y Programación de Solicitudes de Vacaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Solicitud", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("EmployeePosition", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("StartDate", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDate", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ReturnToWorkDate", "Regreso a Labores", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("RequestedDays", "Días Solicitados", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Aprobación", "string", null, true, "center"),
        new BrowserColumnDto("ImmediateSupervisorName", "Jefe Inmediato", "string", null, true, "left"),
        new BrowserColumnDto("HrApproverName", "Autorizador RH", "string", null, true, "left"),
        new BrowserColumnDto("VacationBonusPaymentAmount", "Prima Pagada Adelantada", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda (Folio, Colaborador, No. Empleado)", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("fromDate", "Desde Fecha Inicio", "date"),
        new BrowserFilterDto("toDate", "Hasta Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_VacacionesTrabajador_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-vacaciones",
        Title = "Reporte de Saldos Vacacionales LFT (Vacaciones Dignas)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("JobPosition", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("HireDate", "Fecha Ingreso", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SeniorityYears", "Antigüedad (Años)", "number", null, true, "center"),
        new BrowserColumnDto("TotalEarnedDays", "Días Ganados LFT", "number", null, true, "center"),
        new BrowserColumnDto("DaysTaken", "Días Gozados", "number", null, true, "center"),
        new BrowserColumnDto("DaysPending", "Días Programados", "number", null, true, "center"),
        new BrowserColumnDto("RemainingDaysBalance", "Saldo Disponible", "number", null, true, "center"),
        new BrowserColumnDto("DailySalary", "Salario Diario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VacationBonusRate", "% Prima Vacacional", "percentage", "0.0%", true, "center"),
        new BrowserColumnDto("VacationBonusAmount", "Monto Pasivo Prima", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (Nombre, No. Empleado, Puesto)", "text")
        }
        },
        storedProcedure: "stp_ReporteVacaciones_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-incidencias",
        Title = "Bitácora y Reporte General de Incidencias Laborales y Ausentismos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("IncidentTypeName", "Tipo Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("IncidentDate", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DaysCount", "Días Ausencia", "number", null, true, "center"),
        new BrowserColumnDto("SupervisorNotes", "Justificación / Motivo", "string", null, true, "left"),
        new BrowserColumnDto("JustificationEvidenceUrl", "Evidencia Adjunta", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda (Folio, Colaborador, No. Empleado)", "text"),
        new BrowserFilterDto("status", "Estatus Incidencia", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteIncidencias_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-prestamos",
        Title = "Catálogo y Consulta General de Préstamos al Personal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Préstamo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("LoanAgreementTypeName", "Convenio", "string", null, true, "left"),
        new BrowserColumnDto("PrincipalAmount", "Capital", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountPayable", "Total Crédito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountRepaid", "Amortizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingBalance", "Saldo Insoluto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "Todos"),
        new BrowserFilterDto("filtro", "Buscar por Folio / Nombre", "text")
        }
        },
        storedProcedure: "stp_Prestamos_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "detalle-prestamo",
        Title = "Corridas Financieras y Amortizaciones de Préstamos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InstallmentNumber", "No. Cuota", "number", null, true, "center"),
        new BrowserColumnDto("DueDateUtc", "Fecha Vencimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PrincipalAmount", "Capital", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("InterestAmount", "Intereses", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalInstallmentAmount", "Cuota Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AmountPaid", "Monto Pagado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalance", "Saldo Remanente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PayrollFolio", "Folio Nómina", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("loanId", "ID de Préstamo", "number", DefaultValue: "1")
        }
        },
        storedProcedure: "STP_DETALLE_FECHAS_CORRIDA_RPT"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-devoluciones-prestamos",
        Title = "Conciliación de Saldos, Devoluciones y Finiquito de Préstamos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Finiquito", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Finiquito", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("OriginalPrincipal", "Capital Original", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalanceAtSettlement", "Saldo al Liquidar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DiscountOrForgivenAmount", "Descuento / Condonación", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FinalAmountPaid", "Monto Liquidado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaymentMethod", "Método Pago", "string", null, true, "center"),
        new BrowserColumnDto("ReceiptSignedHash", "Firma Digital Integridad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Colaborador", "text")
        }
        },
        storedProcedure: "Stp_ReporteDevolucionPrestamos_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "lista-raya-periodo",
        Title = "Lista de Raya y Acumulados de Nómina",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PeriodCode", "Periodo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Nombre Completo", "string", null, true, "left"),
        new BrowserColumnDto("DaysWorked", "Días Trab.", "number", null, true, "center"),
        new BrowserColumnDto("TotalGrossPerceptions", "Total Percepciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalTaxWithheldIsr", "ISR Retenido", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("SocialSecurityEmployeeWithheldImss", "IMSS Obrero", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("NetSalaryToPay", "Neto a Depositar", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("BankName", "Banco", "string", null, true, "left"),
        new BrowserColumnDto("BankClabe", "CLABE Interbancaria", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("PeriodCode", "Periodo", "text"),
        new BrowserFilterDto("EmployeeName", "Empleado", "text"),
        new BrowserFilterDto("BankName", "Banco", "text")
        ]
        },
        storedProcedure: "stp_Nomina_ListaRaya_Browse_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizacion-prenomina-monitor",
        Title = "Mesa de Control y Autorización de Prenómina",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PeriodCode", "Código Periodo", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("PeriodNumber", "No. Periodo", "number", null, true, "center"),
        new BrowserColumnDto("TotalEmployeesCount", "Colaboradores", "number", null, true, "center"),
        new BrowserColumnDto("TotalGrossPerceptions", "Percepciones Brutas", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalNetDisbursed", "Neto Dispersión", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedByUser", "Autorizado Por", "string", null, true, "left"),
        new BrowserColumnDto("AuthorizedDateUtc", "Fecha Autorización", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("DigitalAuthorizationSealSha256", "Firma Digital Integridad", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("PeriodCode", "Periodo", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number"),
        new BrowserFilterDto("Status", "Estatus", "text")
        ]
        },
        storedProcedure: "stp_Nomina_AutorizarPrenomina_Browse_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "provisiones-laborales-monitor",
        Title = "Cálculo y Reporte de Provisiones Contables de Nómina",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ConceptoProvision", "Concepto de Provisión", "string", null, true, "left"),
        new BrowserColumnDto("CuentaContable", "Cuenta Contable", "string", null, true, "center"),
        new BrowserColumnDto("ImporteProvisionado", "Monto Mes", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("SaldoAcumulado", "Saldo Acumulado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Ejercicio", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("Mes", "Mes", "number", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("ConceptoProvision", "Concepto", "text"),
        new BrowserFilterDto("Ejercicio", "Ejercicio", "number")
        ]
        },
        storedProcedure: "stp_NominaReporteProvisiones_Browse_v3"
        );
    }
}
