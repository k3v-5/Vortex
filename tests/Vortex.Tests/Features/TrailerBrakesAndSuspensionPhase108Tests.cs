using System;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features
{
    public class TrailerBrakesAndSuspensionPhase108Tests
    {
        #region Multi-Tenant Policy Unit Tests

        [Fact]
        public void DefaultPolicy_Company1_ApprovesCompliantBrakes()
        {
            var policy = new DefaultTrailerAirBrakeAndSuspensionPolicy();
            var inspection = new AirBrakeInspection
            {
                StrokeMeasurementMmAxle1 = 45.0m,
                StrokeMeasurementMmAxle2 = 48.0m,
                LiningThicknessMmAxle1 = 10.0m,
                LiningThicknessMmAxle2 = 9.5m,
                AirPressureLeakPsiPerMin = 2.0m
            };

            var (isApproved, verdict, recommendations) = policy.EvaluateBrakeInspection(inspection);

            isApproved.Should().BeTrue();
            verdict.Should().Be("APROBADO");
            recommendations.Should().Contain("FMVSS 121");
        }

        [Fact]
        public void DefaultPolicy_Company1_RejectsExcessiveStroke()
        {
            var policy = new DefaultTrailerAirBrakeAndSuspensionPolicy();
            var inspection = new AirBrakeInspection
            {
                StrokeMeasurementMmAxle1 = 55.0m,
                StrokeMeasurementMmAxle2 = 45.0m,
                LiningThicknessMmAxle1 = 10.0m,
                LiningThicknessMmAxle2 = 9.5m,
                AirPressureLeakPsiPerMin = 1.5m
            };

            var (isApproved, verdict, recommendations) = policy.EvaluateBrakeInspection(inspection);

            isApproved.Should().BeFalse();
            verdict.Should().Be("REPARACION_REQUERIDA");
            recommendations.Should().Contain("matracas ajustadoras");
        }

        [Fact]
        public void DefaultPolicy_Company1_RejectsWornLining()
        {
            var policy = new DefaultTrailerAirBrakeAndSuspensionPolicy();
            var inspection = new AirBrakeInspection
            {
                StrokeMeasurementMmAxle1 = 40.0m,
                StrokeMeasurementMmAxle2 = 42.0m,
                LiningThicknessMmAxle1 = 5.0m,
                LiningThicknessMmAxle2 = 8.0m,
                AirPressureLeakPsiPerMin = 1.0m
            };

            var (isApproved, verdict, recommendations) = policy.EvaluateBrakeInspection(inspection);

            isApproved.Should().BeFalse();
            verdict.Should().Be("REPARACION_REQUERIDA");
            recommendations.Should().Contain("Cambio de balatas");
        }

        [Fact]
        public void DefaultPolicy_Company1_RejectsAirLeakExceedingTolerance()
        {
            var policy = new DefaultTrailerAirBrakeAndSuspensionPolicy();
            var inspection = new AirBrakeInspection
            {
                StrokeMeasurementMmAxle1 = 40.0m,
                StrokeMeasurementMmAxle2 = 42.0m,
                LiningThicknessMmAxle1 = 8.0m,
                LiningThicknessMmAxle2 = 8.0m,
                AirPressureLeakPsiPerMin = 4.2m
            };

            var (isApproved, verdict, recommendations) = policy.EvaluateBrakeInspection(inspection);

            isApproved.Should().BeFalse();
            verdict.Should().Be("RECHAZADO");
            recommendations.Should().Contain("Fuga neumática");
        }

        [Fact]
        public void StrictProfilePolicy_Company2_RejectsStrokeAboveStrictTolerance()
        {
            var stdPolicy = new DefaultTrailerAirBrakeAndSuspensionPolicy();
            var specializedPolicy = new StrictProfileTrailerAirBrakeAndSuspensionPolicy();

            var inspection = new AirBrakeInspection
            {
                StrokeMeasurementMmAxle1 = 48.0m,
                StrokeMeasurementMmAxle2 = 42.0m,
                LiningThicknessMmAxle1 = 12.0m,
                LiningThicknessMmAxle2 = 11.0m,
                AirPressureLeakPsiPerMin = 1.5m
            };

            var stdResult = stdPolicy.EvaluateBrakeInspection(inspection);
            var specResult = specializedPolicy.EvaluateBrakeInspection(inspection);

            stdResult.IsApproved.Should().BeTrue();
            specResult.IsApproved.Should().BeFalse();
            specResult.Verdict.Should().Be("REPARACION_REQUERIDA");
            specResult.Recommendations.Should().Contain("umbral estricto");
        }

        [Fact]
        public void SuspensionPolicy_EvaluatesRideHeightCorrectly()
        {
            var policy = new DefaultTrailerAirBrakeAndSuspensionPolicy();
            var calibrationOk = new SuspensionCalibration
            {
                RideHeightTargetMm = 381.0m,
                RideHeightActualMm = 383.0m,
                AirBagCondition = "BUENA",
                ShockAbsorberStatus = "OPERATIVO"
            };

            var calibrationBad = new SuspensionCalibration
            {
                RideHeightTargetMm = 381.0m,
                RideHeightActualMm = 395.0m,
                AirBagCondition = "BUENA",
                ShockAbsorberStatus = "OPERATIVO"
            };

            var resOk = policy.EvaluateSuspensionCalibration(calibrationOk);
            var resBad = policy.EvaluateSuspensionCalibration(calibrationBad);

            resOk.IsApproved.Should().BeTrue();
            resOk.Status.Should().Be("CALIBRADA");

            resBad.IsApproved.Should().BeFalse();
            resBad.Status.Should().Be("REQUIERE_NIVELACION");
        }

        [Fact]
        public void Policy_GeneratesImmutableDigest()
        {
            var policy = new DefaultTrailerAirBrakeAndSuspensionPolicy();

            var digest = policy.GenerateIntegrityDigest("AirBrakeInspection", 101, "REM-5301", "INSPECTION_CREATED", "Approved");

            digest.Should().NotBeNullOrWhiteSpace();
            digest.Length.Should().Be(64);
        }

        #endregion

        #region FluentValidation Validator Tests

        [Fact]
        public void OrderRequestValidator_ValidatesRequiredFields()
        {
            var validator = new CreateTrailerBrakeOrderRequestValidator();

            var invalid = new CreateTrailerBrakeOrderRequest(
                CompanyId: 0,
                TrailerNumber: "",
                TrailerType: "",
                Subtype: "",
                MaintenanceType: "",
                Priority: "",
                WorkshopName: "",
                MechanicName: "",
                OdometerKm: 0,
                ScheduledDate: DateTime.UtcNow,
                Observations: null
            );

            var result = validator.Validate(invalid);
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "CompanyId");
            result.Errors.Should().Contain(e => e.PropertyName == "TrailerNumber");
            result.Errors.Should().Contain(e => e.PropertyName == "TrailerType");
            result.Errors.Should().Contain(e => e.PropertyName == "MaintenanceType");
            result.Errors.Should().Contain(e => e.PropertyName == "WorkshopName");
        }

        [Fact]
        public void BrakeInspectionRequestValidator_ValidatesMeasurements()
        {
            var validator = new CreateAirBrakeInspectionRequestValidator();

            var invalid = new CreateAirBrakeInspectionRequest(
                CompanyId: 1,
                TrailerBrakeOrderId: null,
                TrailerNumber: "REM-01",
                InspectorName: "Juan",
                BrakeChamberType: "Tipo 30/30",
                StrokeMeasurementMmAxle1: 0,
                StrokeMeasurementMmAxle2: -1,
                StrokeMeasurementMmAxle3: null,
                LiningThicknessMmAxle1: 0,
                LiningThicknessMmAxle2: 0,
                DrumDiameterMmAxle1: 400,
                DrumDiameterMmAxle2: 400,
                AirPressureLeakPsiPerMin: 1.0m,
                Recommendations: null
            );

            var result = validator.Validate(invalid);
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "StrokeMeasurementMmAxle1");
            result.Errors.Should().Contain(e => e.PropertyName == "StrokeMeasurementMmAxle2");
            result.Errors.Should().Contain(e => e.PropertyName == "LiningThicknessMmAxle1");
            result.Errors.Should().Contain(e => e.PropertyName == "LiningThicknessMmAxle2");
        }

        [Fact]
        public void SuspensionRequestValidator_ValidatesHeightAndTechnician()
        {
            var validator = new CreateSuspensionCalibrationRequestValidator();

            var invalid = new CreateSuspensionCalibrationRequest(
                CompanyId: 1,
                TrailerBrakeOrderId: null,
                TrailerNumber: "",
                SuspensionType: "Hendrickson",
                RideHeightTargetMm: 0,
                RideHeightActualMm: 0,
                AirBagCondition: "BUENA",
                ShockAbsorberStatus: "OPERATIVO",
                AxleAlignmentDeviationDegrees: 0,
                CalibratedBy: ""
            );

            var result = validator.Validate(invalid);
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "TrailerNumber");
            result.Errors.Should().Contain(e => e.PropertyName == "RideHeightTargetMm");
            result.Errors.Should().Contain(e => e.PropertyName == "RideHeightActualMm");
            result.Errors.Should().Contain(e => e.PropertyName == "CalibratedBy");
        }

        [Fact]
        public void PneumaticValveRequestValidator_ValidatesCodeAndType()
        {
            var validator = new CreatePneumaticValveConfigRequestValidator();

            var invalid = new CreatePneumaticValveConfigRequest(
                CompanyId: 1,
                ValveCode: "",
                ValveType: "",
                Manufacturer: "Bendix",
                PartNumber: "1234",
                OperatingPressurePsi: 0,
                RelayCrackPressurePsi: 4.5m,
                AbsBlinkCode: null,
                Notes: null
            );

            var result = validator.Validate(invalid);
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "ValveCode");
            result.Errors.Should().Contain(e => e.PropertyName == "ValveType");
            result.Errors.Should().Contain(e => e.PropertyName == "OperatingPressurePsi");
        }

        [Fact]
        public void Nom068CertificationRequestValidator_ValidatesVinPlatesSticker()
        {
            var validator = new CreateNom068CertificationRequestValidator();

            var invalid = new CreateNom068CertificationRequest(
                CompanyId: 1,
                TrailerNumber: "REM-01",
                TrailerVin: "",
                Plates: "",
                AuthorizedInspectionUnit: "UVV",
                TechnicianLicense: "LIC",
                StickerNumber: "",
                BrakesScore: 90,
                SuspensionScore: 90,
                TiresScore: 90,
                LightsAndElectricalScore: 90,
                Observations: null
            );

            var result = validator.Validate(invalid);
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "TrailerVin");
            result.Errors.Should().Contain(e => e.PropertyName == "Plates");
            result.Errors.Should().Contain(e => e.PropertyName == "StickerNumber");
        }

        #endregion
    }
}
