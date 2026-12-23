using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart12
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "display-mapa-unidades-cercas",
        Title = "Control Georreferenciado de Unidades y Geocercas de Ruta",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("GeofenceName", "Nombre Geocerca", "string"),
        new("HubType", "Tipo de Sitio", "string"),
        new("UnitsInsideCount", "Unidades en Sitio", "number"),
        new("RadiusMeters", "Radio (m)", "number"),
        new("Latitude", "Latitud", "number"),
        new("Longitude", "Longitud", "number"),
        new("ActiveAlerts", "Alertas Activas", "number")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Geocerca", "string")
        }
        },
        storedProcedure: "stp_MapaUnidadesCercas_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "display-mapa-last-pos-gv3",
        Title = "Mapa Global de Posicionamiento Satelital de Flota",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("UnitCode", "Unidad", "string"),
        new("DriverName", "Operador", "string"),
        new("HighwayZone", "Zona Carretera", "string"),
        new("HeadingDirection", "Rumbo", "string"),
        new("GpsSignalStatus", "Señal GPS", "string"),
        new("UpdatedTimestamp", "Fecha Hora", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Unidad / Operador", "string")
        }
        },
        storedProcedure: "stp_MapaLastPosGV3_Global_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-unidades-extranjeras",
        Title = "Catálogo de Unidades y Cajas Extranjeras US/CAN",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("UnitEconomicNumber", "No. Económico", "string"),
        new("ForeignCarrierLine", "Línea Transportista", "string"),
        new("ForeignPlateNumber", "Placas", "string"),
        new("PlateState", "Estado", "string"),
        new("UnitType", "Tipo Unidad", "string"),
        new("InterchangeStatus", "Estatus Intercambio", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Económico / Línea", "string")
        }
        },
        storedProcedure: "stp_ConsultaUnidadesExtranjeras_V3_r20260415"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-cuadrillas-team-drivers",
        Title = "Cuadrillas y Asignaciones Team Drivers",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("TeamCode", "Código Team", "string"),
        new("TeamName", "Nombre Cuadrilla", "string"),
        new("PrimaryDriverName", "Operador Principal", "string"),
        new("SecondaryDriverName", "Operador Secundario", "string"),
        new("AssignedTractorEconomicNumber", "Tractor", "string"),
        new("IsCertifiedFastC_TPAT", "FAST / Seguridad", "boolean"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Cuadrilla / Operador", "string")
        }
        },
        storedProcedure: "stp_TeamDriverCrews_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-configuraciones-dolly-full",
        Title = "Configuraciones Doble Remolque Full y Dolly",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("ConfigurationCode", "Configuración", "string"),
        new("DollyEconomicNumber", "Dolly", "string"),
        new("LeadTrailerEconomicNumber", "Remolque 1 (Líder)", "string"),
        new("RearTrailerEconomicNumber", "Remolque 2 (Trasero)", "string"),
        new("TotalCombinationWeightTons", "Peso Total (ton)", "number"),
        new("TotalCombinationLengthMeters", "Longitud (m)", "number"),
        new("SctFullPermitFolio", "Permiso SCT", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Remolque", "string")
        }
        },
        storedProcedure: "stp_DollyTrailerLinks_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-llantas",
        Title = "Reporte Maestro de Neumáticos de Flota y Rendimiento",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("TireCode", "Código", "string"),
        new("Brand", "Marca", "string"),
        new("Model", "Modelo", "string"),
        new("CurrentUnitEconomicNumber", "Unidad Asignada", "string"),
        new("CurrentWheelPosition", "Posición Eje", "string"),
        new("AccumulatedKm", "Km Acumulados", "number"),
        new("CurrentTreadDepthMm", "Profundidad Actual", "number"),
        new("CurrentPressurePsi", "Presión (PSI)", "number"),
        new("RetreadLifeCount", "Renovados", "number"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Unidad", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_ReporteLlantasFlota_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-telefonia",
        Title = "Reporte General de Telefonía, Cuentas, Líneas y Asignaciones",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("FolioAsignacion", "Folio Asignación", "string"),
        new("Trabajador", "Trabajador Responsable", "string"),
        new("Telefono", "Número Telefónico", "string"),
        new("IMEI", "IMEI Terminal", "string"),
        new("Modelo", "Marca y Modelo", "string"),
        new("Cuenta", "Cuenta Telefónica", "string"),
        new("Plan", "Plan Tarifario", "string"),
        new("RentaMensual", "Renta Mensual", "currency"),
        new("Estatus", "Estatus Asignación", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / Teléfono / IMEI", "string"),
        new("fechaInicio", "Fecha Inicio", "date"),
        new("fechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_Telefonia_Reporte_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-estatus-unidades",
        Title = "Catálogo Maestro de Estatus Operativos de Unidades",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("StatusCode", "Código Estatus", "string"),
        new("Name", "Nombre Estatus", "string"),
        new("Description", "Descripción", "string"),
        new("ColorHex", "Color", "string"),
        new("PermiteDespacho", "Permite Despacho", "boolean"),
        new("RequiereMotivo", "Requiere Motivo", "boolean"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Estatus", "string")
        }
        },
        storedProcedure: "stp_EstatusUnidades_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-alta-estatus-unidades",
        Title = "Historial y Bitácora de Transiciones de Estatus de Flota",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("UnitEconomicNumber", "No. Económico", "string"),
        new("PreviousStatus", "Estatus Anterior", "string"),
        new("NewStatus", "Nuevo Estatus", "string"),
        new("Reason", "Motivo / Justificación", "string"),
        new("Location", "Ubicación / Patio", "string"),
        new("CreatedAtUtc", "Fecha / Hora", "date"),
        new("CreatedBy", "Registrado Por", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Unidad / Motivo", "string"),
        new("unitId", "ID Unidad", "number")
        }
        },
        storedProcedure: "stp_AltaEstatusUnidades_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-grupos-unidades",
        Title = "Grupos Operativos y Segmentación de Flota",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("GroupCode", "Código Grupo", "string"),
        new("Name", "Nombre Grupo", "string"),
        new("Description", "Descripción", "string"),
        new("OperatingBase", "Base Operativa", "string"),
        new("DedicatedClient", "Cliente Dedicado", "string"),
        new("TotalUnits", "Total Unidades", "number"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Grupo", "string")
        }
        },
        storedProcedure: "stp_GruposUnidades_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-catalogo-categoria-unidad",
        Title = "Categorías Vehiculares y Configuraciones de Flota",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CategoryCode", "Código Categoría", "string"),
        new("Name", "Nombre Categoría", "string"),
        new("Description", "Descripción", "string"),
        new("AxleConfiguration", "Configuración Ejes", "string"),
        new("MaxGrossWeightTon", "Peso Bruto Máx (Ton)", "number"),
        new("AppliesToFleet", "Aplica a Flota", "boolean"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Categoría", "string")
        }
        },
        storedProcedure: "stp_CatalogoCategoriaUnidad_Browser_Select_v1"
        );
    }
}
