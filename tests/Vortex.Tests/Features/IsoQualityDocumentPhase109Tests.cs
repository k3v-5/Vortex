using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Features;

public class IsoQualityDocumentPhase109Tests
{
    private readonly DefaultIsoDocumentPolicy _tcuPolicy = new();
    private readonly StrictProfileIsoDocumentPolicy _rloPolicy = new();

    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public void StandardPolicy_CalculatesAnnualReview_AndStandardRetention()
    {
        var baseDate = new DateTime(2026, 1, 1);
        var nextReview = _tcuPolicy.CalculateNextReviewDate(baseDate, "Procedimiento");
        var retentionYears = _tcuPolicy.GetActiveRetentionYears("Procedimiento");
        var alertDays = _tcuPolicy.GetPersonnelAlertThresholdDays("LICENCIA_FEDERAL");

        nextReview.Should().Be(new DateTime(2027, 1, 1));
        retentionYears.Should().Be(5);
        alertDays.Should().Be(15);
    }

    [Fact]
    public void SpecializedPolicy_CalculatesSemiAnnualReview_AndStrictRetention()
    {
        var baseDate = new DateTime(2026, 1, 1);
        var nextReview = _rloPolicy.CalculateNextReviewDate(baseDate, "Procedimiento");
        var nextReviewFormat = _rloPolicy.CalculateNextReviewDate(baseDate, "Formato");
        var retentionYears = _rloPolicy.GetActiveRetentionYears("Procedimiento");
        var alertDaysFast = _rloPolicy.GetPersonnelAlertThresholdDays("DRIVER_FAST_CARD");
        var alertDaysGeneral = _rloPolicy.GetPersonnelAlertThresholdDays("CURP");

        nextReview.Should().Be(new DateTime(2026, 7, 1));
        nextReviewFormat.Should().Be(new DateTime(2027, 1, 1));
        retentionYears.Should().Be(10);
        alertDaysFast.Should().Be(45);
        alertDaysGeneral.Should().Be(30);
    }

    [Fact]
    public void StandardPolicy_ValidateDispatchCompliance_AllowsWhenCartaPortePresent()
    {
        var tripDocs = new List<TripDocumentRecord>
        {
            new() { DocumentName = "CartaPorte", IsValidated = true }
        };

        var eval = _tcuPolicy.ValidateDispatchCompliance(tripDocs, isInternationalCross: false);
        eval.IsAllowed.Should().BeTrue();
        eval.MissingMandatoryDocuments.Should().BeEmpty();
    }

    [Fact]
    public void StandardPolicy_ValidateDispatchCompliance_BlocksWhenCartaPorteMissing()
    {
        var tripDocs = new List<TripDocumentRecord>
        {
            new() { DocumentName = "Manifiesto", IsValidated = true }
        };

        var eval = _tcuPolicy.ValidateDispatchCompliance(tripDocs, isInternationalCross: false);
        eval.IsAllowed.Should().BeFalse();
        eval.MissingMandatoryDocuments.Should().Contain("CartaPorte Digitalizada y Validada");
    }

    [Fact]
    public void SpecializedPolicy_ValidateDispatchCompliance_BlocksWhenCtpatInspectionMissing()
    {
        var tripDocs = new List<TripDocumentRecord>
        {
            new() { DocumentName = "CartaPorte", IsValidated = true }
        };

        var eval = _rloPolicy.ValidateDispatchCompliance(tripDocs, isInternationalCross: false);
        eval.IsAllowed.Should().BeFalse();
        eval.MissingMandatoryDocuments.Should().Contain("Inspección de Seguridad Seguridad 17 Puntos Validada");
    }

    [Fact]
    public void SpecializedPolicy_ValidateDispatchCompliance_RequiresBorderDocsForInternationalCross()
    {
        var tripDocs = new List<TripDocumentRecord>
        {
            new() { DocumentName = "CartaPorte", IsValidated = true },
            new() { DocumentName = "Inspeccion17Puntos", IsValidated = true }
        };

        var eval = _rloPolicy.ValidateDispatchCompliance(tripDocs, isInternationalCross: true);
        eval.IsAllowed.Should().BeFalse();
        eval.MissingMandatoryDocuments.Should().Contain("DODA / PITA con Código de Barras Validado");
        eval.MissingMandatoryDocuments.Should().Contain("Certificado de Sello de Alta Seguridad ISO 17712");
        eval.MissingMandatoryDocuments.Should().Contain("Manifiesto Binacional de Carga");
    }

