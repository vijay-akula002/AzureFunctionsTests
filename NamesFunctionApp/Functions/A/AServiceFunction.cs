using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text;
using NameService;
using AService;
using NamesFunctionApp.Functions.A.Services;

namespace NamesFunctionApp;

public class AServiceFunction
{
    private readonly ILogger<AServiceFunction> _logger;
    private readonly ABackendClient _backendClient;

    public AServiceFunction(ABackendClient backendClient, ILogger<AServiceFunction> logger)
    {
        _backendClient = backendClient;
        _logger = logger;
    }

    [Function("AServiceFunction")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req,
        FunctionContext context)
    {
        var cancellation = context.CancellationToken;
        var correlationId = Guid.NewGuid().ToString();

        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["correlationId"] = correlationId
        }))
        {
            try
            {
                _logger.LogInformation("Received SOAP request.");

                // Read incoming SOAP
                string incomingSoap;
                using (var reader = new StreamReader(req.Body, Encoding.UTF8))
                {
                    incomingSoap = await reader.ReadToEndAsync();
                }

                _logger.LogInformation("Deserializing incoming SOAP into GetNamesRequest.");

                var requestObj = (GetNamesRequest)
                    CommonUtilsLib.Utils.DeserializeSoapBody(incomingSoap, typeof(GetNamesRequest));

                _logger.LogInformation("Mapping GetNamesRequest to backend GetARequest.");

                var backendRequest = RequestMapper.MapToAServiceRequest(requestObj);

                _logger.LogInformation("Serializing backend request to SOAP.");

                string backendSoap = CommonUtilsLib.Utils.SerializeToSoapEnvelope(backendRequest);

                _logger.LogInformation("Invoking backend SOAP service via typed client.");

                string backendResponseSoap = await _backendClient.SendSoapAsync(backendSoap, cancellation);

                _logger.LogInformation("Deserializing backend SOAP response into GetANamesResponse.");

                var backendResponseObj = (GetANamesResponse)
                    CommonUtilsLib.Utils.DeserializeSoapBody(backendResponseSoap, typeof(GetANamesResponse));

                _logger.LogInformation("Mapping backend response to GetNamesResponse.");

                var clientResponseObj = ResponseMapper.MapToNamesServiceResponse(backendResponseObj);

                _logger.LogInformation("Serializing final response to SOAP.");

                string clientSoap = CommonUtilsLib.Utils.SerializeToSoapEnvelope(clientResponseObj);

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "text/xml; charset=utf-8");
                await response.WriteStringAsync(clientSoap, cancellation);

                _logger.LogInformation("Successfully completed SOAP pipeline.");

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "AServiceFunction failed while processing SOAP request. Error: {message}",
                    ex.Message);

                var error = req.CreateResponse(HttpStatusCode.InternalServerError);
                error.Headers.Add("Content-Type", "text/plain");
                await error.WriteStringAsync("Internal Server Error", cancellation);

                return error;
            }
        }
    }
}
