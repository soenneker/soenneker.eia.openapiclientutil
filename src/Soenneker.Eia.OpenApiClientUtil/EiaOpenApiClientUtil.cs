using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Eia.HttpClients.Abstract;
using Soenneker.Eia.OpenApiClientUtil.Abstract;
using Soenneker.Eia.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Eia.OpenApiClientUtil;

public sealed class EiaOpenApiClientUtil : IEiaOpenApiClientUtil
{
    private readonly AsyncSingleton<EiaOpenApiClient> _client;

    public EiaOpenApiClientUtil(IEiaOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<EiaOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new EiaOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<EiaOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

