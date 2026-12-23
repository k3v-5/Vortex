using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IWarehouseInventoryPolicy
{
    string PolicyName { get; }
    bool AllowNegativeStockDispatch { get; }
    bool RequireWorkOrderForExpressIssues { get; }
    bool RequireDualAuthorizationForInterWarehouseTransfers { get; }
    decimal MaxStockVarianceWithoutGeneralManagerSignOffMxn { get; }
    int CyclicCountCycleDays { get; }

    void ValidateOutboundDispatch(WarehouseStockItem stockItem, decimal requestedQuantity);
    void ValidatePhysicalAuditReconciliation(decimal totalDiscrepancyCost, bool isSupervisorApproved);

    (bool IsAllowed, string Reason) ValidateExpressIssue(
        decimal currentStock,
        decimal requestedQuantity,
        bool hasActiveWorkOrder,
        decimal totalValueMxn);

    (bool RequiresEscalation, string Reason) ValidateCyclicDiscrepancy(
        decimal netVarianceMxn,
        int itemsWithVarianceCount);

    string GenerateMovementHash(long companyId, string folio, string sourceWarehouse, string docType, decimal totalMxn, string performedBy);
}

public class DefaultWarehouseInventoryPolicy : IWarehouseInventoryPolicy
{
    public string PolicyName => "VTX-STANDARD-WAREHOUSE-POLICY";
    public bool AllowNegativeStockDispatch => false;
    public bool RequireWorkOrderForExpressIssues => false;
    public bool RequireDualAuthorizationForInterWarehouseTransfers => false;
    public decimal MaxStockVarianceWithoutGeneralManagerSignOffMxn => 10000.00m;
    public int CyclicCountCycleDays => 30;

    public void ValidateOutboundDispatch(WarehouseStockItem stockItem, decimal requestedQuantity)
    {
        if (stockItem == null) throw new ArgumentNullException(nameof(stockItem));
        if (stockItem.AvailableStock < requestedQuantity)
        {
            throw new InvalidOperationException($"Stock insuficiente en almacén para el producto '{stockItem.ProductCode}'. Disponible: {stockItem.AvailableStock}, Solicitado: {requestedQuantity}.");
        }
    }

    public void ValidatePhysicalAuditReconciliation(decimal totalDiscrepancyCost, bool isSupervisorApproved)
    {
        var absVariance = Math.Abs(totalDiscrepancyCost);
        if (absVariance > 25000.00m && !isSupervisorApproved)
        {
            throw new InvalidOperationException($"Discrepancia (${absVariance:N2} MXN) excede el umbral permitido y requiere firma dual del Gerente de Operaciones.");
        }
    }

    public (bool IsAllowed, string Reason) ValidateExpressIssue(
        decimal currentStock,
        decimal requestedQuantity,
        bool hasActiveWorkOrder,
        decimal totalValueMxn)
    {
        if (requestedQuantity <= 0)
        {
            return (false, "La cantidad solicitada debe ser estrictamente mayor a 0.");
        }

        if (currentStock < requestedQuantity)
        {
            return (false, $"Existencia insuficiente en almacén (Disponible: {currentStock}, Solicitado: {requestedQuantity}).");
        }

        if (totalValueMxn > 15000.00m && !hasActiveWorkOrder)
        {
            return (false, "Salidas express de alto valor (> $15,000 MXN) requieren folio de Orden de Trabajo activa.");
        }

        return (true, "Salida express autorizada en política estándar.");
    }

    public (bool RequiresEscalation, string Reason) ValidateCyclicDiscrepancy(
        decimal netVarianceMxn,
        int itemsWithVarianceCount)
    {
        if (Math.Abs(netVarianceMxn) > MaxStockVarianceWithoutGeneralManagerSignOffMxn)
        {
            return (true, $"Discrepancia neta de ${Math.Abs(netVarianceMxn):N2} MXN supera el límite tolerado de ${MaxStockVarianceWithoutGeneralManagerSignOffMxn:N2} MXN; requiere firma de Dirección General.");
        }

        return (false, "Discrepancia dentro del umbral operativo permisible.");
    }

    public string GenerateMovementHash(long companyId, string folio, string sourceWarehouse, string docType, decimal totalMxn, string performedBy)
    {
        var raw = $"VTX_WH|{companyId}|{folio}|{sourceWarehouse}|{docType}|{totalMxn:F2}|{performedBy}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class StrictProfileWarehouseInventoryPolicy : IWarehouseInventoryPolicy
{
    public string PolicyName => "VTX-SPECIALIZED-WAREHOUSE-POLICY";
    public bool AllowNegativeStockDispatch => false;
    public bool RequireWorkOrderForExpressIssues => true;
    public bool RequireDualAuthorizationForInterWarehouseTransfers => true;
    public decimal MaxStockVarianceWithoutGeneralManagerSignOffMxn => 1500.00m;
    public int CyclicCountCycleDays => 7;

    public void ValidateOutboundDispatch(WarehouseStockItem stockItem, decimal requestedQuantity)
    {
        if (stockItem == null) throw new ArgumentNullException(nameof(stockItem));
        if (stockItem.AvailableStock < requestedQuantity)
        {
            throw new InvalidOperationException($"Stock insuficiente en almacén para el producto '{stockItem.ProductCode}'. Disponible: {stockItem.AvailableStock}, Solicitado: {requestedQuantity}.");
        }
    }

    public void ValidatePhysicalAuditReconciliation(decimal totalDiscrepancyCost, bool isSupervisorApproved)
    {
        var absVariance = Math.Abs(totalDiscrepancyCost);
        if (absVariance > 10000.00m && !isSupervisorApproved)
        {
            throw new InvalidOperationException($"Discrepancia de inventario (${absVariance:N2} MXN) excede el umbral normativo ($10,000.00 MXN) y requiere firma dual del Gerente de Operaciones.");
        }
    }

    public (bool IsAllowed, string Reason) ValidateExpressIssue(
        decimal currentStock,
        decimal requestedQuantity,
        bool hasActiveWorkOrder,
        decimal totalValueMxn)
    {
        if (requestedQuantity <= 0)
        {
            return (false, "La cantidad solicitada debe ser estrictamente mayor a 0.");
        }

        if (currentStock < requestedQuantity)
        {
            return (false, $"Existencia insuficiente en almacén (Disponible: {currentStock}, Solicitado: {requestedQuantity}).");
        }

        if (!hasActiveWorkOrder)
        {
            return (false, "Se prohíbe despachar refacciones sin una Orden de Trabajo validada en sistema.");
        }

        return (true, "Salida express validada.");
    }

    public (bool RequiresEscalation, string Reason) ValidateCyclicDiscrepancy(
        decimal netVarianceMxn,
        int itemsWithVarianceCount)
    {
        if (Math.Abs(netVarianceMxn) > MaxStockVarianceWithoutGeneralManagerSignOffMxn || itemsWithVarianceCount > 3)
        {
            return (true, $"Discrepancia (${Math.Abs(netVarianceMxn):N2} MXN en {itemsWithVarianceCount} artículos) excede el estándar operativo; auditoría escalada.");
        }

        return (false, "Discrepancia validada conforme a rangos permitidos.");
    }

    public string GenerateMovementHash(long companyId, string folio, string sourceWarehouse, string docType, decimal totalMxn, string performedBy)
    {
        var raw = $"VTX_WH_SPEC|{companyId}|{folio}|{sourceWarehouse}|{docType}|{totalMxn:F2}|{performedBy}|AUDITED";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
