using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;

using Soenneker.Finra.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Finra.HttpClients;

public sealed class FinraOpenApiHttpClient : IFinraOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.finra.org";

    public FinraOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(FinraOpenApiHttpClient), (config: _config, baseUrl: _config["Finra:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            string? apiKey = state.config["Finra:AccessToken"] ?? state.config["Finra:ApiKey"];
            var origin = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = origin,
                AllowAutoRedirect = false,
                DelegatingHandlerFactories = [() => new FinraAuthenticationHandler(origin, apiKey)]
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(FinraOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(FinraOpenApiHttpClient));
    }
}


