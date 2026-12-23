using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditorias-cabina-accesorios",
        Title = "Bitácora de Auditorías Físicas de Cabina Físico-Mecánica y Seguridad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AuditDate", "Fecha Auditoría", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("UnitEco", "Económico Unidad", "string", null, true, "center"),
        new BrowserColumnDto("OperatorFullName", "Operador de Ruta", "string", null, true, "left"),
        new BrowserColumnDto("InspectorFullName", "Inspector de Patio", "string", null, true, "left"),
        new BrowserColumnDto("HasExtinguisherValid", "Extintor Vigente", "boolean", null, true, "center"),
        new BrowserColumnDto("HasReflectiveTriangles", "3 Triángulos NOM", "boolean", null, true, "center"),
        new BrowserColumnDto("HasSatellitePadlockGps", "Candado Satelital GPS", "boolean", null, true, "center"),
        new BrowserColumnDto("HasHazmatSpillKit", "Kit HazMat Derrames", "boolean", null, true, "center"),
        new BrowserColumnDto("MissingItemsCount", "Faltantes Detectados", "number", null, true, "center"),
        new BrowserColumnDto("CalculatedPayrollDeduction", "Deducción Nómina", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ResultStatus", "Dictamen Conforme", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida (Unidad, Inspector, Operador)", "text"),
        new BrowserFilterDto("resultStatus", "Dictamen", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_InspeccionEquipoHerramienta_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-asignar",
        Title = "Mesa de Asignación: Pedidos Pendientes de Unidad y Operador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerPurchaseOrder", "Orden Compra", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledLoadingDateUtc", "Fecha Programada Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("CargoType", "Tipo Carga", "string", null, true, "center"),
        new BrowserColumnDto("TotalWeightKg", "Peso (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalPieces", "Piezas", "number", null, true, "center"),
        new BrowserColumnDto("EstimatedKm", "Kms Estimados", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("FreightRateAmount", "Tarifa Flete", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Cliente / Origen", "text")
        }
        },
        storedProcedure: "stp_PedidosPendientesAsignar_Listar_V9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "costos-viaje-v2",
        Title = "Costeo Avanzado por Tipo de Unidad y Operador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VehicleConfiguration", "Tipo de Activo", "string", null, true),
        new BrowserColumnDto("OperatorCategory", "Categoría de Operador", "string", null, true),
        new BrowserColumnDto("LoadedRatePerKm", "Pago Cargado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EmptyRatePerKm", "Pago Vacío", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("MinKm", "Km Mínimos", "number", null, true, "right"),
        new BrowserColumnDto("MaxKm", "Km Máximos", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Filtrar por Unidad u Operador", "text")
        }
        },
        storedProcedure: "stp_costosviajes2_Grid_select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-operadores-mesa",
        Title = "Mesa de Control de Liquidaciones de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("PeriodNumber", "Periodo", "number", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TractorUnitCode", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("TotalDistanceKm", "Km Totales", "number", "{0:N1}", true, "right"),
        new BrowserColumnDto("TotalPerceptions", "Percepciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalDeductions", "Deducciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto a Pagar", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Operador o Unidad", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_masterBitacorasConsulta_v12"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-operadores-avanzada",
        Title = "Mesa Avanzada de Liquidación de Viajes y Kilómetros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TripsCount", "No. Viajes", "number", null, true, "center"),
        new BrowserColumnDto("FreightTotalBilled", "Flete Facturado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TripBaseSalary", "Salario Base", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("MileageCommissions", "Comisiones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PerformanceBonuses", "Bonos", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DieselYieldKmPerLiter", "Rendimiento Diésel", "number", "{0:N2} km/L", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto Liquidado", "currency", "{0:C2}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio u Operador", "text")
        }
        },
        storedProcedure: "stp_Liquidacion_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizar-liquidaciones-operador",
        Title = "Mesa de Autorización y Desautorización de Liquidaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TotalPerceptions", "Percepciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalDeductions", "Deducciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedByUser", "Autorizado Por", "string", null, true),
        new BrowserColumnDto("AuthorizedAtUtc", "Fecha Autoriza", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Folio", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_AutorizarLiquidacion_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-liquidaciones-master",
        Title = "Catálogo Maestro de Liquidaciones de Operador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("PeriodNumber", "Periodo", "number", null, true, "center"),
        new BrowserColumnDto("NetPayableAmount", "Neto Pagar", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_LiquidacionesMaster_Insert"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "descuentos-peaje-operadores",
        Title = "Monitor de Descuentos a Operadores y Permisionarios por Cruces No Autorizados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CrossingFolio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("CarrierName", "Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("FinancialImpact", "Monto a Descontar", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Resolution", "Resolución", "string", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación / Nómina", "string", null, true, "center"),
        new BrowserColumnDto("ResolvedAtUtc", "Fecha Aplicación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("OperatorName", "Operador", "text"),
        new BrowserFilterDto("SettlementFolio", "Folio Liquidación", "text")
        }
        },
        storedProcedure: "stp_Conciliacion_CasetasIave_CargoOperador"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-caseta-entradas-salidas",
        Title = "Control de Caseta y Bitácora Gate Pass",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("GatePassFolio", "Folio Pase", "string", null, true, "center"),
        new BrowserColumnDto("AccessType", "Tipo Acceso", "string", null, true, "center"),
        new BrowserColumnDto("VehicleType", "Tipo Vehículo", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Tractor / Unidad", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("CheckInTimeUtc", "Fecha/Hora Caseta", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("SecuritySealNumber", "Sello Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("Passed17PointInspection", "Insp. 17 Puntos", "boolean", null, true, "center"),
        new BrowserColumnDto("AssignedSlotNumber", "Cajón Asignado", "string", null, true, "center"),
        new BrowserColumnDto("GateGuardUser", "Guardia Caseta", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("GatePassFolio", "Folio Pase", "text"),
        new BrowserFilterDto("AccessType", "Tipo Acceso", "text"),
        new BrowserFilterDto("TractorEconomicNumber", "Tractor", "text"),
        new BrowserFilterDto("TrailerEconomicNumber", "Remolque", "text")
        }
        },
        storedProcedure: "stp_ControlUnidadesEnPatio_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "layout-cajones-inventario",
        Title = "Layout de Cajones, Bahías e Inventario de Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SlotNumber", "Cajón / Bahía", "string", null, true, "center"),
        new BrowserColumnDto("SlotZone", "Zona / Bloque", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus Cajón", "string", null, true, "center"),
        new BrowserColumnDto("OccupyingEquipmentNumber", "Equipo Ocupante", "string", null, true, "center"),
        new BrowserColumnDto("OccupiedSinceUtc", "Ocupado Desde", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("IsDockBay", "Es Bahía Dock", "boolean", null, true, "center"),
        new BrowserColumnDto("HasElectricalPlugReefer", "Conexión Reefer", "boolean", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("SlotNumber", "No. Cajón", "text"),
        new BrowserFilterDto("SlotZone", "Zona", "text"),
        new BrowserFilterDto("Status", "Estatus", "text"),
        new BrowserFilterDto("OccupyingEquipmentNumber", "Equipo", "text")
        ]
        },
        storedProcedure: "stp_UnidadesEnPatio_List"
        );
    }
}
