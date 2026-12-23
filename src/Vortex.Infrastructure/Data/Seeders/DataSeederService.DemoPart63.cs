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
    private async Task SeedDemoPart63Async(CancellationToken cancellationToken)
    {

        if (!_context.TripDispatchAuthorizations.Any())
        {
            var req1 = new DispatchDocumentRequirement { CompanyId = 1, DocumentType = DispatchDocumentType.CartaPorteFiscal, DocumentName = "Carta Porte SAT Timbrada", Description = "Comprobante fiscal digital CFDI 4.0 con complemento carta porte 3.1", IsMandatory = true, FileExtensionAllowed = "PDF,XML" };
            var req2 = new DispatchDocumentRequirement { CompanyId = 1, DocumentType = DispatchDocumentType.PolizaSeguroMercancia, DocumentName = "Póliza de Seguro de Carga y RC", Description = "Vigencia y cobertura de mercancías y responsabilidad civil vigente", IsMandatory = true, FileExtensionAllowed = "PDF" };
            var req3 = new DispatchDocumentRequirement { CompanyId = 1, DocumentType = DispatchDocumentType.LicenciaFederalOperador, DocumentName = "Licencia Federal de Conductor", Description = "Acreditación y aptitud psicofísica SICT con categoría correspondiente", IsMandatory = true, FileExtensionAllowed = "PDF,JPG" };
            var req4 = new DispatchDocumentRequirement { CompanyId = 1, DocumentType = DispatchDocumentType.ChecklistSalidaPatio, DocumentName = "Inspección Físico-Mecánica y Seguridad", Description = "Checklist de rampa y caseta con revisión de 17 puntos críticos", IsMandatory = true, FileExtensionAllowed = "PDF" };

            var req5 = new DispatchDocumentRequirement { CompanyId = 2, DocumentType = DispatchDocumentType.CartaPorteFiscal, DocumentName = "CFDI 4.0 con Carta Porte 3.1", Description = "Timbrado obligatorio e inviolable previo a salida de patio", IsMandatory = true, FileExtensionAllowed = "PDF,XML" };
            var req6 = new DispatchDocumentRequirement { CompanyId = 2, DocumentType = DispatchDocumentType.PedimentoAduanal, DocumentName = "Pedimento Aduanal de Cruce Binacional", Description = "Validación aduanal formal para cruce Laredo TX", IsMandatory = true, AppliesToCrossBorderOnly = true, FileExtensionAllowed = "PDF,XML" };

            _context.DispatchDocumentRequirements.AddRange(req1, req2, req3, req4, req5, req6);

            var tripDisp1 = new TripDispatchAuthorization
            {
                CompanyId = 1,
                DispatchFolio = "DSP-2026-00001",
                FreightOrderId = 1,
                FreightOrderFolio = "PED-2026-00101",
                AssignmentOrderId = 1,
                AssignmentOrderFolio = "ASG-2026-00101",
                DriverEmployeeId = 1,
                DriverFullName = "Juan Manuel Pérez Delgado",
                TractorUnitCode = "TR-101",
                Trailer1Code = "REM-501",
                RouteOrigin = "Monterrey, NL",
                RouteDestination = "Nuevo Laredo, TAM",
                ScheduledDepartureTimeUtc = DateTime.UtcNow.AddHours(-4),
                ActualDepartureTimeUtc = DateTime.UtcNow.AddHours(-3.5),
                Status = TripDispatchStatus.DespachadoEnRuta,
                CartaPorteInvoiced = true,
                CartaPorteFiscalUuid = "44AA88BB-22CC-44DD-99EE-112233445566",
                SecuritySealNumber1 = "MX-SAT-882910",
                SecuritySealNumber2 = "MX-SAT-882911",
                AuthorizedBy = "JEFE_DESPACHO",
                AuthorizedAtUtc = DateTime.UtcNow.AddHours(-4.5),
                DigitalSignatureSha256 = "c0a80101beef1234567890abcdef1234567890abcdef1234567890abcdef12"
            };

            var tripDisp2 = new TripDispatchAuthorization
            {
                CompanyId = 1,
                DispatchFolio = "DSP-2026-00002",
                FreightOrderId = 2,
                FreightOrderFolio = "PED-2026-00102",
                AssignmentOrderId = 2,
                AssignmentOrderFolio = "ASG-2026-00102",
                DriverEmployeeId = 2,
                DriverFullName = "Pedro Alvarado Jiménez",
                TractorUnitCode = "TR-202",
                Trailer1Code = "REM-502",
                RouteOrigin = "San Luis Potosí, SLP",
                RouteDestination = "Ciudad de México, CDMX",
                ScheduledDepartureTimeUtc = DateTime.UtcNow.AddHours(2),
                Status = TripDispatchStatus.ListoParaDespacho,
                CartaPorteInvoiced = false,
                SecuritySealNumber1 = "MX-SAT-990123",
                AuthorizedBy = "SUPERVISOR_TURNO",
                AuthorizedAtUtc = DateTime.UtcNow.AddHours(-1)
            };

            var tripDisp3 = new TripDispatchAuthorization
            {
                CompanyId = 2,
                DispatchFolio = "DSP-2026-00003",
                FreightOrderId = 3,
                FreightOrderFolio = "PED-2026-00201",
                AssignmentOrderId = 3,
                AssignmentOrderFolio = "ASG-2026-00201",
                DriverEmployeeId = 3,
                DriverFullName = "Carlos Alberto Mendoza Ramos",
                TractorUnitCode = "TR-303",
                Trailer1Code = "REM-601",
                RouteOrigin = "Nuevo Laredo, TAM",
                RouteDestination = "Laredo, TX",
                ScheduledDepartureTimeUtc = DateTime.UtcNow.AddHours(-1),
                Status = TripDispatchStatus.PendienteDocumentacion,
                CartaPorteInvoiced = false
            };

            _context.TripDispatchAuthorizations.AddRange(tripDisp1, tripDisp2, tripDisp3);

            var tripStretch1 = new TripRouteStretchLog
            {
                CompanyId = 1,
                DispatchAuthorizationId = 1,
                DispatchFolio = "DSP-2026-00001",
                StretchOrder = 1,
                OriginLocationName = "Monterrey, NL",
                DestinationLocationName = "Sabinas Hidalgo, NL",
                DistanceKm = 100,
                EstimatedHours = 1.5m,
                IsTollHighway = true,
                CheckpointArrivalUtc = DateTime.UtcNow.AddHours(-2.5),
                CheckpointComments = "Paso por caseta Sabinas sin novedades"
            };

            var tripStretch2 = new TripRouteStretchLog
            {
                CompanyId = 1,
                DispatchAuthorizationId = 1,
                DispatchFolio = "DSP-2026-00001",
                StretchOrder = 2,
                OriginLocationName = "Sabinas Hidalgo, NL",
                DestinationLocationName = "Nuevo Laredo, TAM",
                DistanceKm = 120,
                EstimatedHours = 1.8m,
                IsTollHighway = true
            };

            _context.TripRouteStretchLogs.AddRange(tripStretch1, tripStretch2);

            var tripExc1 = new TripDispatchException
            {
                CompanyId = 1,
                DispatchAuthorizationId = 2,
                DispatchFolio = "DSP-2026-00002",
                ExceptionReasonCode = "DEMORA_ANDEN",
                Description = "Retraso de 45 minutos por carga lenta de tarimas en andén 4 del cliente",
                DelayMinutes = 45,
                ReportedByUser = "Pedro Alvarado Jiménez",
                ReportedAtUtc = DateTime.UtcNow.AddHours(-2),
                IsResolved = true,
                ResolutionNotes = "Carga terminada y validada con jefe de patio"
            };

            _context.TripDispatchExceptions.Add(tripExc1);

            var tripExpDep1 = new YardExpressDeparture
            {
                CompanyId = 1,
                DepartureFolio = "SAL-EXP-2026-00001",
                DispatchAuthorizationId = 1,
                DispatchFolio = "DSP-2026-00001",
                DepartureType = YardDepartureType.SalidaNormalDespachada,
                TractorUnitCode = "TR-101",
                TrailerCode = "REM-501",
                DriverEmployeeId = 1,
                DriverFullName = "Juan Manuel Pérez Delgado",
                DepartureOdometerKm = 125400m,
                SecuritySealNumber = "MX-SAT-882910",
                GateOfficerUser = "OFICIAL_CASETA_01",
                DepartureTimestampUtc = DateTime.UtcNow.AddHours(-3.5),
                YardGateLocationCode = "PUERTA_NORTE_1",
                DepartureHashSha256 = "11223344556677889900aabbccddeeff11223344556677889900aabbccddeeff"
            };

            _context.YardExpressDepartures.Add(tripExpDep1);
        }
    }
}
