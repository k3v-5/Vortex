using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IShippingOrderPolicy
{
    int TenantId { get; }
    string PolicyName { get; }
    TimeSpan MaxAssignmentSlaHours { get; }
    TimeSpan MinimumAppointmentLeadTimeHours { get; }
    bool RequireUsaCommercialInvoiceForBorderCrossing { get; }
    bool RequireCtpatCertificationForAssignment { get; }
    bool RequireActiveGpsForAssignment { get; }
    bool RequireMachineryPermits { get; }

        (bool IsValid, string Message) ValidateOrderCreation(CustomerShippingOrder order, IEnumerable<ShippingOrderCargoItem> items);

        (bool IsValid, string Message) ValidateVehicleAssignment(CustomerShippingOrder order, ShippingOrderVehicleAssignment assignment);

        string GenerateDispatchDigitalSeal(CustomerShippingOrder order, ShippingOrderVehicleAssignment? assignment);
}

public class DefaultShippingOrderPolicy : IShippingOrderPolicy
{
    public int TenantId => 1;
    public string PolicyName => "Política Estándar - Carga General y Rutas Domésticas";
    public TimeSpan MaxAssignmentSlaHours => TimeSpan.FromHours(24);
    public TimeSpan MinimumAppointmentLeadTimeHours => TimeSpan.FromHours(4);
    public bool RequireUsaCommercialInvoiceForBorderCrossing => false;
    public bool RequireCtpatCertificationForAssignment => false;
    public bool RequireActiveGpsForAssignment => false;
    public bool RequireMachineryPermits => false;

    public (bool IsValid, string Message) ValidateOrderCreation(CustomerShippingOrder order, IEnumerable<ShippingOrderCargoItem> items)
    {
        if (order.CustomerId <= 0)
            return (false, "El pedido requiere un cliente registrado.");

        var leadTime = order.ScheduledLoadingDate - order.OrderDate;
        if (leadTime < MinimumAppointmentLeadTimeHours)
        {
            return (false, $"La fecha programada de carga debe tener una anticipación mínima de {MinimumAppointmentLeadTimeHours.TotalHours} horas.");
        }

        if (order.ScheduledDeliveryDate < order.ScheduledLoadingDate)
        {
            return (false, "La fecha de entrega no puede ser anterior a la fecha de carga.");
        }

        return (true, "Validación de pedido exitosa.");
    }

    public (bool IsValid, string Message) ValidateVehicleAssignment(CustomerShippingOrder order, ShippingOrderVehicleAssignment assignment)
    {
        if (assignment.TractorUnitId <= 0 && string.IsNullOrWhiteSpace(assignment.TractorEconomicNumber))
            return (false, "Se requiere especificar un tractocamión para la asignación.");

        if (assignment.TrailerUnitId <= 0 && string.IsNullOrWhiteSpace(assignment.TrailerEconomicNumber))
            return (false, "Se requiere especificar un remolque para la asignación.");

        if (assignment.DriverEmployeeId <= 0 && string.IsNullOrWhiteSpace(assignment.DriverFullName))
            return (false, "Se requiere asignar un operador calificado.");

        return (true, "Asignación de equipo vehicular válida.");
    }

    public string GenerateDispatchDigitalSeal(CustomerShippingOrder order, ShippingOrderVehicleAssignment? assignment)
    {
        var tractor = assignment?.TractorEconomicNumber ?? "NONE";
        var trailer = assignment?.TrailerEconomicNumber ?? "NONE";
        var driver = assignment?.DriverFullName ?? "UNASSIGNED";
        var rawData = $"STD|DISPATCH_ORDER|T:{TenantId}|F:{order.Folio}|C:{order.CustomerId}|TR:{tractor}|TL:{trailer}|OP:{driver}|W:{order.TotalWeightKg:F2}|DATE:{order.ScheduledLoadingDate:yyyyMMddHHmmss}";

        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes);
    }
}

public class StrictProfileShippingOrderPolicy : IShippingOrderPolicy
{
    public int TenantId => 2;
    public string PolicyName => "Política Especializada - Seguridad, Cruce Fronterizo USA y Maquinaria Especializada";
    public TimeSpan MaxAssignmentSlaHours => TimeSpan.FromHours(6);
    public TimeSpan MinimumAppointmentLeadTimeHours => TimeSpan.FromHours(12);
    public bool RequireUsaCommercialInvoiceForBorderCrossing => true;
    public bool RequireCtpatCertificationForAssignment => true;
    public bool RequireActiveGpsForAssignment => true;
    public bool RequireMachineryPermits => true;

