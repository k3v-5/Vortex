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
    private async Task SeedDemoPart42Async(CancellationToken cancellationToken)
    {

        var f45Booth1 = new HighwayTollBooth
        {
            CompanyId = 1,
            BoothCode = "CAS-TEPOTZOTLAN",
            BoothName = "Plaza de Cobro Tepotzotlán No. 4",
            HighwaySection = "Autopista México - Querétaro Km 43+000",
            ConcessionaireName = "CAPUFE",
            State = "Estado de México",
            Municipality = "Tepotzotlán",
            Latitude = 19.7153,
            Longitude = -99.2231,
            RateC2 = 180.00m,
            RateC3 = 230.00m,
            RateC4 = 310.00m,
            RateC5 = 480.00m, 
            RateC6 = 570.00m, 
            RateC7 = 640.00m,
            RateC8 = 720.00m,
            RateC9 = 850.00m, 
            Status = "ACTIVO",
            Notes = "Plaza de cobro troncal en el corredor México - Laredo."
        };

        var f45Booth2 = new HighwayTollBooth
        {
            CompanyId = 1,
            BoothCode = "CAS-PALMILLAS",
            BoothName = "Plaza de Cobro Palmillas No. 5",
            HighwaySection = "Autopista México - Querétaro Km 148+000",
            ConcessionaireName = "CAPUFE",
            State = "Querétaro",
            Municipality = "San Juan del Río",
            Latitude = 20.3541,
            Longitude = -99.9872,
            RateC2 = 195.00m,
            RateC3 = 250.00m,
            RateC4 = 330.00m,
            RateC5 = 510.00m,
            RateC6 = 610.00m,
            RateC7 = 690.00m,
            RateC8 = 780.00m,
            RateC9 = 920.00m,
            Status = "ACTIVO",
            Notes = "Punto de alta afluencia para tráfico industrial del Bajío."
        };

        var f45Booth3 = new HighwayTollBooth
        {
            CompanyId = 2,
            BoothCode = "CAS-SABINAS-NLD",
            BoothName = "Plaza de Cobro Sabinas Victoria No. 34",
            HighwaySection = "Autopista Monterrey - Nuevo Laredo Km 100+000",
            ConcessionaireName = "CAPUFE",
            State = "Nuevo León",
            Municipality = "Sabinas Victoria",
            Latitude = 26.5023,
            Longitude = -100.1834,
            RateC2 = 290.00m,
            RateC3 = 380.00m,
            RateC4 = 490.00m,
            RateC5 = 680.00m,
            RateC6 = 820.00m,
            RateC7 = 910.00m,
            RateC8 = 1040.00m,
            RateC9 = 1250.00m,
            Status = "ACTIVO",
            Notes = "Corredor Seguridad estratégico de exportación hacia Texas."
        };

        var f45Tag1 = new ElectronicTollTag
        {
            CompanyId = 1,
            TagNumber = "IAVE-9988112233",
            TagProvider = "IAVE",
            AssignedVehicleEconomicNumber = "T-101",
            AssignedDriverFullName = "Juan Pérez Operador",
            BalanceAmount = 4500.00m,
            Status = "ACTIVO",
            ActivationDateUtc = DateTime.UtcNow.AddMonths(-6),
            LastRechargeDateUtc = DateTime.UtcNow.AddDays(-2),
            Notes = "Tag instalado en parabrisas de tractocamión T-101."
        };

        var f45Tag2 = new ElectronicTollTag
        {
            CompanyId = 2,
            TagNumber = "TELEVIA-5544332211",
            TagProvider = "TELEVIA",
            AssignedVehicleEconomicNumber = "T-102",
            AssignedDriverFullName = "Carlos Mendoza Conductor",
            BalanceAmount = 8200.00m,
            Status = "ACTIVO",
            ActivationDateUtc = DateTime.UtcNow.AddMonths(-3),
            LastRechargeDateUtc = DateTime.UtcNow.AddDays(-1),
            Notes = "Tag corporativo telepeaje post-pago cuenta Vortex Seguridad."
        };

        var f45Route1 = new TollRouteConfig
        {
            CompanyId = 1,
            RouteCode = "RUT-CDMX-QRO-MTY",
            RouteName = "Ruta Troncal México - Monterrey Directo",
            OriginCity = "Ciudad de México",
            DestinationCity = "Monterrey",
            TotalDistanceKm = 920,
            ExpectedTollCostC5 = 2650.00m,
            ExpectedTollCostC9 = 4850.00m,
            Status = "ACTIVO",
            Notes = "Cruza 6 plazas de cobro CAPUFE y concesiones estatales."
        };

        var f45Cross1 = new TollCrossRecord
        {
            CompanyId = 1,
            CrossFolio = "TX-2026-00001",
            TagNumber = "IAVE-9988112233",
            TollBoothName = "Plaza de Cobro Tepotzotlán No. 4",
            HighwayName = "Autopista México - Querétaro",
            VehicleEconomicNumber = "T-101",
            DriverFullName = "Juan Pérez Operador",
            TripAssignmentFolio = "ASIG-2026-0001",
            CrossDateUtc = DateTime.UtcNow.AddHours(-10),
            AxleConfigurationKey = "C5",
            DebitedAmount = 480.00m,
            MatchedStatus = "CONCILIADO_VIAJE",
            SatInvoiceUuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            IsApprovedForSettlement = true,
            Notes = "Conciliado automáticamente con asignación ASIG-2026-0001."
        };

        var f45Cross2 = new TollCrossRecord
        {
            CompanyId = 1,
            CrossFolio = "TX-2026-00002",
            TagNumber = "IAVE-9988112233",
            TollBoothName = "Plaza de Cobro Palmillas No. 5",
            HighwayName = "Autopista México - Querétaro",
            VehicleEconomicNumber = "T-101",
            DriverFullName = "Juan Pérez Operador",
            TripAssignmentFolio = "ASIG-2026-0001",
            CrossDateUtc = DateTime.UtcNow.AddHours(-8),
            AxleConfigurationKey = "C5",
            DebitedAmount = 510.00m,
            MatchedStatus = "CONCILIADO_VIAJE",
            SatInvoiceUuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            IsApprovedForSettlement = true,
            Notes = "Conciliado en ruta troncal."
        };

        var f45Cross3 = new TollCrossRecord
        {
            CompanyId = 1,
            CrossFolio = "TX-2026-00003",
            TagNumber = "IAVE-9988112233",
            TollBoothName = "Plaza de Cobro Palmillas No. 5",
            HighwayName = "Autopista México - Querétaro",
            VehicleEconomicNumber = "T-101",
            DriverFullName = "Juan Pérez Operador",
            TripAssignmentFolio = "ASIG-2026-0001",
            CrossDateUtc = DateTime.UtcNow.AddHours(-8).AddMinutes(1),
            AxleConfigurationKey = "C5",
            DebitedAmount = 510.00m,
            MatchedStatus = "EN_DISPUTA",
            DisputedReason = "DOBLE_CARGO",
            IsApprovedForSettlement = false,
            Notes = "Posible lectura duplicada de antena en carril 3."
        };

        var f45Dispute1 = new TollDisputeClaim
        {
            CompanyId = 1,
            ClaimFolio = "ACL-2026-0001",
            CrossRecordId = 3,
            TagNumber = "IAVE-9988112233",
            DisputeReason = "DOBLE_CARGO",
            ClaimStatus = "REPORTADO",
            ClaimAmount = 510.00m,
            RefundAmount = 0m,
            ConcessionaireTicketNumber = "CAPUFE-TKT-998811",
            ResolutionNotes = "Reporte ingresado ante portal CAPUFE por cobro duplicado con 1 minuto de diferencia."
        };

        _context.HighwayTollBooths.AddRange(f45Booth1, f45Booth2, f45Booth3);
        _context.ElectronicTollTags.AddRange(f45Tag1, f45Tag2);
        _context.TollRouteConfigs.Add(f45Route1);
        _context.TollCrossRecords.AddRange(f45Cross1, f45Cross2, f45Cross3);
        _context.TollDisputeClaims.Add(f45Dispute1);
    }
}
