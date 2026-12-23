using System.Collections.Generic;
using System.Linq;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor
{
    private static readonly Dictionary<string, string[]> _filterColumnAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ID"] = ["Id", "ID"],
        ["idEmpresa"] = ["CompanyId", "IdEmpresa"],
        ["CompanyId"] = ["CompanyId", "IdEmpresa"],
        ["idUnidad"] = ["UnitId", "EquipmentId", "Id"],
        ["NoEconomico"] = ["EconomicNumber", "EquipmentCode", "UnitCode", "UnitEconomicNumber", "TractorCode", "NoEconomico"],
        ["NumEconomico"] = ["EconomicNumber", "EquipmentCode", "UnitCode", "UnitEconomicNumber", "NoEconomico"],
        ["NumeroEconomico"] = ["EconomicNumber", "EquipmentCode", "UnitCode", "UnitEconomicNumber", "NumeroEconomico"],
        ["Economico"] = ["EconomicNumber", "EquipmentCode", "UnitCode", "UnitEconomicNumber"],
        ["Placas"] = ["Plate", "LicensePlate", "PlateNumber", "UnitPlate", "VehiclePlates", "Placas"],
        ["Placa"] = ["Plate", "LicensePlate", "PlateNumber", "UnitPlate"],
        ["PlacaDelantera"] = ["Plate", "LicensePlate", "PlateNumber"],
        ["PlateNumber"] = ["Plate", "LicensePlate", "PlateNumber", "UnitPlate"],
        ["Plates"] = ["Plate", "LicensePlate", "PlateNumber", "UnitPlate"],
        ["SubTipoUnidad"] = ["UnitType", "EquipmentType", "VehicleConfiguration", "SubTipoUnidad"],
        ["TipoUnidad"] = ["UnitType", "EquipmentType", "VehicleType", "VehicleConfiguration"],
        ["TipoEquipo"] = ["EquipmentType", "UnitType"],
        ["TipoVehiculo"] = ["UnitType", "VehicleType", "EquipmentType"],
        ["Estatus"] = ["Status", "Estatus", "PolicyStatus", "OperationalStatus", "VerificationStatus"],
        ["Status"] = ["Status", "Estatus", "PolicyStatus", "OperationalStatus"],
        ["Marca"] = ["Brand", "BrandName", "OemManufacturer", "Marca"],
        ["Modelo"] = ["ModelYear", "Model", "CommercialName", "VehicleModel", "Modelo"],
        ["Razon"] = ["LegalName", "BusinessName", "ClientBusinessName", "CustomerName", "VendorName", "Name"],
        ["RazonSocial"] = ["LegalName", "BusinessName", "ClientBusinessName", "CustomerName", "VendorName", "Name"],
        ["NombreComercial"] = ["CommercialName", "TradeName", "LegalName", "Name"],
        ["Nombre"] = ["Name", "FullName", "Nombre", "WorkshopName", "DriverFullName", "OperatorName", "LegalName"],
        ["NombreCompleto"] = ["FullName", "DriverFullName", "OperatorName", "EmployeeFullName", "Nombre"],
        ["Codigo"] = ["Code", "CompanyCode", "EmployeeNumber", "EquipmentCode", "BeneficiaryCode", "WarehouseCode", "WorkshopCode", "Folio"],
        ["Clave"] = ["Code", "CompanyCode", "EquipmentCode", "SatGroupingCode", "Folio"],
        ["RFC"] = ["Rfc", "TaxId", "ClientRfc", "CustomerRfc", "BeneficiaryRfc"],
        ["Rfc"] = ["Rfc", "TaxId", "ClientRfc", "CustomerRfc", "BeneficiaryRfc"],
        ["Telefono"] = ["Phone", "ContactPhone", "PhoneNumber"],
        ["Cliente"] = ["ClientBusinessName", "CustomerName", "LegalName", "BusinessName"],
        ["Proveedor"] = ["VendorName", "SupplierName", "LegalName", "BusinessName"],
        ["Operador"] = ["DriverFullName", "OperatorName", "FullName", "AssignedOperatorName"],
        ["Almacen"] = ["WarehouseName", "Name", "WarehouseCode"],
        ["Taller"] = ["WorkshopName", "WorkshopLocation", "Name"],
        ["Cuenta"] = ["AccountNumber", "AccountCode", "AccountName"],
        ["NombreDeCuenta"] = ["AccountName", "Description"]
    };

    private static string? ResolveFilterColumn(string paramName, HashSet<string> tableColumns)
    {
        var directMatch = tableColumns.FirstOrDefault(c => string.Equals(c, paramName, StringComparison.OrdinalIgnoreCase));
        if (directMatch != null)
        {
            return directMatch;
        }

        if (_filterColumnAliases.TryGetValue(paramName, out var candidates))
        {
            foreach (var candidate in candidates)
            {
                var match = tableColumns.FirstOrDefault(c => string.Equals(c, candidate, StringComparison.OrdinalIgnoreCase));
                if (match != null)
                {
                    return match;
                }
            }
        }

        return null;
    }

    private static void ProjectDynamicRowAliases(IDictionary<string, object?> row)
    {
        void AliasIfPresent(string sourceKey, params string[] targetKeys)
        {
            if (!TryGetNonNull(row, sourceKey, out var value))
            {
                return;
            }

            foreach (var targetKey in targetKeys)
            {
                if (!row.ContainsKey(targetKey))
                {
                    row[targetKey] = value;
                }
            }
        }

        AliasIfPresent("Id", "ID", "id");
        AliasIfPresent("ID", "Id", "id");
        AliasIfPresent("CompanyId", "idEmpresa", "IdEmpresa");
        AliasIfPresent("IdEmpresa", "CompanyId", "idEmpresa");
        AliasIfPresent("idEmpresa", "CompanyId", "IdEmpresa");

        AliasIfPresent("EconomicNumber", "NoEconomico", "NumEconomico", "NumeroEconomico", "Economico", "EquipmentCode");
        AliasIfPresent("EquipmentCode", "NoEconomico", "NumEconomico", "NumeroEconomico", "EconomicNumber");
        AliasIfPresent("NoEconomico", "EconomicNumber", "NumEconomico", "NumeroEconomico");

        AliasIfPresent("Plate", "Placas", "PlacaDelantera", "PlateNumber", "LicensePlate", "Plates");
        AliasIfPresent("LicensePlate", "Placas", "Plate", "PlateNumber", "Plates");
        AliasIfPresent("PlateNumber", "Placas", "Plate", "LicensePlate");
        AliasIfPresent("Placas", "Plate", "PlateNumber", "LicensePlate");

        AliasIfPresent("UnitType", "SubTipoUnidad", "TipoUnidad", "EquipmentType", "TipoEquipo");
        AliasIfPresent("EquipmentType", "SubTipoUnidad", "TipoUnidad", "UnitType", "TipoEquipo");
        AliasIfPresent("SubTipoUnidad", "UnitType", "EquipmentType", "TipoUnidad");

        AliasIfPresent("Brand", "Marca");
        AliasIfPresent("Marca", "Brand");
        AliasIfPresent("ModelYear", "Modelo");
        AliasIfPresent("Model", "Modelo");
        AliasIfPresent("Modelo", "ModelYear", "Model");

        AliasIfPresent("Status", "Estatus");
        AliasIfPresent("Estatus", "Status");

        AliasIfPresent("LegalName", "Razon", "RazonSocial", "Nombre");
        AliasIfPresent("BusinessName", "Razon", "RazonSocial", "Nombre");
        AliasIfPresent("FullName", "Nombre", "NombreCompleto", "Operador");
        AliasIfPresent("Name", "Nombre", "Descripcion");
        AliasIfPresent("Nombre", "Name", "Description");

        AliasIfPresent("TaxId", "RFC", "Rfc");
        AliasIfPresent("Rfc", "RFC", "TaxId");
        AliasIfPresent("Code", "Codigo", "Clave");
        AliasIfPresent("BeneficiaryCode", "Codigo", "Clave", "Code");
        AliasIfPresent("WarehouseCode", "Codigo", "Clave", "Code");
        AliasIfPresent("EmployeeNumber", "NumEmpleado", "Codigo", "Clave");
        AliasIfPresent("AccountNumber", "Cuenta", "Codigo");
        AliasIfPresent("AccountName", "NombreDeCuenta", "Nombre");
        AliasIfPresent("SatGroupingCode", "CodigoAgrupador");
    }

    private static bool TryGetNonNull(IDictionary<string, object?> row, string key, out object? value)
    {
        if (row.TryGetValue(key, out value) && value != null && value != DBNull.Value)
        {
            return true;
        }

        foreach (var kvp in row)
        {
            if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase) &&
                kvp.Value != null && kvp.Value != DBNull.Value)
            {
                value = kvp.Value;
                return true;
            }
        }

        value = null;
        return false;
    }
}
