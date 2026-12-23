using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-facturas-compra-cxp",
        DisplayName = "Facturas de Compra y Servicios CXP",
        StoredProcedureName = "stp_FacturasCompraCxp_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "ExpenseCategory",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "VendorLegalName", "ExpenseCategory", "TotalAmount", "OutstandingBalance", "ApprovalStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-almacen",
        DisplayName = "Facturas de Proveedores de Almacén y Refacciones",
        StoredProcedureName = "stp_FacturasProveedorAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "PurchaseOrderFolio",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "VendorLegalName", "PurchaseOrderFolio", "TotalAmount", "ApprovalStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-casetas",
        DisplayName = "Facturas de Proveedores de Casetas de Peaje e IAVE",
        StoredProcedureName = "stp_FacturasProveedorCasetas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "VendorLegalName",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "VendorLegalName", "TotalAmount", "ApprovalStatus", "IssuedAtUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-contrarecibos-facturas",
        DisplayName = "Contra-Recibos de Facturas de Proveedores",
        StoredProcedureName = "stp_ContraRecibosFacturas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InternalFolio",
        CodeColumn = "VendorLegalName",
        VisibleColumns = new[] { "Id", "InternalFolio", "VendorRfc", "VendorLegalName", "TotalAmount", "OutstandingBalance", "ApprovalStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "tarifas-cliente-lookup",
        DisplayName = "Tarifas Especiales Acordadas por Cliente",
        StoredProcedureName = "stp_TarifasCliente_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "AgreementFolio", "CustomerName", "RouteCode", "BaseFreightRate", "Currency" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "anexar-pedido-factura-usa-lookup",
        DisplayName = "Pedidos Disponibles para Anexar a Factura Comercial USA",
        StoredProcedureName = "stp_AnexarPedidoFacturaUSA_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Folio", "CustomerName", "RouteDescription", "TotalWeightKg", "UsaCommercialInvoiceFolio", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "anexar-pedido-pendientes-facturar-lookup",
        DisplayName = "Pedidos Pendientes de Facturar y Timbrar Carta Porte",
        StoredProcedureName = "stp_AnexarPedidoPendientesFacturar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Folio", "CustomerName", "FreightRateAmount", "Currency", "ScheduledLoadingDate" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "complementos-carta-porte-externos-lookup",
        DisplayName = "Complementos Carta Porte y Mercancías de Clientes Externos",
        StoredProcedureName = "stp_MuestraProductosClientesExternos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "SatProductServiceCode",
        VisibleColumns = new[] { "SatProductServiceCode", "ProductName", "WeightKg", "SatPackagingCode", "PedimentoAduanal" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "tareas-preventivas-arrastre-lookup",
        DisplayName = "Catálogo de Tareas Preventivas de Remolques y Arrastre",
        StoredProcedureName = "stp_TareasPreventivasArrastre_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "TaskName",
        CodeColumn = "TaskCode",
        VisibleColumns = new[] { "TaskCode", "TaskName", "TaskCategory", "StandardLaborMinutes", "IsPreventive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "clientes-madrinas-lookup",
        DisplayName = "Armadoras Automotrices y Clientes OEM",
        StoredProcedureName = "stp_ClientesMadrinas_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreComercial",
        CodeColumn = "ClaveCliente",
        VisibleColumns = new[] { "ClaveCliente", "NombreComercial", "RazonSocial", "RFC", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "clientes-convenios-lookup",
        DisplayName = "Clientes Deudores con Convenios o Cartera en Litigio",
        StoredProcedureName = "stp_PickClientesConvenios_Select",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CustomerCode",
        VisibleColumns = new[] { "CustomerCode", "CustomerName", "CustomerRfc", "TotalDebtMxn", "HasActiveLawsuit", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "saldos-facturas-lookup",
        DisplayName = "Saldos Insolutos de Facturas para Cancelación o Quita",
        StoredProcedureName = "stp_CancelacionSaldoCliente_List_V1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "InvoiceFolio", "CustomerName", "EmissionDateUtc", "TotalInvoicedMxn", "OutstandingBalanceMxn", "OverdueDays" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "cartera-vencida-clientes-lookup",
        DisplayName = "Padrón de Clientes con Cartera Vencida y Mora >90 Días",
        StoredProcedureName = "stp_PronosticosDeCobros_cliente_V2",
        IdColumn = "CustomerId",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CustomerCode",
        VisibleColumns = new[] { "CustomerCode", "CustomerName", "TotalOverdueMxn", "SevereOverdue90DaysMxn", "Currency" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "celulas-operativas-lookup",
        DisplayName = "Células Operativas de Tráfico y Despacho",
        StoredProcedureName = "stp_CelulasParaRelacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CellName",
        CodeColumn = "CellCode",
        VisibleColumns = new[] { "CellCode", "CellName", "SupervisorName", "PrimaryOperatingZone", "TargetDriversCapacity" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-factoraje",
        DisplayName = "Facturas Fiscales Cedidas en Factoraje",
        StoredProcedureName = "stp_FactorajeComprobante_Select_V3",
        IdColumn = "id",
        DescriptionColumn = "CFDuuid",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Serie", "Folio", "CFDuuid", "Total", "ImporteFinanciado", "Interes", "Reserva", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deposito-cliente",
        DisplayName = "Depósitos Bancarios de Clientes",
        StoredProcedureName = "stp_DepositosCliente_List",
        IdColumn = "id",
        DescriptionColumn = "Concepto",
        CodeColumn = "Referencia",
        VisibleColumns = new[] { "id", "Referencia", "FechaBanco", "Importe", "Saldo", "NombreBeneficiario", "TipoDeposito", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-aplicacion-pago-factura",
        DisplayName = "Desglose de Facturas en Aplicación de Pago",
        StoredProcedureName = "stp_DetalleAplicacionPagoFactura_List",
        IdColumn = "id",
        DescriptionColumn = "FolioDR",
        CodeColumn = "SerieDR",
        VisibleColumns = new[] { "id", "SerieDR", "FolioDR", "IdDocumentoDR", "ImpSaldoAntDR", "ImpPagadoDR", "ImpSaldoInsolutoDR", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-casetas",
        DisplayName = "Facturas de Concesionarias Carreteras",
        StoredProcedureName = "stp_BuscarFacturasProveedor_CasetasCFDI_v2",
        IdColumn = "id",
        DescriptionColumn = "UUID",
        CodeColumn = "FolioFactura",
        VisibleColumns = new[] { "id", "FolioFactura", "UUID", "RFC_Proveedor", "RazonSocial", "FechaFactura", "Total", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-casetas-iave",
        DisplayName = "Facturas de IAVE y Proveedores de Telepeaje",
        StoredProcedureName = "stp_FacturasProveedor_CasetasIAVE_v1",
        IdColumn = "id",
        DescriptionColumn = "UUID",
        CodeColumn = "NumeroFactura",
        VisibleColumns = new[] { "id", "NumeroFactura", "UUID", "ProveedorTag", "FechaEmision", "ImporteTotal", "EstatusConciliacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-almacen",
        DisplayName = "Selector de Facturas de Proveedor Vinculadas a Recepción",
        StoredProcedureName = "stp_FacturasProveedorAlmacen_Pick_v1",
        IdColumn = "UUID",
        DescriptionColumn = "Proveedor",
        CodeColumn = "Factura",
        VisibleColumns = new[] { "Factura", "UUID", "Proveedor", "FechaEmision", "TotalMxn", "Estatus" },
        RequiresCompanyId = true
        });

    }
}
