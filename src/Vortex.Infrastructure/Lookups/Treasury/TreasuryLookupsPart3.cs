using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-poliza-regenerar",
        DisplayName = "Auditoría y Regeneración de Folios de Pólizas",
        StoredProcedureName = "stp_Poliza_Actualiza_Folio",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "FolioAnterior",
        VisibleColumns = new[] { "Id", "FolioAnterior", "FolioNuevo", "Fecha", "Usuario" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-banco-propietario",
        DisplayName = "Cuentas Bancarias de Dispersión para Permisionarios",
        StoredProcedureName = "stp_CuentaBancoPropietario_List",
        IdColumn = "idCuentaBanco",
        DescriptionColumn = "Banco",
        CodeColumn = "Clabe",
        VisibleColumns = new[] { "idCuentaBanco", "idPropietario", "Banco", "Clabe", "Cuenta", "Beneficiario", "EsPrincipal" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-casetas-liquidacion",
        DisplayName = "Cruces Conciliados Listos para Anexar a Liquidación de Viaje",
        StoredProcedureName = "stp_CasetasConciliadas_list_v1",
        IdColumn = "idCruce",
        DescriptionColumn = "Caseta",
        CodeColumn = "FolioViaje",
        VisibleColumns = new[] { "idCruce", "FolioViaje", "NoEconomico", "Caseta", "FechaCruce", "Importe", "ClaseEjes", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-viaticos-gastos-conceptos",
        DisplayName = "Conceptos de Gastos de Viático y Topes",
        StoredProcedureName = "stp_Viaticos_GastosConceptos_Pick",
        IdColumn = "idConcepto",
        DescriptionColumn = "NombreConcepto",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "idConcepto", "Codigo", "NombreConcepto", "Categoria", "TopeDiario", "RequiereFactura" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidaciones-viaje",
        DisplayName = "Liquidaciones de Viaje y Fletes de Operadores",
        StoredProcedureName = "stp_Liquidaciones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeFullName", "VehicleEconomicNumber", "NetPayableAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidaciones-socios",
        DisplayName = "Liquidaciones de Flete a Socios Permisionarios",
        StoredProcedureName = "stp_LiquidacionSocios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "PartnerTradeName", "AssignedTractorPlate", "NetPayableToPartner", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-liquidaciones",
        DisplayName = "Catálogo de Gastos y Deducciones Aplicables a Liquidación",
        StoredProcedureName = "stp_GastosLiquidaciones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "Descripcion", "Categoria", "EsDeducibleNomina" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-socios-permisionarios",
        DisplayName = "Cargos y Gastos Imputables al Socio Permisionario",
        StoredProcedureName = "stp_GastosSocioPermisionario_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "Concepto", "Monto", "ReferenciaFactura" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-periodos-empresa-liquidacion",
        DisplayName = "Periodos de Corte de Liquidaciones por Empresa",
        StoredProcedureName = "stp_PeriodosEmpresaLiquidacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodCode",
        CodeColumn = "PeriodCode",
        VisibleColumns = new[] { "Id", "PeriodCode", "FechaInicio", "FechaFin", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tramos-viaje-liquidacion",
        DisplayName = "Desglose de Tramos y Fletes por Asignación de Viaje",
        StoredProcedureName = "stp_TramosViajeLiquidacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RouteOriginDestination",
        CodeColumn = "AssignmentOrderFolio",
        VisibleColumns = new[] { "Id", "AssignmentOrderFolio", "RouteOriginDestination", "DistanceKm", "FreightAmount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-bancarias-empresa",
        DisplayName = "Cuentas Bancarias Institucionales de la Empresa",
        StoredProcedureName = "stp_CompanyBankAccount_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Alias",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "BankName", "AccountNumber", "Clabe", "Currency", "Alias", "AccountType", "CurrentBalance" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-beneficiarios-dispersion",
        DisplayName = "Cuentas Bancarias de Beneficiarios para Dispersión",
        StoredProcedureName = "stp_BeneficiaryBankAccounts_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BeneficiaryName",
        CodeColumn = "Clabe18Digits",
        VisibleColumns = new[] { "Id", "BeneficiaryName", "BeneficiaryRfc", "InstitutionName", "AccountNumber", "Clabe18Digits", "Currency" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-traspasos-cuentas-propias",
        DisplayName = "Traspasos entre Cuentas Propias",
        StoredProcedureName = "stp_BankInternalTransfers_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TransferFolio",
        CodeColumn = "Concept",
        VisibleColumns = new[] { "Id", "TransferFolio", "SourceBankName", "DestinationBankName", "TransferAmount", "TransferDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-layouts-dispersion-tesoreria",
        DisplayName = "Layouts Bancarios Generados de Dispersión",
        StoredProcedureName = "stp_DisbursementLayouts_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LayoutFolio",
        CodeColumn = "BankFormatCode",
        VisibleColumns = new[] { "Id", "LayoutFolio", "BankFormatCode", "TargetPurpose", "TotalOperationsCount", "TotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "liquidacion-detalle-tarifas-b1",
        DisplayName = "Detalle de Cuotas para Liquidación de Fletes B1",
        StoredProcedureName = "stp_LiquidacionTarifasB1_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PartnerName",
        CodeColumn = "SettlementFolio",
        VisibleColumns = new[] { "SettlementFolio", "PartnerName", "WaybillFolio", "SubtotalMxn", "NetPayableMxn", "PaymentStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "accesorios-cajas-sensores-lookup",
        DisplayName = "Accesorios, Sensores y Termógrafos de Cajas",
        StoredProcedureName = "stp_AccesoriosCajas_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "ReeferModel",
        VisibleColumns = new[] { "EquipmentCode", "ReeferBrand", "ReeferModel", "ReeferEngineHours", "TargetSetPointTemperatureCelsius" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "cuentas-juzgados-lookup",
        DisplayName = "Padrón de Juzgados de Distrito, Mercantiles y Civiles",
        StoredProcedureName = "stp_JuzgadosJurisdiccion_Pick_v1",
        IdColumn = "CourtCode",
        DescriptionColumn = "CourtName",
        CodeColumn = "CourtCode",
        VisibleColumns = new[] { "CourtCode", "CourtName", "City", "State", "JurisdictionType" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "depositos-convenio-lookup",
        DisplayName = "Depósitos y Abonos Bancarios Aplicables a Convenios",
        StoredProcedureName = "stp_Get_ConvenioDepositosBanco",
        IdColumn = "Id",
        DescriptionColumn = "BankReference",
        CodeColumn = "BankReference",
        VisibleColumns = new[] { "BankReference", "DepositDateUtc", "DepositAmountMxn", "BankName", "CustomerName" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "cajas-disponibilidad-lookup",
        DisplayName = "Cajas y Remolques Disponibles para Asignación",
        StoredProcedureName = "stp_CajasDisponibilidad_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "EconomicNumber", "TrailerType", "PlateNumber", "YardLocation", "AvailabilityStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-gastos-detalle-monitoreo",
        DisplayName = "Detalle de Anticipos y Gastos para Monitoreo",
        StoredProcedureName = "stp_gastos_SeleccionLayout_Movimientos_Monitoreo",
        IdColumn = "ID",
        DescriptionColumn = "Concepto",
        CodeColumn = "NoViaje",
        VisibleColumns = new[] { "ID", "NoViaje", "Operador", "Concepto", "Monto", "Estatus" },
        RequiresCompanyId = true
        });

    }
}
