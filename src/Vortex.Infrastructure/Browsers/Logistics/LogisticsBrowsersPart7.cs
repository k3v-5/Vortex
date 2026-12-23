using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rutas-clientes-convenios",
        Title = "Monitor de Rutas Comerciales y Tarifas de Clientes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("BillingType", "Tipo Cobro", "string", null, true, "center"),
        new BrowserColumnDto("RatePerKm", "Tarifa por KM", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RatePerTrip", "Tarifa por Viaje", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RatePerPassenger", "Tarifa Pasajero", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EffectiveStartDateUtc", "Inicio Vigencia", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("EffectiveEndDateUtc", "Fin Vigencia", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CustomerName", "Cliente", "text"),
        new BrowserFilterDto("AgreementFolio", "Convenio", "text")
        }
        },
        storedProcedure: "stp_RutasCliente_Select_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "itinerario-detalle-ruta",
        Title = "Itinerario Secuencial y Tramos de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SequenceOrder", "Secuencia", "number", null, true, "center"),
        new BrowserColumnDto("LegCode", "Código Tramo", "string", null, true, "center"),
        new BrowserColumnDto("LegName", "Nombre del Tramo", "string", null, true, "left"),
        new BrowserColumnDto("CumulativeDistanceKm", "Km Acumulados", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("EstimatedLegDurationMinutes", "Duración Est. (min)", "number", null, true, "right"),
        new BrowserColumnDto("IsMandatoryLeg", "Obligatorio", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("LegName", "Tramo", "text")
        }
        },
        storedProcedure: "stp_rutas_detalle_select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "patios-maestro-monitor",
        Title = "Monitor Maestro de Patios e Instalaciones Logísticas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("YardCode", "Clave", "string", null, true, "center"),
        new BrowserColumnDto("YardName", "Nombre del Patio", "string", null, true, "left"),
        new BrowserColumnDto("LocationCity", "Ciudad / Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("TotalSlotCapacity", "Capacidad Cajones", "number", null, true, "right"),
        new BrowserColumnDto("TotalDockBays", "Bahías / Docks", "number", null, true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center"),
        new BrowserColumnDto("AuditHash", "Sello de Integridad Integridad", "string", null, false, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("YardCode", "Clave Patio", "text"),
        new BrowserFilterDto("YardName", "Nombre Patio", "text"),
        new BrowserFilterDto("IsActive", "Estatus Activo", "boolean")
        }
        },
        storedProcedure: "stp_Patios_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "maniobras-mulas-patio",
        Title = "Monitor de Maniobras de Mulas / Shunt Movements",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MovementFolio", "Folio Maniobra", "string", null, true, "center"),
        new BrowserColumnDto("TargetEquipmentNumber", "Equipo Objetivo", "string", null, true, "center"),
        new BrowserColumnDto("HostlerVehicleNumber", "Mula / Hostler", "string", null, true, "center"),
        new BrowserColumnDto("HostlerDriverName", "Operador de Mula", "string", null, true, "left"),
        new BrowserColumnDto("OriginNode", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationNode", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("RequestedAtUtc", "Solicitada", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("CompletedAtUtc", "Completada", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("IsBillable", "Facturable", "boolean", null, true, "center"),
        new BrowserColumnDto("BillingAmount", "Tarifa Maniobra", "currency", "{0:C2}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("MovementFolio", "Folio Maniobra", "text"),
        new BrowserFilterDto("TargetEquipmentNumber", "Equipo Objetivo", "text"),
        new BrowserFilterDto("HostlerVehicleNumber", "Mula Hostler", "text"),
        new BrowserFilterDto("Status", "Estatus Maniobra", "text")
        }
        },
        storedProcedure: "stp_MovimientoPatio_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "viaticos-pendientes-comprobar",
        Title = "Monitor de Viáticos Pendientes de Comprobar y Saldo en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Viático", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("DisbursedAmount", "Monto Dispersado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalVoucherExpenses", "Total Comprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceDifference", "Saldo Pendiente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DepartureDateUtc", "Fecha Salida", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EstimatedReturnDateUtc", "Fecha Retorno", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("employee", "Operador / Empleado", "text"),
        new BrowserFilterDto("isOverdue", "Solo Vencidos", "boolean", DefaultValue: "false")
        }
        },
        storedProcedure: "stp_Viaticos_PendientesComprobar_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historico-comprobantes-viaticos",
        Title = "Histórico Analítico de Comprobantes y Gastos de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AdvanceFolio", "Folio Anticipo", "string", null, true, "center"),
        new BrowserColumnDto("ExpenseConceptName", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("DocumentFolio", "Folio / Ticket", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("FiscalUuid", "UUID Fiscal SAT", "string", null, true, "center"),
        new BrowserColumnDto("ExpenseDateUtc", "Fecha Gasto", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OperationalVerifiedBy", "Auditor Operativo", "string", null, true, "left"),
        new BrowserColumnDto("AccountingVerifiedBy", "Auditor Fiscal", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("vendorRfc", "RFC Proveedor", "text")
        }
        },
        storedProcedure: "stp_Viaticos_HistoricoComprobantes_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacoras-pendientes-liquidar",
        Title = "Bitácoras y Viajes Concluidos Pendientes de Liquidar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AssignmentOrderId", "ID Asignación", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("OperatorFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("RouteName", "Ruta / Itinerario", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Kms Totales", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("FreightAmount", "Importe Flete", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TripArrivalDateUtc", "Fecha Llegada", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PendingDays", "Días Pendiente", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("unitEconomicNumber", "Unidad", "text")
        }
        },
        storedProcedure: "stp_BitacorasPendientesLiquidar_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "torre-control-viajes-monitor",
        Title = "Torre de Control de Viajes y Monitoreo Satelital en Tiempo Real",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Tracking", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("VehicleEconomicNumber", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Dist. Total (km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("CoveredDistanceKm", "Recorrido (km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingDistanceKm", "Restante (km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentCheckpointName", "Punto Actual", "string", null, true, "left"),
        new BrowserColumnDto("LastSpeedKph", "Vel. (km/h)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LastFuelLevelPercentage", "Combustible (%)", "number", "##0.0%", true, "right"),
        new BrowserColumnDto("SecurityRiskLevel", "Nivel Riesgo", "number", null, true, "center"),
        new BrowserColumnDto("PanicAlertActive", "Pánico", "boolean", null, true, "center"),
        new BrowserColumnDto("RouteDeviationDetected", "Desvío", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus Bitácora", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("riskLevel", "Nivel Riesgo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TorreControlViajes_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacoras-seguimiento-logistica",
        Title = "Bitácoras de Seguimiento de Viaje y Rendición Operativa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("PlannedDepartureUtc", "Salida Planificada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ActualDepartureUtc", "Salida Real", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("PlannedEtaUtc", "ETA Planificada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ActualArrivalUtc", "Llegada Real", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("DelayMinutes", "Retraso (min)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FirstControllerName", "Monitoreador", "string", null, true, "left"),
        new BrowserColumnDto("SecondSupervisorName", "Supervisor", "string", null, true, "left"),
        new BrowserColumnDto("DigitalSealSha256", "Sello Digital Integridad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("fechaInicio", "Desde", "date"),
        new BrowserFilterDto("fechaFin", "Hasta", "date"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BitacorasSeguimientoLogistica_Browse_v1"
        );
    }
}
