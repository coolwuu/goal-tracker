using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace GoalTracker.Tests.Api;

/// <summary>
/// Boots the API against the shared <see cref="MsSqlContainerFixture"/>'s SQL
/// Server container by overriding the "GoalTracker" connection string. Runs
/// under the "Testing" environment so Program.cs's Development-only
/// DbInitializer call is skipped - the fixture already created the schema,
/// procs, and seed data once for the whole run.
/// </summary>
public sealed class CustomWebApplicationFactory(MsSqlContainerFixture databaseFixture) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:GoalTracker"] = databaseFixture.ConnectionString,
            });
        });
    }
}
