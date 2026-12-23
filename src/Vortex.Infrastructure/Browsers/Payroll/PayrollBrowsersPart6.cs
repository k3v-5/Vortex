using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-totales-departamento",
        Title = "Acumulado Analítico de Totales por Departamento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("TotalEmployees", "Personal", "number", null, true, "center"),
        new BrowserColumnDto("TotalPerceptions", "Total Percepciones", "number", null, true, "right"),
        new BrowserColumnDto("TotalDeductions", "Total Deducciones", "number", null, true, "right"),
        new BrowserColumnDto("NetPayable", "Neto a Dispersar", "number", null, true, "right"),
        new BrowserColumnDto("TotalHoursOvertime", "Horas Extras", "number", null, true, "right"),
        new BrowserColumnDto("TotalAbsences", "Faltas / Incidencias", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Departamento", "text")
        }
        },
        storedProcedure: "stp_NominaTotalesConceptoDepartamento_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-totales-trabajador-departamento",
        Title = "Detalle de Conceptos por Trabajador y Departamento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("GrossSalary", "Sueldo Bruto", "number", null, true, "right"),
        new BrowserColumnDto("TotalPerceptions", "Percepciones", "number", null, true, "right"),
        new BrowserColumnDto("TotalDeductions", "Deducciones", "number", null, true, "right"),
        new BrowserColumnDto("NetPay", "Sueldo Neto", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus Nómina", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Trabajador o Código", "text"),
        new BrowserFilterDto("DepartmentName", "Departamento", "text")
        }
        },
        storedProcedure: "stp_NominaTotalesConceptoxTrabajadorxDepartamento_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-finiquito-lista-raya",
        Title = "Lista de Raya de Finiquitos y Liquidaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("OrdinaryPerceptions", "Percepciones Ord.", "number", null, true, "right"),
        new BrowserColumnDto("IndemnityPerceptions", "Indemnizaciones", "number", null, true, "right"),
        new BrowserColumnDto("GrossAmount", "Total Percepciones", "number", null, true, "right"),
        new BrowserColumnDto("OrdinaryTaxRetained", "ISR Ordinario", "number", null, true, "right"),
        new BrowserColumnDto("IndemnityTaxRetained", "ISR Art. 95/96", "number", null, true, "right"),
        new BrowserColumnDto("TotalDeductions", "Total Retenciones", "number", null, true, "right"),
        new BrowserColumnDto("NetSettlementAmount", "Total a Pagar", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Trabajador o Departamento", "text"),
        new BrowserFilterDto("department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_NominaFiniquitoListaRaya_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-finiquito-lista-raya-obligacion-patronal",
        Title = "Lista de Raya de Obligaciones Patronales de Finiquito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Finiquito", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("ImssEmployerTotal", "Cuotas Patronales IMSS", "number", null, true, "right"),
        new BrowserColumnDto("InfonavitEmployerTotal", "Aportación INFONAVIT 5%", "number", null, true, "right"),
        new BrowserColumnDto("StatePayrollTax3Pct", "Impuesto Sobre Nómina (ISN 3%)", "number", null, true, "right"),
        new BrowserColumnDto("RetirementSavingsSar", "SAR Retiro 2%", "number", null, true, "right"),
        new BrowserColumnDto("TotalEmployerObligation", "Costo Total Patronal", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Trabajador", "text")
        }
        },
        storedProcedure: "stp_NominaFiniquitoListaRayaObligacionPatronal_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-finiquitos-totales-trabajador-departamento",
        Title = "Finiquitos Totales por Trabajador y Departamento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("SeveranceCount", "No. Casos", "number", null, true, "center"),
        new BrowserColumnDto("TotalGrossPerceptions", "Total Percepciones", "number", null, true, "right"),
        new BrowserColumnDto("TotalTaxRetained", "Total ISR", "number", null, true, "right"),
        new BrowserColumnDto("TotalNetPaid", "Neto Dispersado", "number", null, true, "right"),
        new BrowserColumnDto("TotalEmployerCost", "Carga Social Patronal", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Trabajador o Departamento", "text"),
        new BrowserFilterDto("department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_NominaFiniquitosTotalesxTrabajadorxDepartamento_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-finiquitos-totales-trabajador-departamento-fechas",
        Title = "Finiquitos Totales por Trabajador, Departamento y Rango de Fechas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("PeriodRange", "Periodo / Mes", "string", null, true, "center"),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("TerminationDate", "Fecha Separación", "date", null, true, "center"),
        new BrowserColumnDto("GrossAmount", "Percepciones LFT", "number", null, true, "right"),
        new BrowserColumnDto("TaxAmount", "Retenciones ISR", "number", null, true, "right"),
        new BrowserColumnDto("NetSettlementAmount", "Monto Liquidado", "number", null, true, "right"),
        new BrowserColumnDto("DisbursementBank", "Banco Dispersor", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Trabajador, Depto o Folio", "text"),
        new BrowserFilterDto("startDate", "Fecha Inicio", "date"),
        new BrowserFilterDto("endDate", "Fecha Fin", "date"),
        new BrowserFilterDto("department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_NominaFiniquitosTotalesxTrabajadorxDepartamentoxFechas_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-autorizar-aportacion-caja-ahorro",
        Title = "Autorización de Aportaciones a Caja de Ahorro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ContributionFolio", "Folio Aportación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("ContributionType", "Tipo Aportación", "string", null, true, "center"),
        new BrowserColumnDto("RequestedAmount", "Monto Solicitado", "number", null, true, "right"),
        new BrowserColumnDto("AuthorizedAmount", "Monto Autorizado", "number", null, true, "right"),
        new BrowserColumnDto("EmployerMatchAmount", "Matching Patronal", "number", null, true, "right"),
        new BrowserColumnDto("ContributionDate", "Fecha Solicitud", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Trabajador, Folio o RFC", "text"),
        new BrowserFilterDto("status", "Estatus (REGISTRADA/APLICADA)", "text"),
        new BrowserFilterDto("startDate", "Fecha Desde", "date"),
        new BrowserFilterDto("endDate", "Fecha Hasta", "date")
        }
        },
        storedProcedure: "stp_AutorizarAportacionaCajadeAhorro_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-solicitud-prestamo-caja-ahorro",
        Title = "Monitor y Aprobación de Solicitudes de Préstamos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("LoanFolio", "Folio Préstamo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("JobPosition", "Puesto", "string", null, true, "center"),
        new BrowserColumnDto("PrincipalAmount", "Capital Solicitado", "number", null, true, "right"),
        new BrowserColumnDto("InterestRatePercentage", "Tasa Interés %", "number", null, true, "center"),
        new BrowserColumnDto("TotalAmountPayable", "Total a Pagar", "number", null, true, "right"),
        new BrowserColumnDto("TermInstallmentsCount", "Cuotas", "number", null, true, "center"),
        new BrowserColumnDto("InstallmentAmount", "Descuento Quincenal", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus Aprobación", "string", null, true, "center"),
        new BrowserColumnDto("LoanDate", "Fecha Solicitud", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Trabajador, Folio o Puesto", "text"),
        new BrowserFilterDto("status", "Estatus (SOLICITADO/AUTORIZADO)", "text"),
        new BrowserFilterDto("startDate", "Fecha Inicio", "date"),
        new BrowserFilterDto("endDate", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_SolicitudPrestamoCajaAhorro_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-confirmar-ticket-comedor",
        Title = "Monitor y Conciliación de Tickets de Comedor Industrial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TicketFolio", "Folio Boleto", "string", null, true, "center"),
        new BrowserColumnDto("TicketToken", "Token QR", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Comensal / Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("MenuItemName", "Platillo / Menú", "string", null, true, "left"),
        new BrowserColumnDto("Quantity", "Cant.", "number", null, true, "center"),
        new BrowserColumnDto("TotalCost", "Costo Total", "number", null, true, "right"),
        new BrowserColumnDto("CompanySubsidyAmount", "Subsidio Empresa", "number", null, true, "right"),
        new BrowserColumnDto("EmployeePayrollDeductionAmount", "Cargo Nómina", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("IssueDate", "Fecha Emisión", "date", null, true, "center"),
        new BrowserColumnDto("ConsumedDate", "Fecha Consumo", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Comensal, Token o Platillo", "text"),
        new BrowserFilterDto("status", "Estatus (EMITIDO/CONFIRMADO)", "text"),
        new BrowserFilterDto("startDate", "Fecha Inicio", "date"),
        new BrowserFilterDto("endDate", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_ConfirmarTicketComedor_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-nomina-reporte-provisiones",
        Title = "Reporte de Provisiones Contables de Nómina y PTU",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EntryFolio", "Folio Provisión", "string", null, true),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("Month", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("ProvisionCode", "Código", "string", null, true),
        new BrowserColumnDto("CostCenterCode", "Centro Costo", "string", null, true),
        new BrowserColumnDto("BasePayrollAmount", "Base Salarial", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProvisionRateApplied", "Tasa", "percentage", "0.00%", true, "right"),
        new BrowserColumnDto("ProvisionAmountCalculated", "Provisión Mes", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccumulatedYearToDateAmount", "Acumulado Anual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Código", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number"),
        new BrowserFilterDto("Month", "Mes", "number")
        }
        },
        storedProcedure: "stp_NominaReporteProvisiones_List"
        );
    }
}
