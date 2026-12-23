using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IOccupationalHealthService
{
    Task<Result<IReadOnlyList<MedicalHistorySummaryWave11Dto>>> GetMedicalHistoriesPickWave11Async(int companyId, int? employeeId = null, CancellationToken ct = default);
    Task<Result<int>> AddMedicalPrescriptionWave11Async(int companyId, AddMedicalPrescriptionWave11Request request, string user = "system", CancellationToken ct = default);
}
