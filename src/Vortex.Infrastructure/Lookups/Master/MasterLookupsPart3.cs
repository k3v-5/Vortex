using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "control-antidoping-toxicologico",
        DisplayName = "Control Toxicológico y Antidoping Horas de Servicio / DOT",
        StoredProcedureName = "stp_ControlAntidoping_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "TestFolio",
        VisibleColumns = new[] { "Id", "TestFolio", "EmployeeFullName", "Reason", "TestType", "TestDateUtc", "BreathAlcoholLevel", "ResultStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "consultas-recetas-medicas",
        DisplayName = "Consultas y Recetas Médicas Ocupacionales",
        StoredProcedureName = "stp_HistorialMedico_Consulta_Receta",
        IdColumn = "Id",
        DescriptionColumn = "DiagnosisCie10",
        CodeColumn = "PrescriptionFolio",
        VisibleColumns = new[] { "Id", "PrescriptionFolio", "EmployeeFullName", "ConsultationDateUtc", "DiagnosisCie10", "TreatingDoctorName" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "evaluaciones-transporte-limpio",
        DisplayName = "Evaluaciones y Galardones Transporte Limpio / Eficiencia",
        StoredProcedureName = "stp_TransporteLimpio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AwardLevel",
        CodeColumn = "AssessmentYear",
        VisibleColumns = new[] { "Id", "AssessmentYear", "EconomicNumber", "AwardLevel", "AwardScore", "CarbonIntensityGramsCo2PerTonKm" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cascos-usados-renovado",
        DisplayName = "Padrón de Cascos Usados Elegibles para Renovado",
        StoredProcedureName = "stp_CascosUsadosRenovado_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TireCode",
        CodeColumn = "DotSerialNumber",
        VisibleColumns = new[] { "Id", "TireCode", "DotSerialNumber", "AccumulatedRetreadCycles", "EvaluationVerdict", "RetreadPlantName" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "equipos-telefonia-disponibles",
        DisplayName = "Inventario de Equipos Telefónicos y Tablets Disponibles",
        StoredProcedureName = "stp_Telefonia_Equipos_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "Model",
        CodeColumn = "Imei",
        VisibleColumns = new[] { "Id", "Brand", "Model", "Imei", "SerialNumber", "DeviceType", "CommercialValue", "Status", "BatteryHealthPercentage" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "chips-sim-disponibles",
        DisplayName = "Chips / Tarjetas SIM y Líneas Celulares",
        StoredProcedureName = "stp_Telefonia_Chip_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "PhoneNumber",
        CodeColumn = "SimCardIccid",
        VisibleColumns = new[] { "Id", "SimCardIccid", "PhoneNumber", "NetworkShortNumber", "CarrierCompany", "BillingCutoffDay", "Status", "RoamingEnabled" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "planes-telefonia-catalogo",
        DisplayName = "Catálogo de Planes Tarifarios de Telefonía Móvil",
        StoredProcedureName = "stp_Telefonia_Plan_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "PlanName",
        CodeColumn = "PlanName",
        VisibleColumns = new[] { "Id", "PlanName", "IncludedDataGigabytes", "IncludedMinutesAllCarriers", "MonthlyRentPrice", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "accesorios-telefonia-disponibles",
        DisplayName = "Accesorios y Consumibles de Telefonía Disponibles",
        StoredProcedureName = "stp_Telefonia_Accesorios_SelectPick_R20250516",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "AccessoryType", "Brand", "SerialNumber", "ConditionState", "CommercialValue", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tags-telepeaje-activos",
        DisplayName = "Tags de Telepeaje (IAVE / TeleVía / Pase)",
        StoredProcedureName = "stp_ElectronicTollTags_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "TagNumber",
        CodeColumn = "TagProvider",
        VisibleColumns = new[] { "Id", "TagNumber", "TagProvider", "AssignedVehicleEconomicNumber", "AssignedDriverFullName", "BalanceAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "plantillas-checklist-seguridad",
        DisplayName = "Plantillas de Checklist de Seguridad Operativa",
        StoredProcedureName = "stp_CheckListPlantillas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "TemplateName",
        CodeColumn = "TemplateCode",
        VisibleColumns = new[] { "Id", "TemplateCode", "TemplateName", "VehicleType", "Version", "TotalCheckpoints" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "accesorios-seguridad-normativos",
        DisplayName = "Catálogo de Accesorios y Equipamiento de Seguridad",
        StoredProcedureName = "stp_AccesoriosInspeccion_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentName",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "Id", "EquipmentCode", "EquipmentName", "Category", "StandardQuantityRequired", "NormativeReference" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "convenios-cfcrl-pendientes",
        DisplayName = "Expedientes y Convenios Conciliatorios CFCRL",
        StoredProcedureName = "stp_FiniquitoConveniosCFCRL_List",
        IdColumn = "Id",
        DescriptionColumn = "ConciliatorOfficialName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CfcrlBranchOffice", "ConciliatorOfficialName", "ScheduledAudienciaUtc", "RatificationStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "turnos-comedor-activos",
        DisplayName = "Turnos de Alimentos y Servicios Disponibles",
        StoredProcedureName = "stp_ComedorTurnos_Select",
        IdColumn = "Id",
        DescriptionColumn = "ShiftName",
        CodeColumn = "ServiceType",
        VisibleColumns = new[] { "Id", "ShiftName", "ServiceType", "StartTime", "EndTime", "FullMealPriceToCompany" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["DiningFacilityId"] = 0
        }
        });

        register(new LookupDefinition
        {
        Key = "vales-comedor-pendientes",
        DisplayName = "Vales y Cupones Digitales Pendientes de Canje",
        StoredProcedureName = "stp_ValesComedor_Pendientes_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "VoucherFolio",
        VisibleColumns = new[] { "Id", "VoucherFolio", "EmployeeNumber", "EmployeeFullName", "ServiceType", "ValidDateUtc", "QrSecurityToken" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "uniformes-epp-activos",
        DisplayName = "Catálogo de Prendas y Equipos de Protección Personal (EPP / NOM-017 / NOM-113)",
        StoredProcedureName = "stp_UniformesEPP_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Name", "Category", "StandardNorm", "UnitCost", "StockQuantity", "YardLocation" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cursos-capacitacion-activos",
        DisplayName = "Cursos de Capacitación y Adiestramiento STPS",
        StoredProcedureName = "stp_Cursos_List",
        IdColumn = "Id",
        DescriptionColumn = "CourseName",
        CodeColumn = "CourseCode",
        VisibleColumns = new[] { "Id", "CourseCode", "CourseName", "StandardTopicNorm", "Modality", "TotalDurationHours", "InstructorName", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
