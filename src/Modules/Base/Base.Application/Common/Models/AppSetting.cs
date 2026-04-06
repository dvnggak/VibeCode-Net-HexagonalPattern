// -----------------------------------------------------------------------------------
// Filename: AppSetting.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Models;

/// <summary>
/// AppSetting
/// </summary>
public record AppSetting
{
    /// <summary>
    /// Gets or sets app
    /// </summary>
    /// <returns></returns>
    public App App { get; set; } = new();

    /// <summary>
    /// Gets or sets a value indicating whether isEnableAuth
    /// </summary>
    /// <value></value>
    public bool IsEnableAuth { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether isEnableDetailError
    /// </summary>
    /// <value></value>
    public bool IsEnableDetailError { get; set; }

    /// <summary>
    /// Gets or sets requestPerformanceInMs
    /// </summary>
    /// <value></value>
    public int RequestPerformanceInMs { get; set; } = 2000;

    /// <summary>
    /// Gets or sets corsOrigin
    /// </summary>
    /// <value></value>
    public string CorsOrigin { get; set; } = "https://*.unitedtractors.com";

    /// <summary>
    /// Gets or sets hstsHeader
    /// </summary>
    /// <value></value>
    public string HstsHeader { get; set; } = "max-age=31536000; includeSubDomains";

    /// <summary>
    /// Gets or sets kestrel
    /// </summary>
    /// <returns></returns>
    public Kestrel Kestrel { get; set; } = new();

    /// <summary>
    /// Gets or sets connectionStrings
    /// </summary>
    /// <returns></returns>
    public ConnectionStrings ConnectionStrings { get; set; } = new();

    /// <summary>
    /// Gets or sets databaseSettings
    /// </summary>
    /// <returns></returns>
    public DatabaseSettings DatabaseSettings { get; set; } = new();

    /// <summary>
    /// Gets or sets redisServer
    /// </summary>
    /// <returns></returns>
    public RedisServer RedisServer { get; set; } = new();

    /// <summary>
    /// Gets or sets authorizationServer
    /// </summary>
    /// <returns></returns>
    public AuthorizationServer AuthorizationServer { get; set; } = new();

    /// <summary>
    /// Gets or sets app
    /// </summary>
    /// <returns></returns>
    public OAuth2 OAuth2 { get; set; } = new();

    /// <summary>
    /// Gets or sets openTelemetry
    /// </summary>
    /// <returns></returns>
    public OpenTelemetryOptions OpenTelemetry { get; set; } = new();

    /// <summary>
    /// Gets or sets rateLimiting
    /// </summary>
    /// <returns></returns>
    public RateLimitingConfig RateLimiting { get; set; } = new();

    /// <summary>
    /// Gets or sets resiliencyPolicy
    /// </summary>
    /// <returns></returns>
    public ResiliencyPolicy ResiliencyPolicy { get; set; } = new();

    /// <summary>
    /// Gets or sets messagingSettings
    /// </summary>
    /// <returns></returns>
    public MessagingSettings MessagingSettings { get; set; } = new();
}

/// <summary>
/// ResiliencyPolicy
/// </summary>
public record ResiliencyPolicy
{
    /// <summary>
    /// Gets or sets Bulkhead
    /// </summary>
    /// <value></value>
    public BulkheadPolicy Bulkhead { get; set; } = new();

    /// <summary>
    /// Gets or sets CircuitBreaker
    /// </summary>
    /// <value></value>
    public CircuitBreakerPolicy CircuitBreaker { get; set; } = new();

    /// <summary>
    /// Gets or sets RateLimit
    /// </summary>
    /// <value></value>
    public RateLimitPolicy RateLimit { get; set; } = new();

    /// <summary>
    /// Gets or sets Timeout
    /// </summary>
    /// <value></value>
    public TimeoutPolicy Timeout { get; set; } = new();
}

/// <summary>
/// BulkheadPolicy
/// </summary>
public record BulkheadPolicy
{
    /// <summary>
    /// Gets or sets a value indicating whether is enabled
    /// </summary>
    /// <value></value>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets MaxParallelization
    /// </summary>
    /// <value></value>
    public int MaxParallelization { get; set; } = 120;

