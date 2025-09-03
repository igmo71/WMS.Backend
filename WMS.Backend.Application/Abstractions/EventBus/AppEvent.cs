namespace WMS.Backend.Application.Abstractions.EventBus
{
    public class AppEvent
    {
        public record Created<T>(T Value) : IAppEvent<T>;
        public record Updated<T>(T Value) : IAppEvent<T>;
        public record Deleted<T>(T Value) : IAppEvent<T>;

        public sealed record EventType
        {
            public static string Created => "Created";
            public static string Updated => "Updated";
            public static string Deleted => "Deleted";
        }
    }
}
