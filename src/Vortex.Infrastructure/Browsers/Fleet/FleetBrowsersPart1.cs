using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-asignacion",
        Title = "Órdenes de Asignación y Despacho",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("TripType", "Tipo Viaje", "string", null, true, "center"),
        new BrowserColumnDto("Origin", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("Destination", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("TractorEconomic", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("Status", "Estatus", "select"),
        new BrowserFilterDto("Origin", "Origen", "text"),
        new BrowserFilterDto("Destination", "Destino", "text")
        }
        },
        storedProcedure: "stp_OrdenAsignacion_List_v8"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "disponibilidad-remolques",
        Title = "Disponibilidad y Monitoreo de Remolques",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Unidad", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Tipo", "Tipo Remolque", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus Operativo", "string", null, true, "center"),
        new BrowserColumnDto("Cliente", "Cliente Asignado", "string", null, true, "left"),
        new BrowserColumnDto("Origen", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("Destino", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("FechaMovimiento", "Fecha Movimiento", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TipoMovimiento", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("CargadaVacia", "Carga", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FUnidad", "No. Económico", "text"),
        new BrowserFilterDto("FTipo", "Tipo Remolque", "text"),
        new BrowserFilterDto("FCliente", "Cliente", "text"),
        new BrowserFilterDto("FOrigen", "Origen", "text"),
        new BrowserFilterDto("FDestino", "Destino", "text")
        }
        },
        storedProcedure: "stp_MonitoreoUnidades_Remolques"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-expedientes-operadores",
        Title = "Expedientes de Personal y Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("NoNomina", "No. Nómina", "string", null, true, "center"),
        new BrowserColumnDto("NombreCompleto", "Nombre Completo", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("Puesto", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("Departamento", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("Licencia", "No. Licencia", "string", null, true, "center"),
        new BrowserColumnDto("FechaVigencia", "Vigencia Licencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Filtro General", "text"),
        new BrowserFilterDto("Puesto", "Puesto", "text"),
        new BrowserFilterDto("Departamento", "Departamento", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select", DefaultValue: "ACTIVO")
        }
        },
        storedProcedure: "stp_e_Trabajadores_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "licencias-por-vencer",
        Title = "Monitor de Licencias Federales SICT por Vencer",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("NombreCompleto", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TipoTrabajador", "Tipo Puesto", "string", null, true, "left"),
        new BrowserColumnDto("Departamento", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("FechaVigenciaLicencia", "Vigencia Licencia", "string", null, true, "center"),
        new BrowserColumnDto("diasVencimientoLicencia", "Días Restantes", "string", null, true, "center"),
        new BrowserColumnDto("Vigencia", "Semáforo Vigencia", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("DiasMargen", "Días de Margen", "number", DefaultValue: 60),
        new BrowserFilterDto("Estatus", "Estatus", "select", DefaultValue: "ACTIVO")
        }
        },
        storedProcedure: "Stp_Get_LicenciasTrabajadorPorVencer"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "calculo-nomina-operadores",
        Title = "Liquidación y Nómina de Operadores por Kilómetro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("IdOperador", "ID", "number", null, true, "center"),
        new BrowserColumnDto("NoNomina", "Nómina", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("KilometrosTotales", "Kms Recorridos", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TarifaKm", "Tarifa $/km", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SueldoBase", "Sueldo Semanal", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BonoFull", "Bono Full", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BonoPuntualidad", "Bono Puntualidad", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Deducciones", "Deducciones", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SueldoNeto", "Total a Pagar", "number", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Operador", "Operador", "text"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_NominaOperadores_Calculo_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-unidades-completo",
        Title = "Catálogo General de Parque Vehicular",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("NoEconomico", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Placas", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("Marca", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Modelo", "Año Modelo", "number", null, true, "center"),
        new BrowserColumnDto("TipoUnidad", "Tipo Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus Operativo", "string", null, true, "center"),
        new BrowserColumnDto("OdometroKm", "Odómetro (Km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("PolizaSeguro", "Póliza Civil", "string", null, true, "center"),
        new BrowserColumnDto("VigenciaSeguro", "Vigencia Seguro", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("TipoUnidad", "Tipo Unidad", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select", DefaultValue: "DISPONIBLE")
        }
        },
        storedProcedure: "stp_Unidades_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-polizas-seguro",
        Title = "Monitor Ejecutivo de Pólizas e Inspecciones SCT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("IdUnidad", "ID", "number", null, true, "center"),
        new BrowserColumnDto("NoEconomico", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Placas", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("AseguradoraCivil", "Aseguradora", "string", null, true, "left"),
        new BrowserColumnDto("PolizaCivil", "No. Póliza", "string", null, true, "center"),
        new BrowserColumnDto("VigenciaCivil", "Vencimiento Civil", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DiasRestantesCivil", "Días Restantes", "number", null, true, "center"),
        new BrowserColumnDto("InspeccionMecanica", "Permiso SCT", "string", null, true, "center"),
        new BrowserColumnDto("VigenciaMecanica", "Vigencia SCT", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Semaforo", "Semáforo Legal", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("DiasMargen", "Días de Margen", "number", DefaultValue: 30),
        new BrowserFilterDto("TipoSeguro", "Tipo Póliza", "text")
        }
        },
        storedProcedure: "stp_Unidades_SegurosPorVencer_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-flota-gps-tiempo-real",
        Title = "Monitor de Flota Satelital en Tiempo Real",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DeviceId", "Dispositivo AVL", "string", null, true, "center"),
        new BrowserColumnDto("FixTimestampUtc", "Última Conexión", "date", "yyyy-MM-dd HH:mm:ss", true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", "#,##0.000000", true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "number", "#,##0.000000", true, "center"),
        new BrowserColumnDto("SpeedKmH", "Velocidad (km/h)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LocationDescription", "Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("IsIgnitionOn", "Ignición", "boolean", null, true, "center"),
        new BrowserColumnDto("IsMoving", "En Movimiento", "boolean", null, true, "center"),
        new BrowserColumnDto("PanicButtonPressed", "Pánico", "boolean", null, true, "center"),
        new BrowserColumnDto("ProviderName", "Proveedor AVL", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("IsMoving", "Estado Movimiento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ProviderName", "Proveedor GPS", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Mapa_ObtieneUltimaPosicionUnidad"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historial-posiciones-telemetria",
        Title = "Historial de Posiciones y Métricas de Motor CAN bus",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("FixTimestampUtc", "Fecha GPS", "date", "yyyy-MM-dd HH:mm:ss", true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", "#,##0.000000", true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "number", "#,##0.000000", true, "center"),
        new BrowserColumnDto("SpeedKmH", "Velocidad (km/h)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("HeadingDegrees", "Rumbo (°)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("OdometerKm", "Odómetro (km)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("FuelLevelPercent", "Combustible (%)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("BatteryVoltage", "Batería (V)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("EngineRpm", "RPM Motor", "number", "#,##0", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("UnitEconomicNumber", "Económico", "text"),
        new BrowserFilterDto("filtro", "Ubicación / Tramo", "text")
        }
        },
        storedProcedure: "stp_Posiciones_Historial_Browser_v1"
        );
    }
}
