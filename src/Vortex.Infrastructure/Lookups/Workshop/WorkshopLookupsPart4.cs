using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Workshop;

public static class WorkshopLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-marcas-productos-refacciones",
        DisplayName = "Marcas Homologadas de Refacciones y Fabricantes",
        StoredProcedureName = "stp_MarcasProductosRefacciones_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "BrandName",
        CodeColumn = "BrandCode",
        VisibleColumns = new[] { "Id", "BrandCode", "BrandName", "CountryOfOrigin", "IsCertifiedOem" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-kits-mantenimiento-catalogo",
        DisplayName = "Kits Preconfigurados de Mantenimiento Preventivo",
        StoredProcedureName = "stp_KitsMantenimiento_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "KitName",
        CodeColumn = "KitCode",
        VisibleColumns = new[] { "Id", "KitCode", "KitName", "MaintenanceServiceType", "EstimatedLaborHours", "StandardKitCost" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estatus-viajes-sin-tarifa",
        DisplayName = "Auditoría de Sub-Estatus y Viajes Pendientes de Tarifa",
        StoredProcedureName = "stp_Catalogos_OrdenServicioCatalogoSubEstatus",
        IdColumn = "Id",
        DescriptionColumn = "SubStatusDescription",
        CodeColumn = "SubStatusCode",
        VisibleColumns = new[] { "Id", "SubStatusCode", "SubStatusDescription", "Category", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-piezas-recuperadas-taller",
        DisplayName = "Refacciones y Núcleos Recuperados en Taller",
        StoredProcedureName = "stp_AlmacenRecuperacion_List",
        IdColumn = "Id",
        DescriptionColumn = "PartDescription",
        CodeColumn = "RecoveryFolio",
        VisibleColumns = new[] { "Id", "RecoveryFolio", "PartNumber", "PartDescription", "CorePartEligible", "InspectionStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-fallas-componentes-oem",
        DisplayName = "Catálogo de Componentes y Fallas Comunes OEM",
        StoredProcedureName = "stp_Mtto_Garantia_insert_4",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionFalla",
        CodeColumn = "ClaveComponente",
        VisibleColumns = new[] { "Id", "ClaveComponente", "DescripcionFalla", "Sistema", "OemBrand" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-rev",
        DisplayName = "Folios de Remisión y Valoración (REV)",
        StoredProcedureName = "stp_OrdenServicio_Consulta_CapturaREV",
        IdColumn = "Id",
        DescriptionColumn = "REV",
        CodeColumn = "ReferenciaTRK",
        VisibleColumns = new[] { "Id", "Referencia", "REV", "ReferenciaTRK", "DestinoCliente" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-servicio-agrupacion",
        DisplayName = "Órdenes de Servicio para Agrupación de Carga",
        StoredProcedureName = "stp_PickOrdenServicioAgrupacion_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "TripReference",
        VisibleColumns = new[] { "Id", "TripReference", "CustomerName", "OriginLocation", "DestinationLocation", "VehicleCount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-servicio-asignacion",
        DisplayName = "Órdenes de Servicio para Asignación Operativa",
        StoredProcedureName = "stp_OrdenServicioAsignacion_Select_2_v2",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "OriginLocation", "DestinationLocation", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-servicio-asignacion-acuerdo",
        DisplayName = "Órdenes de Servicio con Acuerdo Especial",
        StoredProcedureName = "stp_OrdenServicioAsignacionAcuerdo",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementCode",
        VisibleColumns = new[] { "Id", "Folio", "AgreementCode", "CustomerName", "OriginLocation", "DestinationLocation" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-servicio-asignacion-all",
        DisplayName = "Órdenes de Servicio - Asignación Consolidada",
        StoredProcedureName = "stp_PickOrdenServicioAsignacionAll",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "TripReference",
        VisibleColumns = new[] { "Id", "TripReference", "CustomerName", "DispatchType", "OriginLocation", "DestinationLocation" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-servicio-retorno",
        DisplayName = "Órdenes de Servicio para Retorno Operativo",
        StoredProcedureName = "stp_OrdenServicioRetorno",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "TripReference",
        VisibleColumns = new[] { "Id", "TripReference", "CustomerName", "OriginLocation", "DestinationLocation", "TotalDistanceKm" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-retornos",
        DisplayName = "Órdenes de Destino de Retorno y Devolución",
        StoredProcedureName = "sp_GetOrdenServicioDestinoDevolucion_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "ReturnType", "OriginLocation", "DestinationLocation" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-llantas-maestro",
        DisplayName = "Catálogo Maestro de Neumáticos de Flota",
        StoredProcedureName = "stp_Llantas_List_v2",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "SerialNumber", "BrandName", "ModelName", "SizeName", "TireType", "Status", "CurrentTreadDepthMm", "CurrentUnitEconomicNumber", "CurrentPosition" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-asigna-llanta",
        DisplayName = "Neumáticos Disponibles en Almacén para Asignación",
        StoredProcedureName = "stp_Unidades_Llantas_List_v3",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "BrandName", "SizeName", "TreadPatternType", "CurrentTreadDepthMm", "WarehouseName" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-desasignar-llanta",
        DisplayName = "Neumáticos Montados en Unidades Activas",
        StoredProcedureName = "stp_ReporteLlantasAsignadas_List",
        IdColumn = "Id",
        DescriptionColumn = "TireEconomicNumber",
        CodeColumn = "UnitEconomicNumber",
        VisibleColumns = new[] { "Id", "TireEconomicNumber", "UnitEconomicNumber", "PositionCode", "MountDateUtc", "MountOdometerKm", "MountTreadDepthMm" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-inspeccion-llantas",
        DisplayName = "Historial de Inspecciones y Semáforo de Llantas",
        StoredProcedureName = "stp_UltimasInspecciones_Llantas_List",
        IdColumn = "Id",
        DescriptionColumn = "TireEconomicNumber",
        CodeColumn = "WearStatus",
        VisibleColumns = new[] { "Id", "TireEconomicNumber", "UnitEconomicNumber", "InspectionDateUtc", "AverageDepthMm", "PressurePsi", "WearStatus", "InspectorName" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-renovado-llantas",
        DisplayName = "Órdenes de Renovado y Recauchutado de Cascos",
        StoredProcedureName = "stp_Llantas_Renovado_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "TireEconomicNumber",
        VisibleColumns = new[] { "Id", "Folio", "TireEconomicNumber", "RetreadProviderName", "RetreadTreadPattern", "Status", "AppliedDepthMm", "EstimatedCost" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-danios-llanta",
        DisplayName = "Catálogo de Daños y Fallas de Neumáticos",
        StoredProcedureName = "stp_ObtieneDaniosPorEmpresa",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "DamageCode",
        VisibleColumns = new[] { "Id", "DamageCode", "Name", "Severity", "RequiresImmediateUnmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-condicion-entrada-llantas",
        DisplayName = "Condiciones de Entrada e Inspección de Cascos",
        StoredProcedureName = "stp_CondicionDeEntradaLlantas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Estatus",
        VisibleColumns = new[] { "Id", "Nombre", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-marca-llantas",
        DisplayName = "Marcas de Neumáticos",
        StoredProcedureName = "stp_MarcaLlantas_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "BrandCode",
        VisibleColumns = new[] { "Id", "BrandCode", "Name", "CountryOfOrigin" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-medidas-llantas",
        DisplayName = "Medidas y Dimensiones de Neumáticos",
        StoredProcedureName = "stp_medidasllantas_list",
        IdColumn = "Id",
        DescriptionColumn = "SizeCode",
        CodeColumn = "SizeCode",
        VisibleColumns = new[] { "Id", "SizeCode", "RimDiameterInches", "WidthMm" },
        RequiresCompanyId = true
        });

    }
}
