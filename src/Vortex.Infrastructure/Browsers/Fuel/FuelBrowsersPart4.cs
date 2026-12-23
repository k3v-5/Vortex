using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-bitacoras-sin-salida",
        Title = "Auditoría de Bitácoras sin Registro de Salida Real en Caseta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispatchFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("FreightOrderFolio", "Pedido Carga", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TractorUnitCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledDepartureUtc", "Salida Programada", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("DelayHours", "Retraso (Horas)", "number", "{0:N1}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AlertLevel", "Nivel de Alerta", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio u Operador", "text"),
        new BrowserFilterDto("alertLevel", "Nivel Alerta", "text")
        }
        },
        storedProcedure: "stp_ReporteBitacorasSinSalidaReal_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "vales-diesel-emision",
        Title = "Mesa de Emisión y Monitoreo de Vales de Combustible",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("UnitCode", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("StationName", "Estación de Servicio", "string", null, true),
        new BrowserColumnDto("FuelType", "Tipo Combustible", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedLiters", "Litros Aut.", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("UnitPrice", "Precio Unitario", "currency", "{0:C4}", true, "right"),
        new BrowserColumnDto("EstimatedTotalAmount", "Monto Estimado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Odometer", "Odómetro (Km)", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Emisión", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Unidad u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_Bitacora_ConsultaVales"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-vale-diesel",
        Title = "Parámetros y Detalle de Vales de Combustible",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("UnitCode", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Chofer", "string", null, true),
        new BrowserColumnDto("StationName", "Gasolinera / Estación", "string", null, true),
        new BrowserColumnDto("AuthorizedLiters", "Litros", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("UnitPrice", "Precio/L", "currency", "{0:C4}", true, "right"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IepsAmount", "IEPS", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IvaAmount", "IVA", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EstimatedTotalAmount", "Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsFullTankAllowed", "Tanque Lleno", "boolean", null, true, "center"),
        new BrowserColumnDto("DigitalSecurityHashSha256", "Sello Integridad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Vale", "text")
        }
        },
        storedProcedure: "stp_GetDataToValeDiesel"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizar-vales-diesel",
        Title = "Mesa de Control y Autorización Gerencial de Vales de Diésel",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("UnitCode", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("AuthorizedLiters", "Litros Solicitados", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("EstimatedTotalAmount", "Monto Estimado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ApprovalReason", "Motivo de Aprobación", "string", null, true),
        new BrowserColumnDto("ApprovedBy", "Aprobado Por", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedAtUtc", "Fecha Aprobación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio u Operador", "text"),
        new BrowserFilterDto("requiresApproval", "Requiere Autorización", "text")
        }
        },
        storedProcedure: "stp_AutorizaValeDiesel_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cargas-diesel-master",
        Title = "Mesa Maestra de Cargas Reales de Combustible en Estaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Carga", "string", null, true, "center"),
        new BrowserColumnDto("TicketNumber", "Ticket / Nota", "string", null, true, "center"),
        new BrowserColumnDto("UnitCode", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("StationName", "Estación", "string", null, true),
        new BrowserColumnDto("LitersCharged", "Litros Surtidos", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("UnitPrice", "Precio/L", "currency", "{0:C4}", true, "right"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Odometer", "Odómetro (Km)", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("CardNumber", "Monedero / Tarjeta", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("DispatchedAtUtc", "Fecha Carga", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Ticket o Unidad", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_cargasDieselMaster_GridCargasDiesel_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cargas-diesel-registro",
        Title = "Registro Operativo de Cargas Directas de Diésel",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Carga", "string", null, true, "center"),
        new BrowserColumnDto("TicketNumber", "Ticket Factura", "string", null, true, "center"),
        new BrowserColumnDto("UnitCode", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Chofer", "string", null, true),
        new BrowserColumnDto("StationName", "Estación Convenio", "string", null, true),
        new BrowserColumnDto("LitersCharged", "Litros", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Carga", "text")
        }
        },
        storedProcedure: "stp_CargasDiesel_Registro_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "carga-layout-gasolineras",
        Title = "Lotes de Importación Masiva de Layouts de Gasolineras",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("ProviderType", "Proveedor Monedero", "string", null, true, "center"),
        new BrowserColumnDto("OriginalFileName", "Archivo Layout", "string", null, true),
        new BrowserColumnDto("TotalRecords", "Total Registros", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("TotalLiters", "Total Litros", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("MatchedRecords", "Con Vale", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("UnmatchedRecords", "Sin Vale", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("Status", "Estatus Lote", "string", null, true, "center"),
        new BrowserColumnDto("ProcessedBy", "Procesado Por", "string", null, true),
        new BrowserColumnDto("ProcessedAtUtc", "Fecha Proceso", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Archivo", "text"),
        new BrowserFilterDto("providerType", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_CargaGasolineras_Set_Layout_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-vales-cargas-diesel",
        Title = "Motor de Conciliación de Vales vs Cargas Reales de Combustible",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReconciliationFolio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("FuelVoucherFolio", "Vale Emitido", "string", null, true, "center"),
        new BrowserColumnDto("FuelChargeFolio", "Carga Real", "string", null, true, "center"),
        new BrowserColumnDto("VoucherLiters", "Litros Vale", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("ChargedLiters", "Litros Carga", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("LiterVariance", "Variación Litros", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("VoucherAmount", "Importe Vale", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ChargedAmount", "Importe Carga", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AmountVariance", "Variación Importe", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("ChargeToDriver", "Cargo Chofer", "boolean", null, true, "center"),
        new BrowserColumnDto("AmountChargedToDriver", "Monto Cobrado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DiscrepancyReason", "Observaciones / Dictamen", "string", null, true),
        new BrowserColumnDto("EvaluatedBy", "Auditor", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Conciliación", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ValeDiesel_Select_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cargas-diesel-a-liquidar",
        Title = "Mesa de Cargas de Diésel Listas para Dispersar a Liquidación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Carga", "string", null, true, "center"),
        new BrowserColumnDto("UnitCode", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TripFolio", "Viaje", "string", null, true, "center"),
        new BrowserColumnDto("LitersCharged", "Litros", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("DispersedAtUtc", "Fecha Dispersión", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Unidad u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ListCargasDiesel"
        );
    }
}
