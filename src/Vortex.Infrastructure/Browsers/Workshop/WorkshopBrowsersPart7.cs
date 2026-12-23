using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-auditoria-sistemas-neumaticos",
        Title = "Auditoría de Estanqueidad y Caída de Presión Neumática",
        Columns = new[]
        {
        new BrowserColumnDto("TrailerNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDate", "Fecha Prueba", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("AirPressureLeakPsiPerMin", "Fuga Medida (psi/min)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MaxAllowedPsiPerMin", "Límite Máximo (psi/min)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("CircuitStatus", "Estado Circuito", "string", null, true, "center"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TrailerNumber", "Remolque", "text"),
        new BrowserFilterDto("CircuitStatus", "Estado Circuito", "select")
        }
        },
        storedProcedure: "stp_AuditoriaSistemasNeumaticos_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-alertas-mantenimiento-dollys",
        Title = "Monitor Preventivo de Quinta Rueda y Frenos en Dollys",
        Columns = new[]
        {
        new BrowserColumnDto("DollyNumber", "No. Dolly", "string", null, true, "center"),
        new BrowserColumnDto("DollyType", "Tipo (A / H)", "string", null, true, "center"),
        new BrowserColumnDto("FifthWheelSlackMm", "Holgura Quinta Rueda (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("DrawbarEyeCondition", "Ojo de Lanza", "string", null, true, "center"),
        new BrowserColumnDto("SafetyChainsStatus", "Cadenas de Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("AirBrakeResponseMs", "Respuesta Frenado (ms)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("OperationalStatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("DollyNumber", "No. Dolly", "text"),
        new BrowserFilterDto("OperationalStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_AlertasMantenimientoDollys_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-agrupado-nomina-amarradores",
        Title = "Reporte Agrupado y Liquidación de Servicios para Amarradores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WorkerEmployeeNumber", "No. Amarrador", "string", null, true, "center"),
        new BrowserColumnDto("WorkerFullName", "Nombre Amarrador", "string", null, true, "left"),
        new BrowserColumnDto("PeriodFolio", "Periodo", "string", null, true, "center"),
        new BrowserColumnDto("DayShiftsCount", "Turnos Diurnos", "number", null, true, "center"),
        new BrowserColumnDto("NightShiftsCount", "Turnos Nocturnos", "number", null, true, "center"),
        new BrowserColumnDto("HazmatLashingsCount", "Trincados HazMat", "number", null, true, "center"),
        new BrowserColumnDto("TotalGrossEarnings", "Total Devengado", "number", null, true, "right"),
        new BrowserColumnDto("GuaranteedMinimumAdjustment", "Ajuste Garantía", "number", null, true, "right"),
        new BrowserColumnDto("TotalDeductions", "Deducciones", "number", null, true, "right"),
        new BrowserColumnDto("NetDisbursed", "Neto a Pagar", "number", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Amarrador", "text"),
        new BrowserFilterDto("PeriodFolio", "Periodo", "text")
        }
        },
        storedProcedure: "stp_ReporteAgrupadoNominaAmarradores_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-detalle-reposicion",
        Title = "Auditoría de Equipos Telemáticos y Sensores GPS Sustituidos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReplacementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("NewSerialNumber", "Nuevo No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("NewImei", "Nuevo IMEI", "string", null, true, "center"),
        new BrowserColumnDto("ApprovalStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopDiagnosisNotes", "Detalle Técnico y Diagnóstico", "string", null, true, "left"),
        new BrowserColumnDto("AuthorizedAtUtc", "Fecha Aprobación", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad, Serie o IMEI", "text")
        }
        },
        storedProcedure: "stp_DetalleReposicion_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-informe-viaticos",
        Title = "Informe Ejecutivo de Viáticos, Anticipos y Saldos por Comprobar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("VoucherFolio", "Folio Vale", "string", null, true),
        new BrowserColumnDto("EmployeeCode", "Clave", "string", null, true),
        new BrowserColumnDto("EmployeeName", "Trabajador / Operador", "string", null, true),
        new BrowserColumnDto("ExpenseCategory", "Categoría", "badge", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Viaje", "string", null, true),
        new BrowserColumnDto("AdvancedAmount", "Monto Anticipado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VerifiedAmount", "Monto Comprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PendingBalanceAmount", "Saldo Pendiente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Operador o Categoría", "text")
        }
        },
        storedProcedure: "stp_InformeViaticos_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-estado-resultados",
        Title = "Consulta Ejecutiva de Estado de Resultados (P&L)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SectionTitle", "Sección / Rubro", "string", null, true),
        new BrowserColumnDto("AccountCode", "Cuenta", "string", null, true),
        new BrowserColumnDto("AccountName", "Nombre de Cuenta", "string", null, true),
        new BrowserColumnDto("CurrentMonthActual", "Mes Actual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentMonthBudget", "Presupuesto Mes", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VarianceAmount", "Variación $", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VariancePercent", "Variación %", "percent", "0.00%", true, "right"),
        new BrowserColumnDto("YearToDateActual", "Acumulado Anual", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cuenta, Rubro o Concepto", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "number", DefaultValue: "2026"),
        new BrowserFilterDto("FiscalMonth", "Periodo Mes", "number", DefaultValue: "10")
        }
        },
        storedProcedure: "Stp_ReporteEstadoResultadosGenerico_CentroCosto"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-seguimiento-solicitudes-servicio",
        Title = "Seguimiento y Atención de Solicitudes de Servicio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TicketFolio", "Folio Solicitud", "string", null, true),
        new BrowserColumnDto("Title", "Requerimiento", "string", null, true),
        new BrowserColumnDto("RequesterDepartment", "Departamento", "string", null, true),
        new BrowserColumnDto("RequesterUserName", "Solicitante", "string", null, true),
        new BrowserColumnDto("TicketType", "Tipo Solicitud", "string", null, true),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("ReportedAtUtc", "Fecha Registro", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("SlaCommittedHours", "SLA (Hrs)", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Título o Departamento", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ServiceDesk_ServiceRequests_Monitoring_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-nomina-reporte-provisiones-ejercicio",
        Title = "Auditoría Anual de Provisiones Devengadas por Ejercicio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ProvisionCode", "Concepto Pasivo", "string", null, true),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true),
        new BrowserColumnDto("BasePayrollAmount", "Masa Salarial", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProvisionAmountCalculated", "Provisionado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccumulatedYearToDateAmount", "Total Anual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number")
        }
        },
        storedProcedure: "stp_NominaReporteProvisionesEjercicio_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-recepcion-refacciones",
        Title = "Bandeja de Recepción y Control de Calidad de Refacciones Recibidas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ProductCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ProductName", "Refacción", "string", null, true),
        new BrowserColumnDto("QuantityReceived", "Cantidad Recibida", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitCost", "Costo Unitario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ItemStatus", "Estatus Inspección", "badge", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Recepción", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Refacción", "text"),
        new BrowserFilterDto("ItemStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Productos_Cambio_Articulos"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-salida-almacen-master",
        Title = "Bitácora Master de Salidas de Almacén y Vales de Entrega a Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Salida", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true),
        new BrowserColumnDto("DestinationOrder", "Orden Mtto / Destino", "string", null, true, "center"),
        new BrowserColumnDto("TotalItems", "Piezas Despachadas", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCost", "Costo Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DispensedTo", "Recibido Por", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Despacho", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Almacén o Destino", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Productos_SalidaAlmacen_Master"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-servicios-patios",
        Title = "Monitoreo de Servicios Ejecutados en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ServiceCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ServiceName", "Servicio Operativo", "string", null, true),
        new BrowserColumnDto("TargetVehicleEconomicNumber", "Unidad / Remolque", "string", null, true, "center"),
        new BrowserColumnDto("Quantity", "Cantidad", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitPrice", "Precio Unitario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCost", "Costo Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PerformedByOperatorName", "Operador / Proveedor", "string", null, true),
        new BrowserColumnDto("ExecutionDateUtc", "Fecha Ejecución", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Servicio o Unidad", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_MonitoreoServicioPatios"
        );
    }
}