    /// <summary>
    /// Gets or sets MaxQueuingActions
    /// </summary>
    /// <value></value>
    public int MaxQueuingActions { get; set; } = 60;
}

/// <summary>
/// CircuitBreakerPolicy
/// </summary>
public record CircuitBreakerPolicy
{
    /// <summary>
    /// Gets or sets a value indicating whether is enabled
    /// </summary>
    /// <value></value>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets ExceptionAllowed
    /// </summary>
    /// <value></value>
    public int ExceptionAllowed { get; set; } = 10;

    /// <summary>
    /// Gets or sets DurationOfBreak in seconds
    /// </summary>
    /// <value></value>
    public int DurationOfBreak { get; set; } = 30;
}

/// <summary>
/// RateLimitPolicy
/// </summary>
public record RateLimitPolicy
{
    /// <summary>
    /// Gets or sets a value indicating whether is enabled
    /// </summary>
    /// <value></value>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets NumberOfAllowedExecutions
    /// </summary>
    /// <value></value>
    public int NumberOfAllowedExecutions { get; set; } = 100;

    /// <summary>
    /// Gets or sets DurationLimit in seconds
    /// </summary>
    /// <value></value>
    public int DurationLimit { get; set; } = 1;

    /// <summary>
    /// Gets or sets Burst
    /// </summary>
    /// <value></value>
    public int Burst { get; set; } = 1;
}

/// <summary>
/// TimeoutPolicy
/// </summary>
public record TimeoutPolicy
{
    /// <summary>
    /// Gets or sets a value indicating whether is enabled
    /// </summary>
    /// <value></value>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets Duration in seconds
    /// </summary>
    /// <value></value>
    public int Duration { get; set; } = 180;
}

/// <summary>
/// RateLimitingConfig
/// </summary>
public record RateLimitingConfig
{
    /// <summary>
    /// Gets or sets a value indicating whether rate limiting is enabled
    /// </summary>
    /// <value></value>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Gets or sets the hit limit for read (GET) endpoints per duration window
    /// </summary>
    /// <value></value>
    public int ReadHitLimit { get; set; } = 60;

    /// <summary>
    /// Gets or sets the hit limit for write (POST/PUT/PATCH) endpoints per duration window
    /// </summary>
    /// <value></value>
    public int WriteHitLimit { get; set; } = 20;

    /// <summary>
    /// Gets or sets the hit limit for delete (DELETE) endpoints per duration window
    /// </summary>
    /// <value></value>
    public int DeleteHitLimit { get; set; } = 10;

    /// <summary>
    /// Gets or sets the duration window in seconds for rate limiting
    /// </summary>
    /// <value></value>
    public int DurationSeconds { get; set; } = 60;
}

/// <summary>
/// App
/// </summary>
public record App
{
    /// <summary>
    /// Gets or sets title
    /// </summary>
    /// <value></value>
    public string Title { get; set; } = ".Net Clean Architecture";

    /// <summary>
    /// Gets or sets description
    /// </summary>
    /// <value></value>
    public string Description { get; set; } =
        ".Net Clean Architecture template with CQRS, FastEndpoints, FluentValidation, Mapperly, EF Core, Serilog, Swagger, Health Checks, Redis, Azure Event Hub, and more.";

    /// <summary>
    /// Gets or sets version
    /// </summary>
    /// <value></value>
    public string Version { get; set; } = "4.0.0";

    /// <summary>
    /// Gets or sets urlWeb
    /// </summary>
    public string UrlWeb { get; set; } = "https://localhost:5001";

    /// <summary>
    /// Gets or sets appContact
    /// </summary>
    /// <value></value>
    public AppContact AppContact { get; set; } = new();

    /// <summary>
    /// Gets or sets namespace
    /// </summary>
    /// <value></value>
    public string Namespace { get; set; } = "MsObd";
}

/// <summary>
/// AppContact
/// </summary>
public record AppContact
{
    /// <summary>
    /// Gets or sets company
    /// </summary>
    /// <value></value>
    public string Company { get; set; } = "PT United Tractors Tbk";

    /// <summary>
    /// Gets or sets email
    /// </summary>
    /// <value></value>
    public string Email { get; set; } = "helpdesk.service@unitedtractors.com";

