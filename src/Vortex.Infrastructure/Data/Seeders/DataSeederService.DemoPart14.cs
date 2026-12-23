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
    private async Task SeedDemoPart14Async(CancellationToken cancellationToken)
    {
var ctpat1 = new CtpatInspectionRecord
        {
            Id = 1,
            CompanyId = 2,
            YardLocationId = 3,
            Folio = "VTXSEC-20261013-001",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-5),
            TractorCode = "T-201",
            TrailerOrContainerCode = "C-801",
            ContainerType = "DRY_VAN_53",
            SealNumberIso17712 = "ISO17712-MX-998234",
            VvttMethodVerified = true,
            DriverName = "Roberto Garza Sánchez",
            DriverB1FastCard = "FAST-USA-881920",
            InspectorName = "Lic. Fernando Villarreal (Seguridad Auditor)",
            DestinationCity = "Laredo, TX",
            TotalPointsEvaluated = 17,
            PointsCompliant = 17,
            HasAnomaliesOrTampering = false,
            Status = "APROBADA_C_TPAT",
            SecurityAlertDispatched = false,
            DigitalSignatureToken = "A8B7C9D0E1F23456"
        };

        for (int i = 1; i <= 17; i++)
        {
            ctpat1.Points.Add(new CtpatInspectionPoint
            {
                Id = i,
                CompanyId = 2,
                CtpatInspectionRecordId = 1,
                PointNumber = i,
                SectionName = $"Punto {i} Seguridad",
                InspectionCriteria = "Inspección visual y física sin compartimentos ocultos ni alteraciones",
                IsCompliant = true
            });
        }

        var ctpat2 = new CtpatInspectionRecord
        {
            Id = 2,
            CompanyId = 2,
            YardLocationId = 3,
            Folio = "VTXSEC-20261013-002",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-1),
            TractorCode = "T-202",
            TrailerOrContainerCode = "C-802",
            ContainerType = "REEFER_53",
            SealNumberIso17712 = "ISO17712-MX-441209",
            VvttMethodVerified = false,
            DriverName = "Héctor Valenzuela Ríos",
            DriverB1FastCard = "B1-VISA-291823",
            InspectorName = "Lic. Fernando Villarreal (Seguridad Auditor)",
            DestinationCity = "San Antonio, TX",
            TotalPointsEvaluated = 17,
            PointsCompliant = 16,
            HasAnomaliesOrTampering = true,
            Status = "RECHAZADA_RIESGO_CRITICO",
            SecurityAlertDispatched = true,
            DigitalSignatureToken = "F9E8D7C6B5A43210"
        };

        for (int i = 1; i <= 17; i++)
        {
            bool compliant = i != 15;
            ctpat2.Points.Add(new CtpatInspectionPoint
            {
                Id = 17 + i,
                CompanyId = 2,
                CtpatInspectionRecordId = 2,
                PointNumber = i,
                SectionName = $"Punto {i} Seguridad",
                InspectionCriteria = "Inspección visual y física sin compartimentos ocultos ni alteraciones",
                IsCompliant = compliant,
                AnomalyDescription = compliant ? null : "Remaches alterados en mecanismo de cerrojo de puerta derecha. Discrepancia física detectada."
            });
        }

        var gate1 = new YardGateEvent
        {
            Id = 1,
            CompanyId = 1,
            YardLocationId = 1,
            EventType = "GATE_IN",
            Folio = "GT-IN-20261012-001",
            EventDateUtc = DateTime.UtcNow.AddHours(-12),
            TractorCode = "T-101",
            TractorPlate = "45-AA-1K",
            Trailer1Code = "R-501",
            DollyCode = null,
            DriverName = "Juan Carlos Pérez Morales",
            DriverLicense = "LIC-FED-981245",
            CarrierCompany = "Vortex Transportes S.A. de C.V.",
            Odometer = 145200m,
            FuelLevel = "TRES_CUARTOS",
            CargoStatus = "CARGADO",
            SealNumber1 = "SEAL-MX-98214",
            Purpose = "LLEGADA_VIAJE",
            InspectionStatus = "APROBADA",
            PhysicalInspectionId = 1,
            Remarks = "Arribo de ruta Monterrey sin novedades en carretera.",
            GuardUserName = "Oficial Roberto Domínguez"
        };

        var gate2 = new YardGateEvent
        {
            Id = 2,
            CompanyId = 1,
            YardLocationId = 1,
            EventType = "GATE_OUT",
            Folio = "GT-OUT-20261013-001",
            EventDateUtc = DateTime.UtcNow.AddHours(-2),
            TractorCode = "T-102",
            TractorPlate = "88-BB-2L",
            Trailer1Code = "R-502",
            DollyCode = null,
            DriverName = "Miguel Ángel Torres Ramos",
            DriverLicense = "LIC-FED-441290",
            CarrierCompany = "Vortex Transportes S.A. de C.V.",
            Odometer = 198400m,
            FuelLevel = "LLENO",
            CargoStatus = "CARGADO",
            SealNumber1 = "SEAL-MX-98299",
            Purpose = "DESPACHO_RUTA",
            InspectionStatus = "APROBADA",
            PhysicalInspectionId = 2,
            Remarks = "Despacho autorizado a ruta CDMX con pase de taller.",
            GuardUserName = "Oficial Roberto Domínguez"
        };

        var gate3 = new YardGateEvent
        {
            Id = 3,
            CompanyId = 2,
            YardLocationId = 3,
            EventType = "GATE_OUT",
            Folio = "GT-OUT-20261013-002",
            EventDateUtc = DateTime.UtcNow.AddHours(-1),
            TractorCode = "T-201",
            TractorPlate = "99-CC-3M",
            Trailer1Code = "C-801",
            DollyCode = null,
            DriverName = "Roberto Garza Sánchez",
            DriverLicense = "FAST-USA-881920",
            CarrierCompany = "Vortex Logistics México S.A. de C.V.",
            Odometer = 89300m,
            FuelLevel = "LLENO",
            CargoStatus = "CARGADO",
            SealNumber1 = "ISO17712-MX-998234",
            Purpose = "DESPACHO_RUTA",
            InspectionStatus = "APROBADA",
            CtpatInspectionId = 1,
            Remarks = "Cruce internacional transfer autorizado FAST Puente III.",
            GuardUserName = "Oficial James Rodriguez"
        };

        var ymov1 = new YardMovement
        {
            Id = 1,
            CompanyId = 1,
            YardLocationId = 1,
            Folio = "MOV-PAT-20261013-001",
            TrailerOrContainerCode = "R-501",
            OriginSpot = "CAJON-B-05",
            DestinationSpot = "RAMPA-02",
            HostlerUnitCode = "MULA-01",
            HostlerDriverName = "Pedro Infante Serna",
            MovementType = "A_RAMPA_CARGA",
            RequestedAtUtc = DateTime.UtcNow.AddHours(-4),
            StartedAtUtc = DateTime.UtcNow.AddHours(-3).AddMinutes(50),
            CompletedAtUtc = DateTime.UtcNow.AddHours(-3).AddMinutes(35),
            Status = "COMPLETADO",
            Priority = "URGENTE",
            Notes = "Reubicación a rampa para descarga de bobinas de acero."
        };

        var ymov2 = new YardMovement
        {
            Id = 2,
            CompanyId = 1,
            YardLocationId = 1,
            Folio = "MOV-PAT-20261013-002",
            TrailerOrContainerCode = "R-502",
            OriginSpot = "RAMPA-04",
            DestinationSpot = "TALLER-MEC-01",
            HostlerUnitCode = "MULA-01",
            HostlerDriverName = "Pedro Infante Serna",
            MovementType = "A_TALLER",
            RequestedAtUtc = DateTime.UtcNow.AddHours(-1),
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-30),
            Status = "EN_CURSO",
            Priority = "NORMAL",
            Notes = "Ingreso a taller eléctrico por foco fundido."
        };

        _context.CtpatInspectionRecords.AddRange(ctpat1, ctpat2);
        _context.YardGateEvents.AddRange(gate1, gate2, gate3);
        _context.YardMovements.AddRange(ymov1, ymov2);
    }
}
