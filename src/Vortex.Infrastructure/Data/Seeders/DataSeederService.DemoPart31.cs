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
    private async Task SeedDemoPart31Async(CancellationToken cancellationToken)
    {

        var perm1 = new ThirdPartyCarrier
        {
            Id = 1,
            CompanyId = 1,
            Code = "PERM-001",
            BusinessName = "TRANSPORTES Y ENLACES DEL VALLE SA DE CV",
            CommercialName = "FLETES DEL VALLE",
            TaxIdRfc = "TEV120405AB1",
            FiscalRegime = "601",
            PostalCode = "66450",
            StreetAddress = "Av. Manuel L. Barragán 220",
            Neighborhood = "Anáhuac",
            City = "San Nicolás de los Garza",
            State = "Nuevo León",
            ContactPhone = "818-345-9900",
            ContactEmail = "facturacion@fletesdelvalle.com.mx",
            CarrierType = "LineaTransportista",
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-NL-884920",
            CommissionPercentage = 10.00m,
            RequiresCtpatCertification = false,
            IsForeignCarrier = false,
            Status = "Activo",
            Notes = "Permisionario confiable para rutas del noreste."
        };

        var perm2 = new ThirdPartyCarrier
        {
            Id = 2,
            CompanyId = 2,
            Code = "PERM-002",
            BusinessName = "LOGISTICA ESPECIALIZADA TRANSFRONTERIZA SA DE CV",
            CommercialName = "TRANSBORDER LOGISTICS",
            TaxIdRfc = "LET180912XY8",
            FiscalRegime = "601",
            PostalCode = "88275",
            StreetAddress = "Carretera Nacional Km 14.5",
            Neighborhood = "América",
            City = "Nuevo Laredo",
            State = "Tamaulipas",
            ContactPhone = "867-718-4422",
            ContactEmail = "ctpat@transborderlog.com",
            CarrierType = "SocioLogistico",
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-TAM-119284",
            CommissionPercentage = 12.50m,
            RequiresCtpatCertification = true,
            IsForeignCarrier = false,
            Status = "Activo",
            Notes = "Certificación Seguridad Nivel 2 y tractores con telemetría dual."
        };

        var bankAcc1 = new CarrierBankAccount
        {
            Id = 1,
            CompanyId = 1,
            ThirdPartyCarrierId = 1,
            BankName = "BBVA MEXICO",
            AccountNumber = "0123456789",
            ClabeInterbancaria = "012580001234567890",
            Currency = "MXN",
            AccountHolder = "TRANSPORTES Y ENLACES DEL VALLE SA DE CV",
            BranchName = "Sucursal Monterrey Centro",
            IsPrimary = true,
            Status = "Activo"
        };

        var equip1 = new CarrierAssignedEquipment
        {
            Id = 1,
            CompanyId = 1,
            ThirdPartyCarrierId = 1,
            EconomicNumber = "PERM-T01",
            LicensePlate = "88AA9A",
            VehicleYear = "2022",
            VehicleConfiguration = "T3S2",
            InsuranceCarrier = "QUALITAS COMPAÑIA DE SEGUROS",
            InsurancePolicyNumber = "POL-QUA-PERM-8821",
            InsuranceExpirationDate = DateTime.UtcNow.AddMonths(10),
            EnvironmentalPolicyNumber = "POL-AMB-4412",
            DriverFullName = "Juan Carlos Hernández López",
            DriverTaxIdRfc = "HELJ820415998",
            DriverLicenseNumber = "NL-FED-992819",
            Trailer1Plate = "44TY8A",
            Trailer1Type = "CTR001",
            Status = "Disponible"
        };

        var equip2 = new CarrierAssignedEquipment
        {
            Id = 2,
            CompanyId = 2,
            ThirdPartyCarrierId = 2,
            EconomicNumber = "PERM-T02",
            LicensePlate = "77BC1C",
            VehicleYear = "2024",
            VehicleConfiguration = "T3S3",
            InsuranceCarrier = "GNP SEGUROS",
            InsurancePolicyNumber = "POL-GNP-VTXSEC-9912",
            InsuranceExpirationDate = DateTime.UtcNow.AddMonths(11),
            EnvironmentalPolicyNumber = "POL-AMB-5591",
            DriverFullName = "Roberto Garza Quintanilla",
            DriverTaxIdRfc = "GAQR791102AA1",
            DriverLicenseNumber = "TAM-FED-100293",
            Trailer1Plate = "55UZ2B",
            Trailer1Type = "CTR001",
            Status = "Asignado"
        };

        var subTrip1 = new SubcontractedTripAssignment
        {
            Id = 1,
            CompanyId = 1,
            AssignmentFolio = "SUB-202610-00001",
            ThirdPartyCarrierId = 1,
            CarrierAssignedEquipmentId = 1,
            TripAssignmentOrderId = 101,
            ClientName = "TERNIUM MEXICO SA DE CV",
            OriginCity = "Monterrey, N.L.",
            DestinationCity = "San Luis Potosí, S.L.P.",
            AgreedFreightRate = 32000.00m,
            AdvanceFuelAmount = 6000.00m,
            AdvanceTollAmount = 2500.00m,
            AdvanceCashAmount = 1500.00m,
            Currency = "MXN",
            ScheduledDeparture = DateTime.UtcNow.AddDays(-2),
            ActualDeliveryDate = DateTime.UtcNow.AddDays(-1),
            Status = "Liquidado",
            InstructionSheetNumber = "CI-SUB-202610-00001",
            CartaPorteFolio = "CP-INT-2026-9912",
            Notes = "Carga de perfiles de acero rolado. Entregado sin novedad."
        };

        var subTrip2 = new SubcontractedTripAssignment
        {
            Id = 2,
            CompanyId = 2,
            AssignmentFolio = "SUB-202610-00002",
            ThirdPartyCarrierId = 2,
            CarrierAssignedEquipmentId = 2,
            TripAssignmentOrderId = 102,
            ClientName = "GENERAL MOTORS DE MEXICO",
            OriginCity = "Ramos Arizpe, Coah.",
            DestinationCity = "Laredo, TX",
            AgreedFreightRate = 45000.00m,
            AdvanceFuelAmount = 8000.00m,
            AdvanceTollAmount = 3500.00m,
            AdvanceCashAmount = 2000.00m,
            Currency = "MXN",
            ScheduledDeparture = DateTime.UtcNow.AddHours(-10),
            ActualDeliveryDate = null,
            Status = "Asignado",
            InstructionSheetNumber = "CI-SUB-202610-00002",
            CartaPorteFolio = "CP-INT-2026-9913",
            Notes = "Componentes automotrices para exportación FAST Lane."
        };

        var setl1 = new CarrierFreightSettlement
        {
            Id = 1,
            CompanyId = 1,
            SettlementFolio = "LIQ-PERM-202610-00001",
            SubcontractedTripAssignmentId = 1,
            ThirdPartyCarrierId = 1,
            GrossFreightAmount = 32000.00m,
            ManeuversAndAccessorials = 1500.00m,
            TaxableAmount = 33500.00m,
            IvaRate = 0.16m,
            IvaAmount = 5360.00m,
            IvaWithholdingRate = 0.04m, 
            IvaWithholdingAmount = 1340.00m,
            ResicoWithholdingRate = 0.00m,
            ResicoWithholdingAmount = 0.00m,
            TotalAdvancesDeduction = 10000.00m, 
            CargoDamageDeduction = 0.00m,
            NetPayableAmount = 27520.00m, 
            Currency = "MXN",
            SettlementDateUtc = DateTime.UtcNow.AddDays(-1),
            Status = "Pagado",
            AuthorizedBy = "Lic. Fernando Garza (Tráfico)",
            AuthorizationDateUtc = DateTime.UtcNow.AddDays(-1),
            PaymentReferenceSpei = "SPEI-BBVA-20261014-998212",
            PaymentDateUtc = DateTime.UtcNow.AddDays(-1)
        };

        var carrierRecon1 = new CarrierInvoiceReconciliation
        {
            Id = 1,
            CompanyId = 1,
            CarrierFreightSettlementId = 1,
            ThirdPartyCarrierId = 1,
            CfdiUuid = "88219922-A1B2-4C3D-8E9F-112233445566",
            InvoiceSeries = "F",
            InvoiceFolio = "1092",
            InvoiceDateUtc = DateTime.UtcNow.AddDays(-1),
            InvoiceTotalAmount = 37520.00m, 
            InvoiceIvaWithheld = 1340.00m,
            IsSatBlacklistChecked = true,
            SatBlacklistCompliant = true,
            ReconciliationStatus = "Conciliado",
            ReconciliationRemarks = "Factura validada y conciliada contra liquidación autorizada."
        };

        _context.ThirdPartyCarriers.AddRange(perm1, perm2);
        _context.CarrierBankAccounts.Add(bankAcc1);
        _context.CarrierAssignedEquipments.AddRange(equip1, equip2);
        _context.SubcontractedTripAssignments.AddRange(subTrip1, subTrip2);
        _context.CarrierFreightSettlements.Add(setl1);
        _context.CarrierInvoiceReconciliations.Add(carrierRecon1);
    }
}
