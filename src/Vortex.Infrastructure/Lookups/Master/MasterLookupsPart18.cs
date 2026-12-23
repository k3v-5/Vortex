using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart18
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-marcas-equipos",
        DisplayName = "Catálogo Maestro de Marcas de Equipo y Repuestos Homologados",
        StoredProcedureName = "stp_Marcas_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Segment", "ManufacturerName", "IsOemApproved" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-familias-productos",
        DisplayName = "Familias de Refacciones, Partes e Insumos de Taller",
        StoredProcedureName = "stp_Familias_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "ClassificationGroup", "AccountingAccountCode", "RequiresBatchOrSerialNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-series-equipos-chasis",
        DisplayName = "Series de Producción y Numeración de Chasises/Equipos",
        StoredProcedureName = "stp_Series_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "SeriesCode",
        CodeColumn = "SeriesCode",
        VisibleColumns = new[] { "Id", "SeriesCode", "ModelCommercialName", "ProductionYear", "ChassisPrefix", "PowertrainConfiguration", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-carga-transporte",
        DisplayName = "Clasificación de Tipos de Carga para Despacho de Flete",
        StoredProcedureName = "stp_TipoCarga_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "SatClaveProdServDefault", "RequiresHazmatEndorsement", "RequiresTemperatureControl" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-paises-sat",
        DisplayName = "Catálogo Maestro de Países SAT / ISO 3166-1",
        StoredProcedureName = "stp_Paises_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Iso2Code", "Name", "Continent", "PhonePrefix", "CurrencyCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estados-sat",
        DisplayName = "Entidades Federativas y Provincias SAT (c_Estado)",
        StoredProcedureName = "stp_Estados_SelectFiltros",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "SatStateCode",
        VisibleColumns = new[] { "Id", "CountryCode", "SatStateCode", "Name", "NissanCode", "CapitalCity" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-municipios-sat",
        DisplayName = "Catálogo de Municipios y Demarcaciones (c_Municipio / INEGI)",
        StoredProcedureName = "stp_Municipios_SelectFiltros",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "SatMunicipalityCode",
        VisibleColumns = new[] { "Id", "StateProvinceCode", "SatMunicipalityCode", "InegiCode", "Name" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-codigos-postales-sat",
        DisplayName = "Códigos Postales y Colonias Homologadas SEPOMEX (c_CodigoPostal)",
        StoredProcedureName = "stp_ObtenerColoniasPorCP",
        IdColumn = "Id",
        DescriptionColumn = "SettlementName",
        CodeColumn = "PostalCode",
        VisibleColumns = new[] { "Id", "PostalCode", "SettlementName", "SettlementType", "ZoneType", "SatColoniaCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-corredores-logisticos",
        DisplayName = "Corredores Logísticos Carreteros de Carga y Cruces Fronterizos",
        StoredProcedureName = "stp_Corredor_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "OriginHub", "DestinationHub", "HighwayClassification", "DistanceKm", "EstimatedTollCostMxn", "MaxSpeedKmh" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-direcciones-georreferenciadas",
        DisplayName = "Direcciones Georreferenciadas de Clientes, Patios y Terminales",
        StoredProcedureName = "stp_Localidades_List",
        IdColumn = "Id",
        DescriptionColumn = "Street",
        CodeColumn = "PostalCode",
        VisibleColumns = new[] { "Id", "TargetEntity", "Street", "ExteriorNumber", "PostalCode", "SettlementName", "MunicipalityName", "StateProvinceName", "Latitude", "Longitude" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-equipo-computo",
        DisplayName = "Inventario de Equipos de Cómputo, Laptops y Servidores",
        StoredProcedureName = "stp_EquipoComputo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Model",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "SerialNumber", "Hostname", "Brand", "Model", "Processor", "RamGb", "Status", "CommercialValue" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-equipo-computo-accesorios",
        DisplayName = "Catálogo de Periféricos, Monitores y Accesorios de Cómputo",
        StoredProcedureName = "stp_EquipoComputoAccesorios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Model",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "AccessoryType", "Brand", "Model", "SerialNumber", "Status", "CommercialValue" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-equipo-computo",
        DisplayName = "Categorías y Tipos de Equipamiento Informático",
        StoredProcedureName = "stp_TipoDeEquipoComputo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "StandardUsefulLifeMonths", "IsPortable", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-boveda-archivos-digitales",
        DisplayName = "Bóveda Digital y Repositorio de Archivos Metadata",
        StoredProcedureName = "stp_CargaDeArchivosMetadata_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OriginalFileName",
        CodeColumn = "Sha256Checksum",
        VisibleColumns = new[] { "Id", "OriginalFileName", "MimeType", "FileSizeBytes", "PurposeCategory", "UploadedBy", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-salario-minimo-vigente",
        DisplayName = "Tabulador de Salarios Mínimos y UMA/UMI",
        StoredProcedureName = "stp_SalarioMinimo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "GeneralMinimumWageMxn",
        CodeColumn = "EffectiveDate",
        VisibleColumns = new[] { "Id", "EffectiveDate", "GeneralMinimumWageMxn", "NorthernBorderMinimumWageMxn", "DailyUmaMxn", "DailyUmiMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-causas-bajas-laborales",
        DisplayName = "Catálogo de Motivos y Causas de Baja Laboral",
        StoredProcedureName = "stp_CausasBajas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "SeveranceCategory", "RequiresBoardApproval" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitudes-baja",
        DisplayName = "Solicitudes de Baja y Desvinculación de Colaboradores",
        StoredProcedureName = "stp_SolicitudBaja_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeFullName", "SeveranceCategory", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-horas-extras-pendientes",
        DisplayName = "Solicitudes de Tiempo Extra Pendientes",
        StoredProcedureName = "stp_HorasExtrasPendientes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Reason",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeFullName", "Department", "ShiftDate", "HoursRequested", "TotalAmountMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-checklist-templates",
        DisplayName = "Plantillas y Diseños de Checklist de Inspección",
        StoredProcedureName = "stp_ChecklistTemplates_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Title", "EquipmentType", "Category", "EstimatedDurationMinutes" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-checklist-executions",
        DisplayName = "Ejecuciones y Dictámenes de Inspección de Equipos",
        StoredProcedureName = "stp_ChecklistExecutions_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "GeneralNotes",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EquipmentEconomicNumber", "InspectorName", "Status", "ScorePercentage", "TotalDefectsFound" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-action-plans",
        DisplayName = "Planes de Acción Correctiva de Mantenimiento",
        StoredProcedureName = "stp_ActionPlans_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CorrectiveAction",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EquipmentEconomicNumber", "Severity", "AssignedToTechnician", "Status" },
        RequiresCompanyId = true
        });

    }
}
