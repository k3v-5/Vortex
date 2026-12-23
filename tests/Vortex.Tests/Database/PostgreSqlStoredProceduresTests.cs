using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;
using FluentAssertions;
using Npgsql;
using Vortex.Application.Features.AreaTrabajo.DTOs;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Database;

public sealed class PostgreSqlStoredProceduresTests
{
    private const string PgConn = "Host=127.0.0.1;Port=5432;Database=vortex_db;Username=vortex_user;Include Error Detail=true;";

    private static bool IsPgReachable()
    {
        try
        {
            using var tcp = new TcpClient();
            return tcp.ConnectAsync("127.0.0.1", 5432).Wait(TimeSpan.FromMilliseconds(500));
        }
        catch
        {
            return false;
        }
    }

    [Fact]
    public async Task LivePg17_TrailerLookups_AndMultiAliasParams_ExecuteWithout42883()
    {
        if (!IsPgReachable())
            return;

        SqlProcedureExecutor.ResetPostgreSqlMetadataCache();
        var executor = new SqlProcedureExecutor(new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = PgConn,
            CommandTimeoutSeconds = 30
        });

        var multiAliasParams = new Dictionary<string, object?>
        {
            ["CompanyId"] = 1,
            ["idEmpresa"] = 1,
            ["filtro"] = "",
            ["Filter"] = "",
            ["TipoActivo"] = "REMOLQUE",
            ["User"] = "qa.tester",
            ["ExtraLegacyIgnored"] = "abc"
        };

        var listV3 = await executor.QueryDynamicListAsync("stp_RemolquesAsignacion_List_v3", multiAliasParams);
        listV3.IsSuccess.Should().BeTrue(listV3.Error);
        listV3.Value.Should().NotBeNull();

        var pickV9 = await executor.QueryDynamicListAsync("stp_Remolques_Pick_v9", multiAliasParams);
        pickV9.IsSuccess.Should().BeTrue(pickV9.Error);

        var asigPickV9 = await executor.QueryDynamicListAsync("stp_RemolquesAsignacion_Pick_v9", multiAliasParams);
        asigPickV9.IsSuccess.Should().BeTrue(asigPickV9.Error);

        var remList = await executor.QueryDynamicListAsync("stp_Remolques_List", multiAliasParams);
        remList.IsSuccess.Should().BeTrue(remList.Error);

        var dollyPick = await executor.QueryDynamicListAsync("stp_DollyRemolqueUnidadTeam_Pick_v9", multiAliasParams);
        dollyPick.IsSuccess.Should().BeTrue(dollyPick.Error);
    }

    [Fact]
    public async Task LivePg17_AreaTrabajoService_FullCrud_AndMissingMutatingSpBlocked()
    {
        if (!IsPgReachable())
            return;

        SqlProcedureExecutor.ResetPostgreSqlMetadataCache();
        var executor = new SqlProcedureExecutor(new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = PgConn,
            CommandTimeoutSeconds = 30
        });

        var missingMut = await executor.ExecuteScalarAsync<int>("usp_NonExistent_FakeEntity_Save", new { Id = 0 });
        missingMut.IsFailure.Should().BeTrue();
        missingMut.ErrorCode.Should().Be("DB_ROUTINE_MISSING");

        var service = new AreaTrabajoService(executor);
        var created = await service.CreateAsync(new CreateAreaTrabajoRequest
        {
            Nombre = $"AREA_TEST_{Guid.NewGuid():N}"[..20],
            Descripcion = "Prueba CRUD PG17 real",
            Orden = 999,
            Estatus = "ACTIVO",
            IdEmpresa = 1,
            EsParaVentas = false
        }, "qa.tester");
        created.IsSuccess.Should().BeTrue(created.Error);
        int id = created.Value;
        id.Should().BeGreaterThan(0);

        try
        {
            var fetched = await service.GetByIdAsync(id);
            fetched.IsSuccess.Should().BeTrue(fetched.Error);
            fetched.Value.Id.Should().Be(id);

            var updated = await service.UpdateAsync(new UpdateAreaTrabajoRequest
            {
                Id = id,
                Nombre = fetched.Value.Nombre + "_U",
                Descripcion = "Actualizada",
                Orden = 998,
                Estatus = "ACTIVO",
                IdEmpresa = 1,
                EsParaVentas = true
            }, "qa.tester");
            updated.IsSuccess.Should().BeTrue(updated.Error);
            updated.Value.Should().BeTrue();

            var deleted = await service.DeleteAsync(id, "qa.tester");
            deleted.IsSuccess.Should().BeTrue(deleted.Error);
            deleted.Value.Should().BeTrue();
        }
        finally
        {
            await using var conn = new NpgsqlConnection(PgConn);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand("DELETE FROM \"Fleet\".\"WorkAreas\" WHERE \"Id\" = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    [Fact]
    public async Task LivePg17_PgVectorMultiDim_ColumnAndFiveHnswIndexesExist()
    {
        if (!IsPgReachable())
            return;

        await using var conn = new NpgsqlConnection(PgConn);
        await conn.OpenAsync();

        await using var typeCmd = new NpgsqlCommand("""
            SELECT format_type(a.atttypid, a.atttypmod)
            FROM pg_attribute a
            JOIN pg_class c ON c.oid = a.attrelid
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE n.nspname = 'Control' AND c.relname = 'KnowledgeChunks'
              AND a.attname = 'EmbeddingVector' AND NOT a.attisdropped;
            """, conn);
        var vecType = (string?)await typeCmd.ExecuteScalarAsync();
        vecType.Should().Be("vector");

        await using var idxCmd = new NpgsqlCommand("""
            SELECT count(*) FROM pg_indexes
            WHERE schemaname = 'Control' AND tablename = 'KnowledgeChunks'
              AND indexname LIKE 'IX_KnowledgeChunks_Embedding_Hnsw_%';
            """, conn);
        var idxCount = Convert.ToInt32(await idxCmd.ExecuteScalarAsync());
        idxCount.Should().Be(5);
    }
}
