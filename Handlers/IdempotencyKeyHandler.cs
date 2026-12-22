namespace clientside_ticketmanutenzione.Handlers;

using System.Net.Http;
public class IdempotencyKeyHandler : DelegatingHandler
{

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        const string skipHeader = "X-Skip-Idempotency";

        if (request.Headers.Contains(skipHeader))
        {
            request.Headers.Remove(skipHeader);
            return base.SendAsync(request, cancellationToken);
        }

        const string headerName = "Idempotency-Key";
        
        if (request.Method == HttpMethod.Post)
        {
            if (!request.Headers.Contains(headerName))
            {
                request.Headers.TryAddWithoutValidation(
                    headerName,
                    Guid.NewGuid().ToString("D"));
            }
        }
        return base.SendAsync(request, cancellationToken);
    }
}
