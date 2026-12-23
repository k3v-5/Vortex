using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-relacionar-cargas-bitacoras",
        Title = "Ligadura y Asignación de Despachos de Combustible a Viajes",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FuelVoucherFolio", "Folio Carga", "string"),
        new("TripMasterLogId", "Bitácora Asignada", "number"),
        new("GasStationName", "Proveedor Gasolinero", "string"),
        new("Liters", "Litros Surtidos", "number"),
        new("TotalAmount", "Importe", "currency"),
        new("FuelDateUtc", "Fecha Despacho", "date"),
        new("Status", "Estatus Ligadura", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Carga / Proveedor", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_RelacionarCargasBitacoras_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "comprobacion-viaticos-anexar-documentos",
        Title = "Mesa de Carga y Asociación de Comprobantes Digitales CFDI",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FileName", "Nombre Archivo", "string"),
        new("FileExtension", "Extensión", "string"),
        new("AttachmentCategory", "Categoría Documental", "string"),
        new("FileSizeBytes", "Tamaño (Bytes)", "number"),
        new("CreatedAtUtc", "Fecha Carga", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Archivo", "string"),
        new("category", "Categoría", "string")
        }
        },
        storedProcedure: "stp_ViaticosDocumentos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "cargas-diesel",
        Title = "Registro y Control de Cargas de Diésel",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LoadingFolio", "Folio Carga", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("DriverFullName", "Operador", "string"),
        new("TripFolio", "Viaje", "string"),
        new("GasStationName", "Estación", "string"),
        new("LitersLoaded", "Litros", "number"),
        new("CostPerLiter", "Costo / Litro", "number"),
        new("TotalCost", "Total", "number"),
        new("OdometerAtLoading", "Odómetro", "number"),
        new("EfficiencyKmL", "Rendimiento (km/l)", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_CargasDiesel_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-carga-diesel",
        Title = "Catálogo y Captura de Cargas de Combustible",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LoadingFolio", "Folio", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("FuelCardNumber", "No. Tarjeta", "string"),
        new("TicketNumber", "Ticket", "string"),
        new("LitersLoaded", "Litros", "number"),
        new("TotalCost", "Total", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_CargaDiesel_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-carga-diesel-bitacora",
        Title = "Cargas de Diésel Vinculadas a Bitácoras de Ruta",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripFolio", "Viaje / Bitácora", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("DriverFullName", "Operador", "string"),
        new("LitersLoaded", "Litros", "number"),
        new("TotalCost", "Costo", "number")
        }
        },
        storedProcedure: "stp_CargaDieselPorBitacora_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-vale-diesel",
        Title = "Emisión y Administración de Vales de Combustible",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Vale", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("DriverFullName", "Operador", "string"),
        new("TripFolio", "Viaje", "string"),
        new("GasStationName", "Estación", "string"),
        new("RequestedLiters", "Litros Solicitados", "number"),
        new("TotalAmount", "Monto", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_ValeDiesel_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-vale-diesel-2",
        Title = "Vales de Combustible Avanzados con Regla de Odómetro",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Vale", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("OdometerReading", "Odómetro Tablero", "number"),
        new("OdometerEcm", "Odómetro ECM", "number"),
        new("RequestedLiters", "Litros", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_ValeDiesel2_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-vale-diesel-externo",
        Title = "Vales de Combustible para Fletes Externos / Permisionarios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("ExternalCarrierName", "Permisionario", "string"),
        new("VehicleCode", "Placas / Unidad", "string"),
        new("RequestedLiters", "Litros", "number"),
        new("TotalAmount", "Monto", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_ValeDieselExterno_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-costeo-diesel-compras",
        Title = "Convenios de Precios y Costeo de Diésel con Proveedores",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("AgreementCode", "Código Convenio", "string"),
        new("FuelType", "Tipo Combustible", "string"),
        new("ContractedPricePerLiter", "Precio Contrato", "number"),
        new("WholesaleDiscountPerLiter", "Descuento Mayorista", "number"),
        new("NetPricePerLiter", "Precio Neto", "number"),
        new("EffectiveStartDateUtc", "Fecha Inicio", "date")
        }
        },
        storedProcedure: "stp_CosteoDieselCompras_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "diesel-concilia-vale-cargas",
        Title = "Conciliación de Vales Emitidos vs Cargas Despachadas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Vale", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("RequestedLiters", "Litros Autorizados", "number"),
        new("ConfirmedLiters", "Litros Bomba", "number"),
        new("TotalAmount", "Monto Total", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_DieselConciliaValeYCargas_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-vale-diesel",
        Title = "Explorador General de Vales de Combustible",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("DriverFullName", "Operador", "string"),
        new("TripFolio", "Viaje", "string"),
        new("TotalAmount", "Importe", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_ValeDiesel_Browse"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-vale-diesel",
        Title = "Bandeja de Autorización de Vales de Diésel",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("DriverFullName", "Operador", "string"),
        new("RequestedLiters", "Litros Solicitados", "number"),
        new("TotalAmount", "Monto Proyectado", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_AutorizaValeDiesel_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cargas-diesel-master",
        Title = "Consola Maestra de Cargas de Diésel",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LoadingFolio", "Folio Carga", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("DriverFullName", "Operador", "string"),
        new("LitersLoaded", "Litros", "number"),
        new("CostPerLiter", "Costo/L", "number"),
        new("TotalCost", "Total", "number"),
        new("EfficiencyKmL", "Km/L", "number")
        }
        },
        storedProcedure: "stp_CargasDieselMaster_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cargas-diesel-a-liquidar",
        Title = "Cargas de Combustible Pendientes de Liquidar",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LoadingFolio", "Folio", "string"),
        new("TripFolio", "Viaje", "string"),
        new("VehicleCode", "Unidad", "string"),
        new("DriverFullName", "Operador", "string"),
        new("LitersLoaded", "Litros", "number"),
        new("TotalCost", "Total a Liquidar", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_CargasDieselALiquidar_List"
        );
    }
}
