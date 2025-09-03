using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using SerilogTracing;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Common;

namespace WMS.Backend.Integration.OneSIntegration
{
    internal class OneSIntegrationService<T> : IIntegrationService<T> where T : class
    {
        private readonly ILogger _log = Log.ForContext<OneSIntegrationService<T>>();
        private readonly string _serviceName = nameof(OneSIntegrationService<T>);
        private readonly OneSClient _oneSClient;
        private readonly bool _sendIntegrationRequestIsRequired;

        public OneSIntegrationService(OneSClient oneSClient, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _oneSClient = oneSClient;

            bool isIntegrationUse = configuration.GetValue<bool>("Integration:IsUse"); 

            bool isRequestFromIntegration = httpContextAccessor.HttpContext?.Request.Path.StartsWithSegments(AppSettings.INTEGRATION_URI) ?? false;

            _sendIntegrationRequestIsRequired = isIntegrationUse && !isRequestFromIntegration;
        }

        public async Task<T> SendCreateIfRequiredAsync(T entity)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {SendIntegrationRequestIsRequired}",
                $"{_serviceName} {nameof(SendCreateIfRequiredAsync)}", _sendIntegrationRequestIsRequired);


            if (!_sendIntegrationRequestIsRequired)
                return entity;

            activity.AddProperty("SentEntity", entity, destructureObjects: true);

            var receivedEntity = await _oneSClient.PostAsync(entity);

            activity.AddProperty("ReceivedEntity", receivedEntity, destructureObjects: true);

            return receivedEntity;
        }

        public async Task<T> SendUpdateIfRequiredAsync(T entity)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {SendIntegrationRequestIsRequired}",
                $"{_serviceName} {nameof(SendCreateIfRequiredAsync)}", _sendIntegrationRequestIsRequired);

            if (!_sendIntegrationRequestIsRequired)
                return entity;

            activity.AddProperty("SentEntity", entity, destructureObjects: true);

            var receivedEntity = await _oneSClient.PutAsync(entity);

            activity.AddProperty("ReceivedEntity", receivedEntity, destructureObjects: true);

            return receivedEntity;
        }

        public async Task<Guid> SendDeleteIfRequiredAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {SendIntegrationRequestIsRequired}",
                $"{_serviceName} {nameof(SendCreateIfRequiredAsync)}", _sendIntegrationRequestIsRequired);

            if (!_sendIntegrationRequestIsRequired)
                return id;

            activity.AddProperty("SentId", id);

            var receivedId = await _oneSClient.DeleteAsync(id);

            activity.AddProperty("ReceivedId", receivedId);

            return receivedId;
        }
    }
}
