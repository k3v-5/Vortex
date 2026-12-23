using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Application.Features.AssignmentOrders.Validators;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Application;

public class AssignmentOrderValidatorTests
{
    private readonly CreateAssignmentOrderValidator _createValidator = new();
    private readonly UpdateAssignmentOrderStatusValidator _updateValidator = new();

    [Fact]
    public void CreateValidator_WithValidPayload_ShouldPass()
    {

        var request = new CreateAssignmentOrderRequest
        {
            CompanyId = 1,
            Serie = "OA",
            Folio = "OA-2026-9999",
            TripType = "SENCILLO",
            Origin = "Monterrey, N.L.",
            Destination = "Nuevo Laredo, Tamps.",
            UnitId = 1,
            DriverId = 1,
            ScheduledDepartureUtc = DateTime.UtcNow.AddHours(2),
            ScheduledArrivalUtc = DateTime.UtcNow.AddHours(8)
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0, "OA", "FOL-1", "SENCILLO")]
    [InlineData(-1, "OA", "FOL-1", "SENCILLO")]
    public void CreateValidator_WithInvalidCompanyId_ShouldFail(int companyId, string serie, string folio, string tripType)
    {

        var request = new CreateAssignmentOrderRequest
        {
            CompanyId = companyId,
            Serie = serie,
            Folio = folio,
            TripType = tripType
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateAssignmentOrderRequest.CompanyId));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateValidator_WithEmptyFolio_ShouldFail(string emptyFolio)
    {

        var request = new CreateAssignmentOrderRequest
        {
            CompanyId = 1,
            Serie = "OA",
            Folio = emptyFolio,
            TripType = "SENCILLO"
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateAssignmentOrderRequest.Folio));
    }

    [Fact]
    public void CreateValidator_WithInvalidTripType_ShouldFail()
    {

        var request = new CreateAssignmentOrderRequest
        {
            CompanyId = 1,
            Serie = "OA",
            Folio = "OA-1234",
            TripType = "AVION" 
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateAssignmentOrderRequest.TripType));
    }

    [Fact]
    public void CreateValidator_WhenArrivalIsBeforeDeparture_ShouldFail()
    {

        var request = new CreateAssignmentOrderRequest
        {
            CompanyId = 1,
            Serie = "OA",
            Folio = "OA-1234",
            TripType = "SENCILLO",
            ScheduledDepartureUtc = DateTime.UtcNow.AddHours(5),
            ScheduledArrivalUtc = DateTime.UtcNow.AddHours(2) 
        };

        var result = _createValidator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateAssignmentOrderRequest.ScheduledArrivalUtc));
    }

    [Theory]
    [InlineData("PROGRAMADO", true)]
    [InlineData("EN_RUTA", true)]
    [InlineData("ENTREGADO", true)]
    [InlineData("CANCELADO", true)]
    [InlineData("LIQUIDADO", true)]
    [InlineData("ESTATUS_INEXISTENTE", false)]
    [InlineData("", false)]
    public void UpdateValidator_ValidatesStatusesCorrectly(string status, bool expectedValid)
    {

        var request = new UpdateAssignmentOrderStatusRequest
        {
            NewStatus = status
        };

        var result = _updateValidator.Validate(request);

        result.IsValid.Should().Be(expectedValid);
    }
}
