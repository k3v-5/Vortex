using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reclamos-garantias-grid",
        Title = "Reclamos y Dictámenes de Garantía con Fabricantes OEM",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ClaimFolio", "Folio Reclamo", "string", null, true, "center"),
        new BrowserColumnDto("PolicyFolio", "Póliza", "string", null, true, "center"),
        new BrowserColumnDto("DealerCode", "Agencia", "string", null, true, "center"),
        new BrowserColumnDto("VehicleVin", "VIN", "string", null, true, "center"),
        new BrowserColumnDto("UnitNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("FailureDateUtc", "Fecha Falla", "date", null, true, "center"),
        new BrowserColumnDto("ClaimedAmount", "Monto Reclamado", "currency", null, true, "right"),
        new BrowserColumnDto("ApprovedAmount", "Monto Aprobado", "currency", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, VIN o Unidad", "text")
        }
        },
        storedProcedure: "stp_Garantias_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "distribuidores-concesionarios-grid",
        Title = "Directorio de Distribuidores y Red de Agencias Autorizadas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DealerCode", "Código Agencia", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("TradeName", "Nombre Comercial", "string", null, true, "left"),
        new BrowserColumnDto("OemBrand", "Marca OEM", "string", null, true, "center"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("Phone", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("ContactPerson", "Contacto", "string", null, true, "left"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Ciudad", "text")
        }
        },
        storedProcedure: "stp_Distribuidores_ListAll"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "marcas-equipos-grid",
        Title = "Catálogo Maestro de Marcas de Equipo y Repuestos Homologados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Marca", "string", null, true, "left"),
        new BrowserColumnDto("ManufacturerName", "Fabricante OEM", "string", null, true, "left"),
        new BrowserColumnDto("Segment", "Segmento", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("IsOemApproved", "Aprobada OEM", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Fabricante", "text")
        }
        },
        storedProcedure: "stp_Marcas_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "series-equipos-grid",
        Title = "Series de Producción y Numeración de Chasises/Equipos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SeriesCode", "Código Serie", "string", null, true, "center"),
        new BrowserColumnDto("ModelCommercialName", "Modelo Vehicular", "string", null, true, "left"),
        new BrowserColumnDto("ProductionYear", "Año Producción", "number", null, true, "center"),
        new BrowserColumnDto("ChassisPrefix", "Prefijo WMI/Chasis", "string", null, true, "center"),
        new BrowserColumnDto("PowertrainConfiguration", "Configuración Tren Motriz", "string", null, true, "left"),
        new BrowserColumnDto("ListPriceMxn", "Precio Lista MXN", "currency", null, true, "right"),
        new BrowserColumnDto("BaseWarrantyMonths", "Garantía (Meses)", "number", null, true, "right"),
        new BrowserColumnDto("BaseWarrantyKm", "Garantía (Km)", "number", null, true, "right"),
        new BrowserColumnDto("EmissionStandard", "Norma Emisión", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Modelo o Prefijo", "text")
        }
        },
        storedProcedure: "stp_Series_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "municipios-demarcaciones-grid",
        Title = "Catálogo de Municipios y Demarcaciones INEGI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SatMunicipalityCode", "Clave SAT (3 Díg)", "string", null, true, "center"),
        new BrowserColumnDto("StateProvinceCode", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre del Municipio", "string", null, true, "left"),
        new BrowserColumnDto("InegiCode", "Clave INEGI", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Clave SAT o Nombre", "text")
        }
        },
        storedProcedure: "stp_Municipios_SelectFiltros"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "codigos-postales-colonias-grid",
        Title = "Códigos Postales y Colonias Homologadas SEPOMEX",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("PostalCode", "Código Postal", "string", null, true, "center"),
        new BrowserColumnDto("SettlementName", "Colonia / Asentamiento", "string", null, true, "left"),
        new BrowserColumnDto("SettlementType", "Tipo Asentamiento", "string", null, true, "center"),
        new BrowserColumnDto("ZoneType", "Zona", "string", null, true, "center"),
        new BrowserColumnDto("StateProvinceCode", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("SatColoniaCode", "Clave SAT Colonia", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código Postal o Colonia", "text")
        }
        },
        storedProcedure: "stp_ObtenerColoniasPorCP"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tipos-suelo-rodamiento-grid",
        Title = "Clasificación de Tipos de Suelo y Superficie de Rodamiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción del Suelo", "string", null, true, "left"),
        new BrowserColumnDto("TerrainCategory", "Categoría Terreno", "string", null, true, "center"),
        new BrowserColumnDto("RollingResistanceFactor", "Factor Resistencia", "number", null, true, "right"),
        new BrowserColumnDto("TireWearImpactFactor", "Impacto Desgaste Llantas", "number", null, true, "right"),
        new BrowserColumnDto("RequiresAllTerrainTractor", "Requiere Tractor 6x4", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Descripción", "text")
        }
        },
        storedProcedure: "Stp_TipoSuelo_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "accesorios-computo-grid",
        Title = "Catálogo de Periféricos, Monitores y Accesorios de TI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AccessoryType", "Tipo Accesorio", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("CommercialValue", "Valor Comercial", "currency", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Tipo, Marca o Serie", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_EquipoComputoAccesorios_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tipos-equipo-computo-grid",
        Title = "Categorías y Tipos de Equipamiento Informático",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("StandardUsefulLifeMonths", "Vida Útil (Meses)", "number", null, true, "right"),
        new BrowserColumnDto("IsPortable", "Es Portátil", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Descripción", "text")
        }
        },
        storedProcedure: "stp_TipoDeEquipoComputo_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "horas-extras-autoriza-grid",
        Title = "Bandeja de Autorización y Cómputo de Horas Extras",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Emp", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("ShiftDate", "Fecha Turno", "date", null, true, "center"),
        new BrowserColumnDto("HoursRequested", "Horas", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("OvertimeType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("HourlyRateMxn", "Cuota/Hr", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountMxn", "Importe Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ApprovalStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Reason", "Motivo", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Nombre o Folio", "text"),
        new BrowserFilterDto("estatus", "Estatus (PENDING, APPROVED, REJECTED)", "text")
        }
        },
        storedProcedure: "stp_HorasExtraAutoriza_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "home-office-autoriza-grid",
        Title = "Bandeja de Aprobación de Teletrabajo y Home Office",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Emp", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("WorkDate", "Fecha Teletrabajo", "date", null, true, "center"),
        new BrowserColumnDto("ApprovalStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("IpAddress", "Dirección IP / VPN", "string", null, true, "center"),
        new BrowserColumnDto("HasSignedAgreement", "Convenio Firmado", "boolean", null, true, "center"),
        new BrowserColumnDto("Reason", "Justificación", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Nombre o Folio", "text")
        }
        },
        storedProcedure: "stp_HomeOfficeAutoriza_Browse_v1"
        );
    }
}
