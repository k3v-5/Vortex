using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-cargas-diesel",
        Title = "Control y Bitácora de Cargas de Diésel",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Carga", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("LoadDateUtc", "Fecha Carga", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FuelType", "Tipo Diésel", "string", null, true, "center"),
        new BrowserColumnDto("SourceType", "Origen Carga", "string", null, true, "center"),
        new BrowserColumnDto("StationName", "Estación / Patio", "string", null, true, "left"),
        new BrowserColumnDto("OdometerKm", "Odómetro (Km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Liters", "Litros", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("PricePerLiter", "Precio/L", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("SourceType", "Origen", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("UnitEconomicNumber", "Unidad", "text")
        }
        },
        storedProcedure: "stp_CargasDiesel_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-rendimiento-combustible",
        Title = "Auditoría de Rendimiento y Vales de Diésel",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TotalKmTraveled", "Km Recorridos", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalLitersLoaded", "Litros Totales", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("ActualEfficiencyKmPerLiter", "Rend. Real (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TargetEfficiencyKmPerLiter", "Rend. Meta (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("EfficiencyVariancePercent", "Desviación (%)", "number", "+#,##0.00;-#,##0.00;0.00", true, "right"),
        new BrowserColumnDto("FuelDeductionAmount", "Deducción", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FuelBonusAmount", "Bono Ahorro", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AuditStatus", "Semáforo Auditoría", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("AuditStatus", "Semáforo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("UnitEconomicNumber", "Unidad", "text")
        }
        },
        storedProcedure: "stp_AuditoriaCombustible_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tarifario-comercial-rutas",
        Title = "Tarifario Comercial de Rutas, Casetas y Margen Operativo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RouteCode", "Clave Ruta", "string", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("RouteDescription", "Ruta (Origen - Destino)", "string", null, true, "left"),
        new BrowserColumnDto("DistanceKm", "Distancia (km)", "number", "#,##0 km", true, "right"),
        new BrowserColumnDto("VehicleConfiguration", "Configuración", "string", null, true, "center"),
        new BrowserColumnDto("BaseFreightRate", "Tarifa Flete Base", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TollsAmount", "Casetas IAVE", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TollsIncludedInBaseRate", "Casetas Incluidas", "boolean", null, true, "center"),
        new BrowserColumnDto("TargetProfitMarginPercentage", "Margen %", "number", "0.00%", true, "right"),
        new BrowserColumnDto("Status", "Estatus Tarifa", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("VehicleConfiguration", "Configuración", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_TarifasRutas_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-puertas-gate",
        Title = "Control de Accesos en Puertas y Casetas (Gate-In / Gate-Out)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Evento", "string", null, true, "center"),
        new BrowserColumnDto("YardName", "Patio / Terminal", "string", null, true, "left"),
        new BrowserColumnDto("EventType", "Tipo Evento", "string", null, true, "center"),
        new BrowserColumnDto("EventDateUtc", "Fecha/Hora", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TractorCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("TractorPlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("Trailer1Code", "Remolque 1", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("CargoStatus", "Estatus Carga", "string", null, true, "center"),
        new BrowserColumnDto("SealNumber1", "Sello Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("InspectionStatus", "Inspección", "string", null, true, "center"),
        new BrowserColumnDto("GuardUserName", "Oficial Caseta", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("EventType", "Tipo Evento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("CargoStatus", "Estatus Carga", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ControlPuertasGate_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "citas-muelle-dock",
        Title = "Gestión de Citas de Muelle y Descarga (Dock Scheduling)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Cita", "string", null, true, "center"),
        new BrowserColumnDto("YardName", "Patio / Almacén", "string", null, true, "left"),
        new BrowserColumnDto("AppointmentType", "Tipo Cita", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledStartUtc", "Inicio Programado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ScheduledEndUtc", "Fin Programado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("AssignedDockDoor", "Muelle / Rampa", "string", null, true, "center"),
        new BrowserColumnDto("VehiclePlates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("CargoDescription", "Descripción Carga", "string", null, true, "left"),
        new BrowserColumnDto("PalletsOrPackagesCount", "Bultos / Pallets", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("AppointmentType", "Tipo Cita", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CitasMuelle_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "metadatos-sat-cfdi",
        Title = "Metadatos Oficiales de Comprobantes Descargados del SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Uuid", "UUID Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("IssuerRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("IssuerName", "Emisor", "string", null, true, "left"),
        new BrowserColumnDto("ReceiverRfc", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("IssueDateUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalAmount", "Total ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("VoucherType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("SatStatus", "Estatus SAT", "string", null, true, "center"),
        new BrowserColumnDto("CancellationDateUtc", "Fecha Cancelación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda (UUID / RFC)", "text"),
        new BrowserFilterDto("SatStatus", "Estatus SAT", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("VoucherType", "Tipo Comprobante", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_sat_comprobante_descarga_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "solicitudes-descarga-masiva-sat",
        Title = "Solicitudes al WebService de Descarga Masiva del SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RequestSatId", "ID Solicitud SAT", "string", null, true, "center"),
        new BrowserColumnDto("RequestType", "Tipo Solicitud", "string", null, true, "center"),
        new BrowserColumnDto("Direction", "Sentido", "string", null, true, "center"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("SatStatusMessage", "Mensaje SAT", "string", null, true, "left"),
        new BrowserColumnDto("PackagesCount", "Paquetes", "number", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Solicitud", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("RequestType", "Tipo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Direction", "Sentido", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_descargaMasiva_Solicitudes_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tanques-autoconsumo-monitoreo",
        Title = "Monitoreo y Telemetría de Tanques de Autoconsumo en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TankCode", "Código Tanque", "string", null, true, "center"),
        new BrowserColumnDto("TankName", "Nombre Tanque", "string", null, true, "left"),
        new BrowserColumnDto("YardLocationName", "Patio", "string", null, true, "left"),
        new BrowserColumnDto("FuelType", "Tipo Combustible", "string", null, true, "center"),
        new BrowserColumnDto("CurrentVolumeLiters", "Volumen Actual (L)", "number", null, true, "right"),
        new BrowserColumnDto("TotalCapacityLiters", "Capacidad Total (L)", "number", null, true, "right"),
        new BrowserColumnDto("CurrentTemperatureCelsius", "Temperatura (°C)", "number", null, true, "center"),
        new BrowserColumnDto("WaterHeightMm", "Agua Fondo (mm)", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Tanque", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("FuelType", "Combustible", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TanquesAutoconsumo_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "recepcion-combustible-pipas",
        Title = "Recepciones de Diésel por Pipa y Auditoría de Merma",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RefillFolio", "Folio Recepción", "string", null, true, "center"),
        new BrowserColumnDto("TankCode", "Tanque Destino", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor Mayorista", "string", null, true, "left"),
        new BrowserColumnDto("DeliveryPipaPlate", "Placas Pipa", "string", null, true, "center"),
        new BrowserColumnDto("LitersInvoiced", "Litros Factura", "number", null, true, "right"),
        new BrowserColumnDto("LitersReceivedPhysical", "Litros Físicos", "number", null, true, "right"),
        new BrowserColumnDto("DiscrepancyPercentage", "Diferencia (%)", "number", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Dictamen Recepción", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Dictamen", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("TankCode", "Tanque", "text")
        }
        },
        storedProcedure: "stp_RecepcionCombustiblePipas_Browser_v1"
        );
    }
}
