using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-bajas-grid",
        Title = "Lotes y Movimientos de Bajas ante el IMSS (IDSE)",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "Folio Baja", "number"),
        new("SocialSecurityNumber", "NSS", "string"),
        new("WorkerFullName", "Colaborador", "string"),
        new("Curp", "CURP", "string"),
        new("MovementDate", "Fecha Baja", "date"),
        new("Status", "Estatus IDSE", "string"),
        new("DigitalSignatureHash", "Firma Digital Integridad", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosBaja_v2_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-modificacion-grid",
        Title = "Modificaciones de Salario Diario Integrado ante el IMSS (IDSE)",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "Folio Modificación", "number"),
        new("SocialSecurityNumber", "NSS", "string"),
        new("WorkerFullName", "Colaborador", "string"),
        new("IntegratedDailySalary", "Nuevo SBC / SDI ($)", "currency"),
        new("MovementDate", "Fecha Aplicación", "date"),
        new("Status", "Estatus IDSE", "string"),
        new("DigitalSignatureHash", "Firma Digital Integridad", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosModificacionSalario_v2_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "directorio-auxilio-vial-grid",
        Title = "Red Geográfica de Auxilio Vial y Asistencia en Carretera",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DealerCode", "Código Concesionario", "string", null, true, "center"),
        new BrowserColumnDto("TradeName", "Nombre Comercial", "string", null, true, "left"),
        new BrowserColumnDto("OemBrand", "Marca OEM", "string", null, true, "center"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("Phone", "Teléfono Oficina", "string", null, true, "center"),
        new BrowserColumnDto("EmergencyHotline", "Línea Emergencia 24/7", "string", null, true, "center"),
        new BrowserColumnDto("ProvidesRoadsideAssistance", "Auxilio en Ruta", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre, Ciudad o Marca", "text")
        }
        },
        storedProcedure: "stp_Distribuidor_pick_V5"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "time-off-autoriza-grid",
        Title = "Bandeja de Permisos, Vacaciones y Time OFF",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Emp", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("LeaveType", "Tipo Permiso", "string", null, true, "center"),
        new BrowserColumnDto("StartDate", "Fecha Inicio", "date", null, true, "center"),
        new BrowserColumnDto("EndDate", "Fecha Fin", "date", null, true, "center"),
        new BrowserColumnDto("TotalDays", "Días", "number", null, true, "center"),
        new BrowserColumnDto("IsPaid", "Con Goce", "boolean", null, true, "center"),
        new BrowserColumnDto("ApprovalStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Reason", "Motivo", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Nombre o Folio", "text")
        }
        },
        storedProcedure: "stp_TimeOFFAutoriza_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "log-checadas-biometrico-grid",
        Title = "Bitácora de Checadas de Reloj Checador y Asistencia",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CheckTimestampUtc", "Fecha/Hora", "date", null, true, "center"),
        new BrowserColumnDto("DeviceId", "Dispositivo", "string", null, true, "center"),
        new BrowserColumnDto("DeviceName", "Ubicación Reloj", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeNumber", "No. Emp", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("CheckType", "Tipo Checada", "string", null, true, "center"),
        new BrowserColumnDto("VerificationMethod", "Método", "string", null, true, "center"),
        new BrowserColumnDto("IsManualOverride", "Manual", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Colaborador o Dispositivo", "text")
        }
        },
        storedProcedure: "stp_LogChecadas_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "semanas-nomina-grid",
        Title = "Semanas Fiscales y Calendarios de Nómina",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("WeekNumber", "Semana", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Año Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("CalendarMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("PeriodStartDate", "Fecha Inicio", "date", null, true, "center"),
        new BrowserColumnDto("PeriodEndDate", "Fecha Fin", "date", null, true, "center"),
        new BrowserColumnDto("WeekType", "Tipo Semana", "string", null, true, "center"),
        new BrowserColumnDto("IsClosedForPayroll", "Cerrada", "boolean", null, true, "center"),
        new BrowserColumnDto("Notes", "Notas", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Año o Notas", "text")
        }
        },
        storedProcedure: "stp_SemanasNomina_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "deducciones-nomina-grid",
        Title = "Catálogo Maestro de Deducciones de Nómina",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ConceptName", "Concepto Deducción", "string", null, true, "left"),
        new BrowserColumnDto("IsFixed", "Fijo", "boolean", null, true, "center"),
        new BrowserColumnDto("IsGlobal", "Global", "boolean", null, true, "center"),
        new BrowserColumnDto("IsPercentage", "Porcentaje", "boolean", null, true, "center"),
        new BrowserColumnDto("DefaultAmountMxn", "Monto Default", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DefaultPercentage", "% Default", "number", "#,##0.00%", true, "right"),
        new BrowserColumnDto("AppliesToOperatorsOnly", "Solo Operadores", "boolean", null, true, "center"),
        new BrowserColumnDto("SatDeductionCode", "Clave SAT", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Concepto", "text")
        }
        },
        storedProcedure: "stp_Deducciones_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "salarios-minimos-grid",
        Title = "Tabulador Histórico de Salarios Mínimos y UMA/UMI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EffectiveDate", "Fecha Vigencia", "date", null, true, "center"),
        new BrowserColumnDto("GeneralMinimumWageMxn", "SMG General", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NorthernBorderMinimumWageMxn", "SMG Frontera Norte", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DailyUmaMxn", "UMA Diaria", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DailyUmiMxn", "UMI Diaria", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProfessionalWageBenchmarkMxn", "Salario Profesional", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Año o Vigencia", "text")
        }
        },
        storedProcedure: "stp_SalarioMinimo_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "confronta-imss-batches-grid",
        Title = "Bandeja de Lotes de Confronta IMSS-SUA",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Año Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("BatchType", "Tipo Confronta", "string", null, true, "center"),
        new BrowserColumnDto("TotalRecordsProcessed", "Registros", "number", null, true, "right"),
        new BrowserColumnDto("DiscrepanciesCount", "Discrepancias", "number", null, true, "right"),
        new BrowserColumnDto("TotalVarianceMxn", "Varianza SBC ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ProcessedBy", "Procesado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Usuario", "text"),
        new BrowserFilterDto("status", "Estatus", "select", "status-confronta")
        }
        },
        storedProcedure: "stp_ImssConfrontaBatches_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "confronta-discrepancias-grid",
        Title = "Auditoría de Inconsistencias y Movimientos Afiliatorios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DiscrepancyFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Nombre Empleado", "string", null, true, "left"),
        new BrowserColumnDto("SocialSecurityNumber", "NSS", "string", null, true, "center"),
        new BrowserColumnDto("DiscrepancyType", "Tipo Discrepancia", "string", null, true, "center"),
        new BrowserColumnDto("ErpValue", "Valor ERP ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("ImssValue", "Valor IMSS/SUA ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("VarianceAmount", "Diferencia ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Empleado, NSS o Folio", "text"),
        new BrowserFilterDto("tipo", "Tipo Discrepancia", "select", "tipos-discrepancia-confronta")
        }
        },
        storedProcedure: "stp_ImssConfrontaDiscrepancies_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cedulas-determinacion-imss-grid",
        Title = "Cédulas de Determinación de Cuotas IMSS / Infonavit",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CedulaFolio", "Folio Cédula", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Año Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("FiscalBimester", "Bimestre", "number", null, true, "center"),
        new BrowserColumnDto("EmployerRegistrationNumber", "Registro Patronal", "string", null, true, "center"),
        new BrowserColumnDto("ActiveWorkersCount", "Trabajadores", "number", null, true, "right"),
        new BrowserColumnDto("FixedPatronalQuotaMxn", "Cuota Fija ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("SeveranceAndOldAgeQuotaMxn", "RCV ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("InfonavitTotalAmortizationMxn", "Infonavit ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalAmountPayableMxn", "Total a Pagar ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("PaymentStatus", "Estatus Pago", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Registro Patronal", "text"),
        new BrowserFilterDto("status", "Estatus Pago", "select", "status-pago-cedula")
        }
        },
        storedProcedure: "stp_ImssDeterminationCedulas_Browse_v1"
        );
    }
}
