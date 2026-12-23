using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-carta-porte",
        Title = "Consulta General y Descarga de Carta Porte",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CcpVersion", "Versión CCP", "badge", null, true, "center"),
        new BrowserColumnDto("SatFiscalUuid", "UUID SAT", "string", null, true),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[] { new BrowserFilterDto("filtro", "Folio o UUID", "text") }
        },
        storedProcedure: "stp_cartaporte_select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-carta-porte-impresion",
        Title = "Impresión de Representaciones Digitales y QR",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("SatFiscalUuid", "UUID SAT", "string", null, true),
        new BrowserColumnDto("ClientName", "Razón Social", "string", null, true),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true),
        new BrowserColumnDto("VehiclePlates", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("QrCodeUrl", "URL Código QR", "string", null, true)
        },
        Filters = new[] { new BrowserFilterDto("Folio", "Folio", "text") }
        },
        storedProcedure: "stp_CartaPorte_DescargaPDF"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-timbrado-complemento-carta-porte-descarga-masiva",
        Title = "Descarga Masiva de Comprobantes Carta Porte",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("SatFiscalUuid", "UUID SAT", "string", null, true),
        new BrowserColumnDto("StampedAtUtc", "Fecha de Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ClientName", "Receptor Fiscal", "string", null, true),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[] { new BrowserFilterDto("filtro", "Rango o Cliente", "text") }
        },
        storedProcedure: "Stp_FacturacionActivos_readTokenApiFiles"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-pedidos-pendientes-facturar",
        Title = "Pedidos de Carga con Importes Pendientes de Facturar",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Pedido", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("Cliente", "Cliente / Razón Social", "string"),
        new("RFC", "RFC Cliente", "string"),
        new("Ruta", "Ruta Asignada", "string"),
        new("FechaDespacho", "Fecha Despacho", "date"),
        new("ImportePendiente", "Importe a Facturar", "currency"),
        new("Moneda", "Moneda", "string"),
        new("TieneTarifaB1", "Tarifa B1", "boolean"),
        new("Estatus", "Estatus Operativo", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("Cliente", "Cliente", "text"),
        new BrowserFilterDto("RFC", "RFC", "text")
        }
        },
        storedProcedure: "stp_PedidosImportesPendientesFacturar_List_v1_R20250723"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-productos-especializados-pedido",
        Title = "Mercancías y Productos Cargados en Pedidos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("NombreProducto", "Descripción Mercancía", "string"),
        new("ClaveSat", "Clave Prod SAT", "string"),
        new("Cantidad", "Cantidad", "number"),
        new("UnidadMedida", "U.M.", "string"),
        new("PesoBrutoKg", "Peso Bruto (kg)", "number"),
        new("MaterialPeligroso", "Mat. Peligroso", "boolean"),
        new("SectorCarga", "Sector Especializado", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("NombreProducto", "Producto", "text")
        }
        },
        storedProcedure: "stp_OrdenPedidoAgregaProducto_ProductosCargados_Guarda_v7_R20250728"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cargas-cofepris-farmaceuticas",
        Title = "Bitácora de Cargas Sanitarias y Farmacéuticas COFEPRIS",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("Producto", "Fármaco / Alimento", "string"),
        new("RegistroSanitario", "Reg. COFEPRIS", "string"),
        new("NumeroLote", "Lote Fabricante", "string"),
        new("FechaCaducidad", "Caducidad", "date"),
        new("RangoTemperatura", "Rango °C (Min - Max)", "string"),
        new("Laboratorio", "Laboratorio", "string"),
        new("CustodiaArmada", "Custodia Armada", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("RegistroSanitario", "Reg. Sanitario", "text"),
        new BrowserFilterDto("NumeroLote", "Lote", "text")
        }
        },
        storedProcedure: "stp_PedidoProductoCarga_GuardaSectorCOFEPRIS"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-pipas-cisternas-quimicas",
        Title = "Cargas en Pipas y Cisternas Químicas / Grado Alimenticio",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("TipoCisterna", "Tipo Tanque", "string"),
        new("ProductoQuimico", "Producto Químico", "string"),
        new("CertificadoLavado", "Certificado Lavado", "string"),
        new("EstacionLavado", "Estación Lavado", "string"),
        new("SelloDomo", "Sello Domo", "string"),
        new("SelloValvula", "Sello Válvula", "string"),
        new("GradoAlimenticio", "Grado Alimenticio", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("CertificadoLavado", "Certificado", "text")
        }
        },
        storedProcedure: "stp_PipasPedidoEspecializado_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-distribuidores",
        Title = "Catálogo Maestro de Distribuidores, CEDIS y Puntos de Carga/Entrega",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID", "number"),
        new("Codigo", "Código", "string"),
        new("Nombre", "Razón Comercial", "string"),
        new("RFC", "RFC", "string"),
        new("Marca_descrip_Fabricante", "Marca / OEM", "string"),
        new("Zona", "Zona", "string"),
        new("Telefono", "Teléfono", "string"),
        new("emailGerente", "Correo Gerente", "string"),
        new("StatusReg", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Marca_descrip_Fabricante", "OEM / Marca", "string"),
        new("Zona", "Zona", "string")
        }
        },
        storedProcedure: "stp_Distribuidores_Brw"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-caja-chica-sol",
        Title = "Bandeja de Solicitudes de Movimientos y Vales",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("MovementFolio", "Folio Vale", "string"),
        new("FundName", "Fondo / Caja", "string"),
        new("MovementType", "Tipo Movimiento", "badge"),
        new("MovementDate", "Fecha", "date"),
        new("RequestingEmployeeName", "Solicitante", "string"),
        new("ConceptReason", "Concepto / Justificación", "string"),
        new("TotalAmount", "Importe Total", "currency"),
        new("ApprovalStatus", "Estatus Aprobación", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Concepto / Solicitante", "string"),
        new("MovementType", "Tipo Movimiento", "string"),
        new("ApprovalStatus", "Estatus Aprobación", "string")
        }
        },
        storedProcedure: "stp_CajaChica_Solicitudes_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-carga-lista-precios-proveedor",
        Title = "Listas de Precios de Compra de Proveedores",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ListCode", "Código Lista", "string"),
        new("SupplierName", "Razón Social Proveedor", "string"),
        new("StartDate", "Inicio Vigencia", "date"),
        new("EndDate", "Fin Vigencia", "date"),
        new("DefaultDiscountPercent", "Descuento (%)", "number"),
        new("TotalItems", "Total Artículos", "number"),
        new("IsActive", "Activa", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Proveedor", "string"),
        new("soloActivas", "Solo Listas Vigentes", "boolean")
        }
        },
        storedProcedure: "stp_CargaListaPreciosProveedor_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-conciliar-cargas-bitacoras",
        Title = "Conciliación de Vales y Despachos de Diesel con Bitácoras",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripMasterLogId", "Bitácora ID", "number"),
        new("FuelVoucherFolio", "Folio Vale", "string"),
        new("GasStationName", "Estación Servicio", "string"),
        new("FuelDateUtc", "Fecha Carga", "date"),
        new("Liters", "Litros", "number"),
        new("TotalAmount", "Monto Total", "currency"),
        new("IsConciliated", "Conciliado", "boolean"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Vale / Gasolinera", "string"),
        new("status", "Estatus Conciliación", "string")
        }
        },
        storedProcedure: "stp_CargasDiesel_Pendientes_RelacionBitacora_v1"
        );
    }
}