    private const string CtpatSecuritySalt = "VTXSEC_SECURITY_PIPELINE_ONE_2026_DISPATCH";

    public (bool IsValid, string Message) ValidateOrderCreation(CustomerShippingOrder order, IEnumerable<ShippingOrderCargoItem> items)
    {
        if (order.CustomerId <= 0)
            return (false, "El pedido requiere un cliente registrado con expediente de comercio exterior.");

        var leadTime = order.ScheduledLoadingDate - order.OrderDate;
        if (leadTime < MinimumAppointmentLeadTimeHours)
        {
            return (false, $"Por protocolo de seguridad Seguridad, la anticipación mínima de cita debe ser de al menos {MinimumAppointmentLeadTimeHours.TotalHours} horas.");
        }

        if (order.ScheduledDeliveryDate < order.ScheduledLoadingDate)
        {
            return (false, "La fecha programada de entrega no puede ser anterior a la carga.");
        }

        if (order.RequiresUsaCommercialInvoice && string.IsNullOrWhiteSpace(order.UsaCommercialInvoiceFolio))
        {
            return (false, "Se exige el registro previo del folio de Factura Comercial USA para pedidos de exportación o cruce fronterizo.");
        }

        return (true, "Validación de pedido aprobada con certificación Seguridad.");
    }

    public (bool IsValid, string Message) ValidateVehicleAssignment(CustomerShippingOrder order, ShippingOrderVehicleAssignment assignment)
    {
        if (assignment.TractorUnitId <= 0 && string.IsNullOrWhiteSpace(assignment.TractorEconomicNumber))
            return (false, "Debe designar una unidad tractora activa.");

        if (assignment.TrailerUnitId <= 0 && string.IsNullOrWhiteSpace(assignment.TrailerEconomicNumber))
            return (false, "Debe designar un remolque autorizado.");

        if (assignment.DriverEmployeeId <= 0 && string.IsNullOrWhiteSpace(assignment.DriverFullName))
            return (false, "Debe asignar un operador con credenciales vigentes.");

        if (!assignment.TractorHasActiveGps)
        {
            return (false, "Bloqueo de Despacho: El tractocamión no cuenta con señal satelital GPS activa en tiempo real.");
        }

        if (!assignment.TractorIsCtpatCertified)
        {
            return (false, "Bloqueo de Despacho: El tractocamión no cuenta con certificación Seguridad / FAST vigente.");
        }

        if (!assignment.TrailerIsCtpatCertified)
        {
            return (false, "Bloqueo de Despacho: El remolque no cuenta con inspección de 17 puntos Seguridad aprobada.");
        }

        if (!assignment.DriverIsCtpatCertified)
        {
            return (false, "Bloqueo de Despacho: El conductor asignado no cuenta con certificación Seguridad / FAST aprobada.");
        }

        if (order.IsHeavyMachinery && order.MachinerySpec != null)
        {
            if (order.MachinerySpec.RequiresOverweightPermit && string.IsNullOrWhiteSpace(order.MachinerySpec.OverweightPermitFolio))
            {
                return (false, "Bloqueo de Despacho: La maquinaria pesada requiere Folio de Permiso de Sobredimensión SICT antes de la asignación.");
            }
        }

        return (true, "Asignación de equipo vehicular certificada para despacho internacional.");
    }

    public string GenerateDispatchDigitalSeal(CustomerShippingOrder order, ShippingOrderVehicleAssignment? assignment)
    {
        var tractor = assignment?.TractorEconomicNumber ?? "NONE";
        var trailer = assignment?.TrailerEconomicNumber ?? "NONE";
        var driver = assignment?.DriverFullName ?? "UNASSIGNED";
        var usaInvoice = order.UsaCommercialInvoiceFolio ?? "NA";
        var rawData = $"E2|VTXSEC_DISPATCH_SEAL|T:{TenantId}|F:{order.Folio}|C:{order.CustomerId}|TR:{tractor}|TL:{trailer}|OP:{driver}|USA_INV:{usaInvoice}|W:{order.TotalWeightKg:F2}|SALT:{CtpatSecuritySalt}|DATE:{order.ScheduledLoadingDate:yyyyMMddHHmmss}";

        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes);
    }
}
