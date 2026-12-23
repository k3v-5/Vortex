using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monederos-combustible-transacciones",
        Title = "Transacciones de Monederos Electrónicos y Tarjetas Corporativas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha Operación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ProviderCardType", "Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("CardNumberMasked", "No. Tarjeta", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizationNumber", "Autorización", "string", null, true, "center"),
        new BrowserColumnDto("MerchantEstablishmentName", "Establecimiento", "string", null, true, "left"),
        new BrowserColumnDto("MerchantLocationCity", "Ciudad", "string", null, true, "center"),
        new BrowserColumnDto("LitersPurchased", "Litros", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountChargedMxn", "Total Pagado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TractorEconomicNumber", "Unidad Asociada", "string", null, true, "center"),
        new BrowserColumnDto("IsMatchedWithLocalVoucher", "Cruce Local", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("provider", "Proveedor", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ExternalFuelCards_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-asignar-browser",
        Title = "Mesa de Control de Pedidos de Carga Pendientes de Asignar Tráfico",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID Pedido", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("RouteDescription", "Ruta / Tramo", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledLoadingDate", "Fecha Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ScheduledDeliveryDate", "Fecha Entrega", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TotalWeightKg", "Peso (Kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("CargoClassification", "Clasificación Carga", "string", null, true, "center"),
        new BrowserColumnDto("BookingReference", "Booking", "string", null, true, "center"),
        new BrowserColumnDto("ContainerNumber", "Contenedor", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Pedido", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o Referencia", "text"),
        new BrowserFilterDto("estatus", "Estatus Pedido", "select", "estados-pedido-despacho")
        }
        },
        storedProcedure: "stp_PedidoPendientesAsignar_List_11_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rutas-puntos-intermedios-browser",
        Title = "Navegador de Puntos de Control Intermedios, Casetas y Paraderos Autorizados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MasterRouteId", "ID Ruta", "number", null, true, "center"),
        new BrowserColumnDto("CheckpointCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Punto de Control / Paradero", "string", null, true, "left"),
        new BrowserColumnDto("CheckpointType", "Tipo de Punto", "string", null, true, "center"),
        new BrowserColumnDto("SequenceOrder", "Secuencia", "number", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", "#,##0.000000", true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "number", "#,##0.000000", true, "center"),
        new BrowserColumnDto("IsMandatoryStop", "Parada Obligatoria", "boolean", null, true, "center"),
        new BrowserColumnDto("HasArmedSecurityGuard", "Guardia Armada", "boolean", null, true, "center"),
        new BrowserColumnDto("HasCctvSurveillance", "CCTV 24/7", "boolean", null, true, "center"),
        new BrowserColumnDto("TagIaveIdentifier", "TAG IAVE", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Nombre o Código", "text"),
        new BrowserFilterDto("idRuta", "ID Ruta Maestra", "text")
        }
        },
        storedProcedure: "stp_RutasPuntosIntermedios_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autoconsumo-patio-browser",
        Title = "Navegador de Recepciones y Cargas de Autoconsumo en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReceptionFolio", "Folio Recepción", "string", null, true, "center"),
        new BrowserColumnDto("TankCode", "Tanque", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("RemisionFolio", "Remisión", "string", null, true, "center"),
        new BrowserColumnDto("InvoicedLiters", "Litros Facturados", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("PhysicalLitersReceived", "Litros Recibidos", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("VolumeDiscrepancyLiters", "Varianza (L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("DischargeTemperatureCelsius", "Temp (°C)", "number", "0.0", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Proveedor o Tanque", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_AutoconsumoPatio_Browser_v9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizar-carga-autoconsumo-browser",
        Title = "Mesa de Autorización y Validación de Cargas de Autoconsumo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReceptionFolio", "Folio Recepción", "string", null, true, "center"),
        new BrowserColumnDto("TankCode", "Tanque", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("InvoicedLiters", "Litros Facturados", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("InvoicedUnitPriceMxn", "Precio Unitario", "currency", "$#,##0.0000", true, "right"),
        new BrowserColumnDto("TotalInvoicedAmountMxn", "Total Importe", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DiscrepancyPercentage", "% Discrepancia", "number", "0.00%", true, "center"),
        new BrowserColumnDto("WaterContaminationTestPassed", "Prueba Agua", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Proveedor", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_AutorizarCargaAutoconsumo_Browser_v9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "traspasos-autoconsumo-browser",
        Title = "Bitácora y Control de Traspasos de Combustible entre Almacenes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TransferFolio", "Folio Traspaso", "string", null, true, "center"),
        new BrowserColumnDto("SourceTankCode", "Tanque Origen", "string", null, true, "center"),
        new BrowserColumnDto("SourceYardLocation", "Patio Origen", "string", null, true, "left"),
        new BrowserColumnDto("TargetTankCode", "Tanque Destino", "string", null, true, "center"),
        new BrowserColumnDto("TargetYardLocation", "Patio Destino", "string", null, true, "left"),
        new BrowserColumnDto("TransferredLitersSent", "Litros Enviados", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TransferredLitersReceived", "Litros Recibidos", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("InTransitLossLiters", "Merma Tránsito", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("DriverName", "Operador Traslado", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Tanque", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_TraspasosAutoconsumo_Browser_v9"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-alta-tarjetas",
        Title = "Padrón y Alta Masiva de Tarjetas Electrónicas de Combustible",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CardNumber", "Número Tarjeta", "string", null, true, "center"),
        new BrowserColumnDto("CardProvider", "Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("CardAlias", "Alias / Nombre", "string", null, true, "left"),
        new BrowserColumnDto("AssignedOperatorName", "Operador Asignado", "string", null, true, "left"),
        new BrowserColumnDto("AssignedUnitCode", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("DedicatedAccountName", "Cuenta Dedicada", "string", null, true, "left"),
        new BrowserColumnDto("CreditLimit", "Límite Crédito", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DailyLimit", "Límite Diario", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CardStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Vencimiento", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CardNumber", "Número Tarjeta", "text"),
        new BrowserFilterDto("CardProvider", "Proveedor", "select"),
        new BrowserFilterDto("CardStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_TarjetasCombustible_Browser_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-diesel-concilia-vale-cargas",
        Title = "Conciliación Volumétrica y Fiscal de Vales vs Cargas de Combustible",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Vale Diesel", "string", null, true, "center"),
        new BrowserColumnDto("FuelInvoiceUuid", "UUID SAT CFDI", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceSeriesAndFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor / Gasolinera", "string", null, true, "left"),
        new BrowserColumnDto("InvoicedLiters", "Litros Facturados", "number", "#,##0.00 L", true, "right"),
        new BrowserColumnDto("InvoicedUnitPrice", "Precio Unitario", "number", "$#,##0.0000", true, "right"),
        new BrowserColumnDto("InvoicedTotalAmount", "Monto Factura", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VolumeVarianceLiters", "Varianza Litros", "number", "#,##0.00 L", true, "right"),
        new BrowserColumnDto("AmountVariance", "Varianza Monto", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReconciliationStatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("VoucherFolio", "Folio Vale", "text"),
        new BrowserFilterDto("FuelInvoiceUuid", "UUID SAT", "text"),
        new BrowserFilterDto("VendorName", "Proveedor", "text"),
        new BrowserFilterDto("ReconciliationStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_DieselConciliaValesYCargas_Browser_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-vales-diesel",
        Title = "Reporte y Auditoría Integral de Vales de Combustible Diésel en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("VoucherDateUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("WaybillNumber", "Carta Porte", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TractorUnitCode", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("FuelType", "Combustible", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedLiters", "Litros Autorizados", "number", "#,##0.00 L", true, "right"),
        new BrowserColumnDto("DispatchedLiters", "Litros Despachados", "number", "#,##0.00 L", true, "right"),
        new BrowserColumnDto("PricePerLiter", "Precio x Litro", "number", "$#,##0.0000", true, "right"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentOdometerKm", "Odómetro (km)", "number", "#,##0 km", true, "right"),
        new BrowserColumnDto("EstimatedYieldKmPerLiter", "Rendimiento (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Vale", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio Vale", "text"),
        new BrowserFilterDto("OperatorName", "Operador", "text"),
        new BrowserFilterDto("TractorUnitCode", "Tracto", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "1_Stp_ReporteValesDieselCXP"
        );
    }
}
