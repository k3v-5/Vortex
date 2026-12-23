using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-movimiento-transfer",
        Title = "Administración de Cruces Transfer y Despacho Aduanal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Transfer", "string", null, true, "center"),
        new BrowserColumnDto("CustomsBridgeName", "Puente / Aduana", "string", null, true, "left"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("TractorUnitCode", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("TransferDriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("DodaQrBarcode", "DODA / PITA", "string", null, true, "center"),
        new BrowserColumnDto("MexicanCustomsPedimentoNumber", "Pedimento SAT", "string", null, true, "center"),
        new BrowserColumnDto("SecuritySealNumber", "Sello ISO 17712", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Pedimento / Unidad", "text")
        }
        },
        storedProcedure: "stp_MovimientoTransfer_Grid"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-despacho",
        Title = "Monitor de Pedidos Asignados Pendientes de Despacho",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Folio Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("AssignedTractorCode", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("AssignedTrailerCode", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("AssignedDriverFullName", "Conductor", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledLoadingDateUtc", "Fecha Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Tracto / Conductor", "text")
        }
        },
        storedProcedure: "stp_PedidosPendietesDespacho_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cfdi-carta-porte",
        Title = "Catálogo y Gestión de Comprobantes Carta Porte 3.1",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio CP", "string", null, true),
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("IdCCP", "IdCCP (UUID)", "string", null, true),
        new BrowserColumnDto("CustomerLegalName", "Cliente", "string", null, true),
        new BrowserColumnDto("CustomerRfc", "RFC", "string", null, true),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (km)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TotalWeightKg", "Peso (kg)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TractorUnitCode", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente, Origen o Unidad", "text"),
        new BrowserFilterDto("status", "Filtrar por Estatus", "select")
        }
        },
        storedProcedure: "stp_CartaPorte_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "timbrado-carta-porte",
        Title = "Mesa de Control y Monitor de Timbrado Carta Porte SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio CP", "string", null, true),
        new BrowserColumnDto("PacUuid", "UUID SAT", "string", null, true),
        new BrowserColumnDto("PacStampedAtUtc", "Fecha Timbrado", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("CustomerLegalName", "Cliente", "string", null, true),
        new BrowserColumnDto("TotalAmount", "Monto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("StampingAttempts", "Intentos", "number", null, true, "center"),
        new BrowserColumnDto("PacErrorMessage", "Detalle PAC / SAT", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o UUID", "text"),
        new BrowserFilterDto("status", "Estatus de Timbrado", "text")
        }
        },
        storedProcedure: "stp_TimbradoCartaPorte_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "modificacion-tramos-ruta",
        Title = "Editor Dinámico de Tramos y Multi-Ubicaciones de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("StretchOrder", "Orden", "number", null, true, "center"),
        new BrowserColumnDto("OriginLocationName", "Origen Tramo", "string", null, true),
        new BrowserColumnDto("DestinationLocationName", "Destino Tramo", "string", null, true),
        new BrowserColumnDto("DistanceKm", "Distancia (km)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("EstimatedTravelTimeMinutes", "Tiempo (min)", "number", null, true, "center"),
        new BrowserColumnDto("IsFederalJurisdiction", "Jurisdicción Federal", "boolean", null, true, "center"),
        new BrowserColumnDto("HasTollBooths", "Tiene Casetas", "boolean", null, true, "center"),
        new BrowserColumnDto("ExpectedTollCostMxn", "Costo Peaje", "currency", "{0:C2}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("comprobanteId", "ID del Comprobante Carta Porte", "number")
        }
        },
        storedProcedure: "stp_TramosRuta_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "carta-porte-cancela",
        Title = "Auditoría y Bitácora de Cancelaciones Fiscales ante el SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio CP", "string", null, true),
        new BrowserColumnDto("Uuid", "UUID Cancelado", "string", null, true),
        new BrowserColumnDto("CancellationReasonCode", "Motivo SAT", "string", null, true, "center"),
        new BrowserColumnDto("ReplacementUuid", "UUID Sustitución", "string", null, true),
        new BrowserColumnDto("RequestedByUser", "Usuario Cancela", "string", null, true),
        new BrowserColumnDto("RequestedAtUtc", "Fecha Cancelación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o UUID", "text"),
        new BrowserFilterDto("reason", "Motivo de Cancelación (01-04)", "text")
        }
        },
        storedProcedure: "stp_CartaPorteCancela_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-costos-viaje",
        Title = "Matriz de Costeo Operativo de Rutas y Tarifas por Km",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VehicleConfiguration", "Configuración Vehicular", "string", null, true),
        new BrowserColumnDto("OperatorCategory", "Categoría Operador", "string", null, true),
        new BrowserColumnDto("LoadedRatePerKm", "Tarifa Cargado/Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EmptyRatePerKm", "Tarifa Vacío/Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("LoadedRateFullPerKm", "Tarifa Full/Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Configuración o Categoría", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_costosviajes_select_V4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "parametros-costos-viaje",
        Title = "Parámetros Corporativos de Costos de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CostDieselBase", "Costo Diésel Base/Lt", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("CostMaintenancePerKm", "Costo Mtto/Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("CostInsurancePerKm", "Costo Seguro/Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AdministrativeExpensesPercentage", "Gastos Admin (%)", "number", "{0:N2}%", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Parámetro", "text")
        }
        },
        storedProcedure: "stp_get_paramsCostoViaje"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "viajes-sin-tarifa",
        Title = "Mesa de Control - Viajes Concluidos sin Tarifa Comercial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("Origin", "Origen", "string", null, true),
        new BrowserColumnDto("Destination", "Destino", "string", null, true),
        new BrowserColumnDto("TractorUnitCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (Km)", "number", null, true, "right"),
        new BrowserColumnDto("ClosureStatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente u Operador", "text")
        }
        },
        storedProcedure: "stp_ViajesSinTarifa_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historial-viajes",
        Title = "Bitácora Histórica y Auditoría Cronológica de Viajes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("EventType", "Evento", "string", null, true),
        new BrowserColumnDto("PreviousStatus", "Estatus Previo", "string", null, true, "center"),
        new BrowserColumnDto("NewStatus", "Nuevo Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción del Evento", "string", null, true),
        new BrowserColumnDto("TriggeredByUser", "Usuario Ejecutor", "string", null, true),
        new BrowserColumnDto("EventTimestampUtc", "Fecha y Hora UTC", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Evento", "text")
        }
        },
        storedProcedure: "stp_HistorialViajes_v11"
        );
    }
}
