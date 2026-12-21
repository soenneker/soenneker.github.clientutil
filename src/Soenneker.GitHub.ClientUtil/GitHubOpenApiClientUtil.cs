using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.GitHub.Client.Http.Abstract;
using Soenneker.GitHub.ClientUtil.Abstract;
using Soenneker.GitHub.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.GitHub.ClientUtil;

/// <inheritdoc cref="IGitHubOpenApiClientUtil" />
public sealed class GitHubOpenApiClientUtil : IGitHubOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<GitHubOpenApiClient> _client;

    public GitHubOpenApiClientUtil(IGitHubHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<GitHubOpenApiClient>(httpClientUtil, CreateClient);
    }

    private static async ValueTask<GitHubOpenApiClient> CreateClient(object state, CancellationToken token)
    {
        var httpClientUtil = (IGitHubHttpClient)state;
        HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

        var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

        return new GitHubOpenApiClient(requestAdapter);
    }

    public ValueTask<GitHubOpenApiClient> Get(CancellationToken cancellationToken = default)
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
