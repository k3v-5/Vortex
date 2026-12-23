using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rutas",
        Title = "Catálogo de Rutas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LocalidadOrigen", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("LocalidadDestino", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("Kilometros", "Kilómetros", "number", "0.00", true, "right"),
        new BrowserColumnDto("No. Tramos", "No. Tramos", "number", null, true, "center"),
        new BrowserColumnDto("Predeterminada", "Predeterminada", "string", null, true, "center"),
        new BrowserColumnDto("Aprovadapor", "Aprobada Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Filtro General", "text"),
        new BrowserFilterDto("LocalidadOrigen", "Origen", "text"),
        new BrowserFilterDto("LocalidadDestino", "Destino", "text")
        }
        },
        storedProcedure: "stp_Rutas_SelectPick"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-rutas",
        Title = "Catálogo de Rutas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LocalidadOrigen", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("LocalidadDestino", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("Kilometros", "Kilómetros", "number", "0.00", true, "right"),
        new BrowserColumnDto("No. Tramos", "No. Tramos", "number", null, true, "center"),
        new BrowserColumnDto("Predeterminada", "Predeterminada", "string", null, true, "center"),
        new BrowserColumnDto("Aprovadapor", "Aprobada Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Filtro General", "text"),
        new BrowserFilterDto("LocalidadOrigen", "Origen", "text"),
        new BrowserFilterDto("LocalidadDestino", "Destino", "text")
        }
        },
        storedProcedure: "stp_Rutas_SelectPick"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-cartaporte-timbrado",
        Title = "Monitoreo Carta Porte 3.1 SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "Folio Fiscal SAT", "string", null, true, "center"),
        new BrowserColumnDto("Origen", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("Destino", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("VehiclePlate", "Placa Tracto", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (KM)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("StampedAtUtc", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("VehiclePlate", "Placa", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: ""),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_ReporteTimbradoComplementoCartaPorte_select_v32"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-liquidaciones-viaje",
        Title = "Monitor Integral y Liquidación de Viajes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalKmTraveled", "Km Viaje", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("BaseFreightAmount", "Flete Base", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalExpensesAmount", "Gastos Comp.", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAdvancesAmount", "Anticipos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FuelDeductionAmount", "Deduc. Diésel", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetAmountToPay", "Saldo Neto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("OperatorName", "Operador", "text")
        }
        },
        storedProcedure: "stp_Liquidacion_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-internos-patio",
        Title = "Movimientos Internos de Patio (Hostler / Shunter Yard Movements)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("YardName", "Patio", "string", null, true, "left"),
        new BrowserColumnDto("TrailerOrContainerCode", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("OriginSpot", "Origen", "string", null, true, "center"),
        new BrowserColumnDto("DestinationSpot", "Destino", "string", null, true, "center"),
        new BrowserColumnDto("HostlerUnitCode", "Mula (Hostler)", "string", null, true, "center"),
        new BrowserColumnDto("HostlerDriverName", "Operador Maniobras", "string", null, true, "left"),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("RequestedAtUtc", "Solicitado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Priority", "Prioridad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("MovementType", "Tipo Movimiento", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_MovimientosPatio_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "resumen-operativo-coordinadores",
        Title = "Resumen Operativo y Rentabilidad por Coordinador de Despacho",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CoordinatorId", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CoordinatorName", "Coordinador", "string", null, true, "left"),
        new BrowserColumnDto("AssignedTrips", "Viajes Despachados", "number", null, true, "center"),
        new BrowserColumnDto("OtdPercentage", "OTD Logrado", "number", "0.00%", true, "right"),
        new BrowserColumnDto("GrossRevenue", "Facturación ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OperatingMargin", "Margen Operativo ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MarginPercentage", "Margen %", "number", "0.00%", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre Coordinador", "text")
        }
        },
        storedProcedure: "stp_ResumenCoordinadores_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "transacciones-dispensadores-patio",
        Title = "Despachos en Dispensadores de Patio y Auditoría de Odómetros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("TankCode", "Tanque Origen", "string", null, true, "center"),
        new BrowserColumnDto("DispenserHoseCode", "Bomba / Manguera", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Conductor", "string", null, true, "left"),
        new BrowserColumnDto("LitersDispensed", "Litros Despachados", "number", null, true, "right"),
        new BrowserColumnDto("OdometerKm", "Odómetro Tablero", "number", null, true, "right"),
        new BrowserColumnDto("EcmOdometerKm", "Odómetro ECM", "number", null, true, "right"),
        new BrowserColumnDto("CalculatedEfficiencyKmpl", "Rendimiento (km/l)", "number", null, true, "center"),
        new BrowserColumnDto("EfficiencyStatus", "Diagnóstico Rendimiento", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("EfficiencyStatus", "Rendimiento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("EconomicNumber", "No. Económico", "text")
        }
        },
        storedProcedure: "stp_TransaccionesDispensadores_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "solicitud-viaticos-gastos",
        Title = "Monitor de Solicitudes de Anticipos y Viáticos en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AdvanceFolio", "Folio Anticipo", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("RouteName", "Ruta de Viaje", "string", null, true, "left"),
        new BrowserColumnDto("TotalRequestedAmount", "Solicitado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAuthorizedAmount", "Autorizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDisbursedAmount", "Dispersado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalVouchedAmount", "Comprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceDifferenceAmount", "Saldo / Diferencia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("RequestDateUtc", "Fecha Solicitud", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Currency", "Moneda", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_SolicitudViaticos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tarifario-anticipos-fijos",
        Title = "Matriz de Tarifas Fijas y Presupuestos Sugeridos por Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PresetCode", "Clave Tarifa", "string", null, true, "center"),
        new BrowserColumnDto("RouteOrigin", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("RouteDestination", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("VehicleConfiguration", "Config. Vehicular", "string", null, true, "center"),
        new BrowserColumnDto("IsLoadedTrip", "Cargado", "boolean", null, true, "center"),
        new BrowserColumnDto("SuggestedTollsCash", "Casetas Efectivo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SuggestedEmergencyFuel", "Diésel Emergencia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SuggestedMealsAndLodging", "Comidas y Hospedaje", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SuggestedManeuversAndScale", "Báscula y Maniobras", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalSuggestedAmount", "Presupuesto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("VehicleConfiguration", "Vehículo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AnticiposFijos_Browser_v1"
        );
    }
}
