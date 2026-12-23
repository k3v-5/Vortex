using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart8
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-comprobacion-gastos-viaticos-cxp",
        DisplayName = "Comprobantes Fiscales y Facturas CXP de Viáticos",
        StoredProcedureName = "stp_ComprobacionGastosViaticosCXP_List",
        IdColumn = "Id",
        DescriptionColumn = "Proveedor",
        CodeColumn = "UuidFiscal",
        VisibleColumns = new[] { "Id", "UuidFiscal", "Proveedor", "RfcEmisor", "Total", "FechaEmision", "EstatusCxp" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-depositos-bitacora",
        DisplayName = "Depósitos y Dispersiones Bancarias en Bitácora",
        StoredProcedureName = "stp_DepositosBitacora_List",
        IdColumn = "Id",
        DescriptionColumn = "ReferenciaBancaria",
        CodeColumn = "FolioDeposito",
        VisibleColumns = new[] { "Id", "FolioDeposito", "ReferenciaBancaria", "MontoDispersado", "FechaDeposito", "BancoOrigen" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidacion-socio-gastos",
        DisplayName = "Gastos de Viaje Imputables a Liquidación de Socios",
        StoredProcedureName = "stp_LiquidacionSocioGastos_List",
        IdColumn = "Id",
        DescriptionColumn = "SocioNombre",
        CodeColumn = "FolioViaje",
        VisibleColumns = new[] { "Id", "FolioViaje", "SocioNombre", "MontoDeduccion", "ConceptoGasto", "FechaGasto" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-patio-liquidacion",
        DisplayName = "Maniobras y Movimientos de Patio para Liquidación",
        StoredProcedureName = "stp_MovimientosPatioParaLiquidar_select_v1",
        IdColumn = "Id",
        DescriptionColumn = "TipoManiobra",
        CodeColumn = "FolioManiobra",
        VisibleColumns = new[] { "Id", "FolioManiobra", "TipoManiobra", "Unidad", "Remolque", "Costo", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-banco-caja-chica",
        DisplayName = "Cuentas Bancarias para Fondos de Caja Chica",
        StoredProcedureName = "stp_CajaChica_Bancos_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "BancoNombre",
        CodeColumn = "CuentaNumero",
        VisibleColumns = new[] { "Id", "CuentaNumero", "BancoNombre", "Moneda", "SaldoDisponible" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-caja-chica",
        DisplayName = "Movimientos y Vales de Caja Chica",
        StoredProcedureName = "stp_CajaChica_Movimientos_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptoReason",
        CodeColumn = "MovementFolio",
        VisibleColumns = new[] { "Id", "MovementFolio", "MovementType", "BeneficiaryOrPayee", "TotalAmount", "ApprovalStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-polizas-caja-chica",
        DisplayName = "Pólizas Contables de Reposición y Reembolso",
        StoredProcedureName = "stp_CajaChica_Polizas_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptoPoliza",
        CodeColumn = "PolizaFolio",
        VisibleColumns = new[] { "Id", "PolizaFolio", "Fecha", "TotalCajaChica", "EstatusContable" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-chica-adjuntos",
        DisplayName = "Evidencias y Facturas PDF/XML de Caja Chica",
        StoredProcedureName = "stp_CajaChica_Documentos_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "FolioComprobante",
        VisibleColumns = new[] { "Id", "FolioComprobante", "NombreArchivo", "TipoDocumento", "FechaCarga" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cajachica-montos",
        DisplayName = "Catálogo de Montos y Límites de Fondos",
        StoredProcedureName = "stp_CajaChica_Montos_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoLimite",
        VisibleColumns = new[] { "Id", "CodigoLimite", "MontoMinimo", "MontoMaximo", "RequiereAutorizacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-edo-cta-caja-chica-detalle",
        DisplayName = "Detalle de Estado de Cuenta de Caja Chica",
        StoredProcedureName = "stp_CajaChica_EdoCtaDetalle_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "FolioTransaccion",
        VisibleColumns = new[] { "Id", "FolioTransaccion", "Fecha", "Cargo", "Abono", "SaldoActual" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-concepto-gastos-cxp",
        DisplayName = "Conceptos de Gastos Operativos CxP",
        StoredProcedureName = "stp_Gastos_ConceptosCxP_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptoNombre",
        CodeColumn = "CodigoContable",
        VisibleColumns = new[] { "Id", "CodigoContable", "ConceptoNombre", "AplicaIVA", "RequiereFacturaSAT" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-extra",
        DisplayName = "Catálogo de Gastos Extraordinarios en Ruta",
        StoredProcedureName = "stp_Gastos_Extraordinarios_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "Justificacion",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "DriverName", "VehicleEconomicNumber", "Amount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-extraordinarios-anexar",
        DisplayName = "Comprobantes Anexables a Gastos de Ruta",
        StoredProcedureName = "stp_Gastos_AnexarComprobante_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmisorNombre",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "Id", "UUID", "EmisorRFC", "EmisorNombre", "Total", "FechaEmision" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencia-movimientos-cajas-extranjeras",
        DisplayName = "Evidencias y Adjuntos de Cajas Extranjeras",
        StoredProcedureName = "stp_EvidenciaMovimientosCajasExtranjeras_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "FolioMovimiento",
        VisibleColumns = new[] { "Id", "FolioMovimiento", "NombreArchivo", "TipoEvidencia", "FechaSubida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedido-cajas-extranjeras",
        DisplayName = "Pedidos de Carga en Cajas Extranjeras",
        StoredProcedureName = "stp_PedidoCajasExtranjeras_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClienteRazon",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "Id", "FolioPedido", "ClienteRazon", "CajaAsignada", "OrigenDestino" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-caja-extranjera",
        DisplayName = "Movimientos de Caja Extranjera",
        StoredProcedureName = "stp_MovimientosCajaExtranjera_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Observaciones",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "Caja", "Linea", "TipoMovimiento", "Destino" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-caja-extranjera-larmont",
        DisplayName = "Movimientos Extranjeros LARMONT Cross-Border",
        StoredProcedureName = "stp_MovimientosCajaExtranjeraLARMONT_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SubCliente",
        CodeColumn = "Caja",
        VisibleColumns = new[] { "Id", "Caja", "Linea", "SubCliente", "TipoMovimiento", "FechaCruce" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifa-gastos-convenio",
        DisplayName = "Gastos Operativos e Indemnizaciones de Convenio",
        StoredProcedureName = "stp_TarifaGastosConvenio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "RateValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-cuenta",
        DisplayName = "Cuentas Telefónicas Corporativas",
        StoredProcedureName = "stp_TelefoniaCuenta_Pick_v1",
        IdColumn = "idCuenta",
        DescriptionColumn = "nombreCuenta",
        CodeColumn = "numeroCuenta",
        VisibleColumns = new[] { "idCuenta", "numeroCuenta", "nombreCuenta", "proveedor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-cuenta-chip",
        DisplayName = "Chips SIM por Cuenta Telefónica",
        StoredProcedureName = "stp_TelefoniaCuentaChip_Pick_v1",
        IdColumn = "idChip",
        DescriptionColumn = "numeroTelefono",
        CodeColumn = "numeroSIM",
        VisibleColumns = new[] { "idChip", "numeroSIM", "numeroTelefono", "idCuenta" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro-aportacion",
        DisplayName = "Aportaciones a Caja de Ahorro",
        StoredProcedureName = "stp_CajaAhorro_Aportacion_Pick_v1",
        IdColumn = "idAportacion",
        DescriptionColumn = "monto",
        CodeColumn = "tipoAportacion",
        VisibleColumns = new[] { "idAportacion", "tipoAportacion", "monto", "fechaAportacion", "estatus" },
        RequiresCompanyId = true
        });

    }
}
