using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01105TicketDetailAndTimeOffTests
{
    private static (ServiceDeskService service, VortexDbContext db) CreateServiceDeskHarness()
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01105_SD_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IServiceDeskPolicy>(It.IsAny<int>()))
            .Returns(new ServiceDeskDefaultPolicy());
        return (new ServiceDeskService(db, policyMock.Object), db);
    }

    private static (WorkforceAttendanceService service, VortexDbContext db) CreateWorkforceHarness()
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01105_WF_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IWorkforceAttendancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultWorkforceAttendancePolicy());
        return (new WorkforceAttendanceService(db, policyMock.Object), db);
    }

    [Fact]
    public async Task TicketTiDetail_ShouldManageAssignees_SlaCommitmentDates_AndBase64Attachments()
    {
        var (service, db) = CreateServiceDeskHarness();
        await using var _ = db;

        db.Companies.Add(new Company(1, "VORTEX-01", "Vortex Logistics", "VLO010101AAA", "REG-1"));
        db.SystemUsers.Add(new SystemUser(1, "ana.ti", "ana@vortex.local", "Ana Soporte", "hash", 1, false, true));
        db.UserSecurityCredentials.Add(new UserSecurityCredential
        {
            CompanyId = 1,
            UserId = 2,
            Username = "luis.dev",
            PasswordHash = "h",
            Status = "ACTIVO"
        });
        await db.SaveChangesAsync();

        var assignees = await service.ListLegacyTiAssigneeUsersAsync(1);
        assignees.IsSuccess.Should().BeTrue();
        assignees.Value.Select(u => u.UserName).Should().Contain(new[] { "ana.ti", "luis.dev" });

        var created = await service.CreateLegacyTiTicketAsync(
            new CreateLegacyTiTicketRequest(1, "Error timbre", "Detalle inicial", "Carlos", "Facturacion", "PC-10"),
            "Carlos");
        created.IsSuccess.Should().BeTrue();
        var ticketId = created.Value.TicketId;

        var today = DateTime.UtcNow.Date;
        var n1 = await service.SaveLegacyTiTicketDetailAsync(
            new SaveLegacyTiTicketDetailRequest(ticketId, 1, "Timbrado SAT", "Ajuste XML", today.AddDays(1), null, "ana.ti", 4, "N1"),
            "SUPERVISOR");
        n1.IsSuccess.Should().BeTrue();
        n1.Value.CommitmentDateUtc!.Value.Date.Should().Be(today);
        n1.Value.ServiceLevelCode.Should().Be("N1");
        n1.Value.AssignedToUserName.Should().Be("ana.ti");

        var n2 = await service.SaveLegacyTiTicketDetailAsync(
            new SaveLegacyTiTicketDetailRequest(ticketId, 1, "Timbrado SAT", "Ajuste XML", today.AddDays(1), null, "luis.dev", 6, "N2"),
            "SUPERVISOR");
        n2.Value.CommitmentDateUtc!.Value.Date.Should().Be(today.AddDays(2));

        var n3 = await service.SaveLegacyTiTicketDetailAsync(
            new SaveLegacyTiTicketDetailRequest(ticketId, 1, "Timbrado SAT", "Ajuste XML", today.AddDays(1), null, "luis.dev", 8, "N3"),
            "SUPERVISOR");
        n3.Value.CommitmentDateUtc!.Value.Date.Should().Be(today.AddDays(3));

        var badUpload = await service.UploadLegacyTiTicketAttachmentAsync(
            new UploadLegacyTiTicketAttachmentRequest(ticketId, 1, "log.txt", "LOG", "NOT_VALID_BASE64"),
            "ana.ti");
        badUpload.IsSuccess.Should().BeFalse();

        var okB64 = Convert.ToBase64String(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D });
        var uploaded = await service.UploadLegacyTiTicketAttachmentAsync(
            new UploadLegacyTiTicketAttachmentRequest(ticketId, 1, "evidencia_xml.pdf", "EVIDENCIA", okB64),
            "ana.ti");
        uploaded.IsSuccess.Should().BeTrue();
        uploaded.Value.FileExtension.Should().Be(".pdf");

        var detail = await service.GetLegacyTiTicketDetailAsync(1, ticketId);
        detail.Value.Attachments.Should().ContainSingle(a => a.FileName == "evidencia_xml.pdf");

        var deleted = await service.DeleteLegacyTiTicketAttachmentAsync(1, ticketId, uploaded.Value.AttachmentId, "ana.ti");
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await service.GetLegacyTiTicketDetailAsync(1, ticketId);
        afterDelete.Value.Attachments.Should().BeEmpty();
    }

    [Fact]
    public async Task TimeOffLegacy_ShouldExcludeOperators_EnforceHourWindowAndMonthlyCap_AndSupportDeauthorizeDelete()
    {
        var (service, db) = CreateWorkforceHarness();
        await using var _ = db;

        db.Companies.Add(new Company(1, "VORTEX-01", "Vortex Logistics", "VLO010101AAA", "REG-1"));
        var operatorEmp = new Employee(101, "EMP-OP1", "Pedro Chofer", "XXXX800101AAA", "CURP800101H", "OPERADOR TRACTOCAMION", "LIC-1234", 1);
        var adminEmp = new Employee(102, "EMP-AD1", "Sofia Oficina", "YYYY850202BBB", "CURP850202M", "ANALISTA RH", null, 1);
        adminEmp.SetEmployment(new EmployeeEmployment(102, new DateTime(2022, 3, 1), "RH", "ANALISTA RH", "BASE", "DIURNA", "QUINCENAL", 500m, 15000m, 3500m, 0m, "BBVA", "123", "012"));
        db.Employees.AddRange(operatorEmp, adminEmp);
        await db.SaveChangesAsync();

        var savedEmail = await service.SaveIncidentAuthorizationEmailLegacyAsync(
            new SaveIncidentAuthorizationEmailRequest(null, 1, "RH", "jefe.rh@vortex.local", true, "ADMIN"));
        savedEmail.IsSuccess.Should().BeTrue();

        var opInfo = await service.GetTimeOffEmployeeInfoLegacyAsync(1, 101);
        opInfo.IsSuccess.Should().BeTrue();
        opInfo.Value.IsEligibleForTimeOff.Should().BeFalse();
        opInfo.Value.EmployeeId.Should().Be(-1);

        var adInfo = await service.GetTimeOffEmployeeInfoLegacyAsync(1, 102);
        adInfo.IsSuccess.Should().BeTrue();
        adInfo.Value.IsEligibleForTimeOff.Should().BeTrue();
        adInfo.Value.ShowHrGrid.Should().BeTrue();

        var opAttempt = await service.SaveTimeOffLegacyAsync(1, new SaveTimeOffLegacyRequest(
            null, 1, 101, null, null, null, null, null, new DateTime(2026, 6, 10), 10, 12, "Cita", savedEmail.Value.Id, "jefe.rh@vortex.local", ""));
        opAttempt.IsSuccess.Should().BeFalse();
        opAttempt.ErrorCode.Should().Be("OPERATOR_NOT_ELIGIBLE");

        var invalidHours = await service.SaveTimeOffLegacyAsync(1, new SaveTimeOffLegacyRequest(
            null, 1, 102, null, null, null, null, null, new DateTime(2026, 6, 10), 15, 14, "Tramite", savedEmail.Value.Id, "jefe.rh@vortex.local", ""));
        invalidHours.IsSuccess.Should().BeFalse();

        var juneFirst = await service.SaveTimeOffLegacyAsync(1, new SaveTimeOffLegacyRequest(
            null, 1, 102, null, null, null, null, null, new DateTime(2026, 6, 10), 10, 14, "Tramite bancario", savedEmail.Value.Id, "jefe.rh@vortex.local", "rh@vortex.local"));
        juneFirst.IsSuccess.Should().BeTrue();
        juneFirst.Value.TotalHours.Should().Be(4);
        juneFirst.Value.SubType.Should().Be("TIME-OFF");

        var juneSecond = await service.SaveTimeOffLegacyAsync(1, new SaveTimeOffLegacyRequest(
            null, 1, 102, null, null, null, null, null, new DateTime(2026, 6, 22), 9, 11, "Otro permiso", savedEmail.Value.Id, "jefe.rh@vortex.local", ""));
        juneSecond.IsSuccess.Should().BeFalse();
        juneSecond.ErrorCode.Should().Be("MONTHLY_TIMEOFF_LIMIT");

        var julyFirst = await service.SaveTimeOffLegacyAsync(1, new SaveTimeOffLegacyRequest(
            null, 1, 102, null, null, null, null, null, new DateTime(2026, 7, 5), 11, 13, "Consulta", savedEmail.Value.Id, "jefe.rh@vortex.local", ""));
        julyFirst.IsSuccess.Should().BeTrue();

        var mail = await service.SendTimeOffAuthorizationEmailLegacyAsync(1, juneFirst.Value.Id, "Sofia");
        mail.IsSuccess.Should().BeTrue();
        mail.Value.Subject.Should().Be("Autorización de Time OFF");
        mail.Value.SentCount.Should().Be(1);

        var entity = await db.TimeOffRequestRecords.FindAsync(juneFirst.Value.Id);
        entity!.ApprovalStatus = "APPROVED";
        var ext = await db.TimeOffLegacyExtensions.FirstAsync(e => e.TimeOffRequestRecordId == juneFirst.Value.Id);
        ext.ChiefAuthorized = true;
        await db.SaveChangesAsync();

        var blockedDel = await service.DeleteTimeOffLegacyAsync(1, juneFirst.Value.Id, "Sofia");
        blockedDel.IsSuccess.Should().BeFalse();

        var deauth = await service.DeauthorizeTimeOffLegacyAsync(new DeauthorizeTimeOffLegacyRequest(1, juneFirst.Value.Id, "JEFE", "JEFE1"));
        deauth.IsSuccess.Should().BeTrue();
        deauth.Value.ApprovalStatus.Should().Be("PENDING");
        deauth.Value.ChiefAuthorized.Should().BeFalse();

        var okDel = await service.DeleteTimeOffLegacyAsync(1, juneFirst.Value.Id, "Sofia");
        okDel.IsSuccess.Should().BeTrue();
    }
}
