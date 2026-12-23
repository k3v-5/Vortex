using System;

namespace Vortex.Application.Dtos;

public record ValidateOdometerKmRequest(
    decimal CurrentKm,
    decimal PreviousKm,
    bool IsRuleActive = true);

public record ReopenMaintenanceOrderRequest(
    int WorkOrderId,
    string CurrentStatus,
    bool PuedeReabrirOrden,
    bool PermisoUsuario);

public record SaveBaseMaintenanceOrderLegacyRequest(
    string OrderType,
    DateTime OrderDate,
    bool IsExternalMaintenance,
    int SupplierId,
    decimal QuotedAmount,
    int BankAccountId,
    DateTime? PromisedDate,
    string Comments,
    decimal MaintenanceCost,
    decimal LaborCost,
    decimal SparePartsCost,
    decimal TiresCost,
    int MaintenanceCatalogId);

public record BaseMaintenanceOrderLegacyDto(
    int Id,
    int CompanyId,
    string OrderType,
    DateTime OrderDate,
    bool IsExternalMaintenance,
    int SupplierId,
    decimal QuotedAmount,
    int BankAccountId,
    DateTime? PromisedDate,
    string Comments,
    decimal MaintenanceCost,
    decimal LaborCost,
    decimal SparePartsCost,
    decimal TiresCost,
    int MaintenanceCatalogId,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateOrderFromAppointmentLegacyRequest(
    int AppointmentId,
    int UnitId,
    int WorkshopId,
    int OperatorId,
    string OrderType,
    decimal InitialKm,
    decimal FinalKm,
    decimal KmDifference,
    DateTime OrderDate,
    DateTime? DeliveryDate,
    decimal Efficiency,
    decimal MaxSpeed,
    bool IsExternalMaintenance,
    int SupplierId,
    int BankAccountId,
    decimal QuotedAmount,
    decimal MaintenanceCost,
    decimal LaborCost,
    decimal PartsCost,
    decimal TiresCost,
    string Comments);

public record AppointmentWorkOrderLinkLegacyDto(
    int Id,
    int CompanyId,
    int AppointmentId,
    int UnitId,
    int WorkshopId,
    int OperatorId,
    string OrderType,
    decimal InitialKm,
    decimal FinalKm,
    decimal KmDifference,
    DateTime OrderDate,
    DateTime? DeliveryDate,
    decimal Efficiency,
    decimal MaxSpeed,
    bool IsExternalMaintenance,
    int SupplierId,
    int BankAccountId,
    decimal QuotedAmount,
    decimal MaintenanceCost,
    decimal LaborCost,
    decimal PartsCost,
    decimal TiresCost,
    string Comments,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveExternalMaintenanceOrderLegacyRequest(
    int UnitId,
    string Odometer,
    int SupplierId,
    string Phone,
    int OperatorId,
    int ResponsibleId,
    string Attention,
    DateTime Date,
    string OrderType,
    string ActionId,
    int ServiceTypeId,
    int AuthorizedById,
    string FailureLocation,
    string FailureDescription,
    string Comments,
    bool IsGenericService);

public record ValidateShippingOrderCreationLegacyRequest(
    int CustomerId,
    string CustomerName,
    string BookingReference,
    bool IsMoroso,
    bool RefBookingObligatoria,
    bool NoDuplicarRefBooking,
    bool ValidaBookingRepetidoPedidoRuleActive,
    bool BookingAlreadyExists,
    bool UnitExists,
    bool LocalidadCoincideConConvenio);

public record ShippingOrderValidationLegacyResultDto(
    bool IsApproved,
    string Message,
    string? ErrorCode = null);
