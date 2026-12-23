using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart13
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-bitacora-vacio",
        Title = "Control y Auditoría de Tramos y Recorridos en Vacío",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ReasonConcept", "Motivo Vacío", "string"),
        new("OriginCity", "Origen", "string"),
        new("DestinationCity", "Destino", "string"),
        new("AuthorizedKm", "KM Autorizados", "number"),
        new("ActualKm", "KM Reales", "number"),
        new("AuthorizedFuelLiters", "Diesel Autorizado (L)", "number"),
        new("IsAuthorized", "Autorizado", "boolean"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Origen / Destino / Motivo", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_ConceptosViajeVacio_list"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-bitacora-master",
        Title = "Consola Maestra de Bitácoras y Pre-Bitácoras de Viaje",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Bitácora", "string"),
        new("Series", "Serie", "string"),
        new("UnitEconomicNumber", "Unidad Motriz", "string"),
        new("PrimaryOperatorName", "Operador Titular", "string"),
        new("IsTeamCrew", "Equipo Team", "boolean"),
        new("OriginTerminal", "Terminal Origen", "string"),
        new("DestinationTerminal", "Terminal Destino", "string"),
        new("EstimatedTotalKm", "KM Estimados", "number"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Operador / Unidad", "string"),
        new("status", "Estatus Bitácora", "string")
        }
        },
        storedProcedure: "stp_preBitacora_A_Bitacora_1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-comprobacion-gastos",
        Title = "Comprobación y Liquidación de Gastos de Viaje",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Viático", "string"),
        new("EmployeeFullName", "Operador", "string"),
        new("DisbursedAmount", "Anticipo ($)", "currency"),
        new("VerifiedAmount", "Comprobado ($)", "currency"),
        new("BalanceRefundAmount", "Saldo / Reembolso ($)", "currency"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Operador", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_ViaticosComprobacion_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-default-patios",
        Title = "Torre de Control de Patios, Terminales y Centros de Transferencia",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Code", "Código Patio", "string"),
        new("Name", "Nombre Patio / Terminal", "string"),
        new("LocationAddress", "Dirección / Ubicación", "string"),
        new("TotalSpotsCapacity", "Capacidad Cajones", "number"),
        new("OccupiedSpotsCount", "Cajones Ocupados", "number"),
        new("OccupancyRatePercentage", "% Ocupación", "number"),
        new("OperatingHours", "Horario Operación", "string"),
        new("ManagerContact", "Responsable / Jefe Patio", "string"),
        new("IsActive", "Estatus", "string")
        }
        },
        storedProcedure: "stp_DefaultPatios_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-disponibilidad-tractos",
        Title = "Disponibilidad y Posicionamiento de Tractocamiones en Patio",
        Columns = new List<BrowserColumnDto>
        {
        new("UnitNumber", "Económico Tracto", "string"),
        new("Plates", "Placas", "string"),
        new("YardName", "Patio Ubicación", "string"),
        new("SpotName", "Cajón Asignado", "string"),
        new("DwellHours", "Horas Permanencia", "number"),
        new("OperatingStatus", "Estatus Operativo", "string"),
        new("DriverAssigned", "Operador Asignado", "string")
        }
        },
        storedProcedure: "stp_DisponibilidadTractos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-gastos-comprobar-patios",
        Title = "Comprobación y Liquidación de Gastos Operativos de Patio",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Gasto", "number"),
        new("MovementFolio", "Folio Maniobra", "string"),
        new("ExpenseType", "Concepto de Gasto", "string"),
        new("Amount", "Monto ($)", "number"),
        new("Currency", "Moneda", "string"),
        new("ReceiptOrTicketNumber", "No. Ticket / Comprobante", "string"),
        new("AuthorizedBy", "Autorizado Por", "string"),
        new("IsReimbursed", "Liquidado", "string")
        }
        },
        storedProcedure: "stp_GastosComprobarPatios_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pedidos-transportistas-grid",
        Title = "Reporte de Pedidos Subcontratados y Fletes de Terceros Transportistas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FreightOrderFolio", "Folio Pedido", "string"),
        new("CarrierCompanyName", "Línea Transportista", "string"),
        new("CarrierTractorUnitCode", "Tracto Tercero", "string"),
        new("CarrierDriverName", "Operador Tercero", "string"),
        new("AgreedCarrierFreightRate", "Tarifa Tercero ($)", "number"),
        new("ClientInvoicedFreightRate", "Tarifa Cliente ($)", "number"),
        new("GrossMarginPercentage", "Margen Bruto (%)", "number"),
        new("DispatchStatus", "Estatus Despacho", "string")
        }
        },
        storedProcedure: "stp_ReportePedidosTransportistas_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "ordenes-pedido-transporte-grid",
        Title = "Órdenes de Pedido de Clientes y Asignación de Flete",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Pedido", "number"),
        new("OrderFolio", "Folio Pedido", "string"),
        new("ClientName", "Cliente", "string"),
        new("PickupAddress", "Origen Recolección", "string"),
        new("DeliveryAddress", "Destino Entrega", "string"),
        new("RequestedDeliveryDateUtc", "Fecha Requerida", "date"),
        new("RequestedVehicleCount", "Autos Solicitados", "number"),
        new("AssignedVehicleCount", "Autos Asignados", "number"),
        new("AgreedFreightRate", "Tarifa Flete ($)", "currency"),
        new("Status", "Estatus Pedido", "string")
        }
        },
        storedProcedure: "stp_OrdenesPedidoTransporte_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "madrinas-inventario-patio-grid",
        Title = "Inventario y Disponibilidad de Madrinas Portavehículos en Patios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Madrina", "number"),
        new("MadrinaNumber", "Económico Madrina", "string"),
        new("LicensePlate", "Placas", "string"),
        new("SerialOrDollyNumber", "Serie Dolly", "string"),
        new("VehicleCapacity", "Capacidad (Slots)", "number"),
        new("CurrentOccupiedSlots", "Slots Ocupados", "number"),
        new("CurrentYardLocation", "Patio Actual", "string"),
        new("OperationalStatus", "Estatus Operativo", "string"),
        new("HasFrontLicensePlate", "Placa Delantera", "boolean")
        }
        },
        storedProcedure: "stp_MadrinasInventarioPatio_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "vines-vehiculos-rastreo-grid",
        Title = "Trazabilidad de Vehículos por Número de Serie / VIN",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Registro", "number"),
        new("VinNumber", "Número VIN (17 Dígitos)", "string"),
        new("Brand", "Marca", "string"),
        new("Model", "Modelo", "string"),
        new("ModelYear", "Año Modelo", "number"),
        new("Color", "Color", "string"),
        new("AssignedCarHaulerNumber", "Madrina Asignada", "string"),
        new("PositionDeckIndex", "Posición Piso", "number"),
        new("Status", "Estatus Traslado", "string"),
        new("HasTransitDamageReported", "Novedad / Daño", "boolean")
        }
        },
        storedProcedure: "stp_VinesVehiculosRastreo_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "panel-alertas-operativas-grid",
        Title = "Panel Central de Alertas e Incidencias en Ruta",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Alerta", "number"),
        new("AlertCode", "Código Alerta", "string"),
        new("TripFolio", "Folio Viaje", "string"),
        new("UnitCode", "Unidad", "string"),
        new("AlertCategory", "Categoría", "string"),
        new("AlertSeverity", "Severidad", "string"),
        new("Description", "Detalle Alerta", "string"),
        new("Location", "Ubicación Geográfica", "string"),
        new("TriggeredAtUtc", "Fecha Detección", "date"),
        new("IsResolved", "Resuelta", "boolean"),
        new("ResolvedBy", "Resuelta Por", "string")
        }
        },
        storedProcedure: "stp_PanelAlertas_MustraAlertas"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-colocacion-equipos-grid",
        Title = "Programación y Colocación de Equipos en Patios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Colocación", "number"),
        new("PlacementFolio", "Folio", "string"),
        new("CustomerName", "Cliente", "string"),
        new("OriginLocationName", "Patio / Origen", "string"),
        new("DestinationLocationName", "Destino Carga", "string"),
        new("UnitCode", "Tractor Asignado", "string"),
        new("TrailerCode", "Remolque Asignado", "string"),
        new("PlacementDateUtc", "Fecha Colocación", "date"),
        new("TargetLoadingDateUtc", "Fecha Cita Carga", "date"),
        new("TariffAmount", "Tarifa Maniobra", "number"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_ReporteDeColocacionEquipos"
        );
    }
}
