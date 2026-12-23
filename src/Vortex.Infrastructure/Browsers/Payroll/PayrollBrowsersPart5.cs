using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-reporte-provisiones",
        Title = "Navegador y Reporte de Provisiones de Pasivos Laborales por Periodo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ProvisionCode", "Código Provisión", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Concepto de Pasivo", "string", null, true, "left"),
        new BrowserColumnDto("MonthlyAccrualPercentage", "Tasa Devengado (%)", "number", null, true, "right"),
        new BrowserColumnDto("AccountingAccountCode", "Cuenta Gasto", "string", null, true, "center"),
        new BrowserColumnDto("LiabilityAccountCode", "Cuenta Pasivo", "string", null, true, "center"),
        new BrowserColumnDto("DepartmentScope", "Departamento", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Concepto o Código", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_NominaReporteProvisiones_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-descuentos-programados",
        Title = "Navegador de Descuentos Programados (FONACOT, Pensiones, Préstamos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("DiscountConcept", "Concepto de Descuento", "string", null, true, "left"),
        new BrowserColumnDto("PeriodicRetentionAmount", "Descuento por Periodo", "number", null, true, "right"),
        new BrowserColumnDto("OutstandingBalance", "Saldo Insoluto", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus Descuento", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Empleado", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_NominaDescuentosProgramados_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-variabilidad",
        Title = "Determinación y Recálculo Bimestral de Salario Base de Cotización (SBC Variable)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("BimesterNumber", "Bimestre", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("SocialSecurityNumberNss", "NSS", "string", null, true, "center"),
        new BrowserColumnDto("TotalVariablePerceptionsInBimester", "Total Percepciones Variables", "number", null, true, "right"),
        new BrowserColumnDto("DaysWorkedInBimester", "Días Laborados", "number", null, true, "center"),
        new BrowserColumnDto("DailyVariableSbc", "SBC Variable Diario", "number", null, true, "right"),
        new BrowserColumnDto("PreviousIntegratedSbc", "SBC Anterior", "number", null, true, "right"),
        new BrowserColumnDto("NewIntegratedSbc", "Nuevo SBC Integrado", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus Variabilidad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Empleado o NSS", "text"),
        new BrowserFilterDto("BimesterNumber", "Bimestre (1 a 6)", "select", DefaultValue: "1")
        }
        },
        storedProcedure: "stp_NominaVariabilidad_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-impuestos-trabajador",
        Title = "Monitor y Acumulado Anual de Impuestos y Cuotas IMSS por Trabajador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("TotalTaxableEarnings", "Percepciones Gravadas", "number", null, true, "right"),
        new BrowserColumnDto("TotalWithheldIsr", "ISR Retenido", "number", null, true, "right"),
        new BrowserColumnDto("TotalEmploymentSubsidy", "Subsidio Aplicado", "number", null, true, "right"),
        new BrowserColumnDto("TotalEmployeeImss", "Cuota Obrera IMSS", "number", null, true, "right"),
        new BrowserColumnDto("TotalEmployerImss", "Cuota Patronal IMSS", "number", null, true, "right"),
        new BrowserColumnDto("FiscalYear", "Ejercicio Fiscal", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Trabajador", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "select", DefaultValue: "2026")
        }
        },
        storedProcedure: "stp_ReporteImpuestosTrabajador_V1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-calculadora-sueldos",
        Title = "Simulador y Calculadora de Sueldos Bruto a Neto (Gross-Up) y Cuotas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Periodicity", "Periodicidad", "string", null, true, "center"),
        new BrowserColumnDto("GrossSalary", "Sueldo Bruto", "number", null, true, "right"),
        new BrowserColumnDto("IsrCalculated", "ISR Tarifa", "number", null, true, "right"),
        new BrowserColumnDto("EmploymentSubsidy", "Subsidio", "number", null, true, "right"),
        new BrowserColumnDto("NetIsrWithholding", "ISR a Retener", "number", null, true, "right"),
        new BrowserColumnDto("ImssEmployeeDeduction", "IMSS Obrero", "number", null, true, "right"),
        new BrowserColumnDto("NetSalary", "Sueldo Neto a Pagar", "number", null, true, "right"),
        new BrowserColumnDto("ImssEmployerObligation", "Carga Patronal IMSS", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Periodicity", "Periodicidad", "select", DefaultValue: "Monthly")
        }
        },
        storedProcedure: "stp_NominaCalculadoraSueldos_V2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-acumulado-nomina-lista-raya",
        Title = "Acumulado General de Nómina y Lista de Raya por Departamento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("PeriodFolio", "Periodo", "string", null, true, "center"),
        new BrowserColumnDto("TotalEmployees", "Trabajadores", "number", null, true, "center"),
        new BrowserColumnDto("GrossEarnings", "Total Percepciones", "number", null, true, "right"),
        new BrowserColumnDto("TotalDeductions", "Total Deducciones", "number", null, true, "right"),
        new BrowserColumnDto("NetPaidAmount", "Total Neto Dispersado", "number", null, true, "right"),
        new BrowserColumnDto("DisbursementStatus", "Estatus Dispersión", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Departamento o Periodo", "text"),
        new BrowserFilterDto("PeriodFolio", "Folio de Periodo", "text")
        }
        },
        storedProcedure: "stp_AcumuladoNominaListaRaya_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-nomina-conceptos-descuentos",
        Title = "Resumen de Descuentos Programados y Deducciones por Trabajador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("DeductionCode", "Clave Deducción", "string", null, true, "center"),
        new BrowserColumnDto("DeductionName", "Concepto de Descuento", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledAmount", "Monto Programado", "number", null, true, "right"),
        new BrowserColumnDto("AccumulatedWithheld", "Acumulado Descontado", "number", null, true, "right"),
        new BrowserColumnDto("RemainingBalance", "Saldo Pendiente", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus Descuento", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Trabajador o Clave", "text"),
        new BrowserFilterDto("DeductionCode", "Clave Deducción", "text")
        }
        },
        storedProcedure: "stp_ReporteNominaConceptosDescuentos_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-nomina-conceptos",
        Title = "Monitor de Percepciones y Deducciones por Periodo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PeriodCode", "Periodo", "string", null, true, "center"),
        new BrowserColumnDto("ConceptCode", "Clave", "string", null, true, "center"),
        new BrowserColumnDto("ConceptName", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("ConceptType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "number", null, true, "right"),
        new BrowserColumnDto("TotalEmployees", "Trabajadores", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("PeriodCode", "Periodo de Nómina", "text"),
        new BrowserFilterDto("ConceptType", "Tipo Concepto", "select")
        }
        },
        storedProcedure: "stp_ReporteNominaConceptos_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-configuracion-nomina-empresa",
        Title = "Consola de Configuración y Parámetros de Nómina por Empresa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ParameterCode", "Código Parámetro", "string", null, true, "center"),
        new BrowserColumnDto("ParameterName", "Nombre Parámetro", "string", null, true, "left"),
        new BrowserColumnDto("ParameterValue", "Valor Vigente", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría / Dominio", "string", null, true, "center"),
        new BrowserColumnDto("LastModifiedUtc", "Última Actualización", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Category", "Categoría", "text"),
        new BrowserFilterDto("filtro", "Búsqueda Parámetro", "text")
        }
        },
        storedProcedure: "stp_ConfiguracionNominaEmpresa_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-nomina-centro-costos-recibo",
        Title = "Costeo y Distribución de Nómina por Centros de Costo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CostCenterCode", "Centro de Costo", "string", null, true, "center"),
        new BrowserColumnDto("CostCenterName", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("TotalEmployees", "Headcount", "number", null, true, "center"),
        new BrowserColumnDto("DirectLaborAmount", "Mano Obra Directa", "number", null, true, "right"),
        new BrowserColumnDto("IndirectLaborAmount", "Mano Obra Indirecta", "number", null, true, "right"),
        new BrowserColumnDto("TotalCost", "Costo Total Nómina", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Centro de Costo", "text")
        }
        },
        storedProcedure: "stp_NominaCentroCostosRecibo_List_v1"
        );
    }
}
