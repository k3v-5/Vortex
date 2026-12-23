using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Workshop;

public static class WorkshopLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "inspecciones-milimetricas-llantas",
        DisplayName = "Inspecciones Milimétricas y Telemetría",
        StoredProcedureName = "stp_InspeccionMilimetrica_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "WearStatusLamp",
        CodeColumn = "InspectionFolio",
        VisibleColumns = new[] { "Id", "InspectionFolio", "TireCode", "UnitEconomicNumber", "AverageTreadDepthMm", "TpmsMeasuredPressurePsi", "WearStatusLamp" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "rotaciones-llantas-patio",
        DisplayName = "Control de Rotaciones de Neumáticos",
        StoredProcedureName = "stp_RotacionLlantas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "RotationPattern",
        CodeColumn = "RotationFolio",
        VisibleColumns = new[] { "Id", "RotationFolio", "UnitEconomicNumber", "RotationPattern", "AppliedTorqueFootPounds", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "bajas-scrap-llantas",
        DisplayName = "Bajas Definitivas y Scrap de Neumáticos",
        StoredProcedureName = "stp_LlantasBajaScrap_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "DamageClassification",
        CodeColumn = "ScrapFolio",
        VisibleColumns = new[] { "Id", "ScrapFolio", "TireCode", "DamageClassification", "EcologicalDisposalCertificateNumber", "SalvageRecoveryAmount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-tareas-estandar-taller",
        DisplayName = "Catálogo Maestro de Tareas y Tiempos Estándar de Taller",
        StoredProcedureName = "stp_tareas_list",
        IdColumn = "id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "id", "Codigo", "Nombre", "TiempoEstimadoMinutos", "idSistema", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-citas-taller",
        DisplayName = "Agenda y Programación de Citas de Taller Mecánico",
        StoredProcedureName = "stp_Taller_Mtto_list",
        IdColumn = "idCita",
        DescriptionColumn = "FolioCita",
        CodeColumn = "NumeroEconomico",
        VisibleColumns = new[] { "idCita", "FolioCita", "idUnidad", "NumeroEconomico", "FechaCita", "Bahia", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-mecanicos-taller",
        DisplayName = "Técnicos Mecánicos, Eléctricos y Ayudantes de Taller",
        StoredProcedureName = "stp_TrabajadoresList",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NumeroEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NumeroEmpleado", "NombreCompleto", "Especialidad", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-insumos-tarea-mtto",
        DisplayName = "Requisición y Matriz de Refacciones por Tarea de Taller",
        StoredProcedureName = "stp_SelectMtto_MaterialRefacciones",
        IdColumn = "idInsumo",
        DescriptionColumn = "DescripcionArticulo",
        CodeColumn = "CodigoArticulo",
        VisibleColumns = new[] { "idInsumo", "CodigoArticulo", "DescripcionArticulo", "CantidadSugerida", "UnidadMedida" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-taller-externo",
        DisplayName = "Facturas y CFDI de Proveedores de Taller Externo",
        StoredProcedureName = "stp_Tipo_ServicioMttoExterno_List",
        IdColumn = "idFactura",
        DescriptionColumn = "FolioFactura",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "idFactura", "UUID", "FolioFactura", "RFCProveedor", "ImporteTotal", "EstatusFiscal" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-posiciones-ejes-llantas",
        DisplayName = "Posiciones de Ejes y Esquemas de Montaje de Neumáticos",
        StoredProcedureName = "stp_TireAxleSchemePositions_Pick_v1",
        IdColumn = "PositionCode",
        DescriptionColumn = "PositionName",
        CodeColumn = "PositionCode",
        VisibleColumns = new[] { "VehicleConfiguration", "AxleNumber", "PositionCode", "PositionName", "AxleFunction", "Side", "DualPlacement" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-modelos-disenos-llantas",
        DisplayName = "Modelos y Diseños de Banda de Rodamiento de Neumáticos",
        StoredProcedureName = "stp_TireModelDesigns_Pick_v1",
        IdColumn = "ModelCode",
        DescriptionColumn = "ModelName",
        CodeColumn = "BrandName",
        VisibleColumns = new[] { "BrandName", "ModelCode", "ModelName", "SizeSpecification", "TireTypeCategory", "OriginalTreadDepthMm", "ProjectedUsefulLifeKm" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-marcas-llantas",
        DisplayName = "Marcas Fabricantes de Neumáticos para Flota",
        StoredProcedureName = "stp_TireBrands_Pick_v1",
        IdColumn = "BrandName",
        DescriptionColumn = "BrandName",
        CodeColumn = "BrandName",
        VisibleColumns = new[] { "BrandName", "CountryOfOrigin", "IsApprovedVendor", "Status" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-medidas-llantas",
        DisplayName = "Medidas y Especificaciones de Rin de Neumáticos",
        StoredProcedureName = "stp_TireSizes_Pick_v1",
        IdColumn = "SizeSpecification",
        DescriptionColumn = "SizeSpecification",
        CodeColumn = "RimDiameter",
        VisibleColumns = new[] { "SizeSpecification", "RimDiameter", "SectionWidth", "AspectRadio", "TireStructure" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-llantas-especificaciones-activas",
        DisplayName = "Activos de Neumáticos y Ficha Técnica de Flota",
        StoredProcedureName = "stp_TireSpecifications_Pick_v1",
        IdColumn = "TireCode",
        DescriptionColumn = "DotCode",
        CodeColumn = "Brand",
        VisibleColumns = new[] { "TireCode", "Brand", "Model", "Size", "DotCode", "ConditionStatus", "CurrentTreadDepthMm", "CurrentUnitPlate", "CurrentPositionCode" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-dictamenes-danios-llantas",
        DisplayName = "Dictámenes Técnicos de Daño y Causalidad de Desecho",
        StoredProcedureName = "stp_TireDamageDiagnoses_Pick_v1",
        IdColumn = "DiagnosisFolio",
        DescriptionColumn = "DamageType",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "DiagnosisFolio", "TireCode", "UnitPlate", "PositionCode", "AffectedZone", "DamageType", "TechnicalVerdict", "DestructionCertificateFolio" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-servicios-talachas-ruta",
        DisplayName = "Auxilios Llanteros y Servicios de Talacha en Carretera",
        StoredProcedureName = "stp_TireRoadsideServices_Pick_v1",
        IdColumn = "ServiceFolio",
        DescriptionColumn = "RepairType",
        CodeColumn = "UnitPlate",
        VisibleColumns = new[] { "ServiceFolio", "UnitPlate", "TireCode", "RouteLocation", "RepairType", "ServiceProviderName", "ServiceCost", "ServiceDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-lotes-renovado-llantas",
        DisplayName = "Lotes de Cascos y Certificaciones en Plantas de Renovado",
        StoredProcedureName = "stp_TireRetreadBatches_Pick_v1",
        IdColumn = "BatchFolio",
        DescriptionColumn = "RetreadPlantName",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "BatchFolio", "TireCode", "RetreadCycleNumber", "RetreadPlantName", "AppliedTreadPattern", "AppliedTreadDepthMm", "Status", "PlantWarrantyCertificate" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-ordenes-mantenimiento-externo",
        DisplayName = "Órdenes de Reparación en Talleres Externos",
        StoredProcedureName = "stp_WorkshopExternalOrders_Pick_v1",
        IdColumn = "WorkOrderFolio",
        DescriptionColumn = "FailureDescription",
        CodeColumn = "TractorPlate",
        VisibleColumns = new[] { "WorkOrderFolio", "TractorPlate", "VendorName", "ServiceCategory", "AuthorizedBudgetMxn", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedores-talleres-externos",
        DisplayName = "Talleres Especializados y Proveedores Mecánicos Externos",
        StoredProcedureName = "stp_OutsideRepairVendors_Pick_v1",
        IdColumn = "VendorRfc",
        DescriptionColumn = "VendorName",
        CodeColumn = "VendorContactPhone",
        VisibleColumns = new[] { "VendorRfc", "VendorName", "VendorContactPhone", "ServiceSpecialty", "IsCtpatCertified", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-citas-bahias-taller",
        DisplayName = "Citas Programadas y Confirmadas en Bahías de Taller",
        StoredProcedureName = "stp_ShopBayAppointments_Pick_v1",
        IdColumn = "AppointmentFolio",
        DescriptionColumn = "ReasonCategory",
        CodeColumn = "TractorPlate",
        VisibleColumns = new[] { "AppointmentFolio", "TractorPlate", "WorkshopName", "ScheduledDateUtc", "EstimatedDurationHours", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
