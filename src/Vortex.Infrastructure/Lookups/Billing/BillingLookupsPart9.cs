using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart9
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-facturas-cliente",
        DisplayName = "Facturas por Cliente y Estatus de Cartera",
        StoredProcedureName = "stp_FacturasCliente_Pick",
        IdColumn = "Id",
        DescriptionColumn = "ReceiverBusinessName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "ReceiverBusinessName", "TotalAmount", "OutstandingBalanceAmount", "InvoiceStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-frecuencia-facturacion",
        DisplayName = "Esquemas y Frecuencias de Corte de Facturación",
        StoredProcedureName = "stp_FrecuenciaFacturacion_Pick",
        IdColumn = "Id",
        DescriptionColumn = "FrequencyDescription",
        CodeColumn = "FrequencyCode",
        VisibleColumns = new[] { "Id", "FrequencyCode", "FrequencyDescription", "CutoffDay", "PaymentTermsDays" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pagos-factura",
        DisplayName = "Historial de Pagos y Complementos Aplicados a Factura",
        StoredProcedureName = "stp_PagosFactura_Pick",
        IdColumn = "Id",
        DescriptionColumn = "PaymentComplementFolio",
        CodeColumn = "PaymentComplementFolio",
        VisibleColumns = new[] { "Id", "PaymentComplementFolio", "PaymentUuid", "InstallmentNumber", "PaidAmount", "PaymentDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-observaciones-factura-proveedor",
        DisplayName = "Observaciones e Incidencias en Facturación Proveedor",
        StoredProcedureName = "stp_ObservacionesFacturaProveedor_Pick",
        IdColumn = "Id",
        DescriptionColumn = "ObservationCategory",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "VendorName", "ObservationCategory", "DiscrepancyAmount", "ResolutionStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-relacion-cfdi",
        DisplayName = "Catálogo SAT de Tipos de Relación de CFDI",
        StoredProcedureName = "stp_TipoRelacionCfdi_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "RelationCode",
        VisibleColumns = new[] { "Id", "RelationCode", "Description" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-master-activas",
        DisplayName = "Facturas Master Vigentes con Saldo",
        StoredProcedureName = "stp_FacturasMasterActivas_Pick",
        IdColumn = "Id",
        DescriptionColumn = "ReceiverBusinessName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "SatUuid", "ReceiverBusinessName", "TotalAmount", "OutstandingBalanceAmount", "InvoiceStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clientes-venta-bascula",
        DisplayName = "Clientes para Venta en Báscula",
        StoredProcedureName = "stp_ClientesRegistroVentaBascula_Pick",
        IdColumn = "Id",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "Id", "RFC", "RazonSocial", "PermiteCreditoBascula" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-remesas-operativas",
        DisplayName = "Remesas de Valores y Efectivo Operativo",
        StoredProcedureName = "stp_RemesasOperativas_Select",
        IdColumn = "Id",
        DescriptionColumn = "OriginTerminalName",
        CodeColumn = "RemittanceFolio",
        VisibleColumns = new[] { "Id", "RemittanceFolio", "OriginTerminalName", "DestinationTerminalName", "TotalAmountMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-complemento",
        DisplayName = "Adendas y Complementos a Convenios Comerciales",
        StoredProcedureName = "stp_Convenio_Complemento_Select",
        IdColumn = "Id",
        DescriptionColumn = "SupplementType",
        CodeColumn = "SupplementFolio",
        VisibleColumns = new[] { "Id", "SupplementFolio", "ClientBusinessName", "SupplementType", "AdjustedRateMxn", "Status" },
        RequiresCompanyId = true
        });

    }
}
