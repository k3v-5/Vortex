using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart7
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-list-cuentas-contables-afectables",
        DisplayName = "Catálogo de Cuentas Contables Afectables de Último Nivel",
        StoredProcedureName = "stp_CuentasContables_Afectables_List",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "AccountLevel", "Nature", "SatGroupingCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-contable-traspaso-detalle-poliza",
        DisplayName = "Cuentas Destino para Traspaso de Detalle de Póliza",
        StoredProcedureName = "stp_Cuentas_TraspasoDetallePoliza",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "Nature", "IsAffectable", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidaciones-periodos-empresa",
        DisplayName = "Periodos de Liquidación de Operadores",
        StoredProcedureName = "stp_LiquidacionesPeriodosEmpresa_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodName",
        CodeColumn = "PeriodNumber",
        VisibleColumns = new[] { "Id", "FiscalYear", "PeriodNumber", "PeriodName", "StartDateUtc", "EndDateUtc", "IsClosed", "TotalSettlementsCount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-liquidacion",
        DisplayName = "Renglones y Viajes Liquidados",
        StoredProcedureName = "stp_DetalleLiquidacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DestinationLocation",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "WaybillNumber", "OriginLocation", "DestinationLocation", "LoadedKm", "DriverTripPayAmount", "IsB1CrossBorder" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-layout-tesoreria-liquidaciones",
        DisplayName = "Lotes de Layout de Dispersión Bancaria NF",
        StoredProcedureName = "stp_LayoutTesoreriaLiquidaciones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BankName",
        CodeColumn = "BatchFolio",
        VisibleColumns = new[] { "Id", "BatchFolio", "BankName", "LayoutFormat", "TotalRecords", "TotalDispersedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-contables-aportaciones-patronales",
        DisplayName = "Cuentas Contables de Provisiones y Aportaciones Patronales",
        StoredProcedureName = "stp_CuentasContablesAportacionesPatronales_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "ProvisionOrLiabilityCode",
        VisibleColumns = new[] { "Id", "ProvisionOrLiabilityCode", "CostCenterCode", "ExpenseAccountCode", "LiabilityAccountCode", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ejecutivos-crm",
        DisplayName = "Ejecutivos de Cuenta y Agentes Comerciales",
        StoredProcedureName = "sp_CRM_GetEjecutivosCuenta_v2",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "CorporateEmail", "PhoneNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidaciones",
        DisplayName = "Liquidaciones de Flete a Socios y Permisionarios",
        StoredProcedureName = "stp_LiquidacionSocioAutorizacion_Select",
        IdColumn = "Id",
        DescriptionColumn = "PartnerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "PartnerName", "SettlementType", "Status", "NetPayableAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-liquidaciones",
        DisplayName = "Catálogo de Gastos y Deducciones de Liquidación",
        StoredProcedureName = "stp_GastosLiquidaciones_List",
        IdColumn = "Id",
        DescriptionColumn = "ExpenseConceptName",
        CodeColumn = "ExpenseCategory",
        VisibleColumns = new[] { "Id", "ExpenseConceptName", "ExpenseCategory", "IsDeductible" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-gasto-liquidacion",
        DisplayName = "Conceptos de Desglose de Gastos en Viaje",
        StoredProcedureName = "stp_Get_ConceptosLiquidacionSocio",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCategory",
        VisibleColumns = new[] { "Id", "ConceptName", "ConceptCategory", "RequiresTaxUuid" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-cuentas-banco",
        DisplayName = "Cuentas Bancarias CLABE Registradas de Beneficiarios",
        StoredProcedureName = "stp_BeneficiarioCuentasBanco_Select",
        IdColumn = "Id",
        DescriptionColumn = "ClabeNumber",
        CodeColumn = "BankName",
        VisibleColumns = new[] { "Id", "BeneficiaryId", "BankName", "ClabeNumber", "Currency", "VerificationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-gastos-cxp",
        DisplayName = "Conceptos y Tipos de Gastos Cuentas por Pagar",
        StoredProcedureName = "stp_ConceptosGastosCXP_List",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Concepto", "CuentaContable", "Deducible" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tesoreria-pagos-compras",
        DisplayName = "Selector de Tesorería y Programación de Pagos a Compras",
        StoredProcedureName = "stp_TesoreriaPagosCompras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioFactura",
        CodeColumn = "FolioFactura",
        VisibleColumns = new[] { "Id", "FolioFactura", "ProveedorNombre", "MontoProgramado", "FechaProgramada", "CuentaBanco", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-contabilidad-cuentas",
        DisplayName = "Cuentas Contables para Contabilidad Electrónica",
        StoredProcedureName = "stp_ContabilidadElectronica_Cuentas_List",
        IdColumn = "Cuenta",
        DescriptionColumn = "Nombre",
        CodeColumn = "Cuenta",
        VisibleColumns = new[] { "Cuenta", "Nombre", "CodigoAgrupadorSAT", "Nivel", "Naturaleza" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-contabilidad-poliza",
        DisplayName = "Pólizas del Periodo para Auditoría SAT",
        StoredProcedureName = "stp_ContabilidadElectronica_Polizas_List",
        IdColumn = "NumUnico",
        DescriptionColumn = "Concepto",
        CodeColumn = "NumUnico",
        VisibleColumns = new[] { "NumUnico", "Fecha", "TipoPoliza", "Concepto", "Cargos", "Abonos" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-contabilidad-polizas",
        DisplayName = "Pólizas Contables Registradas",
        StoredProcedureName = "stp_ContabilidadPolizas_Picker",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Serie", "Folio", "TipoPol", "Fecha", "Concepto", "Cargos", "Abonos", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-contable",
        DisplayName = "Catálogo de Cuentas Contables Afectables",
        StoredProcedureName = "Stp_CatalogodeCuentas_Select",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Cuenta",
        VisibleColumns = new[] { "Id", "Cuenta", "Nombre", "Tipo", "Naturaleza", "CodigoAgrupadorSAT", "SaldoActual" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-contable-polizas",
        DisplayName = "Asignación de Cuentas Contables a Partidas de Póliza",
        StoredProcedureName = "stp_ContabilidadPoliza_GetIdCta",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Cuenta",
        VisibleColumns = new[] { "Id", "Cuenta", "Nombre", "Naturaleza", "Moneda", "Afectable" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-gastos-viaticos",
        DisplayName = "Conceptos Autorizados de Viáticos y Gastos de Viaje",
        StoredProcedureName = "stp_ConceptosGastosViaticos_List",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "Concepto", "Categoria", "TopeDiario", "RequiereFactura" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-gastos",
        DisplayName = "Catálogo General de Conceptos de Gastos Operativos",
        StoredProcedureName = "stp_ConceptosGastos_List",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "TipoGasto", "CuentaContable", "EsDeducible" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-viaje",
        DisplayName = "Gastos Incurridos por Folio de Viaje",
        StoredProcedureName = "stp_GastosViaje_List",
        IdColumn = "Id",
        DescriptionColumn = "Proveedor",
        CodeColumn = "FolioFactura",
        VisibleColumns = new[] { "Id", "FolioFactura", "Proveedor", "Concepto", "ImporteNeto", "Iva", "Estatus" },
        RequiresCompanyId = true
        });

    }
}
