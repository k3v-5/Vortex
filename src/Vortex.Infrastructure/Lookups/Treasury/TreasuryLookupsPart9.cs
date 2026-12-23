using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart9
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro-periodo",
        DisplayName = "Periodos y Ciclos de Caja de Ahorro",
        StoredProcedureName = "stp_CajaAhorro_Periodo_Pick_v1",
        IdColumn = "idPeriodo",
        DescriptionColumn = "descripcion",
        CodeColumn = "codigoPeriodo",
        VisibleColumns = new[] { "idPeriodo", "codigoPeriodo", "descripcion", "fechaInicio", "fechaFin", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacora-liquidacion-b1",
        DisplayName = "Bitácoras para Liquidación Business One",
        StoredProcedureName = "stp_BitacoraLiquidacion_List_B1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Series",
        VisibleColumns = new[] { "Id", "Series", "Folio", "UnitEconomicNumber", "PrimaryOperatorName", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-viaticos-gastos",
        DisplayName = "Partidas y Desgloses de Comprobación de Viáticos",
        StoredProcedureName = "stp_ViaticosGastos_Pick",
        IdColumn = "Id",
        DescriptionColumn = "DocumentFolio",
        CodeColumn = "ExpenseCategory",
        VisibleColumns = new[] { "Id", "DocumentFolio", "ExpenseCategory", "SupplierName", "NetTotalAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-concepto-gasto",
        DisplayName = "Catálogo de Tipos y Conceptos de Gasto Fiscal (LISR)",
        StoredProcedureName = "stp_TipoConceptoGasto_Select",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "SatAggregatorCode", "IsDeductible" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-gasto-viaje",
        DisplayName = "Anticipos Otorgados a Operadores por Asignación",
        StoredProcedureName = "stp_AnticiposGastosViaje_Select",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "Folio", "TripFolio", "EmployeeFullName", "AdvanceAmount", "DisbursementDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-comprobar-patio",
        DisplayName = "Selector de Comprobantes de Gastos de Maniobras de Patio",
        StoredProcedureName = "stp_GastosComprobarPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ExpenseDescription",
        CodeColumn = "ExpenseType",
        VisibleColumns = new[] { "Id", "ExpenseType", "Amount", "Currency", "ReceiptOrTicketNumber", "AuthorizedBy" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-gasto-patio",
        DisplayName = "Selector de Catálogo de Tipos de Gasto Operativo de Patio",
        StoredProcedureName = "stp_TipoGastoPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "StandardFee", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-patio-liquidacion",
        DisplayName = "Selector de Maniobras de Patio Pendientes de Liquidación y Cobro",
        StoredProcedureName = "stp_MovimientosPatioLiquidacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "UnitOrTrailerIdentifier",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "SpottingFeeAmount", "IsBilled", "CompletedAtUtc", "HostlerOperatorName" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-banco-tipo",
        DisplayName = "Tipos de Cuentas Bancarias Corporativas",
        StoredProcedureName = "stp_CuentaBancoTipo_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bancos-sat",
        DisplayName = "Catálogo de Instituciones Bancarias y Claves SAT",
        StoredProcedureName = "stp_BancosSAT_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-contables-cxp",
        DisplayName = "Cuentas Contables y Pólizas de Cuentas por Pagar",
        StoredProcedureName = "stp_CuentasContablesPolizasCXP_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-usuario-ejecutivos-cuentas",
        DisplayName = "Ejecutivos de Cuenta, Tráfico y Cobranza",
        StoredProcedureName = "stp_Usuarios_Ejecutivos_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "Username",
        VisibleColumns = new[] { "Id", "Username", "FullName", "Email", "ProfileRole" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-centro-costo",
        DisplayName = "Cuentas Contables Asignadas a Centros de Costo",
        StoredProcedureName = "stp_CuentasCentroCosto_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AccountDescription",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountDescription", "CostCenterCode", "CostType", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-sat-agrupador",
        DisplayName = "Catálogo de Cuentas Código Agrupador SAT",
        StoredProcedureName = "stp_CuentasSAT_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SatDescription",
        CodeColumn = "SatCode",
        VisibleColumns = new[] { "Id", "SatCode", "SatDescription", "Level", "Nature" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-polizas-garantia-oem",
        DisplayName = "Pólizas de Garantía de Fábrica OEM",
        StoredProcedureName = "stp_Garantias_List",
        IdColumn = "Id",
        DescriptionColumn = "CoverageName",
        CodeColumn = "PolicyFolio",
        VisibleColumns = new[] { "Id", "PolicyFolio", "OemManufacturer", "CoverageName", "ExpirationDateUtc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidaciones-token",
        DisplayName = "Tokens de Seguridad Criptográfica y Validación HMAC",
        StoredProcedureName = "stp_LiquidacionesToken_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Purpose",
        CodeColumn = "TokenHash",
        VisibleColumns = new[] { "Id", "WorkerId", "Purpose", "ExpiresAtUtc", "IsRevoked", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-devolucion-deposito",
        DisplayName = "Devoluciones de Depósitos en Garantía",
        StoredProcedureName = "stp_DevolucionDeposito_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "RefundFolio",
        VisibleColumns = new[] { "Id", "RefundFolio", "CustomerName", "RefundAmountMxn", "RefundReason", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-recibo-gastos-extraordinarios",
        DisplayName = "Recibos de Gastos Extraordinarios",
        StoredProcedureName = "stp_PickReciboGastosExtraordinarios_Select",
        IdColumn = "Id",
        DescriptionColumn = "DriverFullName",
        CodeColumn = "ReceiptFolio",
        VisibleColumns = new[] { "Id", "ReceiptFolio", "DriverFullName", "TractorUnitCode", "TotalAmountMxn", "Status", "ReceiptDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-concepto-gasto",
        DisplayName = "Conceptos de Gastos Extraordinarios",
        StoredProcedureName = "stp_PickTipoConceptoGastos_select",
        IdColumn = "Id",
        DescriptionColumn = "NombreConcepto",
        CodeColumn = "ClaveConcepto",
        VisibleColumns = new[] { "Id", "ClaveConcepto", "NombreConcepto", "Categoria", "AfectaLiquidacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-liquidacion",
        DisplayName = "Movimientos de Liquidación de Viajes",
        StoredProcedureName = "stp_Liquidacion_SeleccionLayout_Movimientos_4",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "FolioMovimiento",
        VisibleColumns = new[] { "Id", "FolioMovimiento", "Concepto", "Importe", "Naturaleza", "Fecha" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacora-liquidacion-master2",
        DisplayName = "Bitácora de Liquidación Master",
        StoredProcedureName = "stp_BitacoraLiquidacionMaster2_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "JustificationReason",
        CodeColumn = "AuditFolio",
        VisibleColumns = new[] { "Id", "AuditFolio", "TripFolio", "EventType", "PerformedByUser", "PerformedAtUtc", "NetSettlementAmountMxn" },
        RequiresCompanyId = true
        });

    }
}
