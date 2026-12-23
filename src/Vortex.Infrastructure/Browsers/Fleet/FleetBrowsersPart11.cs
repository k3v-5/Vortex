using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-mtto-sistema",
        Title = "Catálogo de Sistemas Mecánicos y Subsistemas de Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SystemCode", "Código Sistema", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Sistema", "string", null, true),
        new BrowserColumnDto("SubsystemCategory", "Categoría", "badge", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción Técnica", "string", null, true),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text"),
        new BrowserFilterDto("SubsystemCategory", "Categoría", "select")
        }
        },
        storedProcedure: "stp_MTTO_Sistema_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-facturas-viajes-externos",
        Title = "Relación de Facturas de Proveedor a Viajes de Terceros",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FacturaFolio", "Folio Factura", "string"),
        new("IdViaje", "ID Asignación", "number"),
        new("FolioViaje", "Folio Viaje", "string"),
        new("Operador", "Operador Asignado", "string"),
        new("Tractor", "Unidad Tracto", "string"),
        new("MontoAsignado", "Importe Asignado", "currency"),
        new("Estatus", "Estatus Conciliación", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioViaje", "Folio Viaje", "text"),
        new BrowserFilterDto("FacturaFolio", "Folio Factura", "text")
        }
        },
        storedProcedure: "stp_OrdenAsignacion_FacturaProveedorExterno_Relaciona"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-requisicion-refacciones",
        Title = "Requisiciones de Refacciones para Talleres y Flota Operativa",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioRequisicion", "Folio Requisición", "string"),
        new("AlmacenNombre", "Almacén", "string"),
        new("OrdenTrabajoFolio", "Orden Trabajo", "string"),
        new("UnidadEconomico", "Unidad", "string"),
        new("Solicitante", "Solicitante", "string"),
        new("Prioridad", "Prioridad", "badge"),
        new("TotalEstimado", "Total Estimado", "currency"),
        new("Estatus", "Estatus", "badge"),
        new("AutorizadoPor", "Autorizó", "string"),
        new("FechaCreacion", "Fecha Solicitud", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioRequisicion", "Folio Requisición", "text"),
        new BrowserFilterDto("UnidadEconomico", "Unidad", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_RequisicionRefacciones_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-mod-rutas-asignacion",
        Title = "Navegador de Modificaciones y Desvíos de Ruta Asignada",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Desvío", "number"),
        new("FolioViaje", "Folio Viaje", "string"),
        new("RutaOriginal", "Ruta Original Programada", "string"),
        new("RutaDesviada", "Ruta Real de Desvío", "string"),
        new("Motivo", "Causa o Motivo del Desvío", "string"),
        new("KmAdicionales", "Km Adicionales", "number"),
        new("CasetasExtra", "Costo Casetas Extra", "currency"),
        new("AutorizadoPor", "Autorizado Por", "string"),
        new("FechaDesvio", "Fecha / Hora", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioViaje", "Folio Viaje", "string"),
        new BrowserFilterDto("Motivo", "Motivo de Desvío", "string")
        }
        },
        storedProcedure: "stp_ModRutasAsignacion_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-bitacoras-sin-llegada-real",
        Title = "Bitácoras en Tránsito sin Registro de Entrada en Caseta",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Bitácora", "number"),
        new("FolioBitacora", "Folio Bitácora", "string"),
        new("Unidad", "Tractocamión", "string"),
        new("Remolque", "Remolque 1", "string"),
        new("Operador", "Operador Asignado", "string"),
        new("Origen", "Origen", "string"),
        new("Destino", "Destino / Patio Llegada", "string"),
        new("FechaSalida", "Fecha Salida", "date"),
        new("FechaEstimadaLlegada", "Fecha Estimada Llegada", "date"),
        new("HorasRetraso", "Horas Desviación", "number"),
        new("EstatusRuta", "Estatus Viaje", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Unidad", "Económico", "string"),
        new("Operador", "Operador", "string")
        }
        },
        storedProcedure: "stp_HojaInspeccion_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historico-accesorios",
        Title = "Historial de Inspecciones Físicas de Caseta, Sellos y Accesorios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Inspección", "number"),
        new("FechaInspeccion", "Fecha / Hora", "datetime"),
        new("Unidad", "Económico Tracto", "string"),
        new("Remolque", "Remolque", "string"),
        new("Operador", "Operador", "string"),
        new("Vigilante", "Vigilante Caseta", "string"),
        new("ExtintorVigente", "Extintor", "boolean"),
        new("Lonas", "Lonas (Cant)", "number"),
        new("Cadenas", "Cadenas (Cant)", "number"),
        new("SellosFiscales", "Sellos Fiscales", "string"),
        new("ResultadoInspeccion", "Resultado", "string"),
        new("Observaciones", "Observaciones", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Unidad", "Económico", "string"),
        new("ResultadoInspeccion", "Resultado", "string")
        }
        },
        storedProcedure: "stp_ReporteHistoricoAccesorios1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-posicion-de-activos-v2",
        Title = "Posición Avanzada y Geocercas de Activos Capitalizables",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Activo", "number"),
        new("NoEconomico", "No. Económico", "string"),
        new("VIN", "Serie / VIN", "string"),
        new("Latitud", "Latitud GPS", "number"),
        new("Longitud", "Longitud GPS", "number"),
        new("ZonaGeocerca", "Geocerca / Zona", "string"),
        new("Ignicion", "Motor Encendido", "boolean"),
        new("Panico", "Alerta Pánico", "boolean"),
        new("FechaHora", "Fecha / Hora GPS", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Zona", "Zona / Hub", "string")
        }
        },
        storedProcedure: "stp_consulta_LastPosicionByActivo_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-rastreo-activos",
        Title = "Rastreo Satelital y Telemetría de Flota",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Rastreo", "number"),
        new("NoEconomico", "Económico", "string"),
        new("OdometroKm", "Odómetro Acumulado (Km)", "number"),
        new("Velocidad", "Velocidad GPS", "number"),
        new("DireccionVía", "Carretera / Calle", "string"),
        new("Municipio", "Municipio / Zona", "string"),
        new("Estado", "Entidad Federativa", "string"),
        new("Proveedor", "Proveedor Telemetría", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Filtrar por Unidad", "string"),
        new("Estado", "Estado / Región", "string")
        }
        },
        storedProcedure: "stp_RastreoActivos_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-depreciacion-unidad",
        Title = "Reporte Fiscal y Contable de Depreciación de Unidades",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "Folio Dep.", "number"),
        new("NoEconomico", "Económico", "string"),
        new("EjercicioFiscal", "Año Fiscal", "number"),
        new("MesFiscal", "Mes Fiscal", "number"),
        new("ValorOriginal", "Costo Adquisición ($)", "number"),
        new("DepreciacionPeriodo", "Depreciación Periodo ($)", "number"),
        new("DepreciacionAcumulada", "Dep. Acumulada ($)", "number"),
        new("ValorEnLibros", "Valor Remanente en Libros ($)", "number"),
        new("PolizaContable", "Póliza Contable", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Unidad", "string"),
        new("Anio", "Año Fiscal", "number"),
        new("Mes", "Mes Fiscal", "number")
        }
        },
        storedProcedure: "stp_ReporteDepreciacionUnidades_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-ver-rutas-asignacion",
        Title = "Asignación y Verificación Operativa de Rutas de Tráfico",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("RouteCode", "Clave Ruta", "string"),
        new("RouteName", "Descripción Ruta", "string"),
        new("TotalSegments", "No. Tramos", "number"),
        new("TotalDistanceKm", "Km Totales", "number"),
        new("SctConfiguration", "Configuración SCT", "string"),
        new("HazmatAllowed", "Permite Peligrosos", "boolean"),
        new("EstimatedTolls", "Casetas Estimadas", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Ruta / Clave", "string"),
        new("HazmatAllowed", "Permite Peligrosos", "boolean")
        }
        },
        storedProcedure: "stp_RutasAsignacion_Select_v1"
        );
    }
}
