using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart14
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "direcciones-georreferenciadas-grid",
        Title = "Direcciones Georreferenciadas de Clientes, Patios y Terminales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Street", "Calle", "string", null, true, "left"),
        new BrowserColumnDto("ExteriorNumber", "No. Ext", "string", null, true, "center"),
        new BrowserColumnDto("PostalCode", "Código Postal", "string", null, true, "center"),
        new BrowserColumnDto("SettlementName", "Colonia", "string", null, true, "left"),
        new BrowserColumnDto("MunicipalityName", "Municipio", "string", null, true, "left"),
        new BrowserColumnDto("StateProvinceName", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", null, true, "right"),
        new BrowserColumnDto("Longitude", "Longitud", "number", null, true, "right"),
        new BrowserColumnDto("AddressType", "Tipo Dirección", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Calle, Colonia o CP", "text")
        }
        },
        storedProcedure: "stp_Localidades_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-contenedores-grid",
        Title = "Inventario e Inspección de Contenedores en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ContainerNumber", "Matrícula ISO", "string", null, true, "center"),
        new BrowserColumnDto("ContainerType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("ShippingLineOwner", "Naviera / Propietario", "string", null, true, "left"),
        new BrowserColumnDto("EntryDateUtc", "Fecha Entrada", "date", null, true, "center"),
        new BrowserColumnDto("EntryCondition", "Condición", "string", null, true, "center"),
        new BrowserColumnDto("HasStructuralDamage", "Daño Estructural", "boolean", null, true, "center"),
        new BrowserColumnDto("YardBayLocation", "Ubicación Patio", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Matrícula o Naviera", "text")
        }
        },
        storedProcedure: "stp_InventarioContenedores_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "freight-order-pricings-grid",
        Title = "Importes y Prefacturación de Pedidos de Flete",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("OrderFolio", "Folio Pedido", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalMxn", "Subtotal ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("VatPercentage", "IVA %", "number", "0.00%", true, "right"),
        new BrowserColumnDto("VatMxn", "IVA ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("RetentionVatMxn", "Retención IVA ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalMxn", "Total ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("PricingStatus", "Estatus Prefactura", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio Pedido", "text"),
        new BrowserFilterDto("status", "Estatus Prefactura", "select", "status-prefactura-pedidos")
        }
        },
        storedProcedure: "stp_FreightOrderPricings_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bases-operativas-grid",
        Title = "Bases, Patios y Terminales Logísticas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Terminal / Base", "string", null, true, "left"),
        new BrowserColumnDto("LocationCity", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("RadiusKm", "Radio KM", "number", "0.0", true, "right"),
        new BrowserColumnDto("IsRegionalHub", "Hub Regional", "boolean", null, true, "center"),
        new BrowserColumnDto("AccountingPrefix", "Prefijo Contable", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Ciudad", "text")
        }
        },
        storedProcedure: "stp_OperatingBases_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "convenios-venta-grid",
        Title = "Catálogo Maestro de Convenios de Venta de Flete",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("AgreementType", "Tipo Convenio", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("CreditDays", "Días Crédito", "number", "#,##0", true, "center"),
        new BrowserColumnDto("CreditLimit", "Límite Crédito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EffectiveStartDateUtc", "Inicio Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EffectiveEndDateUtc", "Fin Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cliente", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_CommercialAgreements_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rutas-especiales-grid",
        Title = "Catálogo y Gestión de Rutas Especiales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RouteCode", "Código Ruta", "string", null, true, "center"),
        new BrowserColumnDto("RouteName", "Nombre de la Ruta", "string", null, true, "left"),
        new BrowserColumnDto("BaseOriginName", "Base Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("TotalKilometers", "Kilómetros", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("EstimatedTollCost", "Peaje Estimado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DefaultFuelEfficiencyBenchmark", "Rendimiento (km/L)", "number", "0.00", true, "right"),
        new BrowserColumnDto("ExtraDieselApprovedLiters", "Diesel Extra (L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Destino", "text")
        }
        },
        storedProcedure: "stp_RutasEspeciales_select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-pedidos-grid",
        Title = "Seguimiento y Rastreo de Embarques en Tránsito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ShipmentFolio", "Folio Embarque", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("CurrentStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("VehicleUnitEconomic", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomic", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("EstimatedDeliveryUtc", "ETA Entrega", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ProgressPercent", "% Avance", "number", "0.0%", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o Unidad", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_SeguiminentoDePedidos_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pricing-quote-grid",
        Title = "Monitor y Bitácora de Cotizaciones de Pricing de Flete",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuoteFolio", "Folio Cotización", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente / Prospecto", "string", null, true, "left"),
        new BrowserColumnDto("OriginAddress", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationAddress", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("EstimatedDistanceKm", "Distancia (km)", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("VehicleType", "Configuración", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Vencimiento", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cliente", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PricingQuote_List"
        );
    }
}
