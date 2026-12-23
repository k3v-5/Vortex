using System;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Parity;

public static partial class Wave06PickParityLookups
{
    private static void RegisterPart6(Action<LookupDefinition> register)
    {
        Reg(register, "picktipomovimientoviaje", "tipomovimientoviaje", "usp_Fleet_AssignmentOrders_Pick", "Id", "Folio", "Status", true, "Id", "Folio", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktipooperacionbeneficiairo", "tipooperacionbeneficiairo", "usp_Master_StatusCatalog_Pick", "Id", "Code", "DisplayName", true, "Id", "Code", "DisplayName", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktipoordenmtto", "tipoordenmtto", "usp_Workshop_WorkOrders_Pick", "Id", "Folio", "UnitEconomicNumber", true, "Id", "Folio", "UnitEconomicNumber", "Status", "CreatedAtUtc");
        Reg(register, "picktipopermisosct", "tipopermisosct", "usp_NormativeCompliance_SctRegulatoryPermits_Pick", "Id", "EconomicNumber", "PermitType", true, "Id", "EconomicNumber", "PermitType", "Status", "CreatedAtUtc");
        Reg(register, "picktipoprestamos", "tipoprestamos", "usp_Payroll_EmployeeLoans_Pick", "Id", "Folio", "Status", true, "Id", "Folio", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktipoproveedor", "tipoproveedor", "usp_VendorContraReceipt_DisbursementPaymentBeneficiaries_Pick", "Id", "Rfc", "BusinessName", true, "Id", "Rfc", "BusinessName", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktiporelacion", "tiporelacion", "usp_Master_StatusCatalog_Pick", "Id", "Code", "DisplayName", true, "Id", "Code", "DisplayName", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktiposactivos", "tiposactivos", "usp_Assets_FixedAssets_Pick", "Id", "AssetCode", "Description", true, "Id", "AssetCode", "Description", "Status", "CreatedAtUtc");
        Reg(register, "picktiposdepago", "tiposdepago", "usp_Treasury_BankAccounts_Pick", "Id", "AccountNumber", "BankName", true, "Id", "AccountNumber", "BankName", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktiposevidenciaproveedor", "tiposevidenciaproveedor", "usp_VendorContraReceipt_DisbursementPaymentBeneficiaries_Pick", "Id", "Rfc", "BusinessName", true, "Id", "Rfc", "BusinessName", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktiposservicios", "tiposservicios", "usp_Commercial_CommercialAgreements_Pick", "Id", "AgreementFolio", "CustomerName", true, "Id", "AgreementFolio", "CustomerName", "Status", "CreatedAtUtc");
        Reg(register, "picktiposvehiculos", "tiposvehiculos", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "picktrabajador_depositoreembolso", "trabajador_depositoreembolso", "usp_Payroll_Employees_Pick", "Id", "EmployeeNumber", "FullName", true, "Id", "EmployeeNumber", "FullName", "Status", "CreatedAtUtc");
        Reg(register, "picktrabajadordetalleaccesoportal", "trabajadordetalleaccesoportal", "usp_Payroll_Employees_Pick", "Id", "EmployeeNumber", "FullName", true, "Id", "EmployeeNumber", "FullName", "Status", "CreatedAtUtc");
        Reg(register, "picktrabajadoresvalediesel", "trabajadoresvalediesel", "usp_Fuel_FuelVouchers_Pick", "Id", "VoucherFolio", "RouteName", true, "Id", "VoucherFolio", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "picktrabajadorsabc", "trabajadorsabc", "usp_Payroll_Employees_Pick", "Id", "EmployeeNumber", "FullName", true, "Id", "EmployeeNumber", "FullName", "Status", "CreatedAtUtc");
        Reg(register, "picktramos", "tramos", "usp_Fleet_RouteLegs_Pick", "Id", "LegCode", "LegName", true, "Id", "LegCode", "LegName", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktramosbeneficiario", "tramosbeneficiario", "usp_VendorContraReceipt_DisbursementPaymentBeneficiaries_Pick", "Id", "Rfc", "BusinessName", true, "Id", "Rfc", "BusinessName", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktramosporviaje", "tramosporviaje", "usp_Fleet_AssignmentOrders_Pick", "Id", "Folio", "Status", true, "Id", "Folio", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "picktransportistas", "transportistas", "usp_EmployeeTraining_TrainingCourses_Pick", "Id", "CourseCode", "Description", true, "Id", "CourseCode", "Description", "Status", "CreatedAtUtc");
        Reg(register, "picktraspasoalmacenurea", "traspasoalmacenurea", "usp_Warehouse_InterWarehouseTransferConfirmationRecords_Pick", "Id", "Id", "Status", true, "Id", "Status", "CreatedAtUtc", "CompanyId", "TransferFolio");
        Reg(register, "picktraspasoscuentasbanco", "traspasoscuentasbanco", "usp_Accounting_GeneralLedgerAccounts_Pick", "Id", "AccountCode", "Id", true, "Id", "AccountCode", "CreatedAtUtc", "CompanyId", "AccountName");
        Reg(register, "picktraspasosentrealmacen", "traspasosentrealmacen", "usp_Warehouse_InterWarehouseTransferConfirmationRecords_Pick", "Id", "Id", "Status", true, "Id", "Status", "CreatedAtUtc", "CompanyId", "TransferFolio");
        Reg(register, "pickunidadaccesorios", "unidadaccesorios", "usp_EmployeeToolEquipment_VehicleAccessoryAuditRecords_Pick", "Id", "UnitEco", "Id", true, "Id", "UnitEco", "CreatedAtUtc", "CompanyId", "UnitId");
        Reg(register, "pickunidadasignacionaccesoriosherramientas", "unidadasignacionaccesoriosherramientas", "usp_EmployeeToolEquipment_ToolEquipmentItems_Pick", "Id", "ItemCode", "Name", true, "Id", "ItemCode", "Name", "Status", "CreatedAtUtc");
        Reg(register, "pickunidadcargadiesel", "unidadcargadiesel", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidades", "unidades", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesaccesorios", "unidadesaccesorios", "usp_EmployeeToolEquipment_VehicleAccessoryAuditRecords_Pick", "Id", "UnitEco", "Id", true, "Id", "UnitEco", "CreatedAtUtc", "CompanyId", "UnitId");
        Reg(register, "pickunidadesbytipo", "unidadesbytipo", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadescontenedores", "unidadescontenedores", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesdescargaecm", "unidadesdescargaecm", "usp_PredictiveMaintenance_EcmTelematicsIngestions_Pick", "Id", "UnitEconomicNumber", "UnitEconomicNumber", true, "Id", "UnitEconomicNumber", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickunidadesenpatio", "unidadesenpatio", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesexpress", "unidadesexpress", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesextranjeras", "unidadesextranjeras", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesgastos", "unidadesgastos", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesgps", "unidadesgps", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesgpsexterno", "unidadesgpsexterno", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesllantas", "unidadesllantas", "usp_AdvancedTireRfid_TireDamageTypeCatalogs_Pick", "Id", "Id", "Id", true, "Id", "CreatedAtUtc", "CompanyId", "DamageCode", "DamageName");
        Reg(register, "pickunidadesmaquinaria", "unidadesmaquinaria", "usp_Operations_IndustrialMachineryUnits_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickunidadesparaintercambio", "unidadesparaintercambio", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadespedido", "unidadespedido", "usp_FreightOrders_CustomerFreightOrders_Pick", "Id", "Folio", "CustomerName", true, "Id", "Folio", "CustomerName", "Status", "CreatedAtUtc");
        Reg(register, "pickunidadessat", "unidadessat", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesvalediesel", "unidadesvalediesel", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadesvortexavl", "unidadesvortexavl", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickunidadexterna", "unidadexterna", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickuniformesepp", "uniformesepp", "usp_EmployeeUniform_UniformPpeItems_Pick", "Id", "ItemCode", "Name", true, "Id", "ItemCode", "Name", "CreatedAtUtc", "Category");
        Reg(register, "pickusocfdi", "usocfdi", "usp_BillingCfdi_CfdiBillingDocuments_Pick", "Id", "Folio", "Folio", true, "Id", "Folio", "CreatedAtUtc", "CompanyId", "Serie");
        Reg(register, "pickusuario", "usuario", "usp_Master_SystemUsers_Pick", "Id", "Id", "FullName", false, "Id", "FullName", "CreatedAtUtc", "Username", "Email");
        Reg(register, "pickusuarioalmacen", "usuarioalmacen", "usp_WarehouseInventory_WarehouseStores_Pick", "Id", "Code", "Name", true, "Id", "Code", "Name", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickusuarioejecutivos", "usuarioejecutivos", "usp_Master_SystemUsers_Pick", "Id", "Id", "FullName", false, "Id", "FullName", "CreatedAtUtc", "Username", "Email");
        Reg(register, "pickvalediesel", "valediesel", "usp_Fuel_FuelVouchers_Pick", "Id", "VoucherFolio", "RouteName", true, "Id", "VoucherFolio", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickvaledieselexterno", "valedieselexterno", "usp_Fuel_FuelVouchers_Pick", "Id", "VoucherFolio", "RouteName", true, "Id", "VoucherFolio", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickvalemaniobra", "valemaniobra", "usp_Fuel_FuelVouchers_Pick", "Id", "VoucherFolio", "RouteName", true, "Id", "VoucherFolio", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickvalemaniobras", "valemaniobras", "usp_Fuel_FuelVouchers_Pick", "Id", "VoucherFolio", "RouteName", true, "Id", "VoucherFolio", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickvalesdiesel", "valesdiesel", "usp_Fuel_FuelVouchers_Pick", "Id", "VoucherFolio", "RouteName", true, "Id", "VoucherFolio", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickvalesmaniobras", "valesmaniobras", "usp_Fuel_FuelVouchers_Pick", "Id", "VoucherFolio", "RouteName", true, "Id", "VoucherFolio", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickvalvulasneumaticasremolque", "valvulasneumaticasremolque", "usp_WarehouseInventory_WarehouseStockItems_Pick", "Id", "ProductCode", "Description", true, "Id", "ProductCode", "Description", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickvehiculosviaticos", "vehiculosviaticos", "usp_Fleet_Units_Pick", "Id", "EconomicNumber", "Status", true, "Id", "EconomicNumber", "Status", "CreatedAtUtc", "Vin");
        Reg(register, "pickventainternarefacciones", "ventainternarefacciones", "usp_WarehouseInventory_WarehouseStockItems_Pick", "Id", "ProductCode", "Description", true, "Id", "ProductCode", "Description", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickverdocumentosbitacora", "verdocumentosbitacora", "usp_Fleet_AssignmentOrders_Pick", "Id", "Folio", "Status", true, "Id", "Folio", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickverimagenesserviciovin", "verimagenesserviciovin", "usp_FinishedVehicle_VehicleVinMasters_Pick", "Id", "Vin", "CustomerName", true, "Id", "Vin", "CustomerName", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickviajescargadiesel", "viajescargadiesel", "usp_Fleet_AssignmentOrders_Pick", "Id", "Folio", "Status", true, "Id", "Folio", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickviajesentransito", "viajesentransito", "usp_Fleet_AssignmentOrders_Pick", "Id", "Folio", "Status", true, "Id", "Folio", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickviajespendientesliquidacion", "viajespendientesliquidacion", "usp_Fleet_AssignmentOrders_Pick", "Id", "Folio", "Status", true, "Id", "Folio", "Status", "CreatedAtUtc", "CompanyId");
        Reg(register, "pickviaticos", "viaticos", "usp_TripAdvances_TripAdvanceRequests_Pick", "Id", "UnitEconomicNumber", "RouteName", true, "Id", "UnitEconomicNumber", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickviaticosgastos", "viaticosgastos", "usp_TripAdvances_TripAdvanceRequests_Pick", "Id", "UnitEconomicNumber", "RouteName", true, "Id", "UnitEconomicNumber", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickviaticosmadrinas", "viaticosmadrinas", "usp_TripAdvances_TripAdvanceRequests_Pick", "Id", "UnitEconomicNumber", "RouteName", true, "Id", "UnitEconomicNumber", "RouteName", "Status", "CreatedAtUtc");
        Reg(register, "pickvortexmovilacceso", "vortexmovilacceso", "usp_MobileTelephony_MobileTelephonyDevices_Pick", "Id", "Id", "Status", true, "Id", "Status", "CreatedAtUtc", "CompanyId", "Brand");
        Reg(register, "pickxmlviewer", "xmlviewer", "usp_BillingCfdi_CfdiBillingDocuments_Pick", "Id", "Folio", "Folio", true, "Id", "Folio", "CreatedAtUtc", "CompanyId", "Serie");
    }
}
