using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record WarehouseSummaryDto(
    long Id,
    long CompanyId,
    string WarehouseCode,
    string Name,
    WarehouseType WarehouseType,
    string PhysicalAddress,
    bool IsActive,
    bool AllowsNegativeStock,
    bool RequiresDualSignOffForTransfers,
    string ManagerEmployeeName
);

public record CreateWarehouseRequest(
    long CompanyId,
    string WarehouseCode,
    string Name,
    WarehouseType WarehouseType,
    string PhysicalAddress,
    bool AllowsNegativeStock,
    bool RequiresDualSignOffForTransfers,
    long? ManagerEmployeeId,
    string ManagerEmployeeName
);

public record UpdateWarehouseRequest(
    long Id,
    string Name,
    WarehouseType WarehouseType,
    string PhysicalAddress,
    bool IsActive,
    bool AllowsNegativeStock,
    bool RequiresDualSignOffForTransfers,
    long? ManagerEmployeeId,
    string ManagerEmployeeName
);

public record WarehouseStockItemDto(
    long Id,
    long CompanyId,
    long WarehouseId,
    string WarehouseCode,
    long ProductId,
    string ProductCode,
    string ProductName,
    string FamilyCategory,
    string UnitOfMeasure,
    decimal CurrentStock,
    decimal AllocatedStock,
    decimal AvailableStock,
    decimal MinStock,
    decimal MaxStock,
    decimal ReorderPoint,
    decimal AverageCostMxn,
    decimal LastCostMxn,
    string StorageBinLocation,
    bool IsActive,
    DateTime? LastRestockedAtUtc
)
{
    public decimal CurrentPhysicalStock => CurrentStock;
    public decimal AverageUnitCost => AverageCostMxn;
    public decimal TotalInventoryValue => CurrentStock * AverageCostMxn;
}

public record CreateOrUpdateStockItemRequest(
    long CompanyId,
    long WarehouseId,
    string WarehouseCode,
    long ProductId,
    string ProductCode,
    string ProductName,
    string FamilyCategory,
    string UnitOfMeasure,
    decimal CurrentStock,
    decimal MinStock,
    decimal MaxStock,
    decimal ReorderPoint,
    decimal AverageCostMxn,
    string StorageBinLocation
);

public record MovementItemInputDto(
    long ProductId,
    string ProductCode,
    string ProductName,
    decimal Quantity,
    decimal UnitPriceMxn,
    string SerialNumber,
    string BatchNumber,
    string StorageBin,
    string Observations
);

public record WarehouseMovementItemDto(
    long Id,
    long MovementDocumentId,
    string MovementFolio,
    long ProductId,
    string ProductCode,
    string ProductName,
    decimal Quantity,
    decimal UnitPriceMxn,
    decimal LineTotalMxn,
    string SerialNumber,
    string BatchNumber,
    string StorageBin,
    string Observations
);

public record WarehouseMovementSummaryDto(
    long Id,
    long CompanyId,
    string Folio,
    WarehouseMovementDocumentType DocumentType,
    long SourceWarehouseId,
    string SourceWarehouseCode,
    long? TargetWarehouseId,
    string TargetWarehouseCode,
    long? WorkOrderId,
    string VehicleEcoNumber,
    string SupplierInvoiceNumber,
    string RequesterEmployeeName,
    string DispatcherEmployeeName,
    string ReceiverEmployeeName,
    DateTime DocumentDateUtc,
    decimal TotalCostMxn,
    WarehouseMovementStatus Status,
    string IntegrityHash
);

public record WarehouseMovementDetailDto(
    long Id,
    long CompanyId,
    string Folio,
    WarehouseMovementDocumentType DocumentType,
    long SourceWarehouseId,
    string SourceWarehouseCode,
    long? TargetWarehouseId,
    string TargetWarehouseCode,
    long? WorkOrderId,
    long? VehicleUnitId,
    string VehicleEcoNumber,
    long? SupplierId,
    string SupplierInvoiceNumber,
    string SupplierInvoiceUuid,
    long? RequesterEmployeeId,
    string RequesterEmployeeName,
    long? DispatcherEmployeeId,
    string DispatcherEmployeeName,
    long? ReceiverEmployeeId,
    string ReceiverEmployeeName,
    DateTime DocumentDateUtc,
    decimal TotalCostMxn,
    WarehouseMovementStatus Status,
    string Notes,
    string IntegrityHash,
    List<WarehouseMovementItemDto> Items
);

