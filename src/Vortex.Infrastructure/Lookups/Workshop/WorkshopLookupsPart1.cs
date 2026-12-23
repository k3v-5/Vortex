using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Workshop;

public static class WorkshopLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "talleres",
        DisplayName = "Talleres de Mantenimiento",
        StoredProcedureName = "stp_Talleres_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "ID",
        VisibleColumns = new[] { "ID", "Nombre", "Descripcion", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "mecanicos-taller",
        DisplayName = "Mecánicos y Personal de Taller",
        StoredProcedureName = "stp_Trabajadores_GetTrabajadoresByTaller",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "idTrabajador", "NombreCompleto", "RFC", "Puesto", "Apodo" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["Filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "llantas-inventario-disponibles",
        DisplayName = "Catálogo de Neumáticos Disponibles en Almacén",
        StoredProcedureName = "stp_LlantasDisponibles_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Model",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "Id", "TireCode", "SerialNumber", "Brand", "Model", "Size", "CurrentTreadDepthMm", "ConditionStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "talleres-mantenimiento-activos",
        DisplayName = "Talleres de Mantenimiento Activos (Patio y Externos)",
        StoredProcedureName = "stp_TalleresMantenimiento_Pick_v1",
        IdColumn = "WorkshopCode",
        DescriptionColumn = "WorkshopName",
        CodeColumn = "WorkshopType",
        VisibleColumns = new[] { "WorkshopCode", "WorkshopName", "WorkshopType", "YardLocation", "HourlyLaborRate", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "codigos-falla-dtc",
        DisplayName = "Códigos de Falla Telemáticos DTC SAE J1939 / OBD-II",
        StoredProcedureName = "stp_CodigosFallaDTC_Pick_v1",
        IdColumn = "DtcFormattedCode",
        DescriptionColumn = "Description",
        CodeColumn = "DashLamp",
        VisibleColumns = new[] { "DtcFormattedCode", "SpnCode", "FmiCode", "SystemCategory", "DashLamp", "Status" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "incidencias-taller-pendientes",
        DisplayName = "Incidencias Activas y Códigos de Falla Reportados",
        StoredProcedureName = "stp_IncidenciasTaller_Pick_v1",
        IdColumn = "IncidentFolio",
        DescriptionColumn = "IncidentDescription",
        CodeColumn = "UnitEconomicNumber",
        VisibleColumns = new[] { "IncidentFolio", "UnitEconomicNumber", "SpnFmiCode", "SeverityLevel", "DashLamp", "BlockDispatch", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "llantas-inventario-disponibles",
        DisplayName = "Neumáticos en Almacén Disponibles para Montaje",
        StoredProcedureName = "stp_LlantasDisponibles_Pick_v1",
        IdColumn = "TireCode",
        DescriptionColumn = "DotSerialNumber",
        CodeColumn = "BrandModel",
        VisibleColumns = new[] { "TireCode", "DotSerialNumber", "BrandModel", "SizeSpecification", "RecommendedAxleType", "TreadDepthMm", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "posiciones-ejes-llantas",
        DisplayName = "Posiciones de Neumático por Eje Vehicular (Tractos y Cajas)",
        StoredProcedureName = "stp_PosicionesLlantas_Pick_v1",
        IdColumn = "PositionCode",
        DescriptionColumn = "PositionName",
        CodeColumn = "AxleType",
        VisibleColumns = new[] { "PositionCode", "PositionName", "AxleNumber", "AxleType", "RecommendedPressure" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "ordenes-renovado-proveedor",
        DisplayName = "Órdenes de Renovado y Recauchutado de Cascos",
        StoredProcedureName = "stp_LlantasRenovado_Pick_v1",
        IdColumn = "RetreadFolio",
        DescriptionColumn = "RetreadSupplierName",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "RetreadFolio", "TireCode", "DotSerialNumber", "RetreadSupplierName", "TreadPattern", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "neumaticos-rfid-activos",
        DisplayName = "Neumáticos con Chip RFID Activo",
        StoredProcedureName = "stp_NeumaticosRfid_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TireCode",
        CodeColumn = "RfidTagEpcHex",
        VisibleColumns = new[] { "Id", "TireCode", "RfidTagEpcHex", "ProtocolStandard", "PairedByTechnician", "LastScannedLocation", "IsActiveTag" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "condiciones-llantas-catalogo",
        DisplayName = "Catálogo de Condiciones Operativas de Neumáticos",
        StoredProcedureName = "stp_CondicionesLlantas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConditionName",
        CodeColumn = "ConditionCode",
        VisibleColumns = new[] { "Id", "ConditionCode", "ConditionName", "IsUsableInOperation", "RequiresRetreadProcessing", "IsScrapFinalState" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "medidas-llantas-catalogo",
        DisplayName = "Catálogo de Medidas y Especificaciones Dimensionales",
        StoredProcedureName = "stp_MedidasLlantas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SizeCode",
        CodeColumn = "SizeCode",
        VisibleColumns = new[] { "Id", "SizeCode", "NominalWidthMm", "AspectRatioPercentage", "RimDiameterInches", "ConstructionType", "SpeedRating" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "danios-llantas-catalogo",
        DisplayName = "Catálogo Clasificado de Averías y Daños TMC RP 216",
        StoredProcedureName = "stp_DaniosLlantas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DamageName",
        CodeColumn = "DamageCode",
        VisibleColumns = new[] { "Id", "DamageCode", "DamageName", "TireZoneAffected", "SeverityGrade", "RequiresImmediateDismount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "marcas-modelos-llantas",
        DisplayName = "Catálogo Maestro de Fabricantes y Modelos de Neumático",
        StoredProcedureName = "stp_MarcasModelosLlantas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ModelName",
        CodeColumn = "BrandName",
        VisibleColumns = new[] { "Id", "BrandName", "ModelName", "TargetAxleApplication", "OriginalTreadDepthMm", "IsEpaEficienciaVerified" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "llantas-inventario-patio",
        DisplayName = "Inventario de Neumáticos en Patio",
        StoredProcedureName = "stp_Llantas_Patio_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "Brand",
        CodeColumn = "TireCode",
        VisibleColumns = new[] { "Id", "TireCode", "Brand", "Model", "SizeSpecification", "TireCondition", "TreadDepthMm", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "llantas-montadas-activas",
        DisplayName = "Neumáticos Montados en Unidades",
        StoredProcedureName = "stp_LlantasMontadas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "PositionCode",
        CodeColumn = "MountingFolio",
        VisibleColumns = new[] { "Id", "MountingFolio", "TireCode", "UnitEconomicNumber", "PositionCode", "MountingOdometerKm", "CalibratedTorqueFootPounds" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