    /// <summary>
    /// Gets or sets uri
    /// </summary>
    /// <value></value>
    public string Uri { get; set; } = "https://www.unitedtractors.com";
}

/// <summary>
/// Kestrel
/// </summary>
public record Kestrel
{
    /// <summary>
    /// Gets or sets MaxRequestBodySize
    /// </summary>
    /// <value></value>
    public long MaxRequestBodySize { get; set; } = ConstantsValidation.MaximumBodySize;

    /// <summary>
    /// Gets or sets keepAliveTimeoutInM
    /// </summary>
    /// <value></value>
    public int KeepAliveTimeoutInM { get; set; } = 2;

    /// <summary>
    /// Gets or sets minRequestBodyDataRate
    /// </summary>
    /// <value></value>
    public MinRequestBodyDataRate MinRequestBodyDataRate { get; set; } = new();

    /// <summary>
    /// Gets or sets minResponseDataRate
    /// </summary>
    /// <value></value>
    public MinResponseDataRate MinResponseDataRate { get; set; } = new();
}

/// <summary>
/// MinRequestBodyDataRate
/// </summary>
public record MinRequestBodyDataRate
{
    /// <summary>
    /// Gets or sets bytesPerSecond
    /// </summary>
    /// <value></value>
    public double BytesPerSecond { get; set; } = 100;

    /// <summary>
    /// Gets or sets gracePeriod
    /// </summary>
    /// <value></value>
    public int GracePeriod { get; set; } = 10;
}

/// <summary>
/// MinResponseDataRate
/// </summary>
public record MinResponseDataRate
{
    /// <summary>
    /// Gets or sets bytesPerSecond
    /// </summary>
    /// <value></value>
    public double BytesPerSecond { get; set; } = 100;

    /// <summary>
    /// Gets or sets gracePeriod
    /// </summary>
    /// <value></value>
    public int GracePeriod { get; set; } = 10;
}

/// <summary>
/// ConnectionStrings
/// </summary>
public record ConnectionStrings
{
    /// <summary>
    /// Gets or sets defaultConnection
    /// </summary>
    /// <value></value>
    public string DefaultConnection { get; set; } = "DataSource=NetCa.db;Cache=Shared";
}

/// <summary>
/// DatabaseSettings
/// </summary>
public record DatabaseSettings
{
    /// <summary>
    /// Gets or sets maxRetryDelay
    /// </summary>
    /// <value></value>
    public int MaxRetryDelay { get; set; } = 5;

    /// <summary>
    /// Gets or sets maxRetryCount
    /// </summary>
    /// <value></value>
    public int MaxRetryCount { get; set; } = 100;

    /// <summary>
    /// Gets or sets commandTimeout
    /// </summary>
    /// <value></value>
    public int CommandTimeout { get; set; } = 60;

    /// <summary>
    /// Gets or sets an audit states
    /// </summary>
    /// <value></value>
    public List<string> AuditStates { get; set; } = [];

    /// <summary>
    /// Gets or sets a value indicating whether migrations
    /// </summary>
    /// <value></value>
    public bool Migrations { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether seedData
    /// </summary>
    /// <value></value>
    public bool SeedData { get; set; }

    /// <summary>
    /// Gets or sets the number of days to retain audit changelog records.
    /// Records older than this will be eligible for deletion. Default is 30 days.
    /// Set to 0 to disable automatic cleanup.
    /// </summary>
    /// <value></value>
    public int AuditRetentionDays { get; set; } = 30;
}

/// <summary>
/// RedisServer
/// </summary>
public record RedisServer
{
    /// <summary>
    /// Gets or sets a value indicating whether Redis distributed cache is enabled.
    /// When false, falls back to in-memory distributed cache.
    /// </summary>
    /// <value></value>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Gets or sets server
    /// </summary>
    /// <value></value>
    public string Server { get; set; } = "";

    /// <summary>
    /// Gets or sets default cache duration in minutes for IDistributedCache.
    /// Used as fallback when ICachePolicy does not specify expiration. Default is 30 minutes.
    /// </summary>
    /// <value></value>
    public int DefaultCacheDurationInMinutes { get; set; } = 30;

    /// <summary>
    /// Gets or sets instanceName
    /// </summary>
    /// <value></value>
    public string InstanceName { get; set; } = "redis";

