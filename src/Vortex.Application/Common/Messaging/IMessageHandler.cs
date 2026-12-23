using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Application.Common.Messaging;

/// <summary>
/// Handler contract for asynchronous messages.
/// </summary>
public interface IMessageHandler<in TMessage> where TMessage : class
{
    Task HandleAsync(TMessage message, CancellationToken ct = default);
}
