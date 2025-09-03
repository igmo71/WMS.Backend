namespace WMS.Backend.Integration
{
    public class IntegrationSettings
    {
        internal const string Section = "Integration";

        public bool IsUse { get; set; }
        public OneSConfig? OneSConfig { get; set; }
    }

    public record OneSConfig(string BaseAddress, string ServiceUri, string UserName, string Password);
}
