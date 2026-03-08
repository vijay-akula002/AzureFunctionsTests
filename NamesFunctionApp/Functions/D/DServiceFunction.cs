using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Azure.Functions.Worker.Http;
using System.Text;
using System.Net;

namespace NamesFunctionApp;

public class DServiceFunction
{
    private readonly ILogger<DServiceFunction> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _backendURL;

    public DServiceFunction(IHttpClientFactory httpClientFactory, ILogger<DServiceFunction> logger, IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient();
        _logger = logger;
        _backendURL = configuration["Services:D:BackendURL"] ?? string.Empty;
    }

   [Function("DServiceFunction")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        // Read incoming request body
        string incomingBody = await new StreamReader(req.Body).ReadToEndAsync();

        // Prepare outbound request to backend service
        var backendRequest = new HttpRequestMessage(HttpMethod.Post, _backendURL)
        {
            Content = new StringContent(incomingBody, Encoding.UTF8, "text/xml")
        };

        // Call backend service
        var backendResponse = await _httpClient.SendAsync(backendRequest);
        string backendBody = await backendResponse.Content.ReadAsStringAsync();

        // Map or enrich backendBody here if needed

        // Return response to caller
        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "text/xml");
        await response.WriteStringAsync(backendBody);

        return response;
    }
}
