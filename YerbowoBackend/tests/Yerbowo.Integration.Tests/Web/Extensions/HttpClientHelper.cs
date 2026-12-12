namespace Yerbowo.Integration.Tests.Web.Extensions;

public static class HttpClientHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task<TReturn> GetAsync<TReturn>(this HttpClient httpClient, string requestUri)
    {
        using var response = await httpClient.GetAsync(requestUri);

        await EnsureSuccessAsync(response, requestUri);

        return await response.ReadAsAsync<TReturn>();
    }

    public static async Task<HttpResponseMessage> PutAsync<TBody>(
        this HttpClient httpClient,
        string requestUri,
        TBody body)
    {
        using var request = CreateRequest(HttpMethod.Put, requestUri, body);

        var response = await httpClient.SendAsync(request);

        await EnsureSuccessAsync(response, requestUri);

        return response;
    }

    public static async Task<HttpResponseMessage> PostAsync<TBody>(
        this HttpClient httpClient,
        string requestUri,
        TBody body)
    {
        using var request = CreateRequest(HttpMethod.Post, requestUri, body);

        var response = await httpClient.SendAsync(request);

        await EnsureSuccessAsync(response, requestUri);

        return response;
    }

    public static async Task<TReturn> PostAsync<TBody, TReturn>(
        this HttpClient httpClient,
        string requestUri,
        TBody body)
    {
        using var request = CreateRequest(HttpMethod.Post, requestUri, body);
        using var response = await httpClient.SendAsync(request);

        await EnsureSuccessAsync(response, requestUri);

        return await response.ReadAsAsync<TReturn>();
    }

    public static async Task<HttpResponseMessage> SendJsonAsync<TBody>(
        this HttpClient httpClient,
        HttpMethod method,
        string requestUri,
        TBody body)
    {
        using var request = CreateRequest(method, requestUri, body);

        return await httpClient.SendAsync(request);
    }

    public static async Task<TReturn> ReadAsAsync<TReturn>(this HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.NoContent)
            return default!;

        string content = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(content))
            return default!;

        return JsonSerializer.Deserialize<TReturn>(content, JsonOptions)
            ?? throw new InvalidOperationException(
                $"Response body could not be deserialized to {typeof(TReturn).Name}.");
    }

    public static async Task EnsureSuccessAsync(this HttpResponseMessage response, string requestUri)
    {
        if (response.IsSuccessStatusCode)
            return;

        string body = await response.Content.ReadAsStringAsync();

        throw new HttpRequestException(
            $"Request to '{requestUri}' failed with {(int)response.StatusCode} " +
            $"({response.StatusCode}). Response body: {body}",
            inner: null,
            response.StatusCode);
    }

    private static HttpRequestMessage CreateRequest<TBody>(
        HttpMethod method,
        string requestUri,
        TBody body) => new(method, requestUri)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json")
        };
}
