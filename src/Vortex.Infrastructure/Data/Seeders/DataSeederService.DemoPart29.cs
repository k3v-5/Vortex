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
    private async Task SeedDemoPart29Async(CancellationToken cancellationToken)
    {

        var policy1 = new VehicleCargoInsurancePolicy
        {
            Id = 1,
            CompanyId = 1,
            PolicyFolio = "POL-2026-GNP-883",
            InsuranceCarrierName = "GNP Seguros",
            PolicyType = "VEHICULO_AMPLIA",
            UnitId = 1,
            UnitEconomicNumber = "T-101",
            TrailerId = 1,
            TrailerEconomicNumber = "R-5301",
            PolicyStartUtc = DateTime.UtcNow.AddMonths(-3),
            PolicyExpirationUtc = DateTime.UtcNow.AddMonths(9),
            InsuredSumAmount = 3500000m,
            AnnualPremiumAmount = 65000m,
            DeductiveMaterialDamagePercent = 5.0m,
            DeductiveTotalTheftPercent = 10.0m,
            DeductiveCargoPercent = 10.0m,
            ContactPhoneEmergency = "800-400-9000",
            AgentBrokerName = "Lic. Fernando Garza (Broker Monterrey)",
            PolicyStatus = "VIGENTE",
            Notes = "Póliza anual de tractocamión y semirremolque con endoso de carga general.",
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-3),
            CreatedBy = "SISTEMAS"
        };

        var policy2 = new VehicleCargoInsurancePolicy
        {
            Id = 2,
            CompanyId = 2,
            PolicyFolio = "POL-USA-QUALITAS-102",
            InsuranceCarrierName = "Quálitas Compañía de Seguros",
            PolicyType = "CROSS_BORDER_DOT",
            UnitId = 2,
            UnitEconomicNumber = "T-202",
            TrailerId = 2,
            TrailerEconomicNumber = "R-5302",
            PolicyStartUtc = DateTime.UtcNow.AddMonths(-2),
            PolicyExpirationUtc = DateTime.UtcNow.AddMonths(10),
            InsuredSumAmount = 20000000m, 
            AnnualPremiumAmount = 98000m,
            DeductiveMaterialDamagePercent = 5.0m,
            DeductiveTotalTheftPercent = 5.0m,
            DeductiveCargoPercent = 5.0m,
            ContactPhoneEmergency = "800-800-2880",
            AgentBrokerName = "International Freight Brokers McAllen TX",
            PolicyStatus = "VIGENTE",
            Notes = "Póliza especializada con cobertura integral en México y Estados Unidos (DOT / FMCSA MC-984210).",
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-2),
            CreatedBy = "SISTEMAS"
        };

        var siniestro1 = new AccidentSiniestroRecord
        {
            Id = 1,
            CompanyId = 1,
            SiniestroFolio = "SIN-2026-0001",
            InsuranceReportNumber = "REP-SIN-2026-0042",
            InsurancePolicyId = 1,
            UnitId = 1,
            UnitEconomicNumber = "T-101",
            TrailerEconomicNumber = "R-5301",
            OperatorEmployeeId = 1,
            OperatorName = "Juan Pérez Martínez",
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-2026-001",
            SiniestroType = "COLISION",
            IncidentDateUtc = DateTime.UtcNow.AddDays(-10),
            HighwayLocationDescription = "Carretera Federal 57 México-Laredo Km 182+500",
            Latitude = 23.6500m,
            Longitude = -100.6400m,
            SiniestroSeverity = "MODERADO",
            HasInjuries = false,
            InjuredPersonsCount = 0,
            HasFatalities = false,
            FatalitiesCount = 0,
            IsCompanyAtFault = false,
            RequiresCraneTowTruck = false,
            TowYardLocation = string.Empty,
            SiniestroStatus = "DICTAMINADO",
            DriverDeclarationStatement = "Vehículo particular frenó abruptamente en zona de obras. Se maniobró defensivamente evitando volcadura.",
            LegalRepresentativeAssigned = "Lic. Roberto Treviño (Despacho Pericial)",
            Notes = "Ajustador de GNP acudió al sitio. Convenio firmado ante Guardia Nacional.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
            CreatedBy = "SISTEMAS"
        };

        var assessment1 = new SiniestroAdjusterAssessment
        {
            Id = 1,
            CompanyId = 1,
            AccidentSiniestroRecordId = 1,
            AdjusterFullName = "Ing. Mauricio Valdés Gómez",
            InsuranceCompanyName = "GNP Seguros",
            AdjusterLicenseNumber = "CNSF-AJUST-98214",
            AdjusterContactPhone = "818-340-9920",
            AssessmentDateUtc = DateTime.UtcNow.AddDays(-8),
            ResponsibilityVerdict = "TERCERO_RESPONSABLE",
            TractorDamageVerdict = "REPARABLE_TALLER",
            TrailerDamageVerdict = "SIN_DANO",
            CargoDamageVerdict = "REPARABLE_TALLER",
            EstimatedTractorRepairCost = 85000m,
            EstimatedTrailerRepairCost = 0m,
            EstimatedCargoLossCost = 42000m,
            EstimatedThirdPartyDamageCost = 0m,
            TotalEstimatedLossAmount = 127000m,
            DeductiblePayableAmount = 0m,
            AssignedWorkshopName = "Kenworth del Norte Taller Certificado Monterrey",
            SettlementAgreementNumber = "COT-KW-2026-981",
            AssessmentNotes = "Daño limitado a defensa frontal, faro derecho y fibra de cofre. Tercero aceptó 100% de culpa y entregó pase de taller de AXA.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-8),
            CreatedBy = "SISTEMAS"
        };

        var claim1 = new CargoDamageClaimRecord
        {
            Id = 1,
            CompanyId = 1,
            ClaimFolio = "REC-CARGA-2026-0012",
            AccidentSiniestroRecordId = 1,
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-2026-001",
            CustomerId = 1,
            CustomerBusinessName = "Ternium México S.A. de C.V.",
            GoodsDescription = "Rollos de Lámina Galvanizada Calibre 14",
            SerialOrVinNumber = "LOTE-TERNIUM-88412",
            DamageOrigin = "FRENADO_EMERGENCIA",
            DamageExternalPart = "PE (Borde Lateral)",
            DamageType = "TD (Deformación Mecánica)",
            DamageSeverity = "SD (Leve)",
            ClaimedDamageAmount = 42000m,
            AssessedDamageAmount = 42000m,
            DeductibleApplicableAmount = 4200m, 
            InsuranceCoveredAmount = 37800m,
            OperatorLiabilityAmount = 0m, 
            CompanyAbsorbedAmount = 4200m,
            ResolutionType = "INDEMNIZADO_ASEGURADORA",
            ClaimStatus = "FINIQUITADO",
            IsQualityInspectionApproved = true,
            QualityInspectorUser = "CONTROL_CALIDAD",
            QualityInspectedAtUtc = DateTime.UtcNow.AddDays(-6),
            ResolutionNotes = "Reclamación atendida con el cliente dentro de los estándares de servicio comercial.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-7),
            CreatedBy = "SISTEMAS"
        };

        var recovery1 = new InsuranceIndemnificationRecovery
        {
            Id = 1,
            CompanyId = 1,
            RecoveryFolio = "RECUP-2026-0001",
            AccidentSiniestroRecordId = 1,
            CargoDamageClaimRecordId = 1,
            InsuranceCarrierName = "AXA Seguros / GNP Seguros",
            PaymentConcept = "REPARACION_DANOS_MATERIALES",
            IndemnifiedGrossAmount = 85000m,
            DeductibleSubtractedAmount = 0m,
            NetSettlementPaidAmount = 85000m,
            SettlementDateUtc = DateTime.UtcNow.AddDays(-2),
            Currency = "MXN",
            PaymentMethod = "TRANSFERENCIA_SPEI",
            BankReferenceTrackingNumber = "SPEI-AXA-20261012-884192",
            BankAccountId = 1,
            RecoveryStatus = "RECUPERADO",
            Notes = "Recuperación íntegra de daños mediante orden de pago SPEI de AXA Seguros.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        _context.VehicleCargoInsurancePolicies.AddRange(policy1, policy2);
        _context.AccidentSiniestroRecords.Add(siniestro1);
        _context.SiniestroAdjusterAssessments.Add(assessment1);
        _context.CargoDamageClaimRecords.Add(claim1);
        _context.InsuranceIndemnificationRecoveries.Add(recovery1);
    }
}
