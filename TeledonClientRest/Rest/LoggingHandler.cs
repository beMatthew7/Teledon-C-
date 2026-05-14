namespace TeledonClient.Rest;

public class LoggingHandler : DelegatingHandler
{
    public LoggingHandler(HttpMessageHandler innerHandler) : base(innerHandler) { }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Console.WriteLine("TRIMITERE CERERE REST");
        Console.WriteLine("Metoda: " + request.Method);
        Console.WriteLine("URL: " + request.RequestUri);
        if (request.Content != null)
        {
            Console.WriteLine("Request Body: " + await request.Content.ReadAsStringAsync());
        }

        var response = await base.SendAsync(request, cancellationToken);

        Console.WriteLine("RASPUNS SERVER");
        Console.WriteLine("Status: " + response.StatusCode);
        var responseBody = await response.Content.ReadAsStringAsync();
        Console.WriteLine("Response Body: " + responseBody);
        Console.WriteLine();

        return response;
    }
}