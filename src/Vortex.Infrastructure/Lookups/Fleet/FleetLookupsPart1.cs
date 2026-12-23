using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fleet;

public static class FleetLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "unidades-tracto",
        DisplayName = "Tractocamiones Disponibles",
        StoredProcedureName = "stp_Unidades_List_v3",
        IdColumn = "idUnidad",
        DescriptionColumn = "NumeroEconomico",
        CodeColumn = "Placas",
        VisibleColumns = new[] { "idUnidad", "NumeroEconomico", "Placas", "Modelo", "Marca" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "remolques",
        DisplayName = "Remolques y Cajas Disponibles",
        StoredProcedureName = "stp_RemolquesAsignacion_List_v3",
        IdColumn = "ID",
        DescriptionColumn = "NoEconomico",
        CodeColumn = "Placas",
        VisibleColumns = new[] { "ID", "NoEconomico", "Placas", "SubTipoUnidad", "Marca", "Modelo" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["TipoActivo"] = "REMOLQUE",
        ["User"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "unidades-activas",
        DisplayName = "Unidades Activas y Parque Vehicular",
        StoredProcedureName = "stp_Unidades_List_v1",
        IdColumn = "idUnidad",
        DescriptionColumn = "NoEconomico",
        CodeColumn = "Placas",
        VisibleColumns = new[] { "idUnidad", "NoEconomico", "Placas", "TipoUnidad", "Marca", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty,
        ["estatus"] = "DISPONIBLE"
        }
        });

        register(new LookupDefinition
        {
        Key = "tipos-unidad-sct",
        DisplayName = "Configuración Vehicular SAT / SICT",
        StoredProcedureName = "stp_Sct_TiposUnidad_List",
        IdColumn = "idTipoUnidad",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveSCT",
        VisibleColumns = new[] { "idTipoUnidad", "ClaveSCT", "Descripcion", "ConfiguracionEjes" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "unidades-telemetria-avl",
        DisplayName = "Unidades y Dispositivos de Telemetría AVL / IoT",
        StoredProcedureName = "stp_Mapa_ObtieneUltimaPosicionUnidad",
        IdColumn = "idUnidad",
        DescriptionColumn = "NoEconomico",
        CodeColumn = "DispositivoGps",
        VisibleColumns = new[] { "idUnidad", "NoEconomico", "Placas", "DispositivoGps", "ProveedorGps", "EstatusOperativo" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "geocercas-activas",
        DisplayName = "Geocercas y Puntos de Control Logístico",
        StoredProcedureName = "stp_Geocercas_List_v1",
        IdColumn = "idGeocerca",
        DescriptionColumn = "Nombre",
        CodeColumn = "CodigoGeocerca",
        VisibleColumns = new[] { "idGeocerca", "CodigoGeocerca", "Nombre", "Tipo", "Categoria", "LimiteVelocidad" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "inspecciones-previa-viaje",
        DisplayName = "Inspecciones Físico-Mecánicas Previa al Viaje (Físico-Mecánica)",
        StoredProcedureName = "stp_Inspeccion_UnidadesPreviaViaje_Select",
        IdColumn = "id",
        DescriptionColumn = "NoEconomico",
        CodeColumn = "NombreOperador",
        VisibleColumns = new[] { "id", "NoEconomico", "NombreOperador", "Fecha", "OverallResult", "IsOutOfService" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "polizas-seguro-vigentes",
        DisplayName = "Pólizas de Seguro de Flota y Carga Vigentes",
        StoredProcedureName = "stp_Unidades_SegurosAdicionales_Pick_v1",
        IdColumn = "PolicyFolio",
        DescriptionColumn = "InsuranceCarrierName",
        CodeColumn = "PolicyType",
        VisibleColumns = new[] { "PolicyFolio", "InsuranceCarrierName", "PolicyType", "InsuredSumAmount", "PolicyExpirationUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "equipo-permisionarios-disponible",
        DisplayName = "Tractores y Remolques de Permisionarios Disponibles",
        StoredProcedureName = "stp_RemolquesAsignar_Propietario_List",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "LicensePlate",
        VisibleColumns = new[] { "Id", "EconomicNumber", "LicensePlate", "VehicleConfiguration", "DriverFullName", "InsuranceCarrier", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "asignaciones-permisionarios-activas",
        DisplayName = "Asignaciones de Flete Subcontratado en Ruta",
        StoredProcedureName = "stp_SeguimientoBitacorasLogisticaPermisionario_v2",
        IdColumn = "AssignmentFolio",
        DescriptionColumn = "ClientName",
        CodeColumn = "AssignmentFolio",
        VisibleColumns = new[] { "AssignmentFolio", "ClientName", "OriginCity", "DestinationCity", "AgreedFreightRate", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "verificaciones-ambientales-unidades",
        DisplayName = "Certificados de Verificación Ambiental Vigentes",
        StoredProcedureName = "stp_VerificacionesAmbientales_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "HologramType",
        CodeColumn = "VerificationCertificateFolio",
        VisibleColumns = new[] { "Id", "VerificationCertificateFolio", "EconomicNumber", "VerificationPeriod", "HologramType", "ValidToUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "asignaciones-telefonia-activas",
        DisplayName = "Asignaciones y Resguardos de Telefonía Móvil Activos",
        StoredProcedureName = "stp_Telefonia_Asginacion_Pick_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "AssignmentFolio",
        VisibleColumns = new[] { "Id", "AssignmentFolio", "EmployeeFullName", "SimChipPhoneNumber", "DeviceModelAndImei", "AssignmentDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "inspecciones-previa-viaje-vigentes",
        DisplayName = "Inspecciones Físico-Mecánicas Pre-Viaje Vigentes",
        StoredProcedureName = "stp_Inspeccion_UnidadesPick_Select",
        IdColumn = "Id",
        DescriptionColumn = "UnitEconomicNumber",
        CodeColumn = "InspectionFolio",
        VisibleColumns = new[] { "Id", "InspectionFolio", "UnitEconomicNumber", "DriverFullName", "InspectorFullName", "OverallStatusLamp", "InspectionDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-accesorios",
        DisplayName = "Telefonía Celular, SIMs y Dispositivos Móviles",
        StoredProcedureName = "stp_TelefoniaAsignacionAccesorios_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ImeiNumber",
        VisibleColumns = new[] { "Id", "ItemCode", "Name", "ImeiNumber", "SimCardNumber", "PhoneNumber", "Brand", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-computo-accesorios",
        DisplayName = "Equipos de Cómputo, Laptops y Scanners OBD",
        StoredProcedureName = "stp_EquipoComputoAsignacionAccesorios_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Name", "SerialNumber", "Brand", "Model", "WarrantyExpirationDate", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-responsable-accesorios",
        DisplayName = "Responsables de Resguardos y Actas Activas",
        StoredProcedureName = "stp_ResponsableAsignacionAccesorios_List",
        IdColumn = "Id",
        DescriptionColumn = "ResponsibleSignerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "ResponsibleSignerName", "EmployeeFullName", "UnitPlateOrEco", "AssignmentDate", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tags-peaje",
        DisplayName = "Padrón de Dispositivos Electrónicos de Peaje (TAGs IAVE / PASE / TeleVía)",
        StoredProcedureName = "stp_Unidades_TarjetasPeajes_List",
        IdColumn = "ID",
        DescriptionColumn = "noTarjeta",
        CodeColumn = "Proveedor",
        VisibleColumns = new[] { "ID", "noTarjeta", "Proveedor", "Saldo", "Estatus", "idUnidad", "NumEconomico" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