public record RegisterExpressIssueRequest(
    long CompanyId,
    long SourceWarehouseId,
    string SourceWarehouseCode,
    long? WorkOrderId,
    long? VehicleUnitId,
    string VehicleEcoNumber,
    long RequesterEmployeeId,
    string RequesterEmployeeName,
    long DispatcherEmployeeId,
    string DispatcherEmployeeName,
    string Notes,
    List<MovementItemInputDto> Items
);

public record RegisterReceiptPurchaseOrderRequest(
    long CompanyId,
    long WarehouseId,
    string WarehouseCode,
    long SupplierId,
    string SupplierInvoiceNumber,
    string SupplierInvoiceUuid,
    long ReceiverEmployeeId,
    string ReceiverEmployeeName,
    string Notes,
    List<MovementItemInputDto> Items
);

public record CreateInterWarehouseTransferRequest(
    long CompanyId,
    long SourceWarehouseId,
    string SourceWarehouseCode,
    long TargetWarehouseId,
    string TargetWarehouseCode,
    long DispatcherEmployeeId,
    string DispatcherEmployeeName,
    string Notes,
    List<MovementItemInputDto> Items
);

public record ConfirmTransferReceiptRequest(
    long MovementDocumentId,
    long ReceiverEmployeeId,
    string ReceiverEmployeeName,
    string ReceptionNotes
);

public record CyclicAuditLineInputDto(
    long ProductId,
    string ProductCode,
    string ProductName,
    decimal CountedPhysicalStock,
    string DiscrepancyReason,
    string StorageBinLocation
);

public record WarehouseCyclicAuditLineDto(
    long Id,
    long CyclicAuditId,
    string AuditFolio,
    long ProductId,
    string ProductCode,
    string ProductName,
    decimal TheoreticalStock,
    decimal CountedPhysicalStock,
    decimal DiscrepancyQuantity,
    decimal UnitCostMxn,
    decimal DiscrepancyAmountMxn,
    string DiscrepancyReason,
    string StorageBinLocation,
    bool IsResolved
);

public record WarehouseCyclicAuditSummaryDto(
    long Id,
    long CompanyId,
    string AuditFolio,
    long WarehouseId,
    string WarehouseCode,
    WarehouseAbcClassificationFilter AbcClassificationFilter,
    DateTime ScheduledDateUtc,
    DateTime? ExecutionDateUtc,
    string AuditorEmployeeName,
    string SupervisorEmployeeName,
    int TotalItemsAudited,
    int ItemsWithDiscrepancyCount,
    decimal NetDiscrepancyAmountMxn,
    WarehouseCyclicAuditStatus Status
);

public record WarehouseCyclicAuditDetailDto(
    long Id,
    long CompanyId,
    string AuditFolio,
    long WarehouseId,
    string WarehouseCode,
    WarehouseAbcClassificationFilter AbcClassificationFilter,
    DateTime ScheduledDateUtc,
    DateTime? ExecutionDateUtc,
    long AuditorEmployeeId,
    string AuditorEmployeeName,
    long? SupervisorEmployeeId,
    string SupervisorEmployeeName,
    int TotalItemsAudited,
    int ItemsWithDiscrepancyCount,
    decimal NetDiscrepancyAmountMxn,
    WarehouseCyclicAuditStatus Status,
    string SupervisorNotes,
    List<WarehouseCyclicAuditLineDto> Lines
);

public record ScheduleCyclicAuditRequest(
    long CompanyId,
    long WarehouseId,
    string WarehouseCode,
    WarehouseAbcClassificationFilter AbcClassificationFilter,
    DateTime ScheduledDateUtc,
    long AuditorEmployeeId,
    string AuditorEmployeeName
);

