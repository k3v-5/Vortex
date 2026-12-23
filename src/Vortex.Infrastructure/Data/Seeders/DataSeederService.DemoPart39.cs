using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart39Async(CancellationToken cancellationToken)
    {

        var f42TypeMec1 = new TripIncidentTypeCatalog
        {
            CompanyId = 1,
            TypeCode = "MEC_PONCHADURA",
            TypeName = "Ponchadura o Pérdida de Presión de Neumático",
            Category = "MECANICA",
            DefaultSeverityLevel = "MEDIA",
            RequiresImmediateCustomerAlert = true,
            RequiresSupervisorIntervention = false,
            Description = "Afectación por daño en banda o costado de neumático en trayecto que requiere auxilio vial o desmonte."
        };
        var f42TypeVial1 = new TripIncidentTypeCatalog
        {
            CompanyId = 1,
            TypeCode = "VIAL_BLOQUEO",
            TypeName = "Bloqueo Carretero o Accidente de Terceros",
            Category = "VIAL_TRAFICO",
            DefaultSeverityLevel = "MEDIA",
            RequiresImmediateCustomerAlert = true,
            RequiresSupervisorIntervention = false,
            Description = "Cierre total o parcial de autopista federal por manifestación o carambola de terceros."
        };
        var f42TypeClient1 = new TripIncidentTypeCatalog
        {
            CompanyId = 1,
            TypeCode = "CLI_ANDEN_DEMORA",
            TypeName = "Demora en Asignación de Andén en Destino",
            Category = "OPERACIONAL_CLIENTE",
            DefaultSeverityLevel = "BAJA",
            RequiresImmediateCustomerAlert = false,
            RequiresSupervisorIntervention = false,
            Description = "Retraso en garita o patio del receptor ajeno al transporte."
        };
        var f42TypeSeg2 = new TripIncidentTypeCatalog
        {
            CompanyId = 2,
            TypeCode = "SEG_VIOLACION_SELLO",
            TypeName = "Alerta de Violación de Sello / Marchamo Seguridad",
            Category = "SEGURIDAD_PATRIMONIAL",
            DefaultSeverityLevel = "CRITICA",
            RequiresImmediateCustomerAlert = true,
            RequiresSupervisorIntervention = true,
            Description = "Ruptura, manipulación o daño en marchamo de alta seguridad ISO 17712 en ruta crítica."
        };
        var f42TypeClim2 = new TripIncidentTypeCatalog
        {
            CompanyId = 2,
            TypeCode = "CLIM_NEVADA_CIERRE",
            TypeName = "Cierre de Paso Fronterizo por Clima Invernal Severo",
            Category = "CLIMATICA_FUERZA_MAYOR",
            DefaultSeverityLevel = "ALTA",
            RequiresImmediateCustomerAlert = true,
            RequiresSupervisorIntervention = true,
            Description = "Congelamiento de carpeta asfáltica y restricción de CAPUFE / GN en cruce internacional."
        };

        var f42Sla1 = new CustomerServiceLevelAgreementIncident
        {
            CompanyId = 1,
            AgreementFolio = "SLA-2026-0001",
            CustomerId = 101,
            CustomerName = "Walmart México y Centroamérica",
            IncidentTypeCode = "TODAS",
            AllowedGracePeriodMinutes = 60,
            PenaltyPerHourExcessAmount = 450.00m,
            MaxPenaltyCapAmount = 12000.00m,
            RequiresPoliceReportForForceMajeure = false,
            AllowDeductionFromFreightInvoice = true,
            IsActive = true,
            Description = "Acuerdo SLA estándar retail: 60 minutos de tolerancia de cortesía y penalización horaria tope."
        };
        var f42Sla2 = new CustomerServiceLevelAgreementIncident
        {
            CompanyId = 2,
            AgreementFolio = "SLA-2026-0002",
            CustomerId = 201,
            CustomerName = "General Motors Silao Assembly Complex",
            IncidentTypeCode = "TODAS",
            AllowedGracePeriodMinutes = 15,
            PenaltyPerHourExcessAmount = 2500.00m,
            MaxPenaltyCapAmount = 50000.00m,
            RequiresPoliceReportForForceMajeure = true,
            AllowDeductionFromFreightInvoice = false,
            IsActive = true,
            Description = "Acuerdo SLA JIT Automotriz Tier 1: 15 minutos de tolerancia estricta y acta oficial para exención."
        };

        var f42Inc1 = new TripOperationalIncident
        {
            CompanyId = 1,
            IncidentFolio = "INC-2026-0001",
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-2026-0001",
            UnitId = 1,
            UnitEconomicNumber = "T-101",
            TrailerId = 1,
            TrailerEconomicNumber = "R-101",
            OperatorId = 1,
            OperatorFullName = "Juan Carlos Pérez Morales",
            CustomerId = 101,
            CustomerName = "Walmart México y Centroamérica",
            IncidentDateUtc = DateTime.UtcNow.AddHours(-6),
            ReportedDateUtc = DateTime.UtcNow.AddHours(-5),
            IncidentLocation = "Carretera Federal 57 Km 142 Tramo Matehuala - SLP",
            Latitude = 23.6521m,
            Longitude = -100.6453m,
            IncidentTypeId = 1,
            IncidentTypeCode = "MEC_PONCHADURA",
            SeverityLevel = "MEDIA",
            EstimatedDelayMinutes = 120,
            EstimatedEconomicCost = 3500.00m,
            Description = "Pérdida de presión en neumático trasero exterior por objeto punzocortante metálico en acotamiento.",
            ImmediateActionTaken = "Se activó proveedor de auxilio vial local 'Llantas del Centro' y se abanderó la unidad.",
            Status = "EN_INVESTIGACION",
            IsResolved = false,
            ResolvedDateUtc = null,
            ResolutionSummary = null,
            RootCauseCategory = "EQUIPO_VEHICULAR"
        };
        var f42Inc2 = new TripOperationalIncident
        {
            CompanyId = 1,
            IncidentFolio = "INC-2026-0002",
            AssignmentOrderId = 2,
            AssignmentOrderFolio = "OA-2026-0002",
            UnitId = 2,
            UnitEconomicNumber = "T-102",
            TrailerId = 2,
            TrailerEconomicNumber = "R-102",
            OperatorId = 2,
            OperatorFullName = "Pedro Morales",
            CustomerId = 101,
            CustomerName = "Walmart México y Centroamérica",
            IncidentDateUtc = DateTime.UtcNow.AddDays(-1),
            ReportedDateUtc = DateTime.UtcNow.AddDays(-1),
            IncidentLocation = "CEDIS Walmart Chalco Edomex",
            Latitude = 19.2612m,
            Longitude = -98.8988m,
            IncidentTypeId = 3,
            IncidentTypeCode = "CLI_ANDEN_DEMORA",
            SeverityLevel = "BAJA",
            EstimatedDelayMinutes = 75,
            EstimatedEconomicCost = 0m,
            Description = "Demora de 75 min por saturación en patio de maniobras del cliente.",
            ImmediateActionTaken = "Torre de control contactó a mesa de control de recibo y gestionó asignación de rampa prioritaria.",
            Status = "RESUELTA",
            IsResolved = true,
            ResolvedDateUtc = DateTime.UtcNow.AddDays(-1).AddHours(2),
            ResolutionSummary = "Se liberó rampa 14 y concluyó descarga exitosa sin daño a producto.",
            RootCauseCategory = "RETRASO_CLIENTE"
        };
        var f42Inc3 = new TripOperationalIncident
        {
            CompanyId = 2,
            IncidentFolio = "INC-2026-0003",
            AssignmentOrderId = 3,
            AssignmentOrderFolio = "OA-2026-0003",
            UnitId = 3,
            UnitEconomicNumber = "T-201",
            TrailerId = 3,
            TrailerEconomicNumber = "R-201",
            OperatorId = 3,
            OperatorFullName = "Roberto Garza Sánchez",
            CustomerId = 201,
            CustomerName = "General Motors Silao Assembly Complex",
            IncidentDateUtc = DateTime.UtcNow.AddHours(-3),
            ReportedDateUtc = DateTime.UtcNow.AddHours(-3),
            IncidentLocation = "Autopista Saltillo - Monterrey Km 68",
            Latitude = 25.5428m,
            Longitude = -100.9341m,
            IncidentTypeId = 4,
            IncidentTypeCode = "SEG_VIOLACION_SELLO",
            SeverityLevel = "CRITICA",
            EstimatedDelayMinutes = 180,
            EstimatedEconomicCost = 8500.00m,
            Description = "Sensor de puerta reportó apertura de compuerta trasera sin autorización en zona no segura.",
            ImmediateActionTaken = "Paro de motor preventivo vía telemetría, llamada de alerta a C5 y destacamento de patrulla de custodia.",
            Status = "ABIERTA",
            IsResolved = false,
            ResolvedDateUtc = null,
            ResolutionSummary = null,
            RootCauseCategory = null
        };

        var f42Notif1 = new CustomerIncidentNotification
        {
            CompanyId = 1,
            NotificationFolio = "NOT-2026-0001",
            IncidentId = 1,
            IncidentFolio = "INC-2026-0001",
            CustomerId = 101,
            CustomerName = "Walmart México y Centroamérica",
            CustomerContactName = "Lic. Laura Benítez",
            CustomerContactEmail = "laura.benitez@walmart.com",
            NotificationDateUtc = DateTime.UtcNow.AddHours(-4),
            NotificationMethod = "CORREO_AUTOMATICO",
            OriginalDeliveryEtaUtc = DateTime.UtcNow.AddHours(2),
            RescheduledDeliveryEtaUtc = DateTime.UtcNow.AddHours(4),
            DelayImpactMinutes = 120,
            JustificationReason = "Ponchadura en neumático trasero sobre tramo Fed 57; auxilio vial en sitio cambiando llanta de refacción.",
            ClientAcknowledgmentStatus = "ACUSADO_RECIBIDO",
            ClientAcknowledgmentNotes = "Cita reprogramada en ventana de 18:00 hrs sin penalización.",
            AcknowledgedDateUtc = DateTime.UtcNow.AddHours(-3),
            AcknowledgedByContact = "Lic. Laura Benítez"
        };
        var f42Notif2 = new CustomerIncidentNotification
        {
            CompanyId = 2,
            NotificationFolio = "NOT-2026-0002",
            IncidentId = 3,
            IncidentFolio = "INC-2026-0003",
            CustomerId = 201,
            CustomerName = "General Motors Silao Assembly Complex",
            CustomerContactName = "Ing. Carlos Mendoza",
            CustomerContactEmail = "carlos.mendoza@gm.com",
            NotificationDateUtc = DateTime.UtcNow.AddHours(-2),
            NotificationMethod = "PORTAL_CLIENTE",
            OriginalDeliveryEtaUtc = DateTime.UtcNow.AddHours(3),
            RescheduledDeliveryEtaUtc = DateTime.UtcNow.AddHours(6),
            DelayImpactMinutes = 180,
            JustificationReason = "Protocolo de seguridad Seguridad activado por sensor de puerta; unidad resguardada por custodia y Guardia Nacional.",
            ClientAcknowledgmentStatus = "PENDIENTE_ACUSE",
            ClientAcknowledgmentNotes = null,
            AcknowledgedDateUtc = null,
            AcknowledgedByContact = null
        };

        _context.TripIncidentTypeCatalogs.AddRange(f42TypeMec1, f42TypeVial1, f42TypeClient1, f42TypeSeg2, f42TypeClim2);
        _context.CustomerServiceLevelAgreementIncidents.AddRange(f42Sla1, f42Sla2);
        _context.TripOperationalIncidents.AddRange(f42Inc1, f42Inc2, f42Inc3);
        _context.CustomerIncidentNotifications.AddRange(f42Notif1, f42Notif2);
    }
}
