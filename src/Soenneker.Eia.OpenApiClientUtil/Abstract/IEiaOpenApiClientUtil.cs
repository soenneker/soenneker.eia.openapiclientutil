using Soenneker.Eia.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Eia.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IEiaOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the typed client.</summary>
    ValueTask<EiaOpenApiClient> Get(CancellationToken cancellationToken = default);
}

