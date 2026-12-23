using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart19
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-workshop-task-masters",
        DisplayName = "Catálogo Maestro de Tareas de Taller y Maquinaria",
        StoredProcedureName = "stp_WorkshopTaskMasters_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "TaskCode",
        VisibleColumns = new[] { "Id", "TaskCode", "Name", "TargetEquipmentType", "StandardHours", "EstimatedLaborCostMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-workshop-tools",
        DisplayName = "Inventario de Herramientas y Equipos Especializados",
        StoredProcedureName = "stp_WorkshopTools_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ToolCode",
        VisibleColumns = new[] { "Id", "ToolCode", "Name", "Brand", "ToolType", "Status", "CurrentLocationOrBay" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-yard-containers",
        DisplayName = "Contenedores Intermodales en Patio e Inspección",
        StoredProcedureName = "stp_YardContainers_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ShippingLineOwner",
        CodeColumn = "ContainerNumber",
        VisibleColumns = new[] { "Id", "ContainerNumber", "ContainerType", "ShippingLineOwner", "EntryCondition", "Status", "YardBayLocation" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-service-request-tickets",
        DisplayName = "Solicitudes de Servicio Técnico y Auxilio Mecánico",
        StoredProcedureName = "stp_ServiceRequestTickets_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FailureDescription",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EquipmentEconomicNumber", "ServiceCategory", "Priority", "Status", "ReportedBy" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-assembly-bundles",
        DisplayName = "Paquetes y Ensambles de Armado Mecánico",
        StoredProcedureName = "stp_AssemblyBundles_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "BundleCode",
        VisibleColumns = new[] { "Id", "BundleCode", "Name", "ComponentType", "TotalCostMxn", "PiecesCount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-annual-tax-adjustments",
        DisplayName = "Ajuste Anual de ISR (Art. 97 LISR)",
        StoredProcedureName = "stp_AnnualTaxAdjustmentRecords_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "AdjustmentFolio",
        VisibleColumns = new[] { "Id", "AdjustmentFolio", "FiscalYear", "EmployeeNumber", "Rfc", "CalculatedAnnualIsrMxn", "BalanceInFavorMxn", "BalancePayableMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-generic-layouts",
        DisplayName = "Catálogo de Layouts Genéricos de Intercambio",
        StoredProcedureName = "stp_GenericLayoutMasters_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "LayoutCode",
        VisibleColumns = new[] { "Id", "LayoutCode", "Name", "Category", "TargetEntity", "FileFormat", "TotalFieldsConfigured", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-fiscal-voucher-concepts",
        DisplayName = "Conceptos de Comprobante Fiscal SAT",
        StoredProcedureName = "stp_FiscalVoucherConcepts_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "SatClaveProdServ", "SatClaveUnidad", "Name", "DefaultUnitPriceMxn", "DefaultVatRate", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-fiscal-taxes",
        DisplayName = "Catálogo de Impuestos y Tasas Fiscales",
        StoredProcedureName = "stp_FiscalTaxMasters_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "TaxCode",
        VisibleColumns = new[] { "Id", "TaxCode", "Name", "TaxType", "SatTaxCode", "RatePercentage", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-automotive-dealers",
        DisplayName = "Red de Distribuidores Automotrices y Concesionarios",
        StoredProcedureName = "stp_AutomotiveDealers_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "DealerCode",
        VisibleColumns = new[] { "Id", "DealerCode", "Name", "CommercialBrand", "State", "City", "PostalCode", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-dealer-associated-clients",
        DisplayName = "Clientes Beneficiarios Asociados al Distribuidor",
        StoredProcedureName = "stp_DealerClientRelationships_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "ClientRfc",
        VisibleColumns = new[] { "Id", "DealerId", "ClientBeneficiaryId", "ClientName", "ClientRfc", "RelationshipType", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-dealer-transit-units",
        DisplayName = "Unidades y Vehículos en Tránsito a Concesionario",
        StoredProcedureName = "stp_DealerTransitUnits_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OrderFolio",
        CodeColumn = "VehiclePlate",
        VisibleColumns = new[] { "Id", "DealerId", "AssignmentOrderId", "OrderFolio", "VehiclePlate", "VinNumber", "FreightStatus", "EstimatedArrivalUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-freight-order-pricings",
        DisplayName = "Importes y Liquidaciones de Flete por Pedido",
        StoredProcedureName = "stp_FreightOrderPricings_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OrderFolio",
        CodeColumn = "Currency",
        VisibleColumns = new[] { "Id", "OrderId", "OrderFolio", "SubtotalMxn", "VatMxn", "RetentionVatMxn", "TotalMxn", "PricingStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-histories",
        DisplayName = "Bitácora y Modificaciones de Importes de Pedido",
        StoredProcedureName = "stp_FreightOrderPricingHistories_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ModificationJustification",
        CodeColumn = "AuthorizedBy",
        VisibleColumns = new[] { "Id", "FreightOrderPricingId", "PreviousSubtotalMxn", "NewSubtotalMxn", "PreviousTotalMxn", "NewTotalMxn", "AuthorizedBy", "ModificationJustification", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-commercial-agreements",
        DisplayName = "Convenios Comerciales y Tarifas Pactadas",
        StoredProcedureName = "stp_CommercialAgreementPricings_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "ClientBeneficiaryId", "ClientName", "AgreedBaseRateMxn", "AgreedDieselSurchargePercentage", "EffectiveStartDateUtc", "EffectiveEndDateUtc", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-direct-payment-agreements",
        DisplayName = "Convenios de Pago Directo y Líneas de Crédito",
        StoredProcedureName = "stp_DirectPaymentAgreements_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PayorEntityName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "PayorEntityName", "AuthorizedCreditLimitMxn", "CurrentBalanceMxn", "PaymentTermDays", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-logistics-projects",
        DisplayName = "Catálogo Maestro de Proyectos y Cuentas Clave",
        StoredProcedureName = "stp_LogisticsProjects_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ProjectCode",
        VisibleColumns = new[] { "Id", "ProjectCode", "Name", "ClientName", "ProjectCategory", "Status", "TotalBudgetMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribution-placements",
        DisplayName = "Colocaciones y Despachos de Distribución",
        StoredProcedureName = "stp_DistributionPlacementOrders_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OrderFolio",
        CodeColumn = "VehiclePlate",
        VisibleColumns = new[] { "Id", "DealerId", "OrderId", "OrderFolio", "PlacementDateUtc", "VehiclePlate", "DriverFullName", "PlacementStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-purchase-order-authorizations",
        DisplayName = "Autorizaciones de Órdenes de Compra",
        StoredProcedureName = "stp_PurchaseOrderAuthorizations_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PurchaseOrderFolio",
        CodeColumn = "SupplierName",
        VisibleColumns = new[] { "Id", "PurchaseOrderId", "PurchaseOrderFolio", "SupplierName", "TotalAmountMxn", "AuthorizationStatus", "RequiresTieredAuthorization", "OperationalBaseCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-purchase-order-line-items",
        DisplayName = "Partidas de Órdenes de Compra",
        StoredProcedureName = "stp_PurchaseOrderLineItems_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "PurchaseOrderId", "LineItemNumber", "ProductCode", "Description", "Quantity", "UnitPriceMxn", "TotalMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-invoice-purchase-order-links",
        DisplayName = "Vinculaciones Factura - Orden de Compra",
        StoredProcedureName = "stp_InvoicePurchaseOrderLinks_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SupplierInvoiceFolio",
        CodeColumn = "PurchaseOrderFolio",
        VisibleColumns = new[] { "Id", "SupplierInvoiceFolio", "FiscalUuid", "PurchaseOrderFolio", "LinkedAmountMxn", "InvoiceTotalMxn", "PendingBalanceMxn", "LinkStatus" },
        RequiresCompanyId = true
        });

    }
}
