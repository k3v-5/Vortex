using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "cartas-porte-timbradas",
        DisplayName = "Cartas Porte SAT 3.1 Emitidas y Timbradas",
        StoredProcedureName = "stp_CartaPorte_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "IdCCP",
        VisibleColumns = new[] { "Id", "Series", "Folio", "IdCCP", "CustomerBusinessName", "GrossWeightTotalKg", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "addendas-clientes-configuradas",
        DisplayName = "Configuración de Addendas Corporativas de Clientes",
        StoredProcedureName = "stp_AddendasClientes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CustomerRfc",
        VisibleColumns = new[] { "Id", "CustomerRfc", "CustomerName", "AddendaType", "DefaultVendorCode" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "validaciones-cartas-porte-terceros",
        DisplayName = "Validaciones de Carta Porte de Terceros / Proveedores",
        StoredProcedureName = "stp_ValidacionesCartaPorteTerceros_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProviderBusinessName",
        CodeColumn = "SatUuid",
        VisibleColumns = new[] { "Id", "ProviderBusinessName", "ProviderRfc", "SatUuid", "TotalAmount", "IsApprovedForPayment" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "almacenes-bodegas-activas",
        DisplayName = "Almacenes y Bodegas Operativas Activas",
        StoredProcedureName = "stp_Almacenes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "WarehouseType", "City", "ManagerName", "IsDefault" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "facturas-contrarecibo-pendientes",
        DisplayName = "Facturas de Proveedor Pendientes de Pago",
        StoredProcedureName = "stp_FacturasContraRecibo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "IssuerBusinessName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Series", "Folio", "SatUuid", "IssuerRfc", "Total", "SatStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "ordenes-recoleccion-activas",
        DisplayName = "Órdenes de Recolección Primera Milla Activas",
        StoredProcedureName = "stp_RecoleccionesPedido_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerBusinessName",
        CodeColumn = "PickupFolio",
        VisibleColumns = new[] { "Id", "PickupFolio", "CustomerBusinessName", "CustomerRfc", "OriginAddress", "ScheduledPickupDateUtc", "Status", "TotalPackagesCount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cuentas-telefonia-corporativas",
        DisplayName = "Cuentas Corporativas de Telecomunicaciones",
        StoredProcedureName = "stp_TelefoniaCuenta_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "AccountDescription",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "AccountNumber", "AccountDescription", "CarrierName", "IsParentAccount", "CreditLimitAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "casetas-peaje-activas",
        DisplayName = "Casetas de Peaje y Plazas de Cobro Carreteras",
        StoredProcedureName = "stp_Casetas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "BoothName",
        CodeColumn = "BoothCode",
        VisibleColumns = new[] { "Id", "BoothCode", "BoothName", "HighwaySection", "ConcessionaireName", "State", "RateC5", "RateC9", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "aclaraciones-peaje-activas",
        DisplayName = "Aclaraciones y Reclamaciones de Peaje",
        StoredProcedureName = "stp_AclaracionCasetas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "DisputeReason",
        CodeColumn = "ClaimFolio",
        VisibleColumns = new[] { "Id", "ClaimFolio", "TagNumber", "DisputeReason", "ClaimAmount", "RefundAmount", "ClaimStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "inspecciones-caja-ctpat-activas",
        DisplayName = "Inspecciones de Seguridad Seguridad / 17 Puntos",
        StoredProcedureName = "stp_InspeccionCaja_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "TrailerEconomicNumber",
        CodeColumn = "SecurityInspectionFolio",
        VisibleColumns = new[] { "Id", "SecurityInspectionFolio", "TrailerEconomicNumber", "SecuritySealNumber", "InspectionVerdict", "InspectionDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "reposiciones-cajachica-activas",
        DisplayName = "Paquetes de Reposición Bancaria de Caja Chica",
        StoredProcedureName = "stp_CajaChica_Reposiciones",
        IdColumn = "Id",
        DescriptionColumn = "ReplenishmentFolio",
        CodeColumn = "ReplenishmentFolio",
        VisibleColumns = new[] { "Id", "ReplenishmentFolio", "FundCode", "TotalExpensesCount", "TotalReplenishmentAmount", "Status", "RequestDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "incapacidades-medicas-activas",
        DisplayName = "Incapacidades Médicas IMSS Activas",
        StoredProcedureName = "stp_Incapacidad_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "ImssCertificateFolio",
        VisibleColumns = new[] { "Id", "ImssCertificateFolio", "EmployeeFullName", "NssNumber", "DisabilityType", "DaysAuthorized", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "dotaciones-uniformes-activas",
        DisplayName = "Órdenes de Dotación y Asignación de Uniformes",
        StoredProcedureName = "stp_DotacionesUniformes_Pick",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeNumber", "EmployeeName", "IssuanceDate", "TotalPieces", "TotalValue", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-carta-porte",
        DisplayName = "Comprobantes Carta Porte 3.1",
        StoredProcedureName = "stp_CartaPorte_List",
        IdColumn = "Id",
        DescriptionColumn = "CustomerLegalName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "IdCCP", "CustomerLegalName", "OriginLocationName", "DestinationLocationName", "TotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-ubicaciones-carta-porte",
        DisplayName = "Ubicaciones SAT del Comprobante",
        StoredProcedureName = "stp_CartaPorte_Ubicaciones_List",
        IdColumn = "Id",
        DescriptionColumn = "LocationName",
        CodeColumn = "LocationIdSat",
        VisibleColumns = new[] { "Id", "LocationIdSat", "LocationName", "PostalCode", "State", "City", "RfcRemitenteDestinatario" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["comprobanteId"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-complemento-externo",
        DisplayName = "Complementos Carta Porte Terceros / Externos",
        StoredProcedureName = "stp_ComplementosCartaPorteExternos_List",
        IdColumn = "Id",
        DescriptionColumn = "CustomerLegalName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "PacUuid", "CustomerLegalName", "TotalWeightKg", "TotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-fletes",
        DisplayName = "Facturas Electrónicas de Fletes CFDI 4.0",
        StoredProcedureName = "stp_Facturas_Fletes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "CustomerRfc", "TotalAmount", "Status", "FiscalUuid" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
