namespace WMS.Backend.Common
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityType, Guid id) : base($"{entityType} Not Found by {id}")
        { }

        public NotFoundException(string entityType, string description) : base($"{entityType} Not Found by {description}")
        { }
    }



    public class IntegrationErrorException : Exception
    {
        public IntegrationErrorException(string requestUri, string message) : base($"{requestUri} {message}")
        { }
    }
}
