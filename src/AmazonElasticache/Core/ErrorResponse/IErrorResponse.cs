using System.Threading;
using System.Threading.Tasks;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
