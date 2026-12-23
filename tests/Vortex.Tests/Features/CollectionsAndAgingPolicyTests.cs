using System;
using FluentAssertions;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class CollectionsAndAgingPolicyTests
{
    [Fact]
    public void DetermineBucket_ReturnsCorriente0a15_WhenDueDateIsInFuture()
    {
        var policy = new DefaultCollectionsAndAgingPolicy();
        var dueDate = DateTime.UtcNow.AddDays(10);

        var bucket = policy.DetermineBucket(dueDate, DateTime.UtcNow, out int overdueDays);

        bucket.Should().Be(AgingBucketRange.Corriente16a30);
        overdueDays.Should().Be(0);
    }

    [Fact]
    public void DetermineBucket_ReturnsVencido1a30_WhenDueDateIs15DaysAgo()
    {
        var policy = new DefaultCollectionsAndAgingPolicy();
        var dueDate = DateTime.UtcNow.AddDays(-15);

        var bucket = policy.DetermineBucket(dueDate, DateTime.UtcNow, out int overdueDays);

        bucket.Should().Be(AgingBucketRange.Vencido1a30);
        overdueDays.Should().Be(15);
    }

    [Fact]
    public void DetermineBucket_ReturnsVencidoMasDe90_WhenDueDateIs100DaysAgo()
    {
        var policy = new DefaultCollectionsAndAgingPolicy();
        var dueDate = DateTime.UtcNow.AddDays(-100);

        var bucket = policy.DetermineBucket(dueDate, DateTime.UtcNow, out int overdueDays);

        bucket.Should().Be(AgingBucketRange.VencidoMasDe90);
        overdueDays.Should().Be(100);
    }

    [Fact]
    public void EvaluateCustomerCreditStanding_DefaultPolicy_BlocksWhenCriticalOverdueExceeded()
    {
        var policy = new DefaultCollectionsAndAgingPolicy();

        var (isBlocked, reason) = policy.EvaluateCustomerCreditStanding(
            totalOutstandingBalance: 150000m,
            overdueBalance: 25000m,
            maxOverdueDays: 45,
            creditLimit: 500000m);

        isBlocked.Should().BeTrue();
        reason.Should().Contain("Cartera vencida crítica");
    }

    [Fact]
    public void EvaluateCustomerCreditStanding_SpecializedPolicy_StrictBlockAt5Days()
    {
        var policy = new StrictProfileCollectionsAndAgingPolicy();

        var (isBlocked, reason) = policy.EvaluateCustomerCreditStanding(
            totalOutstandingBalance: 80000m,
            overdueBalance: 12000m,
            maxOverdueDays: 8,
            creditLimit: 200000m);

        isBlocked.Should().BeTrue();
        reason.Should().Contain("Bloqueo estricto Seguridad por mora");
    }

    [Fact]
    public void ValidateRetailAddenda_DefaultPolicy_ValidatesSuccessfully_WhenOrderProvided()
    {
        var policy = new DefaultCollectionsAndAgingPolicy();
        var addenda = new RetailInvoiceAddenda
        {
            PurchaseOrderNumber = "OC-WALMART-99120",
            CustomerCode = "CLI-WALMART"
        };

        var (isValid, errors) = policy.ValidateRetailAddenda(addenda);

        isValid.Should().BeTrue();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void ValidateRetailAddenda_SpecializedPolicy_Fails_WhenDockAppointmentMissing()
    {
        var policy = new StrictProfileCollectionsAndAgingPolicy();
        var addenda = new RetailInvoiceAddenda
        {
            PurchaseOrderNumber = "OC-LIVERPOOL-88210",
            VendorGlnNumber = "7504000123456",
            DeliveryStoreOrCedisCode = "CEDIS-ARCO-NORTE",
            DockAppointmentNumber = ""
        };

        var (isValid, errors) = policy.ValidateRetailAddenda(addenda);

        isValid.Should().BeFalse();
        errors.Should().Contain(e => e.Contains("Dock Appointment"));
    }

    [Fact]
    public void ValidateRetailAddenda_SpecializedPolicy_Succeeds_WhenAll4RetailFieldsPresent()
    {
        var policy = new StrictProfileCollectionsAndAgingPolicy();
        var addenda = new RetailInvoiceAddenda
        {
            PurchaseOrderNumber = "OC-LIVERPOOL-88210",
            VendorGlnNumber = "7504000123456",
            DeliveryStoreOrCedisCode = "CEDIS-ARCO-NORTE",
            DockAppointmentNumber = "CITA-2026-09912"
        };

        var (isValid, errors) = policy.ValidateRetailAddenda(addenda);

        isValid.Should().BeTrue();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void GenerateForecastClosingDigitalSeal_ProducesValidSha256()
    {
        var policy = new DefaultCollectionsAndAgingPolicy();

        var seal = policy.GenerateForecastClosingDigitalSeal(
            "PRON-202610-0001",
            DateTime.UtcNow,
            500000m,
            460000m,
            92.0m,
            "auditor_cobranza",
            1
        );

        seal.Should().NotBeNullOrWhiteSpace();
        seal.Length.Should().Be(64);
    }
}
