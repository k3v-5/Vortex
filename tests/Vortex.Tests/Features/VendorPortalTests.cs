using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Browsers.Services;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Lookups.Services;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class VendorPortalTests
{
    private static (VortexDbContext Context, IVendorPortalService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultVendorPortalPolicy>();
        services.AddTransient<StrictProfileVendorPortalPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateVendorPortalAccountRequest>, CreateVendorPortalAccountValidator>();
        services.AddScoped<IValidator<UploadComplianceDocumentRequest>, UploadComplianceDocumentValidator>();
        services.AddScoped<IValidator<ScheduleDockAppointmentRequest>, ScheduleDockAppointmentValidator>();
        services.AddScoped<IValidator<SubmitPreInvoiceRequest>, SubmitPreInvoiceValidator>();
        services.AddScoped<IValidator<AddSubmissionObservationRequest>, AddSubmissionObservationValidator>();

        services.AddScoped<IVendorPortalService, VendorPortalService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IVendorPortalService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task CreateAccountAsync_ShouldPersistAccount_AndHashPassword()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var request = new CreateVendorPortalAccountRequest(
            CompanyId: 1,
            VendorId: 10,
            UserName: "proveedor_diesel_monterrey",
            Password: "SecurePassword123!",
            ContactName: "Lic. Carlos Ancira",
            ContactEmail: "cancira@dieselmonterrey.mx",
            ContactPhone: "818-500-1122"
        );

        var result = await service.CreateAccountAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.UserName.Should().Be("proveedor_diesel_monterrey");

        var saved = await context.VendorPortalAccounts.FirstOrDefaultAsync(a => a.UserName == "proveedor_diesel_monterrey");
        saved.Should().NotBeNull();
        saved!.PasswordHash.Should().NotBe("SecurePassword123!");
        saved.PasswordHash.Length.Should().Be(64);
    }

    [Fact]
    public async Task CreateAccountAsync_ShouldPreventDuplicateUserNames()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var request = new CreateVendorPortalAccountRequest(
            CompanyId: 1,
            VendorId: 10,
            UserName: "proveedor_dup",
            Password: "Password123!",
            ContactName: "Carlos Dup",
            ContactEmail: "carlos@dup.com",
            ContactPhone: "818-000-0000"
        );

        var first = await service.CreateAccountAsync(request);
        first.IsSuccess.Should().BeTrue();

        var second = await service.CreateAccountAsync(request);
        second.IsSuccess.Should().BeFalse();
        second.Error.Should().Contain("Ya existe una cuenta");
    }

    [Fact]
    public async Task UploadAndVerifyComplianceDocument_ShouldUpdateVerificationStatus()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var uploadReq = new UploadComplianceDocumentRequest(
            CompanyId: 1,
            VendorId: 15,
            DocumentType: "OPINION_32D",
            DocumentFolio: "SAT-32D-998811",
            FileName: "32d_sat_octubre.pdf",
            FileExtension: ".pdf",
            FileUrl: "https://storage.vortex.com/docs/32d_oct.pdf",
            IssueDate: DateTime.UtcNow.AddDays(-2),
            ExpiryDate: DateTime.UtcNow.AddDays(28)
        );

        var uploadResult = await service.UploadComplianceDocumentAsync(uploadReq);
        uploadResult.IsSuccess.Should().BeTrue();
        uploadResult.Value.VerificationStatus.Should().Be("PENDIENTE");

        var verifyReq = new VerifyComplianceDocumentRequest(
            DocumentId: uploadResult.Value.Id,
            VerificationStatus: "VALIDO",
            RejectionReason: null,
            VerifiedBy: "Auditor Fiscal SAT"
        );

        var verifyResult = await service.VerifyComplianceDocumentAsync(verifyReq);
        verifyResult.IsSuccess.Should().BeTrue();
        verifyResult.Value.VerificationStatus.Should().Be("VALIDO");
        verifyResult.Value.VerifiedBy.Should().Be("Auditor Fiscal SAT");
    }

    [Fact]
    public async Task ScheduleDockAppointmentAsync_ShouldGenerateSequentialFolio()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var request = new ScheduleDockAppointmentRequest(
            CompanyId: 1,
            YardLocationId: 1,
            VendorId: 20,
            VendorPortalAccountId: 1,
            AppointmentType: "ENTREGA_PROVEEDOR",
            ScheduledStartUtc: DateTime.UtcNow.Date.AddHours(10),
            ScheduledEndUtc: DateTime.UtcNow.Date.AddHours(11),
            AssignedDockDoor: "RAMPA-05",
            VehiclePlates: "99-AB-12",
            DriverName: "Operador Jorge Ramos",
            DriverPhone: "811-999-8877",
            CargoDescription: "Tarimas con filtros y aceite",
            PalletsOrPackagesCount: 18,
            PurchaseOrderId: null,
            AssignmentOrderId: null,
            Remarks: "Cita normal de entrega de refacciones"
        );

        var result = await service.ScheduleDockAppointmentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("DOCK-");
        result.Value.Status.Should().Be("PROGRAMADA");
    }

    [Fact]
    public async Task CheckInDockAppointmentAsync_ShouldEvaluatePunctualityAndSetStatus()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var scheduledStart = DateTime.UtcNow.Date.AddHours(9);
        var appt = new DockAppointment
        {
            CompanyId = 1,
            YardLocationId = 1,
            VendorId = 25,
            Folio = "DOCK-20261013-0099",
            AppointmentType = "ENTREGA_PROVEEDOR",
            ScheduledStartUtc = scheduledStart,
            ScheduledEndUtc = scheduledStart.AddHours(1),
            AssignedDockDoor = "RAMPA-01",
            VehiclePlates = "77-AZ-33",
            DriverName = "Roberto Gomez",
            Status = "PROGRAMADA"
        };
        context.DockAppointments.Add(appt);
        await context.SaveChangesAsync();

        var checkInReq = new CheckInDockAppointmentRequest(
            AppointmentId: appt.Id,
            ActualArrivalUtc: scheduledStart.AddMinutes(20),
            CheckInBy: "Oficial Ramirez Caseta 1"
        );

        var result = await service.CheckInDockAppointmentAsync(checkInReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("EN_RAMPA");
        result.Value.CheckInBy.Should().Be("Oficial Ramirez Caseta 1");
    }

    [Fact]
    public async Task SubmitPreInvoiceAsync_ShouldPreValidateAndAuthorize()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var doc = new VendorComplianceDocument
        {
            CompanyId = 1,
            VendorId = 30,
            DocumentType = "OPINION_32D",
            VerificationStatus = "VALIDO",
            IssueDate = DateTime.UtcNow.AddDays(-5),
            ExpiryDate = DateTime.UtcNow.AddDays(25),
            FileName = "32d.pdf"
        };
        context.VendorComplianceDocuments.Add(doc);
        await context.SaveChangesAsync();

        var preInvoiceReq = new SubmitPreInvoiceRequest(
            CompanyId: 1,
            VendorId: 30,
            VendorPortalAccountId: 1,
            PurchaseOrderId: null,
            AssignmentOrderId: null,
            Uuid: Guid.NewGuid().ToString(),
            Serie: "FAC",
            FolioFactura: "9901",
            InvoiceDateUtc: DateTime.UtcNow,
            Subtotal: 10000.00m,
            TaxAmount: 1600.00m,
            RetainedTaxAmount: 0m,
            Total: 11600.00m,
            Currency: "MXN",
            XmlContent: "<cfdi:Comprobante Total=\"11600.00\" />",
            PdfUrl: "https://storage.vortex.com/invoices/fac_9901.pdf",
            PodEvidenceUrl: "https://storage.vortex.com/pods/pod_9901.pdf"
        );

        var submitResult = await service.SubmitPreInvoiceAsync(preInvoiceReq);

        submitResult.IsSuccess.Should().BeTrue();
        submitResult.Value.Status.Should().Be("PRE_VALIDADA");

        var authResult = await service.AuthorizePreInvoiceAsync(submitResult.Value.Id, "Lic. Auditor CxP");

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("APROBADA_CXP");
        authResult.Value.AuthorizedBy.Should().Be("Lic. Auditor CxP");
    }

    [Fact]
    public async Task AddObservationAsync_ShouldAppendObservationToSubmission()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var sub = new VendorPreInvoiceSubmission
        {
            CompanyId = 1,
            VendorId = 35,
            Folio = "PREINV-20261013-0050",
            Uuid = Guid.NewGuid().ToString(),
            Serie = "F",
            FolioFactura = "123",
            Total = 1500m,
            Currency = "MXN",
            XmlContent = "<xml/>",
            PdfUrl = "http://pdf",
            Status = "CARGADA"
        };
        context.VendorPreInvoiceSubmissions.Add(sub);
        await context.SaveChangesAsync();

        var obsReq = new AddSubmissionObservationRequest(
            SubmissionId: sub.Id,
            Subject: "Observación de Retención de IVA",
            Comment: "Favor de corregir la retención del 4% en el XML para su autorización.",
            IsInternalOnly: false,
            CreatedByRole: "AUDITOR_CXP"
        );

        var obsResult = await service.CreateObservationAsync(obsReq);

        obsResult.IsSuccess.Should().BeTrue();
        obsResult.Value.Subject.Should().Be("Observación de Retención de IVA");

        var observations = await context.VendorSubmissionObservations
            .Where(o => o.SubmissionId == sub.Id)
            .ToListAsync();
        observations.Should().HaveCount(1);
    }

    [Theory]
    [InlineData("proveedores-portal-activos")]
    [InlineData("muelles-descarga-disponibles")]
    [InlineData("citas-muelle-activas")]
    [InlineData("tipos-evidencia-proveedor")]
    public void DynamicLookupService_ShouldContainPhase20Lookups(string lookupKey)
    {
        var mockExecutor = new Mock<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(mockExecutor.Object);

        var keys = lookupService.GetAvailableLookupKeys();

        keys.Should().Contain(lookupKey);
    }

    [Theory]
    [InlineData("citas-muelle-dock")]
    [InlineData("expediente-documental-proveedores")]
    [InlineData("prefacturas-portal-proveedores")]
    [InlineData("cuentas-portal-proveedores")]
    public void DynamicBrowserService_ShouldContainPhase20Browsers(string browserKey)
    {
        var mockExecutor = new Mock<ISqlProcedureExecutor>();
        var browserService = new DynamicBrowserService(mockExecutor.Object);

        var keys = browserService.GetAvailableBrowserKeys();

        keys.Should().Contain(browserKey);
    }
}
