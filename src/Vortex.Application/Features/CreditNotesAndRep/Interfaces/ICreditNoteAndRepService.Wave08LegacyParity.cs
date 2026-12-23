using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CreditNotesAndRep.Interfaces;

public partial interface ICreditNoteAndRepService
{
    Task<Result<CancelCreditNoteWave08Response>> CancelCreditNoteWithSatGuardsWave08Async(int companyId, CancelCreditNoteWave08Request request, string user = "system", CancellationToken ct = default);
}
