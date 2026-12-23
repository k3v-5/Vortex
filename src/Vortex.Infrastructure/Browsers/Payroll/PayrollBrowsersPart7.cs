using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-centro-costos-provisiones-nomina",
        Title = "Prorrateo y Distribución de Provisiones por Centro de Costos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CostCenterCode", "Centro de Costos", "string", null, true),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true),
        new BrowserColumnDto("ProvisionCode", "Concepto", "string", null, true),
        new BrowserColumnDto("ProvisionAmountCalculated", "Importe Asignado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CostCenterCode", "Centro de Costos", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number")
        }
        },
        storedProcedure: "stp_CentroCostosProvisionesNomina_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-trabajadores",
        Title = "Reporte General de Trabajadores y Personal Operativo / Administrativo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Nombre Completo", "string", null, true),
        new BrowserColumnDto("WorkerType", "Tipo Personal", "badge", null, true, "center"),
        new BrowserColumnDto("EmploymentStatus", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true),
        new BrowserColumnDto("JobPosition", "Puesto", "string", null, true),
        new BrowserColumnDto("HireDate", "Fecha Ingreso", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true),
        new BrowserColumnDto("Curp", "CURP", "string", null, true),
        new BrowserColumnDto("SocialSecurityNumber", "NSS", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina, Nombre, RFC o NSS", "text"),
        new BrowserFilterDto("WorkerType", "Tipo de Personal", "select"),
        new BrowserFilterDto("EmploymentStatus", "Estatus", "select"),
        new BrowserFilterDto("Department", "Departamento", "text")
        }
        },
        storedProcedure: "stp_ReporteTrabajadores_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-trabajadores-01",
        Title = "Reporte Detallado de Trabajadores con Salarios y Contratos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Nombre Completo", "string", null, true),
        new BrowserColumnDto("WorkerType", "Tipo", "badge", null, true, "center"),
        new BrowserColumnDto("EmploymentContractType", "Tipo Contrato", "string", null, true),
        new BrowserColumnDto("DailyWage", "Salario Diario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IntegratedDailyWage", "SDI", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MonthlyWage", "Salario Mensual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaymentFrequency", "Periodicidad", "string", null, true, "center"),
        new BrowserColumnDto("WorkShift", "Turno", "string", null, true, "center"),
        new BrowserColumnDto("ImssClinicNumber", "Clínica IMSS", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina o Nombre", "text"),
        new BrowserFilterDto("WorkerType", "Tipo de Personal", "select"),
        new BrowserFilterDto("EmploymentContractType", "Tipo de Contrato", "select")
        }
        },
        storedProcedure: "stp_ReporteTrabajadores01_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-trabajadores-kardex2",
        Title = "Kardex Laboral e Historial de Movimientos de Personal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Nombre Completo", "string", null, true),
        new BrowserColumnDto("MovementDate", "Fecha Movimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "badge", null, true, "center"),
        new BrowserColumnDto("PreviousDailyWage", "Salario Anterior", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NewDailyWage", "Nuevo Salario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PreviousDepartment", "Depto Anterior", "string", null, true),
        new BrowserColumnDto("NewDepartment", "Nuevo Depto", "string", null, true),
        new BrowserColumnDto("Remarks", "Observaciones", "string", null, true),
        new BrowserColumnDto("CreatedBy", "Registrado Por", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina o Nombre", "text"),
        new BrowserFilterDto("MovementType", "Tipo de Movimiento", "select")
        }
        },
        storedProcedure: "stp_ReporteTrabajadoresKardex2_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-confronta-empleados",
        Title = "Reporte de Confronta IMSS vs Nómina vs Expediente Maestro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Nombre Completo", "string", null, true),
        new BrowserColumnDto("SocialSecurityNumber", "NSS", "string", null, true),
        new BrowserColumnDto("SbcSystem", "SBC Sistema", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SbcImss", "SBC IMSS SUA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DiscrepancyAmount", "Diferencia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("StatusComparison", "Estatus Confronta", "badge", null, true, "center"),
        new BrowserColumnDto("LastEmisionMonth", "Periodo SUA", "string", null, true, "center"),
        new BrowserColumnDto("DiscrepancyNotes", "Notas de Auditoría", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina, Nombre o NSS", "text"),
        new BrowserFilterDto("StatusComparison", "Resultado Confronta", "select")
        }
        },
        storedProcedure: "stp_ReporteConfrontaEmpleados_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-actualiza-salario-trabajadores-masivo",
        Title = "Actualización Masiva de Salarios y Modificaciones de Cuota Diaria",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Operador / Trabajador", "string", null, true),
        new BrowserColumnDto("PositionTitle", "Puesto", "string", null, true),
        new BrowserColumnDto("CurrentDailyWage", "Salario Actual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProposedDailyWage", "Salario Propuesto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PercentageIncrease", "Incremento (%)", "number", "0.00%", true, "center"),
        new BrowserColumnDto("EffectiveDate", "Fecha Efectiva", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina o Nombre", "text"),
        new BrowserFilterDto("PositionTitle", "Puesto", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ActualizaSalarioTrabajadoresMasivo_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-movimiento-trabajadores-sua",
        Title = "Movimientos Afiliatorios y Modificaciones Salariales ante el IMSS / SUA",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Colaborador", "string", null, true),
        new BrowserColumnDto("SocialSecurityNumber", "NSS", "string", null, true),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "badge", null, true, "center"),
        new BrowserColumnDto("PreviousSbc", "SBC Anterior", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NewSbc", "Nuevo SBC", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MovementDate", "Fecha Movimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SuaBatchIdentifier", "Lote SUA", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Envío", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina, Nombre o NSS", "text"),
        new BrowserFilterDto("MovementType", "Tipo Movimiento", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_MovimientoTrabajadoresSUA_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-prestamos-extraordinarios-caja-ahorro",
        Title = "Préstamos Extraordinarios de Caja de Ahorro",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPrestamo", "Folio Préstamo", "string"),
        new("Colaborador", "Colaborador", "string"),
        new("MontoSolicitado", "Monto Solicitado", "currency"),
        new("TotalAPagar", "Total a Pagar", "currency"),
        new("PlazoQuincenas", "Plazo (Qnas)", "number"),
        new("DescuentoQuincenal", "Descuento Qnal", "currency"),
        new("SaldoPendiente", "Saldo Actual", "currency"),
        new("Estatus", "Estatus", "string"),
        new("FechaSolicitud", "Fecha Solicitud", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Colaborador", "string"),
        new("estatus", "Estatus Préstamo", "string")
        }
        },
        storedProcedure: "stp_PrestamosExtraordinariosCajaAhorro_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-cajade-ahorro-aportaciones",
        Title = "Reporte Consolidado de Aportaciones a Caja de Ahorro",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Periodo", "Periodo Caja", "string"),
        new("Colaborador", "Colaborador", "string"),
        new("NumeroEmpleado", "No. Empleado", "string"),
        new("TipoAportacion", "Tipo Aportación", "string"),
        new("MontoAportacion", "Importe Aportado", "currency"),
        new("FechaAportacion", "Fecha Aportación", "date"),
        new("PeriodoNomina", "Quincena Nómina", "string"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Empleado / Nombre", "string"),
        new("tipoAportacion", "Tipo Aportación", "string")
        }
        },
        storedProcedure: "stp_ReporteCajadeAhorroAportaciones_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-pagos-prestamo-caja-ahorro",
        Title = "Amortizaciones y Pagos de Préstamos de Caja de Ahorro",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPrestamo", "Folio Préstamo", "string"),
        new("Colaborador", "Colaborador", "string"),
        new("FechaPago", "Fecha Pago", "date"),
        new("MontoCapital", "Capital Amortizado", "currency"),
        new("MontoInteres", "Interés Ordinario", "currency"),
        new("TotalPago", "Total Pagado", "currency"),
        new("MetodoPago", "Método de Pago", "string"),
        new("PeriodoNomina", "Quincena Nómina", "string"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Préstamo / Colaborador", "string"),
        new("metodoPago", "Método de Pago", "string")
        }
        },
        storedProcedure: "stp_PagosPrestamoCajaAhorro_Browser_Select_v1"
        );
    }
}