    [Fact]
    public void SpecializedPolicy_ValidateDispatchCompliance_AllowsWhenAllInternationalDocsPresent()
    {
        var tripDocs = new List<TripDocumentRecord>
        {
            new() { DocumentName = "CartaPorte", IsValidated = true },
            new() { DocumentName = "Inspeccion17Puntos", IsValidated = true },
            new() { DocumentName = "DodaPita", IsValidated = true },
            new() { DocumentName = "CertificadoSelloSeguridad", IsValidated = true },
            new() { DocumentName = "ManifiestoCarga", IsValidated = true }
        };

        var eval = _rloPolicy.ValidateDispatchCompliance(tripDocs, isInternationalCross: true);
        eval.IsAllowed.Should().BeTrue();
        eval.MissingMandatoryDocuments.Should().BeEmpty();
    }

    [Fact]
    public void IntegrityHashes_ProduceDeterministicNonEmptyOutputs()
    {
        var data = "1|PR-SGC-001|Control de Documentos|rev1|2026-10-15T00:00:00Z";
        var tcuHash = _tcuPolicy.ComputeDocumentIntegrityHash(data);
        var rloHash = _rloPolicy.ComputeDocumentIntegrityHash(data);

        tcuHash.Should().NotBeNullOrWhiteSpace();
        rloHash.Should().NotBeNullOrWhiteSpace();
        tcuHash.Should().NotBe(rloHash); 
    }

    [Fact]
    public void FluentValidation_CreateIsoQualityDocumentValidator_ValidatesCorrectly()
    {
        var validator = new CreateIsoQualityDocumentValidator();

        var validReq = new CreateIsoQualityDocumentRequest(
            "PR-SGC-001",
            "Procedimiento de Control de Información Documentada",
            "Nivel 2 - Procedimiento",
            1,
            "Procedimiento",
            10,
            "Calidad y SGC",
            "Ing. Roberto Méndez",
            "Lic. Claudia Garza",
            "Dirección General",
            DateTime.UtcNow,
            "Bóveda Central",
            1,
            "5 Años - Destrucción Segura",
            "PR-SGC-001.pdf",
            ".pdf"
        );
        var validResult = validator.Validate(validReq);
        validResult.IsValid.Should().BeTrue();

        var invalidReq = validReq with { DocumentCode = "", Title = "" };
        var invalidResult = validator.Validate(invalidReq);
        invalidResult.IsValid.Should().BeFalse();
        invalidResult.Errors.Should().Contain(e => e.PropertyName == nameof(CreateIsoQualityDocumentRequest.DocumentCode));
    }

    [Fact]
    public void FluentValidation_IssueUncontrolledCopyValidator_EnforcesCopyLimits()
    {
        var validator = new IssueUncontrolledCopyValidator();

        var validReq = new IssueUncontrolledCopyRequest(
            IsoDocumentId: 10,
            RequesterName: "Juan Pérez",
            DepartmentName: "Mantenimiento",
            PurposeReason: "Consulta en taller",
            CopiesIssued: 2,
            AuthorizedBy: "Ing. Méndez"
        );
        validator.Validate(validReq).IsValid.Should().BeTrue();

        var invalidReq = validReq with { CopiesIssued = 15 };
        var invalidResult = validator.Validate(invalidReq);
        invalidResult.IsValid.Should().BeFalse();
        invalidResult.Errors.Should().Contain(e => e.PropertyName == nameof(IssueUncontrolledCopyRequest.CopiesIssued));
    }

    [Fact]
    public async Task Service_CreateAndReviseDocument_RecordsAuditLogAndHash()
    {
        var db = CreateInMemoryDbContext("TestDb_IsoCreate");
        var service = new IsoQualityDocumentService(db, new IIsoDocumentManagementPolicy[] { _tcuPolicy, _rloPolicy }, NullLogger<IsoQualityDocumentService>.Instance);

        var req = new CreateIsoQualityDocumentRequest(
            "IT-OPE-005",
            "Instrucción de Trabajo: Inspección 17 Puntos Seguridad",
            "Nivel 3 - Instrucción",
            2,
            "Instrucción",
            15,
            "Operaciones",
            "Ing. Roberto Méndez",
            "Lic. Claudia Garza",
            "Gerencia de Operaciones",
            DateTime.UtcNow,
            "Bóveda Operativa",
            1,
            "5 Años - Destrucción Segura",
            "IT-OPE-005.pdf",
            ".pdf"
        );

        var createResult = await service.CreateDocumentAsync(req, companyId: 2, user: "AUDITOR_TEST");
        createResult.IsSuccess.Should().BeTrue();
        var doc = createResult.Value!;
        doc.RevisionNumber.Should().Be(1);
        doc.FileHashSha256.Should().NotBeNullOrWhiteSpace();

        var audit = await db.IsoQualityAuditLogs.FirstOrDefaultAsync(a => a.EntityKey == "IT-OPE-005");
        audit.Should().NotBeNull();
        audit!.ActionType.Should().Be("EMISION");

        var reviseResult = await service.ReviseDocumentAsync(doc.Id, newRevision: 2, user: "AUDITOR_TEST");
        reviseResult.IsSuccess.Should().BeTrue();
        reviseResult.Value!.RevisionNumber.Should().Be(2);

        var auditRev = await db.IsoQualityAuditLogs.Where(a => a.EntityKey == "IT-OPE-005" && a.ActionType == "REVISION").FirstOrDefaultAsync();
        auditRev.Should().NotBeNull();
    }

