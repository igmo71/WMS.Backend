using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using SerilogTracing;
using System.Net.Http.Json;
using System.Text.Json;
using WMS.Backend.Common;

namespace WMS.Backend.Integration.OneSIntegration
{
    internal class OneSClient(HttpClient httpClient, IConfiguration configuration)
    {
        private readonly ILogger _log = Log.ForContext<OneSClient>();
        private readonly string _clientName = nameof(OneSClient);
        private readonly HttpClient _httpClient = httpClient;
        private readonly OneSConfig _oneSConfig = configuration.GetSection(IntegrationSettings.Section).Get<IntegrationSettings>()?.OneSConfig
                ?? throw new InvalidOperationException("Integration Settings Not Found");

        public async Task<T> PostAsync<T>(T value)
        {
            var requestUri = $"{_oneSConfig.ServiceUri}{typeof(T).Name}";
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {RequestUri}", $"{_clientName} {nameof(PostAsync)}", requestUri);

            HttpResponseMessage response = await _httpClient.PostAsJsonAsync(requestUri, value);
            activity.AddProperty("ResponseStatusCode", response.StatusCode);

            var responseContent = await response.Content.ReadAsStringAsync();
            activity.AddProperty("ResponseContent", responseContent);

            if (!response.IsSuccessStatusCode)
                throw new IntegrationErrorException(requestUri, $"{response.ReasonPhrase} {responseContent}");

            var result = JsonSerializer.Deserialize<T>(responseContent, AppSettings.JsonSerializerOptions)
                ?? throw new IntegrationErrorException(requestUri, $"Deserialize Error {responseContent}");

            return result;
        }

        public async Task<T> PutAsync<T>(T value)
        {
            var requestUri = $"{_oneSConfig.ServiceUri}{typeof(T).Name}";
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {RequestUri}", $"{_clientName} {nameof(PutAsync)}", requestUri);

            HttpResponseMessage response = await _httpClient.PutAsJsonAsync(requestUri, value);
            activity.AddProperty("ResponseStatusCode", response.StatusCode);

            var responseContent = await response.Content.ReadAsStringAsync();
            activity.AddProperty("ResponseContent", responseContent);

            if (!response.IsSuccessStatusCode)
                throw new IntegrationErrorException(requestUri, $"{response.ReasonPhrase} {responseContent}");

            var result = JsonSerializer.Deserialize<T>(responseContent, AppSettings.JsonSerializerOptions)
                ?? throw new IntegrationErrorException(requestUri, $"Deserialize Error {responseContent}");

            return result;
        }

        public async Task<Guid> DeleteAsync(Guid id)
        {
            var requestUri = $"{_oneSConfig.ServiceUri}{id}";
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {RequestUri}", $"{_clientName} {nameof(DeleteAsync)}", requestUri);

            HttpResponseMessage response = await _httpClient.DeleteAsync(requestUri);
            activity.AddProperty("ResponseStatusCode", response.StatusCode);

            var responseContent = await response.Content.ReadAsStringAsync();
            activity.AddProperty("ResponseContent", responseContent);

            if (!response.IsSuccessStatusCode)
                throw new IntegrationErrorException(requestUri, $"{response.ReasonPhrase} {responseContent}");

            var result = JsonSerializer.Deserialize<Guid>(responseContent, AppSettings.JsonSerializerOptions);

            return result;
        }
    }
}
