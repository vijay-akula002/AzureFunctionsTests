using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NamesFunctionApp.Functions.A.Services
{
    public class ABackendClient
    {
        private readonly HttpClient _httpClient;

        public ABackendClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> SendSoapAsync(string soap, CancellationToken cancellationToken = default)
        {
            using var content = new StringContent(soap, Encoding.UTF8, "text/xml");
            // Post to BaseAddress (which should be configured during registration)
            using var response = await _httpClient.PostAsync(string.Empty, content, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
