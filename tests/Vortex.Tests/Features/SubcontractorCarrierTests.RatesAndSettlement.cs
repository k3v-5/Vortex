using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;
public partial class SubcontractorCarrierTests
{
    [Fact]
    public async Task Company1_CreateTripAgreement_CalculatesVatAndRetentionCorrectly()
    {

        var carrier = new SubcontractorCarrier
        {
            CompanyId = 1,
            Code = "PERM-030",
            LegalName = "Fletes Carretera del Sol",
            Rfc = "FCS150303TR1",
            Status = SubcontractorCarrierStatus.Active
        };
        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync();

        var req = new CreateSubcontractorTripAgreementRequest(
            CompanyId: 1,
            SubcontractorCarrierId: carrier.Id,
            OrderId: 201,
            OrderFolio: "PED-2026-001",
            RouteDescription: "Monterrey -> Laredo TX",
            FreightSubtotal: 50000m,
            VatRate: 0.16m,
            VatRetentionRate: 0.04m
        );

        var result = await _service.CreateTripAgreementAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.FreightSubtotal.Should().Be(50000m);
        result.Value.VatAmount.Should().Be(8000m);
        result.Value.VatRetentionAmount.Should().Be(2000m);
        result.Value.TotalAgreedAmount.Should().Be(56000m);
        result.Value.AdvancesPaidAmount.Should().Be(0m);
        result.Value.PendingBalanceAmount.Should().Be(56000m);
    }

    [Fact]
    public async Task Company2_CreateTripAgreement_StrictRetentionCheck()
    {

        var carrier = new SubcontractorCarrier
        {
            CompanyId = 2,
            Code = "PERM-040",
            LegalName = "Transportes Especializados E2",
            Rfc = "TEE190808MM4",
            Status = SubcontractorCarrierStatus.Active
        };
        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync();

        var req = new CreateSubcontractorTripAgreementRequest(
            CompanyId: 2,
            SubcontractorCarrierId: carrier.Id,
            OrderId: 202,
            OrderFolio: "PED-2026-002",
            RouteDescription: "Saltillo -> San Antonio",
            FreightSubtotal: 80000m,
            VatRate: 0.16m,
            VatRetentionRate: 0.04m
        );

        var result = await _service.CreateTripAgreementAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.VatRetentionAmount.Should().Be(3200m);
        result.Value.TotalAgreedAmount.Should().Be(89600m);
    }

    [Fact]
    public async Task Company2_RequestAdvance_Exceeding50Percent_ReturnsFailure()
    {

        var carrier = new SubcontractorCarrier
        {
            CompanyId = 2,
            Code = "PERM-050",
            LegalName = "Cargas del Bajío",
            Rfc = "CDB160707AA5",
            Status = SubcontractorCarrierStatus.Active
        };
        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync();

        var agreement = new SubcontractorTripAgreement
        {
            CompanyId = 2,
            SubcontractorCarrierId = carrier.Id,
            OrderId = 301,
            OrderFolio = "PED-301",
            FreightSubtotal = 100000m,
            VatRate = 0.16m,
            VatAmount = 16000m,
            VatRetentionRate = 0.04m,
            VatRetentionAmount = 4000m,
            TotalAgreedAmount = 112000m,
            AdvancesPaidAmount = 0m,
            Status = SubcontractorAgreementStatus.Draft
        };
        _context.SubcontractorTripAgreements.Add(agreement);
        await _context.SaveChangesAsync();

        var req = new RequestSubcontractorAdvanceRequest(
            SubcontractorTripAgreementId: agreement.Id,
            Amount: 60000m,
            Concept: "Anticipo de combustible diésel y peajes",
            DisbursementMethod: "SPEI",
            BankReference: "REF-ANT-001"
        );

        var result = await _service.RequestAdvanceAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("PERMISIONARIO_ANTICIPO_MAXIMO_50PCT");
    }

    [Fact]
    public async Task Company1_RequestAndAuthorizeAdvance_Success()
    {

        var carrier = new SubcontractorCarrier
        {
            CompanyId = 1,
            Code = "PERM-060",
            LegalName = "Fletes del Valle",
            Rfc = "FDV140404VV1",
            Status = SubcontractorCarrierStatus.Active
        };
        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync();

        var agreement = new SubcontractorTripAgreement
        {
            CompanyId = 1,
            SubcontractorCarrierId = carrier.Id,
            OrderId = 401,
            OrderFolio = "PED-401",
            FreightSubtotal = 60000m,
            VatRate = 0.16m,
            VatAmount = 9600m,
            VatRetentionRate = 0.04m,
            VatRetentionAmount = 2400m,
            TotalAgreedAmount = 67200m,
            AdvancesPaidAmount = 0m,
            Status = SubcontractorAgreementStatus.Draft
        };
        _context.SubcontractorTripAgreements.Add(agreement);
        await _context.SaveChangesAsync();

        var req = new RequestSubcontractorAdvanceRequest(
            SubcontractorTripAgreementId: agreement.Id,
            Amount: 20000m,
            Concept: "Anticipo de ruta",
            DisbursementMethod: "SPEI",
            BankReference: "SPEI-00123"
        );

        var advResult = await _service.RequestAdvanceAsync(req, CancellationToken.None);
        advResult.IsSuccess.Should().BeTrue();
        advResult.Value.Status.Should().Be(SubcontractorAdvanceStatus.Requested);

        var authResult = await _service.AuthorizeAdvanceAsync(advResult.Value.Id, "GERENTE_TRAFICO", CancellationToken.None);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(SubcontractorAdvanceStatus.Approved);
        authResult.Value.AuthorizedByUser.Should().Be("GERENTE_TRAFICO");

        var updatedAgreement = await _service.GetTripAgreementByIdAsync(agreement.Id, CancellationToken.None);
        updatedAgreement.Value.AdvancesPaidAmount.Should().Be(20000m);
        updatedAgreement.Value.PendingBalanceAmount.Should().Be(47200m);
    }

    [Fact]
    public async Task Company2_ReconcileTripInvoice_MismatchedAmount_ReturnsFailure()
    {

        var carrier = new SubcontractorCarrier
        {
            CompanyId = 2,
            Code = "PERM-070",
            LegalName = "Transportes Frontera Segura",
            Rfc = "TFS190909AA8",
            Status = SubcontractorCarrierStatus.Active
        };
        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync();

        var agreement = new SubcontractorTripAgreement
        {
            CompanyId = 2,
            SubcontractorCarrierId = carrier.Id,
            OrderId = 501,
            OrderFolio = "PED-501",
            FreightSubtotal = 40000m,
            VatRate = 0.16m,
            VatAmount = 6400m,
            VatRetentionRate = 0.04m,
            VatRetentionAmount = 1600m,
            TotalAgreedAmount = 44800m,
            AdvancesPaidAmount = 10000m,
            Status = SubcontractorAgreementStatus.Draft
        };
        _context.SubcontractorTripAgreements.Add(agreement);
        await _context.SaveChangesAsync();

        var req = new ReconcileTripInvoiceRequest(
            AgreementId: agreement.Id,
            ProviderInvoiceUuid: "A1B2C3D4-E5F6-7A8B-9C0D-1E2F3A4B5C6D",
            ProviderInvoiceAmount: 44850m,
            User: "AUDITOR_FISCAL"
        );

        var result = await _service.ReconcileTripInvoiceAsync(req, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Regla Inviolable Seguridad");
    }
}