    /// <summary>
    /// Gets or sets databaseNumber
    /// </summary>
    public int DatabaseNumber { get; set; }

    /// <summary>
    /// Gets or sets databaseNumber
    /// </summary>
    public int? ConnectRetry { get; set; }

    /// <summary>
    /// Gets or sets databaseNumber
    /// </summary>
    public int? ConnectTimeout { get; set; }

    /// <summary>
    /// Gets or sets databaseNumber
    /// </summary>
    public int? OperationTimeout { get; set; }

    /// <summary>
    /// Gets or sets delta back off in milliseconds
    /// </summary>
    public int DeltaBackOff { get; set; } = 1000;

    /// <summary>
    /// Gets or sets max delta back off in milliseconds
    /// </summary>
    public int MaxDeltaBackOff { get; set; } = 30000;

    /// <summary>
    /// Gets or sets defaultExpiryInDays
    /// </summary>
    /// <value></value>
    public int DefaultExpiryInDays { get; set; } = 30;

    /// <summary>
    /// Gets or sets requestExpiryInMinutes
    /// </summary>
    /// <value></value>
    public int RequestExpiryInMinutes { get; set; } = 30;

    /// <summary>
    /// Gets or sets messageExpiryInDays
    /// </summary>
    /// <value></value>
    public int MessageExpiryInDays { get; set; } = 180;

    /// <summary>
    /// Gets or sets policy
    /// </summary>
    /// <value></value>
    public List<Policy> Policy { get; set; } = [];
}

/// <summary>
/// Policy
/// </summary>
public record Policy
{
    /// <summary>
    /// Gets or sets name
    /// </summary>
    /// <value></value>
    public string Name { get; set; } = "";

    /// <summary>
    /// Gets or sets a value indicating whether isCheck
    /// </summary>
    /// <value></value>
    public bool IsCheck { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether isCache
    /// </summary>
    /// <value></value>
    public bool IsCache { get; set; }
}

/// <summary>
/// Role
/// </summary>
public record Role
{
    /// <summary>
    /// Gets or sets name
    /// </summary>
    /// <value></value>
    public string Name { get; set; } = "";

    /// <summary>
    /// Gets or sets name
    /// </summary>
    /// <value></value>
    public List<string> Group { get; set; } = [];
}

/// <summary>
/// OAuth2
/// </summary>
public record OAuth2
{
    /// <summary>
    /// Gets or sets address
    /// </summary>
    /// <value></value>
    public string Address { get; set; } = "https://identity-dev.unitedtractors.com";

    /// <summary>
    /// Gets or sets AuthorizationUrl
    /// </summary>
    /// <value></value>
    public string AuthorizationUrl { get; set; } = "/protocol/openid-connect/auth";

    /// <summary>
    /// Gets or sets TokenUrl
    /// </summary>
    /// <value></value>
    public string TokenUrl { get; set; } = "/protocol/openid-connect/token";

    /// <summary>
    /// Gets or sets ClientId
    /// </summary>
    /// <value></value>
    public string ClientId { get; set; } = "ClientId";

    /// <summary>
    /// Gets or sets ClientSecret
    /// </summary>
    /// <value></value>
    public string ClientSecret { get; set; } = "ClientSecret";

    /// <summary>
    /// Gets or sets a value indicating whether gets or sets IsUsePkce
    /// </summary>
    /// <value></value>
    public bool IsUsePkce { get; set; } = true;

    /// <summary>
    /// Gets or sets Scopes
    /// </summary>
    /// <value></value>
    public Dictionary<string, string> Scopes { get; set; } = [];
}

/// <summary>
/// AuthorizationServer
/// </summary>
public record AuthorizationServer
{
    /// <summary>
    /// Gets or sets gateway
    /// </summary>
    /// <value></value>
    public string Gateway { get; set; } =
        "https://apigateway-dev.unitedtractors.com/ucp/user-management";

    /// <summary>
    /// Gets or sets address
    /// </summary>
    /// <value></value>
    public string Address { get; set; } = "https://dev-aks.unitedtractors.com:31863";

    /// <summary>
    /// Gets or sets service
    /// </summary>
    /// <value></value>
    public string ClientId { get; set; } = "";

