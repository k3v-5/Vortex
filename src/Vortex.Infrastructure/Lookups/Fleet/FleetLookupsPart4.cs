using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fleet;

public static class FleetLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-reubicar-ubicacion-unidades-patio",
        DisplayName = "Reubicación de Unidades en Patio",
        StoredProcedureName = "stp_EntradaSalidaPatio_ReubicarVin",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "StayFolio",
        VisibleColumns = new[] { "Id", "StayFolio", "EconomicNumber", "AssignedSlotNumber", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-asignar-tareas-preventivos",
        DisplayName = "Asignación de Rutinas y Tareas Preventivas a Flota",
        StoredProcedureName = "stp_MttoPreventivo_RelacionaUnidad_v3",
        IdColumn = "Id",
        DescriptionColumn = "PlanTitle",
        CodeColumn = "PlanCode",
        VisibleColumns = new[] { "Id", "PlanCode", "PlanTitle", "TargetVehicleType", "IntervalKilometers", "IntervalDays" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-asignar-tareas-preventivos-historico",
        DisplayName = "Historial de Asignaciones de Rutinas Preventivas",
        StoredProcedureName = "stp_MttoPreventivo_SelectRelacionUnidad_Log",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "PlanTitle", "StartingOdometerKms", "AssignedDateUtc", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidacion-amarradores",
        DisplayName = "Asignación de Amarres y Maniobras en Bitácoras",
        StoredProcedureName = "stp_AsignacionAmarresBitacoras_Amarradores",
        IdColumn = "Id",
        DescriptionColumn = "LasherWorkerName",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "ReceiptFolio", "EconomicNumber", "LasherWorkerName", "ManeuverDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedido-en-asignacion",
        DisplayName = "Pedidos Validados Listos para Asignación de Flota",
        StoredProcedureName = "stp_PedidoEnAsignaciones_Select_20260817",
        IdColumn = "Id",
        DescriptionColumn = "ClienteRazonSocial",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "Id", "FolioPedido", "ClienteRazonSocial", "RutaNombre", "FechaCarga", "TipoUnidadRequerida", "EstatusOperativo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedidos-asignacion",
        DisplayName = "Pedidos de Carga Pendientes de Despacho",
        StoredProcedureName = "stp_PedidosPendietesAsignar_5_List",
        IdColumn = "Id",
        DescriptionColumn = "ClienteNombre",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "Id", "FolioPedido", "ClienteNombre", "Origen", "Destino", "TipoRemolque", "FechaProgramada" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-asignacion-consolida-patios",
        DisplayName = "Cuadrillas y Operadores de Maniobras Consolidadas en Patio",
        StoredProcedureName = "stp_Team_buscarDatos_Filtro2",
        IdColumn = "Id",
        DescriptionColumn = "NombreCuadrilla",
        CodeColumn = "CodigoTeam",
        VisibleColumns = new[] { "Id", "CodigoTeam", "NombreCuadrilla", "Supervisor", "Turno", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-accesorios-unidad",
        DisplayName = "Accesorios, Sellos y Lonas de Remolques",
        StoredProcedureName = "stp_AccesoriosUnidad_List",
        IdColumn = "Id",
        DescriptionColumn = "NombreAccesorio",
        CodeColumn = "NumeroSerie",
        VisibleColumns = new[] { "Id", "NumeroSerie", "NombreAccesorio", "TipoEquipo", "Cantidad", "EstadoFisico" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-accesorios",
        DisplayName = "Inventario de Accesorios y Equipamiento de Unidades",
        StoredProcedureName = "stp_AccesoriosUnidades_List",
        IdColumn = "Id",
        DescriptionColumn = "NumeroEconomico",
        CodeColumn = "FolioInventario",
        VisibleColumns = new[] { "Id", "FolioInventario", "NumeroEconomico", "TipoUnidad", "ExtintorVigente", "KitSeguridad" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-id-asignacion-accesorios-herramientas",
        DisplayName = "Asignación de Herramientas y Sellos a Bitácora",
        StoredProcedureName = "Stp_AsignacionAccesoriosHerramientas_List",
        IdColumn = "Id",
        DescriptionColumn = "FolioBitacora",
        CodeColumn = "NumeroAsignacion",
        VisibleColumns = new[] { "Id", "NumeroAsignacion", "FolioBitacora", "Operador", "Unidad", "FechaAsignacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidad-asignacion-accesorios-herramientas",
        DisplayName = "Verificación de Herramientas y Sellos de Operador",
        StoredProcedureName = "stp_BuscarOperadorAccesorios",
        IdColumn = "Id",
        DescriptionColumn = "OperadorNombre",
        CodeColumn = "NumeroEmpleado",
        VisibleColumns = new[] { "Id", "NumeroEmpleado", "OperadorNombre", "TotalHerramientas", "SellosAsignados", "EstatusVerificacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-activo-unidad",
        DisplayName = "Tipos de Activos por Unidad",
        StoredProcedureName = "stp_TipoActivoUnidad_Select",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "ID", "Clave", "Descripcion", "EsMotorizado", "TasaDepreciacion" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-contenedores",
        DisplayName = "Contenedores e Intermodal",
        StoredProcedureName = "stp_UnidadesContenedores_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NumeroContenedor",
        CodeColumn = "NumeroContenedor",
        VisibleColumns = new[] { "Id", "NumeroContenedor", "TipoTamano", "Naviera", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-extranjeras",
        DisplayName = "Cajas y Unidades Extranjeras US/CAN",
        StoredProcedureName = "stp_ConsultaUnidadesExtranjeras_V3_r20260415",
        IdColumn = "Id",
        DescriptionColumn = "LineaExtranjera",
        CodeColumn = "NoEconomico",
        VisibleColumns = new[] { "Id", "NoEconomico", "LineaExtranjera", "Placas", "EstadoPlacas" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-asignacion",
        DisplayName = "Asignaciones Team Activas",
        StoredProcedureName = "stp_TeamAsignacion_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Ruta",
        CodeColumn = "CodigoTeam",
        VisibleColumns = new[] { "Id", "CodigoTeam", "Ruta", "Operadores", "FechaAsignacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-asignacion-consolida",
        DisplayName = "Consolidado de Asignaciones Team",
        StoredProcedureName = "stp_TeamAsignacionConsolida_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ResumenConsolidado",
        CodeColumn = "FolioConsolidado",
        VisibleColumns = new[] { "Id", "FolioConsolidado", "ResumenConsolidado", "TotalViajes", "KmsTotales" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-asignacion-consolida-patios",
        DisplayName = "Consolidado de Asignaciones Team en Patios",
        StoredProcedureName = "stp_TeamAsignacionConsolidaPatios_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PatioUbicacion",
        CodeColumn = "FolioPatio",
        VisibleColumns = new[] { "Id", "FolioPatio", "PatioUbicacion", "CuadrillasEnEspera" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-asignacion-valida",
        DisplayName = "Validación de Horas de Servicio y Bitácora Team",
        StoredProcedureName = "stp_TeamAsignacionValida_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ResultadoValidacion",
        CodeColumn = "CodigoValidacion",
        VisibleColumns = new[] { "Id", "CodigoValidacion", "ResultadoValidacion", "Aprobado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-de-venta-pago-categoria",
        DisplayName = "Tarifas Adicionales por Categoría Vehicular",
        StoredProcedureName = "stp_ConvenioVenta_PagoCategoriaUnidad_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VehicleCategory",
        CodeColumn = "VehicleCategory",
        VisibleColumns = new[] { "Id", "CustomerAgreementId", "VehicleCategory", "ModelYearMin", "ModelYearMax", "SurchargePerKm", "GuaranteedPerformanceKmL" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-asignacion",
        DisplayName = "Asignaciones de Telefonía a Operadores",
        StoredProcedureName = "stp_Telefonia_Asignacion_Pick_v1",
        IdColumn = "idAsignacion",
        DescriptionColumn = "nombreTrabajador",
        CodeColumn = "folioAsignacion",
        VisibleColumns = new[] { "idAsignacion", "folioAsignacion", "nombreTrabajador", "numeroTelefono", "imei", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-asignacion-accesorios",
        DisplayName = "Accesorios Asignados a Personal",
        StoredProcedureName = "stp_Telefonia_AsignacionAccesorios_Pick_v1",
        IdColumn = "idAsignacionAccesorio",
        DescriptionColumn = "descripcionAccesorio",
        CodeColumn = "idAsignacion",
        VisibleColumns = new[] { "idAsignacionAccesorio", "idAsignacion", "descripcionAccesorio", "cantidad", "estadoEntrega" },
        RequiresCompanyId = true
        });

    }
}