public record RecordCyclicAuditCountsRequest(
    long CyclicAuditId,
    long AuditorEmployeeId,
    string AuditorEmployeeName,
    List<CyclicAuditLineInputDto> CountedLines
);

public record CloseCyclicAuditRequest(
    long CyclicAuditId,
    long SupervisorEmployeeId,
    string SupervisorEmployeeName,
    string SupervisorNotes
);

public record WarehouseKpiSummaryDto(
    int TotalWarehouses,
    int TotalCatalogedProducts,
    decimal TotalInventoryValuationMxn,
    int ExpressIssuesCurrentMonth,
    int InTransitTransfers,
    int PendingAuditsCount,
    decimal TotalStockVarianceCurrentMonthMxn
);

public class CreateWarehouseRequestValidator : AbstractValidator<CreateWarehouseRequest>
{
    public CreateWarehouseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WarehouseCode).NotEmpty().WithMessage("El campo Código es requerido.").MaximumLength(50).WithMessage("El código del almacén es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("El campo Descripción es requerido.").MaximumLength(200).WithMessage("El nombre del almacén es obligatorio.");
    }
}

public class CreateOrUpdateStockItemRequestValidator : AbstractValidator<CreateOrUpdateStockItemRequest>
{
    public CreateOrUpdateStockItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El almacén es obligatorio.");
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(50).WithMessage("El código de producto es obligatorio.");
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(250).WithMessage("El nombre de producto es obligatorio.");
        RuleFor(x => x.CurrentStock).GreaterThanOrEqualTo(0).WithMessage("El stock inicial no puede ser negativo.");
        RuleFor(x => x.AverageCostMxn).GreaterThanOrEqualTo(0).WithMessage("El costo promedio no puede ser negativo.");
    }
}

public class RegisterExpressIssueRequestValidator : AbstractValidator<RegisterExpressIssueRequest>
{
    public RegisterExpressIssueRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.SourceWarehouseId).GreaterThan(0).WithMessage("El almacén de origen es obligatorio.");
        RuleFor(x => x.RequesterEmployeeName).NotEmpty().WithMessage("El empleado solicitante es obligatorio.");
        RuleFor(x => x.DispatcherEmployeeName).NotEmpty().WithMessage("El almacenista despachador es obligatorio.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Debe incluir al menos un producto a despachar.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).GreaterThan(0).WithMessage("ID de producto requerido.");
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");
        });
    }
}

public class CreateInterWarehouseTransferRequestValidator : AbstractValidator<CreateInterWarehouseTransferRequest>
{
    public CreateInterWarehouseTransferRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.SourceWarehouseId).GreaterThan(0).WithMessage("El almacén de origen es obligatorio.");
        RuleFor(x => x.TargetWarehouseId).GreaterThan(0).WithMessage("El almacén de destino es obligatorio.");
        RuleFor(x => x).Must(x => x.SourceWarehouseId != x.TargetWarehouseId)
            .WithMessage("El almacén de origen y destino no pueden ser el mismo.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Debe incluir al menos un producto en el traspaso.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).GreaterThan(0).WithMessage("ID de producto requerido.");
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");
        });
    }
}

public class ScheduleCyclicAuditRequestValidator : AbstractValidator<ScheduleCyclicAuditRequest>
{
    public ScheduleCyclicAuditRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El almacén es obligatorio.");
        RuleFor(x => x.AuditorEmployeeName).NotEmpty().WithMessage("El auditor asignado es obligatorio.");
    }
}

public class RecordCyclicAuditCountsRequestValidator : AbstractValidator<RecordCyclicAuditCountsRequest>
{
    public RecordCyclicAuditCountsRequestValidator()
    {
        RuleFor(x => x.CyclicAuditId).GreaterThan(0).WithMessage("ID de auditoría requerido.");
        RuleFor(x => x.CountedLines).NotEmpty().WithMessage("Debe ingresar al menos un conteo físico.");
    }
}
