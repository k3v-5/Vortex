using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Infrastructure.Lookups.Parity;
using Vortex.Infrastructure.Services;
using Vortex.Common.Results;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave05PickLookupsUnitTests
{
    private const int CompanyOne = 1;

    [Fact]
    public void Wave05PickParityLookups_ShouldExpose240DistinctKeys()
    {
        var keys = Wave05PickParityLookups.GetAllKeys();
        keys.Should().HaveCount(240);
        keys.Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(240);
    }

    [Fact]
    public async Task All240Wave05LookupKeys_ShouldReturnValidMetadataAndExecuteSearch()
    {
        var capturedProcs = new List<string>();
        var executorMock = new Mock<ISqlProcedureExecutor>();
        executorMock
            .Setup(x => x.QueryDynamicListAsync(
                It.IsAny<string>(),
                It.IsAny<object?>(),
                It.IsAny<System.Data.CommandType>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, object?, System.Data.CommandType, CancellationToken>((proc, _, _, _) => capturedProcs.Add(proc))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(
                new List<IDictionary<string, object?>>
                {
                    new Dictionary<string, object?>
                    {
                        ["Id"] = 77,
                        ["Code"] = "W5-01",
                        ["Name"] = "Selector Wave 05",
                        ["Status"] = "ACTIVO"
                    }
                }));

        var sut = new DynamicLookupService(executorMock.Object);
        var keys = Wave05PickParityLookups.GetAllKeys();

        foreach (var key in keys)
        {
            var meta = await sut.GetMetadataAsync(key);
            meta.IsSuccess.Should().BeTrue($"Metadata for {key} must succeed");
            meta.Value!.Key.Should().Be(key);
            meta.Value.Columns.Should().NotBeEmpty();

            var search = await sut.SearchAsync(new LookupQueryRequest
            {
                LookupKey = key,
                CompanyId = CompanyOne,
                Filter = "TEST",
                Limit = 5
            });
            search.IsSuccess.Should().BeTrue($"Search for {key} must succeed");
            search.Value.Should().HaveCount(1);
            search.Value![0].Id.Should().Be("77");
        }

        capturedProcs.Should().HaveCount(240);
        capturedProcs.Should().OnlyContain(p => p.StartsWith("usp_") && p.EndsWith("_Pick"));
    }

    [Fact]
    public async Task InvalidOrEmptyLookupKeys_ShouldFailWithExpectedErrorCodes()
    {
        var sut = new DynamicLookupService(Mock.Of<ISqlProcedureExecutor>());

        var emptyMeta = await sut.GetMetadataAsync("  ");
        emptyMeta.IsFailure.Should().BeTrue();
        emptyMeta.ErrorCode.Should().Be("INVALID_LOOKUP_IDENTIFIER");

        var missingSearch = await sut.SearchAsync(new LookupQueryRequest { LookupKey = "no-existe-wave05" });
        missingSearch.IsFailure.Should().BeTrue();
        missingSearch.ErrorCode.Should().Be("LOOKUP_NOT_FOUND");
    }
}
