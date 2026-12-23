using System;
using FluentAssertions;
using Vortex.Application.Features.TollAudit;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class TollAuditPolicyTests
{
    private readonly StrictProfileTollAuditPolicy _specializedPolicy = new();

    [Fact]
    public void StrictProfileTollAuditPolicy_ShouldTriggerStrictDiscrepancyAndOperatorDeduction_OnUnauthorizedBooth()
    {
        var crossing = new TollCrossingEvent
        {
            CompanyId = 2,
            CrossingFolio = "CRU-20261014-0099",
            TagNumber = "TAG-Seguridad-01",
            EconomicNumber = "T-999",
            DriverId = 55,
            DriverName = "Juan Pérez González",
            TripAssignmentId = 120,
            TripFolio = "VIAJE-VTXSEC-001",
            CrossingDateTimeUtc = DateTime.UtcNow,
            BoothCode = "CAS-DESVIO-99",
            BoothName = "Caseta Libre Fuera de Ruta",
            ChargedAmount = 450.00m,
            BilledAxleClass = "C5",
            AuthorizedAxleClass = "C5",
            GpsVerificationStatus = GpsVerificationStatus.RouteDeviation,
        };

        var auditRes = _specializedPolicy.AuditCrossingDiscrepancy(crossing, null, 5);

        auditRes.IsSuccess.Should().BeTrue();
        auditRes.Value.Should().NotBeNull();
        auditRes.Value!.DiscrepancyType.Should().Be(TollDiscrepancyType.UnauthorizedBooth);
        auditRes.Value.Resolution.Should().Be(TollDiscrepancyResolution.OperatorDeduction);
        auditRes.Value.FinancialImpact.Should().Be(450.00m);
        auditRes.Value.Notes.Should().Contain("Regla Inviolable Seguridad: Caseta fuera de corredor logístico autorizado");
    }

    [Fact]
    public void StrictProfileTollAuditPolicy_ShouldFailCrossing_WhenTripFolioMissing()
    {
        var crossing = new TollCrossingEvent
        {
            CompanyId = 2,
            TagNumber = "TAG-VTXSEC-88",
            EconomicNumber = "T-100",
            CrossingDateTimeUtc = DateTime.UtcNow,
            ChargedAmount = 250.00m,
            TripFolio = "",
        };

        var valRes = _specializedPolicy.ValidateCrossing(crossing, null, 5);

        valRes.IsSuccess.Should().BeFalse();
        valRes.Error.Should().Contain("Regla Inviolable Seguridad: El cruce de peaje debe estar asociado a una carta de porte o viaje de tráfico activo.");
    }

    [Fact]
    public void StrictProfileTollAuditPolicy_ShouldRejectStatementReconciliation_WhenUuidSatInvalid()
    {
        var statement = new TollConcessionaireStatement
        {
            CompanyId = 2,
            StatementFolio = "REMESA-E2-001",
            StatementDateUtc = DateTime.UtcNow,
            InvoiceUuid = "UUID-INVALIDO-1234",
            TotalNetAmount = 1000.00m,
        };

        var result = _specializedPolicy.ValidateConcessionaireStatementReconciliation(statement, 1000.00m);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Regla Inviolable Seguridad: La conciliación de casetas exige un UUID fiscal del SAT válido de 36 caracteres");
    }
}
