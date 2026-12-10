using System.Net.Http.Json;
using System.Text.Json;

namespace Silvern.IntegrationTests.Support;

public static class HttpResponseTestExtensions
{
    public static async Task<JsonElement> ReadJsonAsync(this HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
    }
}
