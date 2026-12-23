using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "insumos-refacciones-tareas-mantenimiento",
        Title = "Insumos y Refacciones Obligatorias por Tarea de Mantenimiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TaskId", "ID Tarea", "number", null, true, "center"),
        new BrowserColumnDto("PartItemCode", "Código Refacción", "string", null, true, "center"),
        new BrowserColumnDto("PartDescription", "Descripción Refacción", "string", null, true, "left"),
        new BrowserColumnDto("StandardQuantity", "Cantidad Estándar", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitOfMeasure", "Unidad Medida", "string", null, true, "center"),
        new BrowserColumnDto("EstimatedUnitCostMxn", "Costo Unitario Est.", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsMandatoryReplacement", "Reemplazo Obligatorio", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Refacción o Descripción", "text")
        }
        },
        storedProcedure: "stp_TaskRequiredSupplies_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "convenio-detalle-ruta",
        Title = "Navegador de Rutas y Tramos por Convenio Comercial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RouteCode", "Código Ruta", "string", null, true, "center"),
        new BrowserColumnDto("OriginName", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationName", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("DistanceKm", "Distancia (Km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("BaseFreightRate", "Tarifa Base", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FuelSurchargePercentage", "% Sobrecargo Diésel", "number", "0.00", true, "right"),
        new BrowserColumnDto("EquipmentCategory", "Tipo de Equipo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Origen, Destino o Código", "text")
        }
        },
        storedProcedure: "stp_ConvenioDetalleRuta_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-maquinaria-browser",
        Title = "Navegador de Pedidos de Carga Pesada y Maquinaria Especializada",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("MachineryType", "Tipo Maquinaria", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "center"),
        new BrowserColumnDto("OperatingWeightTons", "Peso Operativo (Ton)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("RequiresOverweightPermit", "Permiso SICT", "boolean", null, true, "center"),
        new BrowserColumnDto("OverweightPermitFolio", "Folio Permiso", "string", null, true, "center"),
        new BrowserColumnDto("RequiresEscortVehicle", "Vehículo Escolta", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Marca o Modelo", "text")
        }
        },
        storedProcedure: "stp_OrdenServicioMaquinariaPick_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-ordenes-mtto-abiertas-browser",
        Title = "Monitor y Semáforo de Órdenes de Mantenimiento Abiertas de Arrastre",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Orden", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentCode", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("OrderType", "Tipo Mantenimiento", "string", null, true, "center"),
        new BrowserColumnDto("Priority", "Prioridad", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopType", "Tipo Taller", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopLocation", "Ubicación Taller", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledDateUtc", "Fecha Programada", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EstimatedCostMxn", "Costo Estimado (MXN)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalActualCostMxn", "Costo Real (MXN)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AssignedTechnicianName", "Técnico Responsable", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Equipo o Técnico", "text"),
        new BrowserFilterDto("estatus", "Estatus de la Orden", "text")
        }
        },
        storedProcedure: "stp_MonitoreoOrdenesMttoAbiertas_List_v9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-demandas-mercantiles",
        Title = "Mesa de Control de Demandas Ejecutivas Mercantiles y Juicios Contenciosos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CaseFolio", "Folio Expediente", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Deudor Demandado", "string", null, true, "left"),
        new BrowserColumnDto("CustomerRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("LawFirmOrAttorneyName", "Abogado Patrono", "string", null, true, "left"),
        new BrowserColumnDto("CourtJurisdiction", "Juzgado de Radicación", "string", null, true, "left"),
        new BrowserColumnDto("DocketNumber", "No. Expediente Judicial", "string", null, true, "center"),
        new BrowserColumnDto("TotalDebtClaimedMxn", "Monto Suerte Principal (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccumulatedMoratoriumInterestMxn", "Intereses Moratorios (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LitigationStage", "Etapa Procesal", "string", null, true, "center"),
        new BrowserColumnDto("FilingDateUtc", "Fecha Radicación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o Expediente", "text"),
        new BrowserFilterDto("etapa", "Etapa Procesal", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_DemandasMercantiles_Browse_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-de-anticipos",
        Title = "Reporte Ejecutivo de Anticipos Operativos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID Registro", "number", null, true, "center"),
        new BrowserColumnDto("FolioViaje", "Referencia Viaje", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Unidad", "Unidad Económico", "string", null, true, "center"),
        new BrowserColumnDto("MontoAnticipo", "Monto Anticipo", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FechaDespacho", "Fecha Despacho", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FolioViaje", "Referencia Viaje", "text"),
        new BrowserFilterDto("Operador", "Nombre Operador", "text"),
        new BrowserFilterDto("Ffecha1", "Fecha Inicio", "date"),
        new BrowserFilterDto("Ffecha2", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_Generico_ReporteViajes_01"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-casetas",
        Title = "Catálogo Maestro de Casetas de Peaje, Tarifas por Eje y Concesionarias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Clave", "Código Caseta", "string", null, true, "center"),
        new BrowserColumnDto("Nombre", "Nombre de Caseta", "string", null, true, "left"),
        new BrowserColumnDto("Concesionaria", "Concesionaria", "string", null, true, "center"),
        new BrowserColumnDto("TramoCarretero", "Tramo Carretero", "string", null, true, "left"),
        new BrowserColumnDto("Estado", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("Tarifa2Ejes", "Tarifa 2 Ejes", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Tarifa5Ejes", "Tarifa T3-S2 (5 Ejes)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Tarifa6Ejes", "Tarifa T3-S3 (6 Ejes)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Tarifa9Ejes", "Tarifa Full (9 Ejes)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CodigoIAVE", "Tag IAVE", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Nombre", "Nombre Caseta", "text"),
        new BrowserFilterDto("Concesionaria", "Concesionaria", "select"),
        new BrowserFilterDto("Estado", "Estado", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_casetas_select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-casetas",
        Title = "Bandeja Ejecutiva de Casetas Pendientes de Autorización por Desvío de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FolioViaje", "Bitácora Viaje", "string", null, true, "center"),
        new BrowserColumnDto("NoEconomico", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Caseta", "Caseta Fuera de Ruta", "string", null, true, "left"),
        new BrowserColumnDto("FechaCruce", "Fecha / Hora Cruce", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Importe", "Importe a Autorizar", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MotivoDesvio", "Motivo Desvío", "string", null, true, "left"),
        new BrowserColumnDto("AutorizadoPor", "Autorizado Por", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus Autorización", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FolioViaje", "Folio Viaje", "text"),
        new BrowserFilterDto("NoEconomico", "Unidad", "text"),
        new BrowserFilterDto("Operador", "Operador", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_CasetasAutorizacion"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-salida-almacen",
        Title = "Navegador de Vales de Salida de Refacciones y Consumibles de Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("Almacen", "Almacén Origen", "string", null, true, "center"),
        new BrowserColumnDto("Solicitante", "Solicitante / Mecánico", "string", null, true, "left"),
        new BrowserColumnDto("Despachador", "Almacenista Despachador", "string", null, true, "left"),
        new BrowserColumnDto("UnidadEco", "Eco Unidad", "string", null, true, "center"),
        new BrowserColumnDto("OrdenTrabajo", "Folio OT", "string", null, true, "center"),
        new BrowserColumnDto("TotalPartidas", "Partidas", "number", null, true, "right"),
        new BrowserColumnDto("TotalMxn", "Importe Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FechaSalida", "Fecha Despacho", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio Vale", "text"),
        new BrowserFilterDto("Almacen", "Almacén", "text"),
        new BrowserFilterDto("UnidadEco", "Eco Unidad", "text"),
        new BrowserFilterDto("Solicitante", "Solicitante", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Salida_Almacen_select_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-cfdi-timbrado",
        Title = "Reporte Ejecutivo de Consumo de Timbres Fiscales",
        Columns = new[]
        {
        new BrowserColumnDto("MesEjercicio", "Mes / Año", "string", null, true, "center"),
        new BrowserColumnDto("TimbresIngreso", "Timbres Ingreso (Facturas)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TimbresTraslado", "Timbres Traslado (Carta Porte)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TimbresNomina", "Timbres Nómina", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TimbresCancelacion", "Cancelaciones", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalTimbresConsumidos", "Total Consumo", "number", "#,##0", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Ejercicio", "Año Fiscal", "text")
        }
        },
        storedProcedure: "stp_ReporteCFDISTimbrado_Select"
        );
    }
}
