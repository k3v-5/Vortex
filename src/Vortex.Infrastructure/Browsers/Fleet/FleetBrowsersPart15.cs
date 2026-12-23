using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart15
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "modelos-vehiculos-grid",
        Title = "Modelos Especializados Vehiculares y Remolques de Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ModelCode", "Código Modelo", "string", null, true, "center"),
        new BrowserColumnDto("CommercialName", "Nombre Comercial", "string", null, true, "left"),
        new BrowserColumnDto("BrandName", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("VehicleCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("DefaultEngine", "Motor Estándar", "string", null, true, "left"),
        new BrowserColumnDto("AxleConfiguration", "Config. Ejes", "string", null, true, "center"),
        new BrowserColumnDto("GrossVehicleWeightRatingKg", "PBV Diseño (kg)", "number", null, true, "right"),
        new BrowserColumnDto("FuelType", "Combustible", "string", null, true, "center"),
        new BrowserColumnDto("DefaultPreventiveMaintenanceKm", "Intervalo Mtto (km)", "number", null, true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Motor", "text")
        }
        },
        storedProcedure: "stp_ModelosVehiculos_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "series-configuracion-precios-grid",
        Title = "Catálogo de Números de Serie y Trazabilidad por Unidad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SerialNumber", "Número de Serie", "string", null, true, "center"),
        new BrowserColumnDto("SeriesCode", "Serie Chasis", "string", null, true, "center"),
        new BrowserColumnDto("ComponentType", "Tipo Componente", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CurrentVehicleUnitNumber", "Unidad Asignada", "string", null, true, "center"),
        new BrowserColumnDto("CurrentVehicleVin", "VIN Unidad", "string", null, true, "center"),
        new BrowserColumnDto("ManufactureDateUtc", "Fecha Fabricación", "date", null, true, "center"),
        new BrowserColumnDto("InstallationDateUtc", "Fecha Instalación", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Serie, Componente o Unidad", "text")
        }
        },
        storedProcedure: "stp_SeriesConfiguracion_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "coordenadas-geodesicas-grid",
        Title = "Puntos Geodésicos Geocodificados (Latitud / Longitud)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EntityReference", "Punto / Referencia", "string", null, true, "left"),
        new BrowserColumnDto("EntityType", "Tipo Entidad", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud (°)", "number", null, true, "right"),
        new BrowserColumnDto("Longitude", "Longitud (°)", "number", null, true, "right"),
        new BrowserColumnDto("AltitudeMeters", "Altitud (m)", "number", null, true, "right"),
        new BrowserColumnDto("AccuracyRadiusMeters", "Radio Precisión (m)", "number", null, true, "right"),
        new BrowserColumnDto("GeocodingSource", "Fuente GPS", "string", null, true, "center"),
        new BrowserColumnDto("IsVerified", "Verificado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Referencia o Dirección", "text")
        }
        },
        storedProcedure: "stp_ValidaCoordenadasLocalidadGeocerca"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "asignaciones-computo-grid",
        Title = "Historial de Asignaciones y Responsivas de TI a Empleados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ResponsiveDocumentFolio", "Folio Responsiva", "string", null, true, "center"),
        new BrowserColumnDto("WorkerName", "Colaborador Asignado", "string", null, true, "left"),
        new BrowserColumnDto("WorkerId", "ID Empleado", "number", null, true, "center"),
        new BrowserColumnDto("AssignedAtUtc", "Fecha Asignación", "date", null, true, "center"),
        new BrowserColumnDto("HasSignedResponsiveDoc", "Responsiva Firmada", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Asignación", "string", null, true, "center"),
        new BrowserColumnDto("ReturnedAtUtc", "Fecha Devolución", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Nombre Colaborador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_EquipoComputoAsignacion_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "accesorios-unidades-tech-grid",
        Title = "Accesorios Tecnológicos y Telemetría Instalada en Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("UnitCode", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("AccessoryType", "Tipo Accesorio / Sensor", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("SerialNumber", "No. Serie / IMEI", "string", null, true, "center"),
        new BrowserColumnDto("InstalledAtUtc", "Fecha Instalación", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad, Serie o Tipo", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_UnidadAccesorios_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "incidencias-operaciones-grid",
        Title = "Incidencias Operativas de Tráfico, Patio y Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("IncidentDate", "Fecha Incidencia", "date", null, true, "center"),
        new BrowserColumnDto("IncidentType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("ReportedBy", "Reportado Por", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("ResolutionNotes", "Resolución", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Descripción", "text")
        }
        },
        storedProcedure: "stp_IncidenciasOperaciones_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "checklists-manager-grid",
        Title = "Bandeja Central de Checklists de Inspección y Dictámenes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentType", "Tipo Equipo", "string", null, true, "center"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("ExecutionDateUtc", "Fecha Inspección", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ScorePercentage", "Puntaje %", "number", "#,##0.00%", true, "right"),
        new BrowserColumnDto("TotalDefectsFound", "Defectos", "number", null, true, "center"),
        new BrowserColumnDto("LocationYardOrBase", "Ubicación", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Unidad o Inspector", "text")
        }
        },
        storedProcedure: "stp_ChecklistManager_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "checklist-designer-templates-grid",
        Title = "Diseñador y Plantillas Paramétricas de Checklists",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título Plantilla", "string", null, true, "left"),
        new BrowserColumnDto("EquipmentType", "Tipo Equipo", "string", null, true, "center"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("VersionNumber", "Versión", "number", null, true, "center"),
        new BrowserColumnDto("EstimatedDurationMinutes", "Minutos Est.", "number", null, true, "center"),
        new BrowserColumnDto("RequiresSupervisorSign", "Firma Supervisor", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Título", "text")
        }
        },
        storedProcedure: "stp_ChecklistDesigner_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "action-plans-maintenance-grid",
        Title = "Planes de Acción Correctiva Derivados de Inspecciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("RootCause", "Causa Raíz", "string", null, true, "left"),
        new BrowserColumnDto("CorrectiveAction", "Acción Correctiva", "string", null, true, "left"),
        new BrowserColumnDto("AssignedToTechnician", "Mecánico Asignado", "string", null, true, "left"),
        new BrowserColumnDto("TargetCompletionDateUtc", "Fecha Compromiso", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Unidad o Técnico", "text")
        }
        },
        storedProcedure: "stp_ActionPlans_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dealer-transit-units-grid",
        Title = "Seguimiento de Unidades en Tránsito y Carga",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("OrderFolio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("DealerName", "Concesionario Destino", "string", null, true, "left"),
        new BrowserColumnDto("VehiclePlate", "Placas Unidad", "string", null, true, "center"),
        new BrowserColumnDto("VinNumber", "VIN / Número Serie", "string", null, true, "center"),
        new BrowserColumnDto("FreightStatus", "Estatus Flete", "string", null, true, "center"),
        new BrowserColumnDto("EstimatedArrivalUtc", "Llegada Estimada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("CurrentLocationGeofence", "Geocerca Actual", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Placas o VIN", "text"),
        new BrowserFilterDto("status", "Estatus", "select", "status-transito-unidades")
        }
        },
        storedProcedure: "stp_DealerTransitUnits_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "distribution-placements-grid",
        Title = "Colocaciones y Despachos de Unidades de Distribución",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DealerName", "Concesionario Destino", "string", null, true, "left"),
        new BrowserColumnDto("OrderFolio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("PlacementDateUtc", "Fecha Colocación", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("VehiclePlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("PlacementStatus", "Estatus Colocación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Placas u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "select", "status-colocaciones-distribucion")
        }
        },
        storedProcedure: "stp_DistributionPlacementOrders_Browse_v1"
        );
    }
}
