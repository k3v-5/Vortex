using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "disponibilidad-remolques-browser",
        Title = "Monitor Tabular de Disponibilidad y Estado Operativo de Remolques y Dollys",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EquipmentCode", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentType", "Tipo Arrastre", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("LicensePlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("AxleCount", "Ejes", "number", null, true, "center"),
        new BrowserColumnDto("MinimumTireTreadDepthMm", "Dibujo Llantas (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("HasReeferUnit", "Refrigerado", "boolean", null, true, "center"),
        new BrowserColumnDto("ReeferBrand", "Marca Termógrafo", "string", null, true, "center"),
        new BrowserColumnDto("CurrentLocationYard", "Patio Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("OwnershipType", "Propiedad", "string", null, true, "center"),
        new BrowserColumnDto("IsAvailableForDispatch", "Disponible Despacho", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por No. Económico, Marca o Placas", "text"),
        new BrowserFilterDto("patio", "Patio de Ubicación", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_DisponibilidadRemolques_List_v9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-vines-pendientes-facturar",
        Title = "Reporte de Unidades VIN Entregadas Pendientes de Facturación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Vin", "VIN", "string", null, true, "center"),
        new BrowserColumnDto("OemManufacturer", "Armadora", "string", null, true, "left"),
        new BrowserColumnDto("VehicleModel", "Modelo Vehicular", "string", null, true, "left"),
        new BrowserColumnDto("DestinationDealershipName", "Distribuidor", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Ciudad Destino", "string", null, true, "left"),
        new BrowserColumnDto("DeliveryDateUtc", "Fecha Entrega", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("UnitTariffMxn", "Tarifa Flete (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalBillingAmountMxn", "Total con IVA (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DeliveryStatus", "Estatus Recepción", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por VIN o Distribuidor", "text"),
        new BrowserFilterDto("fechaInicio", "Fecha Desde", "date"),
        new BrowserFilterDto("fechaFin", "Fecha Hasta", "date")
        }
        },
        storedProcedure: "stp_reporte_contadores_VinesPendientesDeFacturar_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-disponibilidad-unidades",
        Title = "Tablero de Disponibilidad Diaria de Unidades, Tractocamiones y Remolques",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Fecha", "Fecha Disponibilidad", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Operador", "Operador Asignado", "string", null, true, "left"),
        new BrowserColumnDto("NoEmpleado", "No. Nómina", "string", null, true, "center"),
        new BrowserColumnDto("Tracto", "No. Ec. Tracto", "string", null, true, "center"),
        new BrowserColumnDto("Remolque", "No. Ec. Remolque", "string", null, true, "center"),
        new BrowserColumnDto("Celula", "Célula Operativa", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus Operativo", "string", null, true, "center"),
        new BrowserColumnDto("HorasConduccion", "Horas Conducción", "number", "#0.0", true, "right"),
        new BrowserColumnDto("HorasDescanso", "Horas Descanso", "number", "#0.0", true, "right"),
        new BrowserColumnDto("EsGuardia", "Retén Guardia", "boolean", null, true, "center"),
        new BrowserColumnDto("EsTeam", "Team Driving", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Operador o Unidad", "text"),
        new BrowserFilterDto("fecha", "Fecha", "date"),
        new BrowserFilterDto("estatus", "Estatus", "text"),
        new BrowserFilterDto("idCelula", "Célula", "number")
        }
        },
        storedProcedure: "stp_DisponibilidadUnidades_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-resumen-incidencias-operadores",
        Title = "Resumen Ejecutivo de Incidencias, Permisos, Ausencias e Incapacidades de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TipoAusencia", "Tipo Ausencia", "string", null, true, "center"),
        new BrowserColumnDto("FechaInicio", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("FechaFin", "Fecha Término", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DiasTotales", "Días Ausencia", "number", "#0", true, "center"),
        new BrowserColumnDto("AvisoPrevio", "Aviso Previo", "boolean", null, true, "center"),
        new BrowserColumnDto("HorasAnticipacion", "Horas Anticipación", "number", "#0", true, "right"),
        new BrowserColumnDto("AutorizadoPor", "Autorizado Por", "string", null, true, "left"),
        new BrowserColumnDto("Motivo", "Motivo / Justificación", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio u Operador", "text"),
        new BrowserFilterDto("tipoAusencia", "Tipo Ausencia", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text"),
        new BrowserFilterDto("fechaInicio", "Desde", "date"),
        new BrowserFilterDto("fechaFin", "Hasta", "date")
        }
        },
        storedProcedure: "stp_ReporteResumenIncidenciasOperadores_Browse_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-actualizacion-unidades-sin-viajes-activos",
        Title = "Monitor de Unidades y Operadores Sin Viajes Activos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("idUnidad", "ID Unidad", "number", null, true, "center"),
        new BrowserColumnDto("NombreCompleto", "Operador Asignado", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus Disponibilidad", "string", null, true, "center"),
        new BrowserColumnDto("Patio", "Patio / Terminal", "string", null, true, "center"),
        new BrowserColumnDto("FechaAdd", "Último Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("Observaciones", "Observaciones Operativas", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Unidad", "No. Económico", "text"),
        new BrowserFilterDto("Operador", "Nombre Operador", "text"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_ActualizacionUnidadesSinViaje_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-asignacion-masiva-tarjetas-lowes",
        Title = "Asignación Masiva de Tarjetas de Combustible Flota Lowes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CardNumber", "Número Tarjeta", "string", null, true, "center"),
        new BrowserColumnDto("CardAlias", "Alias Cuenta", "string", null, true, "left"),
        new BrowserColumnDto("DedicatedAccountName", "Cuenta Especializada", "string", null, true, "left"),
        new BrowserColumnDto("AssignedOperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("AssignedUnitCode", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("CreditLimit", "Límite Crédito", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceAvailable", "Saldo Disponible", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CardStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentDateUtc", "Fecha Asignación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CardNumber", "Número Tarjeta", "text"),
        new BrowserFilterDto("AssignedOperatorName", "Operador", "text"),
        new BrowserFilterDto("CardStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_TarjetasLowes_Browser_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-asignacion-accesorios-herramientas",
        Title = "Navegador de Resguardo y Asignación de Accesorios y Herramientas a Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "Folio Asignación", "number", null, true, "center"),
        new BrowserColumnDto("Destino", "Destino / Unidad", "string", null, true, "left"),
        new BrowserColumnDto("Tipo", "Tipo Asignación", "string", null, true, "center"),
        new BrowserColumnDto("SubTipo", "Subtipo", "string", null, true, "center"),
        new BrowserColumnDto("Trabajador", "Custodio / Operador", "string", null, true, "left"),
        new BrowserColumnDto("Unidad", "Eco Unidad", "string", null, true, "center"),
        new BrowserColumnDto("TotalArticulos", "Total Accesorios", "number", null, true, "right"),
        new BrowserColumnDto("Estatus", "Estatus Resguardo", "string", null, true, "center"),
        new BrowserColumnDto("FechaAsignacion", "Fecha Registro", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Unidad", "Eco Unidad", "text"),
        new BrowserFilterDto("Trabajador", "Custodio / Operador", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("Destino", "Destino", "text")
        }
        },
        storedProcedure: "Stp_AsignacionAccesoriosHerramientas_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-asignacion-accesorios-reporte",
        Title = "Reporte Ejecutivo de Inventario Físico y Asignación de Aditamentos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Unidad", "Eco Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador Responsable", "string", null, true, "left"),
        new BrowserColumnDto("Categoria", "Familia / Tipo", "string", null, true, "center"),
        new BrowserColumnDto("CodigoAccesorio", "Clave Accesorio", "string", null, true, "center"),
        new BrowserColumnDto("NombreAccesorio", "Descripción Accesorio", "string", null, true, "left"),
        new BrowserColumnDto("Cantidad", "Cantidad Montada", "number", null, true, "right"),
        new BrowserColumnDto("CondicionFisica", "Condición", "string", null, true, "center"),
        new BrowserColumnDto("ValorMxn", "Valor Patrimonial", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Unidad", "Eco Unidad", "text"),
        new BrowserFilterDto("Operador", "Operador", "text"),
        new BrowserFilterDto("Categoria", "Familia", "select"),
        new BrowserFilterDto("CondicionFisica", "Condición Física", "select")
        }
        },
        storedProcedure: "stp_ReporteAsignacionAccesorios_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-mantenimiento-remolques",
        Title = "Navegador de Órdenes de Mantenimiento de Remolques y Dollys",
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Orden", "string", null, true, "center"),
        new BrowserColumnDto("TrailerNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("TrailerType", "Tipo Remolque", "string", null, true, "left"),
        new BrowserColumnDto("MaintenanceType", "Tipo Mtto", "string", null, true, "center"),
        new BrowserColumnDto("Priority", "Prioridad", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopName", "Taller", "string", null, true, "left"),
        new BrowserColumnDto("MechanicName", "Mecánico", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("TotalCost", "Costo Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ScheduledDate", "Fecha Programada", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TrailerNumber", "No. Remolque", "text"),
        new BrowserFilterDto("Status", "Estatus", "select"),
        new BrowserFilterDto("MaintenanceType", "Tipo Mtto", "select")
        }
        },
        storedProcedure: "stp_MantenimientoRemolques_List_v1"
        );
    }
}
