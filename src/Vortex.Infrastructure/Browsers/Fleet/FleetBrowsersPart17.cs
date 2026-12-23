using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart17
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "mapa-localidades-grid",
        Title = "Catálogo Cartográfico de Localidades, Patios y Geocercas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LocationName", "Nombre Localidad", "string", null, true, "left"),
        new BrowserColumnDto("LocationType", "Tipo Punto", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "string", null, true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "string", null, true, "center"),
        new BrowserColumnDto("RadiusMeters", "Radio (m)", "number", "0", true, "right"),
        new BrowserColumnDto("FullAddress", "Dirección Completa", "string", null, true, "left"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre o Dirección", "text"),
        new BrowserFilterDto("LocationType", "Tipo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_LocalidadesTramosMapa_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pricing-tarifa-xkm-grid",
        Title = "Matriz de Tarifas por Kilómetro y Tipo de Unidad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VehicleType", "Tipo Unidad", "string", null, true, "center"),
        new BrowserColumnDto("MinKmRange", "Km Min", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("MaxKmRange", "Km Max", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("StandardRatePerKm", "Tarifa Estándar ($/km)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("SpecializedRatePerKm", "Tarifa Especializada ($/km)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DeadheadRatePerKm", "Km Vacío ($/km)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("MinimumBaseFreightFee", "Flete Mínimo", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("VehicleType", "Configuración Vehicular", "text"),
        new BrowserFilterDto("IsActive", "Activo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PricingTarifaXKM_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "unidades-maquinaria-grid",
        Title = "Parque de Maquinaria Pesada, Grúas Industriales y Tolvas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("MachineryType", "Tipo Maquinaria", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("ModelYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("CurrentHourMeter", "Horómetro Actual (hrs)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("OperatingCapacityTons", "Capacidad (Ton)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("HourlyRentalRate", "Tarifa por Hora", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AssignedBaseLocation", "Base Operativa", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Económico, Marca o Modelo", "text"),
        new BrowserFilterDto("MachineryType", "Tipo de Maquinaria", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_UnidadesMaquinaria_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "unidades-relleno-sanitario-grid",
        Title = "Padrón Ambiental de Vehículos y Tolvas para Relleno Sanitario",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("VehiclePlates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("EnvironmentalPermitNumber", "No. Permiso SEMARNAT", "string", null, true, "center"),
        new BrowserColumnDto("LandfillFacilityName", "Relleno Sanitario / Destino", "string", null, true, "left"),
        new BrowserColumnDto("AuthorizedVolumeCapacityM3", "Capacidad (m³)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("MaxGrossPayloadTons", "Carga Máxima (Ton)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("AuthorizedWasteCategory", "Categoría Residuos", "string", null, true, "center"),
        new BrowserColumnDto("PermitExpirationDate", "Vigencia Permiso", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Status", "Estatus Permiso", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Económico, Placas o Permiso", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_UnidadesRellenoSanitario_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "resumen-venta-operador-grid",
        Title = "Resumen de Facturación y Ventas por Operador y Día",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("OperatorId", "ID Operador", "number", null, true, "center"),
        new BrowserColumnDto("OperatorFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("OperationalDateUtc", "Fecha Operativa", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("CompletedTripsCount", "Viajes Concluidos", "number", null, true, "center"),
        new BrowserColumnDto("FreightBilledAmountMxn", "Flete Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccessorialsAmountMxn", "Maniobras / Extras", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDailyRevenueMxn", "Venta Total Día", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DriverEarnedCommissionMxn", "Comisión Operador", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Operador", "text")
        }
        },
        storedProcedure: "stp_ResumenVentaXOperadorXDia_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "resumen-unidades-negocio-grid",
        Title = "Rendimiento Operativo y Márgenes por Unidad de Negocio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BusinessUnitCode", "Código UN", "string", null, true, "center"),
        new BrowserColumnDto("BusinessUnitName", "Unidad de Negocio", "string", null, true, "left"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("GrossRevenuesMxn", "Ingresos Brutos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OperatingCostsMxn", "Costos Operativos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OperatingMarginMxn", "Margen Operativo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProfitMarginPercent", "Margen (%)", "number", "#,##0.00'%'", true, "right"),
        new BrowserColumnDto("ActiveFleetCount", "Flota Activa", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Unidad de Negocio", "text")
        }
        },
        storedProcedure: "stp_ResumentUnidadesNegocio_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "checklists-inspeccion-grid",
        Title = "Bitácora de Checklists de Inspección Físico-Mecánica y Seguridad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ChecklistFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("InspectionType", "Tipo Inspección", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "No. Tractor", "string", null, true, "center"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("CurrentOdometerKm", "Odómetro (Km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("CriticalDefectsCount", "Defectos Críticos", "number", null, true, "center"),
        new BrowserColumnDto("OverallAssessment", "Dictamen Final", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Unidad", "text")
        }
        },
        storedProcedure: "stp_ChecklistInspeccion_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-unidades-master-grid",
        Title = "Padrón Maestro de Unidades, Remolques y Equipamiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("LicensePlates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("VehicleType", "Tipo Vehículo", "string", null, true, "center"),
        new BrowserColumnDto("BrandName", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("ModelYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("CurrentOdometerKm", "Odómetro (Km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("AssignedBaseLocation", "Patio Asignado", "string", null, true, "left"),
        new BrowserColumnDto("OperationalStatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Económico o Placas", "text")
        }
        },
        storedProcedure: "stp_ReporteUnidades_List"
        );
    }
}
