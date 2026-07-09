namespace GoalTracker.Tests.Api;

/// <summary>
/// Groups every controller test class onto one shared <see cref="MsSqlContainerFixture"/>
/// (one SQL Server container for the whole run) instead of spinning up a
/// container per test class.
/// </summary>
[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<MsSqlContainerFixture>
{
    public const string Name = "Database collection";
}
