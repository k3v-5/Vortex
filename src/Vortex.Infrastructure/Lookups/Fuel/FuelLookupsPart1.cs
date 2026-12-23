using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fuel;

public static class FuelLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "estaciones-diesel",
        DisplayName = "Estaciones y Patios de Carga de Diésel",
        StoredProcedureName = "stp_EstacionesDiesel_List_v2",
        IdColumn = "idEstacion",
        DescriptionColumn = "NombreEstacion",
        CodeColumn = "TipoEstacion",
        VisibleColumns = new[] { "idEstacion", "NombreEstacion", "TipoEstacion", "Ciudad", "PrecioConvenio" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "vales-diesel-pendientes",
        DisplayName = "Vales de Combustible por Redimir",
        StoredProcedureName = "stp_ValesDiesel_Pendientes_List_v1",
        IdColumn = "idVale",
        DescriptionColumn = "NoVale",
        CodeColumn = "NoVale",
        VisibleColumns = new[] { "idVale", "NoVale", "Unidad", "LitrosAutorizados", "FechaVencimiento" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tanques-autoconsumo-patio",
        DisplayName = "Tanques de Autoconsumo y Almacenamiento Diésel en Patio",
        StoredProcedureName = "stp_TanquesAutoconsumo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TankName",
        CodeColumn = "TankCode",
        VisibleColumns = new[] { "Id", "TankCode", "TankName", "YardLocationName", "FuelType", "CurrentVolumeLiters", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "dispensadores-combustible",
        DisplayName = "Dispensadores y Bombas de Despacho en Patio",
        StoredProcedureName = "stp_DispensadoresCombustible_Pick_v1",
        IdColumn = "DispenserHoseCode",
        DescriptionColumn = "DispenserHoseCode",
        CodeColumn = "TankCode",
        VisibleColumns = new[] { "DispenserHoseCode", "TankCode", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "vales-combustible-pendientes",
        DisplayName = "Vales de Combustible en Ruta Autorizados / Pendientes",
        StoredProcedureName = "stp_ValesCombustiblePendientes_Pick_v1",
        IdColumn = "VoucherFolio",
        DescriptionColumn = "StationName",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "VoucherFolio", "EconomicNumber", "OperatorName", "StationName", "AuthorizedLiters", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "estaciones-combustible-externas",
        DisplayName = "Estaciones de Combustible Externas de Convenio",
        StoredProcedureName = "stp_EstacionesCombustible_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Proveedor",
        VisibleColumns = new[] { "Id", "Nombre", "Proveedor", "Estatus" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "bahias-cajones-disponibles",
        DisplayName = "Bahías y Cajones de Estacionamiento en Patio",
        StoredProcedureName = "stp_PatiosEstacionamientoCajones_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "SlotNumber",
        CodeColumn = "SlotNumber",
        VisibleColumns = new[] { "Id", "SlotNumber", "BlockZone", "SlotType", "OccupancyStatus", "CurrentTrailerEconomicNumber" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-excepciones-despacho",
        DisplayName = "Excepciones e Incidencias de Despacho",
        StoredProcedureName = "stp_ExcepcionesDespacho_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "ExceptionReasonCode",
        VisibleColumns = new[] { "Id", "ExceptionReasonCode", "Description", "ReportedByUser", "CreatedAtUtc", "IsResolved" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-vale-diesel",
        DisplayName = "Vales de Combustible en Ruta",
        StoredProcedureName = "stp_PickValeDiesel_V5",
        IdColumn = "Id",
        DescriptionColumn = "DriverFullName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "UnitCode", "DriverFullName", "StationName", "AuthorizedLiters", "EstimatedTotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-carga-diesel",
        DisplayName = "Cargas de Combustible Registradas",
        StoredProcedureName = "stp_PickCargaDiesel_v3",
        IdColumn = "Id",
        DescriptionColumn = "TicketNumber",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "TicketNumber", "UnitCode", "DriverFullName", "StationName", "LitersCharged", "TotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-estaciones-diesel",
        DisplayName = "Estaciones de Servicio y Convenios Gasolineros",
        StoredProcedureName = "stp_PickEstacionesCargasDiesel_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "StationCode",
        VisibleColumns = new[] { "Id", "StationCode", "Name", "CorporateName", "AgreedDieselPrice", "AgreedUreaPrice", "City", "State" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cxp-cargas-diesel",
        DisplayName = "Facturas y Cargas de Diésel de Proveedores",
        StoredProcedureName = "stp_FacturaCompra_RelacionarFacturaProveedor_Select",
        IdColumn = "Id",
        DescriptionColumn = "EstacionProveedor",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EstacionProveedor", "Litros", "Importe", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-prestaciones-esquemas",
        DisplayName = "Esquemas y Tablas de Prestaciones de Nómina",
        StoredProcedureName = "stp_Nomina_Prestaciones_List_v2",
        IdColumn = "idPrestacion",
        DescriptionColumn = "NombreEsquema",
        CodeColumn = "CodigoEsquema",
        VisibleColumns = new[] { "idPrestacion", "CodigoEsquema", "NombreEsquema", "DiasAguinaldo", "PorcentajePrimaVacacional", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-diesel",
        DisplayName = "Facturas de Proveedores de Combustible Diésel",
        StoredProcedureName = "stp_FacturasProveedorDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "VendorLegalName",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "VendorLegalName", "TotalAmount", "ApprovalStatus", "IssuedAtUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-vales-diesel-activos",
        DisplayName = "Vales Electrónicos de Diésel",
        StoredProcedureName = "stp_FuelVouchers_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VoucherFolio",
        CodeColumn = "TractorPlate",
        VisibleColumns = new[] { "Id", "VoucherFolio", "TractorEconomicNumber", "TractorPlate", "DriverFullName", "AuthorizedLiters", "Status", "ExpiryDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-despachos-combustible",
        DisplayName = "Despachos y Cargas de Combustible Registradas",
        StoredProcedureName = "stp_FuelDispensations_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DispensationTicketFolio",
        CodeColumn = "DispensationTicketFolio",
        VisibleColumns = new[] { "Id", "DispensationTicketFolio", "FuelVoucherId", "DispensedLiters", "PricePerLiter", "TotalAmountMxn", "CalculatedKmPerLiter", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-autorizadas-combustible",
        DisplayName = "Tractocamiones Autorizados para Carga de Combustible",
        StoredProcedureName = "stp_FuelAuthorizedTractors_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "Plates",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Plates", "Brand", "ModelYear", "FuelTankCapacityLiters", "ExpectedKmPerLiter" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-operadores-combustible",
        DisplayName = "Operadores Autorizados con Licencia Vigente",
        StoredProcedureName = "stp_FuelAuthorizedDrivers_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "LicenseNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "LicenseNumber", "LicenseExpirationDate", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
