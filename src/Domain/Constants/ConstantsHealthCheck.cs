// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace NetCa.Domain.Constants;
public abstract class ConstantsHealthCheck
{
    /// <summary>
    /// DefaultHealthCheckQuery
    /// </summary>
    public const string HealthCheckQuery = "SELECT \"Id\" From \"Changelogs\" Limit 1";

    /// <summary>
    /// DefaultHealthCheckTimeoutInSeconds
    /// </summary>
    public const int HealthCheckTimeoutInSeconds = 60;

    /// <summary>
    /// DefaultHealthCheckCpuUsage
    /// </summary>
    public const string HealthCheckCpuUsage = "CpuUsage";

    /// <summary>
    /// DefaultHealthCheckMemoryUsage
    /// </summary>
    public const string HealthCheckMemoryUsage = "Memory";

    /// <summary>
    /// DefaultHealthCheckDatabaseName
    /// </summary>
    public const string HealthCheckDatabaseName = "DB";

    /// <summary>
    /// DefaultHealthCheckUmsName
    /// </summary>
    public const string HealthCheckUmsName = "UserManagementService";

    /// <summary>
    /// DefaultHealthCheckMLName
    /// </summary>
    public const string HealthCheckMLName = "MachineLearningService";

    /// <summary>
    /// DefaultHealthCheckGateWayName
    /// </summary>
    public const string HealthCheckGateWayName = "Gateway";

    /// <summary>
    /// DefaultHealthCheckKafkaName
    /// </summary>
    public const string HealthCheckKafkaName = "Kafka";

    /// <summary>
    /// DefaultHealthCheckEventHub
    /// </summary>
    public const string HealthCheckEventHub = "EventHub";

    /// <summary>
    /// DefaultHealthCheckEventHubName
    /// </summary>
    public const string HealthCheckEventHubName = "EventHub";

    /// <summary>
    /// DefaultHealthCheckRedisName
    /// </summary>
    public const string HealthCheckRedisName = "Redis";

    /// <summary>
    /// DefaultHealthCheckPercentageUsedDegraded
    /// </summary>
    public const byte HealthCheckPercentageUsedDegraded = 90;
}
