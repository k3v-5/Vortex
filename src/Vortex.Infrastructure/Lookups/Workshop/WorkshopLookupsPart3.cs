using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Workshop;

public static class WorkshopLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-bahias-talleres-disponibles",
        DisplayName = "Bahías y Estaciones de Servicio en Talleres",
        StoredProcedureName = "stp_WorkshopBays_Pick_v1",
        IdColumn = "BayCode",
        DescriptionColumn = "BayName",
        CodeColumn = "WorkshopName",
        VisibleColumns = new[] { "BayCode", "BayName", "WorkshopName", "BayType", "IsOccupied", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-planes-mantenimiento-preventivo",
        DisplayName = "Planes Maestros de Mantenimiento Preventivo (A, B, C)",
        StoredProcedureName = "stp_PreventativeMaintenancePlans_Pick_v1",
        IdColumn = "PlanCode",
        DescriptionColumn = "PlanName",
        CodeColumn = "IntervalKm",
        VisibleColumns = new[] { "PlanCode", "PlanName", "IntervalKm", "IntervalDays", "EstimatedHours", "IsMandatory" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-catalogo-tareas-taller",
        DisplayName = "Catálogo Maestro de Tareas Estándar de Mantenimiento",
        StoredProcedureName = "stp_WorkshopStandardTasks_Pick_v1",
        IdColumn = "TaskCode",
        DescriptionColumn = "TaskName",
        CodeColumn = "VehicleSystemCode",
        VisibleColumns = new[] { "TaskCode", "TaskName", "VehicleSystemCode", "StandardHours", "IsPreventative", "BlocksUnitDispatch" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-insumos-tareas-mantenimiento",
        DisplayName = "Refacciones e Insumos Obligatorios por Tarea de Mantenimiento",
        StoredProcedureName = "stp_TaskRequiredSupplies_Pick_v1",
        IdColumn = "PartItemCode",
        DescriptionColumn = "PartDescription",
        CodeColumn = "StandardQuantity",
        VisibleColumns = new[] { "PartItemCode", "PartDescription", "StandardQuantity", "UnitOfMeasure", "EstimatedUnitCostMxn", "IsMandatoryReplacement" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "maquinaria-pedido-lookup",
        DisplayName = "Catálogo de Maquinaria Pesada y Fichas Técnicas",
        StoredProcedureName = "stp_OrdenServicioMaquinariaPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "MachineryType",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Folio", "MachineryType", "Brand", "Model", "OperatingWeightTons", "OverweightPermitFolio" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-en-servicio-taller-lookup",
        DisplayName = "Remolques en Servicio de Taller / Mantenimiento",
        StoredProcedureName = "stp_RemolquesServicio_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "EquipmentCode", "Folio", "OrderType", "Priority", "WorkshopLocation", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-mantenimiento-remolques",
        DisplayName = "Órdenes de Mantenimiento de Remolques y Dollys",
        StoredProcedureName = "stp_PickMantenimientoRemolques_List_v1",
        IdColumn = "id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "TrailerNumber", "TrailerType", "MaintenanceType", "Status", "ScheduledDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-kits-reparacion-valvulas-relay",
        DisplayName = "Kits de Reparación y Mantenimiento de Válvulas Relay",
        StoredProcedureName = "stp_PickKitsReparacionValvulasRelay_List_v1",
        IdColumn = "id",
        DescriptionColumn = "Manufacturer",
        CodeColumn = "ValveCode",
        VisibleColumns = new[] { "id", "ValveCode", "Manufacturer", "PartNumber", "RelayCrackPressurePsi", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-kits-refacciones",
        DisplayName = "Kits y Ensambles de Refacciones de Mantenimiento",
        StoredProcedureName = "stp_ProductosKit_Select",
        IdColumn = "Id",
        DescriptionColumn = "KitName",
        CodeColumn = "KitCode",
        VisibleColumns = new[] { "Id", "KitCode", "KitName", "MaintenanceCategory", "EstimatedTotalCost", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-asigna-llanta",
        DisplayName = "Neumáticos Disponibles para Asignación y Montaje",
        StoredProcedureName = "stp_LlantasDisponiblesMontaje_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TireCode",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "TireCode", "SerialNumber", "Brand", "Model", "Size", "CurrentTreadDepthMm", "WarehouseLocation" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-condicion-de-entrada-llantas",
        DisplayName = "Condiciones de Entrada e Inspección de Cascos",
        StoredProcedureName = "stp_CondicionEntradaLlantas_Pick_v1",
        IdColumn = "Code",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Code", "Description", "Category", "IsAcceptableForRetread" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-danos-llanta",
        DisplayName = "Catálogo de Daños, Cortes y Desgastes Irregulares",
        StoredProcedureName = "stp_DanosLlantas_Pick_v1",
        IdColumn = "Code",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Code", "Description", "SeverityLevel", "Repairable" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-desasignar-llanta",
        DisplayName = "Neumáticos Montados Activos para Desmontaje",
        StoredProcedureName = "stp_LlantasMontadasDesasignar_Pick_v1",
        IdColumn = "AssignmentId",
        DescriptionColumn = "TireCode",
        CodeColumn = "UnitEconomicNumber",
        VisibleColumns = new[] { "AssignmentId", "TireCode", "UnitEconomicNumber", "WheelPosition", "MountDateUtc", "MountTreadDepthMm" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-inspeccion-llantas",
        DisplayName = "Bitácora de Inspecciones de Patio Registradas",
        StoredProcedureName = "stp_InspeccionesLlantas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InspectionFolio",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "Id", "InspectionFolio", "TireCode", "UnitEconomicNumber", "AverageTreadDepthMm", "SemaphoreStatus", "InspectionDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedor-llantas",
        DisplayName = "Plantas Renovadoras y Proveedores de Neumáticos",
        StoredProcedureName = "stp_ProveedoresLlantas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BusinessName",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "BusinessName", "BrandAuthorized", "ContactPhone" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ultimas-inspecciones-llanta",
        DisplayName = "Últimas Inspecciones Registradas por Neumático",
        StoredProcedureName = "stp_UltimasInspeccionesLlanta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InspectionFolio",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "Id", "InspectionFolio", "TireCode", "AverageTreadDepthMm", "SemaphoreStatus", "ActionTaken", "InspectionDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-renovado-llantas",
        DisplayName = "Órdenes de Renovado y Cascos en Proceso",
        StoredProcedureName = "stp_LlantasRenovadoProceso_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RetreadFolio",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "Id", "RetreadFolio", "TireCode", "VendorProviderName", "CasingTrackingToken", "Status", "SentDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-servicio-asignacion-bitacora",
        DisplayName = "Órdenes de Servicio Asociadas a Bitácora",
        StoredProcedureName = "stp_OrdenServicioAsignacionBitacora",
        IdColumn = "Id",
        DescriptionColumn = "WorkOrderFolio",
        CodeColumn = "UnitEconomicNumber",
        VisibleColumns = new[] { "Id", "WorkOrderFolio", "UnitEconomicNumber", "Status", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-reporte-patios",
        DisplayName = "Selector de Detalle de Inventario y Posición en Patio",
        StoredProcedureName = "stp_DetalleReportePatios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "YardName",
        CodeColumn = "YardCode",
        VisibleColumns = new[] { "Id", "YardCode", "YardName", "TotalSpotsCapacity", "OccupiedSpots", "AvailableSpots" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-confirmar-cantidad-refaccion",
        DisplayName = "Confirmación de Cantidad y Lote de Refacciones",
        StoredProcedureName = "stp_ConfirmarCantidadRefaccion_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "PartDescription",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "ProductCode", "PartDescription", "QuantityRequested", "AvailableStock", "WarehouseLocationCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-venta-interna-refacciones",
        DisplayName = "Órdenes de Traspaso y Venta Interna de Refacciones",
        StoredProcedureName = "stp_VentaInternaRefacciones_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "FolioVentaInterna",
        CodeColumn = "FolioVentaInterna",
        VisibleColumns = new[] { "Id", "FolioVentaInterna", "OriginWarehouse", "DestinationWarehouse", "TotalAmount", "TransferDate" },
        RequiresCompanyId = true
        });

    }
}
