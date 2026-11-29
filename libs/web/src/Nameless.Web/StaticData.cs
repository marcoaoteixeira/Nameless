namespace Nameless.Web;

/// <summary>
///     Static Data for Web
/// </summary>
public static class StaticData {
    internal const string Me = "NAMELESS_WEB";

    /// <summary>
    ///     Provides constants for OpenTelemetry configuration.
    /// </summary>
    public static class OpenTelemetry {
        /// <summary>
        ///     Gets the name of the environment variable that specifies the
        ///     OpenTelemetry exporter endpoint.
        /// </summary>
        public const string ExporterEndpointConfigKey = "OTEL_EXPORTER_OTLP_ENDPOINT";
    }

    /// <summary>
    ///     List of policies defined as "default".
    /// </summary>
    public static class Policies {
        /// <summary>
        ///     CORS
        /// </summary>
        public static class Cors {
            /// <summary>
            ///     Allow Everything
            /// </summary>
            public const string AllowEverything = "CP: Allow_Everything";
        }

        /// <summary>
        ///     Output Cache
        /// </summary>
        public static class OutputCache {
            /// <summary>
            ///     Cache duration: 1s
            /// </summary>
            public const string OneSecond = "OC: 1_Seconds";

            /// <summary>
            ///     Cache duration: 5s
            /// </summary>
            public const string FiveSeconds = "OC: 5_Seconds";

            /// <summary>
            ///     Cache duration: 15s
            /// </summary>
            public const string FifteenSeconds = "OC: 15_Seconds";

            /// <summary>
            ///     Cache duration: 30s
            /// </summary>
            public const string ThirtySeconds = "OC: 30_Seconds";

            /// <summary>
            ///     Cache duration: 60s
            /// </summary>
            public const string OneMinute = "OC: 1_Minute";
        }

        /// <summary>
        ///     Rate Limiter
        /// </summary>
        public static class RateLimiter {
            /// <summary>
            ///     A rate limiter policy that has a window of 60 seconds,
            ///     permits up to 10 requests and has 4 window segments.
            /// </summary>
            public const string SlidingWindow = "RL: Sliding_Window_60_Seconds_10_Requests_4_Segments";
        }

        /// <summary>
        ///     Request Timeout
        /// </summary>
        public static class RequestTimeout {
            /// <summary>
            ///     Timeout duration: 1s
            /// </summary>
            public const string OneSecond = "RT: 1_Seconds";

            /// <summary>
            ///     Timeout duration: 5s
            /// </summary>
            public const string FiveSeconds = "RT: 5_Seconds";

            /// <summary>
            ///     Timeout duration: 15s
            /// </summary>
            public const string FifteenSeconds = "RT: 15_Seconds";

            /// <summary>
            ///     Timeout duration: 30s
            /// </summary>
            public const string ThirtySeconds = "RT: 30_Seconds";

            /// <summary>
            ///     Timeout duration: 60s
            /// </summary>
            public const string OneMinute = "RT: 1_Minute";
        }
    }

    /// <summary>
    ///     A collection of content types.
    /// </summary>
    public static class ContentTypes {
        /// <summary>
        ///     Default content type text plain.
        /// </summary>
        public const string Text = "text/plain; charset=utf-8";

        /// <summary>
        ///     JSON content type.
        /// </summary>
        public const string Json = "application/json";

        /// <summary>
        ///     JSON content type with charset UTF-8.
        /// </summary>
        public const string JsonWithCharset = "application/json; charset=utf-8";

        /// <summary>
        ///     Problem content type.
        /// </summary>
        public const string ProblemJson = "application/problem+json";

        /// <summary>
        ///     Binary content type.
        /// </summary>
        public const string Binary = "application/octet-stream";
    }
}