    [Fact]
    public async Task Service_IssueUncontrolledCopy_EmbedsWatermarkAndSigns()
    {
        var db = CreateInMemoryDbContext("TestDb_IsoCopy");
        var service = new IsoQualityDocumentService(db, new IIsoDocumentManagementPolicy[] { _tcuPolicy, _rloPolicy }, NullLogger<IsoQualityDocumentService>.Instance);

        var docReq = new CreateIsoQualityDocumentRequest(
            "PG-CAL-001", "Política de Calidad Institucional", "Nivel 1 - Política", 1, "Política",
            10, "Calidad", "Director", "Auditor", "Presidente", DateTime.UtcNow, "Recepción", 1, "Permanente", "PG-CAL-001.pdf", ".pdf");
        var docRes = await service.CreateDocumentAsync(docReq, companyId: 1, user: "ADMIN");

        var copyReq = new IssueUncontrolledCopyRequest(
            IsoDocumentId: docRes.Value!.Id,
            RequesterName: "Carlos Alférez",
            DepartmentName: "Capacitación",
            PurposeReason: "Inducción a nuevo ingreso",
            CopiesIssued: 3,
            AuthorizedBy: "Lic. Garza"
        );

        var copyRes = await service.IssueUncontrolledCopyAsync(copyReq, companyId: 1, user: "ADMIN");
        copyRes.IsSuccess.Should().BeTrue();
        copyRes.Value!.WatermarkText.Should().Contain("COPIA NO CONTROLADA");
        copyRes.Value.DigitalSignatureHash.Should().NotBeNullOrWhiteSpace();
        copyRes.Value.CopiesIssued.Should().Be(3);
    }

    [Fact]
    public async Task Service_EvaluateDispatchCompliance_ReturnsCorrectDto()
    {
        var db = CreateInMemoryDbContext("TestDb_IsoDispatch");
        var service = new IsoQualityDocumentService(db, new IIsoDocumentManagementPolicy[] { _tcuPolicy, _rloPolicy }, NullLogger<IsoQualityDocumentService>.Instance);

        var tripDocReq = new CreateTripDocumentRequest(
            TripId: 501,
            TripFolio: "VIAJE-501",
            DocumentCode: "CP-501",
            DocumentName: "CartaPorte",
            DocumentFolio: "FOL-CP-0099",
            IsRequiredForDispatch: true
        );
        var created = await service.CreateTripDocumentAsync(tripDocReq, companyId: 1, user: "DISPATCHER");
        created.IsSuccess.Should().BeTrue();

        var evalInitial = await service.EvaluateDispatchComplianceAsync(501, isInternational: false, companyId: 1);
        evalInitial.IsSuccess.Should().BeTrue();
        evalInitial.Value!.IsAllowed.Should().BeFalse();

        var valRes = await service.ValidateTripDocumentAsync(
            new ValidateTripDocumentRequest(created.Value!.Id, IsValidated: true, "AUDITOR_DOC", "Documento timbrado en SAT"),
            companyId: 1,
            user: "AUDITOR_DOC"
        );
        valRes.IsSuccess.Should().BeTrue();

        var evalFinal = await service.EvaluateDispatchComplianceAsync(501, isInternational: false, companyId: 1);
        evalFinal.IsSuccess.Should().BeTrue();
        evalFinal.Value!.IsAllowed.Should().BeTrue();
        evalFinal.Value.ValidatedDocuments.Should().Be(1);
    }

    [Fact]
    public async Task Service_Kpis_CalculatesAccurateTotals()
    {
        var db = CreateInMemoryDbContext("TestDb_IsoKpis");
        var service = new IsoQualityDocumentService(db, new IIsoDocumentManagementPolicy[] { _tcuPolicy, _rloPolicy }, NullLogger<IsoQualityDocumentService>.Instance);

        var docReq = new CreateIsoQualityDocumentRequest(
            "MN-SGC-001", "Manual de Calidad ISO 9001:2015", "Nivel 1 - Manual", 1, "Manual",
            10, "Calidad", "Ing. Méndez", "Lic. Garza", "Director General", DateTime.UtcNow, "Bóveda", 1, "Permanente", "MN-SGC-001.pdf", ".pdf");
        await service.CreateDocumentAsync(docReq, companyId: 1, user: "ADMIN");

        var kpiRes = await service.GetKpisAsync(companyId: 1);
        kpiRes.IsSuccess.Should().BeTrue();
        kpiRes.Value!.TotalActiveDocuments.Should().Be(1);
        kpiRes.Value.DocumentComplianceRatePercentage.Should().Be(100.00m);
    }
}
