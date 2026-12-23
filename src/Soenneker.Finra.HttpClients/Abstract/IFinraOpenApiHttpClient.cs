using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Finra.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Finra.
/// </summary>
public interface IFinraOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared authenticated HTTP client for raw responses including pagination metadata.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
