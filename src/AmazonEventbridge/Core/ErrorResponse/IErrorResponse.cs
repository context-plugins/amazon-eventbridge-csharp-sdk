using System.Threading;
using System.Threading.Tasks;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
