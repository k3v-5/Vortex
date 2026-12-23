using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class YardManagementTests
{
    private readonly DefaultYardAndGatePolicy _defaultPolicy = new();
    private readonly StrictProfileYardAndGatePolicy _specializedPolicy = new();

    [Fact]
    public void DefaultPolicy_EvaluateNom068Inspection_WhenCriticalFails_ShouldReturnRechazado()
    {
        var items = new List<PhysicalInspectionItem>
        {
            new() { Category = "FRENOS", PointDescription = "Balatas desgastadas", IsCritical = true, Passed = false, ObservedValue = "Falla crítica", DefectSeverity = "CRITICO" },
            new() { Category = "LUCES", PointDescription = "Faros principales", IsCritical = false, Passed = true }
        };

        var result = _defaultPolicy.EvaluateNom068Inspection(items);

        result.Passed.Should().BeFalse();
        result.ResultStatus.Should().Be("RECHAZADO");
        result.HasCriticalDefects.Should().BeTrue();
        result.CriticalFailures.Should().Contain(f => f.Contains("Balatas"));
    }

    [Fact]
    public void DefaultPolicy_EvaluateNom068Inspection_WhenMinorFails_ShouldReturnCondicionadoTaller()
    {
        var items = new List<PhysicalInspectionItem>
        {
            new() { Category = "CARROCERIA", PointDescription = "Salpicadera floja", IsCritical = false, Passed = false, ObservedValue = "Tornillo suelto", DefectSeverity = "MENOR" },
            new() { Category = "LUCES", PointDescription = "Luces direccionales", IsCritical = false, Passed = true }
        };

        var result = _defaultPolicy.EvaluateNom068Inspection(items);

        result.Passed.Should().BeTrue();
        result.ResultStatus.Should().Be("CONDICIONADO_TALLER");
        result.HasCriticalDefects.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_EvaluateNom068Inspection_WhenAnyItemFails_ShouldReturnRechazado()
    {
        var items = new List<PhysicalInspectionItem>
        {
            new() { Category = "CARROCERIA", PointDescription = "Salpicadera floja", IsCritical = false, Passed = false, ObservedValue = "Tornillo suelto", DefectSeverity = "MENOR" },
            new() { Category = "LUCES", PointDescription = "Luces direccionales", IsCritical = false, Passed = true }
        };

        var result = _specializedPolicy.EvaluateNom068Inspection(items);

        result.Passed.Should().BeFalse();
        result.ResultStatus.Should().Be("RECHAZADO");
        result.HasCriticalDefects.Should().BeTrue();
    }

    [Fact]
    public void DefaultPolicy_EvaluateYardStayDuration_ShouldReflect48HoursMax()
    {
        var overstay = DateTime.UtcNow.AddHours(-50);
        var result = _defaultPolicy.EvaluateYardStayDuration(overstay, "CARGADO");

        result.IsOverdue.Should().BeTrue();
        result.AlertLevel.Should().Be("CRITICO");
        result.MaxAllowedHours.Should().Be(48.0m);
    }

    [Fact]
    public void SpecializedPolicy_EvaluateYardStayDuration_ShouldReflect24HoursMax()
    {
        var overstay = DateTime.UtcNow.AddHours(-26);
        var result = _specializedPolicy.EvaluateYardStayDuration(overstay, "CARGADO");

        result.IsOverdue.Should().BeTrue();
        result.AlertLevel.Should().Be("CRITICO");
        result.MaxAllowedHours.Should().Be(24.0m);
    }

    [Fact]
    public void SpecializedPolicy_EvaluateCtpatInspection_WhenAllPassAndVvttVerified_ShouldReturnAprobada()
    {
        var points = Enumerable.Range(1, 17).Select(i => new CtpatInspectionPoint
        {
            PointNumber = i,
            SectionName = "CONTENEDOR",
            InspectionCriteria = $"Criterio {i}",
            IsCompliant = true
        }).ToList();

        var result = _specializedPolicy.EvaluateCtpatInspection(points, vvttVerified: true, sealNumberIso17712: "ISO17712-MX-9988");

        result.Passed.Should().BeTrue();
        result.Status.Should().Be("APROBADA_C_TPAT");
        result.SecurityAlertRequired.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_EvaluateCtpatInspection_WhenVvttMissingOrTampering_ShouldTriggerSecurityAlert()
    {
        var points = Enumerable.Range(1, 17).Select(i => new CtpatInspectionPoint
        {
            PointNumber = i,
            SectionName = "CONTENEDOR",
            InspectionCriteria = $"Criterio {i}",
            IsCompliant = i != 5,
            AnomalyDescription = i == 5 ? "Pared frontal con remaches nuevos sospechosos" : null
        }).ToList();

        var result = _specializedPolicy.EvaluateCtpatInspection(points, vvttVerified: false, sealNumberIso17712: "ISO17712-MX-9988");

        result.Passed.Should().BeFalse();
        result.Status.Should().Be("RECHAZADA_RIESGO_CRITICO");
        result.SecurityAlertRequired.Should().BeTrue();
    }

    [Fact]
    public void ValidateGateOut_ForCompany2_ShouldBlockIfCtpatMissing()
    {
        var gateEvent = new YardGateEvent
        {
            CompanyId = 2,
            EventType = "GATE_OUT",
            TractorCode = "TR-202",
            DriverName = "Homero Simpson",
            CargoStatus = "CARGADO",
            SealNumber1 = "ISO-12345"
        };

        var nom068 = new PhysicalInspectionRecord { ResultStatus = "APROBADO" };

        var result = _specializedPolicy.ValidateGateOut(gateEvent, nom068, ctpatInspection: null);

        result.CanExit.Should().BeFalse();
        result.DecisionStatus.Should().Be("BLOQUEADO");
        result.BlockingReasons.Should().Contain(r => r.Contains("Seguridad"));
    }
}
