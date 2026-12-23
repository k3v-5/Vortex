using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<CaptureWorkOrderTaskDatesWave08Response>> CaptureWorkOrderTaskDatesWave08Async(int companyId, CaptureWorkOrderTaskDatesWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> CloseWorkOrderWave08Async(int companyId, CloseWorkOrderWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<WorkshopAppointmentSlotWave08Dto>>> GetWorkshopAppointmentsCalendarWave08Async(int companyId, DateTime? fromUtc = null, DateTime? toUtc = null, int? facilityId = null, CancellationToken ct = default);
    Task<Result<WorkshopAppointmentSlotWave08Dto>> UpsertOrCancelWorkshopAppointmentWave08Async(int companyId, UpsertWorkshopAppointmentWave08Request request, string user = "system", CancellationToken ct = default);
}
