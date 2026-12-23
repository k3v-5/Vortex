using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "configuraciones-sct-nom012",
        DisplayName = "Configuraciones Vehiculares Autorizadas SICT (NOM-012)",
        StoredProcedureName = "getConfiguracionSCT_v2",
        IdColumn = "nomenclatura",
        DescriptionColumn = "descripcion",
        CodeColumn = "nomenclatura",
        VisibleColumns = new[] { "nomenclatura", "descripcion", "numEjes" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tipos-permiso-sct",
        DisplayName = "Tipos de Permiso de Autotransporte Federal SICT",
        StoredProcedureName = "stp_TipoPermisoSCT_Pick_v1",
        IdColumn = "Clave",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveTransporte",
        VisibleColumns = new[] { "Clave", "Descripcion", "ClaveTransporte", "Estatus" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tags-telepeaje-activos",
        DisplayName = "Tags de Telepeaje Vehicular Activos (IAVE/PASE/TeleVía)",
        StoredProcedureName = "stp_TagsTelepeaje_Pick_v1",
        IdColumn = "TagSerialNumber",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "Provider",
        VisibleColumns = new[] { "TagSerialNumber", "EconomicNumber", "Provider", "Modality", "Balance", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "planes-preventivos-catalogo",
        DisplayName = "Planes de Mantenimiento Predictivo y Preventivo",
        StoredProcedureName = "stp_PlanesPreventivos_Pick_v1",
        IdColumn = "PlanCode",
        DescriptionColumn = "PlanName",
        CodeColumn = "ServiceType",
        VisibleColumns = new[] { "PlanCode", "PlanName", "VehicleModelFamily", "ServiceType", "IntervalKm", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "sensores-tpms-activos",
        DisplayName = "Sensores Inalámbricos TPMS de Presión y Temperatura",
        StoredProcedureName = "stp_SensoresTpms_Pick_v1",
        IdColumn = "SensorMacAddress",
        DescriptionColumn = "UnitEconomicNumber",
        CodeColumn = "PositionCode",
        VisibleColumns = new[] { "SensorMacAddress", "UnitEconomicNumber", "PositionCode", "PressurePsi", "TemperatureCelsius", "AlertStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "termografos-activos",
        DisplayName = "Termógrafos y Unidades Reefer Disponibles",
        StoredProcedureName = "stp_TermografosReefer_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "EquipmentCode", "Brand", "Model", "AssignedTrailerEconomicNumber", "OperationalStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "certificados-preenfriado-vigentes",
        DisplayName = "Certificados de Pre-enfriado de Patio Aprobados",
        StoredProcedureName = "stp_CertificadosPreenfriado_Pick_v1",
        IdColumn = "CertificateFolio",
        DescriptionColumn = "TrailerEconomicNumber",
        CodeColumn = "CertificateFolio",
        VisibleColumns = new[] { "CertificateFolio", "TrailerEconomicNumber", "ReeferEquipmentCode", "FinalPreCoolTemperatureCelsius", "IsInspectionApproved" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "siniestros-viales-activos",
        DisplayName = "Siniestros y Accidentes Viales Reportados",
        StoredProcedureName = "stp_SiniestrosViales_Pick_v1",
        IdColumn = "InsuranceReportNumber",
        DescriptionColumn = "OperatorName",
        CodeColumn = "UnitEconomicNumber",
        VisibleColumns = new[] { "InsuranceReportNumber", "UnitEconomicNumber", "OperatorName", "SiniestroType", "IncidentDateUtc", "LegalProcessStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "reclamaciones-carga-pendientes",
        DisplayName = "Reclamaciones de Daño a Mercancía y Averías en Trámite",
        StoredProcedureName = "stp_ReclamacionesCarga_Pick_v1",
        IdColumn = "ClaimFolio",
        DescriptionColumn = "CustomerBusinessName",
        CodeColumn = "GoodsDescription",
        VisibleColumns = new[] { "ClaimFolio", "CustomerBusinessName", "GoodsDescription", "ClaimedDamageAmount", "ClaimStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-indemnizacion-seguro",
        DisplayName = "Conceptos de Pago e Indemnización de Aseguradora",
        StoredProcedureName = "stp_ConceptosIndemnizacion_Pick_v1",
        IdColumn = "ConceptCode",
        DescriptionColumn = "Description",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "ConceptCode", "Description", "TaxTreatment" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "movimientos-transfer-activos",
        DisplayName = "Movimientos de Transfer Drayage Activos",
        StoredProcedureName = "stp_MovimientoTransfer_Pick_v1",
        IdColumn = "Folio",
        DescriptionColumn = "CustomerName",
        CodeColumn = "TrailerEconomicNumber",
        VisibleColumns = new[] { "Folio", "TransferType", "TrailerEconomicNumber", "CustomerName", "CustomsPort", "TripStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pedimentos-aduanales-cruce",
        DisplayName = "Pedimentos Aduanales y Despacho SAT / CBP",
        StoredProcedureName = "stp_PedimentosAduanales_Pick_v1",
        IdColumn = "PedimentoNumber",
        DescriptionColumn = "ImporterExporterName",
        CodeColumn = "CustomsKey",
        VisibleColumns = new[] { "PedimentoNumber", "CustomsKey", "CustomsPortCode", "ImporterExporterName", "CommercialValueUsd", "ValidationStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "invoices-pedimentos-sat-cbp",
        DisplayName = "Invoices Comerciales y Pedimentos Vinculados",
        StoredProcedureName = "stp_InvoicesPedimentosSatCbp_Pick_v1",
        IdColumn = "CommercialInvoiceNumber",
        DescriptionColumn = "ImporterExporterName",
        CodeColumn = "PedimentoNumber",
        VisibleColumns = new[] { "CommercialInvoiceNumber", "PedimentoNumber", "CommercialValueUsd", "ExchangeRate" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "transportistas-permisionarios",
        DisplayName = "Directorio de Transportistas Permisionarios / Hombres-Camión",
        StoredProcedureName = "stp_Propietario_List_V3",
        IdColumn = "Id",
        DescriptionColumn = "BusinessName",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "BusinessName", "TaxIdRfc", "CarrierType", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "mercancias-peligrosas-nom002",
        DisplayName = "Catálogo SAT / NOM-002 Materiales Peligrosos",
        StoredProcedureName = "stp_MaterialesPeligrososNOM002_Pick_v1",
        IdColumn = "HazardousMaterialKey",
        DescriptionColumn = "Description",
        CodeColumn = "HazardousMaterialKey",
        VisibleColumns = new[] { "HazardousMaterialKey", "Description", "PackagingTypeKey", "HazardClass" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "paquetes-guias-recoleccion",
        DisplayName = "Guías de Paquetería y Bultos Recolectados",
        StoredProcedureName = "stp_PaquetesGuiasRecoleccion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProductDescription",
        CodeColumn = "WaybillTrackingCode",
        VisibleColumns = new[] { "Id", "WaybillTrackingCode", "ProductDescription", "PackagingTypeCode", "GrossWeightKg", "VolumetricWeightKg", "BillableWeightKg", "IsScannedAtPickup" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
