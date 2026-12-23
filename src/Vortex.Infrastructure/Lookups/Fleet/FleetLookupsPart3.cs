using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fleet;

public static class FleetLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "inspeccion-cajas-remolques-lookup",
        DisplayName = "Bitácora de Inspección de Cajas y Remolques (NOM-035 / Seguridad)",
        StoredProcedureName = "stp_InspeccionCajas_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "InspectionFolio",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "InspectionFolio", "EquipmentCode", "InspectionType", "InspectorName", "CanDispatch", "Ctpat17PointSecurityPassed" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "detalle-xdia-operador-unidades-lookup",
        DisplayName = "Detalle de Disponibilidad por Día de Operador y Unidades",
        StoredProcedureName = "stp_DetalleXDiaOperadorUnidades_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DriverName",
        CodeColumn = "DriverEmployeeNumber",
        VisibleColumns = new[] { "DriverEmployeeNumber", "DriverName", "TractorEconomicNumber", "TrailerEconomicNumber", "AvailabilityStatus", "DrivingHours" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-anticipos-edit",
        DisplayName = "Modificación y Edición de Detalle de Anticipos",
        StoredProcedureName = "stp_AnticipoBitacoraAsignacionOperadores_Select",
        IdColumn = "ID",
        DescriptionColumn = "Concepto",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "ID", "Folio", "Operador", "AnticipoOperador", "AnticipoAyudante" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-bitacora-asignacion",
        DisplayName = "Anticipos de Asignación de Despacho",
        StoredProcedureName = "stp_AnticipoBitacoraAsignacionOperadores_Select",
        IdColumn = "IdOrdenAsignacion",
        DescriptionColumn = "Operador",
        CodeColumn = "FolioAsignacion",
        VisibleColumns = new[] { "IdOrdenAsignacion", "FolioAsignacion", "Operador", "AnticipoOperador" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-sin-viajes-activos",
        DisplayName = "Unidades y Operadores Sin Viajes Activos",
        StoredProcedureName = "stp_ActualizacionUnidadesSinViaje_v1",
        IdColumn = "idUnidad",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "Patio",
        VisibleColumns = new[] { "idUnidad", "NombreCompleto", "Estatus", "Patio", "FechaAdd" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-accesorios-unidad",
        DisplayName = "Selector de Accesorios Montados en Unidad",
        StoredProcedureName = "stp_AccesoriosUnidades_List",
        IdColumn = "ID",
        DescriptionColumn = "Accesorio",
        CodeColumn = "IdAccesorio",
        VisibleColumns = new[] { "ID", "Unidad", "Accesorio", "NumeroSerie", "FechaLevantamiento", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-accesorios",
        DisplayName = "Selector de Unidades por Kit de Accesorios",
        StoredProcedureName = "stp_UnidadAccesorios_list",
        IdColumn = "IdUnidad",
        DescriptionColumn = "Eco",
        CodeColumn = "Eco",
        VisibleColumns = new[] { "IdUnidad", "Eco", "Placas", "TipoUnidad", "TotalAccesorios", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-accesorios-inspeccion",
        DisplayName = "Selector de Accesorios Normativos de Inspección Físico-Mecánica / Seguridad",
        StoredProcedureName = "stp_AccesoriosInspeccion_Unidades_Select",
        IdColumn = "id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Orden",
        VisibleColumns = new[] { "id", "Orden", "Nombre", "CantidadRequerida", "DoctoEnCarpeta", "EstatusAccesorio" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-id-asignacion-accesorios-herramientas",
        DisplayName = "Selector de Folios de Asignación y Resguardo de Herramientas",
        StoredProcedureName = "Stp_AsignacionAccesoriosHerramientas_Select",
        IdColumn = "Id",
        DescriptionColumn = "Destino",
        CodeColumn = "Id",
        VisibleColumns = new[] { "Id", "Destino", "Tipo", "SubTipo", "Trabajador", "Unidad", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-responsable-asignacion-accesorios-herramientas",
        DisplayName = "Selector de Responsable Custodio de Accesorios",
        StoredProcedureName = "stp_BuscarOperadorAccesorios",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NoEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NoEmpleado", "NombreCompleto", "Puesto", "Departamento", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidad-asignacion-accesorios-herramientas",
        DisplayName = "Selector de Unidad Receptora de Accesorios y Herramientas",
        StoredProcedureName = "stp_UnidadAccesorios_Grid",
        IdColumn = "IdUnidad",
        DescriptionColumn = "Eco",
        CodeColumn = "Eco",
        VisibleColumns = new[] { "IdUnidad", "Eco", "Placas", "TipoUnidad", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-valvulas-neumaticas-remolque",
        DisplayName = "Válvulas Neumáticas, Relay y Moduladores ABS",
        StoredProcedureName = "stp_PickValvulasNeumaticasRemolque_List_v1",
        IdColumn = "id",
        DescriptionColumn = "ValveType",
        CodeColumn = "ValveCode",
        VisibleColumns = new[] { "id", "ValveCode", "ValveType", "Manufacturer", "PartNumber", "Status", "OperatingPressurePsi" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-suspension-neumatica-remolque",
        DisplayName = "Calibraciones de Suspensión y Altura de Manejo",
        StoredProcedureName = "stp_PickSuspensionNeumaticaRemolque_List_v1",
        IdColumn = "id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "TrailerNumber", "SuspensionType", "RideHeightActualMm", "AirBagCondition", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tambores-balatas-remolque",
        DisplayName = "Tambores y Balatas de Servicio Pesado para Remolque",
        StoredProcedureName = "stp_PickTamboresBalatasRemolque_List_v1",
        IdColumn = "id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "TrailerNumber",
        VisibleColumns = new[] { "id", "TrailerNumber", "LiningThicknessMmAxle1", "LiningThicknessMmAxle2", "DrumDiameterMmAxle1", "DrumDiameterMmAxle2" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntar-documentos-unidades",
        DisplayName = "Expediente Digital de Unidades y Remolques",
        StoredProcedureName = "stp_PickAdjuntarDocumentosUnidades_List_v1",
        IdColumn = "id",
        DescriptionColumn = "DocumentTypeName",
        CodeColumn = "EntityId",
        VisibleColumns = new[] { "id", "EntityId", "DocumentTypeName", "PolicyNumber", "CoverageType", "ExpirationDate", "ValidationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-intercambio",
        DisplayName = "Tractores Autorizados para Intercambio (PickUnidadesParaIntercambio)",
        StoredProcedureName = "stp_UnidadesIntercambio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "UnitEconomicNumber",
        CodeColumn = "PlateNumber",
        VisibleColumns = new[] { "Id", "UnitEconomicNumber", "PlateNumber", "VinNumber", "HasCtpatCertification", "HasFastApprovedPermit" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-extranjeras",
        DisplayName = "Remolques y Chasises Extranjeros (pickUnidadesExtranjeras)",
        StoredProcedureName = "stp_UnidadesExtranjeras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "PlateNumber",
        VisibleColumns = new[] { "Id", "TrailerNumber", "PlateNumber", "PlateState", "TrailerType", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-activo-unidad",
        DisplayName = "Tipo de Activo de Unidad Vehicular",
        StoredProcedureName = "stp_Unidades_TipoActivo_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "AssetTypeCode",
        VisibleColumns = new[] { "Id", "AssetTypeCode", "Name", "AnnualDepreciationPercentage", "UsefulLifeMonths", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-descarga-ecm",
        DisplayName = "Unidades Candidatas para Extracción ECM",
        StoredProcedureName = "stp_UnidadesDescargaECM_Lista_v1",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Brand", "Model", "EngineBrand", "LicensePlates", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-modem-gps",
        DisplayName = "Hardware Módem GPS, IMEI y SIM Cards",
        StoredProcedureName = "stp_ModemGPS_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SerialNumber",
        CodeColumn = "Imei",
        VisibleColumns = new[] { "Id", "SerialNumber", "Imei", "SimCardIccid", "ProviderName", "DeviceType", "Carrier", "HardwareStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-gps-externo",
        DisplayName = "Unidades con Dispositivos GPS Externos",
        StoredProcedureName = "stp_UnidadesGpsExterno_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "Imei",
        VisibleColumns = new[] { "Id", "EconomicNumber", "ProviderName", "DeviceType", "SerialNumber", "Imei", "HardwareStatus" },
        RequiresCompanyId = true
        });

    }
}