    /// <summary>
    /// Gets or sets service
    /// </summary>
    /// <value></value>
    public string? ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets Audiences
    /// </summary>
    /// <value></value>
    public string[] Audiences { get; set; } = [];

    /// <summary>
    /// Gets or sets whiteListPathSegment
    /// </summary>
    /// <value></value>
    public string[] WhiteListPathSegment { get; set; } = ["/health", "/swagger"];

    /// <summary>
    /// Gets or sets header
    /// </summary>
    /// <value></value>
    public string Header { get; set; } = "Ocp-Apim-Subscription-Key";

    /// <summary>
    /// Gets or sets secret
    /// </summary>
    /// <value></value>
    public string Secret { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets policy
    /// </summary>
    /// <value></value>
    public List<Policy?> Policy { get; set; } = [];

    /// <summary>
    /// Gets or sets role
    /// </summary>
    /// <value></value>
    public List<Role> Role { get; set; } = [];
}

/// <summary>
/// OpenTelemetryOptions
/// </summary>
public record OpenTelemetryOptions
{
    /// <summary>
    /// Gets or sets resourceAttributes
    /// </summary>
    public ResourceAttributesOptions ResourceAttributes { get; set; } = new();

    /// <summary>
    ///  Gets or sets exporters
    /// </summary>
    public ExportersOptions Exporters { get; set; } = new();

    /// <summary>
    /// Gets or sets otlp
    /// </summary>
    public OtlpOptions Otlp { get; set; } = new();
}

/// <summary>
/// ResourceAttributesOptions
/// </summary>
public record ResourceAttributesOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether includeFormattedMessage
    /// </summary>
    public bool IncludeFormattedMessage { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether IncludeScopes
    /// </summary>
    public bool IncludeScopes { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether parseStateValues
    /// </summary>
    public bool ParseStateValues { get; set; } = true;

    /// <summary>
    /// Gets or sets serviceName
    /// </summary>
    public string ServiceName { get; set; } = "ratings";

    /// <summary>
    /// Gets or sets nameSpace
    /// </summary>
    public string? NameSpace { get; set; }

    /// <summary>
    /// Gets or sets serviceVersion
    /// </summary>
    public string? ServiceVersion { get; set; } = "1.0.1";

    /// <summary>
    /// Gets or sets serviceInstanceId
    /// </summary>
    public string ServiceInstanceId { get; set; } = "netca-001";
}

/// <summary>
/// ExportersOptions
/// </summary>
public record ExportersOptions
{
    /// <summary>
    /// Gets or sets traces
    /// </summary>
    public string? Traces { get; set; } = "none";

    /// <summary>
    /// Gets or sets metrics
    /// </summary>
    public string? Metrics { get; set; } = "none";

    /// <summary>
    /// Gets or sets logs
    /// </summary>
    public string? Logs { get; set; } = "none";
}

/// <summary>
/// OtlpOptions
/// </summary>
public record OtlpOptions
{
    /// <summary>
    /// Gets or sets Endpoint
    /// </summary>
    public string Endpoint { get; set; } = "http://localhost:4317";

    /// <summary>
    /// Gets or sets bearerToken
    /// </summary>
    public string? BearerToken { get; set; }
}

/// <summary>
/// MessagingSettings
/// </summary>
public record MessagingSettings
{
    /// <summary>
    /// Gets or sets a value indicating whether messaging is enabled.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Gets or sets the event hub connections.
    /// </summary>
    public Dictionary<string, EventHubConnectionSettings> Connections { get; set; } = new();
}

/// <summary>
/// EventHubConnectionSettings
/// </summary>
public record EventHubConnectionSettings
{
    /// <summary>
    /// Gets or sets the event hub connection string.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the event hub name.
    /// </summary>
    public string EventHubName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the consumer group.
    /// </summary>
    public string ConsumerGroup { get; set; } = "$Default";

    /// <summary>
    /// Gets or sets the storage connection string for checkpointing (optional).
    /// </summary>
    public string? StorageConnectionString { get; set; }

    /// <summary>
    /// Gets or sets the container name for checkpointing (optional).
    /// </summary>
    public string? BlobContainerName { get; set; }
}
