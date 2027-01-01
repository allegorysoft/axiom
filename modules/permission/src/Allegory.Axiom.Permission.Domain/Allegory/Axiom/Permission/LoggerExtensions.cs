using System;
using Microsoft.Extensions.Logging;

namespace Allegory.Axiom.Permission;

internal static partial class LoggerExtensions
{
    [LoggerMessage(
        LogLevel.Debug,
        "Permission group definition synchronization skipped for '{Name}' because another synchronization is already in progress")]
    public static partial void LogGroupSynchronizationSkipped(this ILogger logger, string name);

    [LoggerMessage(
        LogLevel.Debug,
        "Permission group definition synchronization skipped for '{Name}' because no changes were detected")]
    public static partial void LogGroupSynchronizationSkippedNoChanges(this ILogger logger, string name);

    [LoggerMessage(
        LogLevel.Debug,
        "Permission group definition synchronization completed for '{Name}'")]
    public static partial void LogGroupSynchronized(this ILogger logger, string name);

    [LoggerMessage(
        LogLevel.Debug,
        "Permission definition synchronization skipped for '{Name}' because another synchronization is already in progress")]
    public static partial void LogPermissionSynchronizationSkipped(this ILogger logger, string name);

    [LoggerMessage(
        LogLevel.Debug,
        "Permission definition synchronization skipped for '{Name}' because no changes were detected")]
    public static partial void LogPermissionSynchronizationSkippedNoChanges(this ILogger logger, string name);

    [LoggerMessage(
        LogLevel.Debug,
        "Permission definition synchronization completed for '{Name}'")]
    public static partial void LogPermissionSynchronized(this ILogger logger, string name);

    [LoggerMessage(
        LogLevel.Error,
        "Permission definitions synchronization failed")]
    public static partial void LogSynchronizationException(this ILogger logger, Exception exception);

    [LoggerMessage(
        LogLevel.Warning,
        "Permission definitions synchronization failed. Retrying in {Seconds} seconds...")]
    public static partial void LogSynchronizationFailedRetry(this ILogger logger, int seconds, Exception? exception);

    [LoggerMessage(
        LogLevel.Debug,
        "Permission definitions loaded from database")]
    public static partial void LogPermissionsLoadedFromDatabase(this ILogger logger);
}