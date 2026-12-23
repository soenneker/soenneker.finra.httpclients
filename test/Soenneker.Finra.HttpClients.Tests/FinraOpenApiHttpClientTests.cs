using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Soenneker.Finra.HttpClients.Tests;

public sealed class FinraOpenApiHttpClientTests
{
    [Test]
    public async Task RestrictsCredentialToConfiguredOrigin()
    {
        var origin = new Uri("https://api.finra.org");
        var capture = new CaptureHandler();
        using var client = new HttpClient(new FinraAuthenticationHandler(origin, "test-key") { InnerHandler = capture }) { BaseAddress = origin };
        using HttpResponseMessage response = await client.GetAsync("/test");
        await Assert.That(capture.Authorization).IsEqualTo("Bearer test-key");
        await Assert.That(() => client.GetAsync("https://example.org/test")).Throws<InvalidOperationException>();
    }
}


