using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class VendorPortalPolicyTests
{
    private readonly DefaultVendorPortalPolicy _defaultPolicy = new();
    private readonly StrictProfileVendorPortalPolicy _specializedPolicy = new();

    [Fact]
    public void DefaultPolicy_ShouldAccept32D_UpTo30Days()
    {
        var now = DateTime.UtcNow;
        var docs = new List<VendorComplianceDocument>
        {
            new() { DocumentType = "OPINION_32D", VerificationStatus = "VALIDO", IssueDate = now.AddDays(-20), ExpiryDate = now.AddDays(10) },
            new() { DocumentType = "CSF_SAT", VerificationStatus = "VALIDO", IssueDate = now.AddDays(-15) }
        };

        var result = _defaultPolicy.EvaluateCompliance(docs, now);

        result.IsCompliant.Should().BeTrue();
        result.ComplianceLevel.Should().Be("CUMPLIMIENTO_TOTAL");
        result.CanSubmitInvoices.Should().BeTrue();
        result.CanBookAppointments.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_ShouldReject32D_WhenOlderThan15Days()
    {
        var now = DateTime.UtcNow;
        var docs = new List<VendorComplianceDocument>
        {
            new() { DocumentType = "OPINION_32D", VerificationStatus = "VALIDO", IssueDate = now.AddDays(-18), ExpiryDate = now.AddDays(12) },
            new() { DocumentType = "CSF_SAT", VerificationStatus = "VALIDO", IssueDate = now.AddDays(-5) },
            new() { DocumentType = "CERTIFICADO_VTXSEC", VerificationStatus = "VALIDO", IssueDate = now.AddMonths(-1), ExpiryDate = now.AddMonths(11) }
        };

        var result = _specializedPolicy.EvaluateCompliance(docs, now);

        result.IsCompliant.Should().BeFalse();
        result.ComplianceLevel.Should().Be("NO_CONFORME");
        result.MissingOrExpiredDocuments.Should().Contain(msg => msg.Contains("15 días"));
        result.CanSubmitInvoices.Should().BeFalse();
        result.CanBookAppointments.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ShouldRequireCtpatCertificate()
    {
        var now = DateTime.UtcNow;
        var docs = new List<VendorComplianceDocument>
        {
            new() { DocumentType = "OPINION_32D", VerificationStatus = "VALIDO", IssueDate = now.AddDays(-5), ExpiryDate = now.AddDays(25) },
            new() { DocumentType = "CSF_SAT", VerificationStatus = "VALIDO", IssueDate = now.AddDays(-10) }
        };

        var result = _specializedPolicy.EvaluateCompliance(docs, now);

        result.IsCompliant.Should().BeFalse();
        result.MissingOrExpiredDocuments.Should().Contain(msg => msg.Contains("Seguridad"));
        result.CanBookAppointments.Should().BeFalse();
    }

    [Fact]
    public void DefaultPolicy_ShouldAllowDockArrival_Within60MinutesTolerance()
    {
        var scheduled = DateTime.UtcNow;
        var actual = scheduled.AddMinutes(45);

        var punctuality = _defaultPolicy.EvaluateDockPunctuality(scheduled, actual);

        punctuality.IsAllowed.Should().BeTrue();
        punctuality.Status.Should().Be("TOLERANCIA_ACEPTADA");
        punctuality.RequiresYardEscort.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ShouldRouteToYardQuarantine_WhenDelayExceeds15Minutes()
    {
        var scheduled = DateTime.UtcNow;
        var actual = scheduled.AddMinutes(22);

        var punctuality = _specializedPolicy.EvaluateDockPunctuality(scheduled, actual);

        punctuality.IsAllowed.Should().BeFalse();
        punctuality.Status.Should().Be("CUARENTENA_PATIO");
        punctuality.RequiresYardEscort.Should().BeTrue();
        punctuality.Message.Should().Contain("cuarentena");
    }

    [Fact]
    public void DefaultPolicy_ShouldAcceptCommercialDifference_Under3Percent()
    {
        decimal poTotal = 10000.00m;
        decimal xmlTotal = 10250.00m;

        var match = _defaultPolicy.EvaluatePreInvoiceMatch(xmlTotal, poTotal, hasValid32D: true, hasCtpat: false, hasSignedPod: true);

        match.IsApproved.Should().BeTrue();
        match.Status.Should().Be("APROBADA_CXP");
    }

    [Fact]
    public void SpecializedPolicy_ShouldEnforceZeroToleranceThreeWayMatch()
    {
        decimal poTotal = 50000.00m;
        decimal xmlTotal = 50050.00m;

        var match = _specializedPolicy.EvaluatePreInvoiceMatch(xmlTotal, poTotal, hasValid32D: true, hasCtpat: true, hasSignedPod: true);

        match.IsApproved.Should().BeFalse();
        match.Status.Should().Be("RECHAZADA_DIFERENCIA_IMPORTE");
        match.Message.Should().Contain("Cero tolerancia");
    }

    [Fact]
    public void SpecializedPolicy_ShouldBlockPreInvoice_WithoutSignedPod()
    {
        decimal poTotal = 25000.00m;
        decimal xmlTotal = 25000.00m;

        var match = _specializedPolicy.EvaluatePreInvoiceMatch(xmlTotal, poTotal, hasValid32D: true, hasCtpat: true, hasSignedPod: false);

        match.IsApproved.Should().BeFalse();
        match.Status.Should().Be("BLOQUEADA_FALTA_POD");
        match.Message.Should().Contain("POD");
    }
}
