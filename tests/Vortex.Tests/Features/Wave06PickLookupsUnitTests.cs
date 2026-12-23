using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Lookups.Parity;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave06PickLookupsUnitTests
{
    private const int CompanyOne = 1;

    [Fact]
    public void Wave06PickParityLookups_ShouldExpose469DistinctKeysWithZeroOverlapToWave05()
    {
        var keys5 = Wave05PickParityLookups.GetAllKeys();
        var keys6 = Wave06PickParityLookups.GetAllKeys();
        keys6.Should().HaveCount(469);
        keys6.Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(469);
        keys6.Intersect(keys5, StringComparer.OrdinalIgnoreCase).Should().BeEmpty();
    }

    [Fact]
    public async Task All469Wave06LookupKeys_ShouldReturnValidMetadataAndExecuteSearch()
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
                        ["Id"] = 99,
                        ["Code"] = "W6-01",
                        ["Name"] = "Selector Wave 06",
                        ["Status"] = "ACTIVO"
                    }
                }));

        var sut = new DynamicLookupService(executorMock.Object);
        var keys = Wave06PickParityLookups.GetAllKeys();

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
            search.Value![0].Id.Should().Be("99");
        }

        capturedProcs.Should().HaveCount(469);
        capturedProcs.Should().OnlyContain(p => p.StartsWith("usp_") && p.EndsWith("_Pick"));
    }
}
