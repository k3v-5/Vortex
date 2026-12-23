using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "cuentas-contables",
        DisplayName = "Cuentas Contables",
        StoredProcedureName = "stp_CuentasContables_List_2",
        IdColumn = "idCuenta",
        DescriptionColumn = "Nombre",
        CodeColumn = "Cuenta",
        VisibleColumns = new[] { "Cuenta", "Nombre", "CuentaPadre" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "tipos-gasto-viaje",
        DisplayName = "Catálogo de Conceptos de Gastos de Ruta",
        StoredProcedureName = "stp_CatGastosViaje_List_v1",
        IdColumn = "idTipoGasto",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveSat",
        VisibleColumns = new[] { "idTipoGasto", "ClaveSat", "Descripcion", "RequiereFactura" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cuentas-bancarias-empresa",
        DisplayName = "Cuentas Bancarias de la Empresa",
        StoredProcedureName = "stp_BancoCuenta_List",
        IdColumn = "id",
        DescriptionColumn = "Cuenta",
        CodeColumn = "Clabe",
        VisibleColumns = new[] { "id", "Banco", "Cuenta", "Clabe", "Moneda", "SaldoActual" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "bancos-catalogo",
        DisplayName = "Catálogo General de Instituciones Bancarias",
        StoredProcedureName = "stp_Banco_List",
        IdColumn = "id",
        DescriptionColumn = "Nombre",
        CodeColumn = "ClaveSAT",
        VisibleColumns = new[] { "id", "Nombre", "ClaveSAT", "RazonSocial" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "depositos-disponibles-cxc",
        DisplayName = "Depósitos y Cobros Bancarios por Aplicar",
        StoredProcedureName = "stp_BancoMovimientos_DepositosDisponibles_v1",
        IdColumn = "idMovimiento",
        DescriptionColumn = "FolioMovimiento",
        CodeColumn = "Referencia",
        VisibleColumns = new[] { "idMovimiento", "FolioMovimiento", "Banco", "Monto", "FechaMovimiento", "Referencia" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "polizas-seguro-vigentes",
        DisplayName = "Catálogo de Pólizas de Seguro Vehicular",
        StoredProcedureName = "stp_PolizasSeguro_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PolicyNumber",
        CodeColumn = "InsuranceCompanyName",
        VisibleColumns = new[] { "Id", "InsuranceCompanyName", "PolicyNumber", "UnitNumber", "CoverageType", "EffectiveEndDateUtc", "PolicyStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cuentas-contables-sat",
        DisplayName = "Catálogo de Cuentas Contables SAT (Anexo 24)",
        StoredProcedureName = "stp_ContabilidadElectronica_Cuentas_v2",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "AccountNumber", "AccountName", "SatGroupingCode", "AccountLevel", "Nature" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tarifas-anticipos-fijos",
        DisplayName = "Catálogo de Tarifas Fijas de Anticipo y Viáticos",
        StoredProcedureName = "stp_AnticiposFijos_Pick_v1",
        IdColumn = "PresetCode",
        DescriptionColumn = "RouteOrigin",
        CodeColumn = "VehicleConfiguration",
        VisibleColumns = new[] { "PresetCode", "RouteOrigin", "RouteDestination", "VehicleConfiguration", "TotalSuggestedAmount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-gastos-viaticos",
        DisplayName = "Catálogo de Conceptos de Gastos de Viáticos en Ruta",
        StoredProcedureName = "stp_ConceptosGastosViaticos_Select_v1",
        IdColumn = "ExpenseCategory",
        DescriptionColumn = "Description",
        CodeColumn = "ExpenseCategory",
        VisibleColumns = new[] { "ExpenseCategory", "Description", "IsDeductibleDefault" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "dispersiones-electronicas-anticipos",
        DisplayName = "Dispersiones Electrónicas y Transferencias SPEI de Viáticos",
        StoredProcedureName = "stp_DispersionesAnticipos_Pick_v1",
        IdColumn = "DisbursementFolio",
        DescriptionColumn = "ProviderOrBankName",
        CodeColumn = "DisbursementMethod",
        VisibleColumns = new[] { "DisbursementFolio", "DisbursementMethod", "ProviderOrBankName", "RecipientClabeOrCard", "DisbursedAmount", "Currency", "DisbursementStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "viajes-pendientes-liquidacion",
        DisplayName = "Órdenes de Asignación Concluidas para Liquidación",
        StoredProcedureName = "stp_ViajesPendientesLiquidacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "OriginName", "DestinationName", "DistanceKm", "FreightAmount", "OperatorName" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "convenios-intercambio-tir",
        DisplayName = "Convenios de Intercambio de Remolques / TIR",
        StoredProcedureName = "stp_IntercambiosCaja_Pick_v1",
        IdColumn = "ContractFolio",
        DescriptionColumn = "BoxOwnerName",
        CodeColumn = "TrailerEconomicNumber",
        VisibleColumns = new[] { "ContractFolio", "InterchangeType", "BoxOwnerName", "TrailerEconomicNumber", "PhysicalConditionAssessment" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cuentas-bancarias-permisionarios",
        DisplayName = "Cuentas Bancarias CLABE de Permisionarios",
        StoredProcedureName = "stp_CuentasBancoPropietario_Select",
        IdColumn = "Id",
        DescriptionColumn = "BankName",
        CodeColumn = "ClabeInterbancaria",
        VisibleColumns = new[] { "Id", "BankName", "ClabeInterbancaria", "Currency", "AccountHolder", "IsPrimary" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "polizas-seguro-ambiental",
        DisplayName = "Pólizas de Seguro Ecológico y Compensación de Carbono",
        StoredProcedureName = "stp_PolizasAmbientales_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InsuranceCarrierName",
        CodeColumn = "PolicyFolio",
        VisibleColumns = new[] { "Id", "PolicyFolio", "InsuranceCarrierName", "PolicyNumber", "InsuredAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "ciclos-caja-ahorro-activos",
        DisplayName = "Ciclos del Fondo y Caja de Ahorro",
        StoredProcedureName = "stp_CajaAhorroPeriodo_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "CycleName",
        CodeColumn = "CycleCode",
        VisibleColumns = new[] { "Id", "CycleCode", "CycleName", "StartDateUtc", "EndDateUtc", "MaxMonthlySavingsAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "prestamos-caja-ahorro-activos",
        DisplayName = "Préstamos de Caja de Ahorro",
        StoredProcedureName = "stp_cajaAhorroPrestamos_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "LoanFolio",
        VisibleColumns = new[] { "Id", "LoanFolio", "EmployeeFullName", "PrincipalAmount", "TotalAmountPayable", "TotalAmountPaid", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
