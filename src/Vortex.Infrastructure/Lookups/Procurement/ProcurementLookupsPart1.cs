using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Procurement;

public static class ProcurementLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "almacenes",
        DisplayName = "Almacenes",
        StoredProcedureName = "stp_Almacenes_list",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Codigo", "Descripcion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "proveedores",
        DisplayName = "Proveedores",
        StoredProcedureName = "stp_Beneficiarios_Filtra9",
        IdColumn = "ID",
        DescriptionColumn = "Razon",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "ID", "Razon", "RFC", "Alias", "Telefono", "EdoMun" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["C"] = null,
        ["P"] = null,
        ["A"] = null,
        ["AT"] = null,
        ["AL"] = null,
        ["FiltroTipoBeneficiario"] = "P",
        ["Frfc"] = string.Empty,
        ["DeudorDiverso"] = false
        }
        });

        register(new LookupDefinition
        {
        Key = "productos-almacen",
        DisplayName = "Catálogo de Productos y Existencias en Almacén",
        StoredProcedureName = "stp_Productos_Almacen_Filtros_3",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "Almacen", "Existencia", "Unidad", "Marca", "Familia" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["Filtro"] = string.Empty,
        ["Almacen"] = string.Empty,
        ["Familia"] = string.Empty,
        ["TipoAlmacen"] = string.Empty,
        ["Descripcion"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "ordenes-compra",
        DisplayName = "Órdenes de Compra Registradas",
        StoredProcedureName = "stp_OrdenDeCompra_List",
        IdColumn = "ID",
        DescriptionColumn = "Proveedor",
        CodeColumn = "ID",
        VisibleColumns = new[] { "ID", "Proveedor", "Solicita", "Destino", "Estatus", "Fecha" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty,
        ["AC"] = 0
        }
        });

        register(new LookupDefinition
        {
        Key = "contrarecibos-activos",
        DisplayName = "Contra-Recibos Emitidos a Proveedores",
        StoredProcedureName = "stp_ContraReciboFact_List",
        IdColumn = "Id",
        DescriptionColumn = "Cliente",
        CodeColumn = "Id",
        VisibleColumns = new[] { "Id", "Fecha", "FechaPago", "Cliente", "Recibe", "Comentarios" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "proveedores-cxp",
        DisplayName = "Catálogo de Proveedores de Bienes y Servicios",
        StoredProcedureName = "stp_BeneficiariosProveedores_List_v1",
        IdColumn = "ID",
        DescriptionColumn = "Razon",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "ID", "Razon", "RFC", "Alias", "Telefono", "EdoMun" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "proveedores-portal-activos",
        DisplayName = "Cuentas de Acceso al Portal de Proveedores",
        StoredProcedureName = "stp_AccesosPortalProveedores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ContactName",
        CodeColumn = "UserName",
        VisibleColumns = new[] { "Id", "UserName", "ContactName", "ContactEmail", "ContactPhone", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tipos-evidencia-proveedor",
        DisplayName = "Tipos de Evidencia de Entrega (POD)",
        StoredProcedureName = "stp_TiposEvidenciaProveedor_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "AllowedExtensions",
        VisibleColumns = new[] { "Id", "Name", "Description", "IsMandatoryForPayment", "AllowedExtensions" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "proveedores-maniobristas",
        DisplayName = "Proveedores Maniobristas y Terminales Intermodales",
        StoredProcedureName = "stp_ProveedoresManiobristas_Pick_v1",
        IdColumn = "VendorRfc",
        DescriptionColumn = "CompanyName",
        CodeColumn = "ServiceCategory",
        VisibleColumns = new[] { "VendorRfc", "CompanyName", "ServiceCategory", "TerminalType", "Status" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "productos-stock-disponible",
        DisplayName = "Artículos con Existencia Disponible en Almacén",
        StoredProcedureName = "stp_ProductosAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "ProductCode", "Description", "ProductCategory", "AvailableStock", "AverageUnitCost", "Shelf" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "entradas-almacen-recibidas",
        DisplayName = "Entradas y Recepciones de Almacén",
        StoredProcedureName = "stp_EntradasAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SupplierName",
        CodeColumn = "ReceiptFolio",
        VisibleColumns = new[] { "Id", "ReceiptFolio", "SupplierName", "ReceiptDateUtc", "TotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "salidas-almacen-despachadas",
        DisplayName = "Salidas y Despachos de Almacén",
        StoredProcedureName = "stp_SalidasAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RequestedByEmployeeName",
        CodeColumn = "DispatchFolio",
        VisibleColumns = new[] { "Id", "DispatchFolio", "DispatchType", "VehicleEconomicNumber", "TotalCostValue", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "contrarecibos-activos",
        DisplayName = "Contra-Recibos de Pago Emitidos",
        StoredProcedureName = "stp_ContraRecibo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VendorBusinessName",
        CodeColumn = "ContraReceiptFolio",
        VisibleColumns = new[] { "Id", "ContraReceiptFolio", "VendorRfc", "VendorBusinessName", "ScheduledPaymentDateUtc", "TotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "beneficiarios-pago-proveedores",
        DisplayName = "Beneficiarios de Pago y Cuentas Bancarias",
        StoredProcedureName = "stp_BeneficiariosContraRecibo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BusinessName",
        CodeColumn = "BeneficiaryCode",
        VisibleColumns = new[] { "Id", "BeneficiaryCode", "Rfc", "BusinessName", "BankName", "BankClabe", "CreditDaysDefault" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "proveedores-catering-concesionarios",
        DisplayName = "Concesionarios y Proveedores de Catering Industrial",
        StoredProcedureName = "stp_ProveedoresCatering_Pick",
        IdColumn = "Id",
        DescriptionColumn = "CateringVendorName",
        CodeColumn = "CateringVendorRfc",
        VisibleColumns = new[] { "Id", "CateringVendorName", "CateringVendorRfc", "ContactPhone", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
