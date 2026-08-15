namespace RoSS.Test.Shared;

using System.Net;
using System.Text;

/// <summary>
/// A deterministic <see cref="HttpMessageHandler"/> for exercising <see cref="RoSS.FeedReader"/>
/// without touching the network. It either returns a canned response or throws a supplied exception.
/// </summary>
public sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> _responder;

    /// <summary>
    /// Create a handler driven by an arbitrary responder delegate.
    /// </summary>
    public StubHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> responder)
    {
        _responder = responder;
    }

    /// <inheritdoc />
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        HttpResponseMessage response = _responder(request, cancellationToken);
        return await Task.FromResult(response);
    }

    /// <summary>
    /// Build an <see cref="HttpClient"/> that responds with the given status code and body.
    /// </summary>
    public static HttpClient ClientReturning(HttpStatusCode status, string body, string mediaType = "application/xml")
    {
        StubHttpMessageHandler handler = new((_, _) => new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, mediaType),
        });

        return new HttpClient(handler);
    }

    /// <summary>
    /// Build an <see cref="HttpClient"/> whose send always throws the given exception.
    /// </summary>
    public static HttpClient ClientThrowing(Exception exception)
    {
        StubHttpMessageHandler handler = new((_, _) => throw exception);
        return new HttpClient(handler);
    }
}
