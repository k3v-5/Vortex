using System;
using Vortex.Api.Extensions;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Operations;

public static class BulkFuelStorageEndpoints
{
    public static IEndpointRouteBuilder MapBulkFuelStorageEndpoints(this IEndpointRouteBuilder app)
    {
        var bulkFuelStorageGroup = app.MapGroup("/api/v1/bulk-fuel-storage").WithTags("BulkFuelStorage");

        bulkFuelStorageGroup.MapGet("/tanks", async ([AsParameters] BulkFuelFilterDto filter, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var tanks = await service.GetTanksPagedAsync(filter, ct);
            return Results.Ok(tanks);
        }).WithName("BulkFuelStorage_GetTanks");

        bulkFuelStorageGroup.MapGet("/tanks/{id:int}", async (int id, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var tank = await service.GetTankByIdAsync(id, ct);
            return tank != null ? Results.Ok(tank) : Results.NotFound();
        }).WithName("BulkFuelStorage_GetTankById");

        bulkFuelStorageGroup.MapPost("/tanks", async (CreateBulkFuelStorageTankRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var tank = await service.CreateTankAsync(request, ct);
                return Results.Created($"/api/v1/bulk-fuel-storage/tanks/{tank.Id}", tank);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_CreateTank");

        bulkFuelStorageGroup.MapPost("/tanks/{id:int}/sync-veeder-root", async (int id, decimal physicalVolume, decimal temperature, decimal waterLevel, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var tank = await service.SyncTankVeederRootProbeAsync(id, physicalVolume, temperature, waterLevel, ct);
                return Results.Ok(tank);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_SyncVeederRoot");

        bulkFuelStorageGroup.MapGet("/receptions", async ([AsParameters] BulkFuelFilterDto filter, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var receptions = await service.GetReceptionsPagedAsync(filter, ct);
            return Results.Ok(receptions);
        }).WithName("BulkFuelStorage_GetReceptions");

        bulkFuelStorageGroup.MapGet("/receptions/{id:int}", async (int id, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var reception = await service.GetReceptionByIdAsync(id, ct);
            return reception != null ? Results.Ok(reception) : Results.NotFound();
        }).WithName("BulkFuelStorage_GetReceptionById");

        bulkFuelStorageGroup.MapPost("/receptions", async (CreateBulkFuelReceptionRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var reception = await service.CreateReceptionAsync(request, ct);
                return Results.Created($"/api/v1/bulk-fuel-storage/receptions/{reception.Id}", reception);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_CreateReception");

        bulkFuelStorageGroup.MapGet("/dispensary-pumps", async (int? tankId, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var pumps = await service.GetDispensaryPumpsAsync(tankId, ct);
            return Results.Ok(pumps);
        }).WithName("BulkFuelStorage_GetDispensaryPumps");

        bulkFuelStorageGroup.MapGet("/dispensary-pumps/{id:int}", async (int id, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var pump = await service.GetDispensaryPumpByIdAsync(id, ct);
            return pump != null ? Results.Ok(pump) : Results.NotFound();
        }).WithName("BulkFuelStorage_GetDispensaryPumpById");

        bulkFuelStorageGroup.MapPost("/dispensary-pumps", async (CreateFuelDispensaryPumpRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var pump = await service.CreateDispensaryPumpAsync(request, ct);
                return Results.Created($"/api/v1/bulk-fuel-storage/dispensary-pumps/{pump.Id}", pump);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_CreateDispensaryPump");

        bulkFuelStorageGroup.MapPost("/dispensary-pumps/calibrate", async (CalibrateDispensaryPumpRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var pump = await service.CalibrateDispensaryPumpAsync(request, ct);
                return Results.Ok(pump);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_CalibrateDispensaryPump");

        bulkFuelStorageGroup.MapGet("/dispensations", async ([AsParameters] BulkFuelFilterDto filter, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var dispensations = await service.GetDispensationsPagedAsync(filter, ct);
            return Results.Ok(dispensations);
        }).WithName("BulkFuelStorage_GetDispensations");

        bulkFuelStorageGroup.MapPost("/dispensations", async (CreateYardFuelDispensationRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var dispensation = await service.CreateDispensationAsync(request, ct);
                return Results.Created($"/api/v1/bulk-fuel-storage/dispensations/{dispensation.Id}", dispensation);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_CreateDispensation");

        bulkFuelStorageGroup.MapGet("/transfers", async ([AsParameters] BulkFuelFilterDto filter, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var transfers = await service.GetTransfersPagedAsync(filter, ct);
            return Results.Ok(transfers);
        }).WithName("BulkFuelStorage_GetTransfers");

        bulkFuelStorageGroup.MapPost("/transfers", async (CreateBulkFuelTransferRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var transfer = await service.CreateTransferAsync(request, ct);
                return Results.Created($"/api/v1/bulk-fuel-storage/transfers/{transfer.Id}", transfer);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_CreateTransfer");

        bulkFuelStorageGroup.MapPost("/transfers/confirm", async (ConfirmBulkFuelTransferRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var transfer = await service.ConfirmTransferAsync(request, ct);
                return Results.Ok(transfer);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_ConfirmTransfer");

        bulkFuelStorageGroup.MapPost("/transfers/reject", async (RejectBulkFuelTransferRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var transfer = await service.RejectTransferAsync(request, ct);
                return Results.Ok(transfer);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_RejectTransfer");

        bulkFuelStorageGroup.MapGet("/reconciliations", async ([AsParameters] BulkFuelFilterDto filter, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var reconciliations = await service.GetReconciliationsPagedAsync(filter, ct);
            return Results.Ok(reconciliations);
        }).WithName("BulkFuelStorage_GetReconciliations");

        bulkFuelStorageGroup.MapPost("/reconciliations", async (ExecuteAnnex30ReconciliationRequest request, IBulkFuelStorageService service, CancellationToken ct) =>
        {
            try
            {
                var reconciliation = await service.ExecuteAnnex30ReconciliationAsync(request, ct);
                return Results.Ok(reconciliation);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("BulkFuelStorage_ExecuteAnnex30Reconciliation");

        bulkFuelStorageGroup.MapGet("/kpis-summary", async (IBulkFuelStorageService service, CancellationToken ct) =>
        {
            var kpis = await service.GetKpisSummaryAsync(ct);
            return Results.Ok(kpis);
        }).WithName("BulkFuelStorage_GetKpisSummary");

        return app;
    }
}
