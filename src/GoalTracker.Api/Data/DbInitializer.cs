using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace GoalTracker.Api.Data;

/// <summary>
/// Idempotently creates the GoalTracker database (if missing) and then executes
/// the embedded schema, stored-procedure, and seed scripts against it. Used by
/// Program.cs on Development startup and by the test suite's Testcontainers
/// fixture against its own SQL Server instance - same code path, same scripts.
/// </summary>
public static class DbInitializer
{
    private static readonly string[] ScriptFileNames = ["001_schema.sql", "002_procs.sql", "003_seed.sql"];

    private static readonly Regex BatchSeparator =
        new(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static async Task InitializeAsync(string connectionString, CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseExistsAsync(connectionString, cancellationToken);

        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        foreach (var fileName in ScriptFileNames)
        {
            foreach (var batch in SplitBatches(ReadScript(fileName)))
            {
                using var command = new SqlCommand(batch, connection);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
        }
    }

    private static async Task EnsureDatabaseExistsAsync(string connectionString, CancellationToken cancellationToken)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;
        builder.InitialCatalog = "master";

        using var connection = new SqlConnection(builder.ConnectionString);
        await OpenWithRetryAsync(connection, cancellationToken);

        using var command = connection.CreateCommand();
        // EXEC(...)'s dynamic-string form only accepts string literals/variables concatenated
        // with '+', not direct function calls - QUOTENAME(@name) must be built into a local
        // variable first, then executed, or SQL Server rejects the syntax outright.
        command.CommandText =
            "DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@name); " +
            "IF DB_ID(@name) IS NULL EXEC(@sql);";
        command.Parameters.Add(new SqlParameter("@name", databaseName));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// SQL Server containers can report "healthy" a moment before they reliably
    /// accept new logins. A few short retries absorb that startup race without
    /// needing a heavier readiness protocol.
    /// </summary>
    private static async Task OpenWithRetryAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        const int maxAttempts = 10;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await connection.OpenAsync(cancellationToken);
                return;
            }
            catch (SqlException) when (attempt < maxAttempts)
            {
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
        }
    }

    private static string ReadScript(string fileName)
    {
        var assembly = typeof(DbInitializer).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .Single(name => name.EndsWith(fileName, StringComparison.Ordinal));

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static IEnumerable<string> SplitBatches(string script) =>
        BatchSeparator.Split(script)
            .Select(batch => batch.Trim())
            .Where(batch => batch.Length > 0);
}
