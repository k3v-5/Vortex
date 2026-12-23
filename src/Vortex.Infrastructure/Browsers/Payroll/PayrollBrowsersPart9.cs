using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-autorizar-aguinaldo",
        Title = "Cálculo y Dictamen Anual de Aguinaldos y Provisiones Laborales",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("BaseSalary", "Salario Base ($)", "currency"),
        new("DailyIntegratedSalary", "SDI ($)", "currency"),
        new("Status", "Estatus Dictamen", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / Código", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_NominaReciboAguinaldo_Trabajador_Completo"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "incidencias-comerciales-grid",
        Title = "Mesa de Incidencias Comerciales, Aclaraciones y Reclamos B2B",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Reclamo", "string"),
        new("CommercialAccountName", "Cuenta Comercial", "string"),
        new("Title", "Título Incidencia", "string"),
        new("IncidentCategory", "Categoría", "string"),
        new("Severity", "Severidad", "string"),
        new("Status", "Estatus", "string"),
        new("FinancialImpactAmount", "Impacto Económico ($)", "number"),
        new("ReportedBy", "Reportado Por", "string"),
        new("CreatedAtUtc", "Fecha Reporte", "datetime")
        }
        },
        storedProcedure: "stp_IncidenciasComerciales_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "recibos-aguinaldo-grid",
        Title = "Detalle Individual de Recibos de Aguinaldo por Colaborador",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeNumber", "Clave", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("Rfc", "RFC", "string"),
        new("SeniorityYears", "Antigüedad (Años)", "number"),
        new("DaysWorkedInYear", "Días Trabajados", "number"),
        new("DailyBaseSalary", "Salario Diario ($)", "number"),
        new("GrossBonusAmount", "Aguinaldo Bruto ($)", "number"),
        new("ExemptBonusAmount", "Exento ($)", "number"),
        new("TaxableBonusAmount", "Gravado ($)", "number"),
        new("CalculatedIsr", "ISR ($)", "number"),
        new("NetBonusAmount", "Neto Recibo ($)", "number"),
        new("Status", "Estatus Recibo", "string")
        }
        },
        storedProcedure: "stp_NominaReciboAguinaldo_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "finiquitos-totales-departamento-grid",
        Title = "Reporte Consolidado de Finiquitos por Departamento y Rango de Fechas",
        Columns = new List<BrowserColumnDto>
        {
        new("Department", "Departamento", "string"),
        new("TotalEmployeesTerminated", "Bajas Dictaminadas", "number"),
        new("TotalIndemnitiesPaid", "Indemnizaciones 90/20 ($)", "number"),
        new("TotalSeniorityPremiums", "Prima Antigüedad ($)", "number"),
        new("TotalProportionalBenefits", "Partes Proporcionales ($)", "number"),
        new("TotalSeveranceDispersed", "Total Dispersado ($)", "number")
        }
        },
        storedProcedure: "stp_NominaFiniquitosTotalesxDepto_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "descuentos-programados-grid",
        Title = "Bandeja de Descuentos Programados y Recaudaciones Anuales en Nómina",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("DeductionCode", "Código Descuento", "string"),
        new("EmployeeNumber", "Clave", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("DeductionType", "Tipo Descuento", "string"),
        new("Description", "Concepto", "string"),
        new("TotalDebtAmount", "Deuda Total ($)", "number"),
        new("BalanceRemaining", "Saldo Pendiente ($)", "number"),
        new("ScheduledPeriodAmount", "Descuento Período ($)", "number"),
        new("Frequency", "Periodicidad", "string"),
        new("PeriodsPaid", "Períodos Aplicados", "number"),
        new("IsActive", "Vigente", "boolean")
        }
        },
        storedProcedure: "stp_ReporteNominaDescuentosProgramados_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "acumulado-nomina-grid",
        Title = "Acumulado Histórico de Nómina Ordinaria y Percepciones / Deducciones",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Período", "string"),
        new("FiscalYear", "Ejercicio", "number"),
        new("PeriodNumber", "No. Período", "number"),
        new("PeriodType", "Tipo Período", "string"),
        new("TotalEmployees", "Empleados", "number"),
        new("TotalGrossSalary", "Percepciones Brutas ($)", "number"),
        new("TotalIsrWithheld", "ISR Retenido ($)", "number"),
        new("TotalImssWorkerWithheld", "IMSS Obrero ($)", "number"),
        new("TotalOtherDeductions", "Otras Deducciones ($)", "number"),
        new("TotalNetPayable", "Neto a Pagar ($)", "number"),
        new("TotalStatePayrollTax", "ISN Estatal ($)", "number"),
        new("Status", "Estatus Período", "string")
        }
        },
        storedProcedure: "stp_AcumuladoNomina_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-recibos-nomina-enviar-grid",
        Title = "Bandeja de Dispersión y Envío Electrónico de Recibos XML/PDF",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeNumber", "Clave", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("BankName", "Banco Dispersión", "string"),
        new("BankClabe", "CLABE Interbancaria", "string"),
        new("NetPayableAmount", "Monto Dispersado ($)", "number"),
        new("IsDispersed", "Dispersado", "boolean"),
        new("CfdiUuid", "UUID Fiscal", "string")
        }
        },
        storedProcedure: "stp_ReporteRecibosNominaEnviar_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "nomina-calculadora-sueldos-grid",
        Title = "Simulador Fiscal y Calculadora de Sueldos Brutos / Netos",
        Columns = new List<BrowserColumnDto>
        {
        new("CategoryCode", "Clave Categoría", "string"),
        new("CategoryName", "Nombre Categoría", "string"),
        new("OperationType", "Tipo Operación", "string"),
        new("BaseSalaryWeekly", "Sueldo Semanal ($)", "number"),
        new("GuaranteedDailyRate", "Garantizado Diario ($)", "number"),
        new("RatePerKilometer", "Tarifa por Km ($)", "number"),
        new("PerformanceFuelBonusTarget", "Meta Rendimiento (km/L)", "number"),
        new("FuelBonusAmountPerTarget", "Bono Combustible ($)", "number")
        }
        },
        storedProcedure: "stp_NominaCalculadoraSueldos_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "nomina-variabilidad-imss-grid",
        Title = "Determinación Bimestral de Variabilidad IMSS Art. 30 LSS",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalYear", "Ejercicio", "number"),
        new("BiMonth", "Bimestre", "string"),
        new("EmployeeNumber", "Clave", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("FixedSbc", "SBC Fijo ($)", "number"),
        new("VariablePerceptionsTotal", "Variables Bimestre ($)", "number"),
        new("DaysWorkedInBiMonth", "Días Cotizados", "number"),
        new("AverageDailyVariableAmount", "Promedio Diario ($)", "number"),
        new("CalculatedTotalSbc", "SBC Calculado ($)", "number"),
        new("CappedSbcApplied", "SBC Aplicado (Topado 25 UMA)", "number"),
        new("PreviousSbc", "SBC Anterior ($)", "number"),
        new("SbcVarianceDelta", "Variación Delta ($)", "number"),
        new("IsNotifiedToImssIdse", "Notificado IDSE", "boolean")
        }
        },
        storedProcedure: "stp_ReporteVariabilidadNomina_Reporte_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "confronta-credito-infonavit-grid",
        Title = "Auditoría de Confronta SUA vs Cédula IMSS vs Nómina vs Crédito Infonavit",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployerRegistrationNumber", "Registro Patronal", "string"),
        new("EmployeeNumber", "Clave Empleado", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("Nss", "NSS", "string"),
        new("InfonavitCreditNumber", "No. Crédito Infonavit", "string"),
        new("InternalPayrollAmount", "Monto Nómina Interna ($)", "number"),
        new("SuaEmittedAmount", "Monto Emisión SUA ($)", "number"),
        new("ImssCedulaAmount", "Monto Cédula IMSS ($)", "number"),
        new("NetDifferenceAmount", "Diferencia Neta ($)", "number"),
        new("DifferenceType", "Tipo Discrepancia", "string"),
        new("IsResolved", "Resuelta", "boolean"),
        new("ExplanationNotes", "Observaciones / Dictamen", "string")
        }
        },
        storedProcedure: "stp_DiferenciasListadoCreditoInfonavit_Confronta"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "incapacidades-medicas-imss-grid",
        Title = "Gestión de Incapacidades Médicas IMSS de Trabajadores",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CertificateFolioImss", "Folio Certificado IMSS", "string"),
        new("EmployeeNumber", "No. Empleado", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("Nss", "NSS", "string"),
        new("RiskBranch", "Ramo de Seguro", "string"),
        new("CertificateStatus", "Tipo Incapacidad", "string"),
        new("StartDate", "Fecha Inicio", "date"),
        new("EndDate", "Fecha Fin", "date"),
        new("DaysAuthorized", "Días Autorizados", "number"),
        new("TotalEstimatedSubsidyAmount", "Subsidio Estimado ($)", "number"),
        new("HasDigitalEvidenceAttached", "Evidencia Adjunta", "boolean"),
        new("IsRegisteredInSuaIdse", "Registrado SUA", "boolean")
        }
        },
        storedProcedure: "stp_Incapacidades_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "recetas-medicas-trabajadores-grid",
        Title = "Bitácora de Recetas y Prescripciones Médicas Laborales",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("PrescriptionFolio", "Folio Receta", "string"),
        new("IssuedDate", "Fecha Emisión", "date"),
        new("MedicationName", "Medicamento", "string"),
        new("DosageAndFrequency", "Dosis y Frecuencia", "string"),
        new("TreatmentDurationDays", "Días Tratamiento", "number"),
        new("ContraindicatedForDriving", "Contraindicado Conducción", "boolean"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_HistorialMedico_ReporteImprimirReceta_v2"
        );
    }
}
