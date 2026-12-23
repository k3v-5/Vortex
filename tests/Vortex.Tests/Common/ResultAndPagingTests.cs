using Vortex.Common.Results;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Common;

public class ResultAndPagingTests
{
    [Fact]
    public void Result_Success_ShouldBeSuccessful()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeEmpty();
    }

    [Fact]
    public void Result_Failure_ShouldHaveError()
    {
        var result = Result.Failure("Ocurrió un error", "ERR_CODE");

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Ocurrió un error");
        result.ErrorCode.Should().Be("ERR_CODE");
    }

    [Fact]
    public void GenericResult_AccessingValueOnFailure_ShouldThrowInvalidOperationException()
    {
        var result = Result<string>.Failure("Falló");

        var act = () => result.Value;

        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*Cannot access Value of failed result*");
    }

    [Fact]
    public void PagedResult_CalculatesPagingPropertiesCorrectly()
    {
        var items = new List<int> { 1, 2, 3, 4, 5 };
        var paged = PagedResult<int>.Create(items, totalCount: 25, pageIndex: 2, pageSize: 5);

        paged.TotalPages.Should().Be(5);
        paged.HasPreviousPage.Should().BeTrue();
        paged.HasNextPage.Should().BeTrue();
        paged.Items.Should().HaveCount(5);
    }

    [Fact]
    public void GenericResult_JsonSerialization_OnSuccess_SerializesAndDeserializesCorrectly()
    {
        var result = Result<int>.Success(42);

        var json = System.Text.Json.JsonSerializer.Serialize(result);
        json.Should().Contain("\"isSuccess\":true");
        json.Should().Contain("\"value\":42");

        var deserialized = System.Text.Json.JsonSerializer.Deserialize<Result<int>>(json);
        deserialized.Should().NotBeNull();
        deserialized!.IsSuccess.Should().BeTrue();
        deserialized.Value.Should().Be(42);
    }

    [Fact]
    public void GenericResult_JsonSerialization_OnFailure_DoesNotThrowAndSerializesNullValue()
    {
        var result = Result<string>.Failure("Error de validación", "ERR_VAL_01");

        var json = System.Text.Json.JsonSerializer.Serialize(result);
        json.Should().Contain("\"isSuccess\":false");
        json.Should().Contain("\"errorCode\":\"ERR_VAL_01\"");
        json.Should().Contain("\"value\":null");

        var deserialized = System.Text.Json.JsonSerializer.Deserialize<Result<string>>(json);
        deserialized.Should().NotBeNull();
        deserialized!.IsFailure.Should().BeTrue();
        deserialized.Error.Should().Be("Error de validación");
        deserialized.ErrorCode.Should().Be("ERR_VAL_01");
    }
}
